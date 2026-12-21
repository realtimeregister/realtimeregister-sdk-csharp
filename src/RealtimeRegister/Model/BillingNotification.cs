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
using JsonSubTypes;
using System.ComponentModel.DataAnnotations;
using FileParameter = RealtimeRegister.Client.FileParameter;
using OpenAPIDateConverter = RealtimeRegister.Client.OpenAPIDateConverter;

namespace RealtimeRegister.Model
{
    /// <summary>
    /// A notification about the balance of the account of the customer
    /// </summary>
    [DataContract(Name = "BillingNotification")]
    public partial class BillingNotification : Notification, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BillingNotification" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected BillingNotification() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="BillingNotification" /> class.
        /// </summary>
        /// <param name="payload">Only on the notifications for the sales department; carries no fields of its own..</param>
        /// <param name="watermark">The balance watermark that was reached, in cents (WatermarkReachedEvent).</param>
        /// <param name="currency">The currency of the account.</param>
        /// <param name="balance">The balance of the account, in cents (NegativeBalanceEvent).</param>
        /// <param name="negativeSinceDate">The date the balance of the account became negative (NegativeBalanceEvent).</param>
        /// <param name="negativeCurrency">The currency of the negative balance settings.</param>
        /// <param name="negativeLimit">The negative balance limit of the account, in cents.</param>
        /// <param name="negativeSoftLimit">The soft negative balance limit of the account, in cents.</param>
        /// <param name="daysUntilLocked">The number of days until the account is locked.</param>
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
        public BillingNotification(
            long id,
            DateTime fireDate,
            string message,
            string notificationType,
            bool isAsync,
            StringBasedNotificationPayload? payload = default,
            long? watermark = default,
            string? currency = default,
            long? balance = default,
            DateTime? negativeSinceDate = default,
            string? negativeCurrency = default,
            long? negativeLimit = default,
            long? negativeSoftLimit = default,
            int? daysUntilLocked = default,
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
            if (watermark != null)
            {
                this._Watermark = watermark.Value;
                this._flagWatermark = true;
            }
            this._Currency = currency;
            if (this.Currency != null)
            {
                this._flagCurrency = true;
            }
            if (balance != null)
            {
                this._Balance = balance.Value;
                this._flagBalance = true;
            }
            if (negativeSinceDate != null)
            {
                this._NegativeSinceDate = negativeSinceDate.Value;
                this._flagNegativeSinceDate = true;
            }
            this._NegativeCurrency = negativeCurrency;
            if (this.NegativeCurrency != null)
            {
                this._flagNegativeCurrency = true;
            }
            if (negativeLimit != null)
            {
                this._NegativeLimit = negativeLimit.Value;
                this._flagNegativeLimit = true;
            }
            if (negativeSoftLimit != null)
            {
                this._NegativeSoftLimit = negativeSoftLimit.Value;
                this._flagNegativeSoftLimit = true;
            }
            if (daysUntilLocked != null)
            {
                this._DaysUntilLocked = daysUntilLocked.Value;
                this._flagDaysUntilLocked = true;
            }
        }

        /// <summary>
        /// Only on the notifications for the sales department; carries no fields of its own.
        /// </summary>
        [DataMember(Name = "payload", EmitDefaultValue = false)]
        public new StringBasedNotificationPayload? Payload
        {
            get { return base.Payload as StringBasedNotificationPayload; }
            set { base.Payload = value; }
        }
        /// <summary>
        /// The balance watermark that was reached, in cents (WatermarkReachedEvent)
        /// </summary>
        [DataMember(Name = "watermark", EmitDefaultValue = true)]
        public long? Watermark
        {
            get{ return _Watermark;}
            set
            {
                _Watermark = value;
                _flagWatermark = true;
            }
        }
        private long? _Watermark;
        private bool _flagWatermark;

        /// <summary>
        /// Whether Watermark is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Watermark was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeWatermark()
        {
            return _flagWatermark;
        }
        /// <summary>
        /// The currency of the account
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
        /// The balance of the account, in cents (NegativeBalanceEvent)
        /// </summary>
        [DataMember(Name = "balance", EmitDefaultValue = true)]
        public long? Balance
        {
            get{ return _Balance;}
            set
            {
                _Balance = value;
                _flagBalance = true;
            }
        }
        private long? _Balance;
        private bool _flagBalance;

