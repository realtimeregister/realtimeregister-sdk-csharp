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
    /// The payload of a generic Notification with eventType RefundBillableEvent
    /// </summary>
    [DataContract(Name = "RefundProcessesNotificationPayload")]
    public partial class RefundProcessesNotificationPayload : NotificationPayload, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RefundProcessesNotificationPayload" /> class.
        /// </summary>
        /// <param name="refundedAmounts">The refunded amount, in cents, by process ID.</param>
        /// <param name="amount">The amount requested to refund, in cents.</param>
        /// <param name="data">Additional data of the notification, by name.</param>
        public RefundProcessesNotificationPayload(
            Dictionary<string, long>? refundedAmounts = default,
            long? amount = default,
            Dictionary<string, string>? data = default) : base(
            data: data)
        {
            this._RefundedAmounts = refundedAmounts;
            if (this.RefundedAmounts != null)
            {
                this._flagRefundedAmounts = true;
            }
            if (amount != null)
            {
                this._Amount = amount.Value;
                this._flagAmount = true;
            }
        }

        /// <summary>
        /// The refunded amount, in cents, by process ID
        /// </summary>
        [DataMember(Name = "refundedAmounts", EmitDefaultValue = false)]
        public Dictionary<string, long>? RefundedAmounts
        {
            get{ return _RefundedAmounts;}
            set
            {
                _RefundedAmounts = value;
                _flagRefundedAmounts = true;
            }
        }
        private Dictionary<string, long>? _RefundedAmounts;
        private bool _flagRefundedAmounts;

        /// <summary>
        /// Whether RefundedAmounts is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RefundedAmounts was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRefundedAmounts()
        {
            return _flagRefundedAmounts;
        }
        /// <summary>
        /// The amount requested to refund, in cents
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RefundProcessesNotificationPayload {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  RefundedAmounts: ").Append(RefundedAmounts).Append("\n");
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
