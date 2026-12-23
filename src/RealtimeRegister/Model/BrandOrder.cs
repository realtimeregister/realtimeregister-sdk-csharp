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
    /// How <c>ListBrands</c> can be ordered: one value per field and direction it
    /// documents, for that listing's <c>order</c> and no other's. Not a model: nothing to
    /// construct, nothing serialized.
    /// </summary>
    public static class BrandOrder
    {
        /// <summary>By handle, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> Handle = new("handle");

        /// <summary>By handle, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> HandleDesc = new("-handle");

        /// <summary>By locale, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> Locale = new("locale");

        /// <summary>By locale, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> LocaleDesc = new("-locale");

        /// <summary>By hideOptionalTerms, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> HideOptionalTerms = new("hideOptionalTerms");

        /// <summary>By hideOptionalTerms, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> HideOptionalTermsDesc = new("-hideOptionalTerms");

        /// <summary>By organization, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> Organization = new("organization");

        /// <summary>By organization, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> OrganizationDesc = new("-organization");

        /// <summary>By postalCode, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> PostalCode = new("postalCode");

        /// <summary>By postalCode, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> PostalCodeDesc = new("-postalCode");

        /// <summary>By city, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> City = new("city");

        /// <summary>By city, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> CityDesc = new("-city");

        /// <summary>By state, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> State = new("state");

        /// <summary>By state, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> StateDesc = new("-state");

        /// <summary>By country, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> Country = new("country");

        /// <summary>By country, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> CountryDesc = new("-country");

        /// <summary>By contactUrl, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> ContactUrl = new("contactUrl");

        /// <summary>By contactUrl, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> ContactUrlDesc = new("-contactUrl");

        /// <summary>By url, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> Url = new("url");

        /// <summary>By url, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> UrlDesc = new("-url");

        /// <summary>By email, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> Email = new("email");

        /// <summary>By email, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> EmailDesc = new("-email");

        /// <summary>By contactEmail, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> ContactEmail = new("contactEmail");

        /// <summary>By contactEmail, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> ContactEmailDesc = new("-contactEmail");

        /// <summary>By replyToEmail, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> ReplyToEmail = new("replyToEmail");

        /// <summary>By replyToEmail, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> ReplyToEmailDesc = new("-replyToEmail");

        /// <summary>By voice, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> Voice = new("voice");

        /// <summary>By voice, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> VoiceDesc = new("-voice");

        /// <summary>By fax, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> Fax = new("fax");

        /// <summary>By fax, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> FaxDesc = new("-fax");

        /// <summary>By privacyContact, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> PrivacyContact = new("privacyContact");

        /// <summary>By privacyContact, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> PrivacyContactDesc = new("-privacyContact");

        /// <summary>By abuseContact, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> AbuseContact = new("abuseContact");

        /// <summary>By abuseContact, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> AbuseContactDesc = new("-abuseContact");

        /// <summary>By createdDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> CreatedDate = new("createdDate");

        /// <summary>By createdDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> CreatedDateDesc = new("-createdDate");

        /// <summary>By updatedDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> UpdatedDate = new("updatedDate");

        /// <summary>By updatedDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> UpdatedDateDesc = new("-updatedDate");

        /// <summary>By spfInvalidSince, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> SpfInvalidSince = new("spfInvalidSince");

        /// <summary>By spfInvalidSince, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> SpfInvalidSinceDesc = new("-spfInvalidSince");

        /// <summary>By dkimInvalidSince, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> DkimInvalidSince = new("dkimInvalidSince");

        /// <summary>By dkimInvalidSince, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> DkimInvalidSinceDesc = new("-dkimInvalidSince");

        /// <summary>By dkimSelector, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> DkimSelector = new("dkimSelector");

        /// <summary>By dkimSelector, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandFilter> DkimSelectorDesc = new("-dkimSelector");

        /// <summary>A value only known as text: the field name, <c>-</c> before it for descending.</summary>
        public static RealtimeRegister.Client.Order<BrandFilter> FromText(string text) => new(text);
    }

}
