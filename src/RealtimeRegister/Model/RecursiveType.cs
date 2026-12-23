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
    /// <para>The recursion type for recursive registry calls:</para><list type="bullet"><item><description><c>NONE</c> - No recursion</description></item><item><description><c>AUTHCODE</c> - No recursion, also no partial info when auth code is invalid</description></item><item><description><c>ALL</c> - All (Hosts &amp; Contacts)</description></item><item><description><c>CONTACTS</c> - Contacts used on the domain are queried</description></item><item><description><c>HOSTS</c> - Child hosts of the domain are queried</description></item></list>
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum RecursiveType
    {
        /// <summary>
        /// <c>AUTHCODE</c>
        /// </summary>
        [EnumMember(Value = "AUTHCODE")]
        Authcode = 1,

        /// <summary>
        /// <c>NONE</c>
        /// </summary>
        [EnumMember(Value = "NONE")]
        None = 2,

        /// <summary>
        /// <c>ALL</c>
        /// </summary>
        [EnumMember(Value = "ALL")]
        All = 3,

        /// <summary>
        /// <c>CONTACTS</c>
        /// </summary>
        [EnumMember(Value = "CONTACTS")]
        Contacts = 4,

        /// <summary>
        /// <c>HOSTS</c>
        /// </summary>
        [EnumMember(Value = "HOSTS")]
        Hosts = 5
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
