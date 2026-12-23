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
    /// A domain as known at the registry
    /// </summary>
    [DataContract(Name = "DomainInfo")]
    public partial class DomainInfo : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DomainInfo" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected DomainInfo() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="DomainInfo" /> class.
        /// </summary>
        /// <param name="domainName">Domain name (required).</param>
        /// <param name="period">The registration period of the domain in months.</param>
        /// <param name="ns">Name servers.</param>
        /// <param name="childHosts">Child hosts, some registries do not list all child hosts if there are many.</param>
        /// <param name="registryDomainId">Domain id at registry.</param>
        /// <param name="createdDate">Created date.</param>
        /// <param name="expiryDate">Expiry date.</param>
        /// <param name="updatedDate">Updated date.</param>
        /// <param name="transferDate">Transfer date.</param>
        /// <param name="lastOutgoingTransferDate">Last outgoing transfer date.</param>
        /// <param name="lastIncomingTransferDate">Last incoming transfer date.</param>
        /// <param name="redemptionPeriodEndDate">Redemption period end date.</param>
        /// <param name="pendingDeletePeriodEndDate">Pending delete period end date.</param>
        /// <param name="autoRenewGracePeriodEndDate">Auto renew grace period end date.</param>
        /// <param name="renewGracePeriodEndDate">Renew grace period end date.</param>
        /// <param name="addGracePeriodEndDate">Add grace period end date.</param>
        /// <param name="transferGracePeriodEndDate">Transfer grace period end date.</param>
        /// <param name="transferProhibitedPeriodEndDate">Transfer prohibited period end date.</param>
        /// <param name="registrar">Registrar which domain is registered with..</param>
        /// <param name="lastRegistrar">Previous registrar which domain used to be registered with..</param>
        /// <param name="status">The status of a domain.</param>
        /// <param name="languageCode">Languagecode of domain.</param>
        /// <param name="autoRenew">Whether domain is being automatically renewed..</param>
        /// <param name="authCodeValidEndDate">Authcode validity end date.</param>
        /// <param name="autoRenewPeriod">Auto renewal period in months.</param>
        /// <param name="domainContacts">Domain contacts.</param>
        /// <param name="registrant">Registrant contact.</param>
        /// <param name="authcode">Authcode of domain. When a invalid auth code is supplied but it is possible to query the domain we will do that, except when type=AUTHCODE on the request. This means the supplied auth code is only valid when the response contains the same auth code..</param>
        /// <param name="keyData">Key data.</param>
        public DomainInfo(
            string domainName,
            int? period = default,
            List<HostInfo>? ns = default,
            List<HostInfo>? childHosts = default,
            string? registryDomainId = default,
            DateTime? createdDate = default,
            DateTime? expiryDate = default,
            DateTime? updatedDate = default,
            DateTime? transferDate = default,
            DateTime? lastOutgoingTransferDate = default,
            DateTime? lastIncomingTransferDate = default,
            DateTime? redemptionPeriodEndDate = default,
            DateTime? pendingDeletePeriodEndDate = default,
            DateTime? autoRenewGracePeriodEndDate = default,
            DateTime? renewGracePeriodEndDate = default,
            DateTime? addGracePeriodEndDate = default,
            DateTime? transferGracePeriodEndDate = default,
            DateTime? transferProhibitedPeriodEndDate = default,
            string? registrar = default,
            string? lastRegistrar = default,
            List<DomainStatus>? status = default,
            string? languageCode = default,
            bool? autoRenew = default,
            DateTime? authCodeValidEndDate = default,
            int? autoRenewPeriod = default,
            List<DomainContactInfo>? domainContacts = default,
            ContactInfo? registrant = default,
            string? authcode = default,
            List<KeyDataInfo>? keyData = default)
        {
            // to ensure "domainName" is required (not null)
            if (domainName == null)
            {
                throw new ArgumentNullException(nameof(domainName), "DomainInfo requires domainName");
            }
            this._DomainName = domainName;
            this._flagDomainName = true;
            if (period != null)
            {
                this._Period = period.Value;
                this._flagPeriod = true;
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
            this._RegistryDomainId = registryDomainId;
            if (this.RegistryDomainId != null)
            {
                this._flagRegistryDomainId = true;
            }
            if (createdDate != null)
            {
                this._CreatedDate = createdDate.Value;
                this._flagCreatedDate = true;
            }
            if (expiryDate != null)
            {
                this._ExpiryDate = expiryDate.Value;
                this._flagExpiryDate = true;
            }
            if (updatedDate != null)
            {
                this._UpdatedDate = updatedDate.Value;
                this._flagUpdatedDate = true;
            }
            if (transferDate != null)
            {
                this._TransferDate = transferDate.Value;
                this._flagTransferDate = true;
            }
            if (lastOutgoingTransferDate != null)
            {
                this._LastOutgoingTransferDate = lastOutgoingTransferDate.Value;
                this._flagLastOutgoingTransferDate = true;
            }
            if (lastIncomingTransferDate != null)
            {
                this._LastIncomingTransferDate = lastIncomingTransferDate.Value;
                this._flagLastIncomingTransferDate = true;
            }
            if (redemptionPeriodEndDate != null)
            {
                this._RedemptionPeriodEndDate = redemptionPeriodEndDate.Value;
                this._flagRedemptionPeriodEndDate = true;
            }
            if (pendingDeletePeriodEndDate != null)
            {
                this._PendingDeletePeriodEndDate = pendingDeletePeriodEndDate.Value;
                this._flagPendingDeletePeriodEndDate = true;
            }
            if (autoRenewGracePeriodEndDate != null)
            {
                this._AutoRenewGracePeriodEndDate = autoRenewGracePeriodEndDate.Value;
                this._flagAutoRenewGracePeriodEndDate = true;
            }
            if (renewGracePeriodEndDate != null)
            {
                this._RenewGracePeriodEndDate = renewGracePeriodEndDate.Value;
                this._flagRenewGracePeriodEndDate = true;
            }
            if (addGracePeriodEndDate != null)
            {
                this._AddGracePeriodEndDate = addGracePeriodEndDate.Value;
                this._flagAddGracePeriodEndDate = true;
            }
            if (transferGracePeriodEndDate != null)
            {
                this._TransferGracePeriodEndDate = transferGracePeriodEndDate.Value;
                this._flagTransferGracePeriodEndDate = true;
            }
            if (transferProhibitedPeriodEndDate != null)
            {
                this._TransferProhibitedPeriodEndDate = transferProhibitedPeriodEndDate.Value;
                this._flagTransferProhibitedPeriodEndDate = true;
            }
            this._Registrar = registrar;
            if (this.Registrar != null)
            {
                this._flagRegistrar = true;
            }
            this._LastRegistrar = lastRegistrar;
            if (this.LastRegistrar != null)
            {
                this._flagLastRegistrar = true;
            }
            this._Status = status;
            if (this.Status != null)
            {
                this._flagStatus = true;
            }
            this._LanguageCode = languageCode;
            if (this.LanguageCode != null)
            {
                this._flagLanguageCode = true;
            }
            if (autoRenew != null)
            {
                this._AutoRenew = autoRenew.Value;
                this._flagAutoRenew = true;
            }
            if (authCodeValidEndDate != null)
            {
                this._AuthCodeValidEndDate = authCodeValidEndDate.Value;
                this._flagAuthCodeValidEndDate = true;
            }
            if (autoRenewPeriod != null)
            {
                this._AutoRenewPeriod = autoRenewPeriod.Value;
                this._flagAutoRenewPeriod = true;
            }
            this._DomainContacts = domainContacts;
            if (this.DomainContacts != null)
            {
                this._flagDomainContacts = true;
            }
            this._Registrant = registrant;
            if (this.Registrant != null)
            {
                this._flagRegistrant = true;
            }
            this._Authcode = authcode;
            if (this.Authcode != null)
            {
                this._flagAuthcode = true;
            }
            this._KeyData = keyData;
            if (this.KeyData != null)
            {
                this._flagKeyData = true;
            }
        }

        /// <summary>
        /// Domain name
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
        /// The registration period of the domain in months
        /// </summary>
        [DataMember(Name = "period", EmitDefaultValue = true)]
        public int? Period
        {
            get{ return _Period;}
            set
            {
                _Period = value;
                _flagPeriod = true;
            }
        }
        private int? _Period;
        private bool _flagPeriod;

        /// <summary>
        /// Whether Period is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Period was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePeriod()
        {
            return _flagPeriod;
        }
        /// <summary>
        /// Name servers
        /// </summary>
        [DataMember(Name = "ns", EmitDefaultValue = false)]
        public List<HostInfo>? Ns
        {
            get{ return _Ns;}
            set
            {
                _Ns = value;
                _flagNs = true;
            }
        }
        private List<HostInfo>? _Ns;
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
        /// Child hosts, some registries do not list all child hosts if there are many
        /// </summary>
        [DataMember(Name = "childHosts", EmitDefaultValue = false)]
        public List<HostInfo>? ChildHosts
        {
            get{ return _ChildHosts;}
            set
            {
                _ChildHosts = value;
                _flagChildHosts = true;
            }
        }
        private List<HostInfo>? _ChildHosts;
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
        /// Domain id at registry
        /// </summary>
        [DataMember(Name = "registryDomainId", EmitDefaultValue = false)]
        public string? RegistryDomainId
        {
            get{ return _RegistryDomainId;}
            set
            {
                _RegistryDomainId = value;
                _flagRegistryDomainId = true;
            }
        }
        private string? _RegistryDomainId;
        private bool _flagRegistryDomainId;

        /// <summary>
        /// Whether RegistryDomainId is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RegistryDomainId was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistryDomainId()
        {
            return _flagRegistryDomainId;
        }
        /// <summary>
        /// Created date
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "createdDate", EmitDefaultValue = true)]
        public DateTime? CreatedDate
        {
            get{ return _CreatedDate;}
            set
            {
                _CreatedDate = value;
                _flagCreatedDate = true;
            }
        }
        private DateTime? _CreatedDate;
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
        /// Expiry date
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
        /// Updated date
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
        /// Transfer date
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "transferDate", EmitDefaultValue = true)]
        public DateTime? TransferDate
        {
            get{ return _TransferDate;}
            set
            {
                _TransferDate = value;
                _flagTransferDate = true;
            }
        }
        private DateTime? _TransferDate;
        private bool _flagTransferDate;

        /// <summary>
        /// Whether TransferDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when TransferDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTransferDate()
        {
            return _flagTransferDate;
        }
        /// <summary>
        /// Last outgoing transfer date
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "lastOutgoingTransferDate", EmitDefaultValue = true)]
        public DateTime? LastOutgoingTransferDate
        {
            get{ return _LastOutgoingTransferDate;}
            set
            {
                _LastOutgoingTransferDate = value;
                _flagLastOutgoingTransferDate = true;
            }
        }
        private DateTime? _LastOutgoingTransferDate;
        private bool _flagLastOutgoingTransferDate;

        /// <summary>
        /// Whether LastOutgoingTransferDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when LastOutgoingTransferDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLastOutgoingTransferDate()
        {
            return _flagLastOutgoingTransferDate;
        }
        /// <summary>
        /// Last incoming transfer date
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "lastIncomingTransferDate", EmitDefaultValue = true)]
        public DateTime? LastIncomingTransferDate
        {
            get{ return _LastIncomingTransferDate;}
            set
            {
                _LastIncomingTransferDate = value;
                _flagLastIncomingTransferDate = true;
            }
        }
        private DateTime? _LastIncomingTransferDate;
        private bool _flagLastIncomingTransferDate;

        /// <summary>
        /// Whether LastIncomingTransferDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when LastIncomingTransferDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLastIncomingTransferDate()
        {
            return _flagLastIncomingTransferDate;
        }
        /// <summary>
        /// Redemption period end date
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "redemptionPeriodEndDate", EmitDefaultValue = true)]
        public DateTime? RedemptionPeriodEndDate
        {
            get{ return _RedemptionPeriodEndDate;}
            set
            {
                _RedemptionPeriodEndDate = value;
                _flagRedemptionPeriodEndDate = true;
            }
        }
        private DateTime? _RedemptionPeriodEndDate;
        private bool _flagRedemptionPeriodEndDate;

        /// <summary>
        /// Whether RedemptionPeriodEndDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RedemptionPeriodEndDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRedemptionPeriodEndDate()
        {
            return _flagRedemptionPeriodEndDate;
        }
        /// <summary>
        /// Pending delete period end date
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "pendingDeletePeriodEndDate", EmitDefaultValue = true)]
        public DateTime? PendingDeletePeriodEndDate
        {
            get{ return _PendingDeletePeriodEndDate;}
            set
            {
                _PendingDeletePeriodEndDate = value;
                _flagPendingDeletePeriodEndDate = true;
            }
        }
        private DateTime? _PendingDeletePeriodEndDate;
        private bool _flagPendingDeletePeriodEndDate;

        /// <summary>
        /// Whether PendingDeletePeriodEndDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PendingDeletePeriodEndDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePendingDeletePeriodEndDate()
        {
            return _flagPendingDeletePeriodEndDate;
        }
        /// <summary>
        /// Auto renew grace period end date
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "autoRenewGracePeriodEndDate", EmitDefaultValue = true)]
        public DateTime? AutoRenewGracePeriodEndDate
        {
            get{ return _AutoRenewGracePeriodEndDate;}
            set
            {
                _AutoRenewGracePeriodEndDate = value;
                _flagAutoRenewGracePeriodEndDate = true;
            }
        }
        private DateTime? _AutoRenewGracePeriodEndDate;
        private bool _flagAutoRenewGracePeriodEndDate;

        /// <summary>
        /// Whether AutoRenewGracePeriodEndDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AutoRenewGracePeriodEndDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoRenewGracePeriodEndDate()
        {
            return _flagAutoRenewGracePeriodEndDate;
        }
        /// <summary>
        /// Renew grace period end date
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "renewGracePeriodEndDate", EmitDefaultValue = true)]
        public DateTime? RenewGracePeriodEndDate
        {
            get{ return _RenewGracePeriodEndDate;}
            set
            {
                _RenewGracePeriodEndDate = value;
                _flagRenewGracePeriodEndDate = true;
            }
        }
        private DateTime? _RenewGracePeriodEndDate;
        private bool _flagRenewGracePeriodEndDate;

        /// <summary>
        /// Whether RenewGracePeriodEndDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RenewGracePeriodEndDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRenewGracePeriodEndDate()
        {
            return _flagRenewGracePeriodEndDate;
        }
        /// <summary>
        /// Add grace period end date
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "addGracePeriodEndDate", EmitDefaultValue = true)]
        public DateTime? AddGracePeriodEndDate
        {
            get{ return _AddGracePeriodEndDate;}
            set
            {
                _AddGracePeriodEndDate = value;
                _flagAddGracePeriodEndDate = true;
            }
        }
        private DateTime? _AddGracePeriodEndDate;
        private bool _flagAddGracePeriodEndDate;

        /// <summary>
        /// Whether AddGracePeriodEndDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AddGracePeriodEndDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAddGracePeriodEndDate()
        {
            return _flagAddGracePeriodEndDate;
        }
        /// <summary>
        /// Transfer grace period end date
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "transferGracePeriodEndDate", EmitDefaultValue = true)]
        public DateTime? TransferGracePeriodEndDate
        {
            get{ return _TransferGracePeriodEndDate;}
            set
            {
                _TransferGracePeriodEndDate = value;
                _flagTransferGracePeriodEndDate = true;
            }
        }
        private DateTime? _TransferGracePeriodEndDate;
        private bool _flagTransferGracePeriodEndDate;

        /// <summary>
        /// Whether TransferGracePeriodEndDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when TransferGracePeriodEndDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTransferGracePeriodEndDate()
        {
            return _flagTransferGracePeriodEndDate;
        }
        /// <summary>
        /// Transfer prohibited period end date
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "transferProhibitedPeriodEndDate", EmitDefaultValue = true)]
        public DateTime? TransferProhibitedPeriodEndDate
        {
            get{ return _TransferProhibitedPeriodEndDate;}
            set
            {
                _TransferProhibitedPeriodEndDate = value;
                _flagTransferProhibitedPeriodEndDate = true;
            }
        }
        private DateTime? _TransferProhibitedPeriodEndDate;
        private bool _flagTransferProhibitedPeriodEndDate;

        /// <summary>
        /// Whether TransferProhibitedPeriodEndDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when TransferProhibitedPeriodEndDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTransferProhibitedPeriodEndDate()
        {
            return _flagTransferProhibitedPeriodEndDate;
        }
        /// <summary>
        /// Registrar which domain is registered with.
        /// </summary>
        [DataMember(Name = "registrar", EmitDefaultValue = false)]
        public string? Registrar
        {
            get{ return _Registrar;}
            set
            {
                _Registrar = value;
                _flagRegistrar = true;
            }
        }
        private string? _Registrar;
        private bool _flagRegistrar;

        /// <summary>
        /// Whether Registrar is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Registrar was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistrar()
        {
            return _flagRegistrar;
        }
        /// <summary>
        /// Previous registrar which domain used to be registered with.
        /// </summary>
        [DataMember(Name = "lastRegistrar", EmitDefaultValue = false)]
        public string? LastRegistrar
        {
            get{ return _LastRegistrar;}
            set
            {
                _LastRegistrar = value;
                _flagLastRegistrar = true;
            }
        }
        private string? _LastRegistrar;
        private bool _flagLastRegistrar;

        /// <summary>
        /// Whether LastRegistrar is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when LastRegistrar was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLastRegistrar()
        {
            return _flagLastRegistrar;
        }
        /// <summary>
        /// The status of a domain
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
        /// Languagecode of domain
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
        /// Whether domain is being automatically renewed.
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
        /// Authcode validity end date
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "authCodeValidEndDate", EmitDefaultValue = true)]
        public DateTime? AuthCodeValidEndDate
        {
            get{ return _AuthCodeValidEndDate;}
            set
            {
                _AuthCodeValidEndDate = value;
                _flagAuthCodeValidEndDate = true;
            }
        }
        private DateTime? _AuthCodeValidEndDate;
        private bool _flagAuthCodeValidEndDate;

        /// <summary>
        /// Whether AuthCodeValidEndDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AuthCodeValidEndDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAuthCodeValidEndDate()
        {
            return _flagAuthCodeValidEndDate;
        }
        /// <summary>
        /// Auto renewal period in months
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
        /// Domain contacts
        /// </summary>
        [DataMember(Name = "domainContacts", EmitDefaultValue = false)]
        public List<DomainContactInfo>? DomainContacts
        {
            get{ return _DomainContacts;}
            set
            {
                _DomainContacts = value;
                _flagDomainContacts = true;
            }
        }
        private List<DomainContactInfo>? _DomainContacts;
        private bool _flagDomainContacts;

        /// <summary>
        /// Whether DomainContacts is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DomainContacts was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDomainContacts()
        {
            return _flagDomainContacts;
        }
        /// <summary>
        /// Registrant contact
        /// </summary>
        [DataMember(Name = "registrant", EmitDefaultValue = false)]
        public ContactInfo? Registrant
        {
            get{ return _Registrant;}
            set
            {
                _Registrant = value;
                _flagRegistrant = true;
            }
        }
        private ContactInfo? _Registrant;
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
        /// Authcode of domain. When a invalid auth code is supplied but it is possible to query the domain we will do that, except when type=AUTHCODE on the request. This means the supplied auth code is only valid when the response contains the same auth code.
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
        /// Key data
        /// </summary>
        [DataMember(Name = "keyData", EmitDefaultValue = false)]
        public List<KeyDataInfo>? KeyData
        {
            get{ return _KeyData;}
            set
            {
                _KeyData = value;
                _flagKeyData = true;
            }
        }
        private List<KeyDataInfo>? _KeyData;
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class DomainInfo {\n");
            sb.Append("  DomainName: ").Append(DomainName).Append("\n");
            sb.Append("  Period: ").Append(Period).Append("\n");
            sb.Append("  Ns: ").Append(Ns).Append("\n");
            sb.Append("  ChildHosts: ").Append(ChildHosts).Append("\n");
            sb.Append("  RegistryDomainId: ").Append(RegistryDomainId).Append("\n");
            sb.Append("  CreatedDate: ").Append(CreatedDate).Append("\n");
            sb.Append("  ExpiryDate: ").Append(ExpiryDate).Append("\n");
            sb.Append("  UpdatedDate: ").Append(UpdatedDate).Append("\n");
            sb.Append("  TransferDate: ").Append(TransferDate).Append("\n");
            sb.Append("  LastOutgoingTransferDate: ").Append(LastOutgoingTransferDate).Append("\n");
            sb.Append("  LastIncomingTransferDate: ").Append(LastIncomingTransferDate).Append("\n");
            sb.Append("  RedemptionPeriodEndDate: ").Append(RedemptionPeriodEndDate).Append("\n");
            sb.Append("  PendingDeletePeriodEndDate: ").Append(PendingDeletePeriodEndDate).Append("\n");
            sb.Append("  AutoRenewGracePeriodEndDate: ").Append(AutoRenewGracePeriodEndDate).Append("\n");
            sb.Append("  RenewGracePeriodEndDate: ").Append(RenewGracePeriodEndDate).Append("\n");
            sb.Append("  AddGracePeriodEndDate: ").Append(AddGracePeriodEndDate).Append("\n");
            sb.Append("  TransferGracePeriodEndDate: ").Append(TransferGracePeriodEndDate).Append("\n");
            sb.Append("  TransferProhibitedPeriodEndDate: ").Append(TransferProhibitedPeriodEndDate).Append("\n");
            sb.Append("  Registrar: ").Append(Registrar).Append("\n");
            sb.Append("  LastRegistrar: ").Append(LastRegistrar).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  LanguageCode: ").Append(LanguageCode).Append("\n");
            sb.Append("  AutoRenew: ").Append(AutoRenew).Append("\n");
            sb.Append("  AuthCodeValidEndDate: ").Append(AuthCodeValidEndDate).Append("\n");
            sb.Append("  AutoRenewPeriod: ").Append(AutoRenewPeriod).Append("\n");
            sb.Append("  DomainContacts: ").Append(DomainContacts).Append("\n");
            sb.Append("  Registrant: ").Append(Registrant).Append("\n");
            sb.Append("  Authcode: ").Append(Authcode).Append("\n");
            sb.Append("  KeyData: ").Append(KeyData).Append("\n");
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
