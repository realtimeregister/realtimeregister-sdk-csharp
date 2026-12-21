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
    /// Defines CaaRecordStatus
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum CaaRecordStatus
    {
        /// <summary>
        /// <c>UNKNOWN</c>
        /// </summary>
        [EnumMember(Value = "UNKNOWN")]
        Unknown,

        /// <summary>
        /// <c>VALID</c>
        /// </summary>
        [EnumMember(Value = "VALID")]
        Valid,

        /// <summary>
        /// <c>INVALID</c>
        /// </summary>
        [EnumMember(Value = "INVALID")]
        Invalid,

        /// <summary>
        /// <c>WAITING</c>
        /// </summary>
        [EnumMember(Value = "WAITING")]
        Waiting,

        /// <summary>
        /// <c>EMPTY</c>
        /// </summary>
        [EnumMember(Value = "EMPTY")]
        Empty,

        /// <summary>
        /// <c>TIMEOUT</c>
        /// </summary>
        [EnumMember(Value = "TIMEOUT")]
        Timeout,

        /// <summary>
        /// <c>UNRECOGNIZED_CRITICAL_TAG</c>
        /// </summary>
        [EnumMember(Value = "UNRECOGNIZED_CRITICAL_TAG")]
        UnrecognizedCriticalTag,

        /// <summary>
        /// <c>MALFORMED_RESPONSE</c>
        /// </summary>
        [EnumMember(Value = "MALFORMED_RESPONSE")]
        MalformedResponse
        ,

        /// <summary>
        /// A value the api sent that this version of the client does not know. It is read
        /// as this member rather than failing the whole answer, and a request carrying it is
        /// refused before it is sent: it stands for no value the api accepts.
        /// </summary>
        [EnumMember(Value = "unrecognized")]
        Unrecognized = -1
    }

}
