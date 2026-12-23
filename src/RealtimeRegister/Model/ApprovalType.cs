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
    /// <para>Indicates for whom you are acting as a designated agent:</para><list type="bullet"><item><description><c>NONE</c> - Not acting as designated agent</description></item><item><description><c>OLD</c> - Designated agent for the old registrant</description></item><item><description><c>NEW</c> - Designated agent for the new registrant</description></item><item><description><c>BOTH</c> - Designated agent for both the old and the new registrant</description></item></list>
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum ApprovalType
    {
        /// <summary>
        /// <c>NONE</c>
        /// </summary>
        [EnumMember(Value = "NONE")]
        None = 1,

        /// <summary>
        /// <c>OLD</c>
        /// </summary>
        [EnumMember(Value = "OLD")]
        Old = 2,

        /// <summary>
        /// <c>NEW</c>
        /// </summary>
        [EnumMember(Value = "NEW")]
        New = 3,

        /// <summary>
        /// <c>BOTH</c>
        /// </summary>
        [EnumMember(Value = "BOTH")]
        Both = 4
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
