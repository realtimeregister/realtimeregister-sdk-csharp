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
    /// The role a contact is intended to fill.
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum ContactIntendedUsage
    {
        /// <summary>
        /// <c>REGISTRANT</c>
        /// </summary>
        [EnumMember(Value = "REGISTRANT")]
        Registrant = 1,

        /// <summary>
        /// <c>ADMIN</c>
        /// </summary>
        [EnumMember(Value = "ADMIN")]
        Admin = 2,

        /// <summary>
        /// <c>BILLING</c>
        /// </summary>
        [EnumMember(Value = "BILLING")]
        Billing = 3,

        /// <summary>
        /// <c>TECH</c>
        /// </summary>
        [EnumMember(Value = "TECH")]
        Tech = 4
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
