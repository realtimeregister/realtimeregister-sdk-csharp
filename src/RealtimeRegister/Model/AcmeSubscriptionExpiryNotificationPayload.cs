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
    /// The payload of an AcmeSubscriptionExpiryReportNotification
    /// </summary>
    [DataContract(Name = "AcmeSubscriptionExpiryNotificationPayload")]
    public partial class AcmeSubscriptionExpiryNotificationPayload : NotificationPayload, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AcmeSubscriptionExpiryNotificationPayload" /> class.
        /// </summary>
        /// <param name="renewSubscriptions">The subscriptions that will be renewed automatically.</param>
        /// <param name="renewQuotes">The renewal quote of each subscription that will be renewed, by subscription ID.</param>
        /// <param name="expireSubscriptions">The subscriptions that will expire.</param>
        /// <param name="currentCredit">The current balance of each account of the customer, in cents, by currency.</param>
        /// <param name="quoteTotal">The total of the renewal quotes, in cents, by currency.</param>
        /// <param name="data">Additional data of the notification, by name.</param>
        public AcmeSubscriptionExpiryNotificationPayload(
            List<AcmeSubscriptionPayload>? renewSubscriptions = default,
            Dictionary<string, Quote>? renewQuotes = default,
            List<AcmeSubscriptionPayload>? expireSubscriptions = default,
            Dictionary<string, long>? currentCredit = default,
            Dictionary<string, long>? quoteTotal = default,
            Dictionary<string, string>? data = default) : base(
            data: data)
        {
            this._RenewSubscriptions = renewSubscriptions;
            if (this.RenewSubscriptions != null)
            {
                this._flagRenewSubscriptions = true;
            }
            this._RenewQuotes = renewQuotes;
            if (this.RenewQuotes != null)
            {
                this._flagRenewQuotes = true;
            }
            this._ExpireSubscriptions = expireSubscriptions;
            if (this.ExpireSubscriptions != null)
            {
                this._flagExpireSubscriptions = true;
            }
            this._CurrentCredit = currentCredit;
            if (this.CurrentCredit != null)
            {
                this._flagCurrentCredit = true;
            }
            this._QuoteTotal = quoteTotal;
            if (this.QuoteTotal != null)
            {
                this._flagQuoteTotal = true;
            }
        }

        /// <summary>
        /// The subscriptions that will be renewed automatically
        /// </summary>
        [DataMember(Name = "renewSubscriptions", EmitDefaultValue = false)]
        public List<AcmeSubscriptionPayload>? RenewSubscriptions
        {
            get{ return _RenewSubscriptions;}
            set
            {
                _RenewSubscriptions = value;
                _flagRenewSubscriptions = true;
            }
        }
        private List<AcmeSubscriptionPayload>? _RenewSubscriptions;
        private bool _flagRenewSubscriptions;

        /// <summary>
        /// Whether RenewSubscriptions is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RenewSubscriptions was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRenewSubscriptions()
        {
            return _flagRenewSubscriptions;
        }
        /// <summary>
        /// The renewal quote of each subscription that will be renewed, by subscription ID
        /// </summary>
        [DataMember(Name = "renewQuotes", EmitDefaultValue = false)]
        public Dictionary<string, Quote>? RenewQuotes
        {
            get{ return _RenewQuotes;}
            set
            {
                _RenewQuotes = value;
                _flagRenewQuotes = true;
            }
        }
        private Dictionary<string, Quote>? _RenewQuotes;
        private bool _flagRenewQuotes;

        /// <summary>
        /// Whether RenewQuotes is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RenewQuotes was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRenewQuotes()
        {
            return _flagRenewQuotes;
        }
        /// <summary>
        /// The subscriptions that will expire
        /// </summary>
        [DataMember(Name = "expireSubscriptions", EmitDefaultValue = false)]
        public List<AcmeSubscriptionPayload>? ExpireSubscriptions
        {
            get{ return _ExpireSubscriptions;}
            set
            {
                _ExpireSubscriptions = value;
                _flagExpireSubscriptions = true;
            }
        }
        private List<AcmeSubscriptionPayload>? _ExpireSubscriptions;
        private bool _flagExpireSubscriptions;

        /// <summary>
        /// Whether ExpireSubscriptions is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ExpireSubscriptions was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeExpireSubscriptions()
        {
            return _flagExpireSubscriptions;
        }
        /// <summary>
        /// The current balance of each account of the customer, in cents, by currency
        /// </summary>
        [DataMember(Name = "currentCredit", EmitDefaultValue = false)]
        public Dictionary<string, long>? CurrentCredit
        {
            get{ return _CurrentCredit;}
            set
            {
                _CurrentCredit = value;
                _flagCurrentCredit = true;
            }
        }
        private Dictionary<string, long>? _CurrentCredit;
        private bool _flagCurrentCredit;

        /// <summary>
        /// Whether CurrentCredit is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when CurrentCredit was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCurrentCredit()
        {
            return _flagCurrentCredit;
        }
        /// <summary>
        /// The total of the renewal quotes, in cents, by currency
        /// </summary>
        [DataMember(Name = "quoteTotal", EmitDefaultValue = false)]
        public Dictionary<string, long>? QuoteTotal
        {
            get{ return _QuoteTotal;}
            set
            {
                _QuoteTotal = value;
                _flagQuoteTotal = true;
            }
        }
        private Dictionary<string, long>? _QuoteTotal;
        private bool _flagQuoteTotal;

        /// <summary>
        /// Whether QuoteTotal is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when QuoteTotal was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeQuoteTotal()
        {
            return _flagQuoteTotal;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class AcmeSubscriptionExpiryNotificationPayload {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  RenewSubscriptions: ").Append(RenewSubscriptions).Append("\n");
            sb.Append("  RenewQuotes: ").Append(RenewQuotes).Append("\n");
            sb.Append("  ExpireSubscriptions: ").Append(ExpireSubscriptions).Append("\n");
            sb.Append("  CurrentCredit: ").Append(CurrentCredit).Append("\n");
            sb.Append("  QuoteTotal: ").Append(QuoteTotal).Append("\n");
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
            yield break;
        }
    }

}
