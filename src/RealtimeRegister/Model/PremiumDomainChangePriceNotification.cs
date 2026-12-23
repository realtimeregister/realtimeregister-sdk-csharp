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
    /// A notification that the renewal price of a premium domain changed
    /// </summary>
    [DataContract(Name = "PremiumDomainChangePriceNotification")]
    public partial class PremiumDomainChangePriceNotification : DomainNotification, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PremiumDomainChangePriceNotification" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected PremiumDomainChangePriceNotification() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="PremiumDomainChangePriceNotification" /> class.
        /// </summary>
        /// <param name="price">The new renewal price of the domain, in cents (required).</param>
        /// <param name="currency">The currency of the price.</param>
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
        public PremiumDomainChangePriceNotification(
            long price,
            long id,
            DateTime fireDate,
            string message,
            string notificationType,
            bool isAsync,
            string domainName,
            string subjectStatus,
            string? currency = default,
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
            this._Price = price;
            this._flagPrice = true;
            this._Currency = currency;
            if (this.Currency != null)
            {
                this._flagCurrency = true;
            }
        }

        /// <summary>
        /// The new renewal price of the domain, in cents
        /// </summary>
        [DataMember(Name = "price", IsRequired = true, EmitDefaultValue = true)]
        public long Price
        {
            get{ return _Price;}
            set
            {
                _Price = value;
                _flagPrice = true;
            }
        }
        private long _Price;
        private bool _flagPrice;

        /// <summary>
        /// Whether Price is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Price was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePrice()
        {
            return _flagPrice;
        }
        /// <summary>
        /// The currency of the price
        /// </summary>
        [DataMember(Name = "currency", EmitDefaultValue = false)]
        public string? Currency
        {
            get{ return _Currency;}
            set
            {
                _Currency = value;
                _flagCurrency = true;
            }
        }
        private string? _Currency;
        private bool _flagCurrency;

        /// <summary>
        /// Whether Currency is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Currency was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCurrency()
        {
            return _flagCurrency;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class PremiumDomainChangePriceNotification {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  Price: ").Append(Price).Append("\n");
            sb.Append("  Currency: ").Append(Currency).Append("\n");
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
