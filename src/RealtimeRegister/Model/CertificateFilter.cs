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
    /// The fields listCertificates filters on, one field handle per field. A handle makes the conditions the listing's <c>filter</c> takes, with a method per operator its type allows; conditions on the same field may repeat.
    /// </summary>
    /// <remarks>
    /// The field handles of <c>ListCertificates</c>'s <c>filter</c>
    /// (<c>CertificateFilter.Field.Method(value)</c>), for that listing and no other; a name only
    /// known as text goes through <see cref="Field(string)"/>. Not a model: nothing to
    /// construct, nothing serialized.
    /// </remarks>
    public sealed class CertificateFilter
    {
        private CertificateFilter() { }

        /// <summary><c>id</c>, an integer. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.NumberField<long, CertificateFilter> Id = new("id");

        /// <summary><c>domainName</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<CertificateFilter> DomainName = new("domainName");

        /// <summary><c>validationType</c>, an enum value. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.EnumField<SslValidationType, CertificateFilter> ValidationType = new("validationType");

        /// <summary><c>certificateType</c>, an enum value. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.EnumField<CertificateType, CertificateFilter> CertificateType = new("certificateType");

        /// <summary><c>product</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<CertificateFilter> Product = new("product");

        /// <summary><c>organization</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<CertificateFilter> Organization = new("organization");

        /// <summary><c>department</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<CertificateFilter> Department = new("department");

        /// <summary><c>providerId</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<CertificateFilter> ProviderId = new("providerId");

        /// <summary><c>postalCode</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<CertificateFilter> PostalCode = new("postalCode");

        /// <summary><c>city</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<CertificateFilter> City = new("city");

        /// <summary><c>state</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<CertificateFilter> State = new("state");

        /// <summary><c>country</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<CertificateFilter> Country = new("country");

        /// <summary><c>startDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<CertificateFilter> StartDate = new("startDate");

        /// <summary><c>expiryDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<CertificateFilter> ExpiryDate = new("expiryDate");

        /// <summary><c>subscriptionEndDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<CertificateFilter> SubscriptionEndDate = new("subscriptionEndDate");

        /// <summary><c>contact</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<CertificateFilter> Contact = new("contact");

        /// <summary><c>coc</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<CertificateFilter> Coc = new("coc");

        /// <summary><c>status</c>, an enum value. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.EnumField<CertificateStatus, CertificateFilter> Status = new("status");

        /// <summary><c>publicKeyAlgorithm</c>, an enum value. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.EnumField<PublicKeyAlgorithm, CertificateFilter> PublicKeyAlgorithm = new("publicKeyAlgorithm");

        /// <summary><c>publicKeySize</c>, an integer. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.NumberField<int, CertificateFilter> PublicKeySize = new("publicKeySize");

        /// <summary><c>fingerprint</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<CertificateFilter> Fingerprint = new("fingerprint");

        /// <summary><c>process</c>, an integer. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.NumberField<long, CertificateFilter> Process = new("process");

        /// <summary><c>addressLine</c>, a list of values, each a string. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.TextField<CertificateFilter> AddressLine = new("addressLine");

        /// <summary><c>san</c>, a list of values, each a string. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.TextField<CertificateFilter> San = new("san");

        /// <summary>
        /// A text handle for a name only known as text. The name must be ASCII letters only
        /// (the filter parameter's pattern).
        /// </summary>
        /// <exception cref="ArgumentException">The name is not ASCII letters only.</exception>
        public static RealtimeRegister.Client.TextField<CertificateFilter> Field(string name) => new(name);
    }

}
