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
    /// The API does not recognize a property in the request: the field does not exist, or its value has the wrong type.
    /// </summary>
    [DataContract(Name = "UnrecognizedPropertyDetails")]
    public partial class UnrecognizedPropertyDetails : SrsError, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UnrecognizedPropertyDetails" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected UnrecognizedPropertyDetails() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="UnrecognizedPropertyDetails" /> class.
        /// </summary>
        /// <param name="property">The name of the unrecognized property (required).</param>
        /// <param name="type">The type of error (required) (by default the one value the api gives this type, when there is only one).</param>
        /// <param name="message">The textual error message (required).</param>
        public UnrecognizedPropertyDetails(
            string property,
            string message,
            string? type = default) : base(
            type: type,
            message: message)
        {
            // to ensure "property" is required (not null)
            if (property == null)
            {
                throw new ArgumentNullException(nameof(property), "UnrecognizedPropertyDetails requires property");
            }
            this._Property = property;
            this._flagProperty = true;
        }

        /// <summary>
        /// The name of the unrecognized property
        /// </summary>
        [DataMember(Name = "property", IsRequired = true, EmitDefaultValue = true)]
        public string Property
        {
            get{ return _Property;}
            set
            {
                _Property = value;
                _flagProperty = true;
            }
        }
        private string _Property;
        private bool _flagProperty;

        /// <summary>
        /// Whether Property is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Property was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProperty()
        {
            return _flagProperty;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class UnrecognizedPropertyDetails {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  Property: ").Append(Property).Append("\n");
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
