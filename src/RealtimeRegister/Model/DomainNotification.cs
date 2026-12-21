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
    /// A notification about a domain
    /// </summary>
    [DataContract(Name = "DomainNotification")]
    [JsonConverter(typeof(JsonSubtypes), "EventType")]
    [JsonSubtypes.KnownSubType(typeof(AcmeSubscriptionExpiryReportNotification), "ACMESubscriptionExpiryReportEvent")]
    [JsonSubtypes.KnownSubType(typeof(AbuseDomainNotification), "AbuseDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(DomainNotification), "AutoDeleteDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(DomainNotification), "AutoDeleteDomainFailedEvent")]
    [JsonSubtypes.KnownSubType(typeof(DomainNotification), "AutoRenewDomainFailedEvent")]
    [JsonSubtypes.KnownSubType(typeof(AutoUpdateDomainNotification), "AutoUpdateDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(ChargeCustomerNotification), "ChargeCustomerEvent")]
    [JsonSubtypes.KnownSubType(typeof(AcmeSubscriptionNotification), "CreateACMESubscriptionEvent")]
    [JsonSubtypes.KnownSubType(typeof(CreateDomainNotification), "CreateDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(HostNotification), "CreateHostEvent")]
    [JsonSubtypes.KnownSubType(typeof(SiteLockNotification), "CreateSiteLockSiteEvent")]
    [JsonSubtypes.KnownSubType(typeof(DnsZoneNotification), "CreateZoneEvent")]
    [JsonSubtypes.KnownSubType(typeof(DomainNotification), "DTSDomainStatusChangedEvent")]
    [JsonSubtypes.KnownSubType(typeof(AcmeSubscriptionNotification), "DeleteACMESubscriptionEvent")]
    [JsonSubtypes.KnownSubType(typeof(DomainNotification), "DeleteDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(HostNotification), "DeleteHostEvent")]
    [JsonSubtypes.KnownSubType(typeof(SiteLockNotification), "DeleteSiteLockSiteEvent")]
    [JsonSubtypes.KnownSubType(typeof(BillingNotification), "DepositEvent")]
    [JsonSubtypes.KnownSubType(typeof(DnsZoneNotification), "DnsZoneKeyRolloverEvent")]
    [JsonSubtypes.KnownSubType(typeof(DomainExpiryReportNotification), "DomainExpiryReportEvent")]
    [JsonSubtypes.KnownSubType(typeof(InvalidBrandNotification), "InvalidBrandEvent")]
    [JsonSubtypes.KnownSubType(typeof(BillingNotification), "NegativeBalanceEvent")]
    [JsonSubtypes.KnownSubType(typeof(BillingNotification), "NegativeBalanceGrantedEvent")]
    [JsonSubtypes.KnownSubType(typeof(PremiumDomainChangePriceNotification), "PremiumDomainChangePriceEvent")]
    [JsonSubtypes.KnownSubType(typeof(ProviderBalanceNotification), "ProviderBalanceEvent")]
    [JsonSubtypes.KnownSubType(typeof(RefundBillableNotification), "RefundBillableEvent")]
    [JsonSubtypes.KnownSubType(typeof(ProviderNotification), "RegistryNotifyEvent")]
    [JsonSubtypes.KnownSubType(typeof(AcmeSubscriptionNotification), "RenewACMESubscriptionEvent")]
    [JsonSubtypes.KnownSubType(typeof(RenewDomainNotification), "RenewDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(SiteLockNotification), "RenewSiteLockSiteEvent")]
    [JsonSubtypes.KnownSubType(typeof(SiteLockNotification), "RenewSiteLockSiteFailedEvent")]
    [JsonSubtypes.KnownSubType(typeof(SslCertificateNotification), "RequestCertificateEvent")]
    [JsonSubtypes.KnownSubType(typeof(DomainNotification), "RestoreDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(SslCertificateNotification), "RevokeCertificateEvent")]
    [JsonSubtypes.KnownSubType(typeof(SslCertificateExpiryReportNotification), "SSLCertificateExpiryReportEvent")]
    [JsonSubtypes.KnownSubType(typeof(SiteLockSiteRenewalReportNotification), "SiteLockSiteRenewalReportEvent")]
    [JsonSubtypes.KnownSubType(typeof(SyncDomainNotification), "SyncDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(SyncHostNotification), "SyncHostEvent")]
    [JsonSubtypes.KnownSubType(typeof(TransferDomainNotification), "TransferDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(AcmeSubscriptionNotification), "UpdateACMESubscriptionEvent")]
    [JsonSubtypes.KnownSubType(typeof(UpdateContactNotification), "UpdateContactEvent")]
    [JsonSubtypes.KnownSubType(typeof(UpdateCustomerNotification), "UpdateCustomerEvent")]
    [JsonSubtypes.KnownSubType(typeof(DomainNotification), "UpdateDomainEvent")]
    [JsonSubtypes.KnownSubType(typeof(HostNotification), "UpdateHostEvent")]
    [JsonSubtypes.KnownSubType(typeof(SiteLockNotification), "UpdateSiteLockSiteEvent")]
    [JsonSubtypes.KnownSubType(typeof(UpdateUserNotification), "UpdateUserEvent")]
    [JsonSubtypes.KnownSubType(typeof(DnsZoneNotification), "UpdateZoneEvent")]
    [JsonSubtypes.KnownSubType(typeof(UserPasswordResetNotification), "UserPasswordResetEvent")]
    [JsonSubtypes.KnownSubType(typeof(AcmeSubscriptionNotification), "ValidateACMESubscriptionEvent")]
    [JsonSubtypes.KnownSubType(typeof(ValidateContactNotification), "ValidateContactEvent")]
    [JsonSubtypes.KnownSubType(typeof(BillingNotification), "WatermarkReachedEvent")]
    public partial class DomainNotification : Notification, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DomainNotification" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected DomainNotification() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="DomainNotification" /> class.
        /// </summary>
        /// <param name="domainName">The domain name; use processIdentifier instead (required).</param>
        /// <param name="subjectStatus">The status of the domain at the time of the event, one of: <c>OK</c>, <c>PENDING</c>, <c>COMPLETED</c>, <c>FAILED</c>, <c>CANCELLED</c>, <c>FOA_REQUIRED</c>, <c>PREMIUM-CHANGE</c> (required).</param>
        /// <param name="id">The ID of the notification (required).</param>
        /// <param name="fireDate">The date the notification was fired (required).</param>
        /// <param name="readDate">The date the notification was read.</param>
        /// <param name="acknowledgeDate">The date the notification was acknowledged.</param>
        /// <param name="deliveryDate">The date the notification was delivered (via webhook).</param>
        /// <param name="message">The message of the notification (required).</param>
        /// <param name="reason">The reason of the notification.</param>
        /// <param name="customer">The customer the notification belongs to.</param>
        /// <param name="process">The ID of the process the notification was triggered from.</param>
        /// <param name="payload">The payload of the notification. Its type depends on the eventType; the schema of an event type narrows it down to that type..</param>
        /// <param name="eventType">The event type of the notification, which determines its notification type and payload (required) (by default the one value the api gives this type, when there is only one).</param>
        /// <param name="statusDetail">Status detail of the subject at the time of the event.</param>
        /// <param name="notificationType">The notification type (required).</param>
        /// <param name="isAsync">Flag indicating if the notification relates to an asynchronous event. An asynchronous event is any event which was not immediately completed or an event triggered by the system. (required).</param>
        /// <param name="processIdentifier">The process identifier (i.e. domain name, host name, contact handle).</param>
        /// <param name="processType">The process type (i.e. domain, host, contact).</param>
        public DomainNotification(
            string domainName,
            string subjectStatus,
            long id,
            DateTime fireDate,
            string message,
            string notificationType,
            bool isAsync,
            DateTime? readDate = default,
            DateTime? acknowledgeDate = default,
            DateTime? deliveryDate = default,
            string? reason = default,
            string? customer = default,
            long? process = default,
            NotificationPayload? payload = default,
            string? eventType = default,
            string? statusDetail = default,
            string? processIdentifier = default,
            string? processType = default) : base(
            id: id,
            fireDate: fireDate,
            readDate: readDate,
            acknowledgeDate: acknowledgeDate,
            deliveryDate: deliveryDate,
            message: message,
            reason: reason,
            customer: customer,
            process: process,
            payload: payload,
            eventType: eventType,
            statusDetail: statusDetail,
            notificationType: notificationType,
            isAsync: isAsync,
            processIdentifier: processIdentifier,
            processType: processType)
        {
            // to ensure "domainName" is required (not null)
            if (domainName == null)
            {
                throw new ArgumentNullException(nameof(domainName), "DomainNotification requires domainName");
            }
            this._DomainName = domainName;
            this._flagDomainName = true;
            // to ensure "subjectStatus" is required (not null)
            if (subjectStatus == null)
            {
                throw new ArgumentNullException(nameof(subjectStatus), "DomainNotification requires subjectStatus");
            }
            this._SubjectStatus = subjectStatus;
            this._flagSubjectStatus = true;
        }

        /// <summary>
        /// The domain name; use processIdentifier instead
        /// </summary>
        [DataMember(Name = "domainName", IsRequired = true, EmitDefaultValue = true)]
        [Obsolete]
        public string DomainName
        {
            get{ return _DomainName;}
            set
            {
                _DomainName = value;
                _flagDomainName = true;
            }
        }
        private string _DomainName;
        private bool _flagDomainName;

        /// <summary>
        /// Whether DomainName is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DomainName was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDomainName()
        {
            return _flagDomainName;
        }
        /// <summary>
        /// The status of the domain at the time of the event, one of: <c>OK</c>, <c>PENDING</c>, <c>COMPLETED</c>, <c>FAILED</c>, <c>CANCELLED</c>, <c>FOA_REQUIRED</c>, <c>PREMIUM-CHANGE</c>
        /// </summary>
        [DataMember(Name = "subjectStatus", IsRequired = true, EmitDefaultValue = true)]
        public string SubjectStatus
        {
            get{ return _SubjectStatus;}
            set
            {
                _SubjectStatus = value;
                _flagSubjectStatus = true;
            }
        }
        private string _SubjectStatus;
        private bool _flagSubjectStatus;

        /// <summary>
        /// Whether SubjectStatus is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when SubjectStatus was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeSubjectStatus()
        {
            return _flagSubjectStatus;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class DomainNotification {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  DomainName: ").Append(DomainName).Append("\n");
            sb.Append("  SubjectStatus: ").Append(SubjectStatus).Append("\n");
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
            // DomainName (string) maxLength
            if (this.DomainName != null && this.DomainName.Length > 255)
            {
                yield return new ValidationResult("Invalid value for DomainName, length must be less than 255.", new [] { "DomainName" });
            }

            // DomainName (string) minLength
            if (this.DomainName != null && this.DomainName.Length < 3)
            {
                yield return new ValidationResult("Invalid value for DomainName, length must be greater than 3.", new [] { "DomainName" });
            }

            yield break;
        }
    }

}
