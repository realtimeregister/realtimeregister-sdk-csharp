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
    /// The command of a customer bulkPushTransfer process.
    /// </summary>
    [DataContract(Name = "BulkPushTransferCommand")]
    public partial class BulkPushTransferCommand : IValidatableObject
    {

        /// <summary>
        /// Gets or Sets BrandHandling
        /// </summary>

        [DataMember(Name = "brandHandling", IsRequired = true, EmitDefaultValue = true)]
        public BulkPushBrandOption BrandHandling
        {
            get{ return _BrandHandling;}
            set
            {
                _BrandHandling = value;
                _flagBrandHandling = true;
            }
        }
        private BulkPushBrandOption _BrandHandling;
        private bool _flagBrandHandling;

        /// <summary>
        /// Whether BrandHandling is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when BrandHandling was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeBrandHandling()
        {
            return _flagBrandHandling;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="BulkPushTransferCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected BulkPushTransferCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="BulkPushTransferCommand" /> class.
        /// </summary>
        /// <param name="customer">customer (required).</param>
        /// <param name="fromCustomer">fromCustomer (required).</param>
        /// <param name="prefix">prefix.</param>
        /// <param name="brandHandling">brandHandling (required).</param>
        /// <param name="brandToUse">brandToUse.</param>
        /// <param name="domainNames">domainNames (required).</param>
        public BulkPushTransferCommand(
            string customer,
            string fromCustomer,
            BulkPushBrandOption brandHandling,
            List<string> domainNames,
            string? prefix = default,
            string? brandToUse = default)
        {
            // to ensure "customer" is required (not null)
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer), "BulkPushTransferCommand requires customer");
            }
            this._Customer = customer;
            this._flagCustomer = true;
            // to ensure "fromCustomer" is required (not null)
            if (fromCustomer == null)
            {
                throw new ArgumentNullException(nameof(fromCustomer), "BulkPushTransferCommand requires fromCustomer");
            }
            this._FromCustomer = fromCustomer;
            this._flagFromCustomer = true;
            this._BrandHandling = brandHandling;
            this._flagBrandHandling = true;
            // to ensure "domainNames" is required (not null)
            if (domainNames == null)
            {
                throw new ArgumentNullException(nameof(domainNames), "BulkPushTransferCommand requires domainNames");
            }
            this._DomainNames = domainNames;
            this._flagDomainNames = true;
            this._Prefix = prefix;
            if (this.Prefix != null)
            {
                this._flagPrefix = true;
            }
            this._BrandToUse = brandToUse;
            if (this.BrandToUse != null)
            {
                this._flagBrandToUse = true;
            }
        }

        /// <summary>
        /// Gets or Sets Customer
        /// </summary>
        [DataMember(Name = "customer", IsRequired = true, EmitDefaultValue = true)]
        public string Customer
        {
            get{ return _Customer;}
            set
            {
                _Customer = value;
                _flagCustomer = true;
            }
        }
        private string _Customer;
        private bool _flagCustomer;

        /// <summary>
        /// Whether Customer is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Customer was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCustomer()
        {
            return _flagCustomer;
        }
        /// <summary>
        /// Gets or Sets FromCustomer
        /// </summary>
        [DataMember(Name = "fromCustomer", IsRequired = true, EmitDefaultValue = true)]
        public string FromCustomer
        {
            get{ return _FromCustomer;}
            set
            {
                _FromCustomer = value;
                _flagFromCustomer = true;
            }
        }
        private string _FromCustomer;
        private bool _flagFromCustomer;

        /// <summary>
        /// Whether FromCustomer is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when FromCustomer was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeFromCustomer()
        {
            return _flagFromCustomer;
        }
        /// <summary>
        /// Gets or Sets Prefix
        /// </summary>
        [DataMember(Name = "prefix", EmitDefaultValue = false)]
        public string? Prefix
        {
            get{ return _Prefix;}
            set
            {
                _Prefix = value;
                _flagPrefix = true;
            }
        }
        private string? _Prefix;
        private bool _flagPrefix;

        /// <summary>
        /// Whether Prefix is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Prefix was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePrefix()
        {
            return _flagPrefix;
        }
        /// <summary>
        /// Gets or Sets BrandToUse
        /// </summary>
        [DataMember(Name = "brandToUse", EmitDefaultValue = false)]
        public string? BrandToUse
        {
            get{ return _BrandToUse;}
            set
            {
                _BrandToUse = value;
                _flagBrandToUse = true;
            }
        }
        private string? _BrandToUse;
        private bool _flagBrandToUse;

        /// <summary>
        /// Whether BrandToUse is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when BrandToUse was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeBrandToUse()
        {
            return _flagBrandToUse;
        }
        /// <summary>
        /// Gets or Sets DomainNames
        /// </summary>
        [DataMember(Name = "domainNames", IsRequired = true, EmitDefaultValue = true)]
        public List<string> DomainNames
        {
            get{ return _DomainNames;}
            set
            {
                _DomainNames = value;
                _flagDomainNames = true;
            }
        }
        private List<string> _DomainNames;
        private bool _flagDomainNames;

        /// <summary>
        /// Whether DomainNames is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DomainNames was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDomainNames()
        {
            return _flagDomainNames;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class BulkPushTransferCommand {\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  FromCustomer: ").Append(FromCustomer).Append("\n");
            sb.Append("  Prefix: ").Append(Prefix).Append("\n");
            sb.Append("  BrandHandling: ").Append(BrandHandling).Append("\n");
            sb.Append("  BrandToUse: ").Append(BrandToUse).Append("\n");
            sb.Append("  DomainNames: ").Append(DomainNames).Append("\n");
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
            // Customer (string) maxLength
            if (this.Customer != null && this.Customer.Length > 40)
            {
                yield return new ValidationResult("Invalid value for Customer, length must be less than 40.", new [] { "Customer" });
            }

            // Customer (string) minLength
            if (this.Customer != null && this.Customer.Length < 3)
            {
                yield return new ValidationResult("Invalid value for Customer, length must be greater than 3.", new [] { "Customer" });
            }

            // FromCustomer (string) maxLength
            if (this.FromCustomer != null && this.FromCustomer.Length > 40)
            {
                yield return new ValidationResult("Invalid value for FromCustomer, length must be less than 40.", new [] { "FromCustomer" });
            }

            // FromCustomer (string) minLength
            if (this.FromCustomer != null && this.FromCustomer.Length < 3)
            {
                yield return new ValidationResult("Invalid value for FromCustomer, length must be greater than 3.", new [] { "FromCustomer" });
            }

            yield break;
        }
    }

}
