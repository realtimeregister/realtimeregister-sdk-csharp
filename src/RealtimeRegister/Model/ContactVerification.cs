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
    /// A verification performed for the contact
    /// </summary>
    [DataContract(Name = "ContactVerification")]
    public partial class ContactVerification : IValidatableObject
    {

        /// <summary>
        /// The verification method
        /// </summary>

        [DataMember(Name = "method", IsRequired = true, EmitDefaultValue = true)]
        public ContactVerificationMethod Method
        {
            get{ return _Method;}
            set
            {
                _Method = value;
                _flagMethod = true;
            }
        }
        private ContactVerificationMethod _Method;
        private bool _flagMethod;

        /// <summary>
        /// Whether Method is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Method was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMethod()
        {
            return _flagMethod;
        }

        /// <summary>
        /// The proof of the verification
        /// </summary>

        [DataMember(Name = "proof", IsRequired = true, EmitDefaultValue = true)]
        public ContactVerificationProof Proof
        {
            get{ return _Proof;}
            set
            {
                _Proof = value;
                _flagProof = true;
            }
        }
        private ContactVerificationProof _Proof;
        private bool _flagProof;

        /// <summary>
        /// Whether Proof is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Proof was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProof()
        {
            return _flagProof;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="ContactVerification" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ContactVerification() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ContactVerification" /> class.
        /// </summary>
        /// <param name="createdDate">The date the verification was created (required).</param>
        /// <param name="updatedDate">The date the verification was last updated.</param>
        /// <param name="verificationDate">The date the verification was performed (required).</param>
        /// <param name="source">The source of the verification (required).</param>
        /// <param name="method">The verification method (required).</param>
        /// <param name="proof">The proof of the verification (required).</param>
        /// <param name="externalId">The ID of the verification at the external provider.</param>
        /// <param name="claims">The claims that were verified.</param>
        public ContactVerification(
            DateTime createdDate,
            DateTime verificationDate,
            string source,
            ContactVerificationMethod method,
            ContactVerificationProof proof,
            DateTime? updatedDate = default,
            string? externalId = default,
            List<ContactVerificationClaim>? claims = default)
        {
            this._CreatedDate = createdDate;
            this._flagCreatedDate = true;
            this._VerificationDate = verificationDate;
            this._flagVerificationDate = true;
            // to ensure "source" is required (not null)
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source), "ContactVerification requires source");
            }
            this._Source = source;
            this._flagSource = true;
            this._Method = method;
            this._flagMethod = true;
            this._Proof = proof;
            this._flagProof = true;
            if (updatedDate != null)
            {
                this._UpdatedDate = updatedDate.Value;
                this._flagUpdatedDate = true;
            }
            this._ExternalId = externalId;
            if (this.ExternalId != null)
            {
                this._flagExternalId = true;
            }
            this._Claims = claims;
            if (this.Claims != null)
            {
                this._flagClaims = true;
            }
        }

        /// <summary>
        /// The date the verification was created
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
        /// The date the verification was last updated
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
        /// The date the verification was performed
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "verificationDate", IsRequired = true, EmitDefaultValue = true)]
        public DateTime VerificationDate
        {
            get{ return _VerificationDate;}
            set
            {
                _VerificationDate = value;
                _flagVerificationDate = true;
            }
        }
        private DateTime _VerificationDate;
        private bool _flagVerificationDate;

        /// <summary>
        /// Whether VerificationDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when VerificationDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeVerificationDate()
        {
            return _flagVerificationDate;
        }
        /// <summary>
        /// The source of the verification
        /// </summary>
        [DataMember(Name = "source", IsRequired = true, EmitDefaultValue = true)]
        public string Source
        {
            get{ return _Source;}
            set
            {
                _Source = value;
                _flagSource = true;
            }
        }
        private string _Source;
        private bool _flagSource;

        /// <summary>
        /// Whether Source is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Source was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeSource()
        {
            return _flagSource;
        }
        /// <summary>
        /// The ID of the verification at the external provider
        /// </summary>
        [DataMember(Name = "externalId", EmitDefaultValue = false)]
        public string? ExternalId
        {
            get{ return _ExternalId;}
            set
            {
                _ExternalId = value;
                _flagExternalId = true;
            }
        }
        private string? _ExternalId;
        private bool _flagExternalId;

        /// <summary>
        /// Whether ExternalId is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ExternalId was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeExternalId()
        {
            return _flagExternalId;
        }
        /// <summary>
        /// The claims that were verified
        /// </summary>
        [DataMember(Name = "claims", EmitDefaultValue = false)]
        public List<ContactVerificationClaim>? Claims
        {
            get{ return _Claims;}
            set
            {
                _Claims = value;
                _flagClaims = true;
            }
        }
        private List<ContactVerificationClaim>? _Claims;
        private bool _flagClaims;

        /// <summary>
        /// Whether Claims is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Claims was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeClaims()
        {
            return _flagClaims;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ContactVerification {\n");
            sb.Append("  CreatedDate: ").Append(CreatedDate).Append("\n");
            sb.Append("  UpdatedDate: ").Append(UpdatedDate).Append("\n");
            sb.Append("  VerificationDate: ").Append(VerificationDate).Append("\n");
            sb.Append("  Source: ").Append(Source).Append("\n");
            sb.Append("  Method: ").Append(Method).Append("\n");
            sb.Append("  Proof: ").Append(Proof).Append("\n");
            sb.Append("  ExternalId: ").Append(ExternalId).Append("\n");
            sb.Append("  Claims: ").Append(Claims).Append("\n");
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
            // Source (string) maxLength
            if (this.Source != null && this.Source.Length > 255)
            {
                yield return new ValidationResult("Invalid value for Source, length must be less than 255.", new [] { "Source" });
            }

            // Source (string) minLength
            if (this.Source != null && this.Source.Length < 1)
            {
                yield return new ValidationResult("Invalid value for Source, length must be greater than 1.", new [] { "Source" });
            }

            // ExternalId (string) maxLength
            if (this.ExternalId != null && this.ExternalId.Length > 255)
            {
                yield return new ValidationResult("Invalid value for ExternalId, length must be less than 255.", new [] { "ExternalId" });
            }

            // ExternalId (string) minLength
            if (this.ExternalId != null && this.ExternalId.Length < 1)
            {
                yield return new ValidationResult("Invalid value for ExternalId, length must be greater than 1.", new [] { "ExternalId" });
            }

            yield break;
        }
    }

}
