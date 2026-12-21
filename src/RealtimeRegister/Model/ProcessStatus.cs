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
    /// <para>The status of the process:</para><list type="bullet"><item><description><c>NEW</c> - New</description></item><item><description><c>VALIDATED</c> - Validated</description></item><item><description><c>RUNNING</c> - Running</description></item><item><description><c>COMPLETED</c> - Completed</description></item><item><description><c>INVALID</c> - Invalid</description></item><item><description><c>CANCELLED</c> - Cancelled</description></item><item><description><c>FAILED</c> - Failed</description></item><item><description><c>IN_DOUBT</c> - In unresolved error state</description></item><item><description><c>SCHEDULED</c> - Scheduled</description></item><item><description><c>SUSPENDED</c> - Suspended</description></item></list>
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum ProcessStatus
    {
        /// <summary>
        /// <c>NEW</c>
        /// </summary>
        [EnumMember(Value = "NEW")]
        New = 1,

        /// <summary>
        /// <c>VALIDATED</c>
        /// </summary>
        [EnumMember(Value = "VALIDATED")]
        Validated = 2,

        /// <summary>
        /// <c>RUNNING</c>
        /// </summary>
        [EnumMember(Value = "RUNNING")]
        Running = 3,

        /// <summary>
        /// <c>COMPLETED</c>
        /// </summary>
        [EnumMember(Value = "COMPLETED")]
        Completed = 4,

        /// <summary>
        /// <c>INVALID</c>
        /// </summary>
        [EnumMember(Value = "INVALID")]
        Invalid = 5,

        /// <summary>
        /// <c>CANCELLED</c>
        /// </summary>
        [EnumMember(Value = "CANCELLED")]
        Cancelled = 6,

        /// <summary>
        /// <c>FAILED</c>
        /// </summary>
        [EnumMember(Value = "FAILED")]
        Failed = 7,

        /// <summary>
        /// <c>IN_DOUBT</c>
        /// </summary>
        [EnumMember(Value = "IN_DOUBT")]
        InDoubt = 8,

        /// <summary>
        /// <c>SCHEDULED</c>
        /// </summary>
        [EnumMember(Value = "SCHEDULED")]
        Scheduled = 9,

        /// <summary>
        /// <c>SUSPENDED</c>
        /// </summary>
        [EnumMember(Value = "SUSPENDED")]
        Suspended = 10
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
