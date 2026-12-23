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
    /// The result of a request that can succeed with a warning
    /// </summary>
    [DataContract(Name = "WarningResponse")]
    public partial class WarningResponse : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WarningResponse" /> class.
        /// </summary>
        /// <param name="warning">The warning the request succeeded with, absent when there is none.</param>
        public WarningResponse(
            string? warning = default)
        {
            this._Warning = warning;
            if (this.Warning != null)
            {
                this._flagWarning = true;
            }
        }

        /// <summary>
        /// The warning the request succeeded with, absent when there is none
        /// </summary>
        [DataMember(Name = "warning", EmitDefaultValue = false)]
        public string? Warning
        {
            get{ return _Warning;}
            set
            {
                _Warning = value;
                _flagWarning = true;
            }
        }
        private string? _Warning;
        private bool _flagWarning;

        /// <summary>
        /// Whether Warning is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Warning was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeWarning()
        {
            return _flagWarning;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class WarningResponse {\n");
            sb.Append("  Warning: ").Append(Warning).Append("\n");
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
