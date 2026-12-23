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
    /// Defines TransferType
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum TransferType
    {
        /// <summary>
        /// <c>IN</c>
        /// </summary>
        [EnumMember(Value = "IN")]
        In = 1,

        /// <summary>
        /// <c>IN_INTERNAL</c>
        /// </summary>
        [EnumMember(Value = "IN_INTERNAL")]
        InInternal = 2,

        /// <summary>
        /// <c>OUT</c>
        /// </summary>
        [EnumMember(Value = "OUT")]
        Out = 3,

        /// <summary>
        /// <c>OUT_INTERNAL</c>
        /// </summary>
        [EnumMember(Value = "OUT_INTERNAL")]
        OutInternal = 4,

        /// <summary>
        /// <c>OUT_PUSH</c>
        /// </summary>
        [EnumMember(Value = "OUT_PUSH")]
        OutPush = 5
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
