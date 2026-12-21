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
    /// How <c>ListProviders</c> can be ordered: one value per field and direction it
    /// documents, for that listing's <c>order</c> and no other's. Not a model: nothing to
    /// construct, nothing serialized.
    /// </summary>
    public static class ProviderOrder
    {
        /// <summary>By name, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProviderFilter> Name = new("name");

        /// <summary>By name, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProviderFilter> NameDesc = new("-name");

        /// <summary>By providerType, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProviderFilter> ProviderType = new("providerType");

        /// <summary>By providerType, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProviderFilter> ProviderTypeDesc = new("-providerType");

        /// <summary>A value only known as text: the field name, <c>-</c> before it for descending.</summary>
        public static RealtimeRegister.Client.Order<ProviderFilter> FromText(string text) => new(text);
    }

}
