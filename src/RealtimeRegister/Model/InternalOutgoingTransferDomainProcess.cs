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
    /// A process started with a InternalOutgoingTransferDomainCommand
    /// </summary>
    [DataContract(Name = "InternalOutgoingTransferDomainProcess")]
    public partial class InternalOutgoingTransferDomainProcess : Process, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InternalOutgoingTransferDomainProcess" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected InternalOutgoingTransferDomainProcess() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="InternalOutgoingTransferDomainProcess" /> class.
        /// </summary>
        /// <param name="reservation">Account reservation made for this process, map of currency and amount in cents.</param>
        /// <param name="transaction">Account transaction made for this process, map of currency and amount in cents.</param>
        /// <param name="refund">Account refund made for this process, map of currency and amount in cents.</param>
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
        /// <param name="commandType">The type of the command used to start the process, which determines the shape of the command (required) (by default the one value the api gives this type, when there is only one).</param>
        /// <param name="command">The command of a domain outgoingInternalTransfer process. (required); read-only, set by the api, so for a test or a fake.</param>
        public InternalOutgoingTransferDomainProcess(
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
            string? commandType = default,
            Object? command = default) : base(
            command: command,
            reservation: reservation,
            transaction: transaction,
            refund: refund,
            id: id,
            user: user,
            customer: customer,
            status: status,
            createdDate: createdDate,
            updatedDate: updatedDate,
            startedDate: startedDate,
            type: type,
            identifier: identifier,
            action: action,
            resumeTypes: resumeTypes,
            billables: billables,
            error: error,
            statusDetail: statusDetail,
            commandType: commandType)
        {
        }

        /// <summary>
        /// The command of a domain outgoingInternalTransfer process.
        /// </summary>
        [DataMember(Name = "command", IsRequired = true, EmitDefaultValue = true)]
        public new Object Command
        {
            get { return base.Command as Object; }
            private set { base.Command = value; }
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class InternalOutgoingTransferDomainProcess {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  Command: ").Append(Command).Append("\n");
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
        protected new IEnumerable<ValidationResult> BaseValidate(ValidationContext validationContext)
        {
            foreach (var x in base.BaseValidate(validationContext))
            {
                yield return x;
            }
            yield break;
        }
    }

}
