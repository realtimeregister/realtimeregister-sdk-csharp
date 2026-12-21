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
    /// <para>A contact validation category</para><para>The shape a <c>fields</c> selection answers with: ValidationCategory with every property optional. Only the guarantee differs - the properties, their types and their documentation are the same. Ask without <c>fields</c> to get a full ValidationCategory and its guarantees back.</para>
    /// </summary>
    [DataContract(Name = "SparseValidationCategory")]
    public partial class SparseValidationCategory : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SparseValidationCategory" /> class.
        /// </summary>
        /// <param name="name">The validation category name.</param>
        /// <param name="description">The description of the validation category.</param>
        /// <param name="fields">The contact fields which have to be validated, left out for a category that only requires accepting its terms.</param>
        /// <param name="terms">The terms and conditions for the validation category.</param>
        /// <param name="maxAge">The maximum age of a validation in days, after which the contact has to be validated again.</param>
        public SparseValidationCategory(
            string? name = default,
            string? description = default,
            List<string>? fields = default,
            List<ValidationTerms>? terms = default,
            int? maxAge = default)
        {
            this._Name = name;
            if (this.Name != null)
            {
                this._flagName = true;
            }
            this._Description = description;
            if (this.Description != null)
            {
                this._flagDescription = true;
            }
            this._Fields = fields;
            if (this.Fields != null)
            {
                this._flagFields = true;
            }
            this._Terms = terms;
            if (this.Terms != null)
            {
                this._flagTerms = true;
            }
            if (maxAge != null)
            {
                this._MaxAge = maxAge.Value;
                this._flagMaxAge = true;
            }
        }

        /// <summary>
        /// The validation category name
        /// </summary>
        [DataMember(Name = "name", EmitDefaultValue = false)]
        public string? Name
        {
            get{ return _Name;}
            set
            {
                _Name = value;
                _flagName = true;
            }
        }
        private string? _Name;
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
        /// The description of the validation category
        /// </summary>
        [DataMember(Name = "description", EmitDefaultValue = false)]
        public string? Description
        {
            get{ return _Description;}
            set
            {
                _Description = value;
                _flagDescription = true;
            }
        }
        private string? _Description;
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
        /// The contact fields which have to be validated, left out for a category that only requires accepting its terms
        /// </summary>
        [DataMember(Name = "fields", EmitDefaultValue = false)]
        public List<string>? Fields
        {
            get{ return _Fields;}
            set
            {
                _Fields = value;
                _flagFields = true;
            }
        }
        private List<string>? _Fields;
        private bool _flagFields;

        /// <summary>
        /// Whether Fields is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Fields was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeFields()
        {
            return _flagFields;
        }
        /// <summary>
        /// The terms and conditions for the validation category
        /// </summary>
        [DataMember(Name = "terms", EmitDefaultValue = false)]
        public List<ValidationTerms>? Terms
        {
            get{ return _Terms;}
            set
            {
                _Terms = value;
                _flagTerms = true;
            }
        }
        private List<ValidationTerms>? _Terms;
        private bool _flagTerms;

        /// <summary>
        /// Whether Terms is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Terms was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTerms()
        {
            return _flagTerms;
        }
        /// <summary>
        /// The maximum age of a validation in days, after which the contact has to be validated again
        /// </summary>
        [DataMember(Name = "maxAge", EmitDefaultValue = true)]
        public int? MaxAge
        {
            get{ return _MaxAge;}
            set
            {
                _MaxAge = value;
                _flagMaxAge = true;
            }
        }
        private int? _MaxAge;
        private bool _flagMaxAge;

        /// <summary>
        /// Whether MaxAge is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when MaxAge was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMaxAge()
        {
            return _flagMaxAge;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SparseValidationCategory {\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  Fields: ").Append(Fields).Append("\n");
            sb.Append("  Terms: ").Append(Terms).Append("\n");
            sb.Append("  MaxAge: ").Append(MaxAge).Append("\n");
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
