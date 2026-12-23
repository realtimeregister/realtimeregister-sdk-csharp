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
    /// The fields listAcmeSubscriptions filters on, one field handle per field. A handle makes the conditions the listing's <c>filter</c> takes, with a method per operator its type allows; conditions on the same field may repeat.
    /// </summary>
    /// <remarks>
    /// The field handles of <c>ListAcmeSubscriptions</c>'s <c>filter</c>
    /// (<c>AcmeSubscriptionFilter.Field.Method(value)</c>), for that listing and no other; a name only
    /// known as text goes through <see cref="Field(string)"/>. Not a model: nothing to
    /// construct, nothing serialized.
    /// </remarks>
    public sealed class AcmeSubscriptionFilter
    {
        private AcmeSubscriptionFilter() { }

        /// <summary><c>id</c>, an integer. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.NumberField<long, AcmeSubscriptionFilter> Id = new("id");

        /// <summary><c>domainNames</c>, a list of values, each a string. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.TextField<AcmeSubscriptionFilter> DomainNames = new("domainNames");

        /// <summary><c>product</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<AcmeSubscriptionFilter> Product = new("product");

        /// <summary><c>organization</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<AcmeSubscriptionFilter> Organization = new("organization");

        /// <summary><c>postalCode</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<AcmeSubscriptionFilter> PostalCode = new("postalCode");

        /// <summary><c>city</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<AcmeSubscriptionFilter> City = new("city");

        /// <summary><c>state</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<AcmeSubscriptionFilter> State = new("state");

        /// <summary><c>address</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<AcmeSubscriptionFilter> Address = new("address");

        /// <summary><c>status</c>, an enum value. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.EnumField<AcmeSubscriptionStatus, AcmeSubscriptionFilter> Status = new("status");

        /// <summary><c>country</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<AcmeSubscriptionFilter> Country = new("country");

        /// <summary><c>expiryDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<AcmeSubscriptionFilter> ExpiryDate = new("expiryDate");

        /// <summary><c>createdDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<AcmeSubscriptionFilter> CreatedDate = new("createdDate");

        /// <summary><c>updatedDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<AcmeSubscriptionFilter> UpdatedDate = new("updatedDate");

        /// <summary><c>period</c>, an integer. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.NumberField<int, AcmeSubscriptionFilter> Period = new("period");

        /// <summary><c>directoryUrl</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<AcmeSubscriptionFilter> DirectoryUrl = new("directoryUrl");

        /// <summary><c>autoRenew</c>, a boolean. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.BooleanField<AcmeSubscriptionFilter> AutoRenew = new("autoRenew");

        /// <summary><c>orgValidUntil</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<AcmeSubscriptionFilter> OrgValidUntil = new("orgValidUntil");

        /// <summary>
        /// A text handle for a name only known as text. The name must be ASCII letters only
        /// (the filter parameter's pattern).
        /// </summary>
        /// <exception cref="ArgumentException">The name is not ASCII letters only.</exception>
        public static RealtimeRegister.Client.TextField<AcmeSubscriptionFilter> Field(string name) => new(name);
    }

}
