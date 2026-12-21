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
    /// Terms and conditions for a validation category
    /// </summary>
    [DataContract(Name = "ValidationTerms")]
    public partial class ValidationTerms : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationTerms" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ValidationTerms() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationTerms" /> class.
        /// </summary>
        /// <param name="varVersion">The version of the terms and conditions (required).</param>
        /// <param name="validUntil">Expiry date of the terms and conditions.</param>
        /// <param name="terms">The content of the terms and conditions (required).</param>
        public ValidationTerms(
            int varVersion,
            string terms,
            DateTime? validUntil = default)
        {
            this._VarVersion = varVersion;
            this._flagVarVersion = true;
            // to ensure "terms" is required (not null)
            if (terms == null)
            {
                throw new ArgumentNullException(nameof(terms), "ValidationTerms requires terms");
            }
            this._Terms = terms;
            this._flagTerms = true;
            if (validUntil != null)
            {
                this._ValidUntil = validUntil.Value;
                this._flagValidUntil = true;
            }
        }

        /// <summary>
        /// The version of the terms and conditions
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
        /// Expiry date of the terms and conditions
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "validUntil", EmitDefaultValue = true)]
        public DateTime? ValidUntil
        {
            get{ return _ValidUntil;}
            set
            {
                _ValidUntil = value;
                _flagValidUntil = true;
            }
        }
        private DateTime? _ValidUntil;
        private bool _flagValidUntil;

        /// <summary>
        /// Whether ValidUntil is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ValidUntil was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeValidUntil()
        {
            return _flagValidUntil;
        }
        /// <summary>
        /// The content of the terms and conditions
        /// </summary>
        [DataMember(Name = "terms", IsRequired = true, EmitDefaultValue = true)]
        public string Terms
        {
            get{ return _Terms;}
            set
            {
                _Terms = value;
                _flagTerms = true;
            }
        }
        private string _Terms;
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ValidationTerms {\n");
            sb.Append("  VarVersion: ").Append(VarVersion).Append("\n");
            sb.Append("  ValidUntil: ").Append(ValidUntil).Append("\n");
            sb.Append("  Terms: ").Append(Terms).Append("\n");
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
