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
    /// A topical list of prices for all products applicable for the customer
    /// </summary>
    [DataContract(Name = "PriceList")]
    public partial class PriceList : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PriceList" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected PriceList() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="PriceList" /> class.
        /// </summary>
        /// <param name="prices">A list of prices (required).</param>
        /// <param name="priceChanges">A list of price changes.</param>
        /// <param name="promos">A list of promos.</param>
        public PriceList(
            List<Price> prices,
            List<PriceChange>? priceChanges = default,
            List<Promo>? promos = default)
        {
            // to ensure "prices" is required (not null)
            if (prices == null)
            {
                throw new ArgumentNullException(nameof(prices), "PriceList requires prices");
            }
            this._Prices = prices;
            this._flagPrices = true;
            this._PriceChanges = priceChanges;
            if (this.PriceChanges != null)
            {
                this._flagPriceChanges = true;
            }
            this._Promos = promos;
            if (this.Promos != null)
            {
                this._flagPromos = true;
            }
        }

        /// <summary>
        /// A list of prices
        /// </summary>
        [DataMember(Name = "prices", IsRequired = true, EmitDefaultValue = true)]
        public List<Price> Prices
        {
            get{ return _Prices;}
            set
            {
                _Prices = value;
                _flagPrices = true;
            }
        }
        private List<Price> _Prices;
        private bool _flagPrices;

        /// <summary>
        /// Whether Prices is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Prices was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePrices()
        {
            return _flagPrices;
        }
        /// <summary>
        /// A list of price changes
        /// </summary>
        [DataMember(Name = "priceChanges", EmitDefaultValue = false)]
        public List<PriceChange>? PriceChanges
        {
            get{ return _PriceChanges;}
            set
            {
                _PriceChanges = value;
                _flagPriceChanges = true;
            }
        }
        private List<PriceChange>? _PriceChanges;
        private bool _flagPriceChanges;

        /// <summary>
        /// Whether PriceChanges is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PriceChanges was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePriceChanges()
        {
            return _flagPriceChanges;
        }
        /// <summary>
        /// A list of promos
        /// </summary>
        [DataMember(Name = "promos", EmitDefaultValue = false)]
        public List<Promo>? Promos
        {
            get{ return _Promos;}
            set
            {
                _Promos = value;
                _flagPromos = true;
            }
        }
        private List<Promo>? _Promos;
        private bool _flagPromos;

        /// <summary>
        /// Whether Promos is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Promos was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePromos()
        {
            return _flagPromos;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class PriceList {\n");
            sb.Append("  Prices: ").Append(Prices).Append("\n");
            sb.Append("  PriceChanges: ").Append(PriceChanges).Append("\n");
            sb.Append("  Promos: ").Append(Promos).Append("\n");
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
