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
    /// <para>A SiteLock site</para><para>The shape a <c>fields</c> selection answers with: SiteLockSite with every property optional. Only the guarantee differs - the properties, their types and their documentation are the same. Ask without <c>fields</c> to get a full SiteLockSite and its guarantees back.</para>
    /// </summary>
    [DataContract(Name = "SparseSiteLockSite")]
    public partial class SparseSiteLockSite : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SparseSiteLockSite" /> class.
        /// </summary>
        /// <param name="createdDate">The date the site was created.</param>
        /// <param name="updatedDate">The date the site was last updated.</param>
        /// <param name="account">The username of the account the site belongs to.</param>
        /// <param name="domainName">The domain name of the site.</param>
        /// <param name="plan">The SiteLock plan of the site.</param>
        /// <param name="renewalDate">The date the site is renewed.</param>
        /// <param name="addOns">The add-ons of the site.</param>
        /// <param name="customer">The customer handle the account belongs to.</param>
        public SparseSiteLockSite(
            DateTime? createdDate = default,
            DateTime? updatedDate = default,
            string? account = default,
            string? domainName = default,
            string? plan = default,
            DateTime? renewalDate = default,
            List<SiteLockAddOn>? addOns = default,
            string? customer = default)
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
            this._Account = account;
            if (this.Account != null)
            {
                this._flagAccount = true;
            }
            this._DomainName = domainName;
            if (this.DomainName != null)
            {
                this._flagDomainName = true;
            }
            this._Plan = plan;
            if (this.Plan != null)
            {
                this._flagPlan = true;
            }
            if (renewalDate != null)
            {
                this._RenewalDate = renewalDate.Value;
                this._flagRenewalDate = true;
            }
            this._AddOns = addOns;
            if (this.AddOns != null)
            {
                this._flagAddOns = true;
            }
            this._Customer = customer;
            if (this.Customer != null)
            {
                this._flagCustomer = true;
            }
        }

        /// <summary>
        /// The date the site was created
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
        /// The date the site was last updated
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
        /// The username of the account the site belongs to
        /// </summary>
        [DataMember(Name = "account", EmitDefaultValue = false)]
        public string? Account
        {
            get{ return _Account;}
            set
            {
                _Account = value;
                _flagAccount = true;
            }
        }
        private string? _Account;
        private bool _flagAccount;

        /// <summary>
        /// Whether Account is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Account was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAccount()
        {
            return _flagAccount;
        }
        /// <summary>
        /// The domain name of the site
        /// </summary>
        [DataMember(Name = "domainName", EmitDefaultValue = false)]
        public string? DomainName
        {
            get{ return _DomainName;}
            set
            {
                _DomainName = value;
                _flagDomainName = true;
            }
        }
        private string? _DomainName;
        private bool _flagDomainName;

        /// <summary>
        /// Whether DomainName is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DomainName was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDomainName()
        {
            return _flagDomainName;
        }
        /// <summary>
        /// The SiteLock plan of the site
        /// </summary>
        [DataMember(Name = "plan", EmitDefaultValue = false)]
        public string? Plan
        {
            get{ return _Plan;}
            set
            {
                _Plan = value;
                _flagPlan = true;
            }
        }
        private string? _Plan;
        private bool _flagPlan;

        /// <summary>
        /// Whether Plan is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Plan was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePlan()
        {
            return _flagPlan;
        }
        /// <summary>
        /// The date the site is renewed
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "renewalDate", EmitDefaultValue = true)]
        public DateTime? RenewalDate
        {
            get{ return _RenewalDate;}
            set
            {
                _RenewalDate = value;
                _flagRenewalDate = true;
            }
        }
        private DateTime? _RenewalDate;
        private bool _flagRenewalDate;

        /// <summary>
        /// Whether RenewalDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RenewalDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRenewalDate()
        {
            return _flagRenewalDate;
        }
        /// <summary>
        /// The add-ons of the site
        /// </summary>
        [DataMember(Name = "addOns", EmitDefaultValue = false)]
        public List<SiteLockAddOn>? AddOns
        {
            get{ return _AddOns;}
            set
            {
                _AddOns = value;
                _flagAddOns = true;
            }
        }
        private List<SiteLockAddOn>? _AddOns;
        private bool _flagAddOns;

        /// <summary>
        /// Whether AddOns is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AddOns was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAddOns()
        {
            return _flagAddOns;
        }
        /// <summary>
        /// The customer handle the account belongs to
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SparseSiteLockSite {\n");
            sb.Append("  CreatedDate: ").Append(CreatedDate).Append("\n");
            sb.Append("  UpdatedDate: ").Append(UpdatedDate).Append("\n");
            sb.Append("  Account: ").Append(Account).Append("\n");
            sb.Append("  DomainName: ").Append(DomainName).Append("\n");
            sb.Append("  Plan: ").Append(Plan).Append("\n");
            sb.Append("  RenewalDate: ").Append(RenewalDate).Append("\n");
            sb.Append("  AddOns: ").Append(AddOns).Append("\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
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
            // DomainName (string) maxLength
            if (this.DomainName != null && this.DomainName.Length > 255)
            {
                yield return new ValidationResult("Invalid value for DomainName, length must be less than 255.", new [] { "DomainName" });
            }

            // DomainName (string) minLength
            if (this.DomainName != null && this.DomainName.Length < 3)
            {
                yield return new ValidationResult("Invalid value for DomainName, length must be greater than 3.", new [] { "DomainName" });
            }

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
