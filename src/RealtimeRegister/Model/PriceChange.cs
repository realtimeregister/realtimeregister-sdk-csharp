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
    /// An upcoming price change
    /// </summary>
    [DataContract(Name = "PriceChange")]
    public partial class PriceChange : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PriceChange" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected PriceChange() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="PriceChange" /> class.
        /// </summary>
        /// <param name="product">The product (required).</param>
        /// <param name="action">The action (required).</param>
        /// <param name="currency">The currency for the product (required).</param>
        /// <param name="price">The price for the action for the product, in cents (required).</param>
        /// <param name="fromDate">The effective date of the price change (required).</param>
        public PriceChange(
            string product,
            string action,
            string currency,
            long price,
            DateTime fromDate)
        {
            // to ensure "product" is required (not null)
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "PriceChange requires product");
            }
            this._Product = product;
            this._flagProduct = true;
            // to ensure "action" is required (not null)
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action), "PriceChange requires action");
            }
            this._Action = action;
            this._flagAction = true;
            // to ensure "currency" is required (not null)
            if (currency == null)
            {
                throw new ArgumentNullException(nameof(currency), "PriceChange requires currency");
            }
            this._Currency = currency;
            this._flagCurrency = true;
            this._Price = price;
            this._flagPrice = true;
            this._FromDate = fromDate;
            this._flagFromDate = true;
        }

        /// <summary>
        /// The product
        /// </summary>
        [DataMember(Name = "product", IsRequired = true, EmitDefaultValue = true)]
        public string Product
        {
            get{ return _Product;}
            set
            {
                _Product = value;
                _flagProduct = true;
            }
        }
        private string _Product;
        private bool _flagProduct;

        /// <summary>
        /// Whether Product is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Product was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProduct()
        {
            return _flagProduct;
        }
        /// <summary>
        /// The action
        /// </summary>
        [DataMember(Name = "action", IsRequired = true, EmitDefaultValue = true)]
        public string Action
        {
            get{ return _Action;}
            set
            {
                _Action = value;
                _flagAction = true;
            }
        }
        private string _Action;
        private bool _flagAction;

        /// <summary>
        /// Whether Action is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Action was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAction()
        {
            return _flagAction;
        }
        /// <summary>
        /// The currency for the product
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
        /// The price for the action for the product, in cents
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
        /// The effective date of the price change
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "fromDate", IsRequired = true, EmitDefaultValue = true)]
        public DateTime FromDate
        {
            get{ return _FromDate;}
            set
            {
                _FromDate = value;
                _flagFromDate = true;
            }
        }
        private DateTime _FromDate;
        private bool _flagFromDate;

        /// <summary>
        /// Whether FromDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when FromDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeFromDate()
        {
            return _flagFromDate;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class PriceChange {\n");
            sb.Append("  Product: ").Append(Product).Append("\n");
            sb.Append("  Action: ").Append(Action).Append("\n");
            sb.Append("  Currency: ").Append(Currency).Append("\n");
            sb.Append("  Price: ").Append(Price).Append("\n");
            sb.Append("  FromDate: ").Append(FromDate).Append("\n");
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
