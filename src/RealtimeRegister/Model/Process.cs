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
    /// A process
    /// </summary>
    [DataContract(Name = "Process")]
    [JsonConverter(typeof(JsonSubtypes), "CommandType")]
    [JsonSubtypes.KnownSubType(typeof(ActivateCustomerProcess), "ActivateCustomerCommand")]
    [JsonSubtypes.KnownSubType(typeof(ActivateUserProcess), "ActivateUserCommand")]
    [JsonSubtypes.KnownSubType(typeof(AddContactRegistryPropertiesProcess), "AddContactRegistryPropertiesCommand")]
    [JsonSubtypes.KnownSubType(typeof(AddWebAuthnProcess), "AddWebAuthnCommand")]
    [JsonSubtypes.KnownSubType(typeof(AllotMarketingCreditProcess), "AllotMarketingCreditCommand")]
    [JsonSubtypes.KnownSubType(typeof(AutoDeleteDomainProcess), "AutoDeleteDomainCommand")]
    [JsonSubtypes.KnownSubType(typeof(AutoRenewDomainProcess), "AutoRenewDomainCommand")]
    [JsonSubtypes.KnownSubType(typeof(AutoUpdateDomainProcess), "AutoUpdateDomainCommand")]
    [JsonSubtypes.KnownSubType(typeof(BulkPushTransferProcess), "BulkPushTransferCommand")]
    [JsonSubtypes.KnownSubType(typeof(ChargeCustomerProcess), "ChargeCustomerCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreateACMESubscriptionProcess), "CreateACMESubscriptionCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreateApiKeyProcess), "CreateApiKeyCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreateBrandProcess), "CreateBrandCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreateContactProcess), "CreateContactCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreateCustomerProcess), "CreateCustomerCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreateDepositProcess), "CreateDepositCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreateDomainProcess), "CreateDomainCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreateHmacKeyProcess), "CreateHmacKeyCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreateHostProcess), "CreateHostCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreateNotificationRuleProcess), "CreateNotificationRuleCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreateNotificationScheduleProcess), "CreateNotificationScheduleCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreateRecoveryKeysProcess), "CreateRecoveryKeysCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreateSiteLockAccountProcess), "CreateSiteLockAccountCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreateSiteLockSiteProcess), "CreateSiteLockSiteCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreateTemplateProcess), "CreateTemplateCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreateUserProcess), "CreateUserCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreateUserRoleProcess), "CreateUserRoleCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreateZoneProcess), "CreateZoneCommand")]
    [JsonSubtypes.KnownSubType(typeof(CreditPaymentProcess), "CreditPaymentCommand")]
    [JsonSubtypes.KnownSubType(typeof(DeactivateCustomerProcess), "DeactivateCustomerCommand")]
    [JsonSubtypes.KnownSubType(typeof(DeactivateMFAProcess), "DeactivateMFACommand")]
    [JsonSubtypes.KnownSubType(typeof(DeactivateTOTPProcess), "DeactivateTOTPCommand")]
    [JsonSubtypes.KnownSubType(typeof(DeactivateUserProcess), "DeactivateUserCommand")]
    [JsonSubtypes.KnownSubType(typeof(DeleteACMESubscriptionProcess), "DeleteACMESubscriptionCommand")]
    [JsonSubtypes.KnownSubType(typeof(DeleteApiKeyProcess), "DeleteApiKeyCommand")]
    [JsonSubtypes.KnownSubType(typeof(DeleteBrandProcess), "DeleteBrandCommand")]
    [JsonSubtypes.KnownSubType(typeof(DeleteContactProcess), "DeleteContactCommand")]
    [JsonSubtypes.KnownSubType(typeof(DeleteContactRegistryAccountProcess), "DeleteContactRegistryAccountCommand")]
    [JsonSubtypes.KnownSubType(typeof(DeleteDomainProcess), "DeleteDomainCommand")]
    [JsonSubtypes.KnownSubType(typeof(DeleteHostProcess), "DeleteHostCommand")]
    [JsonSubtypes.KnownSubType(typeof(DeleteNotificationRuleProcess), "DeleteNotificationRuleCommand")]
    [JsonSubtypes.KnownSubType(typeof(DeleteNotificationScheduleProcess), "DeleteNotificationScheduleCommand")]
    [JsonSubtypes.KnownSubType(typeof(DeleteSiteLockAccountProcess), "DeleteSiteLockAccountCommand")]
    [JsonSubtypes.KnownSubType(typeof(DeleteSiteLockSiteProcess), "DeleteSiteLockSiteCommand")]
    [JsonSubtypes.KnownSubType(typeof(DeleteTemplateProcess), "DeleteTemplateCommand")]
    [JsonSubtypes.KnownSubType(typeof(DeleteUserRoleProcess), "DeleteUserRoleCommand")]
    [JsonSubtypes.KnownSubType(typeof(DeleteWebAuthnProcess), "DeleteWebAuthnCommand")]
    [JsonSubtypes.KnownSubType(typeof(DeleteZoneProcess), "DeleteZoneCommand")]
    [JsonSubtypes.KnownSubType(typeof(ImportCertificateProcess), "ImportCertificateCommand")]
    [JsonSubtypes.KnownSubType(typeof(IncomingTransferDomainProcess), "IncomingTransferDomainCommand")]
    [JsonSubtypes.KnownSubType(typeof(InternalOutgoingTransferDomainProcess), "InternalOutgoingTransferDomainCommand")]
    [JsonSubtypes.KnownSubType(typeof(InternalTransferDomainProcess), "InternalTransferDomainCommand")]
    [JsonSubtypes.KnownSubType(typeof(KeyRolloverZoneProcess), "KeyRolloverZoneCommand")]
    [JsonSubtypes.KnownSubType(typeof(NegativeBalanceReachedProcess), "NegativeBalanceReachedCommand")]
    [JsonSubtypes.KnownSubType(typeof(OutgoingTransferDomainProcess), "OutgoingTransferDomainCommand")]
    [JsonSubtypes.KnownSubType(typeof(PushTransferDomainProcess), "PushTransferDomainCommand")]
    [JsonSubtypes.KnownSubType(typeof(ReissueCertificateProcess), "ReissueCertificateCommand")]
    [JsonSubtypes.KnownSubType(typeof(RenewACMESubscriptionProcess), "RenewACMESubscriptionCommand")]
    [JsonSubtypes.KnownSubType(typeof(RenewCertificateProcess), "RenewCertificateCommand")]
    [JsonSubtypes.KnownSubType(typeof(RenewDomainProcess), "RenewDomainCommand")]
    [JsonSubtypes.KnownSubType(typeof(RenewSiteLockSiteProcess), "RenewSiteLockSiteCommand")]
    [JsonSubtypes.KnownSubType(typeof(RequestCertificateProcess), "RequestCertificateCommand")]
    [JsonSubtypes.KnownSubType(typeof(ResetSiteLockAccountPasswordProcess), "ResetSiteLockAccountPasswordCommand")]
    [JsonSubtypes.KnownSubType(typeof(ResetUserPasswordProcess), "ResetUserPasswordCommand")]
    [JsonSubtypes.KnownSubType(typeof(RestoreDomainProcess), "RestoreDomainCommand")]
    [JsonSubtypes.KnownSubType(typeof(RevokeCertificateProcess), "RevokeCertificateCommand")]
    [JsonSubtypes.KnownSubType(typeof(RevokeCustomerProcess), "RevokeCustomerCommand")]
    [JsonSubtypes.KnownSubType(typeof(SetCustomerMinimumDepositAmountProcess), "SetCustomerMinimumDepositAmountCommand")]
    [JsonSubtypes.KnownSubType(typeof(SetCustomerWatermarksProcess), "SetCustomerWatermarksCommand")]
    [JsonSubtypes.KnownSubType(typeof(SetNegativeBalanceProcess), "SetNegativeBalanceCommand")]
    [JsonSubtypes.KnownSubType(typeof(SetupTOTPProcess), "SetupTOTPCommand")]
    [JsonSubtypes.KnownSubType(typeof(SignCustomerContractProcess), "SignCustomerContractCommand")]
    [JsonSubtypes.KnownSubType(typeof(SplitContactProcess), "SplitContactCommand")]
    [JsonSubtypes.KnownSubType(typeof(SyncContactProcess), "SyncContactCommand")]
    [JsonSubtypes.KnownSubType(typeof(SyncDomainProcess), "SyncDomainCommand")]
    [JsonSubtypes.KnownSubType(typeof(SyncHostProcess), "SyncHostCommand")]
    [JsonSubtypes.KnownSubType(typeof(UpdateACMESubscriptionProcess), "UpdateACMESubscriptionCommand")]
    [JsonSubtypes.KnownSubType(typeof(UpdateBrandProcess), "UpdateBrandCommand")]
    [JsonSubtypes.KnownSubType(typeof(UpdateBrandTemplateProcess), "UpdateBrandTemplateCommand")]
    [JsonSubtypes.KnownSubType(typeof(UpdateContactProcess), "UpdateContactCommand")]
    [JsonSubtypes.KnownSubType(typeof(UpdateContactRegistryPropertiesProcess), "UpdateContactRegistryPropertiesCommand")]
    [JsonSubtypes.KnownSubType(typeof(UpdateCustomerProcess), "UpdateCustomerCommand")]
    [JsonSubtypes.KnownSubType(typeof(UpdateDomainProcess), "UpdateDomainCommand")]
    [JsonSubtypes.KnownSubType(typeof(UpdateHostProcess), "UpdateHostCommand")]
    [JsonSubtypes.KnownSubType(typeof(UpdateNotificationRuleProcess), "UpdateNotificationRuleCommand")]
    [JsonSubtypes.KnownSubType(typeof(UpdateNotificationScheduleProcess), "UpdateNotificationScheduleCommand")]
    [JsonSubtypes.KnownSubType(typeof(UpdatePrivacyContactProcess), "UpdatePrivacyContactCommand")]
    [JsonSubtypes.KnownSubType(typeof(UpdateSiteLockSiteProcess), "UpdateSiteLockSiteCommand")]
    [JsonSubtypes.KnownSubType(typeof(UpdateTemplateProcess), "UpdateTemplateCommand")]
    [JsonSubtypes.KnownSubType(typeof(UpdateUserProcess), "UpdateUserCommand")]
    [JsonSubtypes.KnownSubType(typeof(UpdateUserRoleProcess), "UpdateUserRoleCommand")]
    [JsonSubtypes.KnownSubType(typeof(UpdateZoneProcess), "UpdateZoneCommand")]
    [JsonSubtypes.KnownSubType(typeof(ValidateACMESubscriptionProcess), "ValidateACMESubscriptionCommand")]
    [JsonSubtypes.KnownSubType(typeof(ValidateContactProcess), "ValidateContactCommand")]
    public partial class Process : IValidatableObject
    {

        /// <summary>
        /// Status of the process
        /// </summary>

        [DataMember(Name = "status", IsRequired = true, EmitDefaultValue = true)]
        public ProcessStatus Status
        {
            get{ return _Status;}
            set
            {
                _Status = value;
                _flagStatus = true;
            }
        }
        private ProcessStatus _Status;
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
        /// Initializes a new instance of the <see cref="Process" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected Process() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="Process" /> class.
        /// </summary>
        /// <param name="reservation">Account reservation made for this process, map of currency and amount in cents.</param>
        /// <param name="transaction">Account transaction made for this process, map of currency and amount in cents.</param>
        /// <param name="refund">Account refund made for this process, map of currency and amount in cents.</param>
        /// <param name="command">The content of the command used to start the process, its shape depends on the commandType (required).</param>
        /// <param name="id">The process ID (required).</param>
        /// <param name="user">The user that initiated the process, formatted as <c>{customerHandle}/{loginName}</c> (required).</param>
        /// <param name="customer">The customer the process belongs to (required).</param>
        /// <param name="status">Status of the process (required).</param>
        /// <param name="createdDate">The date the process was created (required).</param>
        /// <param name="updatedDate">The date the process was last updated.</param>
        /// <param name="startedDate">The date the process was started.</param>
        /// <param name="type">The type of entity this process relates to, one of: <c>acme</c>, <c>billing</c>, <c>brand</c>, <c>brandTemplate</c>, <c>certificate</c>, <c>contact</c>, <c>contract</c>, <c>customer</c>, <c>dnstemplate</c>, <c>domain</c>, <c>host</c>, <c>notificationRule</c>, <c>notificationSchedule</c>, <c>process</c>, <c>registry-contact</c>, <c>role</c>, <c>sitelockAccount</c>, <c>sitelockSite</c>, <c>user</c>, <c>userrole</c>, <c>zone</c> (required).</param>
        /// <param name="identifier">The identifier of entity this process relates to (e.g. the domain name or contact handle).</param>
        /// <param name="action">The action performed on the entity this process relates to, one of: <c>activate</c>, <c>addwebauthn</c>, <c>autoDelete</c>, <c>autoRenew</c>, <c>autoUpdate</c>, <c>bulkPushTransfer</c>, <c>charge</c>, <c>create</c>, <c>createapikey</c>, <c>createhmackey</c>, <c>createrecoverykeys</c>, <c>credit</c>, <c>deactivate</c>, <c>deactivatemfa</c>, <c>deactivatetotp</c>, <c>delete</c>, <c>deleteapikey</c>, <c>deletewebauthn</c>, <c>deposit</c>, <c>import</c>, <c>incomingInternalTransfer</c>, <c>incomingTransfer</c>, <c>keyRollover</c>, <c>minimumDepositAmount</c>, <c>negativeBalance</c>, <c>negativeBalanceReached</c>, <c>outgoingInternalTransfer</c>, <c>outgoingTransfer</c>, <c>pushTransfer</c>, <c>refund</c>, <c>reissue</c>, <c>renew</c>, <c>request</c>, <c>resetPassword</c>, <c>restore</c>, <c>revoke</c>, <c>setuptotp</c>, <c>sign</c>, <c>split</c>, <c>sync</c>, <c>update</c>, <c>validate</c>, <c>watermarks</c> (required).</param>
        /// <param name="resumeTypes">The possible resume types for the process.</param>
        /// <param name="billables">The products billed in this process.</param>
        /// <param name="error">The content of the error returned by the process.</param>
        /// <param name="statusDetail">Status detail of the process, a more detailed explanation why a process is in current status.</param>
        /// <param name="commandType">The type of the command used to start the process, which determines the shape of the command (required).</param>
        public Process(
            Object command,
            long id,
            string user,
            string customer,
            ProcessStatus status,
            DateTime createdDate,
            string type,
            string action,
            Dictionary<string, long>? reservation = default,
            Dictionary<string, long>? transaction = default,
            Dictionary<string, long>? refund = default,
            DateTime? updatedDate = default,
            DateTime? startedDate = default,
            string? identifier = default,
            List<ResumeType>? resumeTypes = default,
            List<ProcessBillable>? billables = default,
            SrsError? error = default,
            string? statusDetail = default,
            string? commandType = default)
        {
            // to ensure "command" is required (not null)
            if (command == null)
            {
                throw new ArgumentNullException(nameof(command), "Process requires command");
            }
            this._Command = command;
            this._flagCommand = true;
            this._Id = id;
            this._flagId = true;
            // to ensure "user" is required (not null)
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "Process requires user");
            }
            this._User = user;
            this._flagUser = true;
            // to ensure "customer" is required (not null)
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer), "Process requires customer");
            }
            this._Customer = customer;
            this._flagCustomer = true;
            this._Status = status;
            this._flagStatus = true;
            this._CreatedDate = createdDate;
            this._flagCreatedDate = true;
            // to ensure "type" is required (not null)
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type), "Process requires type");
            }
            this._Type = type;
            this._flagType = true;
            // to ensure "action" is required (not null)
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action), "Process requires action");
            }
            this._Action = action;
            this._flagAction = true;
            // the wire value of the type being built, when the caller passed none and there is one
            commandType ??= RealtimeRegister.Client.Discriminator.ValueOf(GetType());
            // to ensure "commandType" is required (not null)
            if (commandType == null)
            {
                throw new ArgumentNullException(nameof(commandType), "Process requires commandType");
            }
            this._CommandType = commandType;
            this._flagCommandType = true;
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
            this._Identifier = identifier;
            if (this.Identifier != null)
            {
                this._flagIdentifier = true;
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
        [DataMember(Name = "command", IsRequired = true, EmitDefaultValue = true)]
        public Object Command
        {
            get{ return _Command;}
            set
            {
                _Command = value;
                _flagCommand = true;
            }
        }
        private Object _Command;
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
        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        public long Id
        {
            get{ return _Id;}
            set
            {
                _Id = value;
                _flagId = true;
            }
        }
        private long _Id;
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
        [DataMember(Name = "user", IsRequired = true, EmitDefaultValue = true)]
        public string User
        {
            get{ return _User;}
            set
            {
                _User = value;
                _flagUser = true;
            }
        }
        private string _User;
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
        /// The date the process was created
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "createdDate", IsRequired = true, EmitDefaultValue = true)]
        public DateTime CreatedDate
        {
            get{ return _CreatedDate;}
            set
            {
                _CreatedDate = value;
                _flagCreatedDate = true;
            }
        }
        private DateTime _CreatedDate;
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
        [DataMember(Name = "type", IsRequired = true, EmitDefaultValue = true)]
        public string Type
        {
            get{ return _Type;}
            set
            {
                _Type = value;
                _flagType = true;
            }
        }
        private string _Type;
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
        [DataMember(Name = "action", IsRequired = true, EmitDefaultValue = true)]
        public string Action
        {
            get{ return _Action;}
            set
            {
                _Action = value;
                _flagAction = true;
            }
        }
        private string _Action;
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
        [DataMember(Name = "commandType", IsRequired = true, EmitDefaultValue = true)]
        public string CommandType
        {
            get{ return _CommandType;}
            set
            {
                _CommandType = value;
                _flagCommandType = true;
            }
        }
        private string _CommandType;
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
            sb.Append("class Process {\n");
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
