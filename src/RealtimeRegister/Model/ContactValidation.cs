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
    /// A validation category the contact has validated
    /// </summary>
    [DataContract(Name = "ContactValidation")]
    public partial class ContactValidation : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ContactValidation" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ContactValidation() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ContactValidation" /> class.
        /// </summary>
        /// <param name="validatedOn">The date the contact has validated this category (required).</param>
        /// <param name="validatedBy">Who validated the category.</param>
        /// <param name="validatedFrom">The address the validation was performed from.</param>
        /// <param name="varVersion">The version of the category terms the contact has validated (required).</param>
        /// <param name="category">The validation category.</param>
        public ContactValidation(
            DateTime validatedOn,
            int varVersion,
            string? validatedBy = default,
            string? validatedFrom = default,
            string? category = default)
        {
            this._ValidatedOn = validatedOn;
            this._flagValidatedOn = true;
            this._VarVersion = varVersion;
            this._flagVarVersion = true;
            this._ValidatedBy = validatedBy;
            if (this.ValidatedBy != null)
            {
                this._flagValidatedBy = true;
            }
            this._ValidatedFrom = validatedFrom;
            if (this.ValidatedFrom != null)
            {
                this._flagValidatedFrom = true;
            }
            this._Category = category;
            if (this.Category != null)
            {
                this._flagCategory = true;
            }
        }

        /// <summary>
        /// The date the contact has validated this category
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "validatedOn", IsRequired = true, EmitDefaultValue = true)]
        public DateTime ValidatedOn
        {
            get{ return _ValidatedOn;}
            set
            {
                _ValidatedOn = value;
                _flagValidatedOn = true;
            }
        }
        private DateTime _ValidatedOn;
        private bool _flagValidatedOn;

        /// <summary>
        /// Whether ValidatedOn is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ValidatedOn was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeValidatedOn()
        {
            return _flagValidatedOn;
        }
        /// <summary>
        /// Who validated the category
        /// </summary>
        [DataMember(Name = "validatedBy", EmitDefaultValue = false)]
        public string? ValidatedBy
        {
            get{ return _ValidatedBy;}
            set
            {
                _ValidatedBy = value;
                _flagValidatedBy = true;
            }
        }
        private string? _ValidatedBy;
        private bool _flagValidatedBy;

        /// <summary>
        /// Whether ValidatedBy is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ValidatedBy was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeValidatedBy()
        {
            return _flagValidatedBy;
        }
        /// <summary>
        /// The address the validation was performed from
        /// </summary>
        [DataMember(Name = "validatedFrom", EmitDefaultValue = false)]
        public string? ValidatedFrom
        {
            get{ return _ValidatedFrom;}
            set
            {
                _ValidatedFrom = value;
                _flagValidatedFrom = true;
            }
        }
        private string? _ValidatedFrom;
        private bool _flagValidatedFrom;

        /// <summary>
        /// Whether ValidatedFrom is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ValidatedFrom was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeValidatedFrom()
        {
            return _flagValidatedFrom;
        }
        /// <summary>
        /// The version of the category terms the contact has validated
        /// </summary>
        [DataMember(Name = "version", IsRequired = true, EmitDefaultValue = true)]
        public int VarVersion
        {
            get{ return _VarVersion;}
            set
            {
                _VarVersion = value;
                _flagVarVersion = true;
            }
        }
        private int _VarVersion;
        private bool _flagVarVersion;

        /// <summary>
        /// Whether VarVersion is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when VarVersion was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeVarVersion()
        {
            return _flagVarVersion;
        }
        /// <summary>
        /// The validation category
        /// </summary>
        [DataMember(Name = "category", EmitDefaultValue = false)]
        public string? Category
        {
            get{ return _Category;}
            set
            {
                _Category = value;
                _flagCategory = true;
            }
        }
        private string? _Category;
        private bool _flagCategory;

        /// <summary>
        /// Whether Category is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Category was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCategory()
        {
            return _flagCategory;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ContactValidation {\n");
            sb.Append("  ValidatedOn: ").Append(ValidatedOn).Append("\n");
            sb.Append("  ValidatedBy: ").Append(ValidatedBy).Append("\n");
            sb.Append("  ValidatedFrom: ").Append(ValidatedFrom).Append("\n");
            sb.Append("  VarVersion: ").Append(VarVersion).Append("\n");
            sb.Append("  Category: ").Append(Category).Append("\n");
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
