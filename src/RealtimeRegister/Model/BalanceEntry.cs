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
    /// The balance of a registry account
    /// </summary>
    [DataContract(Name = "BalanceEntry")]
    public partial class BalanceEntry : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BalanceEntry" /> class.
        /// </summary>
        /// <param name="loginName">The login name of the registry account.</param>
        /// <param name="provider">The provider of the registry account.</param>
        /// <param name="currency">The currency of the balance.</param>
        /// <param name="currentBalance">The current balance, in cents.</param>
        public BalanceEntry(
            string? loginName = default,
            string? provider = default,
            string? currency = default,
            long? currentBalance = default)
        {
            this._LoginName = loginName;
            if (this.LoginName != null)
            {
                this._flagLoginName = true;
            }
            this._Provider = provider;
            if (this.Provider != null)
            {
                this._flagProvider = true;
            }
            this._Currency = currency;
            if (this.Currency != null)
            {
                this._flagCurrency = true;
            }
            if (currentBalance != null)
            {
                this._CurrentBalance = currentBalance.Value;
                this._flagCurrentBalance = true;
            }
        }

        /// <summary>
        /// The login name of the registry account
        /// </summary>
        [DataMember(Name = "loginName", EmitDefaultValue = false)]
        public string? LoginName
        {
            get{ return _LoginName;}
            set
            {
                _LoginName = value;
                _flagLoginName = true;
            }
        }
        private string? _LoginName;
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
        /// The provider of the registry account
        /// </summary>
        [DataMember(Name = "provider", EmitDefaultValue = false)]
        public string? Provider
        {
            get{ return _Provider;}
            set
            {
                _Provider = value;
                _flagProvider = true;
            }
        }
        private string? _Provider;
        private bool _flagProvider;

        /// <summary>
        /// Whether Provider is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Provider was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProvider()
        {
            return _flagProvider;
        }
        /// <summary>
        /// The currency of the balance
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
        /// The current balance, in cents
        /// </summary>
        [DataMember(Name = "currentBalance", EmitDefaultValue = true)]
        public long? CurrentBalance
        {
            get{ return _CurrentBalance;}
            set
            {
                _CurrentBalance = value;
                _flagCurrentBalance = true;
            }
        }
        private long? _CurrentBalance;
        private bool _flagCurrentBalance;

        /// <summary>
        /// Whether CurrentBalance is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when CurrentBalance was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCurrentBalance()
        {
            return _flagCurrentBalance;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class BalanceEntry {\n");
            sb.Append("  LoginName: ").Append(LoginName).Append("\n");
            sb.Append("  Provider: ").Append(Provider).Append("\n");
            sb.Append("  Currency: ").Append(Currency).Append("\n");
            sb.Append("  CurrentBalance: ").Append(CurrentBalance).Append("\n");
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
