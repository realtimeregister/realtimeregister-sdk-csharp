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
    /// What a <c>fields</c> selection of <c>RegistryAccount</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class RegistryAccountFields
    {
        private RegistryAccountFields() { }

        /// <summary><c>name</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<RegistryAccountFields> Name = new("name");

        /// <summary><c>loginName</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<RegistryAccountFields> LoginName = new("loginName");

        /// <summary><c>sendWdrpNotifications</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<RegistryAccountFields> SendWdrpNotifications = new("sendWdrpNotifications");

        /// <summary><c>sendErrpNotifications</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<RegistryAccountFields> SendErrpNotifications = new("sendErrpNotifications");

        /// <summary><c>showRdapReseller</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<RegistryAccountFields> ShowRdapReseller = new("showRdapReseller");

        /// <summary><c>tlds</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<RegistryAccountFields> Tlds = new("tlds");

        /// <summary><c>ianaId</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<RegistryAccountFields> IanaId = new("ianaId");

        /// <summary><c>registrarIdentifier</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<RegistryAccountFields> RegistrarIdentifier = new("registrarIdentifier");

        /// <summary><c>registrarSignature</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<RegistryAccountFields> RegistrarSignature = new("registrarSignature");

        /// <summary><c>renamedHostDomain</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<RegistryAccountFields> RenamedHostDomain = new("renamedHostDomain");

        /// <summary><c>validationCategory</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<RegistryAccountFields> ValidationCategory = new("validationCategory");

        /// <summary><c>registrantChangeApprovalRequired</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<RegistryAccountFields> RegistrantChangeApprovalRequired = new("registrantChangeApprovalRequired");

        /// <summary><c>registrantChangeTransferLock</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<RegistryAccountFields> RegistrantChangeTransferLock = new("registrantChangeTransferLock");

        /// <summary><c>allowDesignatedAgent</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<RegistryAccountFields> AllowDesignatedAgent = new("allowDesignatedAgent");

        /// <summary><c>owner</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<RegistryAccountFields> Owner = new("owner");

        /// <summary><c>registry</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<RegistryAccountFields> Registry = new("registry");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<RegistryAccountFields> FromText(string text) => new(text);
    }

}
