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
    /// Defines BillableAction
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum BillableAction
    {
        /// <summary>
        /// <c>CREATE</c>
        /// </summary>
        [EnumMember(Value = "CREATE")]
        Create = 1,

        /// <summary>
        /// <c>TRANSFER</c>
        /// </summary>
        [EnumMember(Value = "TRANSFER")]
        Transfer = 2,

        /// <summary>
        /// <c>RENEW</c>
        /// </summary>
        [EnumMember(Value = "RENEW")]
        Renew = 3,

        /// <summary>
        /// <c>RESTORE</c>
        /// </summary>
        [EnumMember(Value = "RESTORE")]
        Restore = 4,

        /// <summary>
        /// <c>TRANSFER_RESTORE</c>
        /// </summary>
        [EnumMember(Value = "TRANSFER_RESTORE")]
        TransferRestore = 5,

        /// <summary>
        /// <c>UPDATE</c>
        /// </summary>
        [EnumMember(Value = "UPDATE")]
        Update = 6,

        /// <summary>
        /// <c>REGISTRANT_CHANGE</c>
        /// </summary>
        [EnumMember(Value = "REGISTRANT_CHANGE")]
        RegistrantChange = 7,

        /// <summary>
        /// <c>PRIVACY_PROTECT</c>
        /// </summary>
        [EnumMember(Value = "PRIVACY_PROTECT")]
        PrivacyProtect = 8,

        /// <summary>
        /// <c>LOCAL_CONTACT</c>
        /// </summary>
        [EnumMember(Value = "LOCAL_CONTACT")]
        LocalContact = 9,

        /// <summary>
        /// <c>NEGATIVE_MARKUP</c>
        /// </summary>
        [EnumMember(Value = "NEGATIVE_MARKUP")]
        NegativeMarkup = 10,

        /// <summary>
        /// <c>REQUEST</c>
        /// </summary>
        [EnumMember(Value = "REQUEST")]
        Request = 11,

        /// <summary>
        /// <c>EXTRA_WILDCARD</c>
        /// </summary>
        [EnumMember(Value = "EXTRA_WILDCARD")]
        ExtraWildcard = 12,

        /// <summary>
        /// <c>EXTRA_DOMAIN</c>
        /// </summary>
        [EnumMember(Value = "EXTRA_DOMAIN")]
        ExtraDomain = 13,

        /// <summary>
        /// <c>REGISTRY_LOCK</c>
        /// </summary>
        [EnumMember(Value = "REGISTRY_LOCK")]
        RegistryLock = 14,

        /// <summary>
        /// <c>EXTRA_USER</c>
        /// </summary>
        [EnumMember(Value = "EXTRA_USER")]
        ExtraUser = 15,

        /// <summary>
        /// <c>EXTRA_BRAND</c>
        /// </summary>
        [EnumMember(Value = "EXTRA_BRAND")]
        ExtraBrand = 16,

        /// <summary>
        /// <c>EXTRA_RECORDS</c>
        /// </summary>
        [EnumMember(Value = "EXTRA_RECORDS")]
        ExtraRecords = 17,

        /// <summary>
        /// <c>ROUNDING_REMAINDER</c>
        /// </summary>
        [EnumMember(Value = "ROUNDING_REMAINDER")]
        RoundingRemainder = 18,

        /// <summary>
        /// <c>DOMAIN</c>
        /// </summary>
        [EnumMember(Value = "DOMAIN")]
        Domain = 19,

        /// <summary>
        /// <c>WILDCARD</c>
        /// </summary>
        [EnumMember(Value = "WILDCARD")]
        Wildcard = 20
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
