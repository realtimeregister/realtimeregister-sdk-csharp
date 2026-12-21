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
    /// A requested, renewed or reissued certificate.
    /// </summary>
    [DataContract(Name = "CertificateResponse")]
    public partial class CertificateResponse : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CertificateResponse" /> class.
        /// </summary>
        /// <param name="validations">validations.</param>
        /// <param name="requiresAttention">requiresAttention.</param>
        /// <param name="oneTimeLink">oneTimeLink.</param>
        /// <param name="commonName">commonName.</param>
        /// <param name="providerId">providerId.</param>
        /// <param name="certificateId">certificateId.</param>
        public CertificateResponse(
            SslValidationResponse? validations = default,
            bool? requiresAttention = default,
            string? oneTimeLink = default,
            string? commonName = default,
            string? providerId = default,
            long? certificateId = default)
        {
            this._Validations = validations;
            if (this.Validations != null)
            {
                this._flagValidations = true;
            }
            if (requiresAttention != null)
            {
                this._RequiresAttention = requiresAttention.Value;
                this._flagRequiresAttention = true;
            }
            this._OneTimeLink = oneTimeLink;
            if (this.OneTimeLink != null)
            {
                this._flagOneTimeLink = true;
            }
            this._CommonName = commonName;
            if (this.CommonName != null)
            {
                this._flagCommonName = true;
            }
            this._ProviderId = providerId;
            if (this.ProviderId != null)
            {
                this._flagProviderId = true;
            }
            if (certificateId != null)
            {
                this._CertificateId = certificateId.Value;
                this._flagCertificateId = true;
            }
        }

        /// <summary>
        /// Gets or Sets Validations
        /// </summary>
        [DataMember(Name = "validations", EmitDefaultValue = false)]
        public SslValidationResponse? Validations
        {
            get{ return _Validations;}
            set
            {
                _Validations = value;
                _flagValidations = true;
            }
        }
        private SslValidationResponse? _Validations;
        private bool _flagValidations;

        /// <summary>
        /// Whether Validations is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Validations was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeValidations()
        {
            return _flagValidations;
        }
        /// <summary>
        /// Gets or Sets RequiresAttention
        /// </summary>
        [DataMember(Name = "requiresAttention", EmitDefaultValue = true)]
        public bool? RequiresAttention
        {
            get{ return _RequiresAttention;}
            set
            {
                _RequiresAttention = value;
                _flagRequiresAttention = true;
            }
        }
        private bool? _RequiresAttention;
        private bool _flagRequiresAttention;

        /// <summary>
        /// Whether RequiresAttention is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RequiresAttention was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRequiresAttention()
        {
            return _flagRequiresAttention;
        }
        /// <summary>
        /// Gets or Sets OneTimeLink
        /// </summary>
        [DataMember(Name = "oneTimeLink", EmitDefaultValue = false)]
        public string? OneTimeLink
        {
            get{ return _OneTimeLink;}
            set
            {
                _OneTimeLink = value;
                _flagOneTimeLink = true;
            }
        }
        private string? _OneTimeLink;
        private bool _flagOneTimeLink;

        /// <summary>
        /// Whether OneTimeLink is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when OneTimeLink was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeOneTimeLink()
        {
            return _flagOneTimeLink;
        }
        /// <summary>
        /// Gets or Sets CommonName
        /// </summary>
        [DataMember(Name = "commonName", EmitDefaultValue = false)]
        public string? CommonName
        {
            get{ return _CommonName;}
            set
            {
                _CommonName = value;
                _flagCommonName = true;
            }
        }
        private string? _CommonName;
        private bool _flagCommonName;

        /// <summary>
        /// Whether CommonName is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when CommonName was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCommonName()
        {
            return _flagCommonName;
        }
        /// <summary>
        /// Gets or Sets ProviderId
        /// </summary>
        [DataMember(Name = "providerId", EmitDefaultValue = false)]
        public string? ProviderId
        {
            get{ return _ProviderId;}
            set
            {
                _ProviderId = value;
                _flagProviderId = true;
            }
        }
        private string? _ProviderId;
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
        /// Gets or Sets CertificateId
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
            sb.Append("class CertificateResponse {\n");
            sb.Append("  Validations: ").Append(Validations).Append("\n");
            sb.Append("  RequiresAttention: ").Append(RequiresAttention).Append("\n");
            sb.Append("  OneTimeLink: ").Append(OneTimeLink).Append("\n");
            sb.Append("  CommonName: ").Append(CommonName).Append("\n");
            sb.Append("  ProviderId: ").Append(ProviderId).Append("\n");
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
            yield break;
        }
    }

}
