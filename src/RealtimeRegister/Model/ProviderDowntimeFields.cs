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
    /// What a <c>fields</c> selection of <c>ProviderDowntime</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class ProviderDowntimeFields
    {
        private ProviderDowntimeFields() { }

        /// <summary><c>id</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProviderDowntimeFields> Id = new("id");

        /// <summary><c>provider</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProviderDowntimeFields> Provider = new("provider");

        /// <summary><c>startDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProviderDowntimeFields> StartDate = new("startDate");

        /// <summary><c>endDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProviderDowntimeFields> EndDate = new("endDate");

        /// <summary><c>reason</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProviderDowntimeFields> Reason = new("reason");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<ProviderDowntimeFields> FromText(string text) => new(text);
    }

}
