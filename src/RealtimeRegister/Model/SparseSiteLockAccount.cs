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
    /// <para>A SiteLock account</para><para>The shape a <c>fields</c> selection answers with: SiteLockAccount with every property optional. Only the guarantee differs - the properties, their types and their documentation are the same. Ask without <c>fields</c> to get a full SiteLockAccount and its guarantees back.</para>
    /// </summary>
    [DataContract(Name = "SparseSiteLockAccount")]
    public partial class SparseSiteLockAccount : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SparseSiteLockAccount" /> class.
        /// </summary>
        /// <param name="createdDate">The date the account was created.</param>
        /// <param name="updatedDate">The date the account was last updated.</param>
        /// <param name="customer">The customer the account belongs to.</param>
        /// <param name="brand">The brand the account belongs to, absent on some older accounts.</param>
        /// <param name="username">The username of the account.</param>
        /// <param name="sites">The sites of the account.</param>
        public SparseSiteLockAccount(
            DateTime? createdDate = default,
            DateTime? updatedDate = default,
            string? customer = default,
            string? brand = default,
            string? username = default,
            List<SparseSiteLockSite>? sites = default)
        {
            if (createdDate != null)
            {
                this._CreatedDate = createdDate.Value;
                this._flagCreatedDate = true;
            }
            if (updatedDate != null)
            {
                this._UpdatedDate = updatedDate.Value;
                this._flagUpdatedDate = true;
            }
            this._Customer = customer;
            if (this.Customer != null)
            {
                this._flagCustomer = true;
            }
            this._Brand = brand;
            if (this.Brand != null)
            {
                this._flagBrand = true;
            }
            this._Username = username;
            if (this.Username != null)
            {
                this._flagUsername = true;
            }
            this._Sites = sites;
            if (this.Sites != null)
            {
                this._flagSites = true;
            }
        }

        /// <summary>
        /// The date the account was created
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "createdDate", EmitDefaultValue = true)]
        public DateTime? CreatedDate
        {
            get{ return _CreatedDate;}
            set
            {
                _CreatedDate = value;
                _flagCreatedDate = true;
            }
        }
        private DateTime? _CreatedDate;
        private bool _flagCreatedDate;

        /// <summary>
        /// Whether CreatedDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when CreatedDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCreatedDate()
        {
            return _flagCreatedDate;
        }
        /// <summary>
        /// The date the account was last updated
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "updatedDate", EmitDefaultValue = true)]
        public DateTime? UpdatedDate
        {
            get{ return _UpdatedDate;}
            set
            {
                _UpdatedDate = value;
                _flagUpdatedDate = true;
            }
        }
        private DateTime? _UpdatedDate;
        private bool _flagUpdatedDate;

        /// <summary>
        /// Whether UpdatedDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when UpdatedDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeUpdatedDate()
        {
            return _flagUpdatedDate;
        }
        /// <summary>
        /// The customer the account belongs to
        /// </summary>
        [DataMember(Name = "customer", EmitDefaultValue = false)]
        public string? Customer
        {
            get{ return _Customer;}
            set
            {
                _Customer = value;
                _flagCustomer = true;
            }
        }
        private string? _Customer;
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
        /// The brand the account belongs to, absent on some older accounts
        /// </summary>
        [DataMember(Name = "brand", EmitDefaultValue = false)]
        public string? Brand
        {
            get{ return _Brand;}
            set
            {
                _Brand = value;
                _flagBrand = true;
            }
        }
        private string? _Brand;
        private bool _flagBrand;

        /// <summary>
        /// Whether Brand is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Brand was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeBrand()
        {
            return _flagBrand;
        }
        /// <summary>
        /// The username of the account
        /// </summary>
        [DataMember(Name = "username", EmitDefaultValue = false)]
        public string? Username
        {
            get{ return _Username;}
            set
            {
                _Username = value;
                _flagUsername = true;
            }
        }
        private string? _Username;
        private bool _flagUsername;

        /// <summary>
        /// Whether Username is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Username was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeUsername()
        {
            return _flagUsername;
        }
        /// <summary>
        /// The sites of the account
        /// </summary>
        [DataMember(Name = "sites", EmitDefaultValue = false)]
        public List<SparseSiteLockSite>? Sites
        {
            get{ return _Sites;}
            set
            {
                _Sites = value;
                _flagSites = true;
            }
        }
        private List<SparseSiteLockSite>? _Sites;
        private bool _flagSites;

        /// <summary>
        /// Whether Sites is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Sites was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeSites()
        {
            return _flagSites;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SparseSiteLockAccount {\n");
            sb.Append("  CreatedDate: ").Append(CreatedDate).Append("\n");
            sb.Append("  UpdatedDate: ").Append(UpdatedDate).Append("\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  Brand: ").Append(Brand).Append("\n");
            sb.Append("  Username: ").Append(Username).Append("\n");
            sb.Append("  Sites: ").Append(Sites).Append("\n");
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

            yield break;
        }
    }

}
