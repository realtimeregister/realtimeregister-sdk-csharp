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
    /// A notification about the renewal of a domain
    /// </summary>
    [DataContract(Name = "RenewDomainNotification")]
    public partial class RenewDomainNotification : DomainNotification, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RenewDomainNotification" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected RenewDomainNotification() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="RenewDomainNotification" /> class.
        /// </summary>
        /// <param name="expiryDate">The end of the validity period of the domain after the renewal (required).</param>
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
        /// <param name="eventType">The event type of the notification, which determines its notification type and payload (required) (by default the one value the api gives this type, when there is only one).</param>
        /// <param name="statusDetail">Status detail of the subject at the time of the event.</param>
        /// <param name="notificationType">The notification type (required).</param>
        /// <param name="isAsync">Flag indicating if the notification relates to an asynchronous event. An asynchronous event is any event which was not immediately completed or an event triggered by the system. (required).</param>
        /// <param name="processIdentifier">The process identifier (i.e. domain name, host name, contact handle).</param>
        /// <param name="processType">The process type (i.e. domain, host, contact).</param>
        /// <param name="domainName">The domain name; use processIdentifier instead (required).</param>
        /// <param name="subjectStatus">The status of the domain at the time of the event, one of: <c>OK</c>, <c>PENDING</c>, <c>COMPLETED</c>, <c>FAILED</c>, <c>CANCELLED</c>, <c>FOA_REQUIRED</c>, <c>PREMIUM-CHANGE</c> (required).</param>
        public RenewDomainNotification(
            DateTime expiryDate,
            long id,
            DateTime fireDate,
            string message,
            string notificationType,
            bool isAsync,
            string domainName,
            string subjectStatus,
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
            string? processType = default) : base(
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
            payload: payload,
            eventType: eventType,
            statusDetail: statusDetail,
            notificationType: notificationType,
            isAsync: isAsync,
            processIdentifier: processIdentifier,
            processType: processType)
        {
            this._ExpiryDate = expiryDate;
            this._flagExpiryDate = true;
        }

        /// <summary>
        /// The end of the validity period of the domain after the renewal
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "expiryDate", IsRequired = true, EmitDefaultValue = true)]
        public DateTime ExpiryDate
        {
            get{ return _ExpiryDate;}
            set
            {
                _ExpiryDate = value;
                _flagExpiryDate = true;
            }
        }
        private DateTime _ExpiryDate;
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
            sb.Append("class RenewDomainNotification {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  ExpiryDate: ").Append(ExpiryDate).Append("\n");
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
