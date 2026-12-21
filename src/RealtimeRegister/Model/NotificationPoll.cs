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
    /// The result of a notification poll
    /// </summary>
    [DataContract(Name = "NotificationPoll")]
    public partial class NotificationPoll : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationPoll" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NotificationPoll() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationPoll" /> class.
        /// </summary>
        /// <param name="count">Total number of notifications (required).</param>
        /// <param name="notification">The polled notification.</param>
        public NotificationPoll(
            long count,
            Notification? notification = default)
        {
            this._Count = count;
            this._flagCount = true;
            this._Notification = notification;
            if (this.Notification != null)
            {
                this._flagNotification = true;
            }
        }

        /// <summary>
        /// Total number of notifications
        /// </summary>
        [DataMember(Name = "count", IsRequired = true, EmitDefaultValue = true)]
        public long Count
        {
            get{ return _Count;}
            set
            {
                _Count = value;
                _flagCount = true;
            }
        }
        private long _Count;
        private bool _flagCount;

        /// <summary>
        /// Whether Count is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Count was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCount()
        {
            return _flagCount;
        }
        /// <summary>
        /// The polled notification
        /// </summary>
        [DataMember(Name = "notification", EmitDefaultValue = false)]
        public Notification? Notification
        {
            get{ return _Notification;}
            set
            {
                _Notification = value;
                _flagNotification = true;
            }
        }
        private Notification? _Notification;
        private bool _flagNotification;

        /// <summary>
        /// Whether Notification is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Notification was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeNotification()
        {
            return _flagNotification;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NotificationPoll {\n");
            sb.Append("  Count: ").Append(Count).Append("\n");
            sb.Append("  Notification: ").Append(Notification).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }


        /// <summary>
        /// To validate all properties of the instance
        /// </summary>
        /// <param name="validationContext">Validation context</param>
        /// <returns>Validation Result</returns>
        IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
        {
            yield break;
        }
    }

}
