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
    /// How <c>ListCountries</c> can be ordered: one value per field and direction it
    /// documents, for that listing's <c>order</c> and no other's. Not a model: nothing to
    /// construct, nothing serialized.
    /// </summary>
    public static class CountryOrder
    {
        /// <summary>By code, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CountryFilter> Code = new("code");

        /// <summary>By code, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CountryFilter> CodeDesc = new("-code");

        /// <summary>By name, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CountryFilter> Name = new("name");

        /// <summary>By name, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CountryFilter> NameDesc = new("-name");

        /// <summary>A value only known as text: the field name, <c>-</c> before it for descending.</summary>
        public static RealtimeRegister.Client.Order<CountryFilter> FromText(string text) => new(text);
    }

}
