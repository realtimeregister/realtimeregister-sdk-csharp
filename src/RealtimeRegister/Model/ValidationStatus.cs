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
    /// Defines ValidationStatus
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum ValidationStatus
    {
        /// <summary>
        /// <c>WAITING</c>
        /// </summary>
        [EnumMember(Value = "WAITING")]
        Waiting = 1,

        /// <summary>
        /// <c>ATTENTION</c>
        /// </summary>
        [EnumMember(Value = "ATTENTION")]
        Attention = 2,

        /// <summary>
        /// <c>VALIDATED</c>
        /// </summary>
        [EnumMember(Value = "VALIDATED")]
        Validated = 3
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
