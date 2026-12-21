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
    /// <para>Type of premium support the TLD offers:</para><list type="bullet"><item><description><c>NO</c> - Premium domains are not supported</description></item><item><description><c>REGULAR</c> - Premium domains are supported</description></item><item><description><c>CREATE_ONLY</c> - Premium pricing only applies on create</description></item><item><description><c>TRANSFER_FROM_REGISTRY</c> - Premium pricing is retrieved from the registry on transfer</description></item></list>
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum PremiumSupport
    {
        /// <summary>
        /// <c>NO</c>
        /// </summary>
        [EnumMember(Value = "NO")]
        No = 1,

        /// <summary>
        /// <c>REGULAR</c>
        /// </summary>
        [EnumMember(Value = "REGULAR")]
        Regular = 2,

        /// <summary>
        /// <c>CREATE_ONLY</c>
        /// </summary>
        [EnumMember(Value = "CREATE_ONLY")]
        CreateOnly = 3,

        /// <summary>
        /// <c>TRANSFER_FROM_REGISTRY</c>
        /// </summary>
        [EnumMember(Value = "TRANSFER_FROM_REGISTRY")]
        TransferFromRegistry = 4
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
