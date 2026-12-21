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
    /// Request to generate an auth key
    /// </summary>
    [DataContract(Name = "GenerateAuthKeyCommand")]
    public partial class GenerateAuthKeyCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GenerateAuthKeyCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected GenerateAuthKeyCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="GenerateAuthKeyCommand" /> class.
        /// </summary>
        /// <param name="csr">A valid Certificate Signing Request (required).</param>
        /// <param name="product">The SSL product identifier (required).</param>
        public GenerateAuthKeyCommand(
            string csr,
            string product)
        {
            // to ensure "csr" is required (not null)
            if (csr == null)
            {
                throw new ArgumentNullException(nameof(csr), "GenerateAuthKeyCommand requires csr");
            }
            this._Csr = csr;
            this._flagCsr = true;
            // to ensure "product" is required (not null)
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "GenerateAuthKeyCommand requires product");
            }
            this._Product = product;
            this._flagProduct = true;
        }

        /// <summary>
        /// A valid Certificate Signing Request
        /// </summary>
        [DataMember(Name = "csr", IsRequired = true, EmitDefaultValue = true)]
        public string Csr
        {
            get{ return _Csr;}
            set
            {
                _Csr = value;
                _flagCsr = true;
            }
        }
        private string _Csr;
        private bool _flagCsr;

        /// <summary>
        /// Whether Csr is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Csr was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCsr()
        {
            return _flagCsr;
        }
        /// <summary>
        /// The SSL product identifier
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class GenerateAuthKeyCommand {\n");
            sb.Append("  Csr: ").Append(Csr).Append("\n");
            sb.Append("  Product: ").Append(Product).Append("\n");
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
