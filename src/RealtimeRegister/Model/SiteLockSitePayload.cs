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
    /// A SiteLock site in a renewal report
    /// </summary>
    [DataContract(Name = "SiteLockSitePayload")]
    public partial class SiteLockSitePayload : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SiteLockSitePayload" /> class.
        /// </summary>
        /// <param name="account">The SiteLock account of the site.</param>
        /// <param name="domainName">The domain name of the site.</param>
        /// <param name="plan">The plan of the site.</param>
        /// <param name="renewalDate">The renewal date of the site.</param>
        /// <param name="customer">The customer the site belongs to.</param>
        public SiteLockSitePayload(
            string? account = default,
            string? domainName = default,
            string? plan = default,
            DateTime? renewalDate = default,
            string? customer = default)
        {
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
            this._Customer = customer;
            if (this.Customer != null)
            {
                this._flagCustomer = true;
            }
        }

        /// <summary>
        /// The SiteLock account of the site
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
        /// The plan of the site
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
        /// The renewal date of the site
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
        /// The customer the site belongs to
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
            sb.Append("class SiteLockSitePayload {\n");
            sb.Append("  Account: ").Append(Account).Append("\n");
            sb.Append("  DomainName: ").Append(DomainName).Append("\n");
            sb.Append("  Plan: ").Append(Plan).Append("\n");
            sb.Append("  RenewalDate: ").Append(RenewalDate).Append("\n");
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
            yield break;
        }
    }

}
