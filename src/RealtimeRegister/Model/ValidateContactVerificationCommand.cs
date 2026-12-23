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
    /// A verification to request for the contact
    /// </summary>
    [DataContract(Name = "ValidateContactVerificationCommand")]
    public partial class ValidateContactVerificationCommand : IValidatableObject
    {

        /// <summary>
        /// The claim to verify
        /// </summary>

        [DataMember(Name = "claim", IsRequired = true, EmitDefaultValue = true)]
        public ContactVerificationClaim Claim
        {
            get{ return _Claim;}
            set
            {
                _Claim = value;
                _flagClaim = true;
            }
        }
        private ContactVerificationClaim _Claim;
        private bool _flagClaim;

        /// <summary>
        /// Whether Claim is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Claim was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeClaim()
        {
            return _flagClaim;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="ValidateContactVerificationCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ValidateContactVerificationCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ValidateContactVerificationCommand" /> class.
        /// </summary>
        /// <param name="claim">The claim to verify (required).</param>
        public ValidateContactVerificationCommand(
            ContactVerificationClaim claim)
        {
            this._Claim = claim;
            this._flagClaim = true;
        }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ValidateContactVerificationCommand {\n");
            sb.Append("  Claim: ").Append(Claim).Append("\n");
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
