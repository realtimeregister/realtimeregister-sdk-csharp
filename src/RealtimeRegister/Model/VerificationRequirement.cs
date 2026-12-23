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
    /// A requirement the verification of the registrant has to meet
    /// </summary>
    [DataContract(Name = "VerificationRequirement")]
    public partial class VerificationRequirement : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="VerificationRequirement" /> class.
        /// </summary>
        /// <param name="claims">The claims of which any must be present in the verification.</param>
        /// <param name="methods">The allowed verification methods, any method is allowed if absent.</param>
        /// <param name="proofs">The allowed proofs, any proof is allowed if absent.</param>
        /// <param name="maxAge">The maximum age of the verification, as an ISO-8601 period.</param>
        public VerificationRequirement(
            List<ContactVerificationClaim>? claims = default,
            List<ContactVerificationMethod>? methods = default,
            List<ContactVerificationProof>? proofs = default,
            string? maxAge = default)
        {
            this._Claims = claims;
            if (this.Claims != null)
            {
                this._flagClaims = true;
            }
            this._Methods = methods;
            if (this.Methods != null)
            {
                this._flagMethods = true;
            }
            this._Proofs = proofs;
            if (this.Proofs != null)
            {
                this._flagProofs = true;
            }
            this._MaxAge = maxAge;
            if (this.MaxAge != null)
            {
                this._flagMaxAge = true;
            }
        }

        /// <summary>
        /// The claims of which any must be present in the verification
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
        /// The allowed verification methods, any method is allowed if absent
        /// </summary>
        [DataMember(Name = "methods", EmitDefaultValue = false)]
        public List<ContactVerificationMethod>? Methods
        {
            get{ return _Methods;}
            set
            {
                _Methods = value;
                _flagMethods = true;
            }
        }
        private List<ContactVerificationMethod>? _Methods;
        private bool _flagMethods;

        /// <summary>
        /// Whether Methods is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Methods was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMethods()
        {
            return _flagMethods;
        }
        /// <summary>
        /// The allowed proofs, any proof is allowed if absent
        /// </summary>
        [DataMember(Name = "proofs", EmitDefaultValue = false)]
        public List<ContactVerificationProof>? Proofs
        {
            get{ return _Proofs;}
            set
            {
                _Proofs = value;
                _flagProofs = true;
            }
        }
        private List<ContactVerificationProof>? _Proofs;
        private bool _flagProofs;

        /// <summary>
        /// Whether Proofs is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Proofs was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProofs()
        {
            return _flagProofs;
        }
        /// <summary>
        /// The maximum age of the verification, as an ISO-8601 period
        /// </summary>
        [DataMember(Name = "maxAge", EmitDefaultValue = false)]
        public string? MaxAge
        {
            get{ return _MaxAge;}
            set
            {
                _MaxAge = value;
                _flagMaxAge = true;
            }
        }
        private string? _MaxAge;
        private bool _flagMaxAge;

        /// <summary>
        /// Whether MaxAge is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when MaxAge was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMaxAge()
        {
            return _flagMaxAge;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class VerificationRequirement {\n");
            sb.Append("  Claims: ").Append(Claims).Append("\n");
            sb.Append("  Methods: ").Append(Methods).Append("\n");
            sb.Append("  Proofs: ").Append(Proofs).Append("\n");
            sb.Append("  MaxAge: ").Append(MaxAge).Append("\n");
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
