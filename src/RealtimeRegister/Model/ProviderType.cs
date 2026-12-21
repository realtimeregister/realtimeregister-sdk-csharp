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
    /// Type of external provider.
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum ProviderType
    {
        /// <summary>
        /// <c>REGISTRY</c>
        /// </summary>
        [EnumMember(Value = "REGISTRY")]
        Registry = 1,

        /// <summary>
        /// <c>SSL_PROVIDER</c>
        /// </summary>
        [EnumMember(Value = "SSL_PROVIDER")]
        SslProvider = 2,

        /// <summary>
        /// <c>DNS_PROVIDER</c>
        /// </summary>
        [EnumMember(Value = "DNS_PROVIDER")]
        DnsProvider = 3,

        /// <summary>
        /// <c>SITELOCK</c>
        /// </summary>
        [EnumMember(Value = "SITELOCK")]
        Sitelock = 4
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
