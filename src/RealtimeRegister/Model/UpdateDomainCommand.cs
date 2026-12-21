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
    /// Command to update a domain.
    /// </summary>
    [DataContract(Name = "UpdateDomainCommand")]
    public partial class UpdateDomainCommand : IValidatableObject
    {

        /// <summary>
        /// Indicates for whom you are acting as a designated agent. If a registry does not allow you to be designated agent or interaction with the registrant is still required this parameter is silently ignored. To use this field with any other value then "NONE" the requesting user must have the <c>DESIGNATED_AGENT</c> permission.
        /// </summary>

        [DataMember(Name = "designatedAgent", EmitDefaultValue = true)]
        public ApprovalType? DesignatedAgent
        {
            get{ return _DesignatedAgent;}
            set
            {
                _DesignatedAgent = value;
                _flagDesignatedAgent = true;
            }
        }
        private ApprovalType? _DesignatedAgent;
        private bool _flagDesignatedAgent;

        /// <summary>
        /// Whether DesignatedAgent is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DesignatedAgent was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDesignatedAgent()
        {
            return _flagDesignatedAgent;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDomainCommand" /> class.
        /// </summary>
        /// <param name="billables">Acknowledgment of billables for this request.</param>
        /// <param name="registrant">New registrant handle for the domain.</param>
        /// <param name="contacts">Domain contacts and their role.</param>
        /// <param name="ns">List of name servers to use for the domain name, to remove all name servers specify as empty list ([]). If a managed zone exists and the name servers are changed the managed zone is deleted after 7 days. If you want to change the vanity name servers of a zone, make sure the "zone" field is specified..</param>
        /// <param name="keyData">DNSSEC Key data for domain, to remove all key data records specify as empty list ([]).</param>
        /// <param name="dsData">DNSSEC DS data for domain, the system does not accept new DS data records, this field can only be used to remove DS data records. If a matching key data record is added the corresponding DS data record is automatically removed. To remove all DS data records specify as empty list ([]).</param>
        /// <param name="zone">DNS template to use for the domain name, to remove an existing zone without creating a new one omit this field and specify the "ns" field as an empty list ([]).</param>
        /// <param name="authcode">The new auth code for the domain name, if specified as empty string ("") a new random auth code will be generated.</param>
        /// <param name="status"><para>New domain statuses, you can only add and remove CLIENT_* statuses, IRTPC_TRANSFER_PROHIBITED can only be removed, other statuses must remain unchanged.</para><para><i>Gateway</i> users with the <c>SET_REGISTRAR_STATUS</c> permission can add and remove REGISTRAR_* statuses on gateway accounts. Towards the registry these are mapped to CLIENT_* statuses.</para>.</param>
        /// <param name="autoRenew">The auto renew setting for the domain name.</param>
        /// <param name="privacyProtect">Privacy protect setting.</param>
        /// <param name="autoRenewPeriod">Auto renewal period in months. Registry specific values are available in metadata..</param>
        /// <param name="designatedAgent">Indicates for whom you are acting as a designated agent. If a registry does not allow you to be designated agent or interaction with the registrant is still required this parameter is silently ignored. To use this field with any other value then "NONE" the requesting user must have the <c>DESIGNATED_AGENT</c> permission..</param>
        public UpdateDomainCommand(
            List<CommandBillable>? billables = default,
            string? registrant = default,
            List<DomainContact>? contacts = default,
            List<string>? ns = default,
            List<KeyData>? keyData = default,
            List<DsData>? dsData = default,
            UpdateDomainCommandZone? zone = default,
            string? authcode = default,
            List<DomainStatus>? status = default,
            bool? autoRenew = default,
            bool? privacyProtect = default,
            int? autoRenewPeriod = default,
            ApprovalType? designatedAgent = default)
        {
            this._Billables = billables;
            if (this.Billables != null)
            {
                this._flagBillables = true;
            }
            this._Registrant = registrant;
            if (this.Registrant != null)
            {
                this._flagRegistrant = true;
            }
            this._Contacts = contacts;
            if (this.Contacts != null)
            {
                this._flagContacts = true;
            }
            this._Ns = ns;
            if (this.Ns != null)
            {
                this._flagNs = true;
            }
            this._KeyData = keyData;
            if (this.KeyData != null)
            {
                this._flagKeyData = true;
            }
            this._DsData = dsData;
            if (this.DsData != null)
            {
                this._flagDsData = true;
            }
            this._Zone = zone;
            if (this.Zone != null)
            {
                this._flagZone = true;
            }
            this._Authcode = authcode;
            if (this.Authcode != null)
            {
                this._flagAuthcode = true;
            }
            this._Status = status;
            if (this.Status != null)
            {
                this._flagStatus = true;
            }
            if (autoRenew != null)
            {
                this._AutoRenew = autoRenew.Value;
                this._flagAutoRenew = true;
            }
            if (privacyProtect != null)
            {
                this._PrivacyProtect = privacyProtect.Value;
                this._flagPrivacyProtect = true;
            }
            if (autoRenewPeriod != null)
            {
                this._AutoRenewPeriod = autoRenewPeriod.Value;
                this._flagAutoRenewPeriod = true;
            }
            if (designatedAgent != null)
            {
                this._DesignatedAgent = designatedAgent.Value;
                this._flagDesignatedAgent = true;
            }
        }

        /// <summary>
        /// Acknowledgment of billables for this request
        /// </summary>
        [DataMember(Name = "billables", EmitDefaultValue = false)]
        public List<CommandBillable>? Billables
        {
            get{ return _Billables;}
            set
            {
                _Billables = value;
                _flagBillables = true;
            }
        }
        private List<CommandBillable>? _Billables;
        private bool _flagBillables;

        /// <summary>
        /// Whether Billables is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Billables was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeBillables()
        {
            return _flagBillables;
        }
        /// <summary>
        /// New registrant handle for the domain
        /// </summary>
        [DataMember(Name = "registrant", EmitDefaultValue = false)]
        public string? Registrant
        {
            get{ return _Registrant;}
            set
            {
                _Registrant = value;
                _flagRegistrant = true;
            }
        }
        private string? _Registrant;
        private bool _flagRegistrant;

        /// <summary>
        /// Whether Registrant is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Registrant was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistrant()
        {
            return _flagRegistrant;
        }
        /// <summary>
        /// Domain contacts and their role
        /// </summary>
        [DataMember(Name = "contacts", EmitDefaultValue = false)]
        public List<DomainContact>? Contacts
        {
            get{ return _Contacts;}
            set
            {
                _Contacts = value;
                _flagContacts = true;
            }
        }
        private List<DomainContact>? _Contacts;
        private bool _flagContacts;

        /// <summary>
        /// Whether Contacts is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Contacts was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeContacts()
        {
            return _flagContacts;
        }
        /// <summary>
        /// List of name servers to use for the domain name, to remove all name servers specify as empty list ([]). If a managed zone exists and the name servers are changed the managed zone is deleted after 7 days. If you want to change the vanity name servers of a zone, make sure the "zone" field is specified.
        /// </summary>
        [DataMember(Name = "ns", EmitDefaultValue = false)]
        public List<string>? Ns
        {
            get{ return _Ns;}
            set
            {
                _Ns = value;
                _flagNs = true;
            }
        }
        private List<string>? _Ns;
        private bool _flagNs;

        /// <summary>
        /// Whether Ns is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Ns was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeNs()
        {
            return _flagNs;
        }
        /// <summary>
        /// DNSSEC Key data for domain, to remove all key data records specify as empty list ([])
        /// </summary>
        [DataMember(Name = "keyData", EmitDefaultValue = false)]
        public List<KeyData>? KeyData
        {
            get{ return _KeyData;}
            set
            {
                _KeyData = value;
                _flagKeyData = true;
            }
        }
        private List<KeyData>? _KeyData;
        private bool _flagKeyData;

        /// <summary>
        /// Whether KeyData is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when KeyData was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeKeyData()
        {
            return _flagKeyData;
        }
        /// <summary>
        /// DNSSEC DS data for domain, the system does not accept new DS data records, this field can only be used to remove DS data records. If a matching key data record is added the corresponding DS data record is automatically removed. To remove all DS data records specify as empty list ([])
        /// </summary>
        [DataMember(Name = "dsData", EmitDefaultValue = false)]
        public List<DsData>? DsData
        {
            get{ return _DsData;}
            set
            {
                _DsData = value;
                _flagDsData = true;
            }
        }
        private List<DsData>? _DsData;
        private bool _flagDsData;

        /// <summary>
        /// Whether DsData is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DsData was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDsData()
        {
            return _flagDsData;
        }
        /// <summary>
        /// DNS template to use for the domain name, to remove an existing zone without creating a new one omit this field and specify the "ns" field as an empty list ([])
        /// </summary>
        [DataMember(Name = "zone", EmitDefaultValue = false)]
        public UpdateDomainCommandZone? Zone
        {
            get{ return _Zone;}
            set
            {
                _Zone = value;
                _flagZone = true;
            }
        }
        private UpdateDomainCommandZone? _Zone;
        private bool _flagZone;

        /// <summary>
        /// Whether Zone is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Zone was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeZone()
        {
            return _flagZone;
        }
        /// <summary>
        /// The new auth code for the domain name, if specified as empty string ("") a new random auth code will be generated
        /// </summary>
        [DataMember(Name = "authcode", EmitDefaultValue = false)]
        public string? Authcode
        {
            get{ return _Authcode;}
            set
            {
                _Authcode = value;
                _flagAuthcode = true;
            }
        }
        private string? _Authcode;
        private bool _flagAuthcode;

        /// <summary>
        /// Whether Authcode is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Authcode was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAuthcode()
        {
            return _flagAuthcode;
        }
        /// <summary>
        /// <para>New domain statuses, you can only add and remove CLIENT_* statuses, IRTPC_TRANSFER_PROHIBITED can only be removed, other statuses must remain unchanged.</para><para><i>Gateway</i> users with the <c>SET_REGISTRAR_STATUS</c> permission can add and remove REGISTRAR_* statuses on gateway accounts. Towards the registry these are mapped to CLIENT_* statuses.</para>
        /// </summary>
        [DataMember(Name = "status", EmitDefaultValue = false)]
        public List<DomainStatus>? Status
        {
            get{ return _Status;}
            set
            {
                _Status = value;
                _flagStatus = true;
            }
        }
        private List<DomainStatus>? _Status;
        private bool _flagStatus;

        /// <summary>
        /// Whether Status is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Status was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeStatus()
        {
            return _flagStatus;
        }
        /// <summary>
        /// The auto renew setting for the domain name
        /// </summary>
        [DataMember(Name = "autoRenew", EmitDefaultValue = true)]
        public bool? AutoRenew
        {
            get{ return _AutoRenew;}
            set
            {
                _AutoRenew = value;
                _flagAutoRenew = true;
            }
        }
        private bool? _AutoRenew;
        private bool _flagAutoRenew;

        /// <summary>
        /// Whether AutoRenew is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AutoRenew was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoRenew()
        {
            return _flagAutoRenew;
        }
        /// <summary>
        /// Privacy protect setting
        /// </summary>
        [DataMember(Name = "privacyProtect", EmitDefaultValue = true)]
        public bool? PrivacyProtect
        {
            get{ return _PrivacyProtect;}
            set
            {
                _PrivacyProtect = value;
                _flagPrivacyProtect = true;
            }
        }
        private bool? _PrivacyProtect;
        private bool _flagPrivacyProtect;

        /// <summary>
        /// Whether PrivacyProtect is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PrivacyProtect was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePrivacyProtect()
        {
            return _flagPrivacyProtect;
        }
        /// <summary>
        /// Auto renewal period in months. Registry specific values are available in metadata.
        /// </summary>
        [DataMember(Name = "autoRenewPeriod", EmitDefaultValue = true)]
        public int? AutoRenewPeriod
        {
            get{ return _AutoRenewPeriod;}
            set
            {
                _AutoRenewPeriod = value;
                _flagAutoRenewPeriod = true;
            }
        }
        private int? _AutoRenewPeriod;
        private bool _flagAutoRenewPeriod;

        /// <summary>
        /// Whether AutoRenewPeriod is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AutoRenewPeriod was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoRenewPeriod()
        {
            return _flagAutoRenewPeriod;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class UpdateDomainCommand {\n");
            sb.Append("  Billables: ").Append(Billables).Append("\n");
            sb.Append("  Registrant: ").Append(Registrant).Append("\n");
            sb.Append("  Contacts: ").Append(Contacts).Append("\n");
            sb.Append("  Ns: ").Append(Ns).Append("\n");
            sb.Append("  KeyData: ").Append(KeyData).Append("\n");
            sb.Append("  DsData: ").Append(DsData).Append("\n");
            sb.Append("  Zone: ").Append(Zone).Append("\n");
            sb.Append("  Authcode: ").Append(Authcode).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  AutoRenew: ").Append(AutoRenew).Append("\n");
            sb.Append("  PrivacyProtect: ").Append(PrivacyProtect).Append("\n");
            sb.Append("  AutoRenewPeriod: ").Append(AutoRenewPeriod).Append("\n");
            sb.Append("  DesignatedAgent: ").Append(DesignatedAgent).Append("\n");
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
            // Registrant (string) maxLength
            if (this.Registrant != null && this.Registrant.Length > 40)
            {
                yield return new ValidationResult("Invalid value for Registrant, length must be less than 40.", new [] { "Registrant" });
            }

            // Registrant (string) minLength
            if (this.Registrant != null && this.Registrant.Length < 3)
            {
                yield return new ValidationResult("Invalid value for Registrant, length must be greater than 3.", new [] { "Registrant" });
            }

            // Authcode (string) maxLength
            if (this.Authcode != null && this.Authcode.Length > 64)
            {
                yield return new ValidationResult("Invalid value for Authcode, length must be less than 64.", new [] { "Authcode" });
            }

            // AutoRenewPeriod (int) minimum
            if (this.AutoRenewPeriod < (int)1)
            {
                yield return new ValidationResult("Invalid value for AutoRenewPeriod, must be a value greater than or equal to 1.", new [] { "AutoRenewPeriod" });
            }

            yield break;
        }
    }

}
