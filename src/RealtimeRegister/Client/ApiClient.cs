/*
 * Realtime Register API: the .NET client
 *
 * API version 2.18.0
 */

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace RealtimeRegister.Client
{
    /// <summary>
    /// The client's json: its own settings every time, never the process-wide
    /// <c>JsonConvert.DefaultSettings</c> an application may have set for its own use.
    /// </summary>
    /// <remarks>
    /// Dates are not parsed while reading: a typed date member is read by its converter, and a
    /// string or a free-form member keeps the text the api sent instead of a date shifted to
    /// the machine's offset.
    /// </remarks>
    internal static class Json
    {
        internal static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            // the generated models hide their parameterless constructors
            ConstructorHandling = ConstructorHandling.AllowNonPublicDefaultConstructor,
            ContractResolver = new DefaultContractResolver
            {
                NamingStrategy = new CamelCaseNamingStrategy { OverrideSpecifiedNames = false },
            },
            DateParseHandling = DateParseHandling.None,
            // text after the document is no answer this client can read
            CheckAdditionalContent = true,
        };

        private static JsonSerializer Serializer() => JsonSerializer.Create(Settings);

        internal static string Serialize(object? value)
        {
            using var writer = new StringWriter(new StringBuilder(256), CultureInfo.InvariantCulture);
            Serializer().Serialize(writer, value);
            return writer.ToString();
        }

        internal static T Deserialize<T>(string text) => (T)Deserialize(text, typeof(T))!;

        internal static object? Deserialize(string text, Type type)
        {
            using var reader = new JsonTextReader(new StringReader(text));
            return Serializer().Deserialize(reader, type);
        }

        /// <summary>A json object, its date-looking strings kept as text.</summary>
        internal static JObject ParseObject(string text)
        {
            using var reader = new JsonTextReader(new StringReader(text)) { DateParseHandling = DateParseHandling.None };
            return JObject.Load(reader);
        }

        internal static object? ToObject(JToken token, Type type) => token.ToObject(type, Serializer());
    }

    /// <summary>Builds the requests of one client and sends them through its handlers.</summary>
    /// <remarks>
    /// A command is sent once: the HTTP stack may replay a read, never a command. .NET's
    /// connection pool resends a request whose pooled connection failed before any byte of
    /// the answer came back - up to three more times - unless the request had a body, which it
    /// never replays. A DELETE (and a POST without a body) has none, so a <c>CancelProcess</c>
    /// or <c>DeleteDomain</c> whose answer was lost reached the api four times, although the
    /// api may have acted on the first (there is no idempotency key). An empty body -
    /// <c>Content-Length: 0</c> on the wire - takes it off that path, the same one a POST with
    /// a body is on. GET and HEAD keep the replay.
    /// </remarks>
    internal sealed class ApiClient
    {
        private const string UserAgent = "rtr-csharp/0.1.0";

        private readonly HttpClient _http;
        private readonly string _authorization;

        internal ApiClient(HttpClient http, string baseUrl, string authorization)
        {
            _http = http;
            BaseUrl = baseUrl;
            _authorization = authorization;
        }

        /// <summary>The api's address, without a trailing slash.</summary>
        internal string BaseUrl { get; }

        /// <summary>The client's handlers, for the export, which streams its answer.</summary>
        internal HttpClient Http => _http;

        /// <summary>The request for <paramref name="path"/>: its placeholders filled in, the query and the headers.</summary>
        internal HttpRequestMessage NewRequest(HttpMethod method, string path, RequestOptions options)
        {
            foreach (var parameter in options.PathParameters)
            {
                path = path.Replace("{" + parameter.Key + "}", PathSegment.Escape(parameter.Key, parameter.Value));
            }
            var url = new StringBuilder(BaseUrl).Append(path);
            var separator = '?';
            foreach (var parameter in options.QueryParameters)
            {
                foreach (var value in parameter.Value)
                {
                    // the key as given: a filter's `field:op` is checked where it is built
                    url.Append(separator).Append(parameter.Key).Append('=').Append(Uri.EscapeDataString(value));
                    separator = '&';
                }
            }
            var request = new HttpRequestMessage(method, url.ToString());
            // TryAddWithoutValidation writes a value raw, so a control character - a CR or LF
            // that would end the header and start another - is refused first: in a header
            // parameter here, in the api key when the client was built (the User-Agent is a
            // constant)
            request.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
            request.Headers.TryAddWithoutValidation("Authorization", _authorization);
            foreach (var header in options.HeaderParameters)
            {
                foreach (var value in header.Value)
                {
                    HeaderValue.Check(header.Key, value);
                    request.Headers.TryAddWithoutValidation(header.Key, value);
                }
            }
            if (options.Data != null)
            {
                request.Content = new StringContent(Json.Serialize(options.Data), new UTF8Encoding(false), "application/json");
            }
            else if (method != HttpMethod.Get && method != HttpMethod.Head)
            {
                // a command is sent once (see the remarks)
                request.Content = new ByteArrayContent(Array.Empty<byte>());
            }
            return request;
        }

        /// <summary>Sends a request and reads its answer, blocking the caller.</summary>
        internal ApiResponse<T> Send<T>(string method, string path, RequestOptions options) =>
            Sync.Run(() => SendAsync<T>(method, path, options, CancellationToken.None));

        /// <summary>
        /// Sends a request and reads its answer. An error status comes back as a response for
        /// the caller to raise; no answer at all is an <see cref="ApiTransportException"/>.
        /// </summary>
        internal async Task<ApiResponse<T>> SendAsync<T>(string method, string path, RequestOptions options, CancellationToken cancellationToken)
        {
            using var request = NewRequest(new HttpMethod(method), path, options);
            try
            {
                using var response = await _http.SendAsync(request, cancellationToken).ConfigureAwait(false);
                var raw = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    return new ApiResponse<T>(response.StatusCode, HeadersOf(response), default!, raw);
                }
                T data;
                try
                {
                    data = typeof(T) == typeof(byte[])
                        ? (T)(object)await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false)
                        : Json.Deserialize<T>(raw);
                }
                catch (Exception e) when (e is not OperationCanceledException && !ApiTransportException.Covers(e, cancellationToken))
                {
                    throw UnreadableAnswer(response, raw, e);
                }
                return new ApiResponse<T>(response.StatusCode, HeadersOf(response), data, raw);
            }
            // no answer - a connection that failed, a deadline that ran out - is an
            // ApiTransportException; a cancellation the caller asked for stays the
            // OperationCanceledException .NET raises for it
            catch (Exception failure) when (ApiTransportException.Covers(failure, cancellationToken))
            {
                throw ApiTransportException.For(request.Method, request.RequestUri, failure);
            }
        }

        /// <summary>A response's headers and its content's, by name case-insensitively.</summary>
        internal static Multimap<string, string> HeadersOf(HttpResponseMessage response)
        {
            var headers = new Multimap<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var header in response.Headers) headers.Add(header.Key, ClientUtils.ParameterToString(header.Value));
            foreach (var header in response.Content.Headers) headers.Add(header.Key, ClientUtils.ParameterToString(header.Value));
            return headers;
        }

        /// <summary>
        /// The exception for a success status whose body the client could not read: the
        /// status the api sent, its headers - so <see cref="ApiException.ProcessId"/> carries
        /// the X-Process-Id - and the raw body on <see cref="ApiException.Body"/>.
        /// </summary>
        /// <remarks>
        /// The status is the api's own, not one the client makes up: the api did answer 2xx,
        /// so a command it carried out shows as carried out and is not retried as a server
        /// error. The message says the answer could not be read, and why.
        /// </remarks>
        private static ApiException UnreadableAnswer(HttpResponseMessage response, string raw, Exception cause)
        {
            var headers = HeadersOf(response);
            var status = (int)response.StatusCode;
            var processId = ProcessResponse.ProcessIdOf(headers);
            var message = $"The api answered {status} {response.ReasonPhrase}".TrimEnd()
                + ", but the client could not read the answer: " + cause.Message
                + (processId is { } id
                    ? $" The api did take the request, as process {id}: look the process up rather than send the request again."
                    : "");
            return new ApiException(status, message, raw, ReadOnlyHeaders.Of(headers), cause);
        }
    }

    /// <summary>The synchronous methods: the asynchronous call, waited for.</summary>
    internal static class Sync
    {
        /// <summary>
        /// Runs <paramref name="call"/> on the thread pool and waits for it. Off the caller's
        /// <c>SynchronizationContext</c>: a handler or cache that awaits without
        /// <c>ConfigureAwait(false)</c> would otherwise wait for the very thread this blocks.
        /// </summary>
        internal static T Run<T>(Func<Task<T>> call) => Task.Run(call).GetAwaiter().GetResult();
    }
}
