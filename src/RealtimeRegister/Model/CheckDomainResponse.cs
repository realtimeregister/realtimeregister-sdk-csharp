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
    /// Response of a domain availability check.
    /// </summary>
    [DataContract(Name = "CheckDomainResponse")]
    public partial class CheckDomainResponse : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CheckDomainResponse" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CheckDomainResponse() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CheckDomainResponse" /> class.
        /// </summary>
        /// <param name="available">Indicates whether the domain name is available (required).</param>
        /// <param name="reason">If not available, the reason why the domain name is not available.</param>
        /// <param name="premium">Indicates whether the domain name is premium.</param>
        /// <param name="price">The price for the action (if available create otherwise transfer) for the premium domain, in cents.</param>
        /// <param name="renewPrice">The price for the action renew for the premium domain, in cents.</param>
        /// <param name="currency">The currency for the action for the premium domain.</param>
        public CheckDomainResponse(
            bool available,
            string? reason = default,
            bool? premium = default,
            long? price = default,
            long? renewPrice = default,
            string? currency = default)
        {
            this._Available = available;
            this._flagAvailable = true;
            this._Reason = reason;
            if (this.Reason != null)
            {
                this._flagReason = true;
            }
            if (premium != null)
            {
                this._Premium = premium.Value;
                this._flagPremium = true;
            }
            if (price != null)
            {
                this._Price = price.Value;
                this._flagPrice = true;
            }
            if (renewPrice != null)
            {
                this._RenewPrice = renewPrice.Value;
                this._flagRenewPrice = true;
            }
            this._Currency = currency;
            if (this.Currency != null)
            {
                this._flagCurrency = true;
            }
        }

        /// <summary>
        /// Indicates whether the domain name is available
        /// </summary>
        [DataMember(Name = "available", IsRequired = true, EmitDefaultValue = true)]
        public bool Available
        {
            get{ return _Available;}
            set
            {
                _Available = value;
                _flagAvailable = true;
            }
        }
        private bool _Available;
        private bool _flagAvailable;

        /// <summary>
        /// Whether Available is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Available was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAvailable()
        {
            return _flagAvailable;
        }
        /// <summary>
        /// If not available, the reason why the domain name is not available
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
        /// Indicates whether the domain name is premium
        /// </summary>
        [DataMember(Name = "premium", EmitDefaultValue = true)]
        public bool? Premium
        {
            get{ return _Premium;}
            set
            {
                _Premium = value;
                _flagPremium = true;
            }
        }
        private bool? _Premium;
        private bool _flagPremium;

        /// <summary>
        /// Whether Premium is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Premium was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePremium()
        {
            return _flagPremium;
        }
        /// <summary>
        /// The price for the action (if available create otherwise transfer) for the premium domain, in cents
        /// </summary>
        [DataMember(Name = "price", EmitDefaultValue = true)]
        public long? Price
        {
            get{ return _Price;}
            set
            {
                _Price = value;
                _flagPrice = true;
            }
        }
        private long? _Price;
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
        /// The price for the action renew for the premium domain, in cents
        /// </summary>
        [DataMember(Name = "renewPrice", EmitDefaultValue = true)]
        public long? RenewPrice
        {
            get{ return _RenewPrice;}
            set
            {
                _RenewPrice = value;
                _flagRenewPrice = true;
            }
        }
        private long? _RenewPrice;
        private bool _flagRenewPrice;

        /// <summary>
        /// Whether RenewPrice is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RenewPrice was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRenewPrice()
        {
            return _flagRenewPrice;
        }
        /// <summary>
        /// The currency for the action for the premium domain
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
            sb.Append("class CheckDomainResponse {\n");
            sb.Append("  Available: ").Append(Available).Append("\n");
            sb.Append("  Reason: ").Append(Reason).Append("\n");
            sb.Append("  Premium: ").Append(Premium).Append("\n");
            sb.Append("  Price: ").Append(Price).Append("\n");
            sb.Append("  RenewPrice: ").Append(RenewPrice).Append("\n");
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
            yield break;
        }
    }

}
