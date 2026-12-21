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
    /// The command of a user createapikey process.
    /// </summary>
    [DataContract(Name = "CreateApiKeyCommand")]
    public partial class CreateApiKeyCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateApiKeyCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CreateApiKeyCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateApiKeyCommand" /> class.
        /// </summary>
        /// <param name="customer">customer (required).</param>
        /// <param name="loginName">loginName (required).</param>
        /// <param name="description">description.</param>
        /// <param name="api">api.</param>
        /// <param name="isproxy">isproxy.</param>
        public CreateApiKeyCommand(
            string customer,
            string loginName,
            string? description = default,
            bool? api = default,
            bool? isproxy = default)
        {
            // to ensure "customer" is required (not null)
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer), "CreateApiKeyCommand requires customer");
            }
            this._Customer = customer;
            this._flagCustomer = true;
            // to ensure "loginName" is required (not null)
            if (loginName == null)
            {
                throw new ArgumentNullException(nameof(loginName), "CreateApiKeyCommand requires loginName");
            }
            this._LoginName = loginName;
            this._flagLoginName = true;
            this._Description = description;
            if (this.Description != null)
            {
                this._flagDescription = true;
            }
            if (api != null)
            {
                this._Api = api.Value;
                this._flagApi = true;
            }
            if (isproxy != null)
            {
                this._Isproxy = isproxy.Value;
                this._flagIsproxy = true;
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
        /// Gets or Sets LoginName
        /// </summary>
        [DataMember(Name = "loginName", IsRequired = true, EmitDefaultValue = true)]
        public string LoginName
        {
            get{ return _LoginName;}
            set
            {
                _LoginName = value;
                _flagLoginName = true;
            }
        }
        private string _LoginName;
        private bool _flagLoginName;

        /// <summary>
        /// Whether LoginName is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when LoginName was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLoginName()
        {
            return _flagLoginName;
        }
        /// <summary>
        /// Gets or Sets Description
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreateApiKeyCommand {\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  LoginName: ").Append(LoginName).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  Api: ").Append(Api).Append("\n");
            sb.Append("  Isproxy: ").Append(Isproxy).Append("\n");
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

            // LoginName (string) maxLength
            if (this.LoginName != null && this.LoginName.Length > 40)
            {
                yield return new ValidationResult("Invalid value for LoginName, length must be less than 40.", new [] { "LoginName" });
            }

            // LoginName (string) minLength
            if (this.LoginName != null && this.LoginName.Length < 3)
            {
                yield return new ValidationResult("Invalid value for LoginName, length must be greater than 3.", new [] { "LoginName" });
            }

            yield break;
        }
    }

}
