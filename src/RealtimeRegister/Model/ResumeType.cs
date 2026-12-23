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
    /// <para>The way a process can be resumed:</para><list type="bullet"><item><description><c>PROVIDER</c> - Provider</description></item><item><description><c>TIMER</c> - Timer</description></item><item><description><c>MANUAL</c> - Manual</description></item><item><description><c>INTERNAL</c> - Internal</description></item><item><description><c>RESEND</c> - Resend is allowed</description></item><item><description><c>CANCEL</c> - Cancel is allowed</description></item></list>
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum ResumeType
    {
        /// <summary>
        /// <c>PROVIDER</c>
        /// </summary>
        [EnumMember(Value = "PROVIDER")]
        Provider = 1,

        /// <summary>
        /// <c>TIMER</c>
        /// </summary>
        [EnumMember(Value = "TIMER")]
        Timer = 2,

        /// <summary>
        /// <c>MANUAL</c>
        /// </summary>
        [EnumMember(Value = "MANUAL")]
        Manual = 3,

        /// <summary>
        /// <c>INTERNAL</c>
        /// </summary>
        [EnumMember(Value = "INTERNAL")]
        Internal = 4,

        /// <summary>
        /// <c>RESEND</c>
        /// </summary>
        [EnumMember(Value = "RESEND")]
        Resend = 5,

        /// <summary>
        /// <c>CANCEL</c>
        /// </summary>
        [EnumMember(Value = "CANCEL")]
        Cancel = 6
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
