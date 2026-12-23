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
    /// The payload of a generic Notification with eventType ValidateContactEvent
    /// </summary>
    [DataContract(Name = "ValidateContactNotificationPayload")]
    public partial class ValidateContactNotificationPayload : NotificationPayload, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ValidateContactNotificationPayload" /> class.
        /// </summary>
        /// <param name="includedDomains">The domains that were pending the validation of the contact when it completed.</param>
        /// <param name="data">Additional data of the notification, by name.</param>
        public ValidateContactNotificationPayload(
            List<string>? includedDomains = default,
            Dictionary<string, string>? data = default) : base(
            data: data)
        {
            this._IncludedDomains = includedDomains;
            if (this.IncludedDomains != null)
            {
                this._flagIncludedDomains = true;
            }
        }

        /// <summary>
        /// The domains that were pending the validation of the contact when it completed
        /// </summary>
        [DataMember(Name = "includedDomains", EmitDefaultValue = false)]
        public List<string>? IncludedDomains
        {
            get{ return _IncludedDomains;}
            set
            {
                _IncludedDomains = value;
                _flagIncludedDomains = true;
            }
        }
        private List<string>? _IncludedDomains;
        private bool _flagIncludedDomains;

        /// <summary>
        /// Whether IncludedDomains is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when IncludedDomains was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeIncludedDomains()
        {
            return _flagIncludedDomains;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ValidateContactNotificationPayload {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  IncludedDomains: ").Append(IncludedDomains).Append("\n");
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
        protected IEnumerable<ValidationResult> BaseValidate(ValidationContext validationContext)
        {
            yield break;
        }
    }

}
