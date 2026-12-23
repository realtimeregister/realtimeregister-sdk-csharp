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
    /// What a <c>fields</c> selection of <c>Notification</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class NotificationFields
    {
        private NotificationFields() { }

        /// <summary><c>id</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<NotificationFields> Id = new("id");

        /// <summary><c>fireDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<NotificationFields> FireDate = new("fireDate");

        /// <summary><c>readDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<NotificationFields> ReadDate = new("readDate");

        /// <summary><c>acknowledgeDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<NotificationFields> AcknowledgeDate = new("acknowledgeDate");

        /// <summary><c>deliveryDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<NotificationFields> DeliveryDate = new("deliveryDate");

        /// <summary><c>message</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<NotificationFields> Message = new("message");

        /// <summary><c>reason</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<NotificationFields> Reason = new("reason");

        /// <summary><c>customer</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<NotificationFields> Customer = new("customer");

        /// <summary><c>process</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<NotificationFields> Process = new("process");

        /// <summary><c>payload</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<NotificationFields> Payload = new("payload");

        /// <summary><c>eventType</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<NotificationFields> EventType = new("eventType");

        /// <summary><c>statusDetail</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<NotificationFields> StatusDetail = new("statusDetail");

        /// <summary><c>notificationType</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<NotificationFields> NotificationType = new("notificationType");

        /// <summary><c>isAsync</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<NotificationFields> IsAsync = new("isAsync");

        /// <summary><c>processIdentifier</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<NotificationFields> ProcessIdentifier = new("processIdentifier");

        /// <summary><c>processType</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<NotificationFields> ProcessType = new("processType");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<NotificationFields> FromText(string text) => new(text);
    }

}
