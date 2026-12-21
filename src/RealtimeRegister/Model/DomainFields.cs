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
    /// What a <c>fields</c> selection of <c>Domain</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class DomainFields
    {
        private DomainFields() { }

        /// <summary><c>domainName</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> DomainName = new("domainName");

        /// <summary><c>contacts</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> Contacts = new("contacts");

        /// <summary><c>keyData</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> KeyData = new("keyData");

        /// <summary><c>dsData</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> DsData = new("dsData");

        /// <summary><c>roid</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> Roid = new("roid");

        /// <summary><c>status</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> Status = new("status");

        /// <summary><c>authcode</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> Authcode = new("authcode");

        /// <summary><c>createdDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> CreatedDate = new("createdDate");

        /// <summary><c>lastWdrpNotificationDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> LastWdrpNotificationDate = new("lastWdrpNotificationDate");

        /// <summary><c>lastErrpNotificationDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> LastErrpNotificationDate = new("lastErrpNotificationDate");

        /// <summary><c>updatedDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> UpdatedDate = new("updatedDate");

        /// <summary><c>expiryDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> ExpiryDate = new("expiryDate");

        /// <summary><c>languageCode</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> LanguageCode = new("languageCode");

        /// <summary><c>autoRenew</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> AutoRenew = new("autoRenew");

        /// <summary><c>privacyContactId</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> PrivacyContactId = new("privacyContactId");

        /// <summary><c>autoRenewPeriod</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> AutoRenewPeriod = new("autoRenewPeriod");

        /// <summary><c>premiumCategory</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> PremiumCategory = new("premiumCategory");

        /// <summary><c>zone</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> Zone = new("zone");

        /// <summary><c>registrant</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> Registrant = new("registrant");

        /// <summary><c>ns</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> Ns = new("ns");

        /// <summary><c>childHosts</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> ChildHosts = new("childHosts");

        /// <summary><c>registryAccount</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> RegistryAccount = new("registryAccount");

        /// <summary><c>registry</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> Registry = new("registry");

        /// <summary><c>customer</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> Customer = new("customer");

        /// <summary><c>privacyProtect</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> PrivacyProtect = new("privacyProtect");

        /// <summary><c>premium</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> Premium = new("premium");

        /// <summary><c>gateway</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DomainFields> Gateway = new("gateway");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<DomainFields> FromText(string text) => new(text);
    }

}
