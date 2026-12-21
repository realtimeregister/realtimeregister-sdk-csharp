// The client's own plumbing besides the generated operations: the entry point, the
// typed api errors, the cache, the streamed export and the checks every request passes.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using RealtimeRegister.Client;

namespace RealtimeRegister.Client
{
    /// <summary>
    /// A path parameter as one url segment. "", "." and ".." are refused: in the url they
    /// are no segment at all, System.Uri resolves dot segments, and the call would reach
    /// another endpoint.
    /// </summary>
    internal static class PathSegment
    {
        internal static void Check(string name, string value)
        {
            if (value == "" || value == "." || value == "..")
            {
                throw new ArgumentException("path parameter " + name + " is \"" + value + "\": a path parameter cannot be empty, \".\" or \"..\"");
            }
        }

        internal static string Escape(string name, string value)
        {
            Check(name, value);
            return Uri.EscapeDataString(value);
        }
    }

    /// <summary>
    /// Refuses a request that carries an enum value read as <c>Unrecognized</c>. Reading a
    /// value this client does not know as that member keeps an answer usable; sent back, in
    /// a read-modify-write of a model holding one, it stands for no value the api accepts.
    /// Checked where requests are assembled, so a model holding it still serializes for a
    /// cache or a log. The check is on the member, not on its wire value: a handle, a name or
    /// a text that reads "unrecognized" is no enum value and goes out as is.
    /// </summary>
    internal static class PlaceholderGuard
    {
        // set by TolerantEnumConverter when it writes an Unrecognized member
        [ThreadStatic] private static bool _written;

        /// <summary>Whether <paramref name="value"/> is an enum's <c>Unrecognized</c> member.</summary>
        internal static bool Is(object? value) =>
            value is Enum member && Enum.GetName(member.GetType(), member) == "Unrecognized";

        internal static void Written() => _written = true;

        /// <summary>The refusal of a request that carries an <c>Unrecognized</c> member.</summary>
        internal static ArgumentException Refusal() =>
            new ArgumentException("this request carries an enum value read as Unrecognized: a value this client does not know, which stands for no value the api accepts, so nothing was sent. Set the field to a real value");

        internal static void Refuse(RequestOptions options)
        {
            // and, checked at the same place: a path parameter of "", "." or ".." (PathSegment)
            foreach (var entry in options.PathParameters) PathSegment.Check(entry.Key, entry.Value);
            // a path or query parameter is refused where it is spelled (ClientUtils.ParameterToString,
            // Filter.FormatEnum); the body is written here once to find one
            if (options.Data == null) return;
            _written = false;
            try
            {
                Json.Serialize(options.Data);
                if (_written) throw Refusal();
            }
            finally
            {
                _written = false;
            }
        }
    }

    /// <summary>
    /// Refuses a header value that would not stay one header. A control character - CR or LF
    /// above all - ends the header line where it stands: written raw, a key of
    /// <c>"k\r\nX-Evil: 1"</c> arrived as a header of its own, a key read from a file with its
    /// newline ended the headers and lost the body, and on a kept-alive connection a crafted
    /// key smuggled in a second request. The message never carries the value:
    /// a refused api key ends up in a log.
    /// </summary>
    internal static class HeaderValue
    {
        /// <summary>
        /// Throws an <see cref="ArgumentException"/> when the api key holds a control
        /// character. The message names the character and where it is, never the key.
        /// </summary>
        public static void CheckApiKey(string? apiKey)
        {
            if (apiKey == null) return;
            var at = FirstControl(apiKey);
            if (at >= 0) throw new ArgumentException(ApiKeyRefusal(apiKey, at), "apiKey");
        }

        /// <summary>
        /// Throws an <see cref="ArgumentException"/> when a header parameter's value holds a
        /// control character - checked where the request is built. The api key is not checked
        /// here: <see cref="CheckApiKey"/> refused it when the client was built, and it cannot
        /// change after that.
        /// </summary>
        public static void Check(string name, string? value)
        {
            if (value == null) return;
            var at = FirstControl(value);
            if (at < 0) return;
            throw new ArgumentException("the " + name + " header contains a control character (" + Describe(value, at)
                + "): a line break in a header ends it and starts another, so nothing was sent");
        }

        private static int FirstControl(string value)
        {
            for (var index = 0; index < value.Length; index++)
            {
                if (char.IsControl(value[index])) return index;
            }
            return -1;
        }

        private static string Describe(string value, int at) =>
            "U+" + ((int)value[at]).ToString("X4") + " at position " + at + " of " + value.Length;

        private static string ApiKeyRefusal(string value, int at) =>
            "the api key contains a control character (" + Describe(value, at) + "): it goes out in the "
            + "Authorization header, where a line break ends the header and starts another, so it is "
            + "refused and nothing was sent. A key read from a file or an environment variable often "
            + "ends in a newline - trim it";
    }

    /// <summary>
    /// A <c>format: byte</c> answer: base64 text on the wire, the bytes it encodes to the
    /// caller. The plain method returns the bytes; its WithHttpInfo variant keeps the text.
    /// </summary>
    internal static class Base64Body
    {
        /// <summary>
        /// Decodes the body strictly: standard base64, whitespace and line breaks the api may
        /// add are skipped, anything else is an <see cref="ApiException"/> - never the base64
        /// text handed on as if it were the content.
        /// </summary>
        internal static byte[] Decode(ApiResponse<byte[]> response)
        {
            // base64 is ascii; a byte outside it becomes '?' here and fails the decode below
            var text = System.Text.Encoding.ASCII.GetString(response.Data ?? Array.Empty<byte>());
            try
            {
                return Convert.FromBase64String(text);
            }
            catch (FormatException error)
            {
                throw new ApiException(
                    (int)response.StatusCode,
                    "the response body is not base64 (" + error.Message + "); the WithHttpInfo variant has it as it came",
                    text,
                    response.Headers);
            }
        }
    }

