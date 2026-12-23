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
    /// The command of a billing deposit process.
    /// </summary>
    [DataContract(Name = "CreateDepositCommand")]
    public partial class CreateDepositCommand : IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Method
        /// </summary>

        [DataMember(Name = "method", IsRequired = true, EmitDefaultValue = true)]
        public PaymentMethod Method
        {
            get{ return _Method;}
            set
            {
                _Method = value;
                _flagMethod = true;
            }
        }
        private PaymentMethod _Method;
        private bool _flagMethod;

        /// <summary>
        /// Whether Method is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Method was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMethod()
        {
            return _flagMethod;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDepositCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CreateDepositCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDepositCommand" /> class.
        /// </summary>
        /// <param name="customer">customer (required).</param>
        /// <param name="amount">The amount to deposit, in cents (required).</param>
        /// <param name="currency">currency (required).</param>
        /// <param name="method">method (required).</param>
        /// <param name="reference">reference.</param>
        /// <param name="userIp">userIp.</param>
        /// <param name="paymentCurrency">paymentCurrency.</param>
        public CreateDepositCommand(
            string customer,
            long amount,
            string currency,
            PaymentMethod method,
            string? reference = default,
            string? userIp = default,
            string? paymentCurrency = default)
        {
            // to ensure "customer" is required (not null)
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer), "CreateDepositCommand requires customer");
            }
            this._Customer = customer;
            this._flagCustomer = true;
            this._Amount = amount;
            this._flagAmount = true;
            // to ensure "currency" is required (not null)
            if (currency == null)
            {
                throw new ArgumentNullException(nameof(currency), "CreateDepositCommand requires currency");
            }
            this._Currency = currency;
            this._flagCurrency = true;
            this._Method = method;
            this._flagMethod = true;
            this._Reference = reference;
            if (this.Reference != null)
            {
                this._flagReference = true;
            }
            this._UserIp = userIp;
            if (this.UserIp != null)
            {
                this._flagUserIp = true;
            }
            this._PaymentCurrency = paymentCurrency;
            if (this.PaymentCurrency != null)
            {
                this._flagPaymentCurrency = true;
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
        /// The amount to deposit, in cents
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
        /// Gets or Sets Currency
        /// </summary>
        [DataMember(Name = "currency", IsRequired = true, EmitDefaultValue = true)]
        public string Currency
        {
            get{ return _Currency;}
            set
            {
                _Currency = value;
                _flagCurrency = true;
            }
        }
        private string _Currency;
        private bool _flagCurrency;

        /// <summary>
        /// Whether Currency is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Currency was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCurrency()
        {
            return _flagCurrency;
        }
        /// <summary>
        /// Gets or Sets Reference
        /// </summary>
        [DataMember(Name = "reference", EmitDefaultValue = false)]
        public string? Reference
        {
            get{ return _Reference;}
            set
            {
                _Reference = value;
                _flagReference = true;
            }
        }
        private string? _Reference;
        private bool _flagReference;

        /// <summary>
        /// Whether Reference is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Reference was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeReference()
        {
            return _flagReference;
        }
        /// <summary>
        /// Gets or Sets UserIp
        /// </summary>
        [DataMember(Name = "userIp", EmitDefaultValue = false)]
        public string? UserIp
        {
            get{ return _UserIp;}
            set
            {
                _UserIp = value;
                _flagUserIp = true;
            }
        }
        private string? _UserIp;
        private bool _flagUserIp;

        /// <summary>
        /// Whether UserIp is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when UserIp was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeUserIp()
        {
            return _flagUserIp;
        }
        /// <summary>
        /// Gets or Sets PaymentCurrency
        /// </summary>
        [DataMember(Name = "paymentCurrency", EmitDefaultValue = false)]
        public string? PaymentCurrency
        {
            get{ return _PaymentCurrency;}
            set
            {
                _PaymentCurrency = value;
                _flagPaymentCurrency = true;
            }
        }
        private string? _PaymentCurrency;
        private bool _flagPaymentCurrency;

        /// <summary>
        /// Whether PaymentCurrency is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PaymentCurrency was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePaymentCurrency()
        {
            return _flagPaymentCurrency;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreateDepositCommand {\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  Amount: ").Append(Amount).Append("\n");
            sb.Append("  Currency: ").Append(Currency).Append("\n");
            sb.Append("  Method: ").Append(Method).Append("\n");
            sb.Append("  Reference: ").Append(Reference).Append("\n");
            sb.Append("  UserIp: ").Append(UserIp).Append("\n");
            sb.Append("  PaymentCurrency: ").Append(PaymentCurrency).Append("\n");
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

            // Amount (long) maximum
            if (this.Amount > (long)9223372036854775807)
            {
                yield return new ValidationResult("Invalid value for Amount, must be a value less than or equal to 9223372036854775807.", new [] { "Amount" });
            }

            // Amount (long) minimum
            if (this.Amount < (long)1)
            {
                yield return new ValidationResult("Invalid value for Amount, must be a value greater than or equal to 1.", new [] { "Amount" });
            }

            yield break;
        }
    }

}
