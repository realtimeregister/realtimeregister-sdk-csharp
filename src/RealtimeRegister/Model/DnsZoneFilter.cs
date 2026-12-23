/*
 * Realtime Register API: the .NET client
 *
 * API version 2.18.1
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
    /// The fields listDnsZones filters on, one field handle per field. A handle makes the conditions the listing's <c>filter</c> takes, with a method per operator its type allows; conditions on the same field may repeat.
    /// </summary>
    /// <remarks>
    /// The field handles of <c>ListDnsZones</c>'s <c>filter</c>
    /// (<c>DnsZoneFilter.Field.Method(value)</c>), for that listing and no other; a name only
    /// known as text goes through <see cref="Field(string)"/>. Not a model: nothing to
    /// construct, nothing serialized.
    /// </remarks>
    public sealed class DnsZoneFilter
    {
        private DnsZoneFilter() { }

        /// <summary><c>id</c>, an integer. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.NumberField<long, DnsZoneFilter> Id = new("id");

        /// <summary><c>name</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<DnsZoneFilter> Name = new("name");

        /// <summary><c>createdDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<DnsZoneFilter> CreatedDate = new("createdDate");

        /// <summary><c>updatedDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<DnsZoneFilter> UpdatedDate = new("updatedDate");

        /// <summary><c>deletionDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<DnsZoneFilter> DeletionDate = new("deletionDate");

        /// <summary><c>service</c>, an enum value. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.EnumField<DnsService, DnsZoneFilter> Service = new("service");

        /// <summary><c>template</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<DnsZoneFilter> Template = new("template");

        /// <summary><c>master</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<DnsZoneFilter> Master = new("master");

        /// <summary><c>dnssec</c>, a boolean. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.BooleanField<DnsZoneFilter> Dnssec = new("dnssec");

        /// <summary><c>ns</c>, a list of values, each a string. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.TextField<DnsZoneFilter> Ns = new("ns");

        /// <summary><c>managed</c>, a boolean. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.BooleanField<DnsZoneFilter> Managed = new("managed");

        /// <summary><c>content</c>, a list of values, each a string. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.TextField<DnsZoneFilter> Content = new("content");

        /// <summary><c>publicKey</c>, a list of values, each a string. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.TextField<DnsZoneFilter> PublicKey = new("publicKey");

        /// <summary>
        /// A text handle for a name only known as text. The name must be ASCII letters only
        /// (the filter parameter's pattern).
        /// </summary>
        /// <exception cref="ArgumentException">The name is not ASCII letters only.</exception>
        public static RealtimeRegister.Client.TextField<DnsZoneFilter> Field(string name) => new(name);
    }

}
