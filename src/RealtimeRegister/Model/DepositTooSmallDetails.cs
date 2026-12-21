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
using JsonSubTypes;
using System.ComponentModel.DataAnnotations;
using FileParameter = RealtimeRegister.Client.FileParameter;
using OpenAPIDateConverter = RealtimeRegister.Client.OpenAPIDateConverter;

namespace RealtimeRegister.Model
{
    /// <summary>
    /// The deposit amount is less than the required minimum.
    /// </summary>
    [DataContract(Name = "DepositTooSmallDetails")]
    public partial class DepositTooSmallDetails : SrsError, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DepositTooSmallDetails" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected DepositTooSmallDetails() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="DepositTooSmallDetails" /> class.
        /// </summary>
        /// <param name="minimumAmount">The minimum deposit amount, in cents (required).</param>
        /// <param name="type">The type of error (required) (by default the one value the api gives this type, when there is only one).</param>
        /// <param name="message">The textual error message (required).</param>
        public DepositTooSmallDetails(
            long minimumAmount,
            string message,
            string? type = default) : base(
            type: type,
            message: message)
        {
            this._MinimumAmount = minimumAmount;
            this._flagMinimumAmount = true;
        }

        /// <summary>
        /// The minimum deposit amount, in cents
        /// </summary>
        [DataMember(Name = "minimumAmount", IsRequired = true, EmitDefaultValue = true)]
        public long MinimumAmount
        {
            get{ return _MinimumAmount;}
            set
            {
                _MinimumAmount = value;
                _flagMinimumAmount = true;
            }
        }
        private long _MinimumAmount;
        private bool _flagMinimumAmount;

        /// <summary>
        /// Whether MinimumAmount is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when MinimumAmount was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMinimumAmount()
        {
            return _flagMinimumAmount;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class DepositTooSmallDetails {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  MinimumAmount: ").Append(MinimumAmount).Append("\n");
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
            return this.BaseValidate(validationContext);
        }

        /// <summary>
        /// To validate all properties of the instance
        /// </summary>
        /// <param name="validationContext">Validation context</param>
        /// <returns>Validation Result</returns>
        protected new IEnumerable<ValidationResult> BaseValidate(ValidationContext validationContext)
        {
            foreach (var x in base.BaseValidate(validationContext))
            {
                yield return x;
            }
            yield break;
        }
    }

}
