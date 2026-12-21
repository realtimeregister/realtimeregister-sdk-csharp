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
    /// Command to update registry-specific properties of a contact.
    /// </summary>
    [DataContract(Name = "UpdateContactRegistryPropertiesCommand")]
    public partial class UpdateContactRegistryPropertiesCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateContactRegistryPropertiesCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected UpdateContactRegistryPropertiesCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateContactRegistryPropertiesCommand" /> class.
        /// </summary>
        /// <param name="properties">Contact registry properties, map of property name and property value (required).</param>
        public UpdateContactRegistryPropertiesCommand(
            Dictionary<string, string> properties)
        {
            // to ensure "properties" is required (not null)
            if (properties == null)
            {
                throw new ArgumentNullException(nameof(properties), "UpdateContactRegistryPropertiesCommand requires properties");
            }
            this._Properties = properties;
            this._flagProperties = true;
        }

        /// <summary>
        /// Contact registry properties, map of property name and property value
        /// </summary>
        [DataMember(Name = "properties", IsRequired = true, EmitDefaultValue = true)]
        public Dictionary<string, string> Properties
        {
            get{ return _Properties;}
            set
            {
                _Properties = value;
                _flagProperties = true;
            }
        }
        private Dictionary<string, string> _Properties;
        private bool _flagProperties;

        /// <summary>
        /// Whether Properties is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Properties was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProperties()
        {
            return _flagProperties;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class UpdateContactRegistryPropertiesCommand {\n");
            sb.Append("  Properties: ").Append(Properties).Append("\n");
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