    /// <summary>
    /// Reads an enum value this client does not know as the enum's <c>Unrecognized</c>
    /// member instead of failing the whole answer.
    /// </summary>
    internal sealed class TolerantEnumConverter : StringEnumConverter
    {
        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
        {
            if (PlaceholderGuard.Is(value)) PlaceholderGuard.Written();
            base.WriteJson(writer, value, serializer);
        }

        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            try
            {
                return base.ReadJson(reader, objectType, existingValue, serializer);
            }
            catch (JsonSerializationException)
            {
                var enumType = Nullable.GetUnderlyingType(objectType) ?? objectType;
                if (Enum.IsDefined(enumType, "Unrecognized"))
                {
                    return Enum.Parse(enumType, "Unrecognized");
                }
                throw;
            }
        }
    }

    /// <summary>
    /// An api error: an <see cref="ApiException"/> whose body read as the api's
    /// <see cref="RealtimeRegister.Model.SrsError"/>, on any status. An error type this client
    /// knows is raised as its own subclass - <see cref="ObjectExistsException"/>, with the body
    /// as an <see cref="RealtimeRegister.Model.ObjectExists"/> on its <c>Model</c>; a type
    /// the api added after this client was built, or a body that does not read as its type's
    /// model, is raised as this class itself, with the base
    /// <see cref="RealtimeRegister.Model.SrsError"/> (its <c>Type</c> and <c>Message</c>).
    /// </summary>
    public class DiscriminatedApiException : ApiException
    {
        /// <summary>An api error whose body was read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public DiscriminatedApiException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.SrsError model)
            : base(statusCode, message, body, headers)
        {
            Model = model ?? throw new ArgumentNullException(nameof(model));
        }

        /// <summary>The error body, read as the error type it names - never null.</summary>
        public RealtimeRegister.Model.SrsError Model { get; }
    }

    /// <summary>
    /// The api's <c>AuthcodeInvalidError</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class AuthcodeInvalidException : DiscriminatedApiException
    {
        /// <summary>The api's <c>AuthcodeInvalidError</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public AuthcodeInvalidException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.AuthcodeInvalidDetails model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.AuthcodeInvalidDetails"/>, so
        /// <c>catch (AuthcodeInvalidException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.AuthcodeInvalidDetails Model => (RealtimeRegister.Model.AuthcodeInvalidDetails)base.Model;
    }

    /// <summary>
    /// The api's <c>BillableAcknowledgmentNeededException</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class BillableAcknowledgmentNeededException : DiscriminatedApiException
    {
        /// <summary>The api's <c>BillableAcknowledgmentNeededException</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public BillableAcknowledgmentNeededException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.BillableAcknowledgmentNeededDetails model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.BillableAcknowledgmentNeededDetails"/>, so
        /// <c>catch (BillableAcknowledgmentNeededException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.BillableAcknowledgmentNeededDetails Model => (RealtimeRegister.Model.BillableAcknowledgmentNeededDetails)base.Model;
    }

    /// <summary>
    /// The api's <c>ConstraintViolationException</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class ConstraintViolationException : DiscriminatedApiException
    {
        /// <summary>The api's <c>ConstraintViolationException</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public ConstraintViolationException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.ConstraintViolationDetails model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.ConstraintViolationDetails"/>, so
        /// <c>catch (ConstraintViolationException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.ConstraintViolationDetails Model => (RealtimeRegister.Model.ConstraintViolationDetails)base.Model;
    }

    /// <summary>
    /// The api's <c>ContactUpdateValidationError</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class ContactUpdateValidationException : DiscriminatedApiException
    {
        /// <summary>The api's <c>ContactUpdateValidationError</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public ContactUpdateValidationException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.ContactUpdateValidationDetails model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.ContactUpdateValidationDetails"/>, so
        /// <c>catch (ContactUpdateValidationException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.ContactUpdateValidationDetails Model => (RealtimeRegister.Model.ContactUpdateValidationDetails)base.Model;
    }

    /// <summary>
    /// The api's <c>DepositTooSmallException</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class DepositTooSmallException : DiscriminatedApiException
    {
        /// <summary>The api's <c>DepositTooSmallException</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public DepositTooSmallException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.DepositTooSmallDetails model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.DepositTooSmallDetails"/>, so
        /// <c>catch (DepositTooSmallException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.DepositTooSmallDetails Model => (RealtimeRegister.Model.DepositTooSmallDetails)base.Model;
    }

    /// <summary>
    /// The api's <c>DnsConfigurationException</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class DnsConfigurationException : DiscriminatedApiException
    {
        /// <summary>The api's <c>DnsConfigurationException</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public DnsConfigurationException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.DnsConfigurationDetails model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.DnsConfigurationDetails"/>, so
        /// <c>catch (DnsConfigurationException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.DnsConfigurationDetails Model => (RealtimeRegister.Model.DnsConfigurationDetails)base.Model;
    }

    /// <summary>
    /// The api's <c>InsufficientCreditException</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class InsufficientCreditException : DiscriminatedApiException
    {
        /// <summary>The api's <c>InsufficientCreditException</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public InsufficientCreditException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.InsufficientCreditDetails model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.InsufficientCreditDetails"/>, so
        /// <c>catch (InsufficientCreditException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.InsufficientCreditDetails Model => (RealtimeRegister.Model.InsufficientCreditDetails)base.Model;
    }

    /// <summary>
    /// The api's <c>InternalSRSError</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class InternalSRSException : DiscriminatedApiException
    {
        /// <summary>The api's <c>InternalSRSError</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public InternalSRSException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.InternalSRSDetails model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.InternalSRSDetails"/>, so
        /// <c>catch (InternalSRSException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.InternalSRSDetails Model => (RealtimeRegister.Model.InternalSRSDetails)base.Model;
    }

    /// <summary>
    /// The api's <c>InvalidCSRException</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class InvalidCSRException : DiscriminatedApiException
    {
        /// <summary>The api's <c>InvalidCSRException</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public InvalidCSRException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.InvalidCSRDetails model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.InvalidCSRDetails"/>, so
        /// <c>catch (InvalidCSRException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.InvalidCSRDetails Model => (RealtimeRegister.Model.InvalidCSRDetails)base.Model;
    }

    /// <summary>
    /// The api's <c>InvalidMessage</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class InvalidMessageException : DiscriminatedApiException
    {
        /// <summary>The api's <c>InvalidMessage</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public InvalidMessageException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.InvalidMessage model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.InvalidMessage"/>, so
        /// <c>catch (InvalidMessageException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.InvalidMessage Model => (RealtimeRegister.Model.InvalidMessage)base.Model;
    }

    /// <summary>
    /// The api's <c>NoContractException</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class NoContractException : DiscriminatedApiException
    {
        /// <summary>The api's <c>NoContractException</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public NoContractException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.NoContractDetails model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.NoContractDetails"/>, so
        /// <c>catch (NoContractException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.NoContractDetails Model => (RealtimeRegister.Model.NoContractDetails)base.Model;
    }

    /// <summary>
    /// The api's <c>ObjectDoesNotExist</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class ObjectDoesNotExistException : DiscriminatedApiException
    {
        /// <summary>The api's <c>ObjectDoesNotExist</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public ObjectDoesNotExistException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.ObjectDoesNotExist model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.ObjectDoesNotExist"/>, so
        /// <c>catch (ObjectDoesNotExistException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.ObjectDoesNotExist Model => (RealtimeRegister.Model.ObjectDoesNotExist)base.Model;
    }

    /// <summary>
    /// The api's <c>ObjectExists</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class ObjectExistsException : DiscriminatedApiException
    {
        /// <summary>The api's <c>ObjectExists</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public ObjectExistsException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.ObjectExists model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.ObjectExists"/>, so
        /// <c>catch (ObjectExistsException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.ObjectExists Model => (RealtimeRegister.Model.ObjectExists)base.Model;
    }

    /// <summary>
    /// The api's <c>ObjectStatusProhibitsOperation</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class ObjectStatusProhibitsOperationException : DiscriminatedApiException
    {
        /// <summary>The api's <c>ObjectStatusProhibitsOperation</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public ObjectStatusProhibitsOperationException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.ObjectStatusProhibitsOperation model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.ObjectStatusProhibitsOperation"/>, so
        /// <c>catch (ObjectStatusProhibitsOperationException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.ObjectStatusProhibitsOperation Model => (RealtimeRegister.Model.ObjectStatusProhibitsOperation)base.Model;
    }

    /// <summary>
    /// The api's <c>ProcessError</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class ProcessException : DiscriminatedApiException
    {
        /// <summary>The api's <c>ProcessError</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public ProcessException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.ProcessDetails model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.ProcessDetails"/>, so
        /// <c>catch (ProcessException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.ProcessDetails Model => (RealtimeRegister.Model.ProcessDetails)base.Model;
    }

    /// <summary>
    /// The api's <c>ProcessStatusProhibitsResume</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class ProcessStatusProhibitsResumeException : DiscriminatedApiException
    {
        /// <summary>The api's <c>ProcessStatusProhibitsResume</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public ProcessStatusProhibitsResumeException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.ProcessStatusProhibitsResume model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.ProcessStatusProhibitsResume"/>, so
        /// <c>catch (ProcessStatusProhibitsResumeException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.ProcessStatusProhibitsResume Model => (RealtimeRegister.Model.ProcessStatusProhibitsResume)base.Model;
    }

    /// <summary>
    /// The api's <c>ProviderConnectionError</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class ProviderConnectionException : DiscriminatedApiException
    {
        /// <summary>The api's <c>ProviderConnectionError</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public ProviderConnectionException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.ProviderConnectionDetails model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.ProviderConnectionDetails"/>, so
        /// <c>catch (ProviderConnectionException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.ProviderConnectionDetails Model => (RealtimeRegister.Model.ProviderConnectionDetails)base.Model;
    }

    /// <summary>
    /// The api's <c>ProviderUnavailable</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class ProviderUnavailableException : DiscriminatedApiException
    {
        /// <summary>The api's <c>ProviderUnavailable</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public ProviderUnavailableException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.ProviderUnavailable model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.ProviderUnavailable"/>, so
        /// <c>catch (ProviderUnavailableException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.ProviderUnavailable Model => (RealtimeRegister.Model.ProviderUnavailable)base.Model;
    }

    /// <summary>
    /// The api's <c>UnrecognizedPropertyException</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class UnrecognizedPropertyException : DiscriminatedApiException
    {
        /// <summary>The api's <c>UnrecognizedPropertyException</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public UnrecognizedPropertyException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.UnrecognizedPropertyDetails model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.UnrecognizedPropertyDetails"/>, so
        /// <c>catch (UnrecognizedPropertyException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.UnrecognizedPropertyDetails Model => (RealtimeRegister.Model.UnrecognizedPropertyDetails)base.Model;
    }

    /// <summary>
    /// The api's <c>UnsupportedTld</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class UnsupportedTldException : DiscriminatedApiException
    {
        /// <summary>The api's <c>UnsupportedTld</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public UnsupportedTldException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.UnsupportedTld model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.UnsupportedTld"/>, so
        /// <c>catch (UnsupportedTldException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.UnsupportedTld Model => (RealtimeRegister.Model.UnsupportedTld)base.Model;
    }

    /// <summary>
    /// The api's <c>ValidationError</c> error, the body on <see cref="Model"/>.
    /// </summary>
    public class ValidationApiException : DiscriminatedApiException
    {
        /// <summary>The api's <c>ValidationError</c> error, its body read as <paramref name="model"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        /// <param name="model">The body, read.</param>
        public ValidationApiException(int statusCode, string? message, string? body,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers, RealtimeRegister.Model.ValidationDetails model)
            : base(statusCode, message, body, headers, model) { }

        /// <summary>
        /// The error body, read as <see cref="RealtimeRegister.Model.ValidationDetails"/>, so
        /// <c>catch (ValidationApiException e)</c> reads its fields without a cast.
        /// </summary>
        public new RealtimeRegister.Model.ValidationDetails Model => (RealtimeRegister.Model.ValidationDetails)base.Model;
    }

    /// <summary>
    /// HTTP 429: the command was not run, because the customer's concurrent command limit was
    /// reached - as many of its commands were already running as the limit allows, and the
    /// queue that waits for one of them to finish was full too.
    /// </summary>
    /// <remarks>
    /// Nothing was done (<see cref="ApiException.ProcessId"/> is null: no process was
    /// created), so it is safe to send the same call again once a running command finishes.
    /// The api sends no body and no <c>Retry-After</c> with it, and the client does not
    /// resend on its own. Raised for the status alone, on any method and whatever the body.
    /// </remarks>
    public class TooManyRequestsException : ApiException
    {
        /// <summary>A 429 answer.</summary>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it.</param>
        /// <param name="headers">The response's headers.</param>
        public TooManyRequestsException(string? message, string? body = null,
            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers = null)
            : base(429, message, body, headers) { }
    }

    /// <summary>
    /// The exception for an error answer: a 429 is a <see cref="TooManyRequestsException"/>,
    /// whatever its body; otherwise a body that reads as an api error is a
    /// <see cref="DiscriminatedApiException"/> - the class of its type when this client knows
    /// the type - and anything else the plain <see cref="ApiException"/>.
    /// </summary>
    internal static class TypedExceptions
    {
        private delegate DiscriminatedApiException Factory(int code, string message, string body, IReadOnlyDictionary<string, IReadOnlyList<string>> headers, RealtimeRegister.Model.SrsError model);

        private static readonly Dictionary<string, (Type Model, Factory Build)> Known = new Dictionary<string, (Type, Factory)>
        {
            ["AuthcodeInvalidError"] = (typeof(RealtimeRegister.Model.AuthcodeInvalidDetails), (code, message, body, headers, model) => new AuthcodeInvalidException(code, message, body, headers, (RealtimeRegister.Model.AuthcodeInvalidDetails)model)),
            ["BillableAcknowledgmentNeededException"] = (typeof(RealtimeRegister.Model.BillableAcknowledgmentNeededDetails), (code, message, body, headers, model) => new BillableAcknowledgmentNeededException(code, message, body, headers, (RealtimeRegister.Model.BillableAcknowledgmentNeededDetails)model)),
            ["ConstraintViolationException"] = (typeof(RealtimeRegister.Model.ConstraintViolationDetails), (code, message, body, headers, model) => new ConstraintViolationException(code, message, body, headers, (RealtimeRegister.Model.ConstraintViolationDetails)model)),
            ["ContactUpdateValidationError"] = (typeof(RealtimeRegister.Model.ContactUpdateValidationDetails), (code, message, body, headers, model) => new ContactUpdateValidationException(code, message, body, headers, (RealtimeRegister.Model.ContactUpdateValidationDetails)model)),
            ["DepositTooSmallException"] = (typeof(RealtimeRegister.Model.DepositTooSmallDetails), (code, message, body, headers, model) => new DepositTooSmallException(code, message, body, headers, (RealtimeRegister.Model.DepositTooSmallDetails)model)),
            ["DnsConfigurationException"] = (typeof(RealtimeRegister.Model.DnsConfigurationDetails), (code, message, body, headers, model) => new DnsConfigurationException(code, message, body, headers, (RealtimeRegister.Model.DnsConfigurationDetails)model)),
            ["InsufficientCreditException"] = (typeof(RealtimeRegister.Model.InsufficientCreditDetails), (code, message, body, headers, model) => new InsufficientCreditException(code, message, body, headers, (RealtimeRegister.Model.InsufficientCreditDetails)model)),
            ["InternalSRSError"] = (typeof(RealtimeRegister.Model.InternalSRSDetails), (code, message, body, headers, model) => new InternalSRSException(code, message, body, headers, (RealtimeRegister.Model.InternalSRSDetails)model)),
            ["InvalidCSRException"] = (typeof(RealtimeRegister.Model.InvalidCSRDetails), (code, message, body, headers, model) => new InvalidCSRException(code, message, body, headers, (RealtimeRegister.Model.InvalidCSRDetails)model)),
            ["InvalidMessage"] = (typeof(RealtimeRegister.Model.InvalidMessage), (code, message, body, headers, model) => new InvalidMessageException(code, message, body, headers, (RealtimeRegister.Model.InvalidMessage)model)),
            ["NoContractException"] = (typeof(RealtimeRegister.Model.NoContractDetails), (code, message, body, headers, model) => new NoContractException(code, message, body, headers, (RealtimeRegister.Model.NoContractDetails)model)),
            ["ObjectDoesNotExist"] = (typeof(RealtimeRegister.Model.ObjectDoesNotExist), (code, message, body, headers, model) => new ObjectDoesNotExistException(code, message, body, headers, (RealtimeRegister.Model.ObjectDoesNotExist)model)),
            ["ObjectExists"] = (typeof(RealtimeRegister.Model.ObjectExists), (code, message, body, headers, model) => new ObjectExistsException(code, message, body, headers, (RealtimeRegister.Model.ObjectExists)model)),
            ["ObjectStatusProhibitsOperation"] = (typeof(RealtimeRegister.Model.ObjectStatusProhibitsOperation), (code, message, body, headers, model) => new ObjectStatusProhibitsOperationException(code, message, body, headers, (RealtimeRegister.Model.ObjectStatusProhibitsOperation)model)),
            ["ProcessError"] = (typeof(RealtimeRegister.Model.ProcessDetails), (code, message, body, headers, model) => new ProcessException(code, message, body, headers, (RealtimeRegister.Model.ProcessDetails)model)),
            ["ProcessStatusProhibitsResume"] = (typeof(RealtimeRegister.Model.ProcessStatusProhibitsResume), (code, message, body, headers, model) => new ProcessStatusProhibitsResumeException(code, message, body, headers, (RealtimeRegister.Model.ProcessStatusProhibitsResume)model)),
            ["ProviderConnectionError"] = (typeof(RealtimeRegister.Model.ProviderConnectionDetails), (code, message, body, headers, model) => new ProviderConnectionException(code, message, body, headers, (RealtimeRegister.Model.ProviderConnectionDetails)model)),
            ["ProviderUnavailable"] = (typeof(RealtimeRegister.Model.ProviderUnavailable), (code, message, body, headers, model) => new ProviderUnavailableException(code, message, body, headers, (RealtimeRegister.Model.ProviderUnavailable)model)),
            ["UnrecognizedPropertyException"] = (typeof(RealtimeRegister.Model.UnrecognizedPropertyDetails), (code, message, body, headers, model) => new UnrecognizedPropertyException(code, message, body, headers, (RealtimeRegister.Model.UnrecognizedPropertyDetails)model)),
            ["UnsupportedTld"] = (typeof(RealtimeRegister.Model.UnsupportedTld), (code, message, body, headers, model) => new UnsupportedTldException(code, message, body, headers, (RealtimeRegister.Model.UnsupportedTld)model)),
            ["ValidationError"] = (typeof(RealtimeRegister.Model.ValidationDetails), (code, message, body, headers, model) => new ValidationApiException(code, message, body, headers, (RealtimeRegister.Model.ValidationDetails)model)),
        };

        /// <summary>The exception for <paramref name="response"/>, or null when it is no error.</summary>
        internal static ApiException? For<T>(string operation, ApiResponse<T> response)
        {
            var status = (int)response.StatusCode;
            if (status < 300) return null;
            return Build(status, $"Error calling {operation}: {response.RawContent}", response.RawContent, response.Headers);
        }

        /// <summary>The exception for an error answer read off the wire (the streamed export).</summary>
        internal static ApiException Build(HttpResponseMessage response, string body) =>
            Build((int)response.StatusCode, $"Error calling the api: {body}", body, ReadOnlyHeaders.Of(ApiClient.HeadersOf(response)));

        private static ApiException Build(int status, string message, string body, IReadOnlyDictionary<string, IReadOnlyList<string>> headers)
        {
            // the concurrency limit, by the status alone: whatever a proxy put in the body
            if (status == 429) return new TooManyRequestsException(message, body, headers);
            return TryBuild(status, message, body, headers) ?? new ApiException(status, message, body, headers);
        }

        /// <summary>
        /// The api error a body reads as, on any status - declared by the operation or not -
        /// or null when it reads as none.
        /// </summary>
        private static DiscriminatedApiException? TryBuild(int statusCode, string message, string body, IReadOnlyDictionary<string, IReadOnlyList<string>> headers)
        {
            try
            {
                var decoded = Json.ParseObject(body);
                // `(string)` on a token that is an object or an array throws
                // InvalidCastException, and JsonReaderException below does not catch it -
                // so a hostile error body made the *error path* raise something unrelated
                // to the error. Value<string>() returns null for a token that is not a
                // string, which is the "no discriminator here" answer this wants.
                var type = decoded["type"]?.Value<string>();
                if (type == null)
                {
                    return null;
                }
                if (Known.TryGetValue(type, out var known) && Read(decoded, known.Model) is { } model)
                {
                    return known.Build(statusCode, message, body, headers, model);
                }
                // a type the api added after this client was built, or a known one whose body
                // does not read as its model (a field of the wrong json type): the base error,
                // its type and message, when it has the base's required message
                var text = decoded["message"]?.Value<string>();
                return text == null
                    ? null
                    : new DiscriminatedApiException(statusCode, message, body, headers, new RealtimeRegister.Model.SrsError(text, type));
            }
            catch (JsonException) { /* not json, or not an api error: the plain exception carries the body verbatim */ }
            catch (InvalidCastException) { /* a `type` that is not a discriminator: same answer */ }
            catch (ArgumentException) { /* a value the model refuses: same answer */ }
            catch (FormatException) { /* same */ }
            return null;
        }

        /// <summary>The body as <paramref name="model"/>, or null when it does not read as one.</summary>
        private static RealtimeRegister.Model.SrsError? Read(JObject decoded, Type model)
        {
            try
            {
                return Json.ToObject(decoded, model) as RealtimeRegister.Model.SrsError;
            }
            catch (Exception failure) when (failure is JsonException || failure is ArgumentException
                                            || failure is FormatException || failure is InvalidCastException)
            {
                return null;
            }
        }
    }

    /// <summary>
    /// Where the answers of the <c>...Cached</c> methods are kept: text in, text out. The
    /// client keeps them in memory unless it is given another, such as one over a
    /// distributed cache that several processes share.
    /// </summary>
    public interface ICacheProvider
    {
        /// <summary>The value kept under <paramref name="key"/>, or null on a miss or once it expired.</summary>
        /// <param name="key">The key.</param>
        /// <param name="cancellationToken">Cancels the lookup.</param>
        ValueTask<string?> GetAsync(string key, CancellationToken cancellationToken = default);

        /// <summary>Keeps <paramref name="value"/> under <paramref name="key"/> for <paramref name="timeToLive"/>.</summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <param name="timeToLive">How long the value holds.</param>
        /// <param name="cancellationToken">Cancels the store.</param>
        ValueTask SetAsync(string key, string value, TimeSpan timeToLive, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// The cache a client keeps when it is given none: a map in memory, an entry dropped
    /// when it is read after it expired. Unbounded: the answers it keeps are few, reference
    /// data with a handful of keys.
    /// </summary>
    public sealed class InMemoryCache : ICacheProvider
    {
        // Elapsed milliseconds, not the wall clock: an ntp correction or a daylight-saving step
        // moves DateTime.UtcNow, and a lifetime measured against it ends early or late.
        private readonly System.Collections.Concurrent.ConcurrentDictionary<string, (long ExpiresAt, string Value)> _entries =
            new System.Collections.Concurrent.ConcurrentDictionary<string, (long, string)>();

        /// <inheritdoc/>
        public ValueTask<string?> GetAsync(string key, CancellationToken cancellationToken = default)
        {
            if (!_entries.TryGetValue(key, out var entry))
            {
                return new ValueTask<string?>((string?)null);
            }
            if (Environment.TickCount64 >= entry.ExpiresAt)
            {
                _entries.TryRemove(key, out _);
                return new ValueTask<string?>((string?)null);
            }
            return new ValueTask<string?>(entry.Value);
        }

        /// <inheritdoc/>
        public ValueTask SetAsync(string key, string value, TimeSpan timeToLive, CancellationToken cancellationToken = default)
        {
            _entries[key] = (Environment.TickCount64 + (long)timeToLive.TotalMilliseconds, value);
            return default;
        }

        /// <summary>Drops every entry.</summary>
        public void Clear() => _entries.Clear();
    }

    /// <summary>
    /// The key a cached answer is kept under: <c>base url | customer | operation | the
    /// arguments as one json array</c>, so no argument can run into the next whatever it holds.
    /// The customer handle keeps one customer's answers apart from another's in a cache several
    /// clients share; it is an identifier, not a secret, so it separates tenants in a store you
    /// control and is no boundary against a party who can read that store.
    /// </summary>
    internal static class Caching
    {
        internal static string Key(string server, string? customer, string operation, params object?[] arguments) =>
            server + "|" + (customer ?? "") + "|" + operation + "|"
            + new JArray(arguments.Select(Spell)).ToString(Formatting.None);

        private static JToken Spell(object? argument) => argument switch
        {
            null => JValue.CreateNull(),
            bool flag => new JValue(flag),
            // the order given: the same values in another order are another key
            IEnumerable<IOrderValue> order => new JArray(order.Select(value => value.Value)),
            IEnumerable<IFilterCondition> conditions => new JArray(conditions.Select(condition => new JArray(condition.Key, condition.Value))),
            _ => new JValue(ClientUtils.ParameterToString(argument)),
        };

        /// <summary>
        /// A cached answer, or null on a miss. An entry this client cannot read - one written by
        /// another version of it, say - is a miss too: the api is asked and the entry replaced,
        /// rather than every call failing until the entry expires.
        /// </summary>
        internal static T? Read<T>(string? entry) where T : class
        {
            if (entry == null) return null;
            try
            {
                return Json.Deserialize<T>(entry);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }

    /// <summary>The page walk of a listing's <c>...Pages</c> and <c>...All</c>, and its count.</summary>
    internal static class Listing
    {
        internal static long Total(string operation, long? total) =>
            total ?? throw new ApiException(200, operation + ": the api's answer to a count holds no total");

        /// <summary>
        /// From the caller's offset on, each request advancing by the records received. Only the
        /// first page asks for the count, by not mentioning it - the api's default - and every
        /// later one sends total=false; the first page's total is the stop condition.
        /// </summary>
        internal sealed class Walk
        {
            private int _position;
            private long? _total;
            private bool _first = true;
            private bool _done;

            internal Walk(int? offset) { _position = offset ?? 0; }

            internal bool Next(out int position, out bool? total)
            {
                position = _position;
                total = _first ? null : false;
                return !_done;
            }

            internal void Read(long? total, int? limit, int count)
            {
                if (_first) _total = total;
                _first = false;
                if (count == 0 || limit == null || count < limit)
                {
                    _done = true;
                    return;
                }
                _position += count;
                if (_total != null && _position >= _total) _done = true;
            }
        }
    }

    /// <summary>
    /// A listing's export: every matching record in one answer, read as it arrives and never
    /// held whole.
    /// </summary>
    internal static class Export
    {
        private const int Chunk = 65536;

        /// <summary>Marks a request as an export, whose deadline is the export's.</summary>
        internal static readonly HttpRequestOptionsKey<bool> Kind = new HttpRequestOptionsKey<bool>("RealtimeRegister.Export");

        internal static HttpRequestMessage Mark(HttpRequestMessage request)
        {
            request.Options.Set(Kind, true);
            return request;
        }

        internal static IEnumerable<T> Rows<T>(HttpClient http, Func<HttpRequestMessage> newRequest)
        {
            using (var request = newRequest())
            using (var response = Send(http, request))
            using (var reader = new System.IO.StreamReader(Body(response, request), System.Text.Encoding.UTF8))
            {
                var rows = new Queue<string>();
                var scanner = new EntityScanner(rows.Enqueue);
                var buffer = new char[Chunk];
                int read;
                while ((read = Read(reader, buffer, request)) > 0)
                {
                    scanner.Feed(new string(buffer, 0, read));
                    while (rows.Count > 0) yield return Row<T>(rows.Dequeue(), response);
                }
                while (rows.Count > 0) yield return Row<T>(rows.Dequeue(), response);
                if (!scanner.Done) throw CutShort(response);
            }
        }

        internal static async IAsyncEnumerable<T> RowsAsync<T>(HttpClient http, Func<HttpRequestMessage> newRequest,
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            using (var request = newRequest())
            using (var response = await SendAsync(http, request, cancellationToken).ConfigureAwait(false))
            using (var reader = new System.IO.StreamReader(await BodyAsync(response, request, cancellationToken).ConfigureAwait(false), System.Text.Encoding.UTF8))
            {
                var rows = new Queue<string>();
                var scanner = new EntityScanner(rows.Enqueue);
                var buffer = new char[Chunk];
                int read;
                while ((read = await ReadAsync(reader, buffer, request, cancellationToken).ConfigureAwait(false)) > 0)
                {
                    scanner.Feed(new string(buffer, 0, read));
                    while (rows.Count > 0) yield return Row<T>(rows.Dequeue(), response);
                }
                while (rows.Count > 0) yield return Row<T>(rows.Dequeue(), response);
                if (!scanner.Done) throw CutShort(response);
            }
        }

        // The copies watch the bytes with a scanner that keeps no rows, and fail as Rows does when
        // the body ends before the export; what came stays in the sink. The scanner reads only
        // ascii structure, which latin-1 decodes byte for byte, so a utf-8 character split
        // across reads is harmless.
        internal static long CopyTo(HttpClient http, Func<HttpRequestMessage> newRequest, System.IO.Stream sink)
        {
            using var request = newRequest();
            using var response = Send(http, request);
            using var source = Body(response, request);
            var scanner = new EntityScanner();
            var buffer = new byte[Chunk];
            var written = 0L;
            int read;
            while ((read = Transport(request, () => source.Read(buffer, 0, buffer.Length))) > 0)
            {
                sink.Write(buffer, 0, read);
                scanner.Feed(System.Text.Encoding.Latin1.GetString(buffer, 0, read));
                written += read;
            }
            if (!scanner.Done) throw CutShort(response);
            return written;
        }

        internal static async Task<long> CopyToAsync(HttpClient http, Func<HttpRequestMessage> newRequest, System.IO.Stream sink, CancellationToken cancellationToken)
        {
            using var request = newRequest();
            using var response = await SendAsync(http, request, cancellationToken).ConfigureAwait(false);
            using var source = await BodyAsync(response, request, cancellationToken).ConfigureAwait(false);
            var scanner = new EntityScanner();
            var buffer = new byte[Chunk];
            var written = 0L;
            int read;
            while ((read = await TransportAsync(request, cancellationToken, () => source.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken).AsTask()).ConfigureAwait(false)) > 0)
            {
                await sink.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
                scanner.Feed(System.Text.Encoding.Latin1.GetString(buffer, 0, read));
                written += read;
            }
            if (!scanner.Done) throw CutShort(response);
            return written;
        }

        /// <summary>
        /// An answer that ended before the <c>]</c> closing its <c>entities</c>: the export is
        /// complete only once that has arrived, however cleanly the body itself ended.
        /// </summary>
        private static ApiException CutShort(HttpResponseMessage response) =>
            new ApiException((int)response.StatusCode,
                "the export's answer ended before its entities did: it is incomplete, the rows read so far are not every record",
                null, ReadOnlyHeaders.Of(ApiClient.HeadersOf(response)));

        private static T Row<T>(string text, HttpResponseMessage response)
        {
            try
            {
                return Json.Deserialize<T>(text) ?? throw new JsonSerializationException("the row is null");
            }
            catch (Exception failure) when (failure is JsonException || failure is ArgumentException || failure is FormatException)
            {
                throw new ApiException((int)response.StatusCode, "an export row does not read as " + typeof(T).Name + ": " + failure.Message,
                    text, ReadOnlyHeaders.Of(ApiClient.HeadersOf(response)), failure);
            }
        }

        // through SendAsync, as every other call: a handler that overrides only SendAsync - a
        // logger, a test double - sees the synchronous export too
        private static HttpResponseMessage Send(HttpClient http, HttpRequestMessage request) =>
            Sync.Run(() => SendAsync(http, request, CancellationToken.None));

        private static async Task<HttpResponseMessage> SendAsync(HttpClient http, HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = await TransportAsync(request, cancellationToken,
                () => http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)).ConfigureAwait(false);
            if (response.IsSuccessStatusCode) return response;
            using (response)
            {
                var body = await TransportAsync(request, cancellationToken,
                    () => response.Content.ReadAsStringAsync(cancellationToken)).ConfigureAwait(false);
                throw TypedExceptions.Build(response, body);
            }
        }

        private static System.IO.Stream Body(HttpResponseMessage response, HttpRequestMessage request) =>
            Transport(request, () => response.Content.ReadAsStream());

        private static Task<System.IO.Stream> BodyAsync(HttpResponseMessage response, HttpRequestMessage request, CancellationToken cancellationToken) =>
            TransportAsync(request, cancellationToken, () => response.Content.ReadAsStreamAsync(cancellationToken));

        private static int Read(System.IO.StreamReader reader, char[] buffer, HttpRequestMessage request) =>
            Transport(request, () => reader.Read(buffer, 0, buffer.Length));

        private static Task<int> ReadAsync(System.IO.StreamReader reader, char[] buffer, HttpRequestMessage request, CancellationToken cancellationToken) =>
            TransportAsync(request, cancellationToken, () => reader.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken).AsTask());

        /// <summary>Runs one step of the exchange; no answer is an <see cref="ApiTransportException"/>.</summary>
        private static TResult Transport<TResult>(HttpRequestMessage request, Func<TResult> step)
        {
            try
            {
                return step();
            }
            catch (Exception failure) when (ApiTransportException.Covers(failure, CancellationToken.None))
            {
                throw ApiTransportException.For(request.Method, request.RequestUri, failure);
            }
        }

        private static async Task<TResult> TransportAsync<TResult>(HttpRequestMessage request, CancellationToken cancellationToken, Func<Task<TResult>> step)
        {
            try
            {
                return await step().ConfigureAwait(false);
            }
            catch (Exception failure) when (ApiTransportException.Covers(failure, cancellationToken))
            {
                throw ApiTransportException.For(request.Method, request.RequestUri, failure);
            }
        }
    }

    /// <summary>
    /// The push-fed scanner behind the streamed export: a character-level state machine that
    /// tracks strings and escapes, finds the "entities" key at object depth 1, and hands the
    /// text of one array element to the handler per complete element. Characters retained
    /// for the final slice of an in-flight element are never re-scanned (the resume offset).
    /// Without a handler it only watches for the end of <c>entities</c>: no element is retained.
    /// </summary>
    internal sealed class EntityScanner
    {
        private const string Key = "entities";
        private readonly Action<string> _handler;
        private readonly System.Text.StringBuilder _builder = new System.Text.StringBuilder();
        private bool _found;
        private bool _inString;
        private bool _escaped;
        private bool _done;
        private int _depth;
        private int _scanFrom;
        private int _elementStart = -1;
        // Locating the array is its own state machine, because `entities` is only the
        // key when it is a key, at the top level. Searching the body for the quoted text
        // - which is what this used to do - matches it wherever it appears, and then
        // streams whatever array comes next:
        // {"note": "entities", "tags": [..], "entities": [..]} and
        // {"meta": {"entities": [..]}, "entities": [..]} both yielded the decoy.
        private int _prePos;
        private bool _preInString;
        private bool _preEscaped;
        private int _preDepth;
        private int _preStringStart = -1;
        private int _preState; // 0 scanning, 1 read the key (want ':'), 2 read ':' (want '[')

        public EntityScanner(Action<string> handler = null)
        {
            _handler = handler;
        }

        /// <summary>Whether the <c>]</c> closing <c>entities</c> has been read.</summary>
        public bool Done => _done;

        private void Emit(int start, int length) => _handler?.Invoke(_builder.ToString(start, length).Trim());

        public void Feed(string chunk)
        {
            if (_done) return;
            _builder.Append(chunk);
            if (!_found)
            {
                while (_prePos < _builder.Length)
                {
                    var character = _builder[_prePos];
                    if (_preInString)
                    {
                        if (_preEscaped) _preEscaped = false;
                        else if (character == '\\') _preEscaped = true;
                        else if (character == '"')
                        {
                            _preInString = false;
                            if (_preDepth == 1 && _preState == 0
                                && _builder.ToString(_preStringStart + 1, _prePos - _preStringStart - 1) == Key)
                            {
                                _preState = 1;
                            }
                        }
                        _prePos++;
                        continue;
                    }
                    if (_preState != 0 && (character == ' ' || character == '\t'
                        || character == '\r' || character == '\n'))
                    {
                        _prePos++;
                        continue;
                    }
                    if (_preState == 1)
                    {
                        _preState = character == ':' ? 2 : 0;
                        if (_preState == 2)
                        {
                            _prePos++;
                            continue;
                        }
                    }
                    else if (_preState == 2)
                    {
                        if (character == '[')
                        {
                            _found = true;
                            _prePos++;
                            break;
                        }
                        _preState = 0;
                    }
                    if (character == '"')
                    {
                        _preInString = true;
                        _preStringStart = _prePos;
                    }
                    else if (character == '{' || character == '[') _preDepth++;
                    else if (character == '}' || character == ']') _preDepth--;
                    _prePos++;
                }
                if (!_found)
                {
                    // nothing behind the scan is needed again, except a string it is
                    // still inside - that one has to stay whole to be compared
                    var keep = _preInString ? _preStringStart : _prePos;
                    if (keep > 0)
                    {
                        _builder.Remove(0, keep);
                        _prePos -= keep;
                        if (_preInString) _preStringStart -= keep;
                    }
                    return;
                }
                _builder.Remove(0, _prePos);
                _prePos = 0;
                _scanFrom = 0;
            }
            var position = _scanFrom;
            while (position < _builder.Length)
            {
                var character = _builder[position];
                if (_inString)
                {
                    if (_escaped) _escaped = false;
                    else if (character == '\\') _escaped = true;
                    else if (character == '"') _inString = false;
                }
                else if (character == '"')
                {
                    _inString = true;
                    if (_depth == 0 && _elementStart < 0) _elementStart = position;
                }
                else if (character == '{' || character == '[')
                {
                    if (_depth == 0 && _elementStart < 0) _elementStart = position;
                    _depth++;
                }
                else if (character == '}' || character == ']')
                {
                    if (_depth == 0)
                    {
                        if (_elementStart >= 0) Emit(_elementStart, position - _elementStart);
                        _done = true;
                        return;
                    }
                    _depth--;
                    if (_depth == 0)
                    {
                        Emit(_elementStart, position + 1 - _elementStart);
                        _elementStart = -1;
                    }
                }
                else if (_depth == 0 && character == ',')
                {
                    if (_elementStart >= 0)
                    {
                        Emit(_elementStart, position - _elementStart);
                        _elementStart = -1;
                    }
                }
                else if (_depth == 0 && _elementStart < 0 && character != ' ' && character != '\t' && character != '\r' && character != '\n')
                {
                    _elementStart = position; // a bare scalar element (number, true, null)
                }
                position++;
            }
            // retain an element in flight for the final slice, never re-scan it; without a
            // handler there is no slice to take, so nothing is retained
            if (_elementStart >= 0 && _handler != null)
            {
                _builder.Remove(0, _elementStart);
            }
            else
            {
                _builder.Clear();
            }
            if (_elementStart >= 0) _elementStart = 0;
            _scanFrom = _builder.Length;
        }
    }

    /// <summary>
    /// The discriminator value a subtype stands for on the wire: what its constructor puts in
    /// <c>commandType</c>, <c>eventType</c> or <c>type</c> when the caller passes none.
    /// </summary>
    /// <remarks>
    /// The value is the one the
    /// <c>[KnownSubType]</c> attributes of its ancestors map to it, which is the mapping the
    /// client reads with. A class that several values map to (a <c>DomainNotification</c> is
    /// any of a dozen events), or none, has no default: the caller passes the value, and the
    /// base's required-property check says so when it is missing.
    /// </remarks>
    internal static class Discriminator
    {
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<Type, string> Values = new();

        /// <summary>The one value <paramref name="subtype"/>'s ancestors map to it, else null.</summary>
        internal static string ValueOf(Type subtype) => Values.GetOrAdd(subtype, Find);

        private static string Find(Type subtype)
        {
            var values = new HashSet<string>();
            for (var ancestor = subtype.BaseType; ancestor != null; ancestor = ancestor.BaseType)
            {
                foreach (var known in ancestor.GetCustomAttributes(typeof(JsonSubTypes.JsonSubtypes.KnownSubTypeAttribute), false)
                    .Cast<JsonSubTypes.JsonSubtypes.KnownSubTypeAttribute>())
                {
                    if (known.SubType == subtype && known.AssociatedValue != null) values.Add(known.AssociatedValue.ToString());
                }
            }
            return values.Count == 1 ? values.First() : null;
        }
    }

    /// <summary>The wire value of an enum member: its <c>[EnumMember]</c> value.</summary>
    internal static class EnumWire
    {
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<Enum, string> Spellings = new();

        internal static string Spell(Enum value) => Spellings.GetOrAdd(value, Find);

        private static string Find(Enum value)
        {
            var type = value.GetType();
            var name = Enum.GetName(type, value)
                ?? throw new ArgumentException(Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture)
                    + " is no member of " + type.Name, nameof(value));
            var member = type.GetField(name)?.GetCustomAttributes(typeof(System.Runtime.Serialization.EnumMemberAttribute), false)
                .OfType<System.Runtime.Serialization.EnumMemberAttribute>().FirstOrDefault();
            return member?.Value ?? name;
        }
    }
}

