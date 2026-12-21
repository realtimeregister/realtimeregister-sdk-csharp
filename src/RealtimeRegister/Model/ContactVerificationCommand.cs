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
    /// A verification performed for the contact
    /// </summary>
    [DataContract(Name = "ContactVerificationCommand")]
    public partial class ContactVerificationCommand : IValidatableObject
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
        /// The verification proof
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
        /// Initializes a new instance of the <see cref="ContactVerificationCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ContactVerificationCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ContactVerificationCommand" /> class.
        /// </summary>
        /// <param name="verificationDate">The date the contact has been verified (required).</param>
        /// <param name="method">The verification method (required).</param>
        /// <param name="proof">The verification proof (required).</param>
        /// <param name="externalId">The ID of the verification you have on file (required).</param>
        /// <param name="claims">Set of claims that are made with this verification (required).</param>
        public ContactVerificationCommand(
            DateTime verificationDate,
            ContactVerificationMethod method,
            ContactVerificationProof proof,
            string externalId,
            List<ContactVerificationClaim> claims)
        {
            this._VerificationDate = verificationDate;
            this._flagVerificationDate = true;
            this._Method = method;
            this._flagMethod = true;
            this._Proof = proof;
            this._flagProof = true;
            // to ensure "externalId" is required (not null)
            if (externalId == null)
            {
                throw new ArgumentNullException(nameof(externalId), "ContactVerificationCommand requires externalId");
            }
            this._ExternalId = externalId;
            this._flagExternalId = true;
            // to ensure "claims" is required (not null)
            if (claims == null)
            {
                throw new ArgumentNullException(nameof(claims), "ContactVerificationCommand requires claims");
            }
            this._Claims = claims;
            this._flagClaims = true;
        }

        /// <summary>
        /// The date the contact has been verified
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
        /// The ID of the verification you have on file
        /// </summary>
        [DataMember(Name = "externalId", IsRequired = true, EmitDefaultValue = true)]
        public string ExternalId
        {
            get{ return _ExternalId;}
            set
            {
                _ExternalId = value;
                _flagExternalId = true;
            }
        }
        private string _ExternalId;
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
        /// Set of claims that are made with this verification
        /// </summary>
        [DataMember(Name = "claims", IsRequired = true, EmitDefaultValue = true)]
        public List<ContactVerificationClaim> Claims
        {
            get{ return _Claims;}
            set
            {
                _Claims = value;
                _flagClaims = true;
            }
        }
        private List<ContactVerificationClaim> _Claims;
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
            sb.Append("class ContactVerificationCommand {\n");
            sb.Append("  VerificationDate: ").Append(VerificationDate).Append("\n");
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
