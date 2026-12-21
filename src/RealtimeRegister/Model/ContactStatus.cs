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
    /// Status of a contact.
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum ContactStatus
    {
        /// <summary>
        /// <c>OK</c>
        /// </summary>
        [EnumMember(Value = "OK")]
        Ok = 1,

        /// <summary>
        /// <c>PENDING_TRANSFER</c>
        /// </summary>
        [EnumMember(Value = "PENDING_TRANSFER")]
        PendingTransfer = 2,

        /// <summary>
        /// <c>CLIENT_TRANSFER_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "CLIENT_TRANSFER_PROHIBITED")]
        ClientTransferProhibited = 3,

        /// <summary>
        /// <c>SERVER_TRANSFER_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "SERVER_TRANSFER_PROHIBITED")]
        ServerTransferProhibited = 4,

        /// <summary>
        /// <c>PENDING_UPDATE</c>
        /// </summary>
        [EnumMember(Value = "PENDING_UPDATE")]
        PendingUpdate = 5,

        /// <summary>
        /// <c>CLIENT_UPDATE_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "CLIENT_UPDATE_PROHIBITED")]
        ClientUpdateProhibited = 6,

        /// <summary>
        /// <c>SERVER_UPDATE_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "SERVER_UPDATE_PROHIBITED")]
        ServerUpdateProhibited = 7,

        /// <summary>
        /// <c>PENDING_DELETE</c>
        /// </summary>
        [EnumMember(Value = "PENDING_DELETE")]
        PendingDelete = 8,

        /// <summary>
        /// <c>CLIENT_DELETE_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "CLIENT_DELETE_PROHIBITED")]
        ClientDeleteProhibited = 9,

        /// <summary>
        /// <c>SERVER_DELETE_PROHIBITED</c>
        /// </summary>
        [EnumMember(Value = "SERVER_DELETE_PROHIBITED")]
        ServerDeleteProhibited = 10,

        /// <summary>
        /// <c>PENDING_CREATE</c>
        /// </summary>
        [EnumMember(Value = "PENDING_CREATE")]
        PendingCreate = 11,

        /// <summary>
        /// <c>LINKED</c>
        /// </summary>
        [EnumMember(Value = "LINKED")]
        Linked = 12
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
