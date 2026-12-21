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
    /// Defines BulkPushBrandOption
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum BulkPushBrandOption
    {
        /// <summary>
        /// <c>COPY_WITH_PREFIX</c>
        /// </summary>
        [EnumMember(Value = "COPY_WITH_PREFIX")]
        CopyWithPrefix = 1,

        /// <summary>
        /// <c>COPY_WITHOUT_PREFIX</c>
        /// </summary>
        [EnumMember(Value = "COPY_WITHOUT_PREFIX")]
        CopyWithoutPrefix = 2,

        /// <summary>
        /// <c>USE_SPECIFIC_BRAND_FOR_ALL_DOMAINS</c>
        /// </summary>
        [EnumMember(Value = "USE_SPECIFIC_BRAND_FOR_ALL_DOMAINS")]
        UseSpecificBrandForAllDomains = 3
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
