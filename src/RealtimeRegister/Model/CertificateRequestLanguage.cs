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
    /// Language of a certificate request.
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum CertificateRequestLanguage
    {
        /// <summary>
        /// <c>EN</c>
        /// </summary>
        [EnumMember(Value = "EN")]
        En = 1,

        /// <summary>
        /// <c>NL</c>
        /// </summary>
        [EnumMember(Value = "NL")]
        Nl = 2,

        /// <summary>
        /// <c>FR</c>
        /// </summary>
        [EnumMember(Value = "FR")]
        Fr = 3,

        /// <summary>
        /// <c>CN</c>
        /// </summary>
        [EnumMember(Value = "CN")]
        Cn = 4,

        /// <summary>
        /// <c>DE</c>
        /// </summary>
        [EnumMember(Value = "DE")]
        De = 5,

        /// <summary>
        /// <c>IT</c>
        /// </summary>
        [EnumMember(Value = "IT")]
        It = 6,

        /// <summary>
        /// <c>JP</c>
        /// </summary>
        [EnumMember(Value = "JP")]
        Jp = 7,

        /// <summary>
        /// <c>KR</c>
        /// </summary>
        [EnumMember(Value = "KR")]
        Kr = 8,

        /// <summary>
        /// <c>PT</c>
        /// </summary>
        [EnumMember(Value = "PT")]
        Pt = 9,

        /// <summary>
        /// <c>RU</c>
        /// </summary>
        [EnumMember(Value = "RU")]
        Ru = 10,

        /// <summary>
        /// <c>ES</c>
        /// </summary>
        [EnumMember(Value = "ES")]
        Es = 11,

        /// <summary>
        /// <c>DK</c>
        /// </summary>
        [EnumMember(Value = "DK")]
        Dk = 12,

        /// <summary>
        /// <c>SV</c>
        /// </summary>
        [EnumMember(Value = "SV")]
        Sv = 13,

        /// <summary>
        /// <c>TR</c>
        /// </summary>
        [EnumMember(Value = "TR")]
        Tr = 14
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
