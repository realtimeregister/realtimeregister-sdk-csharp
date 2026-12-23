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
    /// How <c>ListRegistryAccounts</c> can be ordered: one value per field and direction it
    /// documents, for that listing's <c>order</c> and no other's. Not a model: nothing to
    /// construct, nothing serialized.
    /// </summary>
    public static class RegistryAccountOrder
    {
        /// <summary>By registry, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> Registry = new("registry");

        /// <summary>By registry, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> RegistryDesc = new("-registry");

        /// <summary>By name, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> Name = new("name");

        /// <summary>By name, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> NameDesc = new("-name");

        /// <summary>By loginName, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> LoginName = new("loginName");

        /// <summary>By loginName, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> LoginNameDesc = new("-loginName");

        /// <summary>By sendWdrpNotifications, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> SendWdrpNotifications = new("sendWdrpNotifications");

        /// <summary>By sendWdrpNotifications, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> SendWdrpNotificationsDesc = new("-sendWdrpNotifications");

        /// <summary>By sendErrpNotifications, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> SendErrpNotifications = new("sendErrpNotifications");

        /// <summary>By sendErrpNotifications, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> SendErrpNotificationsDesc = new("-sendErrpNotifications");

        /// <summary>By showRdapReseller, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> ShowRdapReseller = new("showRdapReseller");

        /// <summary>By showRdapReseller, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> ShowRdapResellerDesc = new("-showRdapReseller");

        /// <summary>By ianaId, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> IanaId = new("ianaId");

        /// <summary>By ianaId, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> IanaIdDesc = new("-ianaId");

        /// <summary>By registrarIdentifier, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> RegistrarIdentifier = new("registrarIdentifier");

        /// <summary>By registrarIdentifier, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> RegistrarIdentifierDesc = new("-registrarIdentifier");

        /// <summary>By registrarSignature, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> RegistrarSignature = new("registrarSignature");

        /// <summary>By registrarSignature, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> RegistrarSignatureDesc = new("-registrarSignature");

        /// <summary>By renamedHostDomain, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> RenamedHostDomain = new("renamedHostDomain");

        /// <summary>By renamedHostDomain, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> RenamedHostDomainDesc = new("-renamedHostDomain");

        /// <summary>By validationCategory, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> ValidationCategory = new("validationCategory");

        /// <summary>By validationCategory, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> ValidationCategoryDesc = new("-validationCategory");

        /// <summary>By registrantChangeApprovalRequired, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> RegistrantChangeApprovalRequired = new("registrantChangeApprovalRequired");

        /// <summary>By registrantChangeApprovalRequired, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> RegistrantChangeApprovalRequiredDesc = new("-registrantChangeApprovalRequired");

        /// <summary>By registrantChangeTransferLock, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> RegistrantChangeTransferLock = new("registrantChangeTransferLock");

        /// <summary>By registrantChangeTransferLock, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> RegistrantChangeTransferLockDesc = new("-registrantChangeTransferLock");

        /// <summary>By allowDesignatedAgent, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> AllowDesignatedAgent = new("allowDesignatedAgent");

        /// <summary>By allowDesignatedAgent, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> AllowDesignatedAgentDesc = new("-allowDesignatedAgent");

        /// <summary>By owner, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> Owner = new("owner");

        /// <summary>By owner, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<RegistryAccountFilter> OwnerDesc = new("-owner");

        /// <summary>A value only known as text: the field name, <c>-</c> before it for descending.</summary>
        public static RealtimeRegister.Client.Order<RegistryAccountFilter> FromText(string text) => new(text);
    }

}
