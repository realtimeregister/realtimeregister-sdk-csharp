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
    /// An optional feature of an SSL product.
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum SslProductFeature
    {
        /// <summary>
        /// <c>REISSUE</c>
        /// </summary>
        [EnumMember(Value = "REISSUE")]
        Reissue = 1,

        /// <summary>
        /// <c>WILDCARD</c>
        /// </summary>
        [EnumMember(Value = "WILDCARD")]
        Wildcard = 2,

        /// <summary>
        /// <c>WWW_INCLUDED</c>
        /// </summary>
        [EnumMember(Value = "WWW_INCLUDED")]
        WwwIncluded = 3,

        /// <summary>
        /// <c>NON_WWW_INCLUDED</c>
        /// </summary>
        [EnumMember(Value = "NON_WWW_INCLUDED")]
        NonWwwIncluded = 4,

        /// <summary>
        /// <c>OCSP_MUST_STAPLE</c>
        /// </summary>
        [EnumMember(Value = "OCSP_MUST_STAPLE")]
        OcspMustStaple = 5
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
