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
using System.ComponentModel.DataAnnotations;
using FileParameter = RealtimeRegister.Client.FileParameter;
using OpenAPIDateConverter = RealtimeRegister.Client.OpenAPIDateConverter;

namespace RealtimeRegister.Model
{
    /// <summary>
    /// The command of a billing negativeBalance process.
    /// </summary>
    [DataContract(Name = "SetNegativeBalanceCommand")]
    public partial class SetNegativeBalanceCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SetNegativeBalanceCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected SetNegativeBalanceCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="SetNegativeBalanceCommand" /> class.
        /// </summary>
        /// <param name="minimumMarkup">The minimum markup on a negative balance, in cents (required).</param>
        /// <param name="limit">The negative balance limit, in cents (required).</param>
        /// <param name="softLimit">The soft negative balance limit, in cents (required).</param>
        /// <param name="accountLock">accountLock (required).</param>
        /// <param name="currency">currency (required).</param>
        /// <param name="markup">markup (required).</param>
        public SetNegativeBalanceCommand(
            long minimumMarkup,
            long limit,
            long softLimit,
            int accountLock,
            string currency,
            Dictionary<string, decimal> markup)
        {
            this._MinimumMarkup = minimumMarkup;
            this._flagMinimumMarkup = true;
            this._Limit = limit;
            this._flagLimit = true;
            this._SoftLimit = softLimit;
            this._flagSoftLimit = true;
            this._AccountLock = accountLock;
            this._flagAccountLock = true;
            // to ensure "currency" is required (not null)
            if (currency == null)
            {
                throw new ArgumentNullException(nameof(currency), "SetNegativeBalanceCommand requires currency");
            }
            this._Currency = currency;
            this._flagCurrency = true;
            // to ensure "markup" is required (not null)
            if (markup == null)
            {
                throw new ArgumentNullException(nameof(markup), "SetNegativeBalanceCommand requires markup");
            }
            this._Markup = markup;
            this._flagMarkup = true;
        }

        /// <summary>
        /// The minimum markup on a negative balance, in cents
        /// </summary>
        [DataMember(Name = "minimumMarkup", IsRequired = true, EmitDefaultValue = true)]
        public long MinimumMarkup
        {
            get{ return _MinimumMarkup;}
            set
            {
                _MinimumMarkup = value;
                _flagMinimumMarkup = true;
            }
        }
        private long _MinimumMarkup;
        private bool _flagMinimumMarkup;

        /// <summary>
        /// Whether MinimumMarkup is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when MinimumMarkup was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMinimumMarkup()
        {
            return _flagMinimumMarkup;
        }
        /// <summary>
        /// The negative balance limit, in cents
        /// </summary>
        [DataMember(Name = "limit", IsRequired = true, EmitDefaultValue = true)]
        public long Limit
        {
            get{ return _Limit;}
            set
            {
                _Limit = value;
                _flagLimit = true;
            }
        }
        private long _Limit;
        private bool _flagLimit;

        /// <summary>
        /// Whether Limit is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Limit was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLimit()
        {
            return _flagLimit;
        }
        /// <summary>
        /// The soft negative balance limit, in cents
        /// </summary>
        [DataMember(Name = "softLimit", IsRequired = true, EmitDefaultValue = true)]
        public long SoftLimit
        {
            get{ return _SoftLimit;}
            set
            {
                _SoftLimit = value;
                _flagSoftLimit = true;
            }
        }
        private long _SoftLimit;
        private bool _flagSoftLimit;

        /// <summary>
        /// Whether SoftLimit is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when SoftLimit was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeSoftLimit()
        {
            return _flagSoftLimit;
        }
        /// <summary>
        /// Gets or Sets AccountLock
        /// </summary>
        [DataMember(Name = "accountLock", IsRequired = true, EmitDefaultValue = true)]
        public int AccountLock
        {
            get{ return _AccountLock;}
            set
            {
                _AccountLock = value;
                _flagAccountLock = true;
            }
        }
        private int _AccountLock;
        private bool _flagAccountLock;

        /// <summary>
        /// Whether AccountLock is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AccountLock was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAccountLock()
        {
            return _flagAccountLock;
        }
        /// <summary>
        /// Gets or Sets Currency
        /// </summary>
        [DataMember(Name = "currency", IsRequired = true, EmitDefaultValue = true)]
        public string Currency
        {
            get{ return _Currency;}
            set
            {
                _Currency = value;
                _flagCurrency = true;
            }
        }
        private string _Currency;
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
        /// Gets or Sets Markup
        /// </summary>
        [DataMember(Name = "markup", IsRequired = true, EmitDefaultValue = true)]
        public Dictionary<string, decimal> Markup
        {
            get{ return _Markup;}
            set
            {
                _Markup = value;
                _flagMarkup = true;
            }
        }
        private Dictionary<string, decimal> _Markup;
        private bool _flagMarkup;

        /// <summary>
        /// Whether Markup is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Markup was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMarkup()
        {
            return _flagMarkup;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SetNegativeBalanceCommand {\n");
            sb.Append("  MinimumMarkup: ").Append(MinimumMarkup).Append("\n");
            sb.Append("  Limit: ").Append(Limit).Append("\n");
            sb.Append("  SoftLimit: ").Append(SoftLimit).Append("\n");
            sb.Append("  AccountLock: ").Append(AccountLock).Append("\n");
            sb.Append("  Currency: ").Append(Currency).Append("\n");
            sb.Append("  Markup: ").Append(Markup).Append("\n");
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
            // MinimumMarkup (long) minimum
            if (this.MinimumMarkup < (long)0)
            {
                yield return new ValidationResult("Invalid value for MinimumMarkup, must be a value greater than or equal to 0.", new [] { "MinimumMarkup" });
            }

            // Limit (long) minimum
            if (this.Limit < (long)0)
            {
                yield return new ValidationResult("Invalid value for Limit, must be a value greater than or equal to 0.", new [] { "Limit" });
            }

            // SoftLimit (long) minimum
            if (this.SoftLimit < (long)0)
            {
                yield return new ValidationResult("Invalid value for SoftLimit, must be a value greater than or equal to 0.", new [] { "SoftLimit" });
            }

            // AccountLock (int) minimum
            if (this.AccountLock < (int)1)
            {
                yield return new ValidationResult("Invalid value for AccountLock, must be a value greater than or equal to 1.", new [] { "AccountLock" });
            }

            yield break;
        }
    }

}