namespace RealtimeRegister.Model
{
    /// <summary>What a <see cref="Quote"/> is good for besides reading it.</summary>
    public static class QuoteExtensions
    {
        /// <summary>
        /// The quote's lines as a command's <c>Billables</c>, in the quote's order, to consent to
        /// its charges. Only product, action and quantity: the api refuses a command's billable
        /// with anything else. A line whose action this client does not know
        /// (<see cref="BillableAction.Unrecognized"/>) cannot be sent back and is left out; the
        /// api then asks again, it never charges more.
        /// </summary>
        /// <param name="quote">The quote, from the api's answer.</param>
        public static List<CommandBillable> ToCommandBillables(this Quote quote)
        {
            if (quote == null) throw new ArgumentNullException(nameof(quote));
            var billables = new List<CommandBillable>();
            foreach (var line in quote.Billables ?? new List<QuoteBillable>())
            {
                if (line.Action != BillableAction.Unrecognized)
                {
                    billables.Add(new CommandBillable(line.Product, line.Action, line.Quantity));
                }
            }
            return billables;
        }
    }
}

namespace RealtimeRegister
{
    /// <summary>Where a client sends its requests. Ote is the test environment, with keys of its own.</summary>
    public enum ApiEnvironment
    {
        /// <summary>The api itself.</summary>
        Production,

