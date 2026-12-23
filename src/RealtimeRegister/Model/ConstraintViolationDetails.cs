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
    /// The request parameters did not meet validation. The violations list each field that failed.
    /// </summary>
    [DataContract(Name = "ConstraintViolationDetails")]
    public partial class ConstraintViolationDetails : SrsError, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConstraintViolationDetails" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ConstraintViolationDetails() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ConstraintViolationDetails" /> class.
        /// </summary>
        /// <param name="violations">List of constraint violations.</param>
        /// <param name="type">The type of error (required) (by default the one value the api gives this type, when there is only one).</param>
        /// <param name="message">The textual error message (required).</param>
        public ConstraintViolationDetails(
            string message,
            List<SrsConstraintViolation>? violations = default,
            string? type = default) : base(
            type: type,
            message: message)
        {
            this._Violations = violations;
            if (this.Violations != null)
            {
                this._flagViolations = true;
            }
        }

        /// <summary>
        /// List of constraint violations
        /// </summary>
        [DataMember(Name = "violations", EmitDefaultValue = false)]
        public List<SrsConstraintViolation>? Violations
        {
            get{ return _Violations;}
            set
            {
                _Violations = value;
                _flagViolations = true;
            }
        }
        private List<SrsConstraintViolation>? _Violations;
        private bool _flagViolations;

        /// <summary>
        /// Whether Violations is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Violations was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeViolations()
        {
            return _flagViolations;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ConstraintViolationDetails {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  Violations: ").Append(Violations).Append("\n");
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
