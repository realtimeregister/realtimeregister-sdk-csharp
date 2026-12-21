/*
 * Realtime Register API: the .NET client
 *
 * API version 2.18.0
 */

using System.Collections.Generic;

namespace RealtimeRegister.Client
{
    /// <summary>What a request carries besides its method and path.</summary>
    internal sealed class RequestOptions
    {
        /// <summary>The values of the path's <c>{name}</c> placeholders, unescaped.</summary>
        public Dictionary<string, string> PathParameters { get; } = new Dictionary<string, string>();

        /// <summary>The query, in order, a key with one or more values.</summary>
        public Multimap<string, string> QueryParameters { get; } = new Multimap<string, string>();

        /// <summary>The headers, a name with one or more values.</summary>
        public Multimap<string, string> HeaderParameters { get; } = new Multimap<string, string>();

        /// <summary>The json body, or null for none.</summary>
        public object? Data { get; set; }
    }
}
