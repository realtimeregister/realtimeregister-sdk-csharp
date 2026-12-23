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
    /// A domain and its registration details.
    /// </summary>
    [DataContract(Name = "Domain")]
    public partial class Domain : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Domain" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected Domain() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="Domain" /> class.
        /// </summary>
        /// <param name="domainName">The domain name (required).</param>
        /// <param name="contacts">Domain contacts and their role.</param>
        /// <param name="keyData">DNSSEC Key data for domain.</param>
        /// <param name="dsData">DNSSEC DS data for domain.</param>
        /// <param name="roid"><i>Gateway</i>: The registry Repository Object Identifier.</param>
        /// <param name="status">The domain status (required).</param>
        /// <param name="authcode">The auth code of the domain name.</param>
        /// <param name="createdDate">The date the domain was created (required).</param>
        /// <param name="lastWdrpNotificationDate"><i>Gateway</i>: The last WDRP notification date.</param>
        /// <param name="lastErrpNotificationDate"><i>Gateway</i>: The last ERRP notification date.</param>
        /// <param name="updatedDate">The date the domain was last updated.</param>
        /// <param name="expiryDate">The expiry date of the domain name, absent when the registry did not provide one.</param>
        /// <param name="languageCode">For IDN domains, the TLD specific language code of the domain name.</param>
        /// <param name="autoRenew">If set to False, the domain will not be auto renewed upon expiration (required).</param>
        /// <param name="privacyContactId"><i>Gateway</i>: The ID of the privacy contact at the registry for this domain when applicable.</param>
        /// <param name="autoRenewPeriod">Auto renewal period in months (required).</param>
        /// <param name="premiumCategory"><i>Gateway</i>: The premium category the domain is assigned to at the registry.</param>
        /// <param name="zone">zone.</param>
        /// <param name="registrant">The handle of the registrant contact (required).</param>
        /// <param name="ns">List of name servers used by the domain name.</param>
        /// <param name="childHosts">List of child hosts created under the domain name.</param>
        /// <param name="registryAccount"><i>Gateway</i>: The registry account the domain name is in.</param>
        /// <param name="registry">The registry of the domain name (required).</param>
        /// <param name="customer">The customer handle (required).</param>
        /// <param name="privacyProtect">Privacy protect enabled (required).</param>
        /// <param name="premium">If set to True, the domain is a premium domain where extra fees apply (required).</param>
        /// <param name="gateway">If set to True, the domain registered trough the gateway service (required).</param>
        public Domain(
            string domainName,
            List<DomainStatus> status,
            DateTime createdDate,
            bool autoRenew,
            int autoRenewPeriod,
            string registrant,
            string registry,
            string customer,
            bool privacyProtect,
            bool premium,
            bool gateway,
            List<DomainContact>? contacts = default,
            List<KeyData>? keyData = default,
            List<DsData>? dsData = default,
            string? roid = default,
            string? authcode = default,
            DateTime? lastWdrpNotificationDate = default,
            DateTime? lastErrpNotificationDate = default,
            DateTime? updatedDate = default,
            DateTime? expiryDate = default,
            string? languageCode = default,
            string? privacyContactId = default,
            string? premiumCategory = default,
            DomainZone? zone = default,
            List<string>? ns = default,
            List<string>? childHosts = default,
            string? registryAccount = default)
        {
            // to ensure "domainName" is required (not null)
            if (domainName == null)
            {
                throw new ArgumentNullException(nameof(domainName), "Domain requires domainName");
            }
            this._DomainName = domainName;
            this._flagDomainName = true;
            // to ensure "status" is required (not null)
            if (status == null)
            {
                throw new ArgumentNullException(nameof(status), "Domain requires status");
            }
            this._Status = status;
            this._flagStatus = true;
            this._CreatedDate = createdDate;
            this._flagCreatedDate = true;
            this._AutoRenew = autoRenew;
            this._flagAutoRenew = true;
            this._AutoRenewPeriod = autoRenewPeriod;
            this._flagAutoRenewPeriod = true;
            // to ensure "registrant" is required (not null)
            if (registrant == null)
            {
                throw new ArgumentNullException(nameof(registrant), "Domain requires registrant");
            }
            this._Registrant = registrant;
            this._flagRegistrant = true;
            // to ensure "registry" is required (not null)
            if (registry == null)
            {
                throw new ArgumentNullException(nameof(registry), "Domain requires registry");
            }
            this._Registry = registry;
            this._flagRegistry = true;
            // to ensure "customer" is required (not null)
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer), "Domain requires customer");
            }
            this._Customer = customer;
            this._flagCustomer = true;
            this._PrivacyProtect = privacyProtect;
            this._flagPrivacyProtect = true;
            this._Premium = premium;
            this._flagPremium = true;
            this._Gateway = gateway;
            this._flagGateway = true;
            this._Contacts = contacts;
            if (this.Contacts != null)
            {
                this._flagContacts = true;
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
            this._Roid = roid;
            if (this.Roid != null)
            {
                this._flagRoid = true;
            }
            this._Authcode = authcode;
            if (this.Authcode != null)
            {
                this._flagAuthcode = true;
            }
            if (lastWdrpNotificationDate != null)
            {
                this._LastWdrpNotificationDate = lastWdrpNotificationDate.Value;
                this._flagLastWdrpNotificationDate = true;
            }
            if (lastErrpNotificationDate != null)
            {
                this._LastErrpNotificationDate = lastErrpNotificationDate.Value;
                this._flagLastErrpNotificationDate = true;
            }
            if (updatedDate != null)
            {
                this._UpdatedDate = updatedDate.Value;
                this._flagUpdatedDate = true;
            }
            if (expiryDate != null)
            {
                this._ExpiryDate = expiryDate.Value;
                this._flagExpiryDate = true;
            }
            this._LanguageCode = languageCode;
            if (this.LanguageCode != null)
            {
                this._flagLanguageCode = true;
            }
            this._PrivacyContactId = privacyContactId;
            if (this.PrivacyContactId != null)
            {
                this._flagPrivacyContactId = true;
            }
            this._PremiumCategory = premiumCategory;
            if (this.PremiumCategory != null)
            {
                this._flagPremiumCategory = true;
            }
            this._Zone = zone;
            if (this.Zone != null)
            {
                this._flagZone = true;
            }
            this._Ns = ns;
            if (this.Ns != null)
            {
                this._flagNs = true;
            }
            this._ChildHosts = childHosts;
            if (this.ChildHosts != null)
            {
                this._flagChildHosts = true;
            }
            this._RegistryAccount = registryAccount;
            if (this.RegistryAccount != null)
            {
                this._flagRegistryAccount = true;
            }
        }

        /// <summary>
        /// The domain name
        /// </summary>
        [DataMember(Name = "domainName", IsRequired = true, EmitDefaultValue = true)]
        public string DomainName
        {
            get{ return _DomainName;}
            set
            {
                _DomainName = value;
                _flagDomainName = true;
            }
        }
        private string _DomainName;
        private bool _flagDomainName;

        /// <summary>
        /// Whether DomainName is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DomainName was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDomainName()
        {
            return _flagDomainName;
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
        /// DNSSEC Key data for domain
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
        /// DNSSEC DS data for domain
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
        /// <i>Gateway</i>: The registry Repository Object Identifier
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
        /// The domain status
        /// </summary>
        [DataMember(Name = "status", IsRequired = true, EmitDefaultValue = true)]
        public List<DomainStatus> Status
        {
            get{ return _Status;}
            set
            {
                _Status = value;
                _flagStatus = true;
            }
        }
        private List<DomainStatus> _Status;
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
        /// The auth code of the domain name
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
        /// The date the domain was created
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "createdDate", IsRequired = true, EmitDefaultValue = true)]
        public DateTime CreatedDate
        {
            get{ return _CreatedDate;}
            set
            {
                _CreatedDate = value;
                _flagCreatedDate = true;
            }
        }
        private DateTime _CreatedDate;
        private bool _flagCreatedDate;

        /// <summary>
        /// Whether CreatedDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when CreatedDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCreatedDate()
        {
            return _flagCreatedDate;
        }
        /// <summary>
        /// <i>Gateway</i>: The last WDRP notification date
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "lastWdrpNotificationDate", EmitDefaultValue = true)]
        public DateTime? LastWdrpNotificationDate
        {
            get{ return _LastWdrpNotificationDate;}
            set
            {
                _LastWdrpNotificationDate = value;
                _flagLastWdrpNotificationDate = true;
            }
        }
        private DateTime? _LastWdrpNotificationDate;
        private bool _flagLastWdrpNotificationDate;

        /// <summary>
        /// Whether LastWdrpNotificationDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when LastWdrpNotificationDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLastWdrpNotificationDate()
        {
            return _flagLastWdrpNotificationDate;
        }
        /// <summary>
        /// <i>Gateway</i>: The last ERRP notification date
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "lastErrpNotificationDate", EmitDefaultValue = true)]
        public DateTime? LastErrpNotificationDate
        {
            get{ return _LastErrpNotificationDate;}
            set
            {
                _LastErrpNotificationDate = value;
                _flagLastErrpNotificationDate = true;
            }
        }
        private DateTime? _LastErrpNotificationDate;
        private bool _flagLastErrpNotificationDate;

        /// <summary>
        /// Whether LastErrpNotificationDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when LastErrpNotificationDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLastErrpNotificationDate()
        {
            return _flagLastErrpNotificationDate;
        }
        /// <summary>
        /// The date the domain was last updated
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "updatedDate", EmitDefaultValue = true)]
        public DateTime? UpdatedDate
        {
            get{ return _UpdatedDate;}
            set
            {
                _UpdatedDate = value;
                _flagUpdatedDate = true;
            }
        }
        private DateTime? _UpdatedDate;
        private bool _flagUpdatedDate;

        /// <summary>
        /// Whether UpdatedDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when UpdatedDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeUpdatedDate()
        {
            return _flagUpdatedDate;
        }
        /// <summary>
        /// The expiry date of the domain name, absent when the registry did not provide one
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "expiryDate", EmitDefaultValue = true)]
        public DateTime? ExpiryDate
        {
            get{ return _ExpiryDate;}
            set
            {
                _ExpiryDate = value;
                _flagExpiryDate = true;
            }
        }
        private DateTime? _ExpiryDate;
        private bool _flagExpiryDate;

        /// <summary>
        /// Whether ExpiryDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ExpiryDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeExpiryDate()
        {
            return _flagExpiryDate;
        }
        /// <summary>
        /// For IDN domains, the TLD specific language code of the domain name
        /// </summary>
        [DataMember(Name = "languageCode", EmitDefaultValue = false)]
        public string? LanguageCode
        {
            get{ return _LanguageCode;}
            set
            {
                _LanguageCode = value;
                _flagLanguageCode = true;
            }
        }
        private string? _LanguageCode;
        private bool _flagLanguageCode;

        /// <summary>
        /// Whether LanguageCode is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when LanguageCode was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLanguageCode()
        {
            return _flagLanguageCode;
        }
        /// <summary>
        /// If set to False, the domain will not be auto renewed upon expiration
        /// </summary>
        [DataMember(Name = "autoRenew", IsRequired = true, EmitDefaultValue = true)]
        public bool AutoRenew
        {
            get{ return _AutoRenew;}
            set
            {
                _AutoRenew = value;
                _flagAutoRenew = true;
            }
        }
        private bool _AutoRenew;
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
        /// <i>Gateway</i>: The ID of the privacy contact at the registry for this domain when applicable
        /// </summary>
        [DataMember(Name = "privacyContactId", EmitDefaultValue = false)]
        public string? PrivacyContactId
        {
            get{ return _PrivacyContactId;}
            set
            {
                _PrivacyContactId = value;
                _flagPrivacyContactId = true;
            }
        }
        private string? _PrivacyContactId;
        private bool _flagPrivacyContactId;

        /// <summary>
        /// Whether PrivacyContactId is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PrivacyContactId was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePrivacyContactId()
        {
            return _flagPrivacyContactId;
        }
        /// <summary>
        /// Auto renewal period in months
        /// </summary>
        [DataMember(Name = "autoRenewPeriod", IsRequired = true, EmitDefaultValue = true)]
        public int AutoRenewPeriod
        {
            get{ return _AutoRenewPeriod;}
            set
            {
                _AutoRenewPeriod = value;
                _flagAutoRenewPeriod = true;
            }
        }
        private int _AutoRenewPeriod;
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
        /// <i>Gateway</i>: The premium category the domain is assigned to at the registry
        /// </summary>
        [DataMember(Name = "premiumCategory", EmitDefaultValue = false)]
        public string? PremiumCategory
        {
            get{ return _PremiumCategory;}
            set
            {
                _PremiumCategory = value;
                _flagPremiumCategory = true;
            }
        }
        private string? _PremiumCategory;
        private bool _flagPremiumCategory;

        /// <summary>
        /// Whether PremiumCategory is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PremiumCategory was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePremiumCategory()
        {
            return _flagPremiumCategory;
        }
        /// <summary>
        /// Gets or Sets Zone
        /// </summary>
        [DataMember(Name = "zone", EmitDefaultValue = false)]
        public DomainZone? Zone
        {
            get{ return _Zone;}
            set
            {
                _Zone = value;
                _flagZone = true;
            }
        }
        private DomainZone? _Zone;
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
        /// The handle of the registrant contact
        /// </summary>
        [DataMember(Name = "registrant", IsRequired = true, EmitDefaultValue = true)]
        public string Registrant
        {
            get{ return _Registrant;}
            set
            {
                _Registrant = value;
                _flagRegistrant = true;
            }
        }
        private string _Registrant;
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
        /// List of name servers used by the domain name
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
        /// List of child hosts created under the domain name
        /// </summary>
        [DataMember(Name = "childHosts", EmitDefaultValue = false)]
        public List<string>? ChildHosts
        {
            get{ return _ChildHosts;}
            set
            {
                _ChildHosts = value;
                _flagChildHosts = true;
            }
        }
        private List<string>? _ChildHosts;
        private bool _flagChildHosts;

        /// <summary>
        /// Whether ChildHosts is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ChildHosts was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeChildHosts()
        {
            return _flagChildHosts;
        }
        /// <summary>
        /// <i>Gateway</i>: The registry account the domain name is in
        /// </summary>
        [DataMember(Name = "registryAccount", EmitDefaultValue = false)]
        public string? RegistryAccount
        {
            get{ return _RegistryAccount;}
            set
            {
                _RegistryAccount = value;
                _flagRegistryAccount = true;
            }
        }
        private string? _RegistryAccount;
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
        /// The registry of the domain name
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
        /// The customer handle
        /// </summary>
        [DataMember(Name = "customer", IsRequired = true, EmitDefaultValue = true)]
        public string Customer
        {
            get{ return _Customer;}
            set
            {
                _Customer = value;
                _flagCustomer = true;
            }
        }
        private string _Customer;
        private bool _flagCustomer;

        /// <summary>
        /// Whether Customer is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Customer was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCustomer()
        {
            return _flagCustomer;
        }
        /// <summary>
        /// Privacy protect enabled
        /// </summary>
        [DataMember(Name = "privacyProtect", IsRequired = true, EmitDefaultValue = true)]
        public bool PrivacyProtect
        {
            get{ return _PrivacyProtect;}
            set
            {
                _PrivacyProtect = value;
                _flagPrivacyProtect = true;
            }
        }
        private bool _PrivacyProtect;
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
        /// If set to True, the domain is a premium domain where extra fees apply
        /// </summary>
        [DataMember(Name = "premium", IsRequired = true, EmitDefaultValue = true)]
        public bool Premium
        {
            get{ return _Premium;}
            set
            {
                _Premium = value;
                _flagPremium = true;
            }
        }
        private bool _Premium;
        private bool _flagPremium;

        /// <summary>
        /// Whether Premium is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Premium was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePremium()
        {
            return _flagPremium;
        }
        /// <summary>
        /// If set to True, the domain registered trough the gateway service
        /// </summary>
        [DataMember(Name = "gateway", IsRequired = true, EmitDefaultValue = true)]
        public bool Gateway
        {
            get{ return _Gateway;}
            set
            {
                _Gateway = value;
                _flagGateway = true;
            }
        }
        private bool _Gateway;
        private bool _flagGateway;

        /// <summary>
        /// Whether Gateway is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Gateway was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeGateway()
        {
            return _flagGateway;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class Domain {\n");
            sb.Append("  DomainName: ").Append(DomainName).Append("\n");
            sb.Append("  Contacts: ").Append(Contacts).Append("\n");
            sb.Append("  KeyData: ").Append(KeyData).Append("\n");
            sb.Append("  DsData: ").Append(DsData).Append("\n");
            sb.Append("  Roid: ").Append(Roid).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  Authcode: ").Append(Authcode).Append("\n");
            sb.Append("  CreatedDate: ").Append(CreatedDate).Append("\n");
            sb.Append("  LastWdrpNotificationDate: ").Append(LastWdrpNotificationDate).Append("\n");
            sb.Append("  LastErrpNotificationDate: ").Append(LastErrpNotificationDate).Append("\n");
            sb.Append("  UpdatedDate: ").Append(UpdatedDate).Append("\n");
            sb.Append("  ExpiryDate: ").Append(ExpiryDate).Append("\n");
            sb.Append("  LanguageCode: ").Append(LanguageCode).Append("\n");
            sb.Append("  AutoRenew: ").Append(AutoRenew).Append("\n");
            sb.Append("  PrivacyContactId: ").Append(PrivacyContactId).Append("\n");
            sb.Append("  AutoRenewPeriod: ").Append(AutoRenewPeriod).Append("\n");
            sb.Append("  PremiumCategory: ").Append(PremiumCategory).Append("\n");
            sb.Append("  Zone: ").Append(Zone).Append("\n");
            sb.Append("  Registrant: ").Append(Registrant).Append("\n");
            sb.Append("  Ns: ").Append(Ns).Append("\n");
            sb.Append("  ChildHosts: ").Append(ChildHosts).Append("\n");
            sb.Append("  RegistryAccount: ").Append(RegistryAccount).Append("\n");
            sb.Append("  Registry: ").Append(Registry).Append("\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  PrivacyProtect: ").Append(PrivacyProtect).Append("\n");
            sb.Append("  Premium: ").Append(Premium).Append("\n");
            sb.Append("  Gateway: ").Append(Gateway).Append("\n");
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
            // DomainName (string) maxLength
            if (this.DomainName != null && this.DomainName.Length > 255)
            {
                yield return new ValidationResult("Invalid value for DomainName, length must be less than 255.", new [] { "DomainName" });
            }

            // DomainName (string) minLength
            if (this.DomainName != null && this.DomainName.Length < 3)
            {
                yield return new ValidationResult("Invalid value for DomainName, length must be greater than 3.", new [] { "DomainName" });
            }

            yield break;
        }
    }

}
