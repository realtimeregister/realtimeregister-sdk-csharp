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
    /// <para>A financial transaction</para><para>The shape a <c>fields</c> selection answers with: FinancialTransaction with every property optional. Only the guarantee differs - the properties, their types and their documentation are the same. Ask without <c>fields</c> to get a full FinancialTransaction and its guarantees back.</para>
    /// </summary>
    [DataContract(Name = "SparseFinancialTransaction")]
    public partial class SparseFinancialTransaction : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SparseFinancialTransaction" /> class.
        /// </summary>
        /// <param name="id">The transaction ID.</param>
        /// <param name="date">The date the transaction was executed.</param>
        /// <param name="amount">The value of the transaction, in cents.</param>
        /// <param name="processId">The process ID.</param>
        /// <param name="currency">The currency of the transaction.</param>
        /// <param name="customer">The customer the transaction belongs to.</param>
        /// <param name="processAction">The action performed on the entity this process relates to (e.g. "create", "update", ...), left out when the process is not known, as for top-ups.</param>
        /// <param name="processType">The type of entity this process relates to (e.g. "domain", "contact", ...), left out when the process is not known, as for top-ups.</param>
        /// <param name="processIdentifier">The identifier of entity this process relates to (e.g. the domain name or contact handle), left out when the process is not known, as for top-ups.</param>
        /// <param name="billables">The products billed in this transaction.</param>
        /// <param name="chargesPerAccount">Account charges made for this transaction, map of currency and amount in cents.</param>
        public SparseFinancialTransaction(
            long? id = default,
            DateTime? date = default,
            long? amount = default,
            long? processId = default,
            string? currency = default,
            string? customer = default,
            string? processAction = default,
            string? processType = default,
            string? processIdentifier = default,
            List<TransactionBillable>? billables = default,
            Dictionary<string, long>? chargesPerAccount = default)
        {
            if (id != null)
            {
                this._Id = id.Value;
                this._flagId = true;
            }
            if (date != null)
            {
                this._Date = date.Value;
                this._flagDate = true;
            }
            if (amount != null)
            {
                this._Amount = amount.Value;
                this._flagAmount = true;
            }
            if (processId != null)
            {
                this._ProcessId = processId.Value;
                this._flagProcessId = true;
            }
            this._Currency = currency;
            if (this.Currency != null)
            {
                this._flagCurrency = true;
            }
            this._Customer = customer;
            if (this.Customer != null)
            {
                this._flagCustomer = true;
            }
            this._ProcessAction = processAction;
            if (this.ProcessAction != null)
            {
                this._flagProcessAction = true;
            }
            this._ProcessType = processType;
            if (this.ProcessType != null)
            {
                this._flagProcessType = true;
            }
            this._ProcessIdentifier = processIdentifier;
            if (this.ProcessIdentifier != null)
            {
                this._flagProcessIdentifier = true;
            }
            this._Billables = billables;
            if (this.Billables != null)
            {
                this._flagBillables = true;
            }
            this._ChargesPerAccount = chargesPerAccount;
            if (this.ChargesPerAccount != null)
            {
                this._flagChargesPerAccount = true;
            }
        }

        /// <summary>
        /// The transaction ID
        /// </summary>
        [DataMember(Name = "id", EmitDefaultValue = true)]
        public long? Id
        {
            get{ return _Id;}
            set
            {
                _Id = value;
                _flagId = true;
            }
        }
        private long? _Id;
        private bool _flagId;

        /// <summary>
        /// Whether Id is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Id was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeId()
        {
            return _flagId;
        }
        /// <summary>
        /// The date the transaction was executed
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "date", EmitDefaultValue = true)]
        public DateTime? Date
        {
            get{ return _Date;}
            set
            {
                _Date = value;
                _flagDate = true;
            }
        }
        private DateTime? _Date;
        private bool _flagDate;

        /// <summary>
        /// Whether Date is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Date was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDate()
        {
            return _flagDate;
        }
        /// <summary>
        /// The value of the transaction, in cents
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
        /// The process ID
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
        /// The currency of the transaction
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
        /// The customer the transaction belongs to
        /// </summary>
        [DataMember(Name = "customer", EmitDefaultValue = false)]
        public string? Customer
        {
            get{ return _Customer;}
            set
            {
                _Customer = value;
                _flagCustomer = true;
            }
        }
        private string? _Customer;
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
        /// The action performed on the entity this process relates to (e.g. "create", "update", ...), left out when the process is not known, as for top-ups
        /// </summary>
        [DataMember(Name = "processAction", EmitDefaultValue = false)]
        public string? ProcessAction
        {
            get{ return _ProcessAction;}
            set
            {
                _ProcessAction = value;
                _flagProcessAction = true;
            }
        }
        private string? _ProcessAction;
        private bool _flagProcessAction;

        /// <summary>
        /// Whether ProcessAction is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ProcessAction was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProcessAction()
        {
            return _flagProcessAction;
        }
        /// <summary>
        /// The type of entity this process relates to (e.g. "domain", "contact", ...), left out when the process is not known, as for top-ups
        /// </summary>
        [DataMember(Name = "processType", EmitDefaultValue = false)]
        public string? ProcessType
        {
            get{ return _ProcessType;}
            set
            {
                _ProcessType = value;
                _flagProcessType = true;
            }
        }
        private string? _ProcessType;
        private bool _flagProcessType;

        /// <summary>
        /// Whether ProcessType is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ProcessType was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProcessType()
        {
            return _flagProcessType;
        }
        /// <summary>
        /// The identifier of entity this process relates to (e.g. the domain name or contact handle), left out when the process is not known, as for top-ups
        /// </summary>
        [DataMember(Name = "processIdentifier", EmitDefaultValue = false)]
        public string? ProcessIdentifier
        {
            get{ return _ProcessIdentifier;}
            set
            {
                _ProcessIdentifier = value;
                _flagProcessIdentifier = true;
            }
        }
        private string? _ProcessIdentifier;
        private bool _flagProcessIdentifier;

        /// <summary>
        /// Whether ProcessIdentifier is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ProcessIdentifier was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProcessIdentifier()
        {
            return _flagProcessIdentifier;
        }
        /// <summary>
        /// The products billed in this transaction
        /// </summary>
        [DataMember(Name = "billables", EmitDefaultValue = false)]
        public List<TransactionBillable>? Billables
        {
            get{ return _Billables;}
            set
            {
                _Billables = value;
                _flagBillables = true;
            }
        }
        private List<TransactionBillable>? _Billables;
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
        /// Account charges made for this transaction, map of currency and amount in cents
        /// </summary>
        [DataMember(Name = "chargesPerAccount", EmitDefaultValue = false)]
        public Dictionary<string, long>? ChargesPerAccount
        {
            get{ return _ChargesPerAccount;}
            set
            {
                _ChargesPerAccount = value;
                _flagChargesPerAccount = true;
            }
        }
        private Dictionary<string, long>? _ChargesPerAccount;
        private bool _flagChargesPerAccount;

        /// <summary>
        /// Whether ChargesPerAccount is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ChargesPerAccount was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeChargesPerAccount()
        {
            return _flagChargesPerAccount;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SparseFinancialTransaction {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Date: ").Append(Date).Append("\n");
            sb.Append("  Amount: ").Append(Amount).Append("\n");
            sb.Append("  ProcessId: ").Append(ProcessId).Append("\n");
            sb.Append("  Currency: ").Append(Currency).Append("\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  ProcessAction: ").Append(ProcessAction).Append("\n");
            sb.Append("  ProcessType: ").Append(ProcessType).Append("\n");
            sb.Append("  ProcessIdentifier: ").Append(ProcessIdentifier).Append("\n");
            sb.Append("  Billables: ").Append(Billables).Append("\n");
            sb.Append("  ChargesPerAccount: ").Append(ChargesPerAccount).Append("\n");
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
