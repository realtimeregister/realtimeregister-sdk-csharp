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
    /// The payload of a DomainExpiryReportNotification
    /// </summary>
    [DataContract(Name = "DomainExpiryNotificationPayload")]
    public partial class DomainExpiryNotificationPayload : NotificationPayload, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DomainExpiryNotificationPayload" /> class.
        /// </summary>
        /// <param name="renewDomains">The domains that will be renewed automatically: their expiry date, by domain name.</param>
        /// <param name="renewQuotes">The renewal quote of each domain that will be renewed, by domain name.</param>
        /// <param name="expireDomains">The domains that will expire: their expiry date, by domain name.</param>
        /// <param name="renewalWindows">The date before which each domain that will expire has to be renewed (its expiry date minus the expiry date offset of its registry), by domain name.</param>
        /// <param name="premiumDomains">The premium domains in the report.</param>
        /// <param name="currentCredit">The current balance of each account of the customer, in cents, by currency.</param>
        /// <param name="estimatedCredit">The estimated balance of each account of the customer at the end of the reporting period, in cents, by currency.</param>
        /// <param name="totalInPrimaryCurrency">The total of the renewal quotes in the primary currency of the customer: a single entry, the amount in cents by currency. Null when the customer has no primary currency..</param>
        /// <param name="creditCritical">Whether the estimated balance is too low to cover the renewals.</param>
        /// <param name="quoteTotal">The total of the renewal quotes, in cents, by currency.</param>
        /// <param name="data">Additional data of the notification, by name.</param>
        public DomainExpiryNotificationPayload(
            Dictionary<string, DateTime>? renewDomains = default,
            Dictionary<string, Quote>? renewQuotes = default,
            Dictionary<string, DateTime>? expireDomains = default,
            Dictionary<string, DateTime>? renewalWindows = default,
            List<string>? premiumDomains = default,
            Dictionary<string, long>? currentCredit = default,
            Dictionary<string, long>? estimatedCredit = default,
            Dictionary<string, long>? totalInPrimaryCurrency = default,
            bool? creditCritical = default,
            Dictionary<string, long>? quoteTotal = default,
            Dictionary<string, string>? data = default) : base(
            data: data)
        {
            this._RenewDomains = renewDomains;
            if (this.RenewDomains != null)
            {
                this._flagRenewDomains = true;
            }
            this._RenewQuotes = renewQuotes;
            if (this.RenewQuotes != null)
            {
                this._flagRenewQuotes = true;
            }
            this._ExpireDomains = expireDomains;
            if (this.ExpireDomains != null)
            {
                this._flagExpireDomains = true;
            }
            this._RenewalWindows = renewalWindows;
            if (this.RenewalWindows != null)
            {
                this._flagRenewalWindows = true;
            }
            this._PremiumDomains = premiumDomains;
            if (this.PremiumDomains != null)
            {
                this._flagPremiumDomains = true;
            }
            this._CurrentCredit = currentCredit;
            if (this.CurrentCredit != null)
            {
                this._flagCurrentCredit = true;
            }
            this._EstimatedCredit = estimatedCredit;
            if (this.EstimatedCredit != null)
            {
                this._flagEstimatedCredit = true;
            }
            this._TotalInPrimaryCurrency = totalInPrimaryCurrency;
            if (this.TotalInPrimaryCurrency != null)
            {
                this._flagTotalInPrimaryCurrency = true;
            }
            if (creditCritical != null)
            {
                this._CreditCritical = creditCritical.Value;
                this._flagCreditCritical = true;
            }
            this._QuoteTotal = quoteTotal;
            if (this.QuoteTotal != null)
            {
                this._flagQuoteTotal = true;
            }
        }

        /// <summary>
        /// The domains that will be renewed automatically: their expiry date, by domain name
        /// </summary>
        [DataMember(Name = "renewDomains", EmitDefaultValue = false)]
        public Dictionary<string, DateTime>? RenewDomains
        {
            get{ return _RenewDomains;}
            set
            {
                _RenewDomains = value;
                _flagRenewDomains = true;
            }
        }
        private Dictionary<string, DateTime>? _RenewDomains;
        private bool _flagRenewDomains;

        /// <summary>
        /// Whether RenewDomains is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RenewDomains was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRenewDomains()
        {
            return _flagRenewDomains;
        }
        /// <summary>
        /// The renewal quote of each domain that will be renewed, by domain name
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
        /// The domains that will expire: their expiry date, by domain name
        /// </summary>
        [DataMember(Name = "expireDomains", EmitDefaultValue = false)]
        public Dictionary<string, DateTime>? ExpireDomains
        {
            get{ return _ExpireDomains;}
            set
            {
                _ExpireDomains = value;
                _flagExpireDomains = true;
            }
        }
        private Dictionary<string, DateTime>? _ExpireDomains;
        private bool _flagExpireDomains;

        /// <summary>
        /// Whether ExpireDomains is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ExpireDomains was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeExpireDomains()
        {
            return _flagExpireDomains;
        }
        /// <summary>
        /// The date before which each domain that will expire has to be renewed (its expiry date minus the expiry date offset of its registry), by domain name
        /// </summary>
        [DataMember(Name = "renewalWindows", EmitDefaultValue = false)]
        public Dictionary<string, DateTime>? RenewalWindows
        {
            get{ return _RenewalWindows;}
            set
            {
                _RenewalWindows = value;
                _flagRenewalWindows = true;
            }
        }
        private Dictionary<string, DateTime>? _RenewalWindows;
        private bool _flagRenewalWindows;

        /// <summary>
        /// Whether RenewalWindows is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RenewalWindows was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRenewalWindows()
        {
            return _flagRenewalWindows;
        }
        /// <summary>
        /// The premium domains in the report
        /// </summary>
        [DataMember(Name = "premiumDomains", EmitDefaultValue = false)]
        public List<string>? PremiumDomains
        {
            get{ return _PremiumDomains;}
            set
            {
                _PremiumDomains = value;
                _flagPremiumDomains = true;
            }
        }
        private List<string>? _PremiumDomains;
        private bool _flagPremiumDomains;

        /// <summary>
        /// Whether PremiumDomains is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PremiumDomains was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePremiumDomains()
        {
            return _flagPremiumDomains;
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
        /// The estimated balance of each account of the customer at the end of the reporting period, in cents, by currency
        /// </summary>
        [DataMember(Name = "estimatedCredit", EmitDefaultValue = false)]
        public Dictionary<string, long>? EstimatedCredit
        {
            get{ return _EstimatedCredit;}
            set
            {
                _EstimatedCredit = value;
                _flagEstimatedCredit = true;
            }
        }
        private Dictionary<string, long>? _EstimatedCredit;
        private bool _flagEstimatedCredit;

        /// <summary>
        /// Whether EstimatedCredit is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when EstimatedCredit was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeEstimatedCredit()
        {
            return _flagEstimatedCredit;
        }
        /// <summary>
        /// The total of the renewal quotes in the primary currency of the customer: a single entry, the amount in cents by currency. Null when the customer has no primary currency.
        /// </summary>
        [DataMember(Name = "totalInPrimaryCurrency", EmitDefaultValue = true)]
        public Dictionary<string, long>? TotalInPrimaryCurrency
        {
            get{ return _TotalInPrimaryCurrency;}
            set
            {
                _TotalInPrimaryCurrency = value;
                _flagTotalInPrimaryCurrency = true;
            }
        }
        private Dictionary<string, long>? _TotalInPrimaryCurrency;
        private bool _flagTotalInPrimaryCurrency;

        /// <summary>
        /// Whether TotalInPrimaryCurrency is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when TotalInPrimaryCurrency was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTotalInPrimaryCurrency()
        {
            return _flagTotalInPrimaryCurrency;
        }
        /// <summary>
        /// Whether the estimated balance is too low to cover the renewals
        /// </summary>
        [DataMember(Name = "creditCritical", EmitDefaultValue = true)]
        public bool? CreditCritical
        {
            get{ return _CreditCritical;}
            set
            {
                _CreditCritical = value;
                _flagCreditCritical = true;
            }
        }
        private bool? _CreditCritical;
        private bool _flagCreditCritical;

        /// <summary>
        /// Whether CreditCritical is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when CreditCritical was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCreditCritical()
        {
            return _flagCreditCritical;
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
            sb.Append("class DomainExpiryNotificationPayload {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  RenewDomains: ").Append(RenewDomains).Append("\n");
            sb.Append("  RenewQuotes: ").Append(RenewQuotes).Append("\n");
            sb.Append("  ExpireDomains: ").Append(ExpireDomains).Append("\n");
            sb.Append("  RenewalWindows: ").Append(RenewalWindows).Append("\n");
            sb.Append("  PremiumDomains: ").Append(PremiumDomains).Append("\n");
            sb.Append("  CurrentCredit: ").Append(CurrentCredit).Append("\n");
            sb.Append("  EstimatedCredit: ").Append(EstimatedCredit).Append("\n");
            sb.Append("  TotalInPrimaryCurrency: ").Append(TotalInPrimaryCurrency).Append("\n");
            sb.Append("  CreditCritical: ").Append(CreditCritical).Append("\n");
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
