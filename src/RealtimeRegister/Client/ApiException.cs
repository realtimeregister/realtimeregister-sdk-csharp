/*
 * Realtime Register API: the .NET client
 *
 * API version 2.18.1
 */


using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;

namespace RealtimeRegister.Client
{
    /// <summary>
    /// A call that failed. The api answered with an error status - the subclass named after
    /// the api's error type when the body says which, <see cref="DiscriminatedApiException"/>
    /// for one this client does not know - or with an answer this client could not read; or it
    /// did not answer at all, which is an <see cref="ApiTransportException"/>.
    /// </summary>
    public class ApiException : Exception
    {
        /// <summary>A failed call, with no more said about it.</summary>
        public ApiException() : this(null, null) { }

        /// <summary>A failed call, and why.</summary>
        /// <param name="message">What went wrong.</param>
        public ApiException(string? message) : this(message, null) { }

        /// <summary>A failed call, and what made it fail.</summary>
        /// <param name="message">What went wrong.</param>
        /// <param name="innerException">What made it fail.</param>
        public ApiException(string? message, Exception? innerException) : base(message, innerException)
        {
            Headers = ReadOnlyHeaders.Empty;
        }

        /// <summary>A call the api answered with <paramref name="statusCode"/>.</summary>
        /// <param name="statusCode">The status the api answered with.</param>
        /// <param name="message">What went wrong.</param>
        /// <param name="body">The body as the api sent it, if any.</param>
        /// <param name="headers">The response's headers, if any.</param>
        /// <param name="innerException">What made the call fail, if anything did besides the answer.</param>
        public ApiException(int statusCode, string? message, string? body = null,
                            IReadOnlyDictionary<string, IReadOnlyList<string>>? headers = null,
                            Exception? innerException = null)
            : base(message, innerException)
        {
            StatusCode = (HttpStatusCode)statusCode;
            Body = body;
            Headers = headers ?? ReadOnlyHeaders.Empty;
            ProcessId = ProcessResponse.ProcessIdOf(Headers);
        }

        /// <summary>
        /// The HTTP status the api answered with; null when it did not answer
        /// (<see cref="ApiTransportException"/>).
        /// </summary>
        public HttpStatusCode? StatusCode { get; }

        /// <summary>The body as the api sent it; null when there was none.</summary>
        public string? Body { get; }

        /// <summary>The response's headers, looked up by name case-insensitively; empty when there was no answer.</summary>
        public IReadOnlyDictionary<string, IReadOnlyList<string>> Headers { get; }

        /// <summary>
        /// The process the failed call belongs to, from the answer's <c>X-Process-Id</c>: look it
        /// up with <c>GetProcess</c>, or quote it to support. Whether an error carries one
        /// depends on how far into the api the request got, not on its status: null when the
        /// api failed before it started a process.
        /// </summary>
        public long? ProcessId { get; }
    }

    /// <summary>
    /// A call that got no answer: the connection failed, or the api went longer than the
    /// client's deadline without answering. The api may still have acted on a command, so
    /// look its process up before sending it again. <see cref="Exception.InnerException"/> is
    /// what .NET reported. A cancellation the caller asked for is not one of these: it stays
    /// the <see cref="OperationCanceledException"/> .NET raises for it.
    /// </summary>
    public class ApiTransportException : ApiException
    {
        /// <summary>A call that got no answer.</summary>
        public ApiTransportException() { }

        /// <summary>A call that got no answer, and why.</summary>
        /// <param name="message">What went wrong.</param>
        public ApiTransportException(string? message) : base(message) { }

        /// <summary>A call that got no answer, and what .NET reported.</summary>
        /// <param name="message">What went wrong.</param>
        /// <param name="innerException">What .NET reported.</param>
        public ApiTransportException(string? message, Exception? innerException) : base(message, innerException) { }

        /// <summary>Whether <paramref name="failure"/> means no answer, rather than a cancellation the caller asked for.</summary>
        internal static bool Covers(Exception failure, System.Threading.CancellationToken cancellationToken) => failure switch
        {
            ApiException => false,
            OperationCanceledException => !cancellationToken.IsCancellationRequested,
            HttpRequestException => true,
            System.IO.IOException => true,
            _ => false,
        };

        /// <summary>The exception for a request that got no answer.</summary>
        internal static ApiTransportException For(HttpMethod method, Uri? uri, Exception failure)
        {
            var what = failure is OperationCanceledException
                ? "timed out: the api did not answer within the client's deadline"
                : "the api could not be reached: " + failure.Message;
            return new ApiTransportException($"{method} {uri?.AbsolutePath} {what}", failure);
        }
    }
}
