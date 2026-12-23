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
    /// What a <c>fields</c> selection of <c>Process</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class ProcessFields
    {
        private ProcessFields() { }

        /// <summary><c>reservation</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> Reservation = new("reservation");

        /// <summary><c>transaction</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> Transaction = new("transaction");

        /// <summary><c>refund</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> Refund = new("refund");

        /// <summary><c>command</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> Command = new("command");

        /// <summary><c>id</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> Id = new("id");

        /// <summary><c>user</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> User = new("user");

        /// <summary><c>customer</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> Customer = new("customer");

        /// <summary><c>status</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> Status = new("status");

        /// <summary><c>createdDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> CreatedDate = new("createdDate");

        /// <summary><c>updatedDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> UpdatedDate = new("updatedDate");

        /// <summary><c>startedDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> StartedDate = new("startedDate");

        /// <summary><c>type</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> Type = new("type");

        /// <summary><c>identifier</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> Identifier = new("identifier");

        /// <summary><c>action</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> Action = new("action");

        /// <summary><c>resumeTypes</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> ResumeTypes = new("resumeTypes");

        /// <summary><c>billables</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> Billables = new("billables");

        /// <summary><c>error</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> Error = new("error");

        /// <summary><c>statusDetail</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> StatusDetail = new("statusDetail");

        /// <summary><c>commandType</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ProcessFields> CommandType = new("commandType");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<ProcessFields> FromText(string text) => new(text);
    }

}
