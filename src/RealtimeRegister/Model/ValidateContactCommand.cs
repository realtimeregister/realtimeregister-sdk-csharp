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
    /// Command to validate a contact.
    /// </summary>
    [DataContract(Name = "ValidateContactCommand")]
    public partial class ValidateContactCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ValidateContactCommand" /> class.
        /// </summary>
        /// <param name="categories">List of categories to validate, may be omitted when verifications are given.</param>
        /// <param name="verifications">List of verifications to request, may be omitted when categories are given.</param>
        public ValidateContactCommand(
            List<string>? categories = default,
            List<ValidateContactVerificationCommand>? verifications = default)
        {
            this._Categories = categories;
            if (this.Categories != null)
            {
                this._flagCategories = true;
            }
            this._Verifications = verifications;
            if (this.Verifications != null)
            {
                this._flagVerifications = true;
            }
        }

        /// <summary>
        /// List of categories to validate, may be omitted when verifications are given
        /// </summary>
        [DataMember(Name = "categories", EmitDefaultValue = false)]
        public List<string>? Categories
        {
            get{ return _Categories;}
            set
            {
                _Categories = value;
                _flagCategories = true;
            }
        }
        private List<string>? _Categories;
        private bool _flagCategories;

        /// <summary>
        /// Whether Categories is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Categories was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCategories()
        {
            return _flagCategories;
        }
        /// <summary>
        /// List of verifications to request, may be omitted when categories are given
        /// </summary>
        [DataMember(Name = "verifications", EmitDefaultValue = false)]
        public List<ValidateContactVerificationCommand>? Verifications
        {
            get{ return _Verifications;}
            set
            {
                _Verifications = value;
                _flagVerifications = true;
            }
        }
        private List<ValidateContactVerificationCommand>? _Verifications;
        private bool _flagVerifications;

        /// <summary>
        /// Whether Verifications is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Verifications was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeVerifications()
        {
            return _flagVerifications;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ValidateContactCommand {\n");
            sb.Append("  Categories: ").Append(Categories).Append("\n");
            sb.Append("  Verifications: ").Append(Verifications).Append("\n");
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
