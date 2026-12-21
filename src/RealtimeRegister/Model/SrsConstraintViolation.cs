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
    /// A single constraint violation within a validation error.
    /// </summary>
    [DataContract(Name = "SrsConstraintViolation")]
    public partial class SrsConstraintViolation : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SrsConstraintViolation" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected SrsConstraintViolation() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="SrsConstraintViolation" /> class.
        /// </summary>
        /// <param name="message">The violation message (required).</param>
        /// <param name="field">The field with a violation (required).</param>
        /// <param name="value">The value of the field with a violation.</param>
        public SrsConstraintViolation(
            string message,
            string field,
            Object? value = default)
        {
            // to ensure "message" is required (not null)
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message), "SrsConstraintViolation requires message");
            }
            this._Message = message;
            this._flagMessage = true;
            // to ensure "field" is required (not null)
            if (field == null)
            {
                throw new ArgumentNullException(nameof(field), "SrsConstraintViolation requires field");
            }
            this._Field = field;
            this._flagField = true;
            this._Value = value;
            if (this.Value != null)
            {
                this._flagValue = true;
            }
        }

        /// <summary>
        /// The violation message
        /// </summary>
        [DataMember(Name = "message", IsRequired = true, EmitDefaultValue = true)]
        public string Message
        {
            get{ return _Message;}
            set
            {
                _Message = value;
                _flagMessage = true;
            }
        }
        private string _Message;
        private bool _flagMessage;

        /// <summary>
        /// Whether Message is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Message was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMessage()
        {
            return _flagMessage;
        }
        /// <summary>
        /// The field with a violation
        /// </summary>
        [DataMember(Name = "field", IsRequired = true, EmitDefaultValue = true)]
        public string Field
        {
            get{ return _Field;}
            set
            {
                _Field = value;
                _flagField = true;
            }
        }
        private string _Field;
        private bool _flagField;

        /// <summary>
        /// Whether Field is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Field was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeField()
        {
            return _flagField;
        }
        /// <summary>
        /// The value of the field with a violation
        /// </summary>
        [DataMember(Name = "value", EmitDefaultValue = true)]
        public Object? Value
        {
            get{ return _Value;}
            set
            {
                _Value = value;
                _flagValue = true;
            }
        }
        private Object? _Value;
        private bool _flagValue;

        /// <summary>
        /// Whether Value is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Value was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeValue()
        {
            return _flagValue;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SrsConstraintViolation {\n");
            sb.Append("  Message: ").Append(Message).Append("\n");
            sb.Append("  Field: ").Append(Field).Append("\n");
            sb.Append("  Value: ").Append(Value).Append("\n");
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
