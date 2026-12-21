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
    /// The SSL certificate provider.
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum SslProvider
    {
        /// <summary>
        /// <c>XOLPHIN</c>
        /// </summary>
        [EnumMember(Value = "XOLPHIN")]
        Xolphin = 1,

        /// <summary>
        /// <c>SECTIGO</c>
        /// </summary>
        [EnumMember(Value = "SECTIGO")]
        Sectigo = 2,

        /// <summary>
        /// <c>DIGICERT</c>
        /// </summary>
        [EnumMember(Value = "DIGICERT")]
        Digicert = 3,

        /// <summary>
        /// <c>DIGICERT_2</c>
        /// </summary>
        [EnumMember(Value = "DIGICERT_2")]
        Digicert2 = 4,

        /// <summary>
        /// <c>DIGICERT_3</c>
        /// </summary>
        [EnumMember(Value = "DIGICERT_3")]
        Digicert3 = 5,

        /// <summary>
        /// <c>DIGICERT_4</c>
        /// </summary>
        [EnumMember(Value = "DIGICERT_4")]
        Digicert4 = 6,

        /// <summary>
        /// <c>DIGICERT_5</c>
        /// </summary>
        [EnumMember(Value = "DIGICERT_5")]
        Digicert5 = 7,

        /// <summary>
        /// <c>MOCKUP</c>
        /// </summary>
        [EnumMember(Value = "MOCKUP")]
        Mockup = 8,

        /// <summary>
        /// <c>EXTERNAL</c>
        /// </summary>
        [EnumMember(Value = "EXTERNAL")]
        External = 9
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
