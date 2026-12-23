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
    /// A notification about the transfer of a domain
    /// </summary>
    [DataContract(Name = "TransferDomainNotification")]
    public partial class TransferDomainNotification : DomainNotification, IValidatableObject
    {

        /// <summary>
        /// The type of transfer
        /// </summary>

        [DataMember(Name = "transferType", EmitDefaultValue = true)]
        public TransferType? TransferType
        {
            get{ return _TransferType;}
            set
            {
                _TransferType = value;
                _flagTransferType = true;
            }
        }
        private TransferType? _TransferType;
        private bool _flagTransferType;

        /// <summary>
        /// Whether TransferType is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when TransferType was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTransferType()
        {
            return _flagTransferType;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="TransferDomainNotification" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected TransferDomainNotification() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="TransferDomainNotification" /> class.
        /// </summary>
        /// <param name="payload">The properties that changed, on a transfer that changed properties of the domain..</param>
        /// <param name="requestedDate">The date the transfer was requested.</param>
        /// <param name="actionDate">The date by which a pending transfer is acted on automatically, or the date the transfer was completed.</param>
        /// <param name="expiryDate">The end of the validity period of the domain, if the transfer changes it.</param>
        /// <param name="transferType">The type of transfer.</param>
        /// <param name="id">The ID of the notification (required).</param>
        /// <param name="fireDate">The date the notification was fired (required).</param>
        /// <param name="readDate">The date the notification was read.</param>
        /// <param name="acknowledgeDate">The date the notification was acknowledged.</param>
        /// <param name="deliveryDate">The date the notification was delivered (via webhook).</param>
        /// <param name="message">The message of the notification (required).</param>
        /// <param name="reason">The reason of the notification.</param>
        /// <param name="customer">The customer the notification belongs to.</param>
        /// <param name="process">The ID of the process the notification was triggered from.</param>
        /// <param name="eventType">The event type of the notification, which determines its notification type and payload (required) (by default the one value the api gives this type, when there is only one).</param>
        /// <param name="statusDetail">Status detail of the subject at the time of the event.</param>
        /// <param name="notificationType">The notification type (required).</param>
        /// <param name="isAsync">Flag indicating if the notification relates to an asynchronous event. An asynchronous event is any event which was not immediately completed or an event triggered by the system. (required).</param>
        /// <param name="processIdentifier">The process identifier (i.e. domain name, host name, contact handle).</param>
        /// <param name="processType">The process type (i.e. domain, host, contact).</param>
        /// <param name="domainName">The domain name; use processIdentifier instead (required).</param>
        /// <param name="subjectStatus">The status of the domain at the time of the event, one of: <c>OK</c>, <c>PENDING</c>, <c>COMPLETED</c>, <c>FAILED</c>, <c>CANCELLED</c>, <c>FOA_REQUIRED</c>, <c>PREMIUM-CHANGE</c> (required).</param>
        public TransferDomainNotification(
            long id,
            DateTime fireDate,
            string message,
            string notificationType,
            bool isAsync,
            string domainName,
            string subjectStatus,
            ChangeNotificationPayload? payload = default,
            DateTime? requestedDate = default,
            DateTime? actionDate = default,
            DateTime? expiryDate = default,
            TransferType? transferType = default,
            DateTime? readDate = default,
            DateTime? acknowledgeDate = default,
            DateTime? deliveryDate = default,
            string? reason = default,
            string? customer = default,
            long? process = default,
            string? eventType = default,
            string? statusDetail = default,
            string? processIdentifier = default,
            string? processType = default) : base(
            payload: payload,
            domainName: domainName,
            subjectStatus: subjectStatus,
            id: id,
            fireDate: fireDate,
            readDate: readDate,
            acknowledgeDate: acknowledgeDate,
            deliveryDate: deliveryDate,
            message: message,
            reason: reason,
            customer: customer,
            process: process,
            eventType: eventType,
            statusDetail: statusDetail,
            notificationType: notificationType,
            isAsync: isAsync,
            processIdentifier: processIdentifier,
            processType: processType)
        {
            if (requestedDate != null)
            {
                this._RequestedDate = requestedDate.Value;
                this._flagRequestedDate = true;
            }
            if (actionDate != null)
            {
                this._ActionDate = actionDate.Value;
                this._flagActionDate = true;
            }
            if (expiryDate != null)
            {
                this._ExpiryDate = expiryDate.Value;
                this._flagExpiryDate = true;
            }
            if (transferType != null)
            {
                this._TransferType = transferType.Value;
                this._flagTransferType = true;
            }
        }

        /// <summary>
        /// The properties that changed, on a transfer that changed properties of the domain.
        /// </summary>
        [DataMember(Name = "payload", EmitDefaultValue = false)]
        public new ChangeNotificationPayload? Payload
        {
            get { return base.Payload as ChangeNotificationPayload; }
            set { base.Payload = value; }
        }
        /// <summary>
        /// The date the transfer was requested
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "requestedDate", EmitDefaultValue = true)]
        public DateTime? RequestedDate
        {
            get{ return _RequestedDate;}
            set
            {
                _RequestedDate = value;
                _flagRequestedDate = true;
            }
        }
        private DateTime? _RequestedDate;
        private bool _flagRequestedDate;

        /// <summary>
        /// Whether RequestedDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RequestedDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRequestedDate()
        {
            return _flagRequestedDate;
        }
        /// <summary>
        /// The date by which a pending transfer is acted on automatically, or the date the transfer was completed
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "actionDate", EmitDefaultValue = true)]
        public DateTime? ActionDate
        {
            get{ return _ActionDate;}
            set
            {
                _ActionDate = value;
                _flagActionDate = true;
            }
        }
        private DateTime? _ActionDate;
        private bool _flagActionDate;

        /// <summary>
        /// Whether ActionDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ActionDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeActionDate()
        {
            return _flagActionDate;
        }
        /// <summary>
        /// The end of the validity period of the domain, if the transfer changes it
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "expiryDate", EmitDefaultValue = true)]
        public DateTime? ExpiryDate
        {
            get{ return _ExpiryDate;}
            set
            {
                _ExpiryDate = value;
                _flagExpiryDate = true;
            }
        }
        private DateTime? _ExpiryDate;
        private bool _flagExpiryDate;

        /// <summary>
        /// Whether ExpiryDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ExpiryDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeExpiryDate()
        {
            return _flagExpiryDate;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class TransferDomainNotification {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  Payload: ").Append(Payload).Append("\n");
            sb.Append("  RequestedDate: ").Append(RequestedDate).Append("\n");
            sb.Append("  ActionDate: ").Append(ActionDate).Append("\n");
            sb.Append("  ExpiryDate: ").Append(ExpiryDate).Append("\n");
            sb.Append("  TransferType: ").Append(TransferType).Append("\n");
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
        protected new IEnumerable<ValidationResult> BaseValidate(ValidationContext validationContext)
        {
            foreach (var x in base.BaseValidate(validationContext))
            {
                yield return x;
            }
            yield break;
        }
    }

}
