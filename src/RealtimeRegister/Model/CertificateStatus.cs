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
    /// Lifecycle status of a certificate.
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum CertificateStatus
    {
        /// <summary>
        /// <c>ACTIVE</c>
        /// </summary>
        [EnumMember(Value = "ACTIVE")]
        Active = 1,

        /// <summary>
        /// <c>CANCELLED</c>
        /// </summary>
        [EnumMember(Value = "CANCELLED")]
        Cancelled = 2,

        /// <summary>
        /// <c>EXPIRED</c>
        /// </summary>
        [EnumMember(Value = "EXPIRED")]
        Expired = 3,

        /// <summary>
        /// <c>REISSUED</c>
        /// </summary>
        [EnumMember(Value = "REISSUED")]
        Reissued = 4,

        /// <summary>
        /// <c>REVOKED</c>
        /// </summary>
        [EnumMember(Value = "REVOKED")]
        Revoked = 5,

        /// <summary>
        /// <c>RENEWED</c>
        /// </summary>
        [EnumMember(Value = "RENEWED")]
        Renewed = 6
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
