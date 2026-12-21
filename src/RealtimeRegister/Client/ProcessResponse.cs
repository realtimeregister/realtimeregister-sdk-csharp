// What the plain method of a command that starts a process returns.

using System;
using System.Globalization;
using System.Linq;
using System.Net;

namespace RealtimeRegister.Client
{
    /// <summary>
    /// What a command that starts a process hands back: the process it started, and
    /// whether the api answered 202 (it accepted the command and a notification follows).
    /// Bodiless commands return this; commands that
    /// answer with a model return <see cref="ProcessResponse{T}"/>, which adds the model.
    /// </summary>
    /// <remarks>
    /// The split is the one between Task and Task&lt;T&gt;: code that only records process ids
    /// can take any of them. The status code and the raw headers stay on the
    /// <c>*WithHttpInfo</c> variants. The header is read by one rule, here and on
    /// <see cref="ApiException.ProcessId"/>: the name in any case, its first value up to the
    /// first comma, ASCII whitespace trimmed, then one or more ASCII digits that fit a
    /// <c>long</c> - anything else is null, never an exception.
    /// </remarks>
    public class ProcessResponse
    {
        /// <summary>Normally built by the client; public for tests and fakes of the api interfaces.</summary>
        public ProcessResponse(long? processId, bool isAsync)
        {
            ProcessId = processId;
            IsAsync = isAsync;
        }

        /// <summary>
        /// The X-Process-Id header: the process this call started. It is what ties the
        /// notifications about it, and GET /processes/{processId}, to this call. Null when
        /// the api sent none.
        /// </summary>
        public long? ProcessId { get; }

        /// <summary>
        /// True when the api answered 202: it accepted the command and a notification follows.
        /// False on any other 2xx - which does not promise that the process has completed:
        /// some commands answer 200 while their process still runs.
        /// </summary>
        public bool IsAsync { get; }

        /// <summary>
        /// Reads X-Process-Id off a response's headers by the rule in the remarks above.
        /// Matched case-insensitively - the headers keep the spelling they came with - and
        /// null when absent or unreadable, so "no process" never reads as process 0.
        /// </summary>
        internal static long? ProcessIdOf(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<string, System.Collections.Generic.IReadOnlyList<string>>>? headers) =>
            headers == null ? null : ProcessIdOf(headers.Select(header => new System.Collections.Generic.KeyValuePair<string, System.Collections.Generic.IList<string>>(header.Key, header.Value.ToList())));

        internal static long? ProcessIdOf(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<string, System.Collections.Generic.IList<string>>>? headers)
        {
            if (headers == null) return null;
            foreach (var header in headers)
            {
                if (!string.Equals(header.Key, "X-Process-Id", StringComparison.OrdinalIgnoreCase)) continue;
                // the client hands a repeated header over comma-joined: the first value is
                // the text up to the first comma
                var value = header.Value?.FirstOrDefault();
                if (value == null) return null;
                var comma = value.IndexOf(',');
                var digits = (comma < 0 ? value : value.Substring(0, comma)).Trim(AsciiWhitespace);
                if (digits.Length == 0) return null;
                foreach (var c in digits)
                {
                    if (c < '0' || c > '9') return null;
                }
                // ascii digits only, so the one failure left is a value beyond long.MaxValue
                return long.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var id) ? id : (long?)null;
            }
            return null;
        }

        private static readonly char[] AsciiWhitespace = { ' ', '\t', '\n', '\r', '\f', '\v' };

        internal static ProcessResponse Of<T>(ApiResponse<T> response) =>
            new ProcessResponse(ProcessIdOf(response.Headers), response.StatusCode == HttpStatusCode.Accepted);

        internal static ProcessResponse<T> WithResult<T>(ApiResponse<T> response) =>
            new ProcessResponse<T>(ProcessIdOf(response.Headers), response.StatusCode == HttpStatusCode.Accepted, response.Data);
    }

    /// <summary>
    /// A <see cref="ProcessResponse"/> of a command that answers with a model: the process,
    /// and the decoded body on <see cref="Result"/>.
    /// </summary>
    public class ProcessResponse<T> : ProcessResponse
    {
        /// <summary>Normally built by the client; public for tests and fakes of the api interfaces.</summary>
        public ProcessResponse(long? processId, bool isAsync, T result) : base(processId, isAsync)
        {
            Result = result;
        }

        /// <summary>
        /// The decoded body. Null when the status carried none although the operation
        /// declares one, which is a command that succeeded, not an error. Such an
        /// operation says so in its signature: ProcessResponse&lt;T?&gt;.
        /// </summary>
        public T Result { get; }
    }
}
