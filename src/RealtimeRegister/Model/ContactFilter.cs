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
    /// The fields listContacts filters on, one field handle per field. A handle makes the conditions the listing's <c>filter</c> takes, with a method per operator its type allows; conditions on the same field may repeat.
    /// </summary>
    /// <remarks>
    /// The field handles of <c>ListContacts</c>'s <c>filter</c>
    /// (<c>ContactFilter.Field.Method(value)</c>), for that listing and no other; a name only
    /// known as text goes through <see cref="Field(string)"/>. Not a model: nothing to
    /// construct, nothing serialized.
    /// </remarks>
    public sealed class ContactFilter
    {
        private ContactFilter() { }

        /// <summary><c>addressLine</c>, a list of values, each a string. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.TextField<ContactFilter> AddressLine = new("addressLine");

        /// <summary><c>handle</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<ContactFilter> Handle = new("handle");

        /// <summary><c>organization</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<ContactFilter> Organization = new("organization");

        /// <summary><c>name</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<ContactFilter> Name = new("name");

        /// <summary><c>postalCode</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<ContactFilter> PostalCode = new("postalCode");

        /// <summary><c>city</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<ContactFilter> City = new("city");

        /// <summary><c>state</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<ContactFilter> State = new("state");

        /// <summary><c>country</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<ContactFilter> Country = new("country");

        /// <summary><c>registries</c>, a string.</summary>
        public static readonly RealtimeRegister.Client.TextField<ContactFilter> Registries = new("registries");

        /// <summary><c>email</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<ContactFilter> Email = new("email");

        /// <summary><c>voice</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<ContactFilter> Voice = new("voice");

        /// <summary><c>fax</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<ContactFilter> Fax = new("fax");

        /// <summary><c>brand</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<ContactFilter> Brand = new("brand");

        /// <summary><c>validation</c>, a string.</summary>
        public static readonly RealtimeRegister.Client.TextField<ContactFilter> Validation = new("validation");

        /// <summary><c>createdDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<ContactFilter> CreatedDate = new("createdDate");

        /// <summary><c>updatedDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<ContactFilter> UpdatedDate = new("updatedDate");

        /// <summary><c>disclosedFields</c>, a list of values, each an enum value. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.EnumField<DisclosedField, ContactFilter> DisclosedFields = new("disclosedFields");

        /// <summary><c>verificationClaims</c>, a list of values, each an enum value. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.EnumField<ContactVerificationClaim, ContactFilter> VerificationClaims = new("verificationClaims");

        /// <summary><c>verificationSource</c>, a string.</summary>
        public static readonly RealtimeRegister.Client.TextField<ContactFilter> VerificationSource = new("verificationSource");

        /// <summary><c>verificationDate</c>, a timestamp.</summary>
        public static readonly RealtimeRegister.Client.TimeField<ContactFilter> VerificationDate = new("verificationDate");

        /// <summary><c>verificationMethod</c>, an enum value.</summary>
        public static readonly RealtimeRegister.Client.EnumField<ContactVerificationMethod, ContactFilter> VerificationMethod = new("verificationMethod");

        /// <summary><c>verificationProof</c>, an enum value.</summary>
        public static readonly RealtimeRegister.Client.EnumField<ContactVerificationProof, ContactFilter> VerificationProof = new("verificationProof");

        /// <summary><c>verificationExternalId</c>, a string.</summary>
        public static readonly RealtimeRegister.Client.TextField<ContactFilter> VerificationExternalId = new("verificationExternalId");

        /// <summary>
        /// A text handle for a name only known as text. The name must be ASCII letters only
        /// (the filter parameter's pattern).
        /// </summary>
        /// <exception cref="ArgumentException">The name is not ASCII letters only.</exception>
        public static RealtimeRegister.Client.TextField<ContactFilter> Field(string name) => new(name);
    }

}
