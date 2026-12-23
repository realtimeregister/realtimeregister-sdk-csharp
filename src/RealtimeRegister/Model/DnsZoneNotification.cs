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
    /// A notification about a DNS zone
    /// </summary>
    [DataContract(Name = "DnsZoneNotification")]
    public partial class DnsZoneNotification : Notification, IValidatableObject
    {

        /// <summary>
        /// The service of the zone
        /// </summary>

        [DataMember(Name = "service", IsRequired = true, EmitDefaultValue = true)]
        public DnsService Service
        {
            get{ return _Service;}
            set
            {
                _Service = value;
                _flagService = true;
            }
        }
        private DnsService _Service;
        private bool _flagService;

        /// <summary>
        /// Whether Service is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Service was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeService()
        {
            return _flagService;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="DnsZoneNotification" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected DnsZoneNotification() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="DnsZoneNotification" /> class.
        /// </summary>
        /// <param name="payload">The DNSSEC key data, on a key rollover that is pending or failed..</param>
        /// <param name="zoneId">The ID of the zone (required).</param>
        /// <param name="service">The service of the zone (required).</param>
        /// <param name="name">The name of the zone (required).</param>
        /// <param name="subjectStatus">The status of the zone at the time of the event, one of: <c>NEW</c>, <c>OK</c>, <c>PENDING</c>, <c>COMPLETED</c>, <c>FAILED</c> (required).</param>
        /// <param name="id">The ID of the notification (required).</param>
        /// <param name="fireDate">The date the notification was fired (required).</param>
        /// <param name="readDate">The date the notification was read.</param>
        /// <param name="acknowledgeDate">The date the notification was acknowledged.</param>
        /// <param name="deliveryDate">The date the notification was delivered (via webhook).</param>
        /// <param name="message">The message of the notification (required).</param>
        /// <param name="reason">The reason of the notification.</param>
        /// <param name="customer">The customer the notification belongs to.</param>
        /// <param name="process">The ID of the process the notification was triggered from.</param>
        /// <param name="eventType">The event type of the notification, which determines its notification type and payload (required) (by default the one value the api gives this type, when there is only one).</param>
        /// <param name="statusDetail">Status detail of the subject at the time of the event.</param>
        /// <param name="notificationType">The notification type (required).</param>
        /// <param name="isAsync">Flag indicating if the notification relates to an asynchronous event. An asynchronous event is any event which was not immediately completed or an event triggered by the system. (required).</param>
        /// <param name="processIdentifier">The process identifier (i.e. domain name, host name, contact handle).</param>
        /// <param name="processType">The process type (i.e. domain, host, contact).</param>
        public DnsZoneNotification(
            long zoneId,
            DnsService service,
            string name,
            string subjectStatus,
            long id,
            DateTime fireDate,
            string message,
            string notificationType,
            bool isAsync,
            DnsZoneNotificationPayload? payload = default,
            DateTime? readDate = default,
            DateTime? acknowledgeDate = default,
            DateTime? deliveryDate = default,
            string? reason = default,
            string? customer = default,
            long? process = default,
            string? eventType = default,
            string? statusDetail = default,
            string? processIdentifier = default,
            string? processType = default) : base(
            payload: payload,
            id: id,
            fireDate: fireDate,
            readDate: readDate,
            acknowledgeDate: acknowledgeDate,
            deliveryDate: deliveryDate,
            message: message,
            reason: reason,
            customer: customer,
            process: process,
            eventType: eventType,
            statusDetail: statusDetail,
            notificationType: notificationType,
            isAsync: isAsync,
            processIdentifier: processIdentifier,
            processType: processType)
        {
            this._ZoneId = zoneId;
            this._flagZoneId = true;
            this._Service = service;
            this._flagService = true;
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name), "DnsZoneNotification requires name");
            }
            this._Name = name;
            this._flagName = true;
            // to ensure "subjectStatus" is required (not null)
            if (subjectStatus == null)
            {
                throw new ArgumentNullException(nameof(subjectStatus), "DnsZoneNotification requires subjectStatus");
            }
            this._SubjectStatus = subjectStatus;
            this._flagSubjectStatus = true;
        }

        /// <summary>
        /// The DNSSEC key data, on a key rollover that is pending or failed.
        /// </summary>
        [DataMember(Name = "payload", EmitDefaultValue = false)]
        public new DnsZoneNotificationPayload? Payload
        {
            get { return base.Payload as DnsZoneNotificationPayload; }
            set { base.Payload = value; }
        }
        /// <summary>
        /// The ID of the zone
        /// </summary>
        [DataMember(Name = "zoneId", IsRequired = true, EmitDefaultValue = true)]
        public long ZoneId
        {
            get{ return _ZoneId;}
            set
            {
                _ZoneId = value;
                _flagZoneId = true;
            }
        }
        private long _ZoneId;
        private bool _flagZoneId;

        /// <summary>
        /// Whether ZoneId is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ZoneId was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeZoneId()
        {
            return _flagZoneId;
        }
        /// <summary>
        /// The name of the zone
        /// </summary>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        public string Name
        {
            get{ return _Name;}
            set
            {
                _Name = value;
                _flagName = true;
            }
        }
        private string _Name;
        private bool _flagName;

        /// <summary>
        /// Whether Name is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Name was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeName()
        {
            return _flagName;
        }
        /// <summary>
        /// The status of the zone at the time of the event, one of: <c>NEW</c>, <c>OK</c>, <c>PENDING</c>, <c>COMPLETED</c>, <c>FAILED</c>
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
            sb.Append("class DnsZoneNotification {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  Payload: ").Append(Payload).Append("\n");
            sb.Append("  ZoneId: ").Append(ZoneId).Append("\n");
            sb.Append("  Service: ").Append(Service).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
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
            // Name (string) maxLength
            if (this.Name != null && this.Name.Length > 255)
            {
                yield return new ValidationResult("Invalid value for Name, length must be less than 255.", new [] { "Name" });
            }

            // Name (string) minLength
            if (this.Name != null && this.Name.Length < 3)
            {
                yield return new ValidationResult("Invalid value for Name, length must be greater than 3.", new [] { "Name" });
            }

            yield break;
        }
    }

}
