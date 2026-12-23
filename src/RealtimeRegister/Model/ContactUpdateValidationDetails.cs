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
    /// Constraints of one or more providers that use the contact do not allow the update.
    /// </summary>
    [DataContract(Name = "ContactUpdateValidationDetails")]
    public partial class ContactUpdateValidationDetails : SrsError, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ContactUpdateValidationDetails" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ContactUpdateValidationDetails() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ContactUpdateValidationDetails" /> class.
        /// </summary>
        /// <param name="errors">Contact update errors, map of provider name and error message from that provider (required).</param>
        /// <param name="type">The type of error (required) (by default the one value the api gives this type, when there is only one).</param>
        /// <param name="message">The textual error message (required).</param>
        public ContactUpdateValidationDetails(
            Dictionary<string, string> errors,
            string message,
            string? type = default) : base(
            type: type,
            message: message)
        {
            // to ensure "errors" is required (not null)
            if (errors == null)
            {
                throw new ArgumentNullException(nameof(errors), "ContactUpdateValidationDetails requires errors");
            }
            this._Errors = errors;
            this._flagErrors = true;
        }

        /// <summary>
        /// Contact update errors, map of provider name and error message from that provider
        /// </summary>
        [DataMember(Name = "errors", IsRequired = true, EmitDefaultValue = true)]
        public Dictionary<string, string> Errors
        {
            get{ return _Errors;}
            set
            {
                _Errors = value;
                _flagErrors = true;
            }
        }
        private Dictionary<string, string> _Errors;
        private bool _flagErrors;

        /// <summary>
        /// Whether Errors is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Errors was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeErrors()
        {
            return _flagErrors;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ContactUpdateValidationDetails {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  Errors: ").Append(Errors).Append("\n");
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
