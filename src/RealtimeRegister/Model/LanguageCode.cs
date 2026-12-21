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
    /// A language code supported by the TLD
    /// </summary>
    [DataContract(Name = "LanguageCode")]
    public partial class LanguageCode : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LanguageCode" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected LanguageCode() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="LanguageCode" /> class.
        /// </summary>
        /// <param name="name">The name of the language (required).</param>
        /// <param name="allowedCharacters">The characters allowed for this language.</param>
        public LanguageCode(
            string name,
            string? allowedCharacters = default)
        {
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name), "LanguageCode requires name");
            }
            this._Name = name;
            this._flagName = true;
            this._AllowedCharacters = allowedCharacters;
            if (this.AllowedCharacters != null)
            {
                this._flagAllowedCharacters = true;
            }
        }

        /// <summary>
        /// The name of the language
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
        /// The characters allowed for this language
        /// </summary>
        [DataMember(Name = "allowedCharacters", EmitDefaultValue = false)]
        public string? AllowedCharacters
        {
            get{ return _AllowedCharacters;}
            set
            {
                _AllowedCharacters = value;
                _flagAllowedCharacters = true;
            }
        }
        private string? _AllowedCharacters;
        private bool _flagAllowedCharacters;

        /// <summary>
        /// Whether AllowedCharacters is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AllowedCharacters was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAllowedCharacters()
        {
            return _flagAllowedCharacters;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class LanguageCode {\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  AllowedCharacters: ").Append(AllowedCharacters).Append("\n");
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
