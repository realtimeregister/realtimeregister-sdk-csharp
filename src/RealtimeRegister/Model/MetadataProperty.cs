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
    /// A registry specific contact property
    /// </summary>
    [DataContract(Name = "MetadataProperty")]
    public partial class MetadataProperty : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MetadataProperty" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected MetadataProperty() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="MetadataProperty" /> class.
        /// </summary>
        /// <param name="type">Data type of property, one of <c>String</c>, <c>Date</c> or <c>Integer</c> (required).</param>
        /// <param name="name">The name of the property (required).</param>
        /// <param name="label">The textual label for the property (required).</param>
        /// <param name="description">The textual description of the property (required).</param>
        /// <param name="mandatory">Whether or not the property is mandatory (required).</param>
        /// <param name="values">When restricted to a fixed set of values, a map of the allowed values with their textual description.</param>
        public MetadataProperty(
            string type,
            string name,
            string label,
            string description,
            bool mandatory,
            Dictionary<string, string>? values = default)
        {
            // to ensure "type" is required (not null)
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type), "MetadataProperty requires type");
            }
            this._Type = type;
            this._flagType = true;
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name), "MetadataProperty requires name");
            }
            this._Name = name;
            this._flagName = true;
            // to ensure "label" is required (not null)
            if (label == null)
            {
                throw new ArgumentNullException(nameof(label), "MetadataProperty requires label");
            }
            this._Label = label;
            this._flagLabel = true;
            // to ensure "description" is required (not null)
            if (description == null)
            {
                throw new ArgumentNullException(nameof(description), "MetadataProperty requires description");
            }
            this._Description = description;
            this._flagDescription = true;
            this._Mandatory = mandatory;
            this._flagMandatory = true;
            this._Values = values;
            if (this.Values != null)
            {
                this._flagValues = true;
            }
        }

        /// <summary>
        /// Data type of property, one of <c>String</c>, <c>Date</c> or <c>Integer</c>
        /// </summary>
        [DataMember(Name = "type", IsRequired = true, EmitDefaultValue = true)]
        public string Type
        {
            get{ return _Type;}
            set
            {
                _Type = value;
                _flagType = true;
            }
        }
        private string _Type;
        private bool _flagType;

        /// <summary>
        /// Whether Type is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Type was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeType()
        {
            return _flagType;
        }
        /// <summary>
        /// The name of the property
        /// </summary>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        public string Name
        {
            get{ return _Name;}
            set
            {
                _Name = value;
                _flagName = true;
            }
        }
        private string _Name;
        private bool _flagName;

        /// <summary>
        /// Whether Name is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Name was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeName()
        {
            return _flagName;
        }
        /// <summary>
        /// The textual label for the property
        /// </summary>
        [DataMember(Name = "label", IsRequired = true, EmitDefaultValue = true)]
        public string Label
        {
            get{ return _Label;}
            set
            {
                _Label = value;
                _flagLabel = true;
            }
        }
        private string _Label;
        private bool _flagLabel;

        /// <summary>
        /// Whether Label is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Label was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLabel()
        {
            return _flagLabel;
        }
        /// <summary>
        /// The textual description of the property
        /// </summary>
        [DataMember(Name = "description", IsRequired = true, EmitDefaultValue = true)]
        public string Description
        {
            get{ return _Description;}
            set
            {
                _Description = value;
                _flagDescription = true;
            }
        }
        private string _Description;
        private bool _flagDescription;

        /// <summary>
        /// Whether Description is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Description was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDescription()
        {
            return _flagDescription;
        }
        /// <summary>
        /// Whether or not the property is mandatory
        /// </summary>
        [DataMember(Name = "mandatory", IsRequired = true, EmitDefaultValue = true)]
        public bool Mandatory
        {
            get{ return _Mandatory;}
            set
            {
                _Mandatory = value;
                _flagMandatory = true;
            }
        }
        private bool _Mandatory;
        private bool _flagMandatory;

        /// <summary>
        /// Whether Mandatory is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Mandatory was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMandatory()
        {
            return _flagMandatory;
        }
        /// <summary>
        /// When restricted to a fixed set of values, a map of the allowed values with their textual description
        /// </summary>
        [DataMember(Name = "values", EmitDefaultValue = false)]
        public Dictionary<string, string>? Values
        {
            get{ return _Values;}
            set
            {
                _Values = value;
                _flagValues = true;
            }
        }
        private Dictionary<string, string>? _Values;
        private bool _flagValues;

        /// <summary>
        /// Whether Values is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Values was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeValues()
        {
            return _flagValues;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class MetadataProperty {\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Label: ").Append(Label).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  Mandatory: ").Append(Mandatory).Append("\n");
            sb.Append("  Values: ").Append(Values).Append("\n");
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
