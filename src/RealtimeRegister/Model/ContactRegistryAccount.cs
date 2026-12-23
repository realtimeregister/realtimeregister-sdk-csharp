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
    /// The contact object at a registry
    /// </summary>
    [DataContract(Name = "ContactRegistryAccount")]
    public partial class ContactRegistryAccount : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ContactRegistryAccount" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ContactRegistryAccount() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ContactRegistryAccount" /> class.
        /// </summary>
        /// <param name="id">The contact ID at the registry (required).</param>
        /// <param name="authCode">The auth code of the contact.</param>
        /// <param name="roid">The registry Repository Object Identifier.</param>
        /// <param name="intendedUsage">The allowed usages for this contact.</param>
        /// <param name="registry">The registry (required).</param>
        /// <param name="registryAccount">The registry account (required).</param>
        public ContactRegistryAccount(
            string id,
            string registry,
            string registryAccount,
            string? authCode = default,
            string? roid = default,
            List<string>? intendedUsage = default)
        {
            // to ensure "id" is required (not null)
            if (id == null)
            {
                throw new ArgumentNullException(nameof(id), "ContactRegistryAccount requires id");
            }
            this._Id = id;
            this._flagId = true;
            // to ensure "registry" is required (not null)
            if (registry == null)
            {
                throw new ArgumentNullException(nameof(registry), "ContactRegistryAccount requires registry");
            }
            this._Registry = registry;
            this._flagRegistry = true;
            // to ensure "registryAccount" is required (not null)
            if (registryAccount == null)
            {
                throw new ArgumentNullException(nameof(registryAccount), "ContactRegistryAccount requires registryAccount");
            }
            this._RegistryAccount = registryAccount;
            this._flagRegistryAccount = true;
            this._AuthCode = authCode;
            if (this.AuthCode != null)
            {
                this._flagAuthCode = true;
            }
            this._Roid = roid;
            if (this.Roid != null)
            {
                this._flagRoid = true;
            }
            this._IntendedUsage = intendedUsage;
            if (this.IntendedUsage != null)
            {
                this._flagIntendedUsage = true;
            }
        }

        /// <summary>
        /// The contact ID at the registry
        /// </summary>
        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        public string Id
        {
            get{ return _Id;}
            set
            {
                _Id = value;
                _flagId = true;
            }
        }
        private string _Id;
        private bool _flagId;

        /// <summary>
        /// Whether Id is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Id was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeId()
        {
            return _flagId;
        }
        /// <summary>
        /// The auth code of the contact
        /// </summary>
        [DataMember(Name = "authCode", EmitDefaultValue = false)]
        public string? AuthCode
        {
            get{ return _AuthCode;}
            set
            {
                _AuthCode = value;
                _flagAuthCode = true;
            }
        }
        private string? _AuthCode;
        private bool _flagAuthCode;

        /// <summary>
        /// Whether AuthCode is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AuthCode was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAuthCode()
        {
            return _flagAuthCode;
        }
        /// <summary>
        /// The registry Repository Object Identifier
        /// </summary>
        [DataMember(Name = "roid", EmitDefaultValue = false)]
        public string? Roid
        {
            get{ return _Roid;}
            set
            {
                _Roid = value;
                _flagRoid = true;
            }
        }
        private string? _Roid;
        private bool _flagRoid;

        /// <summary>
        /// Whether Roid is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Roid was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRoid()
        {
            return _flagRoid;
        }
        /// <summary>
        /// The allowed usages for this contact
        /// </summary>
        [DataMember(Name = "intendedUsage", EmitDefaultValue = false)]
        public List<string>? IntendedUsage
        {
            get{ return _IntendedUsage;}
            set
            {
                _IntendedUsage = value;
                _flagIntendedUsage = true;
            }
        }
        private List<string>? _IntendedUsage;
        private bool _flagIntendedUsage;

        /// <summary>
        /// Whether IntendedUsage is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when IntendedUsage was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeIntendedUsage()
        {
            return _flagIntendedUsage;
        }
        /// <summary>
        /// The registry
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
        /// The registry account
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ContactRegistryAccount {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  AuthCode: ").Append(AuthCode).Append("\n");
            sb.Append("  Roid: ").Append(Roid).Append("\n");
            sb.Append("  IntendedUsage: ").Append(IntendedUsage).Append("\n");
            sb.Append("  Registry: ").Append(Registry).Append("\n");
            sb.Append("  RegistryAccount: ").Append(RegistryAccount).Append("\n");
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
