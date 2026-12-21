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
    /// Defines PrivacyProtectSetting
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum PrivacyProtectSetting
    {
        /// <summary>
        /// <c>DISABLED</c>
        /// </summary>
        [EnumMember(Value = "DISABLED")]
        Disabled = 1,

        /// <summary>
        /// <c>WHEN_FREE</c>
        /// </summary>
        [EnumMember(Value = "WHEN_FREE")]
        WhenFree = 2,

        /// <summary>
        /// <c>ENABLED</c>
        /// </summary>
        [EnumMember(Value = "ENABLED")]
        Enabled = 3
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
