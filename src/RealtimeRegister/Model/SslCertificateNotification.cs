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
    /// A notification about an SSL certificate
    /// </summary>
    [DataContract(Name = "SslCertificateNotification")]
    public partial class SslCertificateNotification : Notification, IValidatableObject
    {

        /// <summary>
        /// The validation type of the certificate
        /// </summary>

        [DataMember(Name = "validationType", IsRequired = true, EmitDefaultValue = true)]
        public SslValidationType ValidationType
        {
            get{ return _ValidationType;}
            set
            {
                _ValidationType = value;
                _flagValidationType = true;
            }
        }
        private SslValidationType _ValidationType;
        private bool _flagValidationType;

        /// <summary>
        /// Whether ValidationType is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ValidationType was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeValidationType()
        {
            return _flagValidationType;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="SslCertificateNotification" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected SslCertificateNotification() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="SslCertificateNotification" /> class.
        /// </summary>
        /// <param name="provider">The provider of the certificate.</param>
        /// <param name="validationType">The validation type of the certificate (required).</param>
        /// <param name="product">The product of the certificate (required).</param>
        /// <param name="providerId">The ID of the certificate at the provider (required).</param>
        /// <param name="expiryDate">The end of the validity period of the certificate.</param>
        /// <param name="certificateId">The ID of the certificate.</param>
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
        public SslCertificateNotification(
            SslValidationType validationType,
            string product,
            string providerId,
            long id,
            DateTime fireDate,
            string message,
            string notificationType,
            bool isAsync,
            string? provider = default,
            DateTime? expiryDate = default,
            long? certificateId = default,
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
            this._ValidationType = validationType;
            this._flagValidationType = true;
            // to ensure "product" is required (not null)
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "SslCertificateNotification requires product");
            }
            this._Product = product;
            this._flagProduct = true;
            // to ensure "providerId" is required (not null)
            if (providerId == null)
            {
                throw new ArgumentNullException(nameof(providerId), "SslCertificateNotification requires providerId");
            }
            this._ProviderId = providerId;
            this._flagProviderId = true;
            this._Provider = provider;
            if (this.Provider != null)
            {
                this._flagProvider = true;
            }
            if (expiryDate != null)
            {
                this._ExpiryDate = expiryDate.Value;
                this._flagExpiryDate = true;
            }
            if (certificateId != null)
            {
                this._CertificateId = certificateId.Value;
                this._flagCertificateId = true;
            }
        }

        /// <summary>
        /// The provider of the certificate
        /// </summary>
        [DataMember(Name = "provider", EmitDefaultValue = false)]
        public string? Provider
        {
            get{ return _Provider;}
            set
            {
                _Provider = value;
                _flagProvider = true;
            }
        }
        private string? _Provider;
        private bool _flagProvider;

        /// <summary>
        /// Whether Provider is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Provider was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProvider()
        {
            return _flagProvider;
        }
        /// <summary>
        /// The product of the certificate
        /// </summary>
        [DataMember(Name = "product", IsRequired = true, EmitDefaultValue = true)]
        public string Product
        {
            get{ return _Product;}
            set
            {
                _Product = value;
                _flagProduct = true;
            }
        }
        private string _Product;
        private bool _flagProduct;

        /// <summary>
        /// Whether Product is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Product was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProduct()
        {
            return _flagProduct;
        }
        /// <summary>
        /// The ID of the certificate at the provider
        /// </summary>
        [DataMember(Name = "providerId", IsRequired = true, EmitDefaultValue = true)]
        public string ProviderId
        {
            get{ return _ProviderId;}
            set
            {
                _ProviderId = value;
                _flagProviderId = true;
            }
        }
        private string _ProviderId;
        private bool _flagProviderId;

        /// <summary>
        /// Whether ProviderId is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ProviderId was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProviderId()
        {
            return _flagProviderId;
        }
        /// <summary>
        /// The end of the validity period of the certificate
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "expiryDate", EmitDefaultValue = true)]
        public DateTime? ExpiryDate
        {
            get{ return _ExpiryDate;}
            set
            {
                _ExpiryDate = value;
                _flagExpiryDate = true;
            }
        }
        private DateTime? _ExpiryDate;
        private bool _flagExpiryDate;

        /// <summary>
        /// Whether ExpiryDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ExpiryDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeExpiryDate()
        {
            return _flagExpiryDate;
        }
        /// <summary>
        /// The ID of the certificate
        /// </summary>
        [DataMember(Name = "certificateId", EmitDefaultValue = true)]
        public long? CertificateId
        {
            get{ return _CertificateId;}
            set
            {
                _CertificateId = value;
                _flagCertificateId = true;
            }
        }
        private long? _CertificateId;
        private bool _flagCertificateId;

        /// <summary>
        /// Whether CertificateId is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when CertificateId was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCertificateId()
        {
            return _flagCertificateId;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SslCertificateNotification {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  Provider: ").Append(Provider).Append("\n");
            sb.Append("  ValidationType: ").Append(ValidationType).Append("\n");
            sb.Append("  Product: ").Append(Product).Append("\n");
            sb.Append("  ProviderId: ").Append(ProviderId).Append("\n");
            sb.Append("  ExpiryDate: ").Append(ExpiryDate).Append("\n");
            sb.Append("  CertificateId: ").Append(CertificateId).Append("\n");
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
