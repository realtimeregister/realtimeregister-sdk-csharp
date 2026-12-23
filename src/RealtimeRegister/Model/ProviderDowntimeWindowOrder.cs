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
    /// How <c>ListProviderDowntimeWindows</c> can be ordered: one value per field and direction it
    /// documents, for that listing's <c>order</c> and no other's. Not a model: nothing to
    /// construct, nothing serialized.
    /// </summary>
    public static class ProviderDowntimeWindowOrder
    {
        /// <summary>By id, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProviderDowntimeWindowFilter> Id = new("id");

        /// <summary>By id, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProviderDowntimeWindowFilter> IdDesc = new("-id");

        /// <summary>By startDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProviderDowntimeWindowFilter> StartDate = new("startDate");

        /// <summary>By startDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProviderDowntimeWindowFilter> StartDateDesc = new("-startDate");

        /// <summary>By endDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProviderDowntimeWindowFilter> EndDate = new("endDate");

        /// <summary>By endDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProviderDowntimeWindowFilter> EndDateDesc = new("-endDate");

        /// <summary>By name, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProviderDowntimeWindowFilter> Name = new("name");

        /// <summary>By name, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProviderDowntimeWindowFilter> NameDesc = new("-name");

        /// <summary>A value only known as text: the field name, <c>-</c> before it for descending.</summary>
        public static RealtimeRegister.Client.Order<ProviderDowntimeWindowFilter> FromText(string text) => new(text);
    }

}
