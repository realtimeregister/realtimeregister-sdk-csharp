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
    /// The available credits of the customer account
    /// </summary>
    [DataContract(Name = "CreditInfo")]
    public partial class CreditInfo : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreditInfo" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CreditInfo() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreditInfo" /> class.
        /// </summary>
        /// <param name="accounts">The currency accounts of the customer (required).</param>
        public CreditInfo(
            List<CreditInfoAccount> accounts)
        {
            // to ensure "accounts" is required (not null)
            if (accounts == null)
            {
                throw new ArgumentNullException(nameof(accounts), "CreditInfo requires accounts");
            }
            this._Accounts = accounts;
            this._flagAccounts = true;
        }

        /// <summary>
        /// The currency accounts of the customer
        /// </summary>
        [DataMember(Name = "accounts", IsRequired = true, EmitDefaultValue = true)]
        public List<CreditInfoAccount> Accounts
        {
            get{ return _Accounts;}
            set
            {
                _Accounts = value;
                _flagAccounts = true;
            }
        }
        private List<CreditInfoAccount> _Accounts;
        private bool _flagAccounts;

        /// <summary>
        /// Whether Accounts is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Accounts was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAccounts()
        {
            return _flagAccounts;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreditInfo {\n");
            sb.Append("  Accounts: ").Append(Accounts).Append("\n");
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