        /// <summary>
        /// Whether Balance is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Balance was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeBalance()
        {
            return _flagBalance;
        }
        /// <summary>
        /// The date the balance of the account became negative (NegativeBalanceEvent)
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "negativeSinceDate", EmitDefaultValue = true)]
        public DateTime? NegativeSinceDate
        {
            get{ return _NegativeSinceDate;}
            set
            {
                _NegativeSinceDate = value;
                _flagNegativeSinceDate = true;
            }
        }
        private DateTime? _NegativeSinceDate;
        private bool _flagNegativeSinceDate;

        /// <summary>
        /// Whether NegativeSinceDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when NegativeSinceDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeNegativeSinceDate()
        {
            return _flagNegativeSinceDate;
        }
        /// <summary>
        /// The currency of the negative balance settings
        /// </summary>
        [DataMember(Name = "negativeCurrency", EmitDefaultValue = false)]
        public string? NegativeCurrency
        {
            get{ return _NegativeCurrency;}
            set
            {
                _NegativeCurrency = value;
                _flagNegativeCurrency = true;
            }
        }
        private string? _NegativeCurrency;
        private bool _flagNegativeCurrency;

        /// <summary>
        /// Whether NegativeCurrency is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when NegativeCurrency was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeNegativeCurrency()
        {
            return _flagNegativeCurrency;
        }
        /// <summary>
        /// The negative balance limit of the account, in cents
        /// </summary>
        [DataMember(Name = "negativeLimit", EmitDefaultValue = true)]
        public long? NegativeLimit
        {
            get{ return _NegativeLimit;}
            set
            {
                _NegativeLimit = value;
                _flagNegativeLimit = true;
            }
        }
        private long? _NegativeLimit;
        private bool _flagNegativeLimit;

        /// <summary>
        /// Whether NegativeLimit is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when NegativeLimit was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeNegativeLimit()
        {
            return _flagNegativeLimit;
        }
        /// <summary>
        /// The soft negative balance limit of the account, in cents
        /// </summary>
        [DataMember(Name = "negativeSoftLimit", EmitDefaultValue = true)]
        public long? NegativeSoftLimit
        {
            get{ return _NegativeSoftLimit;}
            set
            {
                _NegativeSoftLimit = value;
                _flagNegativeSoftLimit = true;
            }
        }
        private long? _NegativeSoftLimit;
        private bool _flagNegativeSoftLimit;

        /// <summary>
        /// Whether NegativeSoftLimit is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when NegativeSoftLimit was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeNegativeSoftLimit()
        {
            return _flagNegativeSoftLimit;
        }
        /// <summary>
        /// The number of days until the account is locked
        /// </summary>
        [DataMember(Name = "daysUntilLocked", EmitDefaultValue = true)]
        public int? DaysUntilLocked
        {
            get{ return _DaysUntilLocked;}
            set
            {
                _DaysUntilLocked = value;
                _flagDaysUntilLocked = true;
            }
        }
        private int? _DaysUntilLocked;
        private bool _flagDaysUntilLocked;

        /// <summary>
        /// Whether DaysUntilLocked is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DaysUntilLocked was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDaysUntilLocked()
        {
            return _flagDaysUntilLocked;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class BillingNotification {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  Payload: ").Append(Payload).Append("\n");
            sb.Append("  Watermark: ").Append(Watermark).Append("\n");
            sb.Append("  Currency: ").Append(Currency).Append("\n");
            sb.Append("  Balance: ").Append(Balance).Append("\n");
            sb.Append("  NegativeSinceDate: ").Append(NegativeSinceDate).Append("\n");
            sb.Append("  NegativeCurrency: ").Append(NegativeCurrency).Append("\n");
            sb.Append("  NegativeLimit: ").Append(NegativeLimit).Append("\n");
            sb.Append("  NegativeSoftLimit: ").Append(NegativeSoftLimit).Append("\n");
            sb.Append("  DaysUntilLocked: ").Append(DaysUntilLocked).Append("\n");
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
