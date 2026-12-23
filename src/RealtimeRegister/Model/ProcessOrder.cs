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
    /// How <c>ListProcesses</c> can be ordered: one value per field and direction it
    /// documents, for that listing's <c>order</c> and no other's. Not a model: nothing to
    /// construct, nothing serialized.
    /// </summary>
    public static class ProcessOrder
    {
        /// <summary>By status, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> Status = new("status");

        /// <summary>By status, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> StatusDesc = new("-status");

        /// <summary>By statusDetail, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> StatusDetail = new("statusDetail");

        /// <summary>By statusDetail, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> StatusDetailDesc = new("-statusDetail");

        /// <summary>By id, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> Id = new("id");

        /// <summary>By id, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> IdDesc = new("-id");

        /// <summary>By createdDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> CreatedDate = new("createdDate");

        /// <summary>By createdDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> CreatedDateDesc = new("-createdDate");

        /// <summary>By updatedDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> UpdatedDate = new("updatedDate");

        /// <summary>By updatedDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> UpdatedDateDesc = new("-updatedDate");

        /// <summary>By startedDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> StartedDate = new("startedDate");

        /// <summary>By startedDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> StartedDateDesc = new("-startedDate");

        /// <summary>By type, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> Type = new("type");

        /// <summary>By type, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> TypeDesc = new("-type");

        /// <summary>By action, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> Action = new("action");

        /// <summary>By action, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> ActionDesc = new("-action");

        /// <summary>By identifier, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> Identifier = new("identifier");

        /// <summary>By identifier, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> IdentifierDesc = new("-identifier");

        /// <summary>By userLogin, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> UserLogin = new("userLogin");

        /// <summary>By userLogin, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> UserLoginDesc = new("-userLogin");

        /// <summary>By accountLogin, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> AccountLogin = new("accountLogin");

        /// <summary>By accountLogin, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> AccountLoginDesc = new("-accountLogin");

        /// <summary>By refunded, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> Refunded = new("refunded");

        /// <summary>By refunded, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ProcessFilter> RefundedDesc = new("-refunded");

        /// <summary>A value only known as text: the field name, <c>-</c> before it for descending.</summary>
        public static RealtimeRegister.Client.Order<ProcessFilter> FromText(string text) => new(text);
    }

}
