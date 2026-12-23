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
    /// The fields listSiteLockSites filters on, one field handle per field. A handle makes the conditions the listing's <c>filter</c> takes, with a method per operator its type allows; conditions on the same field may repeat.
    /// </summary>
    /// <remarks>
    /// The field handles of <c>ListSiteLockSites</c>'s <c>filter</c>
    /// (<c>SiteLockSiteFilter.Field.Method(value)</c>), for that listing and no other; a name only
    /// known as text goes through <see cref="Field(string)"/>. Not a model: nothing to
    /// construct, nothing serialized.
    /// </remarks>
    public sealed class SiteLockSiteFilter
    {
        private SiteLockSiteFilter() { }

        /// <summary><c>domainName</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<SiteLockSiteFilter> DomainName = new("domainName");

        /// <summary><c>createdDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<SiteLockSiteFilter> CreatedDate = new("createdDate");

        /// <summary><c>updatedDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<SiteLockSiteFilter> UpdatedDate = new("updatedDate");

        /// <summary><c>renewalDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<SiteLockSiteFilter> RenewalDate = new("renewalDate");

        /// <summary><c>account</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<SiteLockSiteFilter> Account = new("account");

        /// <summary><c>plan</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<SiteLockSiteFilter> Plan = new("plan");

        /// <summary><c>addOnId</c>, a list of values, each an integer. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.NumberField<long, SiteLockSiteFilter> AddOnId = new("addOnId");

        /// <summary><c>addOnRenewalDate</c>, a list of values, each a timestamp. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.TimeField<SiteLockSiteFilter> AddOnRenewalDate = new("addOnRenewalDate");

        /// <summary><c>addOnProduct</c>, a string.</summary>
        public static readonly RealtimeRegister.Client.TextField<SiteLockSiteFilter> AddOnProduct = new("addOnProduct");

        /// <summary>
        /// A text handle for a name only known as text. The name must be ASCII letters only
        /// (the filter parameter's pattern).
        /// </summary>
        /// <exception cref="ArgumentException">The name is not ASCII letters only.</exception>
        public static RealtimeRegister.Client.TextField<SiteLockSiteFilter> Field(string name) => new(name);
    }

}
