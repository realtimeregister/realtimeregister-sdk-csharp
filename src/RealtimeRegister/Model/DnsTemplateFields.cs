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
    /// What a <c>fields</c> selection of <c>DnsTemplate</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class DnsTemplateFields
    {
        private DnsTemplateFields() { }

        /// <summary><c>createdDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsTemplateFields> CreatedDate = new("createdDate");

        /// <summary><c>updatedDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsTemplateFields> UpdatedDate = new("updatedDate");

        /// <summary><c>name</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsTemplateFields> Name = new("name");

        /// <summary><c>customer</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsTemplateFields> Customer = new("customer");

        /// <summary><c>hostMaster</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsTemplateFields> HostMaster = new("hostMaster");

        /// <summary><c>refresh</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsTemplateFields> Refresh = new("refresh");

        /// <summary><c>retry</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsTemplateFields> Retry = new("retry");

        /// <summary><c>expire</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsTemplateFields> Expire = new("expire");

        /// <summary><c>ttl</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsTemplateFields> Ttl = new("ttl");

        /// <summary><c>defaultRecords</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsTemplateFields> DefaultRecords = new("defaultRecords");

        /// <summary><c>records</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<DnsTemplateFields> Records = new("records");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<DnsTemplateFields> FromText(string text) => new(text);
    }

}
