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
    /// Defines NotificationRuleMethod
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum NotificationRuleMethod
    {
        /// <summary>
        /// <c>QUEUE</c>
        /// </summary>
        [EnumMember(Value = "QUEUE")]
        Queue = 1,

        /// <summary>
        /// <c>EMAIL</c>
        /// </summary>
        [EnumMember(Value = "EMAIL")]
        Email = 2,

        /// <summary>
        /// <c>WEBHOOK</c>
        /// </summary>
        [EnumMember(Value = "WEBHOOK")]
        Webhook = 3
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
