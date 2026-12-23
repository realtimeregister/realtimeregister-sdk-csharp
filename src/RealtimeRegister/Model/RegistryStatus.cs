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
    /// Defines RegistryStatus
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum RegistryStatus
    {
        /// <summary>
        /// <c>CLIENT_APPROVED</c>
        /// </summary>
        [EnumMember(Value = "CLIENT_APPROVED")]
        ClientApproved = 1,

        /// <summary>
        /// <c>CLIENT_CANCELLED</c>
        /// </summary>
        [EnumMember(Value = "CLIENT_CANCELLED")]
        ClientCancelled = 2,

        /// <summary>
        /// <c>CLIENT_REJECTED</c>
        /// </summary>
        [EnumMember(Value = "CLIENT_REJECTED")]
        ClientRejected = 3,

        /// <summary>
        /// <c>SERVER_REJECTED</c>
        /// </summary>
        [EnumMember(Value = "SERVER_REJECTED")]
        ServerRejected = 4,

        /// <summary>
        /// <c>PENDING</c>
        /// </summary>
        [EnumMember(Value = "PENDING")]
        Pending = 5,

        /// <summary>
        /// <c>SERVER_APPROVED</c>
        /// </summary>
        [EnumMember(Value = "SERVER_APPROVED")]
        ServerApproved = 6,

        /// <summary>
        /// <c>SERVER_CANCELLED</c>
        /// </summary>
        [EnumMember(Value = "SERVER_CANCELLED")]
        ServerCancelled = 7,

        /// <summary>
        /// <c>APPROVAL_REQUIRED</c>
        /// </summary>
        [EnumMember(Value = "APPROVAL_REQUIRED")]
        ApprovalRequired = 8,

        /// <summary>
        /// <c>APPROVAL_REQUESTED</c>
        /// </summary>
        [EnumMember(Value = "APPROVAL_REQUESTED")]
        ApprovalRequested = 9,

        /// <summary>
        /// <c>COMPLETED</c>
        /// </summary>
        [EnumMember(Value = "COMPLETED")]
        Completed = 10,

        /// <summary>
        /// <c>FAILED</c>
        /// </summary>
        [EnumMember(Value = "FAILED")]
        Failed = 11,

        /// <summary>
        /// <c>CANCELLED</c>
        /// </summary>
        [EnumMember(Value = "CANCELLED")]
        Cancelled = 12,

        /// <summary>
        /// <c>RESTORE_REPORT_REQUIRED</c>
        /// </summary>
        [EnumMember(Value = "RESTORE_REPORT_REQUIRED")]
        RestoreReportRequired = 13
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
