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
    /// What a <c>fields</c> selection of <c>Brand</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class BrandFields
    {
        private BrandFields() { }

        /// <summary><c>customer</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> Customer = new("customer");

        /// <summary><c>handle</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> Handle = new("handle");

        /// <summary><c>organization</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> Organization = new("organization");

        /// <summary><c>addressLine</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> AddressLine = new("addressLine");

        /// <summary><c>postalCode</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> PostalCode = new("postalCode");

        /// <summary><c>city</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> City = new("city");

        /// <summary><c>state</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> State = new("state");

        /// <summary><c>country</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> Country = new("country");

        /// <summary><c>email</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> Email = new("email");

        /// <summary><c>contactEmail</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> ContactEmail = new("contactEmail");

        /// <summary><c>replyToEmail</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> ReplyToEmail = new("replyToEmail");

        /// <summary><c>contactUrl</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> ContactUrl = new("contactUrl");

        /// <summary><c>url</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> Url = new("url");

        /// <summary><c>voice</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> Voice = new("voice");

        /// <summary><c>fax</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> Fax = new("fax");

        /// <summary><c>privacyContact</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> PrivacyContact = new("privacyContact");

        /// <summary><c>createdDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> CreatedDate = new("createdDate");

        /// <summary><c>updatedDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> UpdatedDate = new("updatedDate");

        /// <summary><c>locale</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> Locale = new("locale");

        /// <summary><c>abuseContact</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> AbuseContact = new("abuseContact");

        /// <summary><c>hideOptionalTerms</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> HideOptionalTerms = new("hideOptionalTerms");

        /// <summary><c>spfInvalidSince</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> SpfInvalidSince = new("spfInvalidSince");

        /// <summary><c>dkimInvalidSince</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> DkimInvalidSince = new("dkimInvalidSince");

        /// <summary><c>missingMailRecordSince</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> MissingMailRecordSince = new("missingMailRecordSince");

        /// <summary><c>dkimSelector</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandFields> DkimSelector = new("dkimSelector");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<BrandFields> FromText(string text) => new(text);
    }

}
