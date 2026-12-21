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
    /// Defines PaymentMethod
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum PaymentMethod
    {
        /// <summary>
        /// <c>IDEAL</c>
        /// </summary>
        [EnumMember(Value = "IDEAL")]
        Ideal = 1,

        /// <summary>
        /// <c>PAYPAL</c>
        /// </summary>
        [EnumMember(Value = "PAYPAL")]
        Paypal = 2,

        /// <summary>
        /// <c>VISA</c>
        /// </summary>
        [EnumMember(Value = "VISA")]
        Visa = 3,

        /// <summary>
        /// <c>MASTERCARD</c>
        /// </summary>
        [EnumMember(Value = "MASTERCARD")]
        Mastercard = 4,

        /// <summary>
        /// <c>AMERICAN_EXPRESS</c>
        /// </summary>
        [EnumMember(Value = "AMERICAN_EXPRESS")]
        AmericanExpress = 5,

        /// <summary>
        /// <c>BANK_TRANSFER</c>
        /// </summary>
        [EnumMember(Value = "BANK_TRANSFER")]
        BankTransfer = 6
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
