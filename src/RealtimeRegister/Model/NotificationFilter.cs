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
    /// The fields listNotifications filters on, one field handle per field. A handle makes the conditions the listing's <c>filter</c> takes, with a method per operator its type allows; conditions on the same field may repeat.
    /// </summary>
    /// <remarks>
    /// The field handles of <c>ListNotifications</c>'s <c>filter</c>
    /// (<c>NotificationFilter.Field.Method(value)</c>), for that listing and no other; a name only
    /// known as text goes through <see cref="Field(string)"/>. Not a model: nothing to
    /// construct, nothing serialized.
    /// </remarks>
    public sealed class NotificationFilter
    {
        private NotificationFilter() { }

        /// <summary><c>eventType</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<NotificationFilter> EventType = new("eventType");

        /// <summary><c>notificationType</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<NotificationFilter> NotificationType = new("notificationType");

        /// <summary><c>id</c>, an integer. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.NumberField<long, NotificationFilter> Id = new("id");

        /// <summary><c>process</c>, an integer. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.NumberField<long, NotificationFilter> Process = new("process");

        /// <summary><c>fireDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<NotificationFilter> FireDate = new("fireDate");

        /// <summary><c>readDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<NotificationFilter> ReadDate = new("readDate");

        /// <summary><c>acknowledgeDate</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<NotificationFilter> AcknowledgeDate = new("acknowledgeDate");

        /// <summary><c>message</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<NotificationFilter> Message = new("message");

        /// <summary><c>reason</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<NotificationFilter> Reason = new("reason");

        /// <summary><c>isAsync</c>, a boolean. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.BooleanField<NotificationFilter> IsAsync = new("isAsync");

        /// <summary>
        /// A text handle for a name only known as text. The name must be ASCII letters only
        /// (the filter parameter's pattern).
        /// </summary>
        /// <exception cref="ArgumentException">The name is not ASCII letters only.</exception>
        public static RealtimeRegister.Client.TextField<NotificationFilter> Field(string name) => new(name);
    }

}
