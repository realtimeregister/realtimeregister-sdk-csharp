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
    /// Exchange rates for converting to a currency
    /// </summary>
    [DataContract(Name = "ExchangeRate")]
    public partial class ExchangeRate : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ExchangeRate" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ExchangeRate() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ExchangeRate" /> class.
        /// </summary>
        /// <param name="currency">The currency the rates convert to (required).</param>
        /// <param name="exchangerates">Exchange rates, map of currency and rate.</param>
        public ExchangeRate(
            string currency,
            Dictionary<string, decimal>? exchangerates = default)
        {
            // to ensure "currency" is required (not null)
            if (currency == null)
            {
                throw new ArgumentNullException(nameof(currency), "ExchangeRate requires currency");
            }
            this._Currency = currency;
            this._flagCurrency = true;
            this._Exchangerates = exchangerates;
            if (this.Exchangerates != null)
            {
                this._flagExchangerates = true;
            }
        }

        /// <summary>
        /// The currency the rates convert to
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
        /// Exchange rates, map of currency and rate
        /// </summary>
        [DataMember(Name = "exchangerates", EmitDefaultValue = false)]
        public Dictionary<string, decimal>? Exchangerates
        {
            get{ return _Exchangerates;}
            set
            {
                _Exchangerates = value;
                _flagExchangerates = true;
            }
        }
        private Dictionary<string, decimal>? _Exchangerates;
        private bool _flagExchangerates;

        /// <summary>
        /// Whether Exchangerates is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Exchangerates was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeExchangerates()
        {
            return _flagExchangerates;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ExchangeRate {\n");
            sb.Append("  Currency: ").Append(Currency).Append("\n");
            sb.Append("  Exchangerates: ").Append(Exchangerates).Append("\n");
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
