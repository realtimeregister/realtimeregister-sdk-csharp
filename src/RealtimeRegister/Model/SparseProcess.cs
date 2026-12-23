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
using JsonSubTypes;
using System.ComponentModel.DataAnnotations;
using FileParameter = RealtimeRegister.Client.FileParameter;
using OpenAPIDateConverter = RealtimeRegister.Client.OpenAPIDateConverter;

namespace RealtimeRegister.Model
{
    /// <summary>
    /// <para>A process</para><para>The shape a <c>fields</c> selection answers with: Process with every property optional. Only the guarantee differs - the properties, their types and their documentation are the same. Ask without <c>fields</c> to get a full Process and its guarantees back.</para>
    /// </summary>
    [DataContract(Name = "SparseProcess")]
    public partial class SparseProcess : IValidatableObject
    {

        /// <summary>
        /// Status of the process
        /// </summary>

        [DataMember(Name = "status", EmitDefaultValue = true)]
        public ProcessStatus? Status
        {
            get{ return _Status;}
            set
            {
                _Status = value;
                _flagStatus = true;
            }
        }
        private ProcessStatus? _Status;
        private bool _flagStatus;

        /// <summary>
        /// Whether Status is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Status was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeStatus()
        {
            return _flagStatus;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="SparseProcess" /> class.
        /// </summary>
        /// <param name="reservation">Account reservation made for this process, map of currency and amount in cents.</param>
        /// <param name="transaction">Account transaction made for this process, map of currency and amount in cents.</param>
        /// <param name="refund">Account refund made for this process, map of currency and amount in cents.</param>
        /// <param name="command">The content of the command used to start the process, its shape depends on the commandType.</param>
        /// <param name="id">The process ID.</param>
        /// <param name="user">The user that initiated the process, formatted as <c>{customerHandle}/{loginName}</c>.</param>
        /// <param name="customer">The customer the process belongs to.</param>
        /// <param name="status">Status of the process.</param>
        /// <param name="createdDate">The date the process was created.</param>
        /// <param name="updatedDate">The date the process was last updated.</param>
        /// <param name="startedDate">The date the process was started.</param>
        /// <param name="type">The type of entity this process relates to, one of: <c>acme</c>, <c>billing</c>, <c>brand</c>, <c>brandTemplate</c>, <c>certificate</c>, <c>contact</c>, <c>contract</c>, <c>customer</c>, <c>dnstemplate</c>, <c>domain</c>, <c>host</c>, <c>notificationRule</c>, <c>notificationSchedule</c>, <c>process</c>, <c>registry-contact</c>, <c>role</c>, <c>sitelockAccount</c>, <c>sitelockSite</c>, <c>user</c>, <c>userrole</c>, <c>zone</c>.</param>
        /// <param name="identifier">The identifier of entity this process relates to (e.g. the domain name or contact handle).</param>
        /// <param name="action">The action performed on the entity this process relates to, one of: <c>activate</c>, <c>addwebauthn</c>, <c>autoDelete</c>, <c>autoRenew</c>, <c>autoUpdate</c>, <c>bulkPushTransfer</c>, <c>charge</c>, <c>create</c>, <c>createapikey</c>, <c>createhmackey</c>, <c>createrecoverykeys</c>, <c>credit</c>, <c>deactivate</c>, <c>deactivatemfa</c>, <c>deactivatetotp</c>, <c>delete</c>, <c>deleteapikey</c>, <c>deletewebauthn</c>, <c>deposit</c>, <c>import</c>, <c>incomingInternalTransfer</c>, <c>incomingTransfer</c>, <c>keyRollover</c>, <c>minimumDepositAmount</c>, <c>negativeBalance</c>, <c>negativeBalanceReached</c>, <c>outgoingInternalTransfer</c>, <c>outgoingTransfer</c>, <c>pushTransfer</c>, <c>refund</c>, <c>reissue</c>, <c>renew</c>, <c>request</c>, <c>resetPassword</c>, <c>restore</c>, <c>revoke</c>, <c>setuptotp</c>, <c>sign</c>, <c>split</c>, <c>sync</c>, <c>update</c>, <c>validate</c>, <c>watermarks</c>.</param>
        /// <param name="resumeTypes">The possible resume types for the process.</param>
        /// <param name="billables">The products billed in this process.</param>
        /// <param name="error">The content of the error returned by the process.</param>
        /// <param name="statusDetail">Status detail of the process, a more detailed explanation why a process is in current status.</param>
        /// <param name="commandType">The type of the command used to start the process, which determines the shape of the command.</param>
        public SparseProcess(
            Dictionary<string, long>? reservation = default,
            Dictionary<string, long>? transaction = default,
            Dictionary<string, long>? refund = default,
            Object? command = default,
            long? id = default,
            string? user = default,
            string? customer = default,
            ProcessStatus? status = default,
            DateTime? createdDate = default,
            DateTime? updatedDate = default,
            DateTime? startedDate = default,
            string? type = default,
            string? identifier = default,
            string? action = default,
            List<ResumeType>? resumeTypes = default,
            List<ProcessBillable>? billables = default,
            SrsError? error = default,
            string? statusDetail = default,
            string? commandType = default)
        {
            this._Reservation = reservation;
            if (this.Reservation != null)
            {
                this._flagReservation = true;
            }
            this._Transaction = transaction;
            if (this.Transaction != null)
            {
                this._flagTransaction = true;
            }
            this._Refund = refund;
            if (this.Refund != null)
            {
                this._flagRefund = true;
            }
            this._Command = command;
            if (this.Command != null)
            {
                this._flagCommand = true;
            }
            if (id != null)
            {
                this._Id = id.Value;
                this._flagId = true;
            }
            this._User = user;
            if (this.User != null)
            {
                this._flagUser = true;
            }
            this._Customer = customer;
            if (this.Customer != null)
            {
                this._flagCustomer = true;
            }
            if (status != null)
            {
                this._Status = status.Value;
                this._flagStatus = true;
            }
            if (createdDate != null)
            {
                this._CreatedDate = createdDate.Value;
                this._flagCreatedDate = true;
            }
            if (updatedDate != null)
            {
                this._UpdatedDate = updatedDate.Value;
                this._flagUpdatedDate = true;
            }
            if (startedDate != null)
            {
                this._StartedDate = startedDate.Value;
                this._flagStartedDate = true;
            }
            this._Type = type;
            if (this.Type != null)
            {
                this._flagType = true;
            }
            this._Identifier = identifier;
            if (this.Identifier != null)
            {
                this._flagIdentifier = true;
            }
            this._Action = action;
            if (this.Action != null)
            {
                this._flagAction = true;
            }
            this._ResumeTypes = resumeTypes;
            if (this.ResumeTypes != null)
            {
                this._flagResumeTypes = true;
            }
            this._Billables = billables;
            if (this.Billables != null)
            {
                this._flagBillables = true;
            }
            this._Error = error;
            if (this.Error != null)
            {
                this._flagError = true;
            }
            this._StatusDetail = statusDetail;
            if (this.StatusDetail != null)
            {
                this._flagStatusDetail = true;
            }
            this._CommandType = commandType;
            if (this.CommandType != null)
            {
                this._flagCommandType = true;
            }
        }

        /// <summary>
        /// Account reservation made for this process, map of currency and amount in cents
        /// </summary>
        [DataMember(Name = "reservation", EmitDefaultValue = false)]
        public Dictionary<string, long>? Reservation
        {
            get{ return _Reservation;}
            set
            {
                _Reservation = value;
                _flagReservation = true;
            }
        }
        private Dictionary<string, long>? _Reservation;
        private bool _flagReservation;

        /// <summary>
        /// Whether Reservation is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Reservation was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeReservation()
        {
            return _flagReservation;
        }
        /// <summary>
        /// Account transaction made for this process, map of currency and amount in cents
        /// </summary>
        [DataMember(Name = "transaction", EmitDefaultValue = false)]
        public Dictionary<string, long>? Transaction
        {
            get{ return _Transaction;}
            set
            {
                _Transaction = value;
                _flagTransaction = true;
            }
        }
        private Dictionary<string, long>? _Transaction;
        private bool _flagTransaction;

        /// <summary>
        /// Whether Transaction is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Transaction was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTransaction()
        {
            return _flagTransaction;
        }
        /// <summary>
        /// Account refund made for this process, map of currency and amount in cents
        /// </summary>
        [DataMember(Name = "refund", EmitDefaultValue = false)]
        public Dictionary<string, long>? Refund
        {
            get{ return _Refund;}
            set
            {
                _Refund = value;
                _flagRefund = true;
            }
        }
        private Dictionary<string, long>? _Refund;
        private bool _flagRefund;

        /// <summary>
        /// Whether Refund is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Refund was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRefund()
        {
            return _flagRefund;
        }
        /// <summary>
        /// The content of the command used to start the process, its shape depends on the commandType
        /// </summary>
        [DataMember(Name = "command", EmitDefaultValue = false)]
        public Object? Command
        {
            get{ return _Command;}
            set
            {
                _Command = value;
                _flagCommand = true;
            }
        }
        private Object? _Command;
        private bool _flagCommand;

        /// <summary>
        /// Whether Command is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Command was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCommand()
        {
            return _flagCommand;
        }
        /// <summary>
        /// The process ID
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
        /// The user that initiated the process, formatted as <c>{customerHandle}/{loginName}</c>
        /// </summary>
        [DataMember(Name = "user", EmitDefaultValue = false)]
        public string? User
        {
            get{ return _User;}
            set
            {
                _User = value;
                _flagUser = true;
            }
        }
        private string? _User;
        private bool _flagUser;

        /// <summary>
        /// Whether User is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when User was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeUser()
        {
            return _flagUser;
        }
        /// <summary>
        /// The customer the process belongs to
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
        /// The date the process was created
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "createdDate", EmitDefaultValue = true)]
        public DateTime? CreatedDate
        {
            get{ return _CreatedDate;}
            set
            {
                _CreatedDate = value;
                _flagCreatedDate = true;
            }
        }
        private DateTime? _CreatedDate;
        private bool _flagCreatedDate;

