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
    /// A billable item produced by a process.
    /// </summary>
    [DataContract(Name = "ProcessBillable")]
    public partial class ProcessBillable : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProcessBillable" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ProcessBillable() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ProcessBillable" /> class.
        /// </summary>
        /// <param name="product">The product that was billed (required).</param>
        /// <param name="action">The action that was billed (required).</param>
        /// <param name="quantity">The quantity that was billed (required).</param>
        /// <param name="providerName">The provider the billable belongs to.</param>
        public ProcessBillable(
            string product,
            string action,
            int quantity,
            string? providerName = default)
        {
            // to ensure "product" is required (not null)
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "ProcessBillable requires product");
            }
            this._Product = product;
            this._flagProduct = true;
            // to ensure "action" is required (not null)
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action), "ProcessBillable requires action");
            }
            this._Action = action;
            this._flagAction = true;
            this._Quantity = quantity;
            this._flagQuantity = true;
            this._ProviderName = providerName;
            if (this.ProviderName != null)
            {
                this._flagProviderName = true;
            }
        }

        /// <summary>
        /// The product that was billed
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
        /// The action that was billed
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
        /// The quantity that was billed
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
        /// The provider the billable belongs to
        /// </summary>
        [DataMember(Name = "providerName", EmitDefaultValue = false)]
        public string? ProviderName
        {
            get{ return _ProviderName;}
            set
            {
                _ProviderName = value;
                _flagProviderName = true;
            }
        }
        private string? _ProviderName;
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ProcessBillable {\n");
            sb.Append("  Product: ").Append(Product).Append("\n");
            sb.Append("  Action: ").Append(Action).Append("\n");
            sb.Append("  Quantity: ").Append(Quantity).Append("\n");
            sb.Append("  ProviderName: ").Append(ProviderName).Append("\n");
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
