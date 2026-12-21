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
    /// How <c>ListNotifications</c> can be ordered: one value per field and direction it
    /// documents, for that listing's <c>order</c> and no other's. Not a model: nothing to
    /// construct, nothing serialized.
    /// </summary>
    public static class NotificationOrder
    {
        /// <summary>By eventType, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> EventType = new("eventType");

        /// <summary>By eventType, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> EventTypeDesc = new("-eventType");

        /// <summary>By notificationType, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> NotificationType = new("notificationType");

        /// <summary>By notificationType, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> NotificationTypeDesc = new("-notificationType");

        /// <summary>By id, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> Id = new("id");

        /// <summary>By id, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> IdDesc = new("-id");

        /// <summary>By process, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> Process = new("process");

        /// <summary>By process, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> ProcessDesc = new("-process");

        /// <summary>By fireDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> FireDate = new("fireDate");

        /// <summary>By fireDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> FireDateDesc = new("-fireDate");

        /// <summary>By readDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> ReadDate = new("readDate");

        /// <summary>By readDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> ReadDateDesc = new("-readDate");

        /// <summary>By acknowledgeDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> AcknowledgeDate = new("acknowledgeDate");

        /// <summary>By acknowledgeDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> AcknowledgeDateDesc = new("-acknowledgeDate");

        /// <summary>By message, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> Message = new("message");

        /// <summary>By message, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> MessageDesc = new("-message");

        /// <summary>By reason, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> Reason = new("reason");

        /// <summary>By reason, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> ReasonDesc = new("-reason");

        /// <summary>By isAsync, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> IsAsync = new("isAsync");

        /// <summary>By isAsync, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<NotificationFilter> IsAsyncDesc = new("-isAsync");

        /// <summary>A value only known as text: the field name, <c>-</c> before it for descending.</summary>
        public static RealtimeRegister.Client.Order<NotificationFilter> FromText(string text) => new(text);
    }

}
