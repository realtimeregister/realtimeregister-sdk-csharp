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
    /// Method used to validate a contact.
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum ContactVerificationMethod
    {
        /// <summary>
        /// <c>REACHABILITY</c>
        /// </summary>
        [EnumMember(Value = "REACHABILITY")]
        Reachability = 1,

        /// <summary>
        /// <c>ELECTRONIC_DOCUMENT</c>
        /// </summary>
        [EnumMember(Value = "ELECTRONIC_DOCUMENT")]
        ElectronicDocument = 2,

        /// <summary>
        /// <c>PHYSICAL_DOCUMENT</c>
        /// </summary>
        [EnumMember(Value = "PHYSICAL_DOCUMENT")]
        PhysicalDocument = 3,

        /// <summary>
        /// <c>EID_AUTH</c>
        /// </summary>
        [EnumMember(Value = "EID_AUTH")]
        EidAuth = 4,

        /// <summary>
        /// <c>TRANSACTION</c>
        /// </summary>
        [EnumMember(Value = "TRANSACTION")]
        Transaction = 5,

        /// <summary>
        /// <c>DATA</c>
        /// </summary>
        [EnumMember(Value = "DATA")]
        Data = 6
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
