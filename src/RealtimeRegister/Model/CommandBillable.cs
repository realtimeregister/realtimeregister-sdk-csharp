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
    /// A billable item associated with a command.
    /// </summary>
    [DataContract(Name = "CommandBillable")]
    public partial class CommandBillable : IValidatableObject
    {

        /// <summary>
        /// The action
        /// </summary>

        [DataMember(Name = "action", IsRequired = true, EmitDefaultValue = true)]
        public BillableAction Action
        {
            get{ return _Action;}
            set
            {
                _Action = value;
                _flagAction = true;
            }
        }
        private BillableAction _Action;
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
        /// Initializes a new instance of the <see cref="CommandBillable" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CommandBillable() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CommandBillable" /> class.
        /// </summary>
        /// <param name="product">The product (required).</param>
        /// <param name="action">The action (required).</param>
        /// <param name="quantity">The maximum quantity, default 1.</param>
        public CommandBillable(
            string product,
            BillableAction action,
            int? quantity = default)
        {
            // to ensure "product" is required (not null)
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "CommandBillable requires product");
            }
            this._Product = product;
            this._flagProduct = true;
            this._Action = action;
            this._flagAction = true;
            if (quantity != null)
            {
                this._Quantity = quantity.Value;
                this._flagQuantity = true;
            }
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
        /// The maximum quantity, default 1
        /// </summary>
        [DataMember(Name = "quantity", EmitDefaultValue = true)]
        public int? Quantity
        {
            get{ return _Quantity;}
            set
            {
                _Quantity = value;
                _flagQuantity = true;
            }
        }
        private int? _Quantity;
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CommandBillable {\n");
            sb.Append("  Product: ").Append(Product).Append("\n");
            sb.Append("  Action: ").Append(Action).Append("\n");
            sb.Append("  Quantity: ").Append(Quantity).Append("\n");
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
            // Product (string) maxLength
            if (this.Product != null && this.Product.Length > 40)
            {
                yield return new ValidationResult("Invalid value for Product, length must be less than 40.", new [] { "Product" });
            }

            // Product (string) minLength
            if (this.Product != null && this.Product.Length < 3)
            {
                yield return new ValidationResult("Invalid value for Product, length must be greater than 3.", new [] { "Product" });
            }

            // Quantity (int) minimum
            if (this.Quantity < (int)0)
            {
                yield return new ValidationResult("Invalid value for Quantity, must be a value greater than or equal to 0.", new [] { "Quantity" });
            }

            yield break;
        }
    }

}
