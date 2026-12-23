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
    /// A country
    /// </summary>
    [DataContract(Name = "Country")]
    public partial class Country : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Country" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected Country() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="Country" /> class.
        /// </summary>
        /// <param name="postalCodePattern">The postal code validation regular expression pattern.</param>
        /// <param name="postalCodeExample">A example postal code.</param>
        /// <param name="code">The ISO 3166-1 alpha-2 country code (required).</param>
        /// <param name="name">The ISO 3166-1 english country name (required).</param>
        public Country(
            string code,
            string name,
            string? postalCodePattern = default,
            string? postalCodeExample = default)
        {
            // to ensure "code" is required (not null)
            if (code == null)
            {
                throw new ArgumentNullException(nameof(code), "Country requires code");
            }
            this._Code = code;
            this._flagCode = true;
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name), "Country requires name");
            }
            this._Name = name;
            this._flagName = true;
            this._PostalCodePattern = postalCodePattern;
            if (this.PostalCodePattern != null)
            {
                this._flagPostalCodePattern = true;
            }
            this._PostalCodeExample = postalCodeExample;
            if (this.PostalCodeExample != null)
            {
                this._flagPostalCodeExample = true;
            }
        }

        /// <summary>
        /// The postal code validation regular expression pattern
        /// </summary>
        [DataMember(Name = "postalCodePattern", EmitDefaultValue = false)]
        public string? PostalCodePattern
        {
            get{ return _PostalCodePattern;}
            set
            {
                _PostalCodePattern = value;
                _flagPostalCodePattern = true;
            }
        }
        private string? _PostalCodePattern;
        private bool _flagPostalCodePattern;

        /// <summary>
        /// Whether PostalCodePattern is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PostalCodePattern was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePostalCodePattern()
        {
            return _flagPostalCodePattern;
        }
        /// <summary>
        /// A example postal code
        /// </summary>
        [DataMember(Name = "postalCodeExample", EmitDefaultValue = false)]
        public string? PostalCodeExample
        {
            get{ return _PostalCodeExample;}
            set
            {
                _PostalCodeExample = value;
                _flagPostalCodeExample = true;
            }
        }
        private string? _PostalCodeExample;
        private bool _flagPostalCodeExample;

        /// <summary>
        /// Whether PostalCodeExample is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PostalCodeExample was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePostalCodeExample()
        {
            return _flagPostalCodeExample;
        }
        /// <summary>
        /// The ISO 3166-1 alpha-2 country code
        /// </summary>
        [DataMember(Name = "code", IsRequired = true, EmitDefaultValue = true)]
        public string Code
        {
            get{ return _Code;}
            set
            {
                _Code = value;
                _flagCode = true;
            }
        }
        private string _Code;
        private bool _flagCode;

        /// <summary>
        /// Whether Code is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Code was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCode()
        {
            return _flagCode;
        }
        /// <summary>
        /// The ISO 3166-1 english country name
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class Country {\n");
            sb.Append("  PostalCodePattern: ").Append(PostalCodePattern).Append("\n");
            sb.Append("  PostalCodeExample: ").Append(PostalCodeExample).Append("\n");
            sb.Append("  Code: ").Append(Code).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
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
            // Code (string) maxLength
            if (this.Code != null && this.Code.Length > 2)
            {
                yield return new ValidationResult("Invalid value for Code, length must be less than 2.", new [] { "Code" });
            }

            // Code (string) minLength
            if (this.Code != null && this.Code.Length < 2)
            {
                yield return new ValidationResult("Invalid value for Code, length must be greater than 2.", new [] { "Code" });
            }

            yield break;
        }
    }

}
