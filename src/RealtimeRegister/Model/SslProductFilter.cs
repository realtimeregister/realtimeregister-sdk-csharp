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
    /// The fields listSslProducts filters on, one field handle per field. A handle makes the conditions the listing's <c>filter</c> takes, with a method per operator its type allows; conditions on the same field may repeat.
    /// </summary>
    /// <remarks>
    /// The field handles of <c>ListSslProducts</c>'s <c>filter</c>
    /// (<c>SslProductFilter.Field.Method(value)</c>), for that listing and no other; a name only
    /// known as text goes through <see cref="Field(string)"/>. Not a model: nothing to
    /// construct, nothing serialized.
    /// </remarks>
    public sealed class SslProductFilter
    {
        private SslProductFilter() { }

        /// <summary><c>product</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<SslProductFilter> Product = new("product");

        /// <summary><c>brand</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<SslProductFilter> Brand = new("brand");

        /// <summary><c>name</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<SslProductFilter> Name = new("name");

        /// <summary><c>validationType</c>, an enum value. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.EnumField<SslValidationType, SslProductFilter> ValidationType = new("validationType");

        /// <summary><c>certificateType</c>, an enum value. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.EnumField<CertificateType, SslProductFilter> CertificateType = new("certificateType");

        /// <summary><c>features</c>, a list of values, each an enum value. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.EnumField<SslProductFeature, SslProductFilter> Features = new("features");

        /// <summary><c>periods</c>, a list of values, each an integer. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.NumberField<int, SslProductFilter> Periods = new("periods");

        /// <summary><c>renewFrom</c>, a list of values, each a string. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.TextField<SslProductFilter> RenewFrom = new("renewFrom");

        /// <summary><c>warranty</c>, an integer. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.NumberField<long, SslProductFilter> Warranty = new("warranty");

        /// <summary><c>issueTime</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<SslProductFilter> IssueTime = new("issueTime");

        /// <summary><c>includedDomains</c>, an integer. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.NumberField<long, SslProductFilter> IncludedDomains = new("includedDomains");

        /// <summary><c>maxDomains</c>, an integer. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.NumberField<long, SslProductFilter> MaxDomains = new("maxDomains");

        /// <summary>
        /// A text handle for a name only known as text. The name must be ASCII letters only
        /// (the filter parameter's pattern).
        /// </summary>
        /// <exception cref="ArgumentException">The name is not ASCII letters only.</exception>
        public static RealtimeRegister.Client.TextField<SslProductFilter> Field(string name) => new(name);
    }

}
