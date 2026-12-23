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
    /// <para>A feature supported for the TLD:</para><list type="bullet"><item><description><c>CREATE</c> - Create is supported for the TLD</description></item><item><description><c>RENEW</c> - Explicit renew is supported by the registry. For registries that do not support explicit renewal we allow domains to be renewed up to one month in advance of expiry.</description></item><item><description><c>TRANSFER</c> - Transfer is supported for the TLD</description></item><item><description><c>RESTORE</c> - Restore is supported for the TLD</description></item><item><description><c>UPDATE</c> - Update is supported for the TLD</description></item><item><description><c>PRIVACY_PROTECT</c> - Privacy protect is supported for the TLD</description></item><item><description><c>PUSH_TRANSFER</c> - Push transfer is supported for the TLD</description></item><item><description><c>LOCAL_CONTACT</c> - A local contact is available for the TLD</description></item><item><description><c>REGISTRY_LOCK</c> - Registry lock is supported for the TLD</description></item><item><description><c>DELETE</c> - Delete is supported for the TLD</description></item></list>
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum TldFeature
    {
        /// <summary>
        /// <c>CREATE</c>
        /// </summary>
        [EnumMember(Value = "CREATE")]
        Create = 1,

        /// <summary>
        /// <c>RENEW</c>
        /// </summary>
        [EnumMember(Value = "RENEW")]
        Renew = 2,

        /// <summary>
        /// <c>TRANSFER</c>
        /// </summary>
        [EnumMember(Value = "TRANSFER")]
        Transfer = 3,

        /// <summary>
        /// <c>RESTORE</c>
        /// </summary>
        [EnumMember(Value = "RESTORE")]
        Restore = 4,

        /// <summary>
        /// <c>UPDATE</c>
        /// </summary>
        [EnumMember(Value = "UPDATE")]
        Update = 5,

        /// <summary>
        /// <c>PRIVACY_PROTECT</c>
        /// </summary>
        [EnumMember(Value = "PRIVACY_PROTECT")]
        PrivacyProtect = 6,

        /// <summary>
        /// <c>PUSH_TRANSFER</c>
        /// </summary>
        [EnumMember(Value = "PUSH_TRANSFER")]
        PushTransfer = 7,

        /// <summary>
        /// <c>LOCAL_CONTACT</c>
        /// </summary>
        [EnumMember(Value = "LOCAL_CONTACT")]
        LocalContact = 8,

        /// <summary>
        /// <c>REGISTRY_LOCK</c>
        /// </summary>
        [EnumMember(Value = "REGISTRY_LOCK")]
        RegistryLock = 9,

        /// <summary>
        /// <c>DELETE</c>
        /// </summary>
        [EnumMember(Value = "DELETE")]
        Delete = 10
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
