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
    /// A validated category
    /// </summary>
    [DataContract(Name = "ContactValidationCommand")]
    public partial class ContactValidationCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ContactValidationCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ContactValidationCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ContactValidationCommand" /> class.
        /// </summary>
        /// <param name="category">The validated category (required).</param>
        /// <param name="termsVersion">The version of the terms presented to the end user during validation (required).</param>
        /// <param name="validatedOn">The date contact data was validated, defaults to current date and time.</param>
        /// <param name="validatedBy">The IP address of the client used to validate the contact (required).</param>
        public ContactValidationCommand(
            string category,
            int termsVersion,
            string validatedBy,
            DateTime? validatedOn = default)
        {
            // to ensure "category" is required (not null)
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category), "ContactValidationCommand requires category");
            }
            this._Category = category;
            this._flagCategory = true;
            this._TermsVersion = termsVersion;
            this._flagTermsVersion = true;
            // to ensure "validatedBy" is required (not null)
            if (validatedBy == null)
            {
                throw new ArgumentNullException(nameof(validatedBy), "ContactValidationCommand requires validatedBy");
            }
            this._ValidatedBy = validatedBy;
            this._flagValidatedBy = true;
            if (validatedOn != null)
            {
                this._ValidatedOn = validatedOn.Value;
                this._flagValidatedOn = true;
            }
        }

        /// <summary>
        /// The validated category
        /// </summary>
        [DataMember(Name = "category", IsRequired = true, EmitDefaultValue = true)]
        public string Category
        {
            get{ return _Category;}
            set
            {
                _Category = value;
                _flagCategory = true;
            }
        }
        private string _Category;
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
        /// The version of the terms presented to the end user during validation
        /// </summary>
        [DataMember(Name = "termsVersion", IsRequired = true, EmitDefaultValue = true)]
        public int TermsVersion
        {
            get{ return _TermsVersion;}
            set
            {
                _TermsVersion = value;
                _flagTermsVersion = true;
            }
        }
        private int _TermsVersion;
        private bool _flagTermsVersion;

        /// <summary>
        /// Whether TermsVersion is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when TermsVersion was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTermsVersion()
        {
            return _flagTermsVersion;
        }
        /// <summary>
        /// The date contact data was validated, defaults to current date and time
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "validatedOn", EmitDefaultValue = true)]
        public DateTime? ValidatedOn
        {
            get{ return _ValidatedOn;}
            set
            {
                _ValidatedOn = value;
                _flagValidatedOn = true;
            }
        }
        private DateTime? _ValidatedOn;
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
        /// The IP address of the client used to validate the contact
        /// </summary>
        [DataMember(Name = "validatedBy", IsRequired = true, EmitDefaultValue = true)]
        public string ValidatedBy
        {
            get{ return _ValidatedBy;}
            set
            {
                _ValidatedBy = value;
                _flagValidatedBy = true;
            }
        }
        private string _ValidatedBy;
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ContactValidationCommand {\n");
            sb.Append("  Category: ").Append(Category).Append("\n");
            sb.Append("  TermsVersion: ").Append(TermsVersion).Append("\n");
            sb.Append("  ValidatedOn: ").Append(ValidatedOn).Append("\n");
            sb.Append("  ValidatedBy: ").Append(ValidatedBy).Append("\n");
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
