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
    /// How <c>ListDnsZones</c> can be ordered: one value per field and direction it
    /// documents, for that listing's <c>order</c> and no other's. Not a model: nothing to
    /// construct, nothing serialized.
    /// </summary>
    public static class DnsZoneOrder
    {
        /// <summary>By id, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> Id = new("id");

        /// <summary>By id, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> IdDesc = new("-id");

        /// <summary>By name, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> Name = new("name");

        /// <summary>By name, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> NameDesc = new("-name");

        /// <summary>By createdDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> CreatedDate = new("createdDate");

        /// <summary>By createdDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> CreatedDateDesc = new("-createdDate");

        /// <summary>By updatedDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> UpdatedDate = new("updatedDate");

        /// <summary>By updatedDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> UpdatedDateDesc = new("-updatedDate");

        /// <summary>By deletionDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> DeletionDate = new("deletionDate");

        /// <summary>By deletionDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> DeletionDateDesc = new("-deletionDate");

        /// <summary>By service, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> Service = new("service");

        /// <summary>By service, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> ServiceDesc = new("-service");

        /// <summary>By template, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> Template = new("template");

        /// <summary>By template, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> TemplateDesc = new("-template");

        /// <summary>By master, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> Master = new("master");

        /// <summary>By master, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> MasterDesc = new("-master");

        /// <summary>By dnssec, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> Dnssec = new("dnssec");

        /// <summary>By dnssec, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> DnssecDesc = new("-dnssec");

        /// <summary>By managed, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> Managed = new("managed");

        /// <summary>By managed, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<DnsZoneFilter> ManagedDesc = new("-managed");

        /// <summary>A value only known as text: the field name, <c>-</c> before it for descending.</summary>
        public static RealtimeRegister.Client.Order<DnsZoneFilter> FromText(string text) => new(text);
    }

}
