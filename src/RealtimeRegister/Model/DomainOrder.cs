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
    /// How <c>ListDomains</c> can be ordered: one value per field and direction it
    /// documents, for that listing's <c>order</c> and no other's. Not a model: nothing to
    /// construct, nothing serialized.
    /// </summary>
    public static class DomainOrder
    {
        /// <summary>By domainName, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> DomainName = new("domainName");

        /// <summary>By domainName, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> DomainNameDesc = new("-domainName");

        /// <summary>By createdDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> CreatedDate = new("createdDate");

        /// <summary>By createdDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> CreatedDateDesc = new("-createdDate");

        /// <summary>By updatedDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> UpdatedDate = new("updatedDate");

        /// <summary>By updatedDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> UpdatedDateDesc = new("-updatedDate");

        /// <summary>By expiryDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> ExpiryDate = new("expiryDate");

        /// <summary>By expiryDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> ExpiryDateDesc = new("-expiryDate");

        /// <summary>By registrant, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> Registrant = new("registrant");

        /// <summary>By registrant, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> RegistrantDesc = new("-registrant");

        /// <summary>By brand, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> Brand = new("brand");

        /// <summary>By brand, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> BrandDesc = new("-brand");

        /// <summary>By autoRenew, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> AutoRenew = new("autoRenew");

        /// <summary>By autoRenew, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> AutoRenewDesc = new("-autoRenew");

        /// <summary>By languageCode, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> LanguageCode = new("languageCode");

        /// <summary>By languageCode, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> LanguageCodeDesc = new("-languageCode");

        /// <summary>By tld, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> Tld = new("tld");

        /// <summary>By tld, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> TldDesc = new("-tld");

        /// <summary>By sld, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> Sld = new("sld");

        /// <summary>By sld, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> SldDesc = new("-sld");

        /// <summary>By registryAccount, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> RegistryAccount = new("registryAccount");

        /// <summary>By registryAccount, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> RegistryAccountDesc = new("-registryAccount");

        /// <summary>By registry, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> Registry = new("registry");

        /// <summary>By registry, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> RegistryDesc = new("-registry");

        /// <summary>By zone, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> Zone = new("zone");

        /// <summary>By zone, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> ZoneDesc = new("-zone");

        /// <summary>By template, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> Template = new("template");

        /// <summary>By template, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DomainFilter> TemplateDesc = new("-template");

        /// <summary>A value only known as text: the field name, <c>-</c> before it for descending.</summary>
        public static RealtimeRegister.Client.Order<DomainFilter> FromText(string text) => new(text);
    }

}
