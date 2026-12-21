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
    /// The fields listBrands filters on, one field handle per field. A handle makes the conditions the listing's <c>filter</c> takes, with a method per operator its type allows; conditions on the same field may repeat.
    /// </summary>
    /// <remarks>
    /// The field handles of <c>ListBrands</c>'s <c>filter</c>
    /// (<c>BrandFilter.Field.Method(value)</c>), for that listing and no other; a name only
    /// known as text goes through <see cref="Field(string)"/>. Not a model: nothing to
    /// construct, nothing serialized.
    /// </remarks>
    public sealed class BrandFilter
    {
        private BrandFilter() { }

        /// <summary><c>handle</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<BrandFilter> Handle = new("handle");

        /// <summary><c>locale</c>, an enum value. One of <c>en-US</c>, <c>nl-NL</c>, <c>ko-KR</c>, <c>tr-TR</c>, <c>it-IT</c>, <c>fr-FR</c>, <c>uk-UA</c>, <c>da-DK</c>, <c>es-ES</c>, <c>pt-PT</c>, <c>de-DE</c>, <c>fi-FI</c>, <c>et-ET</c>, <c>ru-RU</c>, <c>sv-SE</c>, <c>nb-NO</c>, <c>hi-IN</c>, <c>id-ID</c>, <c>ja-JP</c>, <c>nl-BE</c>, <c>pl-PL</c>, <c>lt-LT</c>, <c>pt-BR</c>, <c>ro-RO</c>. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.EnumField<string, BrandFilter> Locale = new("locale");

        /// <summary><c>hideOptionalTerms</c>, a boolean. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.BooleanField<BrandFilter> HideOptionalTerms = new("hideOptionalTerms");

        /// <summary><c>organization</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<BrandFilter> Organization = new("organization");

        /// <summary><c>addressLine</c>, a list of values, each a string. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.TextField<BrandFilter> AddressLine = new("addressLine");

        /// <summary><c>postalCode</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<BrandFilter> PostalCode = new("postalCode");

        /// <summary><c>city</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<BrandFilter> City = new("city");

        /// <summary><c>state</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<BrandFilter> State = new("state");

        /// <summary><c>country</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<BrandFilter> Country = new("country");

        /// <summary><c>contactUrl</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<BrandFilter> ContactUrl = new("contactUrl");

        /// <summary><c>url</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<BrandFilter> Url = new("url");

        /// <summary><c>email</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<BrandFilter> Email = new("email");

        /// <summary><c>contactEmail</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<BrandFilter> ContactEmail = new("contactEmail");

        /// <summary><c>replyToEmail</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<BrandFilter> ReplyToEmail = new("replyToEmail");

        /// <summary><c>voice</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<BrandFilter> Voice = new("voice");

        /// <summary><c>fax</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<BrandFilter> Fax = new("fax");

        /// <summary><c>privacyContact</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<BrandFilter> PrivacyContact = new("privacyContact");

        /// <summary><c>abuseContact</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<BrandFilter> AbuseContact = new("abuseContact");

        /// <summary><c>createdDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<BrandFilter> CreatedDate = new("createdDate");

        /// <summary><c>updatedDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<BrandFilter> UpdatedDate = new("updatedDate");

        /// <summary><c>spfInvalidSince</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<BrandFilter> SpfInvalidSince = new("spfInvalidSince");

        /// <summary><c>dkimInvalidSince</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<BrandFilter> DkimInvalidSince = new("dkimInvalidSince");

        /// <summary><c>dkimSelector</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<BrandFilter> DkimSelector = new("dkimSelector");

        /// <summary>
        /// A text handle for a name only known as text. The name must be ASCII letters only
        /// (the filter parameter's pattern).
        /// </summary>
        /// <exception cref="ArgumentException">The name is not ASCII letters only.</exception>
        public static RealtimeRegister.Client.TextField<BrandFilter> Field(string name) => new(name);
    }

}
