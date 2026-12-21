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
    /// <para>The domain status:</para><list type="bullet"><item><description><c>OK</c> - Ok</description></item><item><description><c>INACTIVE</c> - Inactive</description></item><item><description><c>PENDING_TRANSFER</c> - Pending transfer</description></item><item><description><c>PENDING_RENEW</c> - Pending renew</description></item><item><description><c>PENDING_UPDATE</c> - Pending update</description></item><item><description><c>DELETE_REQUESTED</c> - Delete requested</description></item><item><description><c>PENDING_DELETE</c> - Pending delete</description></item><item><description><c>ADD_PERIOD</c> - Add period</description></item><item><description><c>RENEW_PERIOD</c> - Renew period</description></item><item><description><c>AUTO_RENEW_PERIOD</c> - Auto renew period</description></item><item><description><c>TRANSFER_PERIOD</c> - Transfer period</description></item><item><description><c>REDEMPTION_PERIOD</c> - Redemption period</description></item><item><description><c>PENDING_RESTORE</c> - Pending restore</description></item><item><description><c>CLIENT_HOLD</c> - Client hold</description></item><item><description><c>CLIENT_DELETE_PROHIBITED</c> - Client delete prohibited</description></item><item><description><c>CLIENT_UPDATE_PROHIBITED</c> - Client update prohibited</description></item><item><description><c>CLIENT_RENEW_PROHIBITED</c> - Client renew prohibited</description></item><item><description><c>CLIENT_TRANSFER_PROHIBITED</c> - Client transfer prohibited</description></item><item><description><c>REGISTRAR_HOLD</c> - Registrar hold</description></item><item><description><c>REGISTRAR_DELETE_PROHIBITED</c> - Registrar delete prohibited</description></item><item><description><c>REGISTRAR_UPDATE_PROHIBITED</c> - Registrar update prohibited</description></item><item><description><c>REGISTRAR_RENEW_PROHIBITED</c> - Registrar renew prohibited</description></item><item><description><c>REGISTRAR_TRANSFER_PROHIBITED</c> - Registrar transfer prohibited</description></item><item><description><c>SERVER_HOLD</c> - Server hold</description></item><item><description><c>SERVER_DELETE_PROHIBITED</c> - Server delete prohibited</description></item><item><description><c>SERVER_UPDATE_PROHIBITED</c> - Server update prohibited</description></item><item><description><c>SERVER_RENEW_PROHIBITED</c> - Server renew prohibited</description></item><item><description><c>SERVER_TRANSFER_PROHIBITED</c> - Server transfer prohibited</description></item><item><description><c>PENDING_VALIDATION</c> - Domain pending registrant validation</description></item><item><description><c>PRIVACY_PROTECT_PROHIBITED</c> - Privacy protect prohibited</description></item><item><description><c>EXPIRED</c> - Domain has expired</description></item><item><description><c>IRTPC_TRANSFER_PROHIBITED</c> - Transfer prohibited due to IRTP-C</description></item></list>
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum DomainStatus
    {
        /// <summary>
        /// <c>OK</c>
        /// </summary>
        [EnumMember(Value = "OK")]
        Ok = 1,

        /// <summary>
        /// <c>INACTIVE</c>
        /// </summary>
        [EnumMember(Value = "INACTIVE")]
        Inactive = 2,

        /// <summary>
        /// <c>PENDING_TRANSFER</c>
        /// </summary>
        [EnumMember(Value = "PENDING_TRANSFER")]
        PendingTransfer = 3,

        /// <summary>
        /// <c>CLIENT_TRANSFER_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "CLIENT_TRANSFER_PROHIBITED")]
        ClientTransferProhibited = 4,

        /// <summary>
        /// <c>SERVER_TRANSFER_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "SERVER_TRANSFER_PROHIBITED")]
        ServerTransferProhibited = 5,

        /// <summary>
        /// <c>REGISTRAR_TRANSFER_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "REGISTRAR_TRANSFER_PROHIBITED")]
        RegistrarTransferProhibited = 6,

        /// <summary>
        /// <c>PENDING_RENEW</c>
        /// </summary>
        [EnumMember(Value = "PENDING_RENEW")]
        PendingRenew = 7,

        /// <summary>
        /// <c>CLIENT_RENEW_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "CLIENT_RENEW_PROHIBITED")]
        ClientRenewProhibited = 8,

        /// <summary>
        /// <c>SERVER_RENEW_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "SERVER_RENEW_PROHIBITED")]
        ServerRenewProhibited = 9,

        /// <summary>
        /// <c>REGISTRAR_RENEW_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "REGISTRAR_RENEW_PROHIBITED")]
        RegistrarRenewProhibited = 10,

        /// <summary>
        /// <c>PENDING_UPDATE</c>
        /// </summary>
        [EnumMember(Value = "PENDING_UPDATE")]
        PendingUpdate = 11,

        /// <summary>
        /// <c>CLIENT_UPDATE_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "CLIENT_UPDATE_PROHIBITED")]
        ClientUpdateProhibited = 12,

        /// <summary>
        /// <c>SERVER_UPDATE_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "SERVER_UPDATE_PROHIBITED")]
        ServerUpdateProhibited = 13,

        /// <summary>
        /// <c>REGISTRAR_UPDATE_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "REGISTRAR_UPDATE_PROHIBITED")]
        RegistrarUpdateProhibited = 14,

        /// <summary>
        /// <c>CLIENT_HOLD</c>
        /// </summary>
        [EnumMember(Value = "CLIENT_HOLD")]
        ClientHold = 15,

        /// <summary>
        /// <c>SERVER_HOLD</c>
        /// </summary>
        [EnumMember(Value = "SERVER_HOLD")]
        ServerHold = 16,

        /// <summary>
        /// <c>REGISTRAR_HOLD</c>
        /// </summary>
        [EnumMember(Value = "REGISTRAR_HOLD")]
        RegistrarHold = 17,

        /// <summary>
        /// <c>DELETE_REQUESTED</c>
        /// </summary>
        [EnumMember(Value = "DELETE_REQUESTED")]
        DeleteRequested = 18,

        /// <summary>
        /// <c>ADD_PERIOD</c>
        /// </summary>
        [EnumMember(Value = "ADD_PERIOD")]
        AddPeriod = 19,

        /// <summary>
        /// <c>AUTO_RENEW_PERIOD</c>
        /// </summary>
        [EnumMember(Value = "AUTO_RENEW_PERIOD")]
        AutoRenewPeriod = 20,

        /// <summary>
        /// <c>RENEW_PERIOD</c>
        /// </summary>
        [EnumMember(Value = "RENEW_PERIOD")]
        RenewPeriod = 21,

        /// <summary>
        /// <c>TRANSFER_PERIOD</c>
        /// </summary>
        [EnumMember(Value = "TRANSFER_PERIOD")]
        TransferPeriod = 22,

        /// <summary>
        /// <c>REDEMPTION_PERIOD</c>
        /// </summary>
        [EnumMember(Value = "REDEMPTION_PERIOD")]
        RedemptionPeriod = 23,

        /// <summary>
        /// <c>PENDING_RESTORE</c>
        /// </summary>
        [EnumMember(Value = "PENDING_RESTORE")]
        PendingRestore = 24,

        /// <summary>
        /// <c>PENDING_DELETE</c>
        /// </summary>
        [EnumMember(Value = "PENDING_DELETE")]
        PendingDelete = 25,

        /// <summary>
        /// <c>CLIENT_DELETE_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "CLIENT_DELETE_PROHIBITED")]
        ClientDeleteProhibited = 26,

        /// <summary>
        /// <c>SERVER_DELETE_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "SERVER_DELETE_PROHIBITED")]
        ServerDeleteProhibited = 27,

        /// <summary>
        /// <c>REGISTRAR_DELETE_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "REGISTRAR_DELETE_PROHIBITED")]
        RegistrarDeleteProhibited = 28,

        /// <summary>
        /// <c>PENDING_VALIDATION</c>
        /// </summary>
        [EnumMember(Value = "PENDING_VALIDATION")]
        PendingValidation = 29,

        /// <summary>
        /// <c>PRIVACY_PROTECT_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "PRIVACY_PROTECT_PROHIBITED")]
        PrivacyProtectProhibited = 30,

        /// <summary>
        /// <c>EXPIRED</c>
        /// </summary>
        [EnumMember(Value = "EXPIRED")]
        Expired = 31,

        /// <summary>
        /// <c>IRTPC_TRANSFER_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "IRTPC_TRANSFER_PROHIBITED")]
        IrtpcTransferProhibited = 32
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
