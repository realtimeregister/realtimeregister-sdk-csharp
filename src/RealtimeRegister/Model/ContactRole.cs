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
    /// <para>The contact role</para><list type="bullet"><item><description><c>ADMIN</c> - Administrative contact</description></item><item><description><c>BILLING</c> - Billing contact</description></item><item><description><c>TECH</c> - Technical contact</description></item></list>
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum ContactRole
    {
        /// <summary>
        /// <c>ADMIN</c>
        /// </summary>
        [EnumMember(Value = "ADMIN")]
        Admin = 1,

        /// <summary>
        /// <c>TECH</c>
        /// </summary>
        [EnumMember(Value = "TECH")]
        Tech = 2,

        /// <summary>
        /// <c>BILLING</c>
        /// </summary>
        [EnumMember(Value = "BILLING")]
        Billing = 3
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
