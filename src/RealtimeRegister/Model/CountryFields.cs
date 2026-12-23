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
    /// What a <c>fields</c> selection of <c>Country</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class CountryFields
    {
        private CountryFields() { }

        /// <summary><c>postalCodePattern</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CountryFields> PostalCodePattern = new("postalCodePattern");

        /// <summary><c>postalCodeExample</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CountryFields> PostalCodeExample = new("postalCodeExample");

        /// <summary><c>code</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CountryFields> Code = new("code");

        /// <summary><c>name</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CountryFields> Name = new("name");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<CountryFields> FromText(string text) => new(text);
    }

}