        /// <summary>The test environment.</summary>
        Ote,
    }

    /// <summary>
    /// The client: one property per group of operations - <see cref="Domains"/>,
    /// <see cref="Contacts"/> and the rest - over one connection pool. Build one and keep it
    /// for the life of the application; it is safe to share between threads. Dispose it to
    /// close its connections.
    /// </summary>
    /// <example>
    /// <code>
    /// using var client = new RealtimeRegisterClient(apiKey, customer: "widgets");
    /// var domain = client.Domains.GetDomain("example.com");
    /// </code>
    /// </example>
    public sealed class RealtimeRegisterClient : IDisposable
    {
        /// <summary>The deadline for a read - any GET that is not an export: one minute.</summary>
        public static readonly TimeSpan DefaultReadTimeout = TimeSpan.FromMinutes(1);

        /// <summary>
        /// The deadline for a command - POST, PUT, PATCH, DELETE: five minutes, because a
        /// command can be doing real work at a registry rather than just answering.
        /// </summary>
        public static readonly TimeSpan DefaultWriteTimeout = TimeSpan.FromMinutes(5);

        /// <summary>
        /// The deadline for an export: one hour. An export is every matching record in one
        /// answer, and how long that takes is the size of the estate, not a sign of trouble.
        /// </summary>
        public static readonly TimeSpan DefaultExportTimeout = TimeSpan.FromHours(1);

