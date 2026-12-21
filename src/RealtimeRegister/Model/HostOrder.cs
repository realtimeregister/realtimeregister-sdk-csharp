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
    /// How <c>ListHosts</c> can be ordered: one value per field and direction it
    /// documents, for that listing's <c>order</c> and no other's. Not a model: nothing to
    /// construct, nothing serialized.
    /// </summary>
    public static class HostOrder
    {
        /// <summary>By hostName, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<HostFilter> HostName = new("hostName");

        /// <summary>By hostName, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<HostFilter> HostNameDesc = new("-hostName");

        /// <summary>By domain, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<HostFilter> Domain = new("domain");

        /// <summary>By domain, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<HostFilter> DomainDesc = new("-domain");

        /// <summary>By createdDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<HostFilter> CreatedDate = new("createdDate");

        /// <summary>By createdDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<HostFilter> CreatedDateDesc = new("-createdDate");

        /// <summary>By updatedDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<HostFilter> UpdatedDate = new("updatedDate");

        /// <summary>By updatedDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<HostFilter> UpdatedDateDesc = new("-updatedDate");

        /// <summary>A value only known as text: the field name, <c>-</c> before it for descending.</summary>
        public static RealtimeRegister.Client.Order<HostFilter> FromText(string text) => new(text);
    }

}
