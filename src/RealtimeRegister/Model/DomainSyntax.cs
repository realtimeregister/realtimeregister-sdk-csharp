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
    /// Syntax restrictions on the domain name
    /// </summary>
    [DataContract(Name = "DomainSyntax")]
    public partial class DomainSyntax : IValidatableObject
    {

        /// <summary>
        /// The IDN standard the TLD applies
        /// </summary>

        [DataMember(Name = "idnType", EmitDefaultValue = true)]
        public IdnType? IdnType
        {
            get{ return _IdnType;}
            set
            {
                _IdnType = value;
                _flagIdnType = true;
            }
        }
        private IdnType? _IdnType;
        private bool _flagIdnType;

        /// <summary>
        /// Whether IdnType is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when IdnType was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeIdnType()
        {
            return _flagIdnType;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="DomainSyntax" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected DomainSyntax() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="DomainSyntax" /> class.
        /// </summary>
        /// <param name="minLength">The minimum length of the domain name (required).</param>
        /// <param name="maxLength">The maximum length of the domain name (required).</param>
        /// <param name="idnType">The IDN standard the TLD applies.</param>
        /// <param name="allowedCharacters">The characters allowed in the domain name.</param>
        /// <param name="languageCodes">The language codes supported by the TLD, keyed by language code.</param>
        /// <param name="idnSupport">Whether the TLD supports internationalized domain names (required).</param>
        public DomainSyntax(
            int minLength,
            int maxLength,
            bool idnSupport,
            IdnType? idnType = default,
            string? allowedCharacters = default,
            Dictionary<string, LanguageCode>? languageCodes = default)
        {
            this._MinLength = minLength;
            this._flagMinLength = true;
            this._MaxLength = maxLength;
            this._flagMaxLength = true;
            this._IdnSupport = idnSupport;
            this._flagIdnSupport = true;
            if (idnType != null)
            {
                this._IdnType = idnType.Value;
                this._flagIdnType = true;
            }
            this._AllowedCharacters = allowedCharacters;
            if (this.AllowedCharacters != null)
            {
                this._flagAllowedCharacters = true;
            }
            this._LanguageCodes = languageCodes;
            if (this.LanguageCodes != null)
            {
                this._flagLanguageCodes = true;
            }
        }

        /// <summary>
        /// The minimum length of the domain name
        /// </summary>
        [DataMember(Name = "minLength", IsRequired = true, EmitDefaultValue = true)]
        public int MinLength
        {
            get{ return _MinLength;}
            set
            {
                _MinLength = value;
                _flagMinLength = true;
            }
        }
        private int _MinLength;
        private bool _flagMinLength;

        /// <summary>
        /// Whether MinLength is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when MinLength was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMinLength()
        {
            return _flagMinLength;
        }
        /// <summary>
        /// The maximum length of the domain name
        /// </summary>
        [DataMember(Name = "maxLength", IsRequired = true, EmitDefaultValue = true)]
        public int MaxLength
        {
            get{ return _MaxLength;}
            set
            {
                _MaxLength = value;
                _flagMaxLength = true;
            }
        }
        private int _MaxLength;
        private bool _flagMaxLength;

        /// <summary>
        /// Whether MaxLength is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when MaxLength was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMaxLength()
        {
            return _flagMaxLength;
        }
        /// <summary>
        /// The characters allowed in the domain name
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
        /// The language codes supported by the TLD, keyed by language code
        /// </summary>
        [DataMember(Name = "languageCodes", EmitDefaultValue = false)]
        public Dictionary<string, LanguageCode>? LanguageCodes
        {
            get{ return _LanguageCodes;}
            set
            {
                _LanguageCodes = value;
                _flagLanguageCodes = true;
            }
        }
        private Dictionary<string, LanguageCode>? _LanguageCodes;
        private bool _flagLanguageCodes;

        /// <summary>
        /// Whether LanguageCodes is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when LanguageCodes was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLanguageCodes()
        {
            return _flagLanguageCodes;
        }
        /// <summary>
        /// Whether the TLD supports internationalized domain names
        /// </summary>
        [DataMember(Name = "idnSupport", IsRequired = true, EmitDefaultValue = true)]
        public bool IdnSupport
        {
            get{ return _IdnSupport;}
            set
            {
                _IdnSupport = value;
                _flagIdnSupport = true;
            }
        }
        private bool _IdnSupport;
        private bool _flagIdnSupport;

        /// <summary>
        /// Whether IdnSupport is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when IdnSupport was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeIdnSupport()
        {
            return _flagIdnSupport;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class DomainSyntax {\n");
            sb.Append("  MinLength: ").Append(MinLength).Append("\n");
            sb.Append("  MaxLength: ").Append(MaxLength).Append("\n");
            sb.Append("  IdnType: ").Append(IdnType).Append("\n");
            sb.Append("  AllowedCharacters: ").Append(AllowedCharacters).Append("\n");
            sb.Append("  LanguageCodes: ").Append(LanguageCodes).Append("\n");
            sb.Append("  IdnSupport: ").Append(IdnSupport).Append("\n");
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