        private readonly HttpClient _http;

        /// <summary>Applies the deadline for the kind of call being made.</summary>
        /// <remarks>
        /// <c>HttpClient.Timeout</c> is one value for every request on the client, so
        /// three deadlines need a handler rather than a property. The export marks its
        /// request (<see cref="Export.Kind"/>).
        ///
        /// It is an <em>idle</em> deadline, like the other clients': it bounds the wait for
        /// the headers and then every read of the body, so an export streams for as long
        /// as the api keeps delivering. A deadline that ended when <c>SendAsync</c>
        /// returned - which is when the headers arrive - left an api that answered and then
        /// went quiet hanging the caller for good.
        /// </remarks>
        private sealed class PerKindTimeoutHandler : DelegatingHandler
        {
            private readonly TimeSpan _read;
            private readonly TimeSpan _write;
            private readonly TimeSpan _export;

            public PerKindTimeoutHandler(HttpMessageHandler inner, TimeSpan read, TimeSpan write, TimeSpan export)
                : base(inner)
            {
                _read = read;
                _write = write;
                _export = export;
            }

            private TimeSpan DeadlineFor(HttpRequestMessage request)
            {
                if (request.Method != HttpMethod.Get)
                {
                    return _write;
                }
                if (request.Options.TryGetValue(Export.Kind, out var export) && export)
                {
                    return _export;
                }
                return _read;
            }

