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
    /// What a <c>fields</c> selection of <c>AcmeSubscription</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class AcmeSubscriptionFields
    {
        private AcmeSubscriptionFields() { }

        /// <summary><c>id</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> Id = new("id");

        /// <summary><c>provider</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> Provider = new("provider");

        /// <summary><c>customer</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> Customer = new("customer");

        /// <summary><c>product</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> Product = new("product");

        /// <summary><c>organization</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> Organization = new("organization");

        /// <summary><c>address</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> Address = new("address");

        /// <summary><c>city</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> City = new("city");

        /// <summary><c>state</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> State = new("state");

        /// <summary><c>postalCode</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> PostalCode = new("postalCode");

        /// <summary><c>country</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> Country = new("country");

        /// <summary><c>approver</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> Approver = new("approver");

        /// <summary><c>expiryDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> ExpiryDate = new("expiryDate");

        /// <summary><c>createdDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> CreatedDate = new("createdDate");

        /// <summary><c>updatedDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> UpdatedDate = new("updatedDate");

        /// <summary><c>period</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> Period = new("period");

        /// <summary><c>directoryUrl</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> DirectoryUrl = new("directoryUrl");

        /// <summary><c>autoRenew</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> AutoRenew = new("autoRenew");

        /// <summary><c>orgValidUntil</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> OrgValidUntil = new("orgValidUntil");

        /// <summary><c>status</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> Status = new("status");

        /// <summary><c>domainNames</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<AcmeSubscriptionFields> DomainNames = new("domainNames");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<AcmeSubscriptionFields> FromText(string text) => new(text);
    }

}
