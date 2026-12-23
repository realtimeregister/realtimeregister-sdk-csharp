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
    /// Command to create a SiteLock site.
    /// </summary>
    [DataContract(Name = "CreateSiteLockSiteCommand")]
    public partial class CreateSiteLockSiteCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateSiteLockSiteCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CreateSiteLockSiteCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateSiteLockSiteCommand" /> class.
        /// </summary>
        /// <param name="account">The username of the account the site belongs to (required).</param>
        /// <param name="plan">The SiteLock plan for the site (required).</param>
        public CreateSiteLockSiteCommand(
            string account,
            string plan)
        {
            // to ensure "account" is required (not null)
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account), "CreateSiteLockSiteCommand requires account");
            }
            this._Account = account;
            this._flagAccount = true;
            // to ensure "plan" is required (not null)
            if (plan == null)
            {
                throw new ArgumentNullException(nameof(plan), "CreateSiteLockSiteCommand requires plan");
            }
            this._Plan = plan;
            this._flagPlan = true;
        }

        /// <summary>
        /// The username of the account the site belongs to
        /// </summary>
        [DataMember(Name = "account", IsRequired = true, EmitDefaultValue = true)]
        public string Account
        {
            get{ return _Account;}
            set
            {
                _Account = value;
                _flagAccount = true;
            }
        }
        private string _Account;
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
        /// The SiteLock plan for the site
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
            sb.Append("class CreateSiteLockSiteCommand {\n");
            sb.Append("  Account: ").Append(Account).Append("\n");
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
            // Account (string) maxLength
            if (this.Account != null && this.Account.Length > 64)
            {
                yield return new ValidationResult("Invalid value for Account, length must be less than 64.", new [] { "Account" });
            }

            // Account (string) minLength
            if (this.Account != null && this.Account.Length < 8)
            {
                yield return new ValidationResult("Invalid value for Account, length must be greater than 8.", new [] { "Account" });
            }

            yield break;
        }
    }

}
