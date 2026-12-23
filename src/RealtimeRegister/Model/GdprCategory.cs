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
    /// <para>Categorization specific to GDPR compliance:</para><list type="bullet"><item><description><c>EU_BASED</c> - The registry is based in the EU</description></item><item><description><c>ADEQUACY</c> - The registry is in a country with an adequacy decision</description></item><item><description><c>DATA_EXPORT</c> - Data is exported outside the EU</description></item><item><description><c>UNKNOWN</c> - The category is not known</description></item></list>
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum GdprCategory
    {
        /// <summary>
        /// <c>EU_BASED</c>
        /// </summary>
        [EnumMember(Value = "EU_BASED")]
        EuBased = 1,

        /// <summary>
        /// <c>ADEQUACY</c>
        /// </summary>
        [EnumMember(Value = "ADEQUACY")]
        Adequacy = 2,

        /// <summary>
        /// <c>DATA_EXPORT</c>
        /// </summary>
        [EnumMember(Value = "DATA_EXPORT")]
        DataExport = 3,

        /// <summary>
        /// <c>UNKNOWN</c>
        /// </summary>
        [EnumMember(Value = "UNKNOWN")]
        Unknown = 4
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
