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
    /// The command of a billing minimumDepositAmount process.
    /// </summary>
    [DataContract(Name = "SetCustomerMinimumDepositAmountCommand")]
    public partial class SetCustomerMinimumDepositAmountCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SetCustomerMinimumDepositAmountCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected SetCustomerMinimumDepositAmountCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="SetCustomerMinimumDepositAmountCommand" /> class.
        /// </summary>
        /// <param name="amount">The minimum deposit amount, in cents (required).</param>
        public SetCustomerMinimumDepositAmountCommand(
            long amount)
        {
            this._Amount = amount;
            this._flagAmount = true;
        }

        /// <summary>
        /// The minimum deposit amount, in cents
        /// </summary>
        [DataMember(Name = "amount", IsRequired = true, EmitDefaultValue = true)]
        public long Amount
        {
            get{ return _Amount;}
            set
            {
                _Amount = value;
                _flagAmount = true;
            }
        }
        private long _Amount;
        private bool _flagAmount;

        /// <summary>
        /// Whether Amount is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Amount was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAmount()
        {
            return _flagAmount;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SetCustomerMinimumDepositAmountCommand {\n");
            sb.Append("  Amount: ").Append(Amount).Append("\n");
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
            // Amount (long) minimum
            if (this.Amount < (long)1)
            {
                yield return new ValidationResult("Invalid value for Amount, must be a value greater than or equal to 1.", new [] { "Amount" });
            }

            yield break;
        }
    }

}
