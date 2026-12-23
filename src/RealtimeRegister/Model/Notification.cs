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
    /// <para>A notification.</para><para>Listed below are the generic notification fields. The eventType tells which type of notification it is, and so which fields it adds and which payload it carries.</para>
    /// </summary>
    [DataContract(Name = "Notification")]
    [JsonConverter(typeof(JsonSubtypes), "EventType")]
    [JsonSubtypes.KnownSubType(typeof(AcmeSubscriptionExpiryReportNotification), "ACMESubscriptionExpiryReportEvent")]
    [JsonSubtypes.KnownSubType(typeof(AbuseDomainNotification), "AbuseDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(DomainNotification), "AutoDeleteDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(DomainNotification), "AutoDeleteDomainFailedEvent")]
    [JsonSubtypes.KnownSubType(typeof(DomainNotification), "AutoRenewDomainFailedEvent")]
    [JsonSubtypes.KnownSubType(typeof(AutoUpdateDomainNotification), "AutoUpdateDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(ChargeCustomerNotification), "ChargeCustomerEvent")]
    [JsonSubtypes.KnownSubType(typeof(AcmeSubscriptionNotification), "CreateACMESubscriptionEvent")]
    [JsonSubtypes.KnownSubType(typeof(CreateDomainNotification), "CreateDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(HostNotification), "CreateHostEvent")]
    [JsonSubtypes.KnownSubType(typeof(SiteLockNotification), "CreateSiteLockSiteEvent")]
    [JsonSubtypes.KnownSubType(typeof(DnsZoneNotification), "CreateZoneEvent")]
    [JsonSubtypes.KnownSubType(typeof(DomainNotification), "DTSDomainStatusChangedEvent")]
    [JsonSubtypes.KnownSubType(typeof(AcmeSubscriptionNotification), "DeleteACMESubscriptionEvent")]
    [JsonSubtypes.KnownSubType(typeof(DomainNotification), "DeleteDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(HostNotification), "DeleteHostEvent")]
    [JsonSubtypes.KnownSubType(typeof(SiteLockNotification), "DeleteSiteLockSiteEvent")]
    [JsonSubtypes.KnownSubType(typeof(BillingNotification), "DepositEvent")]
    [JsonSubtypes.KnownSubType(typeof(DnsZoneNotification), "DnsZoneKeyRolloverEvent")]
    [JsonSubtypes.KnownSubType(typeof(DomainExpiryReportNotification), "DomainExpiryReportEvent")]
    [JsonSubtypes.KnownSubType(typeof(InvalidBrandNotification), "InvalidBrandEvent")]
    [JsonSubtypes.KnownSubType(typeof(BillingNotification), "NegativeBalanceEvent")]
    [JsonSubtypes.KnownSubType(typeof(BillingNotification), "NegativeBalanceGrantedEvent")]
    [JsonSubtypes.KnownSubType(typeof(PremiumDomainChangePriceNotification), "PremiumDomainChangePriceEvent")]
    [JsonSubtypes.KnownSubType(typeof(ProviderBalanceNotification), "ProviderBalanceEvent")]
    [JsonSubtypes.KnownSubType(typeof(RefundBillableNotification), "RefundBillableEvent")]
    [JsonSubtypes.KnownSubType(typeof(ProviderNotification), "RegistryNotifyEvent")]
    [JsonSubtypes.KnownSubType(typeof(AcmeSubscriptionNotification), "RenewACMESubscriptionEvent")]
    [JsonSubtypes.KnownSubType(typeof(RenewDomainNotification), "RenewDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(SiteLockNotification), "RenewSiteLockSiteEvent")]
    [JsonSubtypes.KnownSubType(typeof(SiteLockNotification), "RenewSiteLockSiteFailedEvent")]
    [JsonSubtypes.KnownSubType(typeof(SslCertificateNotification), "RequestCertificateEvent")]
    [JsonSubtypes.KnownSubType(typeof(DomainNotification), "RestoreDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(SslCertificateNotification), "RevokeCertificateEvent")]
    [JsonSubtypes.KnownSubType(typeof(SslCertificateExpiryReportNotification), "SSLCertificateExpiryReportEvent")]
    [JsonSubtypes.KnownSubType(typeof(SiteLockSiteRenewalReportNotification), "SiteLockSiteRenewalReportEvent")]
    [JsonSubtypes.KnownSubType(typeof(SyncDomainNotification), "SyncDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(SyncHostNotification), "SyncHostEvent")]
    [JsonSubtypes.KnownSubType(typeof(TransferDomainNotification), "TransferDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(AcmeSubscriptionNotification), "UpdateACMESubscriptionEvent")]
    [JsonSubtypes.KnownSubType(typeof(UpdateContactNotification), "UpdateContactEvent")]
    [JsonSubtypes.KnownSubType(typeof(UpdateCustomerNotification), "UpdateCustomerEvent")]
    [JsonSubtypes.KnownSubType(typeof(DomainNotification), "UpdateDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(HostNotification), "UpdateHostEvent")]
    [JsonSubtypes.KnownSubType(typeof(SiteLockNotification), "UpdateSiteLockSiteEvent")]
    [JsonSubtypes.KnownSubType(typeof(UpdateUserNotification), "UpdateUserEvent")]
    [JsonSubtypes.KnownSubType(typeof(DnsZoneNotification), "UpdateZoneEvent")]
    [JsonSubtypes.KnownSubType(typeof(UserPasswordResetNotification), "UserPasswordResetEvent")]
    [JsonSubtypes.KnownSubType(typeof(AcmeSubscriptionNotification), "ValidateACMESubscriptionEvent")]
    [JsonSubtypes.KnownSubType(typeof(ValidateContactNotification), "ValidateContactEvent")]
    [JsonSubtypes.KnownSubType(typeof(BillingNotification), "WatermarkReachedEvent")]
    [JsonSubtypes.KnownSubType(typeof(IcannRdeDepositNotification), "IcannRdeDepositNotification")]
    [JsonSubtypes.KnownSubType(typeof(NotificationReport), "NotificationReport")]
    [JsonSubtypes.KnownSubType(typeof(UpdatePriceGroupNotification), "UpdatePriceGroupNotification")]
    public partial class Notification : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Notification" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected Notification() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="Notification" /> class.
        /// </summary>
        /// <param name="id">The ID of the notification (required).</param>
        /// <param name="fireDate">The date the notification was fired (required).</param>
        /// <param name="readDate">The date the notification was read.</param>
        /// <param name="acknowledgeDate">The date the notification was acknowledged.</param>
        /// <param name="deliveryDate">The date the notification was delivered (via webhook).</param>
        /// <param name="message">The message of the notification (required).</param>
        /// <param name="reason">The reason of the notification.</param>
        /// <param name="customer">The customer the notification belongs to.</param>
        /// <param name="process">The ID of the process the notification was triggered from.</param>
        /// <param name="payload">The payload of the notification. Its type depends on the eventType; the schema of an event type narrows it down to that type..</param>
        /// <param name="eventType">The event type of the notification, which determines its notification type and payload (required).</param>
        /// <param name="statusDetail">Status detail of the subject at the time of the event.</param>
        /// <param name="notificationType">The notification type (required).</param>
        /// <param name="isAsync">Flag indicating if the notification relates to an asynchronous event. An asynchronous event is any event which was not immediately completed or an event triggered by the system. (required).</param>
        /// <param name="processIdentifier">The process identifier (i.e. domain name, host name, contact handle).</param>
        /// <param name="processType">The process type (i.e. domain, host, contact).</param>
        public Notification(
            long id,
            DateTime fireDate,
            string message,
            string notificationType,
            bool isAsync,
            DateTime? readDate = default,
            DateTime? acknowledgeDate = default,
            DateTime? deliveryDate = default,
            string? reason = default,
            string? customer = default,
            long? process = default,
            NotificationPayload? payload = default,
            string? eventType = default,
            string? statusDetail = default,
            string? processIdentifier = default,
            string? processType = default)
        {
            this._Id = id;
            this._flagId = true;
            this._FireDate = fireDate;
            this._flagFireDate = true;
            // to ensure "message" is required (not null)
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message), "Notification requires message");
            }
            this._Message = message;
            this._flagMessage = true;
            // the wire value of the type being built, when the caller passed none and there is one
            eventType ??= RealtimeRegister.Client.Discriminator.ValueOf(GetType());
            // to ensure "eventType" is required (not null)
            if (eventType == null)
            {
                throw new ArgumentNullException(nameof(eventType), "Notification requires eventType");
            }
            this._EventType = eventType;
            this._flagEventType = true;
            // to ensure "notificationType" is required (not null)
            if (notificationType == null)
            {
                throw new ArgumentNullException(nameof(notificationType), "Notification requires notificationType");
            }
            this._NotificationType = notificationType;
            this._flagNotificationType = true;
            this._IsAsync = isAsync;
            this._flagIsAsync = true;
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
            this._StatusDetail = statusDetail;
            if (this.StatusDetail != null)
            {
                this._flagStatusDetail = true;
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
        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        public long Id
        {
            get{ return _Id;}
            set
            {
                _Id = value;
                _flagId = true;
            }
        }
        private long _Id;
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
        [DataMember(Name = "fireDate", IsRequired = true, EmitDefaultValue = true)]
        public DateTime FireDate
        {
            get{ return _FireDate;}
            set
            {
                _FireDate = value;
                _flagFireDate = true;
            }
        }
        private DateTime _FireDate;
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
        [DataMember(Name = "message", IsRequired = true, EmitDefaultValue = true)]
        public string Message
        {
            get{ return _Message;}
            set
            {
                _Message = value;
                _flagMessage = true;
            }
        }
        private string _Message;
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
        [DataMember(Name = "eventType", IsRequired = true, EmitDefaultValue = true)]
        public string EventType
        {
            get{ return _EventType;}
            set
            {
                _EventType = value;
                _flagEventType = true;
            }
        }
        private string _EventType;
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
        [DataMember(Name = "notificationType", IsRequired = true, EmitDefaultValue = true)]
        public string NotificationType
        {
            get{ return _NotificationType;}
            set
            {
                _NotificationType = value;
                _flagNotificationType = true;
            }
        }
        private string _NotificationType;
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
        [DataMember(Name = "isAsync", IsRequired = true, EmitDefaultValue = true)]
        public bool IsAsync
        {
            get{ return _IsAsync;}
            set
            {
                _IsAsync = value;
                _flagIsAsync = true;
            }
        }
        private bool _IsAsync;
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
            sb.Append("class Notification {\n");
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
