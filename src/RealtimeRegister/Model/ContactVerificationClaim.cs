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
    /// A category of contact data verified during contact validation.
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum ContactVerificationClaim
    {
        /// <summary>
        /// <c>EMAIL</c>
        /// </summary>
        [EnumMember(Value = "EMAIL")]
        Email = 1,

        /// <summary>
        /// <c>VOICE</c>
        /// </summary>
        [EnumMember(Value = "VOICE")]
        Voice = 2,

        /// <summary>
        /// <c>NAME</c>
        /// </summary>
        [EnumMember(Value = "NAME")]
        Name = 3,

        /// <summary>
        /// <c>ADDRESS</c>
        /// </summary>
        [EnumMember(Value = "ADDRESS")]
        Address = 4,

        /// <summary>
        /// <c>ORGANIZATION</c>
        /// </summary>
        [EnumMember(Value = "ORGANIZATION")]
        Organization = 5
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
