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
    /// A contact field whose public disclosure can be controlled.
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum DisclosedField
    {
        /// <summary>
        /// <c>registryContactId</c>
        /// </summary>
        [EnumMember(Value = "registryContactId")]
        RegistryContactId = 1,

        /// <summary>
        /// <c>email</c>
        /// </summary>
        [EnumMember(Value = "email")]
        Email = 2,

        /// <summary>
        /// <c>name</c>
        /// </summary>
        [EnumMember(Value = "name")]
        Name = 3,

        /// <summary>
        /// <c>organization</c>
        /// </summary>
        [EnumMember(Value = "organization")]
        Organization = 4,

        /// <summary>
        /// <c>addressLine</c>
        /// </summary>
        [EnumMember(Value = "addressLine")]
        AddressLine = 5,

        /// <summary>
        /// <c>city</c>
        /// </summary>
        [EnumMember(Value = "city")]
        City = 6,

        /// <summary>
        /// <c>postalCode</c>
        /// </summary>
        [EnumMember(Value = "postalCode")]
        PostalCode = 7,

        /// <summary>
        /// <c>voice</c>
        /// </summary>
        [EnumMember(Value = "voice")]
        Voice = 8,

        /// <summary>
        /// <c>fax</c>
        /// </summary>
        [EnumMember(Value = "fax")]
        Fax = 9,

        /// <summary>
        /// <c>country</c>
        /// </summary>
        [EnumMember(Value = "country")]
        Country = 10,

        /// <summary>
        /// <c>state</c>
        /// </summary>
        [EnumMember(Value = "state")]
        State = 11
        ,

        /// <summary>
        /// A value the api sent that this version of the client does not know. It is read
        /// as this member rather than failing the whole answer, and a request carrying it is
        /// refused before it is sent: it stands for no value the api accepts.
        /// </summary>
        [EnumMember(Value = "unrecognized")]
        Unrecognized = 0
    }

}
