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
    /// The payload of a ProviderNotification
    /// </summary>
    [DataContract(Name = "ProviderNotificationPayload")]
    public partial class ProviderNotificationPayload : NotificationPayload, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Type
        /// </summary>

        [DataMember(Name = "type", EmitDefaultValue = true)]
        public ProviderNotificationObjectType? Type
        {
            get{ return _Type;}
            set
            {
                _Type = value;
                _flagType = true;
            }
        }
        private ProviderNotificationObjectType? _Type;
        private bool _flagType;

        /// <summary>
        /// Whether Type is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Type was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeType()
        {
            return _flagType;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderNotificationPayload" /> class.
        /// </summary>
        /// <param name="identifier">The identifier of the object: domain name, host name or contact handle.</param>
        /// <param name="type">type.</param>
        /// <param name="data">Additional data of the notification, by name.</param>
        public ProviderNotificationPayload(
            string? identifier = default,
            ProviderNotificationObjectType? type = default,
            Dictionary<string, string>? data = default) : base(
            data: data)
        {
            this._Identifier = identifier;
            if (this.Identifier != null)
            {
                this._flagIdentifier = true;
            }
            if (type != null)
            {
                this._Type = type.Value;
                this._flagType = true;
            }
        }

        /// <summary>
        /// The identifier of the object: domain name, host name or contact handle
        /// </summary>
        [DataMember(Name = "identifier", EmitDefaultValue = false)]
        public string? Identifier
        {
            get{ return _Identifier;}
            set
            {
                _Identifier = value;
                _flagIdentifier = true;
            }
        }
        private string? _Identifier;
        private bool _flagIdentifier;

        /// <summary>
        /// Whether Identifier is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Identifier was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeIdentifier()
        {
            return _flagIdentifier;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ProviderNotificationPayload {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  Identifier: ").Append(Identifier).Append("\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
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
