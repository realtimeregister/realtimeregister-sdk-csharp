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
using JsonSubTypes;
using System.ComponentModel.DataAnnotations;
using FileParameter = RealtimeRegister.Client.FileParameter;
using OpenAPIDateConverter = RealtimeRegister.Client.OpenAPIDateConverter;

namespace RealtimeRegister.Model
{
    /// <summary>
    /// <para>A notification.</para><para>Listed below are the generic notification fields. The eventType tells which type of notification it is, and so which fields it adds and which payload it carries.</para><para>The shape a <c>fields</c> selection answers with: Notification with every property optional. Only the guarantee differs - the properties, their types and their documentation are the same. Ask without <c>fields</c> to get a full Notification and its guarantees back.</para>
    /// </summary>
    [DataContract(Name = "SparseNotification")]
    public partial class SparseNotification : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SparseNotification" /> class.
        /// </summary>
        /// <param name="id">The ID of the notification.</param>
        /// <param name="fireDate">The date the notification was fired.</param>
        /// <param name="readDate">The date the notification was read.</param>
        /// <param name="acknowledgeDate">The date the notification was acknowledged.</param>
        /// <param name="deliveryDate">The date the notification was delivered (via webhook).</param>
        /// <param name="message">The message of the notification.</param>
        /// <param name="reason">The reason of the notification.</param>
        /// <param name="customer">The customer the notification belongs to.</param>
        /// <param name="process">The ID of the process the notification was triggered from.</param>
        /// <param name="payload">The payload of the notification. Its type depends on the eventType; the schema of an event type narrows it down to that type..</param>
        /// <param name="eventType">The event type of the notification, which determines its notification type and payload.</param>
        /// <param name="statusDetail">Status detail of the subject at the time of the event.</param>
        /// <param name="notificationType">The notification type.</param>
        /// <param name="isAsync">Flag indicating if the notification relates to an asynchronous event. An asynchronous event is any event which was not immediately completed or an event triggered by the system..</param>
        /// <param name="processIdentifier">The process identifier (i.e. domain name, host name, contact handle).</param>
        /// <param name="processType">The process type (i.e. domain, host, contact).</param>
        public SparseNotification(
            long? id = default,
            DateTime? fireDate = default,
            DateTime? readDate = default,
            DateTime? acknowledgeDate = default,
            DateTime? deliveryDate = default,
            string? message = default,
            string? reason = default,
            string? customer = default,
            long? process = default,
            NotificationPayload? payload = default,
            string? eventType = default,
            string? statusDetail = default,
            string? notificationType = default,
            bool? isAsync = default,
            string? processIdentifier = default,
            string? processType = default)
        {
            if (id != null)
            {
                this._Id = id.Value;
                this._flagId = true;
            }
            if (fireDate != null)
            {
                this._FireDate = fireDate.Value;
                this._flagFireDate = true;
            }
            if (readDate != null)
            {
                this._ReadDate = readDate.Value;
                this._flagReadDate = true;
            }
            if (acknowledgeDate != null)
            {
                this._AcknowledgeDate = acknowledgeDate.Value;
                this._flagAcknowledgeDate = true;
            }
            if (deliveryDate != null)
            {
                this._DeliveryDate = deliveryDate.Value;
                this._flagDeliveryDate = true;
            }
            this._Message = message;
            if (this.Message != null)
            {
                this._flagMessage = true;
            }
            this._Reason = reason;
            if (this.Reason != null)
            {
                this._flagReason = true;
            }
            this._Customer = customer;
            if (this.Customer != null)
            {
                this._flagCustomer = true;
            }
            if (process != null)
            {
                this._Process = process.Value;
                this._flagProcess = true;
            }
            this._Payload = payload;
            if (this.Payload != null)
            {
                this._flagPayload = true;
            }
            this._EventType = eventType;
            if (this.EventType != null)
            {
                this._flagEventType = true;
            }
            this._StatusDetail = statusDetail;
            if (this.StatusDetail != null)
            {
                this._flagStatusDetail = true;
            }
            this._NotificationType = notificationType;
            if (this.NotificationType != null)
            {
                this._flagNotificationType = true;
            }
            if (isAsync != null)
            {
                this._IsAsync = isAsync.Value;
                this._flagIsAsync = true;
            }
            this._ProcessIdentifier = processIdentifier;
            if (this.ProcessIdentifier != null)
            {
                this._flagProcessIdentifier = true;
            }
            this._ProcessType = processType;
            if (this.ProcessType != null)
            {
                this._flagProcessType = true;
            }
        }

        /// <summary>
        /// The ID of the notification
        /// </summary>
        [DataMember(Name = "id", EmitDefaultValue = true)]
        public long? Id
        {
            get{ return _Id;}
            set
            {
                _Id = value;
                _flagId = true;
            }
        }
        private long? _Id;
        private bool _flagId;

