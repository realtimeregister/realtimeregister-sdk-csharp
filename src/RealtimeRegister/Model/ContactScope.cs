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
    /// <para>The scope for the usage of a contact:</para><list type="bullet"><item><description><c>REGISTRY</c> - The contact is stored at the registry</description></item><item><description><c>REGISTRY_PARTIAL</c> - Part of the contact is stored at the registry</description></item><item><description><c>REGISTRAR</c> - The contact is only stored at the registrar</description></item><item><description><c>IGNORED</c> - The contact is not used</description></item></list>
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum ContactScope
    {
        /// <summary>
        /// <c>REGISTRY</c>
        /// </summary>
        [EnumMember(Value = "REGISTRY")]
        Registry = 1,

        /// <summary>
        /// <c>REGISTRY_PARTIAL</c>
        /// </summary>
        [EnumMember(Value = "REGISTRY_PARTIAL")]
        RegistryPartial = 2,

        /// <summary>
        /// <c>REGISTRAR</c>
        /// </summary>
        [EnumMember(Value = "REGISTRAR")]
        Registrar = 3,

        /// <summary>
        /// <c>IGNORED</c>
        /// </summary>
        [EnumMember(Value = "IGNORED")]
        Ignored = 4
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