        /// <summary>
        /// Whether CreatedDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when CreatedDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCreatedDate()
        {
            return _flagCreatedDate;
        }
        /// <summary>
        /// The date the process was last updated
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "updatedDate", EmitDefaultValue = true)]
        public DateTime? UpdatedDate
        {
            get{ return _UpdatedDate;}
            set
            {
                _UpdatedDate = value;
                _flagUpdatedDate = true;
            }
        }
        private DateTime? _UpdatedDate;
        private bool _flagUpdatedDate;

        /// <summary>
        /// Whether UpdatedDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when UpdatedDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeUpdatedDate()
        {
            return _flagUpdatedDate;
        }
        /// <summary>
        /// The date the process was started
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "startedDate", EmitDefaultValue = true)]
        public DateTime? StartedDate
        {
            get{ return _StartedDate;}
            set
            {
                _StartedDate = value;
                _flagStartedDate = true;
            }
        }
        private DateTime? _StartedDate;
        private bool _flagStartedDate;

        /// <summary>
        /// Whether StartedDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when StartedDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeStartedDate()
        {
            return _flagStartedDate;
        }
        /// <summary>
        /// The type of entity this process relates to, one of: <c>acme</c>, <c>billing</c>, <c>brand</c>, <c>brandTemplate</c>, <c>certificate</c>, <c>contact</c>, <c>contract</c>, <c>customer</c>, <c>dnstemplate</c>, <c>domain</c>, <c>host</c>, <c>notificationRule</c>, <c>notificationSchedule</c>, <c>process</c>, <c>registry-contact</c>, <c>role</c>, <c>sitelockAccount</c>, <c>sitelockSite</c>, <c>user</c>, <c>userrole</c>, <c>zone</c>
        /// </summary>
        [DataMember(Name = "type", EmitDefaultValue = false)]
        public string? Type
        {
            get{ return _Type;}
            set
            {
                _Type = value;
                _flagType = true;
            }
        }
        private string? _Type;
        private bool _flagType;

        /// <summary>
        /// Whether Type is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Type was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeType()
        {
            return _flagType;
        }
        /// <summary>
        /// The identifier of entity this process relates to (e.g. the domain name or contact handle)
        /// </summary>
        [DataMember(Name = "identifier", EmitDefaultValue = false)]
        public string? Identifier
        {
            get{ return _Identifier;}
            set
            {
                _Identifier = value;
                _flagIdentifier = true;
            }
        }
        private string? _Identifier;
        private bool _flagIdentifier;

        /// <summary>
        /// Whether Identifier is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Identifier was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeIdentifier()
        {
            return _flagIdentifier;
        }
        /// <summary>
        /// The action performed on the entity this process relates to, one of: <c>activate</c>, <c>addwebauthn</c>, <c>autoDelete</c>, <c>autoRenew</c>, <c>autoUpdate</c>, <c>bulkPushTransfer</c>, <c>charge</c>, <c>create</c>, <c>createapikey</c>, <c>createhmackey</c>, <c>createrecoverykeys</c>, <c>credit</c>, <c>deactivate</c>, <c>deactivatemfa</c>, <c>deactivatetotp</c>, <c>delete</c>, <c>deleteapikey</c>, <c>deletewebauthn</c>, <c>deposit</c>, <c>import</c>, <c>incomingInternalTransfer</c>, <c>incomingTransfer</c>, <c>keyRollover</c>, <c>minimumDepositAmount</c>, <c>negativeBalance</c>, <c>negativeBalanceReached</c>, <c>outgoingInternalTransfer</c>, <c>outgoingTransfer</c>, <c>pushTransfer</c>, <c>refund</c>, <c>reissue</c>, <c>renew</c>, <c>request</c>, <c>resetPassword</c>, <c>restore</c>, <c>revoke</c>, <c>setuptotp</c>, <c>sign</c>, <c>split</c>, <c>sync</c>, <c>update</c>, <c>validate</c>, <c>watermarks</c>
        /// </summary>
        [DataMember(Name = "action", EmitDefaultValue = false)]
        public string? Action
        {
            get{ return _Action;}
            set
            {
                _Action = value;
                _flagAction = true;
            }
        }
        private string? _Action;
        private bool _flagAction;

        /// <summary>
        /// Whether Action is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Action was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAction()
        {
            return _flagAction;
        }
        /// <summary>
        /// The possible resume types for the process
        /// </summary>
        [DataMember(Name = "resumeTypes", EmitDefaultValue = false)]
        public List<ResumeType>? ResumeTypes
        {
            get{ return _ResumeTypes;}
            set
            {
                _ResumeTypes = value;
                _flagResumeTypes = true;
            }
        }
        private List<ResumeType>? _ResumeTypes;
        private bool _flagResumeTypes;

        /// <summary>
        /// Whether ResumeTypes is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ResumeTypes was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeResumeTypes()
        {
            return _flagResumeTypes;
        }
        /// <summary>
        /// The products billed in this process
        /// </summary>
        [DataMember(Name = "billables", EmitDefaultValue = false)]
        public List<ProcessBillable>? Billables
        {
            get{ return _Billables;}
            set
            {
                _Billables = value;
                _flagBillables = true;
            }
        }
        private List<ProcessBillable>? _Billables;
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
        /// The content of the error returned by the process
        /// </summary>
        [DataMember(Name = "error", EmitDefaultValue = false)]
        public SrsError? Error
        {
            get{ return _Error;}
            set
            {
                _Error = value;
                _flagError = true;
            }
        }
        private SrsError? _Error;
        private bool _flagError;

        /// <summary>
        /// Whether Error is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Error was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeError()
        {
            return _flagError;
        }
        /// <summary>
        /// Status detail of the process, a more detailed explanation why a process is in current status
        /// </summary>
        [DataMember(Name = "statusDetail", EmitDefaultValue = false)]
        public string? StatusDetail
        {
            get{ return _StatusDetail;}
            set
            {
                _StatusDetail = value;
                _flagStatusDetail = true;
            }
        }
        private string? _StatusDetail;
        private bool _flagStatusDetail;

        /// <summary>
        /// Whether StatusDetail is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when StatusDetail was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeStatusDetail()
        {
            return _flagStatusDetail;
        }
        /// <summary>
        /// The type of the command used to start the process, which determines the shape of the command
        /// </summary>
        [DataMember(Name = "commandType", EmitDefaultValue = false)]
        public string? CommandType
        {
            get{ return _CommandType;}
            set
            {
                _CommandType = value;
                _flagCommandType = true;
            }
        }
        private string? _CommandType;
        private bool _flagCommandType;

        /// <summary>
        /// Whether CommandType is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when CommandType was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCommandType()
        {
            return _flagCommandType;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SparseProcess {\n");
            sb.Append("  Reservation: ").Append(Reservation).Append("\n");
            sb.Append("  Transaction: ").Append(Transaction).Append("\n");
            sb.Append("  Refund: ").Append(Refund).Append("\n");
            sb.Append("  Command: ").Append(Command).Append("\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  User: ").Append(User).Append("\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  CreatedDate: ").Append(CreatedDate).Append("\n");
            sb.Append("  UpdatedDate: ").Append(UpdatedDate).Append("\n");
            sb.Append("  StartedDate: ").Append(StartedDate).Append("\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Identifier: ").Append(Identifier).Append("\n");
            sb.Append("  Action: ").Append(Action).Append("\n");
            sb.Append("  ResumeTypes: ").Append(ResumeTypes).Append("\n");
            sb.Append("  Billables: ").Append(Billables).Append("\n");
            sb.Append("  Error: ").Append(Error).Append("\n");
            sb.Append("  StatusDetail: ").Append(StatusDetail).Append("\n");
            sb.Append("  CommandType: ").Append(CommandType).Append("\n");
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
