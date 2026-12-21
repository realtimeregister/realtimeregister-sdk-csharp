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
    /// A referenced object does not exist.
    /// </summary>
    [DataContract(Name = "ObjectDoesNotExist")]
    public partial class ObjectDoesNotExist : SrsError, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ObjectDoesNotExist" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ObjectDoesNotExist() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ObjectDoesNotExist" /> class.
        /// </summary>
        /// <param name="objectType">The type of object that does not exist (required).</param>
        /// <param name="identifier">The identifier of the object that does not exist (required).</param>
        /// <param name="type">The type of error (required) (by default the one value the api gives this type, when there is only one).</param>
        /// <param name="message">The textual error message (required).</param>
        public ObjectDoesNotExist(
            string objectType,
            string identifier,
            string message,
            string? type = default) : base(
            type: type,
            message: message)
        {
            // to ensure "objectType" is required (not null)
            if (objectType == null)
            {
                throw new ArgumentNullException(nameof(objectType), "ObjectDoesNotExist requires objectType");
            }
            this._ObjectType = objectType;
            this._flagObjectType = true;
            // to ensure "identifier" is required (not null)
            if (identifier == null)
            {
                throw new ArgumentNullException(nameof(identifier), "ObjectDoesNotExist requires identifier");
            }
            this._Identifier = identifier;
            this._flagIdentifier = true;
        }

        /// <summary>
        /// The type of object that does not exist
        /// </summary>
        [DataMember(Name = "objectType", IsRequired = true, EmitDefaultValue = true)]
        public string ObjectType
        {
            get{ return _ObjectType;}
            set
            {
                _ObjectType = value;
                _flagObjectType = true;
            }
        }
        private string _ObjectType;
        private bool _flagObjectType;

        /// <summary>
        /// Whether ObjectType is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ObjectType was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeObjectType()
        {
            return _flagObjectType;
        }
        /// <summary>
        /// The identifier of the object that does not exist
        /// </summary>
        [DataMember(Name = "identifier", IsRequired = true, EmitDefaultValue = true)]
        public string Identifier
        {
            get{ return _Identifier;}
            set
            {
                _Identifier = value;
                _flagIdentifier = true;
            }
        }
        private string _Identifier;
        private bool _flagIdentifier;

        /// <summary>
        /// Whether Identifier is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Identifier was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeIdentifier()
        {
            return _flagIdentifier;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ObjectDoesNotExist {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  ObjectType: ").Append(ObjectType).Append("\n");
            sb.Append("  Identifier: ").Append(Identifier).Append("\n");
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
