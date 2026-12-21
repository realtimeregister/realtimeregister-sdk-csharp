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
    /// Command to push a domain transfer to another registrar.
    /// </summary>
    [DataContract(Name = "PushTransferDomainCommand")]
    public partial class PushTransferDomainCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PushTransferDomainCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected PushTransferDomainCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="PushTransferDomainCommand" /> class.
        /// </summary>
        /// <param name="recipient">The recipient registrar of the domain (required).</param>
        public PushTransferDomainCommand(
            string recipient)
        {
            // to ensure "recipient" is required (not null)
            if (recipient == null)
            {
                throw new ArgumentNullException(nameof(recipient), "PushTransferDomainCommand requires recipient");
            }
            this._Recipient = recipient;
            this._flagRecipient = true;
        }

        /// <summary>
        /// The recipient registrar of the domain
        /// </summary>
        [DataMember(Name = "recipient", IsRequired = true, EmitDefaultValue = true)]
        public string Recipient
        {
            get{ return _Recipient;}
            set
            {
                _Recipient = value;
                _flagRecipient = true;
            }
        }
        private string _Recipient;
        private bool _flagRecipient;

        /// <summary>
        /// Whether Recipient is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Recipient was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRecipient()
        {
            return _flagRecipient;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class PushTransferDomainCommand {\n");
            sb.Append("  Recipient: ").Append(Recipient).Append("\n");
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
