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
    /// How <c>ListAcmeSubscriptions</c> can be ordered: one value per field and direction it
    /// documents, for that listing's <c>order</c> and no other's. Not a model: nothing to
    /// construct, nothing serialized.
    /// </summary>
    public static class AcmeSubscriptionOrder
    {
        /// <summary>By id, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> Id = new("id");

        /// <summary>By id, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> IdDesc = new("-id");

        /// <summary>By product, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> Product = new("product");

        /// <summary>By product, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> ProductDesc = new("-product");

        /// <summary>By organization, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> Organization = new("organization");

        /// <summary>By organization, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> OrganizationDesc = new("-organization");

        /// <summary>By postalCode, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> PostalCode = new("postalCode");

        /// <summary>By postalCode, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> PostalCodeDesc = new("-postalCode");

        /// <summary>By city, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> City = new("city");

        /// <summary>By city, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> CityDesc = new("-city");

        /// <summary>By state, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> State = new("state");

        /// <summary>By state, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> StateDesc = new("-state");

        /// <summary>By address, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> Address = new("address");

        /// <summary>By address, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> AddressDesc = new("-address");

        /// <summary>By status, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> Status = new("status");

        /// <summary>By status, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> StatusDesc = new("-status");

        /// <summary>By country, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> Country = new("country");

        /// <summary>By country, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> CountryDesc = new("-country");

        /// <summary>By expiryDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> ExpiryDate = new("expiryDate");

        /// <summary>By expiryDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> ExpiryDateDesc = new("-expiryDate");

        /// <summary>By createdDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> CreatedDate = new("createdDate");

        /// <summary>By createdDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> CreatedDateDesc = new("-createdDate");

        /// <summary>By updatedDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> UpdatedDate = new("updatedDate");

        /// <summary>By updatedDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> UpdatedDateDesc = new("-updatedDate");

        /// <summary>By period, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> Period = new("period");

        /// <summary>By period, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> PeriodDesc = new("-period");

        /// <summary>By directoryUrl, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> DirectoryUrl = new("directoryUrl");

        /// <summary>By directoryUrl, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> DirectoryUrlDesc = new("-directoryUrl");

        /// <summary>By autoRenew, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> AutoRenew = new("autoRenew");

        /// <summary>By autoRenew, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> AutoRenewDesc = new("-autoRenew");

        /// <summary>By orgValidUntil, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> OrgValidUntil = new("orgValidUntil");

        /// <summary>By orgValidUntil, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<AcmeSubscriptionFilter> OrgValidUntilDesc = new("-orgValidUntil");

        /// <summary>A value only known as text: the field name, <c>-</c> before it for descending.</summary>
        public static RealtimeRegister.Client.Order<AcmeSubscriptionFilter> FromText(string text) => new(text);
    }

}
