/*
 * Realtime Register API: the .NET client
 *
 * API version 2.18.0
 */


using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace RealtimeRegister.Client
{
    /// <summary>
    /// A response as the api sent it: the status, the headers and the body, decoded.
    /// </summary>
    /// <typeparam name="T">The type the body decodes to.</typeparam>
    public sealed class ApiResponse<T>
    {
        private readonly Multimap<string, string> _headers;

        internal ApiResponse(HttpStatusCode statusCode, Multimap<string, string> headers, T data, string rawContent)
        {
            StatusCode = statusCode;
            _headers = headers ?? new Multimap<string, string>();
            Headers = ReadOnlyHeaders.Of(_headers);
            Data = data;
            RawContent = rawContent;
        }

        /// <summary>A response, for a fake of an api interface; the client builds its own.</summary>
        /// <param name="statusCode">The status.</param>
        /// <param name="data">The body, decoded.</param>
        /// <param name="headers">The headers, if any.</param>
        /// <param name="rawContent">The body as text, if any.</param>
        public ApiResponse(HttpStatusCode statusCode, T data, IReadOnlyDictionary<string, IReadOnlyList<string>>? headers = null, string? rawContent = null)
        {
            StatusCode = statusCode;
            _headers = new Multimap<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var header in headers ?? ReadOnlyHeaders.Empty)
            {
                foreach (var value in header.Value) _headers.Add(header.Key, value);
            }
            Headers = ReadOnlyHeaders.Of(_headers);
            Data = data;
            RawContent = rawContent ?? "";
        }

        /// <summary>The HTTP status the api answered with.</summary>
        public HttpStatusCode StatusCode { get; }

        /// <summary>The response's headers, looked up by name case-insensitively.</summary>
        public IReadOnlyDictionary<string, IReadOnlyList<string>> Headers { get; }

        /// <summary>The body, decoded.</summary>
        public T Data { get; }

        /// <summary>The body as the api sent it.</summary>
        public string RawContent { get; }
    }

    /// <summary>Headers as a caller reads them: by name, case-insensitively, read-only.</summary>
    internal static class ReadOnlyHeaders
    {
        internal static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> Empty =
            new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase);

        internal static IReadOnlyDictionary<string, IReadOnlyList<string>> Of(IEnumerable<KeyValuePair<string, IList<string>>> headers)
        {
            if (headers == null) return Empty;
            var map = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase);
            foreach (var header in headers)
            {
                map[header.Key] = map.TryGetValue(header.Key, out var known)
                    ? known.Concat(header.Value).ToList()
                    : header.Value.ToList();
            }
            return map;
        }
    }
}
