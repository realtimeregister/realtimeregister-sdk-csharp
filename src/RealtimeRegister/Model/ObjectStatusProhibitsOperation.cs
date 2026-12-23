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
using JsonSubTypes;
using System.ComponentModel.DataAnnotations;
using FileParameter = RealtimeRegister.Client.FileParameter;
using OpenAPIDateConverter = RealtimeRegister.Client.OpenAPIDateConverter;

namespace RealtimeRegister.Model
{
    /// <summary>
    /// The status of the object prohibits the requested operation.
    /// </summary>
    [DataContract(Name = "ObjectStatusProhibitsOperation")]
    public partial class ObjectStatusProhibitsOperation : SrsError, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ObjectStatusProhibitsOperation" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ObjectStatusProhibitsOperation() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ObjectStatusProhibitsOperation" /> class.
        /// </summary>
        /// <param name="type">The type of error (required) (by default the one value the api gives this type, when there is only one).</param>
        /// <param name="message">The textual error message (required).</param>
        public ObjectStatusProhibitsOperation(
            string message,
            string? type = default) : base(
            type: type,
            message: message)
        {
        }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ObjectStatusProhibitsOperation {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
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
