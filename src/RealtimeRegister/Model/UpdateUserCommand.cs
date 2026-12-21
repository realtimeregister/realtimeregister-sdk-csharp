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
    /// The command of a user update process.
    /// </summary>
    [DataContract(Name = "UpdateUserCommand")]
    public partial class UpdateUserCommand : IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Language
        /// </summary>

        [DataMember(Name = "language", EmitDefaultValue = true)]
        public Language? Language
        {
            get{ return _Language;}
            set
            {
                _Language = value;
                _flagLanguage = true;
            }
        }
        private Language? _Language;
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
        /// Initializes a new instance of the <see cref="UpdateUserCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected UpdateUserCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUserCommand" /> class.
        /// </summary>
        /// <param name="fullName">fullName.</param>
        /// <param name="email">email.</param>
        /// <param name="customer">customer (required).</param>
        /// <param name="language">language.</param>
        /// <param name="api">api.</param>
        /// <param name="web">web.</param>
        /// <param name="isproxy">isproxy.</param>
        /// <param name="roles">roles.</param>
        /// <param name="whitelist">whitelist.</param>
        /// <param name="mfaForced">mfaForced.</param>
        public UpdateUserCommand(
            string customer,
            string? fullName = default,
            string? email = default,
            Language? language = default,
            bool? api = default,
            bool? web = default,
            bool? isproxy = default,
            List<string>? roles = default,
            List<string>? whitelist = default,
            bool? mfaForced = default)
        {
            // to ensure "customer" is required (not null)
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer), "UpdateUserCommand requires customer");
            }
            this._Customer = customer;
            this._flagCustomer = true;
            this._FullName = fullName;
            if (this.FullName != null)
            {
                this._flagFullName = true;
            }
            this._Email = email;
            if (this.Email != null)
            {
                this._flagEmail = true;
            }
            if (language != null)
            {
                this._Language = language.Value;
                this._flagLanguage = true;
            }
            if (api != null)
            {
                this._Api = api.Value;
                this._flagApi = true;
            }
            if (web != null)
            {
                this._Web = web.Value;
                this._flagWeb = true;
            }
            if (isproxy != null)
            {
                this._Isproxy = isproxy.Value;
                this._flagIsproxy = true;
            }
            this._Roles = roles;
            if (this.Roles != null)
            {
                this._flagRoles = true;
            }
            this._Whitelist = whitelist;
            if (this.Whitelist != null)
            {
                this._flagWhitelist = true;
            }
            if (mfaForced != null)
            {
                this._MfaForced = mfaForced.Value;
                this._flagMfaForced = true;
            }
        }

        /// <summary>
        /// Gets or Sets FullName
        /// </summary>
        [DataMember(Name = "fullName", EmitDefaultValue = false)]
        public string? FullName
        {
            get{ return _FullName;}
            set
            {
                _FullName = value;
                _flagFullName = true;
            }
        }
        private string? _FullName;
        private bool _flagFullName;

        /// <summary>
        /// Whether FullName is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when FullName was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeFullName()
        {
            return _flagFullName;
        }
        /// <summary>
        /// Gets or Sets Email
        /// </summary>
        [DataMember(Name = "email", EmitDefaultValue = false)]
        public string? Email
        {
            get{ return _Email;}
            set
            {
                _Email = value;
                _flagEmail = true;
            }
        }
        private string? _Email;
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
        /// Gets or Sets Api
        /// </summary>
        [DataMember(Name = "api", EmitDefaultValue = true)]
        public bool? Api
        {
            get{ return _Api;}
            set
            {
                _Api = value;
                _flagApi = true;
            }
        }
        private bool? _Api;
        private bool _flagApi;

        /// <summary>
        /// Whether Api is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Api was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeApi()
        {
            return _flagApi;
        }
        /// <summary>
        /// Gets or Sets Web
        /// </summary>
        [DataMember(Name = "web", EmitDefaultValue = true)]
        public bool? Web
        {
            get{ return _Web;}
            set
            {
                _Web = value;
                _flagWeb = true;
            }
        }
        private bool? _Web;
        private bool _flagWeb;

        /// <summary>
        /// Whether Web is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Web was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeWeb()
        {
            return _flagWeb;
        }
        /// <summary>
        /// Gets or Sets Isproxy
        /// </summary>
        [DataMember(Name = "isproxy", EmitDefaultValue = true)]
        public bool? Isproxy
        {
            get{ return _Isproxy;}
            set
            {
                _Isproxy = value;
                _flagIsproxy = true;
            }
        }
        private bool? _Isproxy;
        private bool _flagIsproxy;

        /// <summary>
        /// Whether Isproxy is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Isproxy was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeIsproxy()
        {
            return _flagIsproxy;
        }
        /// <summary>
        /// Gets or Sets Roles
        /// </summary>
        [DataMember(Name = "roles", EmitDefaultValue = false)]
        public List<string>? Roles
        {
            get{ return _Roles;}
            set
            {
                _Roles = value;
                _flagRoles = true;
            }
        }
        private List<string>? _Roles;
        private bool _flagRoles;

        /// <summary>
        /// Whether Roles is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Roles was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRoles()
        {
            return _flagRoles;
        }
        /// <summary>
        /// Gets or Sets Whitelist
        /// </summary>
        [DataMember(Name = "whitelist", EmitDefaultValue = false)]
        public List<string>? Whitelist
        {
            get{ return _Whitelist;}
            set
            {
                _Whitelist = value;
                _flagWhitelist = true;
            }
        }
        private List<string>? _Whitelist;
        private bool _flagWhitelist;

        /// <summary>
        /// Whether Whitelist is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Whitelist was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeWhitelist()
        {
            return _flagWhitelist;
        }
        /// <summary>
        /// Gets or Sets MfaForced
        /// </summary>
        [DataMember(Name = "mfaForced", EmitDefaultValue = true)]
        public bool? MfaForced
        {
            get{ return _MfaForced;}
            set
            {
                _MfaForced = value;
                _flagMfaForced = true;
            }
        }
        private bool? _MfaForced;
        private bool _flagMfaForced;

        /// <summary>
        /// Whether MfaForced is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when MfaForced was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMfaForced()
        {
            return _flagMfaForced;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class UpdateUserCommand {\n");
            sb.Append("  FullName: ").Append(FullName).Append("\n");
            sb.Append("  Email: ").Append(Email).Append("\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  Language: ").Append(Language).Append("\n");
            sb.Append("  Api: ").Append(Api).Append("\n");
            sb.Append("  Web: ").Append(Web).Append("\n");
            sb.Append("  Isproxy: ").Append(Isproxy).Append("\n");
            sb.Append("  Roles: ").Append(Roles).Append("\n");
            sb.Append("  Whitelist: ").Append(Whitelist).Append("\n");
            sb.Append("  MfaForced: ").Append(MfaForced).Append("\n");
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
