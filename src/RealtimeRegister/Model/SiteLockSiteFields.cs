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
    /// What a <c>fields</c> selection of <c>SiteLockSite</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class SiteLockSiteFields
    {
        private SiteLockSiteFields() { }

        /// <summary><c>createdDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SiteLockSiteFields> CreatedDate = new("createdDate");

        /// <summary><c>updatedDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SiteLockSiteFields> UpdatedDate = new("updatedDate");

        /// <summary><c>account</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SiteLockSiteFields> Account = new("account");

        /// <summary><c>domainName</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SiteLockSiteFields> DomainName = new("domainName");

        /// <summary><c>plan</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SiteLockSiteFields> Plan = new("plan");

        /// <summary><c>renewalDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SiteLockSiteFields> RenewalDate = new("renewalDate");

        /// <summary><c>addOns</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SiteLockSiteFields> AddOns = new("addOns");

        /// <summary><c>customer</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SiteLockSiteFields> Customer = new("customer");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<SiteLockSiteFields> FromText(string text) => new(text);
    }

}
