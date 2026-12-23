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
    /// <para>Indicates if a renewal is charged when a transfer is initiated:</para><list type="bullet"><item><description><c>RENEW_UNLESS_GRACE</c> - A renewal is charged unless the domain is in a grace period</description></item><item><description><c>NEW_PERIOD</c> - A new period is added and charged</description></item><item><description><c>NO_CHANGE</c> - The expiry date does not change and nothing is charged</description></item><item><description><c>RENEWAL</c> - A renewal is always charged</description></item></list>
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum RenewalOnTransfer
    {
        /// <summary>
        /// <c>RENEW_UNLESS_GRACE</c>
        /// </summary>
        [EnumMember(Value = "RENEW_UNLESS_GRACE")]
        RenewUnlessGrace = 1,

        /// <summary>
        /// <c>NEW_PERIOD</c>
        /// </summary>
        [EnumMember(Value = "NEW_PERIOD")]
        NewPeriod = 2,

        /// <summary>
        /// <c>NO_CHANGE</c>
        /// </summary>
        [EnumMember(Value = "NO_CHANGE")]
        NoChange = 3,

        /// <summary>
        /// <c>RENEWAL</c>
        /// </summary>
        [EnumMember(Value = "RENEWAL")]
        Renewal = 4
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
