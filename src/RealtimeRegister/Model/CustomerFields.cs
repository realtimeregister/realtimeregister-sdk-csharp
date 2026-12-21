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
    /// What a <c>fields</c> selection of <c>Customer</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class CustomerFields
    {
        private CustomerFields() { }

        /// <summary><c>handle</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> Handle = new("handle");

        /// <summary><c>organization</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> Organization = new("organization");

        /// <summary><c>name</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> Name = new("name");

        /// <summary><c>gender</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> Gender = new("gender");

        /// <summary><c>addressLine</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> AddressLine = new("addressLine");

        /// <summary><c>postalCode</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> PostalCode = new("postalCode");

        /// <summary><c>city</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> City = new("city");

        /// <summary><c>state</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> State = new("state");

        /// <summary><c>country</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> Country = new("country");

        /// <summary><c>email</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> Email = new("email");

        /// <summary><c>voice</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> Voice = new("voice");

        /// <summary><c>fax</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> Fax = new("fax");

        /// <summary><c>vatNumber</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> VatNumber = new("vatNumber");

        /// <summary><c>coc</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> Coc = new("coc");

        /// <summary><c>active</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> Active = new("active");

        /// <summary><c>createdDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> CreatedDate = new("createdDate");

        /// <summary><c>updatedDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> UpdatedDate = new("updatedDate");

        /// <summary><c>roles</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> Roles = new("roles");

        /// <summary><c>features</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> Features = new("features");

        /// <summary><c>defaultPrivacyProtectSetting</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> DefaultPrivacyProtectSetting = new("defaultPrivacyProtectSetting");

        /// <summary><c>abuseContact</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> AbuseContact = new("abuseContact");

        /// <summary><c>dataProtectionOfficer</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> DataProtectionOfficer = new("dataProtectionOfficer");

        /// <summary><c>gdprRepresentative</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> GdprRepresentative = new("gdprRepresentative");

        /// <summary><c>allowInternalTransfer</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> AllowInternalTransfer = new("allowInternalTransfer");

        /// <summary><c>autoAddClientTransferProhibited</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> AutoAddClientTransferProhibited = new("autoAddClientTransferProhibited");

        /// <summary><c>pleskAccount</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> PleskAccount = new("pleskAccount");

        /// <summary><c>webhookSettings</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> WebhookSettings = new("webhookSettings");

        /// <summary><c>permissions</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CustomerFields> Permissions = new("permissions");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<CustomerFields> FromText(string text) => new(text);
    }

}
