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
    /// A product billed in a transaction
    /// </summary>
    [DataContract(Name = "TransactionBillable")]
    public partial class TransactionBillable : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionBillable" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected TransactionBillable() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionBillable" /> class.
        /// </summary>
        /// <param name="amount">The amount charged for this product, in cents (required).</param>
        /// <param name="product">The product (required).</param>
        /// <param name="action">The action (required).</param>
        /// <param name="quantity">The quantity charged (required).</param>
        /// <param name="providerName">The provider name (required).</param>
        /// <param name="description">A description of the billable.</param>
        public TransactionBillable(
            long amount,
            string product,
            string action,
            int quantity,
            string providerName,
            string? description = default)
        {
            this._Amount = amount;
            this._flagAmount = true;
            // to ensure "product" is required (not null)
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "TransactionBillable requires product");
            }
            this._Product = product;
            this._flagProduct = true;
            // to ensure "action" is required (not null)
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action), "TransactionBillable requires action");
            }
            this._Action = action;
            this._flagAction = true;
            this._Quantity = quantity;
            this._flagQuantity = true;
            // to ensure "providerName" is required (not null)
            if (providerName == null)
            {
                throw new ArgumentNullException(nameof(providerName), "TransactionBillable requires providerName");
            }
            this._ProviderName = providerName;
            this._flagProviderName = true;
            this._Description = description;
            if (this.Description != null)
            {
                this._flagDescription = true;
            }
        }

        /// <summary>
        /// The amount charged for this product, in cents
        /// </summary>
        [DataMember(Name = "amount", IsRequired = true, EmitDefaultValue = true)]
        public long Amount
        {
            get{ return _Amount;}
            set
            {
                _Amount = value;
                _flagAmount = true;
            }
        }
        private long _Amount;
        private bool _flagAmount;

        /// <summary>
        /// Whether Amount is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Amount was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAmount()
        {
            return _flagAmount;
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
        /// The quantity charged
        /// </summary>
        [DataMember(Name = "quantity", IsRequired = true, EmitDefaultValue = true)]
        public int Quantity
        {
            get{ return _Quantity;}
            set
            {
                _Quantity = value;
                _flagQuantity = true;
            }
        }
        private int _Quantity;
        private bool _flagQuantity;

        /// <summary>
        /// Whether Quantity is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Quantity was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeQuantity()
        {
            return _flagQuantity;
        }
        /// <summary>
        /// The provider name
        /// </summary>
        [DataMember(Name = "providerName", IsRequired = true, EmitDefaultValue = true)]
        public string ProviderName
        {
            get{ return _ProviderName;}
            set
            {
                _ProviderName = value;
                _flagProviderName = true;
            }
        }
        private string _ProviderName;
        private bool _flagProviderName;

        /// <summary>
        /// Whether ProviderName is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ProviderName was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProviderName()
        {
            return _flagProviderName;
        }
        /// <summary>
        /// A description of the billable
        /// </summary>
        [DataMember(Name = "description", EmitDefaultValue = false)]
        public string? Description
        {
            get{ return _Description;}
            set
            {
                _Description = value;
                _flagDescription = true;
            }
        }
        private string? _Description;
        private bool _flagDescription;

        /// <summary>
        /// Whether Description is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Description was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDescription()
        {
            return _flagDescription;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class TransactionBillable {\n");
            sb.Append("  Amount: ").Append(Amount).Append("\n");
            sb.Append("  Product: ").Append(Product).Append("\n");
            sb.Append("  Action: ").Append(Action).Append("\n");
            sb.Append("  Quantity: ").Append(Quantity).Append("\n");
            sb.Append("  ProviderName: ").Append(ProviderName).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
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
