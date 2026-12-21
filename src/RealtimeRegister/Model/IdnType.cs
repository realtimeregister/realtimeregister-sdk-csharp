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
    /// <para>The IDN standard the TLD applies:</para><list type="bullet"><item><description><c>IDNA2003</c> - IDNA2003</description></item><item><description><c>IDNA2008</c> - IDNA2008</description></item><item><description><c>UTS46</c> - UTS46</description></item><item><description><c>UTS46_2003</c> - UTS46 in 2003 mode</description></item><item><description><c>UTS46_2003_TRANSITIONAL</c> - UTS46 in 2003 transitional mode</description></item><item><description><c>IDNT</c> - IDNT</description></item></list>
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum IdnType
    {
        /// <summary>
        /// <c>IDNA2003</c>
        /// </summary>
        [EnumMember(Value = "IDNA2003")]
        Idna2003 = 1,

        /// <summary>
        /// <c>IDNA2008</c>
        /// </summary>
        [EnumMember(Value = "IDNA2008")]
        Idna2008 = 2,

        /// <summary>
        /// <c>UTS46</c>
        /// </summary>
        [EnumMember(Value = "UTS46")]
        Uts46 = 3,

        /// <summary>
        /// <c>UTS46_2003</c>
        /// </summary>
        [EnumMember(Value = "UTS46_2003")]
        Uts462003 = 4,

        /// <summary>
        /// <c>UTS46_2003_TRANSITIONAL</c>
        /// </summary>
        [EnumMember(Value = "UTS46_2003_TRANSITIONAL")]
        Uts462003Transitional = 5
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
