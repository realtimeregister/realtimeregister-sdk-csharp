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
    /// What a <c>fields</c> selection of <c>Contact</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class ContactFields
    {
        private ContactFields() { }

        /// <summary><c>customer</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> Customer = new("customer");

        /// <summary><c>brand</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> Brand = new("brand");

        /// <summary><c>handle</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> Handle = new("handle");

        /// <summary><c>organization</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> Organization = new("organization");

        /// <summary><c>name</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> Name = new("name");

        /// <summary><c>addressLine</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> AddressLine = new("addressLine");

        /// <summary><c>postalCode</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> PostalCode = new("postalCode");

        /// <summary><c>city</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> City = new("city");

        /// <summary><c>state</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> State = new("state");

        /// <summary><c>country</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> Country = new("country");

        /// <summary><c>email</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> Email = new("email");

        /// <summary><c>voice</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> Voice = new("voice");

        /// <summary><c>fax</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> Fax = new("fax");

        /// <summary><c>createdDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> CreatedDate = new("createdDate");

        /// <summary><c>updatedDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> UpdatedDate = new("updatedDate");

        /// <summary><c>validations</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> Validations = new("validations");

        /// <summary><c>verifications</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> Verifications = new("verifications");

        /// <summary><c>disclosedFields</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> DisclosedFields = new("disclosedFields");

        /// <summary><c>registries</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> Registries = new("registries");

        /// <summary><c>registryAccounts</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> RegistryAccounts = new("registryAccounts");

        /// <summary><c>properties</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ContactFields> Properties = new("properties");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<ContactFields> FromText(string text) => new(text);
    }

}
