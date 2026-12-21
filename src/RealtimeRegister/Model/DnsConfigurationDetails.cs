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
using JsonSubTypes;
using System.ComponentModel.DataAnnotations;
using FileParameter = RealtimeRegister.Client.FileParameter;
using OpenAPIDateConverter = RealtimeRegister.Client.OpenAPIDateConverter;

namespace RealtimeRegister.Model
{
    /// <summary>
    /// The DNS records contain errors.
    /// </summary>
    [DataContract(Name = "DnsConfigurationDetails")]
    public partial class DnsConfigurationDetails : SrsError, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DnsConfigurationDetails" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected DnsConfigurationDetails() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="DnsConfigurationDetails" /> class.
        /// </summary>
        /// <param name="errors">DNS record errors, map of record index in request and the error(s) encounter in the record. The inner map contains the field(s) with the associated error message.</param>
        /// <param name="conflicts">DNS record conflicts, map of record index in request and the list of record indexes of conflicting records.</param>
        /// <param name="type">The type of error (required) (by default the one value the api gives this type, when there is only one).</param>
        /// <param name="message">The textual error message (required).</param>
        public DnsConfigurationDetails(
            string message,
            Dictionary<string, Dictionary<string, List<string>>>? errors = default,
            Dictionary<string, List<int>>? conflicts = default,
            string? type = default) : base(
            type: type,
            message: message)
        {
            this._Errors = errors;
            if (this.Errors != null)
            {
                this._flagErrors = true;
            }
            this._Conflicts = conflicts;
            if (this.Conflicts != null)
            {
                this._flagConflicts = true;
            }
        }

        /// <summary>
        /// DNS record errors, map of record index in request and the error(s) encounter in the record. The inner map contains the field(s) with the associated error message
        /// </summary>
        [DataMember(Name = "errors", EmitDefaultValue = false)]
        public Dictionary<string, Dictionary<string, List<string>>>? Errors
        {
            get{ return _Errors;}
            set
            {
                _Errors = value;
                _flagErrors = true;
            }
        }
        private Dictionary<string, Dictionary<string, List<string>>>? _Errors;
        private bool _flagErrors;

        /// <summary>
        /// Whether Errors is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Errors was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeErrors()
        {
            return _flagErrors;
        }
        /// <summary>
        /// DNS record conflicts, map of record index in request and the list of record indexes of conflicting records
        /// </summary>
        [DataMember(Name = "conflicts", EmitDefaultValue = false)]
        public Dictionary<string, List<int>>? Conflicts
        {
            get{ return _Conflicts;}
            set
            {
                _Conflicts = value;
                _flagConflicts = true;
            }
        }
        private Dictionary<string, List<int>>? _Conflicts;
        private bool _flagConflicts;

        /// <summary>
        /// Whether Conflicts is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Conflicts was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeConflicts()
        {
            return _flagConflicts;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class DnsConfigurationDetails {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  Errors: ").Append(Errors).Append("\n");
            sb.Append("  Conflicts: ").Append(Conflicts).Append("\n");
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
            return this.BaseValidate(validationContext);
        }

        /// <summary>
        /// To validate all properties of the instance
        /// </summary>
        /// <param name="validationContext">Validation context</param>
        /// <returns>Validation Result</returns>
        protected new IEnumerable<ValidationResult> BaseValidate(ValidationContext validationContext)
        {
            foreach (var x in base.BaseValidate(validationContext))
            {
                yield return x;
            }
            yield break;
        }
    }

}
