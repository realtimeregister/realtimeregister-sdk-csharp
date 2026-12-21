/*
 * Realtime Register API: the .NET client
 *
 * API version 2.18.0
 */


using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using System.ComponentModel.DataAnnotations;
using FileParameter = RealtimeRegister.Client.FileParameter;
using OpenAPIDateConverter = RealtimeRegister.Client.OpenAPIDateConverter;

namespace RealtimeRegister.Model
{
    /// <summary>
    /// The fields listHosts filters on, one field handle per field. A handle makes the conditions the listing's <c>filter</c> takes, with a method per operator its type allows; conditions on the same field may repeat.
    /// </summary>
    /// <remarks>
    /// The field handles of <c>ListHosts</c>'s <c>filter</c>
    /// (<c>HostFilter.Field.Method(value)</c>), for that listing and no other; a name only
    /// known as text goes through <see cref="Field(string)"/>. Not a model: nothing to
    /// construct, nothing serialized.
    /// </remarks>
    public sealed class HostFilter
    {
        private HostFilter() { }

        /// <summary><c>hostName</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<HostFilter> HostName = new("hostName");

        /// <summary><c>domain</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<HostFilter> Domain = new("domain");

        /// <summary><c>createdDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<HostFilter> CreatedDate = new("createdDate");

        /// <summary><c>updatedDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<HostFilter> UpdatedDate = new("updatedDate");

        /// <summary>
        /// A text handle for a name only known as text. The name must be ASCII letters only
        /// (the filter parameter's pattern).
        /// </summary>
        /// <exception cref="ArgumentException">The name is not ASCII letters only.</exception>
        public static RealtimeRegister.Client.TextField<HostFilter> Field(string name) => new(name);
    }

}