        /// <summary>
        /// Whether Id is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Id was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeId()
        {
            return _flagId;
        }
        /// <summary>
        /// The date the notification was fired
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "fireDate", EmitDefaultValue = true)]
        public DateTime? FireDate
        {
            get{ return _FireDate;}
            set
            {
                _FireDate = value;
                _flagFireDate = true;
            }
        }
        private DateTime? _FireDate;
        private bool _flagFireDate;

        /// <summary>
        /// Whether FireDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when FireDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeFireDate()
        {
            return _flagFireDate;
        }
        /// <summary>
        /// The date the notification was read
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "readDate", EmitDefaultValue = true)]
        public DateTime? ReadDate
        {
            get{ return _ReadDate;}
            set
            {
                _ReadDate = value;
                _flagReadDate = true;
            }
        }
        private DateTime? _ReadDate;
        private bool _flagReadDate;

        /// <summary>
        /// Whether ReadDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ReadDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeReadDate()
        {
            return _flagReadDate;
        }
        /// <summary>
        /// The date the notification was acknowledged
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "acknowledgeDate", EmitDefaultValue = true)]
        public DateTime? AcknowledgeDate
        {
            get{ return _AcknowledgeDate;}
            set
            {
                _AcknowledgeDate = value;
                _flagAcknowledgeDate = true;
            }
        }
        private DateTime? _AcknowledgeDate;
        private bool _flagAcknowledgeDate;

        /// <summary>
        /// Whether AcknowledgeDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AcknowledgeDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAcknowledgeDate()
        {
            return _flagAcknowledgeDate;
        }
        /// <summary>
        /// The date the notification was delivered (via webhook)
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "deliveryDate", EmitDefaultValue = true)]
        public DateTime? DeliveryDate
        {
            get{ return _DeliveryDate;}
            set
            {
                _DeliveryDate = value;
                _flagDeliveryDate = true;
            }
        }
        private DateTime? _DeliveryDate;
        private bool _flagDeliveryDate;

        /// <summary>
        /// Whether DeliveryDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DeliveryDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDeliveryDate()
        {
            return _flagDeliveryDate;
        }
        /// <summary>
        /// The message of the notification
        /// </summary>
        [DataMember(Name = "message", EmitDefaultValue = false)]
        public string? Message
        {
            get{ return _Message;}
            set
            {
                _Message = value;
                _flagMessage = true;
            }
        }
        private string? _Message;
        private bool _flagMessage;

        /// <summary>
        /// Whether Message is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Message was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMessage()
        {
            return _flagMessage;
        }
        /// <summary>
        /// The reason of the notification
        /// </summary>
        [DataMember(Name = "reason", EmitDefaultValue = false)]
        public string? Reason
        {
            get{ return _Reason;}
            set
            {
                _Reason = value;
                _flagReason = true;
            }
        }
        private string? _Reason;
        private bool _flagReason;

        /// <summary>
        /// Whether Reason is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Reason was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeReason()
        {
            return _flagReason;
        }
        /// <summary>
        /// The customer the notification belongs to
        /// </summary>
        [DataMember(Name = "customer", EmitDefaultValue = false)]
        public string? Customer
        {
            get{ return _Customer;}
            set
            {
                _Customer = value;
                _flagCustomer = true;
            }
        }
        private string? _Customer;
        private bool _flagCustomer;

        /// <summary>
        /// Whether Customer is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Customer was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCustomer()
        {
            return _flagCustomer;
        }
        /// <summary>
        /// The ID of the process the notification was triggered from
        /// </summary>
        [DataMember(Name = "process", EmitDefaultValue = true)]
        public long? Process
        {
            get{ return _Process;}
            set
            {
                _Process = value;
                _flagProcess = true;
            }
        }
        private long? _Process;
        private bool _flagProcess;

        /// <summary>
        /// Whether Process is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Process was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProcess()
        {
            return _flagProcess;
        }
        /// <summary>
        /// The payload of the notification. Its type depends on the eventType; the schema of an event type narrows it down to that type.
        /// </summary>
        [DataMember(Name = "payload", EmitDefaultValue = false)]
        public NotificationPayload? Payload
        {
            get{ return _Payload;}
            set
            {
                _Payload = value;
                _flagPayload = true;
            }
        }
        private NotificationPayload? _Payload;
        private bool _flagPayload;

        /// <summary>
        /// Whether Payload is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Payload was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePayload()
        {
            return _flagPayload;
        }
        /// <summary>
        /// The event type of the notification, which determines its notification type and payload
        /// </summary>
        [DataMember(Name = "eventType", EmitDefaultValue = false)]
        public string? EventType
        {
            get{ return _EventType;}
            set
            {
                _EventType = value;
                _flagEventType = true;
            }
        }
        private string? _EventType;
        private bool _flagEventType;

        /// <summary>
        /// Whether EventType is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when EventType was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeEventType()
        {
            return _flagEventType;
        }
        /// <summary>
        /// Status detail of the subject at the time of the event
        /// </summary>
        [DataMember(Name = "statusDetail", EmitDefaultValue = false)]
        public string? StatusDetail
        {
            get{ return _StatusDetail;}
            set
            {
                _StatusDetail = value;
                _flagStatusDetail = true;
            }
        }
        private string? _StatusDetail;
        private bool _flagStatusDetail;

        /// <summary>
        /// Whether StatusDetail is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when StatusDetail was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeStatusDetail()
        {
            return _flagStatusDetail;
        }
        /// <summary>
        /// The notification type
        /// </summary>
        [DataMember(Name = "notificationType", EmitDefaultValue = false)]
        public string? NotificationType
        {
            get{ return _NotificationType;}
            set
            {
                _NotificationType = value;
                _flagNotificationType = true;
            }
        }
        private string? _NotificationType;
        private bool _flagNotificationType;

        /// <summary>
        /// Whether NotificationType is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when NotificationType was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeNotificationType()
        {
            return _flagNotificationType;
        }
        /// <summary>
        /// Flag indicating if the notification relates to an asynchronous event. An asynchronous event is any event which was not immediately completed or an event triggered by the system.
        /// </summary>
        [DataMember(Name = "isAsync", EmitDefaultValue = true)]
        public bool? IsAsync
        {
            get{ return _IsAsync;}
            set
            {
                _IsAsync = value;
                _flagIsAsync = true;
            }
        }
        private bool? _IsAsync;
        private bool _flagIsAsync;

        /// <summary>
        /// Whether IsAsync is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when IsAsync was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeIsAsync()
        {
            return _flagIsAsync;
        }
        /// <summary>
        /// The process identifier (i.e. domain name, host name, contact handle)
        /// </summary>
        [DataMember(Name = "processIdentifier", EmitDefaultValue = false)]
        public string? ProcessIdentifier
        {
            get{ return _ProcessIdentifier;}
            set
            {
                _ProcessIdentifier = value;
                _flagProcessIdentifier = true;
            }
        }
        private string? _ProcessIdentifier;
        private bool _flagProcessIdentifier;

        /// <summary>
        /// Whether ProcessIdentifier is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ProcessIdentifier was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProcessIdentifier()
        {
            return _flagProcessIdentifier;
        }
        /// <summary>
        /// The process type (i.e. domain, host, contact)
        /// </summary>
        [DataMember(Name = "processType", EmitDefaultValue = false)]
        public string? ProcessType
        {
            get{ return _ProcessType;}
            set
            {
                _ProcessType = value;
                _flagProcessType = true;
            }
        }
        private string? _ProcessType;
        private bool _flagProcessType;

        /// <summary>
        /// Whether ProcessType is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ProcessType was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProcessType()
        {
            return _flagProcessType;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SparseNotification {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  FireDate: ").Append(FireDate).Append("\n");
            sb.Append("  ReadDate: ").Append(ReadDate).Append("\n");
            sb.Append("  AcknowledgeDate: ").Append(AcknowledgeDate).Append("\n");
            sb.Append("  DeliveryDate: ").Append(DeliveryDate).Append("\n");
            sb.Append("  Message: ").Append(Message).Append("\n");
            sb.Append("  Reason: ").Append(Reason).Append("\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  Process: ").Append(Process).Append("\n");
            sb.Append("  Payload: ").Append(Payload).Append("\n");
            sb.Append("  EventType: ").Append(EventType).Append("\n");
            sb.Append("  StatusDetail: ").Append(StatusDetail).Append("\n");
            sb.Append("  NotificationType: ").Append(NotificationType).Append("\n");
            sb.Append("  IsAsync: ").Append(IsAsync).Append("\n");
            sb.Append("  ProcessIdentifier: ").Append(ProcessIdentifier).Append("\n");
            sb.Append("  ProcessType: ").Append(ProcessType).Append("\n");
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
            return this.BaseValidate(validationContext);
        }

        /// <summary>
        /// To validate all properties of the instance
        /// </summary>
        /// <param name="validationContext">Validation context</param>
        /// <returns>Validation Result</returns>
        protected IEnumerable<ValidationResult> BaseValidate(ValidationContext validationContext)
        {
            // Customer (string) maxLength
            if (this.Customer != null && this.Customer.Length > 40)
            {
                yield return new ValidationResult("Invalid value for Customer, length must be less than 40.", new [] { "Customer" });
            }

            // Customer (string) minLength
            if (this.Customer != null && this.Customer.Length < 3)
            {
                yield return new ValidationResult("Invalid value for Customer, length must be greater than 3.", new [] { "Customer" });
            }

            yield break;
        }
    }

}
