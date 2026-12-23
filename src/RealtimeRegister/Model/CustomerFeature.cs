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
    /// A feature that can be enabled for a customer
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum CustomerFeature
    {
        /// <summary>
        /// <c>DOMAIN_ADD_PERIOD</c>
        /// </summary>
        [EnumMember(Value = "DOMAIN_ADD_PERIOD")]
        DomainAddPeriod = 1,

        /// <summary>
        /// <c>DOMAIN_RENEW_PERIOD</c>
        /// </summary>
        [EnumMember(Value = "DOMAIN_RENEW_PERIOD")]
        DomainRenewPeriod = 2,

        /// <summary>
        /// <c>DOMAIN_AUTO_RENEW_PERIOD</c>
        /// </summary>
        [EnumMember(Value = "DOMAIN_AUTO_RENEW_PERIOD")]
        DomainAutoRenewPeriod = 3,

        /// <summary>
        /// <c>DOMAIN_TRANSFER_PERIOD</c>
        /// </summary>
        [EnumMember(Value = "DOMAIN_TRANSFER_PERIOD")]
        DomainTransferPeriod = 4,

        /// <summary>
        /// <c>DOMAIN_EXCLUDE_PARKING</c>
        /// </summary>
        [EnumMember(Value = "DOMAIN_EXCLUDE_PARKING")]
        DomainExcludeParking = 5,

        /// <summary>
        /// <c>DOMAIN_EXCLUDE_AFTERMARKET</c>
        /// </summary>
        [EnumMember(Value = "DOMAIN_EXCLUDE_AFTERMARKET")]
        DomainExcludeAftermarket = 6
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
