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
    /// The command of a user createrecoverykeys process.
    /// </summary>
    [DataContract(Name = "CreateRecoveryKeysCommand")]
    public partial class CreateRecoveryKeysCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateRecoveryKeysCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CreateRecoveryKeysCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateRecoveryKeysCommand" /> class.
        /// </summary>
        /// <param name="customer">customer (required).</param>
        /// <param name="loginName">loginName (required).</param>
        public CreateRecoveryKeysCommand(
            string customer,
            string loginName)
        {
            // to ensure "customer" is required (not null)
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer), "CreateRecoveryKeysCommand requires customer");
            }
            this._Customer = customer;
            this._flagCustomer = true;
            // to ensure "loginName" is required (not null)
            if (loginName == null)
            {
                throw new ArgumentNullException(nameof(loginName), "CreateRecoveryKeysCommand requires loginName");
            }
            this._LoginName = loginName;
            this._flagLoginName = true;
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreateRecoveryKeysCommand {\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  LoginName: ").Append(LoginName).Append("\n");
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
