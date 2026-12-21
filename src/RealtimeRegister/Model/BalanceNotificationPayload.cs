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
    /// The payload of a generic Notification with eventType ProviderBalanceEvent
    /// </summary>
    [DataContract(Name = "BalanceNotificationPayload")]
    public partial class BalanceNotificationPayload : NotificationPayload, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BalanceNotificationPayload" /> class.
        /// </summary>
        /// <param name="balances">The balance of each registry account.</param>
        /// <param name="data">Additional data of the notification, by name.</param>
        public BalanceNotificationPayload(
            List<BalanceEntry>? balances = default,
            Dictionary<string, string>? data = default) : base(
            data: data)
        {
            this._Balances = balances;
            if (this.Balances != null)
            {
                this._flagBalances = true;
            }
        }

        /// <summary>
        /// The balance of each registry account
        /// </summary>
        [DataMember(Name = "balances", EmitDefaultValue = false)]
        public List<BalanceEntry>? Balances
        {
            get{ return _Balances;}
            set
            {
                _Balances = value;
                _flagBalances = true;
            }
        }
        private List<BalanceEntry>? _Balances;
        private bool _flagBalances;

        /// <summary>
        /// Whether Balances is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Balances was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeBalances()
        {
            return _flagBalances;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class BalanceNotificationPayload {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  Balances: ").Append(Balances).Append("\n");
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
