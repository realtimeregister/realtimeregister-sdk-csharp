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
    /// Language for SiteLock content.
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum SiteLockLanguage
    {
        /// <summary>
        /// <c>EN</c>
        /// </summary>
        [EnumMember(Value = "EN")]
        En = 1,

        /// <summary>
        /// <c>DE</c>
        /// </summary>
        [EnumMember(Value = "DE")]
        De = 2,

        /// <summary>
        /// <c>ES</c>
        /// </summary>
        [EnumMember(Value = "ES")]
        Es = 3,

        /// <summary>
        /// <c>FR</c>
        /// </summary>
        [EnumMember(Value = "FR")]
        Fr = 4,

        /// <summary>
        /// <c>NL</c>
        /// </summary>
        [EnumMember(Value = "NL")]
        Nl = 5,

        /// <summary>
        /// <c>IT</c>
        /// </summary>
        [EnumMember(Value = "IT")]
        It = 6,

        /// <summary>
        /// <c>PT</c>
        /// </summary>
        [EnumMember(Value = "PT")]
        Pt = 7,

        /// <summary>
        /// <c>EL</c>
        /// </summary>
        [EnumMember(Value = "EL")]
        El = 8,

        /// <summary>
        /// <c>JP</c>
        /// </summary>
        [EnumMember(Value = "JP")]
        Jp = 9,

        /// <summary>
        /// <c>ZH</c>
        /// </summary>
        [EnumMember(Value = "ZH")]
        Zh = 10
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
