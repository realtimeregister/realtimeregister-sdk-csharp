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
    /// The fields listDomains filters on, one field handle per field. A handle makes the conditions the listing's <c>filter</c> takes, with a method per operator its type allows; conditions on the same field may repeat.
    /// </summary>
    /// <remarks>
    /// The field handles of <c>ListDomains</c>'s <c>filter</c>
    /// (<c>DomainFilter.Field.Method(value)</c>), for that listing and no other; a name only
    /// known as text goes through <see cref="Field(string)"/>. Not a model: nothing to
    /// construct, nothing serialized.
    /// </remarks>
    public sealed class DomainFilter
    {
        private DomainFilter() { }

        /// <summary><c>domainName</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<DomainFilter> DomainName = new("domainName");

        /// <summary><c>createdDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<DomainFilter> CreatedDate = new("createdDate");

        /// <summary><c>updatedDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<DomainFilter> UpdatedDate = new("updatedDate");

        /// <summary><c>expiryDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<DomainFilter> ExpiryDate = new("expiryDate");

        /// <summary><c>registrant</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<DomainFilter> Registrant = new("registrant");

        /// <summary><c>brand</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<DomainFilter> Brand = new("brand");

        /// <summary><c>autoRenew</c>, a boolean. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.BooleanField<DomainFilter> AutoRenew = new("autoRenew");

        /// <summary><c>childHosts</c>, a list of values, each a string. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.TextField<DomainFilter> ChildHosts = new("childHosts");

        /// <summary><c>languageCode</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<DomainFilter> LanguageCode = new("languageCode");

        /// <summary><c>ns</c>, a list of values, each a string. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.TextField<DomainFilter> Ns = new("ns");

        /// <summary><c>publicKey</c>, a list of values, each a string. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.TextField<DomainFilter> PublicKey = new("publicKey");

        /// <summary><c>status</c>, a list of values, each an enum value. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.EnumField<DomainStatus, DomainFilter> Status = new("status");

        /// <summary><c>admin</c>, a string.</summary>
        public static readonly RealtimeRegister.Client.TextField<DomainFilter> Admin = new("admin");

        /// <summary><c>billing</c>, a string.</summary>
        public static readonly RealtimeRegister.Client.TextField<DomainFilter> Billing = new("billing");

        /// <summary><c>tech</c>, a string.</summary>
        public static readonly RealtimeRegister.Client.TextField<DomainFilter> Tech = new("tech");

        /// <summary><c>dnsSec</c>, a boolean.</summary>
        public static readonly RealtimeRegister.Client.BooleanField<DomainFilter> DnsSec = new("dnsSec");

        /// <summary><c>privacyProtect</c>, a boolean.</summary>
        public static readonly RealtimeRegister.Client.BooleanField<DomainFilter> PrivacyProtect = new("privacyProtect");

        /// <summary><c>premium</c>, a boolean.</summary>
        public static readonly RealtimeRegister.Client.BooleanField<DomainFilter> Premium = new("premium");

        /// <summary><c>gateway</c>, a boolean.</summary>
        public static readonly RealtimeRegister.Client.BooleanField<DomainFilter> Gateway = new("gateway");

        /// <summary><c>tld</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<DomainFilter> Tld = new("tld");

        /// <summary><c>sld</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<DomainFilter> Sld = new("sld");

        /// <summary><c>autoRenewPeriod</c>, an integer.</summary>
        public static readonly RealtimeRegister.Client.NumberField<int, DomainFilter> AutoRenewPeriod = new("autoRenewPeriod");

        /// <summary><c>registryAccount</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<DomainFilter> RegistryAccount = new("registryAccount");

        /// <summary><c>registry</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<DomainFilter> Registry = new("registry");

        /// <summary><c>zone</c>, an enum value. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.EnumField<DnsService, DomainFilter> Zone = new("zone");

        /// <summary><c>template</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<DomainFilter> Template = new("template");

        /// <summary>
        /// A text handle for a name only known as text. The name must be ASCII letters only
        /// (the filter parameter's pattern).
        /// </summary>
        /// <exception cref="ArgumentException">The name is not ASCII letters only.</exception>
        public static RealtimeRegister.Client.TextField<DomainFilter> Field(string name) => new(name);
    }

}
