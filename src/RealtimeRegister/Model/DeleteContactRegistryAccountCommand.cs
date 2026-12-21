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
    /// The command of a registry-contact delete process.
    /// </summary>
    [DataContract(Name = "DeleteContactRegistryAccountCommand")]
    public partial class DeleteContactRegistryAccountCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteContactRegistryAccountCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected DeleteContactRegistryAccountCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteContactRegistryAccountCommand" /> class.
        /// </summary>
        /// <param name="registry">registry (required).</param>
        /// <param name="registryAccount">registryAccount (required).</param>
        /// <param name="registryAccountContactId">registryAccountContactId (required).</param>
        public DeleteContactRegistryAccountCommand(
            string registry,
            string registryAccount,
            string registryAccountContactId)
        {
            // to ensure "registry" is required (not null)
            if (registry == null)
            {
                throw new ArgumentNullException(nameof(registry), "DeleteContactRegistryAccountCommand requires registry");
            }
            this._Registry = registry;
            this._flagRegistry = true;
            // to ensure "registryAccount" is required (not null)
            if (registryAccount == null)
            {
                throw new ArgumentNullException(nameof(registryAccount), "DeleteContactRegistryAccountCommand requires registryAccount");
            }
            this._RegistryAccount = registryAccount;
            this._flagRegistryAccount = true;
            // to ensure "registryAccountContactId" is required (not null)
            if (registryAccountContactId == null)
            {
                throw new ArgumentNullException(nameof(registryAccountContactId), "DeleteContactRegistryAccountCommand requires registryAccountContactId");
            }
            this._RegistryAccountContactId = registryAccountContactId;
            this._flagRegistryAccountContactId = true;
        }

        /// <summary>
        /// Gets or Sets Registry
        /// </summary>
        [DataMember(Name = "registry", IsRequired = true, EmitDefaultValue = true)]
        public string Registry
        {
            get{ return _Registry;}
            set
            {
                _Registry = value;
                _flagRegistry = true;
            }
        }
        private string _Registry;
        private bool _flagRegistry;

        /// <summary>
        /// Whether Registry is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Registry was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistry()
        {
            return _flagRegistry;
        }
        /// <summary>
        /// Gets or Sets RegistryAccount
        /// </summary>
        [DataMember(Name = "registryAccount", IsRequired = true, EmitDefaultValue = true)]
        public string RegistryAccount
        {
            get{ return _RegistryAccount;}
            set
            {
                _RegistryAccount = value;
                _flagRegistryAccount = true;
            }
        }
        private string _RegistryAccount;
        private bool _flagRegistryAccount;

        /// <summary>
        /// Whether RegistryAccount is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RegistryAccount was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistryAccount()
        {
            return _flagRegistryAccount;
        }
        /// <summary>
        /// Gets or Sets RegistryAccountContactId
        /// </summary>
        [DataMember(Name = "registryAccountContactId", IsRequired = true, EmitDefaultValue = true)]
        public string RegistryAccountContactId
        {
            get{ return _RegistryAccountContactId;}
            set
            {
                _RegistryAccountContactId = value;
                _flagRegistryAccountContactId = true;
            }
        }
        private string _RegistryAccountContactId;
        private bool _flagRegistryAccountContactId;

        /// <summary>
        /// Whether RegistryAccountContactId is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RegistryAccountContactId was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistryAccountContactId()
        {
            return _flagRegistryAccountContactId;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class DeleteContactRegistryAccountCommand {\n");
            sb.Append("  Registry: ").Append(Registry).Append("\n");
            sb.Append("  RegistryAccount: ").Append(RegistryAccount).Append("\n");
            sb.Append("  RegistryAccountContactId: ").Append(RegistryAccountContactId).Append("\n");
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
