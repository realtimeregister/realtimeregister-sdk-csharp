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
    /// The payload of a generic Notification with eventType ChargeCustomerEvent
    /// </summary>
    [DataContract(Name = "ChargeCustomerProcessNotificationPayload")]
    public partial class ChargeCustomerProcessNotificationPayload : NotificationPayload, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChargeCustomerProcessNotificationPayload" /> class.
        /// </summary>
        /// <param name="currency">The currency of the charge.</param>
        /// <param name="billables">The billables charged.</param>
        /// <param name="negativeCurrencies">The currencies of the accounts that have a negative balance after the charge.</param>
        /// <param name="total">The total of the charge, in cents.</param>
        /// <param name="accountNegativeAfterCharge">Whether an account has a negative balance after the charge.</param>
        /// <param name="data">Additional data of the notification, by name.</param>
        public ChargeCustomerProcessNotificationPayload(
            string? currency = default,
            List<QuoteBillable>? billables = default,
            List<string>? negativeCurrencies = default,
            long? total = default,
            bool? accountNegativeAfterCharge = default,
            Dictionary<string, string>? data = default) : base(
            data: data)
        {
            this._Currency = currency;
            if (this.Currency != null)
            {
                this._flagCurrency = true;
            }
            this._Billables = billables;
            if (this.Billables != null)
            {
                this._flagBillables = true;
            }
            this._NegativeCurrencies = negativeCurrencies;
            if (this.NegativeCurrencies != null)
            {
                this._flagNegativeCurrencies = true;
            }
            if (total != null)
            {
                this._Total = total.Value;
                this._flagTotal = true;
            }
            if (accountNegativeAfterCharge != null)
            {
                this._AccountNegativeAfterCharge = accountNegativeAfterCharge.Value;
                this._flagAccountNegativeAfterCharge = true;
            }
        }

        /// <summary>
        /// The currency of the charge
        /// </summary>
        [DataMember(Name = "currency", EmitDefaultValue = false)]
        public string? Currency
        {
            get{ return _Currency;}
            set
            {
                _Currency = value;
                _flagCurrency = true;
            }
        }
        private string? _Currency;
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
        /// The billables charged
        /// </summary>
        [DataMember(Name = "billables", EmitDefaultValue = false)]
        public List<QuoteBillable>? Billables
        {
            get{ return _Billables;}
            set
            {
                _Billables = value;
                _flagBillables = true;
            }
        }
        private List<QuoteBillable>? _Billables;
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
        /// The currencies of the accounts that have a negative balance after the charge
        /// </summary>
        [DataMember(Name = "negativeCurrencies", EmitDefaultValue = false)]
        public List<string>? NegativeCurrencies
        {
            get{ return _NegativeCurrencies;}
            set
            {
                _NegativeCurrencies = value;
                _flagNegativeCurrencies = true;
            }
        }
        private List<string>? _NegativeCurrencies;
        private bool _flagNegativeCurrencies;

        /// <summary>
        /// Whether NegativeCurrencies is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when NegativeCurrencies was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeNegativeCurrencies()
        {
            return _flagNegativeCurrencies;
        }
        /// <summary>
        /// The total of the charge, in cents
        /// </summary>
        [DataMember(Name = "total", EmitDefaultValue = true)]
        public long? Total
        {
            get{ return _Total;}
            set
            {
                _Total = value;
                _flagTotal = true;
            }
        }
        private long? _Total;
        private bool _flagTotal;

        /// <summary>
        /// Whether Total is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Total was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTotal()
        {
            return _flagTotal;
        }
        /// <summary>
        /// Whether an account has a negative balance after the charge
        /// </summary>
        [DataMember(Name = "accountNegativeAfterCharge", EmitDefaultValue = true)]
        public bool? AccountNegativeAfterCharge
        {
            get{ return _AccountNegativeAfterCharge;}
            set
            {
                _AccountNegativeAfterCharge = value;
                _flagAccountNegativeAfterCharge = true;
            }
        }
        private bool? _AccountNegativeAfterCharge;
        private bool _flagAccountNegativeAfterCharge;

        /// <summary>
        /// Whether AccountNegativeAfterCharge is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AccountNegativeAfterCharge was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAccountNegativeAfterCharge()
        {
            return _flagAccountNegativeAfterCharge;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ChargeCustomerProcessNotificationPayload {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  Currency: ").Append(Currency).Append("\n");
            sb.Append("  Billables: ").Append(Billables).Append("\n");
            sb.Append("  NegativeCurrencies: ").Append(NegativeCurrencies).Append("\n");
            sb.Append("  Total: ").Append(Total).Append("\n");
            sb.Append("  AccountNegativeAfterCharge: ").Append(AccountNegativeAfterCharge).Append("\n");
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
        protected IEnumerable<ValidationResult> BaseValidate(ValidationContext validationContext)
        {
            yield break;
        }
    }

}
