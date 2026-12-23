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
    /// What a <c>fields</c> selection of <c>DnsZone</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class DnsZoneFields
    {
        private DnsZoneFields() { }

        /// <summary><c>id</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> Id = new("id");

        /// <summary><c>createdDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> CreatedDate = new("createdDate");

        /// <summary><c>updatedDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> UpdatedDate = new("updatedDate");

        /// <summary><c>deletionDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> DeletionDate = new("deletionDate");

        /// <summary><c>customer</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> Customer = new("customer");

        /// <summary><c>name</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> Name = new("name");

        /// <summary><c>service</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> Service = new("service");

        /// <summary><c>template</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> Template = new("template");

        /// <summary><c>master</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> Master = new("master");

        /// <summary><c>ns</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> Ns = new("ns");

        /// <summary><c>keyData</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> KeyData = new("keyData");

        /// <summary><c>dnssec</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> Dnssec = new("dnssec");

        /// <summary><c>managed</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> Managed = new("managed");

        /// <summary><c>hostMaster</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> HostMaster = new("hostMaster");

        /// <summary><c>refresh</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> Refresh = new("refresh");

        /// <summary><c>retry</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> Retry = new("retry");

        /// <summary><c>expire</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> Expire = new("expire");

        /// <summary><c>ttl</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> Ttl = new("ttl");

        /// <summary><c>defaultRecords</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> DefaultRecords = new("defaultRecords");

        /// <summary><c>records</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsZoneFields> Records = new("records");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<DnsZoneFields> FromText(string text) => new(text);
    }

}
