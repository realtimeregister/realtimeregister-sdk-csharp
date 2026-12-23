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
    /// The payload of an SslCertificateExpiryReportNotification
    /// </summary>
    [DataContract(Name = "SslCertificateExpiryNotificationPayload")]
    public partial class SslCertificateExpiryNotificationPayload : NotificationPayload, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SslCertificateExpiryNotificationPayload" /> class.
        /// </summary>
        /// <param name="expireCertificates">The certificates that will expire.</param>
        /// <param name="remainingDays">The maximum validity period of a certificate issued today, in days.</param>
        /// <param name="data">Additional data of the notification, by name.</param>
        public SslCertificateExpiryNotificationPayload(
            List<SslCertificatePayload>? expireCertificates = default,
            int? remainingDays = default,
            Dictionary<string, string>? data = default) : base(
            data: data)
        {
            this._ExpireCertificates = expireCertificates;
            if (this.ExpireCertificates != null)
            {
                this._flagExpireCertificates = true;
            }
            if (remainingDays != null)
            {
                this._RemainingDays = remainingDays.Value;
                this._flagRemainingDays = true;
            }
        }

        /// <summary>
        /// The certificates that will expire
        /// </summary>
        [DataMember(Name = "expireCertificates", EmitDefaultValue = false)]
        public List<SslCertificatePayload>? ExpireCertificates
        {
            get{ return _ExpireCertificates;}
            set
            {
                _ExpireCertificates = value;
                _flagExpireCertificates = true;
            }
        }
        private List<SslCertificatePayload>? _ExpireCertificates;
        private bool _flagExpireCertificates;

        /// <summary>
        /// Whether ExpireCertificates is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ExpireCertificates was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeExpireCertificates()
        {
            return _flagExpireCertificates;
        }
        /// <summary>
        /// The maximum validity period of a certificate issued today, in days
        /// </summary>
        [DataMember(Name = "remainingDays", EmitDefaultValue = true)]
        public int? RemainingDays
        {
            get{ return _RemainingDays;}
            set
            {
                _RemainingDays = value;
                _flagRemainingDays = true;
            }
        }
        private int? _RemainingDays;
        private bool _flagRemainingDays;

        /// <summary>
        /// Whether RemainingDays is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RemainingDays was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRemainingDays()
        {
            return _flagRemainingDays;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SslCertificateExpiryNotificationPayload {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  ExpireCertificates: ").Append(ExpireCertificates).Append("\n");
            sb.Append("  RemainingDays: ").Append(RemainingDays).Append("\n");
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