            protected override async Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request, CancellationToken cancellationToken)
            {
                var deadline = DeadlineFor(request);
                var expiry = new CancellationTokenSource(deadline);
                try
                {
                    using var headers = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, expiry.Token);
                    var response = await base.SendAsync(request, headers.Token).ConfigureAwait(false);
                    return IdleDeadlineStream.Watch(response, expiry, deadline);
                }
                catch
                {
                    expiry.Dispose();
                    throw;
                }
            }

        }

        /// <summary>
        /// A response body under the idle deadline: the timer runs while a read waits on
        /// the api and is paused while the caller has the bytes, so a slow consumer is not a
        /// stalled api. A synchronous read observes no token, so the deadline ends a stalled
        /// one by closing the stream under it - which .NET drains for up to two seconds
        /// before cutting the connection, so a synchronous export gives up that much later.
        /// </summary>
        private sealed class IdleDeadlineStream : System.IO.Stream
        {
            private readonly System.IO.Stream _inner;
            private readonly CancellationTokenSource _expiry;
            private readonly TimeSpan _deadline;
            private readonly CancellationTokenRegistration _closing;

            private IdleDeadlineStream(System.IO.Stream inner, CancellationTokenSource expiry, TimeSpan deadline)
            {
                _inner = inner;
                _expiry = expiry;
                _deadline = deadline;
                _closing = expiry.Token.Register(inner.Dispose);
            }

            /// <summary>Puts the response's body under the deadline <paramref name="expiry"/> keeps.</summary>
            public static HttpResponseMessage Watch(HttpResponseMessage response, CancellationTokenSource expiry, TimeSpan deadline)
            {
                expiry.CancelAfter(Timeout.InfiniteTimeSpan);
                var original = response.Content;
                var watched = new StreamContent(new IdleDeadlineStream(original.ReadAsStream(), expiry, deadline));
                foreach (var header in original.Headers)
                {
                    watched.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
                response.Content = watched;
                return response;
            }

            public override int Read(byte[] buffer, int offset, int count)
            {
                _expiry.CancelAfter(_deadline);
                try
                {
                    return _inner.Read(buffer, offset, count);
                }
                catch (Exception failure) when (_expiry.IsCancellationRequested)
                {
                    throw Expired(failure);
                }
                finally
                {
                    Pause();
                }
            }

            public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
            {
                _expiry.CancelAfter(_deadline);
                try
                {
                    // the token cuts the connection at once; disposing it drains first
                    using var either = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _expiry.Token);
                    return await _inner.ReadAsync(buffer, either.Token).ConfigureAwait(false);
                }
                catch (Exception failure) when (_expiry.IsCancellationRequested)
                {
                    throw Expired(failure);
                }
                finally
                {
                    Pause();
                }
            }

            public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
                ReadAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();

            private void Pause()
            {
                if (!_expiry.IsCancellationRequested)
                {
                    _expiry.CancelAfter(Timeout.InfiniteTimeSpan);
                }
            }

            private TaskCanceledException Expired(Exception failure) =>
                new TaskCanceledException($"the api went {_deadline} without answering",
                    new TimeoutException($"the api went {_deadline} without answering", failure));

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    _closing.Dispose();
                    _inner.Dispose();
                    _expiry.Dispose();
                }
                base.Dispose(disposing);
            }

            public override bool CanRead => true;
            public override bool CanSeek => false;
            public override bool CanWrite => false;
            public override long Length => throw new NotSupportedException();
            public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
            public override void Flush() { }
            public override long Seek(long offset, System.IO.SeekOrigin origin) => throw new NotSupportedException();
            public override void SetLength(long value) => throw new NotSupportedException();
            public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        }

        /// <summary>A caller's handler, which the client sends through and leaves for its owner to dispose.</summary>
        private sealed class BorrowedHandler : DelegatingHandler
        {
            public BorrowedHandler(HttpMessageHandler inner) : base(inner) { }

            protected override void Dispose(bool disposing) { }
        }

        /// <summary>A client for one api key, and the customer it acts for.</summary>
        /// <param name="apiKey">The api key, as the api's web interface shows it.</param>
        /// <param name="customer">The customer handle the operations that act for a customer act for.</param>
        /// <param name="environment">Where the client sends its requests: production, or the test environment.</param>
        /// <param name="readTimeout">How long a read may go without an answer; <see cref="DefaultReadTimeout"/> when not given.</param>
        /// <param name="writeTimeout">How long a command may go without an answer; <see cref="DefaultWriteTimeout"/> when not given.</param>
        /// <param name="exportTimeout">How long an export may go without a byte; <see cref="DefaultExportTimeout"/> when not given.</param>
        /// <param name="cache">Where the <c>...Cached</c> methods keep their answers; an <see cref="InMemoryCache"/> of this client's own when not given.</param>
        /// <param name="middleware">Handlers every request passes, the first given seeing it first: a logger, a test double.
        /// The client owns them from here on and disposes them with itself. The deadlines sit inside them, out of their reach.</param>
        /// <param name="proxy">The proxy, in place of the system's. Not with <paramref name="handler"/>, which brings its own.</param>
        /// <param name="handler">The handler that sends the requests, in place of the client's own: from
        /// <c>IHttpMessageHandlerFactory.CreateHandler()</c>, say, to share the application's
        /// connection pool. It stays the caller's: disposing the client leaves it alone.</param>
        /// <param name="baseUrl">The api's address, in place of <paramref name="environment"/>'s: for a test server.</param>
        /// <exception cref="ArgumentException">There is no api key, it holds a control character, or both a proxy and a handler are given.</exception>
        public RealtimeRegisterClient(string apiKey, string? customer = null,
                                      ApiEnvironment environment = ApiEnvironment.Production,
                                      TimeSpan? readTimeout = null, TimeSpan? writeTimeout = null, TimeSpan? exportTimeout = null,
                                      ICacheProvider? cache = null, IEnumerable<DelegatingHandler>? middleware = null,
                                      System.Net.IWebProxy? proxy = null, HttpMessageHandler? handler = null,
                                      string? baseUrl = null)
        {
            if (string.IsNullOrEmpty(apiKey))
            {
                throw new ArgumentException("an api key is required", nameof(apiKey));
            }
            // a control character in the key would be written into the headers raw: refused
            // here, where the mistake is made
            HeaderValue.CheckApiKey(apiKey);
            if (proxy != null && handler != null)
            {
                throw new ArgumentException("a proxy and a handler: the handler brings its own proxy, set it there", nameof(proxy));
            }
            // connections are replaced every few minutes, so a long-lived client follows the
            // api to a new address
            HttpMessageHandler transport = handler != null
                ? new BorrowedHandler(handler)
                // no redirect is followed: .NET would follow a 301 or a 302 of a command as a
                // GET, the command never run, send it again on a 307, and leave the api key
                // off whatever it follows. The 3xx is the answer, and the error the call throws
                : new SocketsHttpHandler { Proxy = proxy, UseProxy = true, AllowAutoRedirect = false, PooledConnectionLifetime = TimeSpan.FromMinutes(5) };
            HttpMessageHandler chain = new PerKindTimeoutHandler(transport,
                readTimeout ?? DefaultReadTimeout, writeTimeout ?? DefaultWriteTimeout, exportTimeout ?? DefaultExportTimeout);
            foreach (var layer in Enumerable.Reverse((middleware ?? Array.Empty<DelegatingHandler>()).ToList()))
            {
                layer.InnerHandler = chain;
                chain = layer;
            }
            // the handler above carries the real deadline; HttpClient.Timeout must not fire first
            _http = new HttpClient(chain) { Timeout = Timeout.InfiniteTimeSpan };
            // every path starts with a slash of its own, so one on the end of the url would
            // send the request to `//domains`, which an api answers 404
            BaseUrl = (baseUrl ?? (environment == ApiEnvironment.Ote
                ? "https://api.yoursrs-ote.com/v2"
                : "https://api.yoursrs.com/v2")).TrimEnd('/');
            Customer = customer;
            var client = new ApiClient(_http, BaseUrl, "ApiKey " + apiKey);
            var answers = cache ?? new InMemoryCache();
            Acme = new Api.AcmeApi(client, customer, answers);
            Brands = new Api.BrandsApi(client, customer, answers);
            Contacts = new Api.ContactsApi(client, customer, answers);
            Dns = new Api.DnsApi(client, customer, answers);
            Domains = new Api.DomainsApi(client, customer, answers);
            Financial = new Api.FinancialApi(client, customer, answers);
            Hosts = new Api.HostsApi(client, customer, answers);
            Notifications = new Api.NotificationsApi(client, customer, answers);
            Processes = new Api.ProcessesApi(client, customer, answers);
            Providers = new Api.ProvidersApi(client, customer, answers);
            Sitelock = new Api.SitelockApi(client, customer, answers);
            Ssl = new Api.SslApi(client, customer, answers);
        }

        /// <summary>The address the client sends its requests to.</summary>
        public string BaseUrl { get; }

        /// <summary>The customer the operations that act for a customer act for; null when the client was built without one.</summary>
        public string? Customer { get; }

        /// <summary>The Acme operations.</summary>
        public Api.IAcmeApi Acme { get; }

        /// <summary>The Brands operations.</summary>
        public Api.IBrandsApi Brands { get; }

        /// <summary>The Contacts operations.</summary>
        public Api.IContactsApi Contacts { get; }

        /// <summary>The Dns operations.</summary>
        public Api.IDnsApi Dns { get; }

        /// <summary>The Domains operations.</summary>
        public Api.IDomainsApi Domains { get; }

        /// <summary>The Financial operations.</summary>
        public Api.IFinancialApi Financial { get; }

        /// <summary>The Hosts operations.</summary>
        public Api.IHostsApi Hosts { get; }

        /// <summary>The Notifications operations.</summary>
        public Api.INotificationsApi Notifications { get; }

        /// <summary>The Processes operations.</summary>
        public Api.IProcessesApi Processes { get; }

        /// <summary>The Providers operations.</summary>
        public Api.IProvidersApi Providers { get; }

        /// <summary>The Sitelock operations.</summary>
        public Api.ISitelockApi Sitelock { get; }

        /// <summary>The Ssl operations.</summary>
        public Api.ISslApi Ssl { get; }

        /// <summary>Closes the client's connections. A handler given to it stays open.</summary>
        public void Dispose() => _http.Dispose();
    }
}
