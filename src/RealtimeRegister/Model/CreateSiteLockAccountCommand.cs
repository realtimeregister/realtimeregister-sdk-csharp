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
    /// Command to create a SiteLock account.
    /// </summary>
    [DataContract(Name = "CreateSiteLockAccountCommand")]
    public partial class CreateSiteLockAccountCommand : IValidatableObject
    {

        /// <summary>
        /// The language of the account
        /// </summary>

        [DataMember(Name = "language", EmitDefaultValue = true)]
        public SiteLockLanguage? Language
        {
            get{ return _Language;}
            set
            {
                _Language = value;
                _flagLanguage = true;
            }
        }
        private SiteLockLanguage? _Language;
        private bool _flagLanguage;

        /// <summary>
        /// Whether Language is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Language was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLanguage()
        {
            return _flagLanguage;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateSiteLockAccountCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CreateSiteLockAccountCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateSiteLockAccountCommand" /> class.
        /// </summary>
        /// <param name="billables">Acknowledgment of billables for this request.</param>
        /// <param name="brand">The brand to link the account to.</param>
        /// <param name="email">The email address of the account (required).</param>
        /// <param name="password">The password for the account, generated when not supplied.</param>
        /// <param name="language">The language of the account.</param>
        /// <param name="domainName">The domain name of the first site (required).</param>
        /// <param name="plan">The SiteLock plan for the first site (required).</param>
        public CreateSiteLockAccountCommand(
            string email,
            string domainName,
            string plan,
            List<CommandBillable>? billables = default,
            string? brand = default,
            string? password = default,
            SiteLockLanguage? language = default)
        {
            // to ensure "email" is required (not null)
            if (email == null)
            {
                throw new ArgumentNullException(nameof(email), "CreateSiteLockAccountCommand requires email");
            }
            this._Email = email;
            this._flagEmail = true;
            // to ensure "domainName" is required (not null)
            if (domainName == null)
            {
                throw new ArgumentNullException(nameof(domainName), "CreateSiteLockAccountCommand requires domainName");
            }
            this._DomainName = domainName;
            this._flagDomainName = true;
            // to ensure "plan" is required (not null)
            if (plan == null)
            {
                throw new ArgumentNullException(nameof(plan), "CreateSiteLockAccountCommand requires plan");
            }
            this._Plan = plan;
            this._flagPlan = true;
            this._Billables = billables;
            if (this.Billables != null)
            {
                this._flagBillables = true;
            }
            this._Brand = brand;
            if (this.Brand != null)
            {
                this._flagBrand = true;
            }
            this._Password = password;
            if (this.Password != null)
            {
                this._flagPassword = true;
            }
            if (language != null)
            {
                this._Language = language.Value;
                this._flagLanguage = true;
            }
        }

        /// <summary>
        /// Acknowledgment of billables for this request
        /// </summary>
        [DataMember(Name = "billables", EmitDefaultValue = false)]
        public List<CommandBillable>? Billables
        {
            get{ return _Billables;}
            set
            {
                _Billables = value;
                _flagBillables = true;
            }
        }
        private List<CommandBillable>? _Billables;
        private bool _flagBillables;

        /// <summary>
        /// Whether Billables is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Billables was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeBillables()
        {
            return _flagBillables;
        }
        /// <summary>
        /// The brand to link the account to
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
        /// The email address of the account
        /// </summary>
        [DataMember(Name = "email", IsRequired = true, EmitDefaultValue = true)]
        public string Email
        {
            get{ return _Email;}
            set
            {
                _Email = value;
                _flagEmail = true;
            }
        }
        private string _Email;
        private bool _flagEmail;

        /// <summary>
        /// Whether Email is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Email was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeEmail()
        {
            return _flagEmail;
        }
        /// <summary>
        /// The password for the account, generated when not supplied
        /// </summary>
        [DataMember(Name = "password", EmitDefaultValue = false)]
        public string? Password
        {
            get{ return _Password;}
            set
            {
                _Password = value;
                _flagPassword = true;
            }
        }
        private string? _Password;
        private bool _flagPassword;

        /// <summary>
        /// Whether Password is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Password was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePassword()
        {
            return _flagPassword;
        }
        /// <summary>
        /// The domain name of the first site
        /// </summary>
        [DataMember(Name = "domainName", IsRequired = true, EmitDefaultValue = true)]
        public string DomainName
        {
            get{ return _DomainName;}
            set
            {
                _DomainName = value;
                _flagDomainName = true;
            }
        }
        private string _DomainName;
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
        /// The SiteLock plan for the first site
        /// </summary>
        [DataMember(Name = "plan", IsRequired = true, EmitDefaultValue = true)]
        public string Plan
        {
            get{ return _Plan;}
            set
            {
                _Plan = value;
                _flagPlan = true;
            }
        }
        private string _Plan;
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreateSiteLockAccountCommand {\n");
            sb.Append("  Billables: ").Append(Billables).Append("\n");
            sb.Append("  Brand: ").Append(Brand).Append("\n");
            sb.Append("  Email: ").Append(Email).Append("\n");
            sb.Append("  Password: ").Append(Password).Append("\n");
            sb.Append("  Language: ").Append(Language).Append("\n");
            sb.Append("  DomainName: ").Append(DomainName).Append("\n");
            sb.Append("  Plan: ").Append(Plan).Append("\n");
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
            // Email (string) maxLength
            if (this.Email != null && this.Email.Length > 255)
            {
                yield return new ValidationResult("Invalid value for Email, length must be less than 255.", new [] { "Email" });
            }

            // Email (string) minLength
            if (this.Email != null && this.Email.Length < 6)
            {
                yield return new ValidationResult("Invalid value for Email, length must be greater than 6.", new [] { "Email" });
            }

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

            yield break;
        }
    }

}
