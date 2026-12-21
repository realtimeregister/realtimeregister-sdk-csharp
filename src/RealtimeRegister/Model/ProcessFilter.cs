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
    /// The fields listProcesses filters on, one field handle per field. A handle makes the conditions the listing's <c>filter</c> takes, with a method per operator its type allows; conditions on the same field may repeat.
    /// </summary>
    /// <remarks>
    /// The field handles of <c>ListProcesses</c>'s <c>filter</c>
    /// (<c>ProcessFilter.Field.Method(value)</c>), for that listing and no other; a name only
    /// known as text goes through <see cref="Field(string)"/>. Not a model: nothing to
    /// construct, nothing serialized.
    /// </remarks>
    public sealed class ProcessFilter
    {
        private ProcessFilter() { }

        /// <summary><c>status</c>, an enum value. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.EnumField<ProcessStatus, ProcessFilter> Status = new("status");

        /// <summary><c>statusDetail</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<ProcessFilter> StatusDetail = new("statusDetail");

        /// <summary><c>id</c>, an integer. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.NumberField<long, ProcessFilter> Id = new("id");

        /// <summary><c>createdDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<ProcessFilter> CreatedDate = new("createdDate");

        /// <summary><c>updatedDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<ProcessFilter> UpdatedDate = new("updatedDate");

        /// <summary><c>startedDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<ProcessFilter> StartedDate = new("startedDate");

        /// <summary><c>error</c>, a string.</summary>
        public static readonly RealtimeRegister.Client.TextField<ProcessFilter> Error = new("error");

        /// <summary><c>type</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<ProcessFilter> Type = new("type");

        /// <summary><c>action</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<ProcessFilter> Action = new("action");

        /// <summary><c>identifier</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<ProcessFilter> Identifier = new("identifier");

        /// <summary><c>userLogin</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<ProcessFilter> UserLogin = new("userLogin");

        /// <summary><c>accountLogin</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<ProcessFilter> AccountLogin = new("accountLogin");

        /// <summary><c>billableAction</c>, a string.</summary>
        public static readonly RealtimeRegister.Client.TextField<ProcessFilter> BillableAction = new("billableAction");

        /// <summary><c>billableProduct</c>, a string.</summary>
        public static readonly RealtimeRegister.Client.TextField<ProcessFilter> BillableProduct = new("billableProduct");

        /// <summary><c>billableProvider</c>, a string.</summary>
        public static readonly RealtimeRegister.Client.TextField<ProcessFilter> BillableProvider = new("billableProvider");

        /// <summary><c>billableQuantity</c>, an integer.</summary>
        public static readonly RealtimeRegister.Client.NumberField<int, ProcessFilter> BillableQuantity = new("billableQuantity");

        /// <summary><c>refunded</c>, a boolean. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.BooleanField<ProcessFilter> Refunded = new("refunded");

        /// <summary><c>detailStatus</c>, an enum value. One of <c>SSL_REQUIRES_ATTENTION</c>.</summary>
        public static readonly RealtimeRegister.Client.EnumField<string, ProcessFilter> DetailStatus = new("detailStatus");

        /// <summary>
        /// A text handle for a name only known as text. The name must be ASCII letters only
        /// (the filter parameter's pattern).
        /// </summary>
        /// <exception cref="ArgumentException">The name is not ASCII letters only.</exception>
        public static RealtimeRegister.Client.TextField<ProcessFilter> Field(string name) => new(name);
    }

}
