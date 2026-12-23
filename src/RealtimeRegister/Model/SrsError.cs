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
    /// Base type for all API error responses, discriminated by the 'type' field
    /// </summary>
    [DataContract(Name = "SrsError")]
    [JsonConverter(typeof(JsonSubtypes), "Type")]
    [JsonSubtypes.KnownSubType(typeof(AuthcodeInvalidDetails), "AuthcodeInvalidError")]
    [JsonSubtypes.KnownSubType(typeof(BillableAcknowledgmentNeededDetails), "BillableAcknowledgmentNeededException")]
    [JsonSubtypes.KnownSubType(typeof(ConstraintViolationDetails), "ConstraintViolationException")]
    [JsonSubtypes.KnownSubType(typeof(ContactUpdateValidationDetails), "ContactUpdateValidationError")]
    [JsonSubtypes.KnownSubType(typeof(DepositTooSmallDetails), "DepositTooSmallException")]
    [JsonSubtypes.KnownSubType(typeof(DnsConfigurationDetails), "DnsConfigurationException")]
    [JsonSubtypes.KnownSubType(typeof(InsufficientCreditDetails), "InsufficientCreditException")]
    [JsonSubtypes.KnownSubType(typeof(InternalSRSDetails), "InternalSRSError")]
    [JsonSubtypes.KnownSubType(typeof(InvalidCSRDetails), "InvalidCSRException")]
    [JsonSubtypes.KnownSubType(typeof(InvalidMessage), "InvalidMessage")]
    [JsonSubtypes.KnownSubType(typeof(NoContractDetails), "NoContractException")]
    [JsonSubtypes.KnownSubType(typeof(ObjectDoesNotExist), "ObjectDoesNotExist")]
    [JsonSubtypes.KnownSubType(typeof(ObjectExists), "ObjectExists")]
    [JsonSubtypes.KnownSubType(typeof(ObjectStatusProhibitsOperation), "ObjectStatusProhibitsOperation")]
    [JsonSubtypes.KnownSubType(typeof(ProcessDetails), "ProcessError")]
    [JsonSubtypes.KnownSubType(typeof(ProcessStatusProhibitsResume), "ProcessStatusProhibitsResume")]
    [JsonSubtypes.KnownSubType(typeof(ProviderConnectionDetails), "ProviderConnectionError")]
    [JsonSubtypes.KnownSubType(typeof(ProviderUnavailable), "ProviderUnavailable")]
    [JsonSubtypes.KnownSubType(typeof(UnrecognizedPropertyDetails), "UnrecognizedPropertyException")]
    [JsonSubtypes.KnownSubType(typeof(UnsupportedTld), "UnsupportedTld")]
    [JsonSubtypes.KnownSubType(typeof(ValidationDetails), "ValidationError")]
    public partial class SrsError : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SrsError" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected SrsError() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="SrsError" /> class.
        /// </summary>
        /// <param name="type">The type of error (required).</param>
        /// <param name="message">The textual error message (required).</param>
        public SrsError(
            string message,
            string? type = default)
        {
            // the wire value of the type being built, when the caller passed none and there is one
            type ??= RealtimeRegister.Client.Discriminator.ValueOf(GetType());
            // to ensure "type" is required (not null)
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type), "SrsError requires type");
            }
            this._Type = type;
            this._flagType = true;
            // to ensure "message" is required (not null)
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message), "SrsError requires message");
            }
            this._Message = message;
            this._flagMessage = true;
        }

        /// <summary>
        /// The type of error
        /// </summary>
        [DataMember(Name = "type", IsRequired = true, EmitDefaultValue = true)]
        public string Type
        {
            get{ return _Type;}
            set
            {
                _Type = value;
                _flagType = true;
            }
        }
        private string _Type;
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
        /// The textual error message
        /// </summary>
        [DataMember(Name = "message", IsRequired = true, EmitDefaultValue = true)]
        public string Message
        {
            get{ return _Message;}
            set
            {
                _Message = value;
                _flagMessage = true;
            }
        }
        private string _Message;
        private bool _flagMessage;

        /// <summary>
        /// Whether Message is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Message was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMessage()
        {
            return _flagMessage;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SrsError {\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Message: ").Append(Message).Append("\n");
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
