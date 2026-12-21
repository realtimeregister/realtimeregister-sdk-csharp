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
    /// <para>The validation type used for a DCV entry</para><list type="bullet"><item><description><c>EMAIL</c> - Email</description></item><item><description><c>FILE</c> - File</description></item><item><description><c>DNS</c> - DNS</description></item></list>
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum DcvType
    {
        /// <summary>
        /// <c>EMAIL</c>
        /// </summary>
        [EnumMember(Value = "EMAIL")]
        Email = 1,

        /// <summary>
        /// <c>FILE</c>
        /// </summary>
        [EnumMember(Value = "FILE")]
        File = 2,

        /// <summary>
        /// <c>DNS</c>
        /// </summary>
        [EnumMember(Value = "DNS")]
        Dns = 3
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
