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
    /// The command of a billing charge process.
    /// </summary>
    [DataContract(Name = "ChargeCustomerCommand")]
    public partial class ChargeCustomerCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChargeCustomerCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ChargeCustomerCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ChargeCustomerCommand" /> class.
        /// </summary>
        /// <param name="customer">customer (required).</param>
        /// <param name="reason">reason (required).</param>
        /// <param name="processId">processId.</param>
        /// <param name="billables">billables (required).</param>
        public ChargeCustomerCommand(
            string customer,
            string reason,
            List<ChargeCustomerCommandBillable> billables,
            long? processId = default)
        {
            // to ensure "customer" is required (not null)
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer), "ChargeCustomerCommand requires customer");
            }
            this._Customer = customer;
            this._flagCustomer = true;
            // to ensure "reason" is required (not null)
            if (reason == null)
            {
                throw new ArgumentNullException(nameof(reason), "ChargeCustomerCommand requires reason");
            }
            this._Reason = reason;
            this._flagReason = true;
            // to ensure "billables" is required (not null)
            if (billables == null)
            {
                throw new ArgumentNullException(nameof(billables), "ChargeCustomerCommand requires billables");
            }
            this._Billables = billables;
            this._flagBillables = true;
            if (processId != null)
            {
                this._ProcessId = processId.Value;
                this._flagProcessId = true;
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
        /// Gets or Sets ProcessId
        /// </summary>
        [DataMember(Name = "processId", EmitDefaultValue = true)]
        public long? ProcessId
        {
            get{ return _ProcessId;}
            set
            {
                _ProcessId = value;
                _flagProcessId = true;
            }
        }
        private long? _ProcessId;
        private bool _flagProcessId;

        /// <summary>
        /// Whether ProcessId is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ProcessId was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProcessId()
        {
            return _flagProcessId;
        }
        /// <summary>
        /// Gets or Sets Billables
        /// </summary>
        [DataMember(Name = "billables", IsRequired = true, EmitDefaultValue = true)]
        public List<ChargeCustomerCommandBillable> Billables
        {
            get{ return _Billables;}
            set
            {
                _Billables = value;
                _flagBillables = true;
            }
        }
        private List<ChargeCustomerCommandBillable> _Billables;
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ChargeCustomerCommand {\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  Reason: ").Append(Reason).Append("\n");
            sb.Append("  ProcessId: ").Append(ProcessId).Append("\n");
            sb.Append("  Billables: ").Append(Billables).Append("\n");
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

            yield break;
        }
    }

}
