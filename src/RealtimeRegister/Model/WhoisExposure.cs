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
    /// <para>Indication of the data publicly exposed over whois, port 43 and web:</para><list type="bullet"><item><description><c>NONE</c> - No registrant data is exposed</description></item><item><description><c>LIMITED</c> - Part of the registrant data is exposed</description></item><item><description><c>FULL</c> - All registrant data is exposed</description></item><item><description><c>UNKNOWN</c> - The exposure is not known</description></item></list>
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum WhoisExposure
    {
        /// <summary>
        /// <c>NONE</c>
        /// </summary>
        [EnumMember(Value = "NONE")]
        None = 1,

        /// <summary>
        /// <c>LIMITED</c>
        /// </summary>
        [EnumMember(Value = "LIMITED")]
        Limited = 2,

        /// <summary>
        /// <c>FULL</c>
        /// </summary>
        [EnumMember(Value = "FULL")]
        Full = 3,

        /// <summary>
        /// <c>UNKNOWN</c>
        /// </summary>
        [EnumMember(Value = "UNKNOWN")]
        Unknown = 4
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
