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
    /// A registry account
    /// </summary>
    [DataContract(Name = "RegistryAccount")]
    public partial class RegistryAccount : IValidatableObject
    {

        /// <summary>
        /// The allowed usage of designated agent
        /// </summary>

        [DataMember(Name = "allowDesignatedAgent", IsRequired = true, EmitDefaultValue = true)]
        public ApprovalType AllowDesignatedAgent
        {
            get{ return _AllowDesignatedAgent;}
            set
            {
                _AllowDesignatedAgent = value;
                _flagAllowDesignatedAgent = true;
            }
        }
        private ApprovalType _AllowDesignatedAgent;
        private bool _flagAllowDesignatedAgent;

        /// <summary>
        /// Whether AllowDesignatedAgent is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AllowDesignatedAgent was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAllowDesignatedAgent()
        {
            return _flagAllowDesignatedAgent;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="RegistryAccount" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected RegistryAccount() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="RegistryAccount" /> class.
        /// </summary>
        /// <param name="name">The company name on the accreditation (required).</param>
        /// <param name="loginName">The login name to the registry (required).</param>
        /// <param name="sendWdrpNotifications">Whether or not WDRP or equivalent notifications are enabled (required).</param>
        /// <param name="sendErrpNotifications">Whether or not ERRP or equivalent notifications are enabled (required).</param>
        /// <param name="showRdapReseller">Whether or not the reseller is shown in RDAP responses (required).</param>
        /// <param name="tlds">The TLDs activated on this account.</param>
        /// <param name="ianaId">IANA ID of the registrar, only for gTLD registries.</param>
        /// <param name="registrarIdentifier">Identifier of the registrar at the registry, when different from the loginName.</param>
        /// <param name="registrarSignature">Signatory of the registrar on restore reports.</param>
        /// <param name="renamedHostDomain">Domain to be used for host renaming during auto delete.</param>
        /// <param name="validationCategory">The required validation category.</param>
        /// <param name="registrantChangeApprovalRequired">Whether or not the IRTP-C change of registrant process is active (required).</param>
        /// <param name="registrantChangeTransferLock">Whether or not the IRTP-C 60 day transfer lock after change of registrant is applied (required).</param>
        /// <param name="allowDesignatedAgent">The allowed usage of designated agent (required).</param>
        /// <param name="owner">The customer handle (required).</param>
        /// <param name="registry">The registry (required).</param>
        public RegistryAccount(
            string name,
            string loginName,
            bool sendWdrpNotifications,
            bool sendErrpNotifications,
            bool showRdapReseller,
            bool registrantChangeApprovalRequired,
            bool registrantChangeTransferLock,
            ApprovalType allowDesignatedAgent,
            string owner,
            string registry,
            List<string>? tlds = default,
            int? ianaId = default,
            string? registrarIdentifier = default,
            string? registrarSignature = default,
            string? renamedHostDomain = default,
            string? validationCategory = default)
        {
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name), "RegistryAccount requires name");
            }
            this._Name = name;
            this._flagName = true;
            // to ensure "loginName" is required (not null)
            if (loginName == null)
            {
                throw new ArgumentNullException(nameof(loginName), "RegistryAccount requires loginName");
            }
            this._LoginName = loginName;
            this._flagLoginName = true;
            this._SendWdrpNotifications = sendWdrpNotifications;
            this._flagSendWdrpNotifications = true;
            this._SendErrpNotifications = sendErrpNotifications;
            this._flagSendErrpNotifications = true;
            this._ShowRdapReseller = showRdapReseller;
            this._flagShowRdapReseller = true;
            this._RegistrantChangeApprovalRequired = registrantChangeApprovalRequired;
            this._flagRegistrantChangeApprovalRequired = true;
            this._RegistrantChangeTransferLock = registrantChangeTransferLock;
            this._flagRegistrantChangeTransferLock = true;
            this._AllowDesignatedAgent = allowDesignatedAgent;
            this._flagAllowDesignatedAgent = true;
            // to ensure "owner" is required (not null)
            if (owner == null)
            {
                throw new ArgumentNullException(nameof(owner), "RegistryAccount requires owner");
            }
            this._Owner = owner;
            this._flagOwner = true;
            // to ensure "registry" is required (not null)
            if (registry == null)
            {
                throw new ArgumentNullException(nameof(registry), "RegistryAccount requires registry");
            }
            this._Registry = registry;
            this._flagRegistry = true;
            this._Tlds = tlds;
            if (this.Tlds != null)
            {
                this._flagTlds = true;
            }
            if (ianaId != null)
            {
                this._IanaId = ianaId.Value;
                this._flagIanaId = true;
            }
            this._RegistrarIdentifier = registrarIdentifier;
            if (this.RegistrarIdentifier != null)
            {
                this._flagRegistrarIdentifier = true;
            }
            this._RegistrarSignature = registrarSignature;
            if (this.RegistrarSignature != null)
            {
                this._flagRegistrarSignature = true;
            }
            this._RenamedHostDomain = renamedHostDomain;
            if (this.RenamedHostDomain != null)
            {
                this._flagRenamedHostDomain = true;
            }
            this._ValidationCategory = validationCategory;
            if (this.ValidationCategory != null)
            {
                this._flagValidationCategory = true;
            }
        }

        /// <summary>
        /// The company name on the accreditation
        /// </summary>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        public string Name
        {
            get{ return _Name;}
            set
            {
                _Name = value;
                _flagName = true;
            }
        }
        private string _Name;
        private bool _flagName;

        /// <summary>
        /// Whether Name is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Name was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeName()
        {
            return _flagName;
        }
        /// <summary>
        /// The login name to the registry
        /// </summary>
        [DataMember(Name = "loginName", IsRequired = true, EmitDefaultValue = true)]
        public string LoginName
        {
            get{ return _LoginName;}
            set
            {
                _LoginName = value;
                _flagLoginName = true;
            }
        }
        private string _LoginName;
        private bool _flagLoginName;

        /// <summary>
        /// Whether LoginName is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when LoginName was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLoginName()
        {
            return _flagLoginName;
        }
        /// <summary>
        /// Whether or not WDRP or equivalent notifications are enabled
        /// </summary>
        [DataMember(Name = "sendWdrpNotifications", IsRequired = true, EmitDefaultValue = true)]
        public bool SendWdrpNotifications
        {
            get{ return _SendWdrpNotifications;}
            set
            {
                _SendWdrpNotifications = value;
                _flagSendWdrpNotifications = true;
            }
        }
        private bool _SendWdrpNotifications;
        private bool _flagSendWdrpNotifications;

        /// <summary>
        /// Whether SendWdrpNotifications is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when SendWdrpNotifications was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeSendWdrpNotifications()
        {
            return _flagSendWdrpNotifications;
        }
        /// <summary>
        /// Whether or not ERRP or equivalent notifications are enabled
        /// </summary>
        [DataMember(Name = "sendErrpNotifications", IsRequired = true, EmitDefaultValue = true)]
        public bool SendErrpNotifications
        {
            get{ return _SendErrpNotifications;}
            set
            {
                _SendErrpNotifications = value;
                _flagSendErrpNotifications = true;
            }
        }
        private bool _SendErrpNotifications;
        private bool _flagSendErrpNotifications;

        /// <summary>
        /// Whether SendErrpNotifications is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when SendErrpNotifications was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeSendErrpNotifications()
        {
            return _flagSendErrpNotifications;
        }
        /// <summary>
        /// Whether or not the reseller is shown in RDAP responses
        /// </summary>
        [DataMember(Name = "showRdapReseller", IsRequired = true, EmitDefaultValue = true)]
        public bool ShowRdapReseller
        {
            get{ return _ShowRdapReseller;}
            set
            {
                _ShowRdapReseller = value;
                _flagShowRdapReseller = true;
            }
        }
        private bool _ShowRdapReseller;
        private bool _flagShowRdapReseller;

        /// <summary>
        /// Whether ShowRdapReseller is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ShowRdapReseller was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeShowRdapReseller()
        {
            return _flagShowRdapReseller;
        }
        /// <summary>
        /// The TLDs activated on this account
        /// </summary>
        [DataMember(Name = "tlds", EmitDefaultValue = false)]
        public List<string>? Tlds
        {
            get{ return _Tlds;}
            set
            {
                _Tlds = value;
                _flagTlds = true;
            }
        }
        private List<string>? _Tlds;
        private bool _flagTlds;

        /// <summary>
        /// Whether Tlds is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Tlds was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTlds()
        {
            return _flagTlds;
        }
        /// <summary>
        /// IANA ID of the registrar, only for gTLD registries
        /// </summary>
        [DataMember(Name = "ianaId", EmitDefaultValue = true)]
        public int? IanaId
        {
            get{ return _IanaId;}
            set
            {
                _IanaId = value;
                _flagIanaId = true;
            }
        }
        private int? _IanaId;
        private bool _flagIanaId;

        /// <summary>
        /// Whether IanaId is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when IanaId was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeIanaId()
        {
            return _flagIanaId;
        }
        /// <summary>
        /// Identifier of the registrar at the registry, when different from the loginName
        /// </summary>
        [DataMember(Name = "registrarIdentifier", EmitDefaultValue = false)]
        public string? RegistrarIdentifier
        {
            get{ return _RegistrarIdentifier;}
            set
            {
                _RegistrarIdentifier = value;
                _flagRegistrarIdentifier = true;
            }
        }
        private string? _RegistrarIdentifier;
        private bool _flagRegistrarIdentifier;

        /// <summary>
        /// Whether RegistrarIdentifier is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RegistrarIdentifier was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistrarIdentifier()
        {
            return _flagRegistrarIdentifier;
        }
        /// <summary>
        /// Signatory of the registrar on restore reports
        /// </summary>
        [DataMember(Name = "registrarSignature", EmitDefaultValue = false)]
        public string? RegistrarSignature
        {
            get{ return _RegistrarSignature;}
            set
            {
                _RegistrarSignature = value;
                _flagRegistrarSignature = true;
            }
        }
        private string? _RegistrarSignature;
        private bool _flagRegistrarSignature;

        /// <summary>
        /// Whether RegistrarSignature is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RegistrarSignature was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistrarSignature()
        {
            return _flagRegistrarSignature;
        }
        /// <summary>
        /// Domain to be used for host renaming during auto delete
        /// </summary>
        [DataMember(Name = "renamedHostDomain", EmitDefaultValue = false)]
        public string? RenamedHostDomain
        {
            get{ return _RenamedHostDomain;}
            set
            {
                _RenamedHostDomain = value;
                _flagRenamedHostDomain = true;
            }
        }
        private string? _RenamedHostDomain;
        private bool _flagRenamedHostDomain;

        /// <summary>
        /// Whether RenamedHostDomain is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RenamedHostDomain was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRenamedHostDomain()
        {
            return _flagRenamedHostDomain;
        }
        /// <summary>
        /// The required validation category
        /// </summary>
        [DataMember(Name = "validationCategory", EmitDefaultValue = false)]
        public string? ValidationCategory
        {
            get{ return _ValidationCategory;}
            set
            {
                _ValidationCategory = value;
                _flagValidationCategory = true;
            }
        }
        private string? _ValidationCategory;
        private bool _flagValidationCategory;

        /// <summary>
        /// Whether ValidationCategory is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ValidationCategory was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeValidationCategory()
        {
            return _flagValidationCategory;
        }
        /// <summary>
        /// Whether or not the IRTP-C change of registrant process is active
        /// </summary>
        [DataMember(Name = "registrantChangeApprovalRequired", IsRequired = true, EmitDefaultValue = true)]
        public bool RegistrantChangeApprovalRequired
        {
            get{ return _RegistrantChangeApprovalRequired;}
            set
            {
                _RegistrantChangeApprovalRequired = value;
                _flagRegistrantChangeApprovalRequired = true;
            }
        }
        private bool _RegistrantChangeApprovalRequired;
        private bool _flagRegistrantChangeApprovalRequired;

        /// <summary>
        /// Whether RegistrantChangeApprovalRequired is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RegistrantChangeApprovalRequired was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistrantChangeApprovalRequired()
        {
            return _flagRegistrantChangeApprovalRequired;
        }
        /// <summary>
        /// Whether or not the IRTP-C 60 day transfer lock after change of registrant is applied
        /// </summary>
        [DataMember(Name = "registrantChangeTransferLock", IsRequired = true, EmitDefaultValue = true)]
        public bool RegistrantChangeTransferLock
        {
            get{ return _RegistrantChangeTransferLock;}
            set
            {
                _RegistrantChangeTransferLock = value;
                _flagRegistrantChangeTransferLock = true;
            }
        }
        private bool _RegistrantChangeTransferLock;
        private bool _flagRegistrantChangeTransferLock;

        /// <summary>
        /// Whether RegistrantChangeTransferLock is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RegistrantChangeTransferLock was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistrantChangeTransferLock()
        {
            return _flagRegistrantChangeTransferLock;
        }
        /// <summary>
        /// The customer handle
        /// </summary>
        [DataMember(Name = "owner", IsRequired = true, EmitDefaultValue = true)]
        public string Owner
        {
            get{ return _Owner;}
            set
            {
                _Owner = value;
                _flagOwner = true;
            }
        }
        private string _Owner;
        private bool _flagOwner;

        /// <summary>
        /// Whether Owner is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Owner was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeOwner()
        {
            return _flagOwner;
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RegistryAccount {\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  LoginName: ").Append(LoginName).Append("\n");
            sb.Append("  SendWdrpNotifications: ").Append(SendWdrpNotifications).Append("\n");
            sb.Append("  SendErrpNotifications: ").Append(SendErrpNotifications).Append("\n");
            sb.Append("  ShowRdapReseller: ").Append(ShowRdapReseller).Append("\n");
            sb.Append("  Tlds: ").Append(Tlds).Append("\n");
            sb.Append("  IanaId: ").Append(IanaId).Append("\n");
            sb.Append("  RegistrarIdentifier: ").Append(RegistrarIdentifier).Append("\n");
            sb.Append("  RegistrarSignature: ").Append(RegistrarSignature).Append("\n");
            sb.Append("  RenamedHostDomain: ").Append(RenamedHostDomain).Append("\n");
            sb.Append("  ValidationCategory: ").Append(ValidationCategory).Append("\n");
            sb.Append("  RegistrantChangeApprovalRequired: ").Append(RegistrantChangeApprovalRequired).Append("\n");
            sb.Append("  RegistrantChangeTransferLock: ").Append(RegistrantChangeTransferLock).Append("\n");
            sb.Append("  AllowDesignatedAgent: ").Append(AllowDesignatedAgent).Append("\n");
            sb.Append("  Owner: ").Append(Owner).Append("\n");
            sb.Append("  Registry: ").Append(Registry).Append("\n");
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
            // Owner (string) maxLength
            if (this.Owner != null && this.Owner.Length > 40)
            {
                yield return new ValidationResult("Invalid value for Owner, length must be less than 40.", new [] { "Owner" });
            }

            // Owner (string) minLength
            if (this.Owner != null && this.Owner.Length < 3)
            {
                yield return new ValidationResult("Invalid value for Owner, length must be greater than 3.", new [] { "Owner" });
            }

            yield break;
        }
    }

}
