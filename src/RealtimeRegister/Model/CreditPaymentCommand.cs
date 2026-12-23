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
    /// The command of a billing credit process.
    /// </summary>
    [DataContract(Name = "CreditPaymentCommand")]
    public partial class CreditPaymentCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreditPaymentCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CreditPaymentCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreditPaymentCommand" /> class.
        /// </summary>
        /// <param name="reason">reason (required).</param>
        /// <param name="chargeback">chargeback.</param>
        /// <param name="amount">The amount to credit, in cents.</param>
        /// <param name="costs">The costs of the credit, in cents.</param>
        /// <param name="allowNegativeBalance">allowNegativeBalance.</param>
        public CreditPaymentCommand(
            string reason,
            bool? chargeback = default,
            long? amount = default,
            long? costs = default,
            bool? allowNegativeBalance = default)
        {
            // to ensure "reason" is required (not null)
            if (reason == null)
            {
                throw new ArgumentNullException(nameof(reason), "CreditPaymentCommand requires reason");
            }
            this._Reason = reason;
            this._flagReason = true;
            if (chargeback != null)
            {
                this._Chargeback = chargeback.Value;
                this._flagChargeback = true;
            }
            if (amount != null)
            {
                this._Amount = amount.Value;
                this._flagAmount = true;
            }
            if (costs != null)
            {
                this._Costs = costs.Value;
                this._flagCosts = true;
            }
            if (allowNegativeBalance != null)
            {
                this._AllowNegativeBalance = allowNegativeBalance.Value;
                this._flagAllowNegativeBalance = true;
            }
        }

        /// <summary>
        /// Gets or Sets Reason
        /// </summary>
        [DataMember(Name = "reason", IsRequired = true, EmitDefaultValue = true)]
        public string Reason
        {
            get{ return _Reason;}
            set
            {
                _Reason = value;
                _flagReason = true;
            }
        }
        private string _Reason;
        private bool _flagReason;

        /// <summary>
        /// Whether Reason is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Reason was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeReason()
        {
            return _flagReason;
        }
        /// <summary>
        /// Gets or Sets Chargeback
        /// </summary>
        [DataMember(Name = "chargeback", EmitDefaultValue = true)]
        public bool? Chargeback
        {
            get{ return _Chargeback;}
            set
            {
                _Chargeback = value;
                _flagChargeback = true;
            }
        }
        private bool? _Chargeback;
        private bool _flagChargeback;

        /// <summary>
        /// Whether Chargeback is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Chargeback was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeChargeback()
        {
            return _flagChargeback;
        }
        /// <summary>
        /// The amount to credit, in cents
        /// </summary>
        [DataMember(Name = "amount", EmitDefaultValue = true)]
        public long? Amount
        {
            get{ return _Amount;}
            set
            {
                _Amount = value;
                _flagAmount = true;
            }
        }
        private long? _Amount;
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
        /// The costs of the credit, in cents
        /// </summary>
        [DataMember(Name = "costs", EmitDefaultValue = true)]
        public long? Costs
        {
            get{ return _Costs;}
            set
            {
                _Costs = value;
                _flagCosts = true;
            }
        }
        private long? _Costs;
        private bool _flagCosts;

        /// <summary>
        /// Whether Costs is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Costs was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCosts()
        {
            return _flagCosts;
        }
        /// <summary>
        /// Gets or Sets AllowNegativeBalance
        /// </summary>
        [DataMember(Name = "allowNegativeBalance", EmitDefaultValue = true)]
        public bool? AllowNegativeBalance
        {
            get{ return _AllowNegativeBalance;}
            set
            {
                _AllowNegativeBalance = value;
                _flagAllowNegativeBalance = true;
            }
        }
        private bool? _AllowNegativeBalance;
        private bool _flagAllowNegativeBalance;

        /// <summary>
        /// Whether AllowNegativeBalance is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AllowNegativeBalance was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAllowNegativeBalance()
        {
            return _flagAllowNegativeBalance;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreditPaymentCommand {\n");
            sb.Append("  Reason: ").Append(Reason).Append("\n");
            sb.Append("  Chargeback: ").Append(Chargeback).Append("\n");
            sb.Append("  Amount: ").Append(Amount).Append("\n");
            sb.Append("  Costs: ").Append(Costs).Append("\n");
            sb.Append("  AllowNegativeBalance: ").Append(AllowNegativeBalance).Append("\n");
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
