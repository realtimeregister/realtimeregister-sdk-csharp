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
    /// The command of a notificationRule update process.
    /// </summary>
    [DataContract(Name = "UpdateNotificationRuleCommand")]
    public partial class UpdateNotificationRuleCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateNotificationRuleCommand" /> class.
        /// </summary>
        /// <param name="methods">methods.</param>
        public UpdateNotificationRuleCommand(
            List<UpdateNotificationRuleCommandMethod>? methods = default)
        {
            this._Methods = methods;
            if (this.Methods != null)
            {
                this._flagMethods = true;
            }
        }

        /// <summary>
        /// Gets or Sets Methods
        /// </summary>
        [DataMember(Name = "methods", EmitDefaultValue = false)]
        public List<UpdateNotificationRuleCommandMethod>? Methods
        {
            get{ return _Methods;}
            set
            {
                _Methods = value;
                _flagMethods = true;
            }
        }
        private List<UpdateNotificationRuleCommandMethod>? _Methods;
        private bool _flagMethods;

        /// <summary>
        /// Whether Methods is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Methods was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMethods()
        {
            return _flagMethods;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class UpdateNotificationRuleCommand {\n");
            sb.Append("  Methods: ").Append(Methods).Append("\n");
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
