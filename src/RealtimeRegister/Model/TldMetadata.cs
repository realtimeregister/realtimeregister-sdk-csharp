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
    /// The metadata for the TLD
    /// </summary>
    [DataContract(Name = "TldMetadata")]
    public partial class TldMetadata : IValidatableObject
    {

        /// <summary>
        /// Indication of the data publicly exposed over whois, port 43 and web
        /// </summary>

        [DataMember(Name = "whoisExposure", IsRequired = true, EmitDefaultValue = true)]
        public WhoisExposure WhoisExposure
        {
            get{ return _WhoisExposure;}
            set
            {
                _WhoisExposure = value;
                _flagWhoisExposure = true;
            }
        }
        private WhoisExposure _WhoisExposure;
        private bool _flagWhoisExposure;

        /// <summary>
        /// Whether WhoisExposure is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when WhoisExposure was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeWhoisExposure()
        {
            return _flagWhoisExposure;
        }

        /// <summary>
        /// Categorization specific to GDPR compliance
        /// </summary>

        [DataMember(Name = "gdprCategory", IsRequired = true, EmitDefaultValue = true)]
        public GdprCategory GdprCategory
        {
            get{ return _GdprCategory;}
            set
            {
                _GdprCategory = value;
                _flagGdprCategory = true;
            }
        }
        private GdprCategory _GdprCategory;
        private bool _flagGdprCategory;

        /// <summary>
        /// Whether GdprCategory is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when GdprCategory was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeGdprCategory()
        {
            return _flagGdprCategory;
        }

        /// <summary>
        /// Type of premium support the TLD offers
        /// </summary>

        [DataMember(Name = "premiumSupport", IsRequired = true, EmitDefaultValue = true)]
        public PremiumSupport PremiumSupport
        {
            get{ return _PremiumSupport;}
            set
            {
                _PremiumSupport = value;
                _flagPremiumSupport = true;
            }
        }
        private PremiumSupport _PremiumSupport;
        private bool _flagPremiumSupport;

        /// <summary>
        /// Whether PremiumSupport is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PremiumSupport was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePremiumSupport()
        {
            return _flagPremiumSupport;
        }

        /// <summary>
        /// Indicates if a renewal is charged when a transfer is initiated
        /// </summary>

        [DataMember(Name = "renewalOnTransfer", IsRequired = true, EmitDefaultValue = true)]
        public RenewalOnTransfer RenewalOnTransfer
        {
            get{ return _RenewalOnTransfer;}
            set
            {
                _RenewalOnTransfer = value;
                _flagRenewalOnTransfer = true;
            }
        }
        private RenewalOnTransfer _RenewalOnTransfer;
        private bool _flagRenewalOnTransfer;

        /// <summary>
        /// Whether RenewalOnTransfer is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RenewalOnTransfer was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRenewalOnTransfer()
        {
            return _flagRenewalOnTransfer;
        }

        /// <summary>
        /// When registrant change requires approval, indicates the allowed designated agent type. When the type is "BOTH", you can also use only "OLD" or "NEW"
        /// </summary>

        [DataMember(Name = "allowDesignatedAgent", EmitDefaultValue = true)]
        public ApprovalType? AllowDesignatedAgent
        {
            get{ return _AllowDesignatedAgent;}
            set
            {
                _AllowDesignatedAgent = value;
                _flagAllowDesignatedAgent = true;
            }
        }
        private ApprovalType? _AllowDesignatedAgent;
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
        /// Initializes a new instance of the <see cref="TldMetadata" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected TldMetadata() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="TldMetadata" /> class.
        /// </summary>
        /// <param name="addGracePeriod">The period in days in which a domain may be deleted and a conditional refund can be claimed.</param>
        /// <param name="adjustableAuthCode">Whether or not the auth code can be auto regenerated (required).</param>
        /// <param name="adminContacts">Restrictions on the admin contact.</param>
        /// <param name="allowedDnssecAlgorithms">The supported DNSSEC algorithms.</param>
        /// <param name="allowedDnssecRecords">Maximum number of allowed DNSSEC record types.</param>
        /// <param name="autoRenewDomainPeriods">List of supported periods for automatic domain renewal, in months (required).</param>
        /// <param name="autoRenewGracePeriod">The period in days in which an auto renewed domain may be deleted and a conditional refund can be claimed.</param>
        /// <param name="billingContacts">Restrictions on the billing contact.</param>
        /// <param name="contactProperties">Registry specific contact properties.</param>
        /// <param name="createDomainPeriods">List of supported periods with domain creation, in months (required).</param>
        /// <param name="creationRequiresPreValidation">Whether or not the domain creation is dependent on the registrant being validated (required).</param>
        /// <param name="verificationRequirements">The verification requirements for the registrant.</param>
        /// <param name="customAuthcodeSupport">Whether or not the auth code can be customized (required).</param>
        /// <param name="domainSyntax">Syntax restrictions on the domain name.</param>
        /// <param name="expiryDateOffset">The offset for the expiry date when the automatic domain renewal is started, in seconds.</param>
        /// <param name="nameservers">Restrictions on the name servers of the domain.</param>
        /// <param name="hosts">Restrictions on the addresses of a host.</param>
        /// <param name="pendingDeletePeriod">Domain deletion confirmation awaited by the registry, in days.</param>
        /// <param name="possibleClientDomainStatuses">Supported client domain statuses.</param>
        /// <param name="redemptionPeriod">The period in days in which a deleted domain can be restored.</param>
        /// <param name="registrant">Restrictions on the registrant contact.</param>
        /// <param name="renewDomainPeriods">List of supported periods with domain renewal, in months (required).</param>
        /// <param name="renewGracePeriod">The period in days in which a renewed domain may be deleted and a conditional refund can be claimed.</param>
        /// <param name="techContacts">Restrictions on the tech contact.</param>
        /// <param name="transferDomainPeriods">List of supported periods with domain transfer, in months.</param>
        /// <param name="transferFOA">Whether or not the transfer process requires accepting of FOA (required).</param>
        /// <param name="transferGracePeriod">The period in days in which a transferred domain may be deleted and a conditional refund can be claimed.</param>
        /// <param name="transferRequiresAuthcode">Whether or not the transfer process requires an auth code (required).</param>
        /// <param name="transferSupportsAuthcode">Whether or not the transfer process supports an auth code (required).</param>
        /// <param name="validationCategory">If validation is required, the name of the required validation category.</param>
        /// <param name="zoneCheck">Set if a zone check is performed by the registry, contains the url to the check form at the registry.</param>
        /// <param name="featuresAvailable">The features available for the TLD (required).</param>
        /// <param name="launchPhases">The launch phases available for the TLD.</param>
        /// <param name="registrantChangeApprovalRequired">Material changes to registrant data require IRTP-C approval (required).</param>
        /// <param name="registrantChangeTransferLock">The domain will be locked for transfer after registrant change (required).</param>
        /// <param name="jurisdiction">Applicable jurisdiction for registrations.</param>
        /// <param name="termsOfService">Link to registry terms of service applicable to registrations.</param>
        /// <param name="privacyPolicy">Link to registry privacy policy applicable to registrations.</param>
        /// <param name="whoisExposure">Indication of the data publicly exposed over whois, port 43 and web (required).</param>
        /// <param name="gdprCategory">Categorization specific to GDPR compliance (required).</param>
        /// <param name="registrationNotice">Notice that must be shown to the registrant during registration.</param>
        /// <param name="premiumSupport">Type of premium support the TLD offers (required).</param>
        /// <param name="restoreIncludesRenew">Indicates if the restore fee of a domain includes the renewal fee, or this is charged separately when necessary (required).</param>
        /// <param name="renewalOnTransfer">Indicates if a renewal is charged when a transfer is initiated (required).</param>
        /// <param name="allowDesignatedAgent">When registrant change requires approval, indicates the allowed designated agent type. When the type is "BOTH", you can also use only "OLD" or "NEW".</param>
        /// <param name="sendWdrpNotifications">Indicates whether RTR sends WDRP notification emails for this TLD.</param>
        /// <param name="sendErrpNotifications">Indicates whether RTR sends ERRP notification emails for this TLD.</param>
        /// <param name="transferLockDays">How long a domain is locked after a transfer, in days.</param>
        public TldMetadata(
            bool adjustableAuthCode,
            List<int> autoRenewDomainPeriods,
            List<int> createDomainPeriods,
            bool creationRequiresPreValidation,
            bool customAuthcodeSupport,
            List<int> renewDomainPeriods,
            bool transferFOA,
            bool transferRequiresAuthcode,
            bool transferSupportsAuthcode,
            List<TldFeature> featuresAvailable,
            bool registrantChangeApprovalRequired,
            bool registrantChangeTransferLock,
            WhoisExposure whoisExposure,
            GdprCategory gdprCategory,
            PremiumSupport premiumSupport,
            bool restoreIncludesRenew,
            RenewalOnTransfer renewalOnTransfer,
            int? addGracePeriod = default,
            ContactRestrictions? adminContacts = default,
            List<int>? allowedDnssecAlgorithms = default,
            int? allowedDnssecRecords = default,
            int? autoRenewGracePeriod = default,
            ContactRestrictions? billingContacts = default,
            List<MetadataProperty>? contactProperties = default,
            List<VerificationRequirement>? verificationRequirements = default,
            DomainSyntax? domainSyntax = default,
            int? expiryDateOffset = default,
            NameserverRestrictions? nameservers = default,
            HostRestrictionsResponse? hosts = default,
            int? pendingDeletePeriod = default,
            List<DomainStatus>? possibleClientDomainStatuses = default,
            int? redemptionPeriod = default,
            RegistrantRestrictions? registrant = default,
            int? renewGracePeriod = default,
            ContactRestrictions? techContacts = default,
            List<int>? transferDomainPeriods = default,
            int? transferGracePeriod = default,
            string? validationCategory = default,
            string? zoneCheck = default,
            List<LaunchPhase>? launchPhases = default,
            string? jurisdiction = default,
            string? termsOfService = default,
            string? privacyPolicy = default,
            string? registrationNotice = default,
            ApprovalType? allowDesignatedAgent = default,
            bool? sendWdrpNotifications = default,
            bool? sendErrpNotifications = default,
            int? transferLockDays = default)
        {
            this._AdjustableAuthCode = adjustableAuthCode;
            this._flagAdjustableAuthCode = true;
            // to ensure "autoRenewDomainPeriods" is required (not null)
            if (autoRenewDomainPeriods == null)
            {
                throw new ArgumentNullException(nameof(autoRenewDomainPeriods), "TldMetadata requires autoRenewDomainPeriods");
            }
            this._AutoRenewDomainPeriods = autoRenewDomainPeriods;
            this._flagAutoRenewDomainPeriods = true;
            // to ensure "createDomainPeriods" is required (not null)
            if (createDomainPeriods == null)
            {
                throw new ArgumentNullException(nameof(createDomainPeriods), "TldMetadata requires createDomainPeriods");
            }
            this._CreateDomainPeriods = createDomainPeriods;
            this._flagCreateDomainPeriods = true;
            this._CreationRequiresPreValidation = creationRequiresPreValidation;
            this._flagCreationRequiresPreValidation = true;
            this._CustomAuthcodeSupport = customAuthcodeSupport;
            this._flagCustomAuthcodeSupport = true;
            // to ensure "renewDomainPeriods" is required (not null)
            if (renewDomainPeriods == null)
            {
                throw new ArgumentNullException(nameof(renewDomainPeriods), "TldMetadata requires renewDomainPeriods");
            }
            this._RenewDomainPeriods = renewDomainPeriods;
            this._flagRenewDomainPeriods = true;
            this._TransferFOA = transferFOA;
            this._flagTransferFOA = true;
            this._TransferRequiresAuthcode = transferRequiresAuthcode;
            this._flagTransferRequiresAuthcode = true;
            this._TransferSupportsAuthcode = transferSupportsAuthcode;
            this._flagTransferSupportsAuthcode = true;
            // to ensure "featuresAvailable" is required (not null)
            if (featuresAvailable == null)
            {
                throw new ArgumentNullException(nameof(featuresAvailable), "TldMetadata requires featuresAvailable");
            }
            this._FeaturesAvailable = featuresAvailable;
            this._flagFeaturesAvailable = true;
            this._RegistrantChangeApprovalRequired = registrantChangeApprovalRequired;
            this._flagRegistrantChangeApprovalRequired = true;
            this._RegistrantChangeTransferLock = registrantChangeTransferLock;
            this._flagRegistrantChangeTransferLock = true;
            this._WhoisExposure = whoisExposure;
            this._flagWhoisExposure = true;
            this._GdprCategory = gdprCategory;
            this._flagGdprCategory = true;
            this._PremiumSupport = premiumSupport;
            this._flagPremiumSupport = true;
            this._RestoreIncludesRenew = restoreIncludesRenew;
            this._flagRestoreIncludesRenew = true;
            this._RenewalOnTransfer = renewalOnTransfer;
            this._flagRenewalOnTransfer = true;
            if (addGracePeriod != null)
            {
                this._AddGracePeriod = addGracePeriod.Value;
                this._flagAddGracePeriod = true;
            }
            this._AdminContacts = adminContacts;
            if (this.AdminContacts != null)
            {
                this._flagAdminContacts = true;
            }
            this._AllowedDnssecAlgorithms = allowedDnssecAlgorithms;
            if (this.AllowedDnssecAlgorithms != null)
            {
                this._flagAllowedDnssecAlgorithms = true;
            }
            if (allowedDnssecRecords != null)
            {
                this._AllowedDnssecRecords = allowedDnssecRecords.Value;
                this._flagAllowedDnssecRecords = true;
            }
            if (autoRenewGracePeriod != null)
            {
                this._AutoRenewGracePeriod = autoRenewGracePeriod.Value;
                this._flagAutoRenewGracePeriod = true;
            }
            this._BillingContacts = billingContacts;
            if (this.BillingContacts != null)
            {
                this._flagBillingContacts = true;
            }
            this._ContactProperties = contactProperties;
            if (this.ContactProperties != null)
            {
                this._flagContactProperties = true;
            }
            this._VerificationRequirements = verificationRequirements;
            if (this.VerificationRequirements != null)
            {
                this._flagVerificationRequirements = true;
            }
            this._DomainSyntax = domainSyntax;
            if (this.DomainSyntax != null)
            {
                this._flagDomainSyntax = true;
            }
            if (expiryDateOffset != null)
            {
                this._ExpiryDateOffset = expiryDateOffset.Value;
                this._flagExpiryDateOffset = true;
            }
            this._Nameservers = nameservers;
            if (this.Nameservers != null)
            {
                this._flagNameservers = true;
            }
            this._Hosts = hosts;
            if (this.Hosts != null)
            {
                this._flagHosts = true;
            }
            if (pendingDeletePeriod != null)
            {
                this._PendingDeletePeriod = pendingDeletePeriod.Value;
                this._flagPendingDeletePeriod = true;
            }
            this._PossibleClientDomainStatuses = possibleClientDomainStatuses;
            if (this.PossibleClientDomainStatuses != null)
            {
                this._flagPossibleClientDomainStatuses = true;
            }
            if (redemptionPeriod != null)
            {
                this._RedemptionPeriod = redemptionPeriod.Value;
                this._flagRedemptionPeriod = true;
            }
            this._Registrant = registrant;
            if (this.Registrant != null)
            {
                this._flagRegistrant = true;
            }
            if (renewGracePeriod != null)
            {
                this._RenewGracePeriod = renewGracePeriod.Value;
                this._flagRenewGracePeriod = true;
            }
            this._TechContacts = techContacts;
            if (this.TechContacts != null)
            {
                this._flagTechContacts = true;
            }
            this._TransferDomainPeriods = transferDomainPeriods;
            if (this.TransferDomainPeriods != null)
            {
                this._flagTransferDomainPeriods = true;
            }
            if (transferGracePeriod != null)
            {
                this._TransferGracePeriod = transferGracePeriod.Value;
                this._flagTransferGracePeriod = true;
            }
            this._ValidationCategory = validationCategory;
            if (this.ValidationCategory != null)
            {
                this._flagValidationCategory = true;
            }
            this._ZoneCheck = zoneCheck;
            if (this.ZoneCheck != null)
            {
                this._flagZoneCheck = true;
            }
            this._LaunchPhases = launchPhases;
            if (this.LaunchPhases != null)
            {
                this._flagLaunchPhases = true;
            }
            this._Jurisdiction = jurisdiction;
            if (this.Jurisdiction != null)
            {
                this._flagJurisdiction = true;
            }
            this._TermsOfService = termsOfService;
            if (this.TermsOfService != null)
            {
                this._flagTermsOfService = true;
            }
            this._PrivacyPolicy = privacyPolicy;
            if (this.PrivacyPolicy != null)
            {
                this._flagPrivacyPolicy = true;
            }
            this._RegistrationNotice = registrationNotice;
            if (this.RegistrationNotice != null)
            {
                this._flagRegistrationNotice = true;
            }
            if (allowDesignatedAgent != null)
            {
                this._AllowDesignatedAgent = allowDesignatedAgent.Value;
                this._flagAllowDesignatedAgent = true;
            }
            if (sendWdrpNotifications != null)
            {
                this._SendWdrpNotifications = sendWdrpNotifications.Value;
                this._flagSendWdrpNotifications = true;
            }
            if (sendErrpNotifications != null)
            {
                this._SendErrpNotifications = sendErrpNotifications.Value;
                this._flagSendErrpNotifications = true;
            }
            if (transferLockDays != null)
            {
                this._TransferLockDays = transferLockDays.Value;
                this._flagTransferLockDays = true;
            }
        }

        /// <summary>
        /// The period in days in which a domain may be deleted and a conditional refund can be claimed
        /// </summary>
        [DataMember(Name = "addGracePeriod", EmitDefaultValue = true)]
        public int? AddGracePeriod
        {
            get{ return _AddGracePeriod;}
            set
            {
                _AddGracePeriod = value;
                _flagAddGracePeriod = true;
            }
        }
        private int? _AddGracePeriod;
        private bool _flagAddGracePeriod;

        /// <summary>
        /// Whether AddGracePeriod is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AddGracePeriod was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAddGracePeriod()
        {
            return _flagAddGracePeriod;
        }
        /// <summary>
        /// Whether or not the auth code can be auto regenerated
        /// </summary>
        [DataMember(Name = "adjustableAuthCode", IsRequired = true, EmitDefaultValue = true)]
        public bool AdjustableAuthCode
        {
            get{ return _AdjustableAuthCode;}
            set
            {
                _AdjustableAuthCode = value;
                _flagAdjustableAuthCode = true;
            }
        }
        private bool _AdjustableAuthCode;
        private bool _flagAdjustableAuthCode;

        /// <summary>
        /// Whether AdjustableAuthCode is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AdjustableAuthCode was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAdjustableAuthCode()
        {
            return _flagAdjustableAuthCode;
        }
        /// <summary>
        /// Restrictions on the admin contact
        /// </summary>
        [DataMember(Name = "adminContacts", EmitDefaultValue = false)]
        public ContactRestrictions? AdminContacts
        {
            get{ return _AdminContacts;}
            set
            {
                _AdminContacts = value;
                _flagAdminContacts = true;
            }
        }
        private ContactRestrictions? _AdminContacts;
        private bool _flagAdminContacts;

        /// <summary>
        /// Whether AdminContacts is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AdminContacts was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAdminContacts()
        {
            return _flagAdminContacts;
        }
        /// <summary>
        /// The supported DNSSEC algorithms
        /// </summary>
        [DataMember(Name = "allowedDnssecAlgorithms", EmitDefaultValue = false)]
        public List<int>? AllowedDnssecAlgorithms
        {
            get{ return _AllowedDnssecAlgorithms;}
            set
            {
                _AllowedDnssecAlgorithms = value;
                _flagAllowedDnssecAlgorithms = true;
            }
        }
        private List<int>? _AllowedDnssecAlgorithms;
        private bool _flagAllowedDnssecAlgorithms;

        /// <summary>
        /// Whether AllowedDnssecAlgorithms is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AllowedDnssecAlgorithms was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAllowedDnssecAlgorithms()
        {
            return _flagAllowedDnssecAlgorithms;
        }
        /// <summary>
        /// Maximum number of allowed DNSSEC record types
        /// </summary>
        [DataMember(Name = "allowedDnssecRecords", EmitDefaultValue = true)]
        public int? AllowedDnssecRecords
        {
            get{ return _AllowedDnssecRecords;}
            set
            {
                _AllowedDnssecRecords = value;
                _flagAllowedDnssecRecords = true;
            }
        }
        private int? _AllowedDnssecRecords;
        private bool _flagAllowedDnssecRecords;

        /// <summary>
        /// Whether AllowedDnssecRecords is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AllowedDnssecRecords was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAllowedDnssecRecords()
        {
            return _flagAllowedDnssecRecords;
        }
        /// <summary>
        /// List of supported periods for automatic domain renewal, in months
        /// </summary>
        [DataMember(Name = "autoRenewDomainPeriods", IsRequired = true, EmitDefaultValue = true)]
        public List<int> AutoRenewDomainPeriods
        {
            get{ return _AutoRenewDomainPeriods;}
            set
            {
                _AutoRenewDomainPeriods = value;
                _flagAutoRenewDomainPeriods = true;
            }
        }
        private List<int> _AutoRenewDomainPeriods;
        private bool _flagAutoRenewDomainPeriods;

        /// <summary>
        /// Whether AutoRenewDomainPeriods is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AutoRenewDomainPeriods was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoRenewDomainPeriods()
        {
            return _flagAutoRenewDomainPeriods;
        }
        /// <summary>
        /// The period in days in which an auto renewed domain may be deleted and a conditional refund can be claimed
        /// </summary>
        [DataMember(Name = "autoRenewGracePeriod", EmitDefaultValue = true)]
        public int? AutoRenewGracePeriod
        {
            get{ return _AutoRenewGracePeriod;}
            set
            {
                _AutoRenewGracePeriod = value;
                _flagAutoRenewGracePeriod = true;
            }
        }
        private int? _AutoRenewGracePeriod;
        private bool _flagAutoRenewGracePeriod;

        /// <summary>
        /// Whether AutoRenewGracePeriod is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AutoRenewGracePeriod was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoRenewGracePeriod()
        {
            return _flagAutoRenewGracePeriod;
        }
        /// <summary>
        /// Restrictions on the billing contact
        /// </summary>
        [DataMember(Name = "billingContacts", EmitDefaultValue = false)]
        public ContactRestrictions? BillingContacts
        {
            get{ return _BillingContacts;}
            set
            {
                _BillingContacts = value;
                _flagBillingContacts = true;
            }
        }
        private ContactRestrictions? _BillingContacts;
        private bool _flagBillingContacts;

        /// <summary>
        /// Whether BillingContacts is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when BillingContacts was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeBillingContacts()
        {
            return _flagBillingContacts;
        }
        /// <summary>
        /// Registry specific contact properties
        /// </summary>
        [DataMember(Name = "contactProperties", EmitDefaultValue = false)]
        public List<MetadataProperty>? ContactProperties
        {
            get{ return _ContactProperties;}
            set
            {
                _ContactProperties = value;
                _flagContactProperties = true;
            }
        }
        private List<MetadataProperty>? _ContactProperties;
        private bool _flagContactProperties;

        /// <summary>
        /// Whether ContactProperties is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ContactProperties was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeContactProperties()
        {
            return _flagContactProperties;
        }
        /// <summary>
        /// List of supported periods with domain creation, in months
        /// </summary>
        [DataMember(Name = "createDomainPeriods", IsRequired = true, EmitDefaultValue = true)]
        public List<int> CreateDomainPeriods
        {
            get{ return _CreateDomainPeriods;}
            set
            {
                _CreateDomainPeriods = value;
                _flagCreateDomainPeriods = true;
            }
        }
        private List<int> _CreateDomainPeriods;
        private bool _flagCreateDomainPeriods;

        /// <summary>
        /// Whether CreateDomainPeriods is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when CreateDomainPeriods was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCreateDomainPeriods()
        {
            return _flagCreateDomainPeriods;
        }
        /// <summary>
        /// Whether or not the domain creation is dependent on the registrant being validated
        /// </summary>
        [DataMember(Name = "creationRequiresPreValidation", IsRequired = true, EmitDefaultValue = true)]
        public bool CreationRequiresPreValidation
        {
            get{ return _CreationRequiresPreValidation;}
            set
            {
                _CreationRequiresPreValidation = value;
                _flagCreationRequiresPreValidation = true;
            }
        }
        private bool _CreationRequiresPreValidation;
        private bool _flagCreationRequiresPreValidation;

        /// <summary>
        /// Whether CreationRequiresPreValidation is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when CreationRequiresPreValidation was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCreationRequiresPreValidation()
        {
            return _flagCreationRequiresPreValidation;
        }
        /// <summary>
        /// The verification requirements for the registrant
        /// </summary>
        [DataMember(Name = "verificationRequirements", EmitDefaultValue = false)]
        public List<VerificationRequirement>? VerificationRequirements
        {
            get{ return _VerificationRequirements;}
            set
            {
                _VerificationRequirements = value;
                _flagVerificationRequirements = true;
            }
        }
        private List<VerificationRequirement>? _VerificationRequirements;
        private bool _flagVerificationRequirements;

        /// <summary>
        /// Whether VerificationRequirements is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when VerificationRequirements was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeVerificationRequirements()
        {
            return _flagVerificationRequirements;
        }
        /// <summary>
        /// Whether or not the auth code can be customized
        /// </summary>
        [DataMember(Name = "customAuthcodeSupport", IsRequired = true, EmitDefaultValue = true)]
        public bool CustomAuthcodeSupport
        {
            get{ return _CustomAuthcodeSupport;}
            set
            {
                _CustomAuthcodeSupport = value;
                _flagCustomAuthcodeSupport = true;
            }
        }
        private bool _CustomAuthcodeSupport;
        private bool _flagCustomAuthcodeSupport;

        /// <summary>
        /// Whether CustomAuthcodeSupport is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when CustomAuthcodeSupport was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCustomAuthcodeSupport()
        {
            return _flagCustomAuthcodeSupport;
        }
        /// <summary>
        /// Syntax restrictions on the domain name
        /// </summary>
        [DataMember(Name = "domainSyntax", EmitDefaultValue = false)]
        public DomainSyntax? DomainSyntax
        {
            get{ return _DomainSyntax;}
            set
            {
                _DomainSyntax = value;
                _flagDomainSyntax = true;
            }
        }
        private DomainSyntax? _DomainSyntax;
        private bool _flagDomainSyntax;

        /// <summary>
        /// Whether DomainSyntax is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DomainSyntax was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDomainSyntax()
        {
            return _flagDomainSyntax;
        }
        /// <summary>
        /// The offset for the expiry date when the automatic domain renewal is started, in seconds
        /// </summary>
        [DataMember(Name = "expiryDateOffset", EmitDefaultValue = true)]
        public int? ExpiryDateOffset
        {
            get{ return _ExpiryDateOffset;}
            set
            {
                _ExpiryDateOffset = value;
                _flagExpiryDateOffset = true;
            }
        }
        private int? _ExpiryDateOffset;
        private bool _flagExpiryDateOffset;

        /// <summary>
        /// Whether ExpiryDateOffset is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ExpiryDateOffset was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeExpiryDateOffset()
        {
            return _flagExpiryDateOffset;
        }
        /// <summary>
        /// Restrictions on the name servers of the domain
        /// </summary>
        [DataMember(Name = "nameservers", EmitDefaultValue = false)]
        public NameserverRestrictions? Nameservers
        {
            get{ return _Nameservers;}
            set
            {
                _Nameservers = value;
                _flagNameservers = true;
            }
        }
        private NameserverRestrictions? _Nameservers;
        private bool _flagNameservers;

        /// <summary>
        /// Whether Nameservers is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Nameservers was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeNameservers()
        {
            return _flagNameservers;
        }
        /// <summary>
        /// Restrictions on the addresses of a host
        /// </summary>
        [DataMember(Name = "hosts", EmitDefaultValue = false)]
        public HostRestrictionsResponse? Hosts
        {
            get{ return _Hosts;}
            set
            {
                _Hosts = value;
                _flagHosts = true;
            }
        }
        private HostRestrictionsResponse? _Hosts;
        private bool _flagHosts;

        /// <summary>
        /// Whether Hosts is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Hosts was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeHosts()
        {
            return _flagHosts;
        }
        /// <summary>
        /// Domain deletion confirmation awaited by the registry, in days
        /// </summary>
        [DataMember(Name = "pendingDeletePeriod", EmitDefaultValue = true)]
        public int? PendingDeletePeriod
        {
            get{ return _PendingDeletePeriod;}
            set
            {
                _PendingDeletePeriod = value;
                _flagPendingDeletePeriod = true;
            }
        }
        private int? _PendingDeletePeriod;
        private bool _flagPendingDeletePeriod;

        /// <summary>
        /// Whether PendingDeletePeriod is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PendingDeletePeriod was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePendingDeletePeriod()
        {
            return _flagPendingDeletePeriod;
        }
        /// <summary>
        /// Supported client domain statuses
        /// </summary>
        [DataMember(Name = "possibleClientDomainStatuses", EmitDefaultValue = false)]
        public List<DomainStatus>? PossibleClientDomainStatuses
        {
            get{ return _PossibleClientDomainStatuses;}
            set
            {
                _PossibleClientDomainStatuses = value;
                _flagPossibleClientDomainStatuses = true;
            }
        }
        private List<DomainStatus>? _PossibleClientDomainStatuses;
        private bool _flagPossibleClientDomainStatuses;

        /// <summary>
        /// Whether PossibleClientDomainStatuses is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PossibleClientDomainStatuses was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePossibleClientDomainStatuses()
        {
            return _flagPossibleClientDomainStatuses;
        }
        /// <summary>
        /// The period in days in which a deleted domain can be restored
        /// </summary>
        [DataMember(Name = "redemptionPeriod", EmitDefaultValue = true)]
        public int? RedemptionPeriod
        {
            get{ return _RedemptionPeriod;}
            set
            {
                _RedemptionPeriod = value;
                _flagRedemptionPeriod = true;
            }
        }
        private int? _RedemptionPeriod;
        private bool _flagRedemptionPeriod;

        /// <summary>
        /// Whether RedemptionPeriod is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RedemptionPeriod was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRedemptionPeriod()
        {
            return _flagRedemptionPeriod;
        }
        /// <summary>
        /// Restrictions on the registrant contact
        /// </summary>
        [DataMember(Name = "registrant", EmitDefaultValue = false)]
        public RegistrantRestrictions? Registrant
        {
            get{ return _Registrant;}
            set
            {
                _Registrant = value;
                _flagRegistrant = true;
            }
        }
        private RegistrantRestrictions? _Registrant;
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
        /// List of supported periods with domain renewal, in months
        /// </summary>
        [DataMember(Name = "renewDomainPeriods", IsRequired = true, EmitDefaultValue = true)]
        public List<int> RenewDomainPeriods
        {
            get{ return _RenewDomainPeriods;}
            set
            {
                _RenewDomainPeriods = value;
                _flagRenewDomainPeriods = true;
            }
        }
        private List<int> _RenewDomainPeriods;
        private bool _flagRenewDomainPeriods;

        /// <summary>
        /// Whether RenewDomainPeriods is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RenewDomainPeriods was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRenewDomainPeriods()
        {
            return _flagRenewDomainPeriods;
        }
        /// <summary>
        /// The period in days in which a renewed domain may be deleted and a conditional refund can be claimed
        /// </summary>
        [DataMember(Name = "renewGracePeriod", EmitDefaultValue = true)]
        public int? RenewGracePeriod
        {
            get{ return _RenewGracePeriod;}
            set
            {
                _RenewGracePeriod = value;
                _flagRenewGracePeriod = true;
            }
        }
        private int? _RenewGracePeriod;
        private bool _flagRenewGracePeriod;

        /// <summary>
        /// Whether RenewGracePeriod is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RenewGracePeriod was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRenewGracePeriod()
        {
            return _flagRenewGracePeriod;
        }
        /// <summary>
        /// Restrictions on the tech contact
        /// </summary>
        [DataMember(Name = "techContacts", EmitDefaultValue = false)]
        public ContactRestrictions? TechContacts
        {
            get{ return _TechContacts;}
            set
            {
                _TechContacts = value;
                _flagTechContacts = true;
            }
        }
        private ContactRestrictions? _TechContacts;
        private bool _flagTechContacts;

        /// <summary>
        /// Whether TechContacts is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when TechContacts was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTechContacts()
        {
            return _flagTechContacts;
        }
        /// <summary>
        /// List of supported periods with domain transfer, in months
        /// </summary>
        [DataMember(Name = "transferDomainPeriods", EmitDefaultValue = false)]
        public List<int>? TransferDomainPeriods
        {
            get{ return _TransferDomainPeriods;}
            set
            {
                _TransferDomainPeriods = value;
                _flagTransferDomainPeriods = true;
            }
        }
        private List<int>? _TransferDomainPeriods;
        private bool _flagTransferDomainPeriods;

        /// <summary>
        /// Whether TransferDomainPeriods is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when TransferDomainPeriods was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTransferDomainPeriods()
        {
            return _flagTransferDomainPeriods;
        }
        /// <summary>
        /// Whether or not the transfer process requires accepting of FOA
        /// </summary>
        [DataMember(Name = "transferFOA", IsRequired = true, EmitDefaultValue = true)]
        public bool TransferFOA
        {
            get{ return _TransferFOA;}
            set
            {
                _TransferFOA = value;
                _flagTransferFOA = true;
            }
        }
        private bool _TransferFOA;
        private bool _flagTransferFOA;

        /// <summary>
        /// Whether TransferFOA is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when TransferFOA was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTransferFOA()
        {
            return _flagTransferFOA;
        }
        /// <summary>
        /// The period in days in which a transferred domain may be deleted and a conditional refund can be claimed
        /// </summary>
        [DataMember(Name = "transferGracePeriod", EmitDefaultValue = true)]
        public int? TransferGracePeriod
        {
            get{ return _TransferGracePeriod;}
            set
            {
                _TransferGracePeriod = value;
                _flagTransferGracePeriod = true;
            }
        }
        private int? _TransferGracePeriod;
        private bool _flagTransferGracePeriod;

        /// <summary>
        /// Whether TransferGracePeriod is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when TransferGracePeriod was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTransferGracePeriod()
        {
            return _flagTransferGracePeriod;
        }
        /// <summary>
        /// Whether or not the transfer process requires an auth code
        /// </summary>
        [DataMember(Name = "transferRequiresAuthcode", IsRequired = true, EmitDefaultValue = true)]
        public bool TransferRequiresAuthcode
        {
            get{ return _TransferRequiresAuthcode;}
            set
            {
                _TransferRequiresAuthcode = value;
                _flagTransferRequiresAuthcode = true;
            }
        }
        private bool _TransferRequiresAuthcode;
        private bool _flagTransferRequiresAuthcode;

        /// <summary>
        /// Whether TransferRequiresAuthcode is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when TransferRequiresAuthcode was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTransferRequiresAuthcode()
        {
            return _flagTransferRequiresAuthcode;
        }
        /// <summary>
        /// Whether or not the transfer process supports an auth code
        /// </summary>
        [DataMember(Name = "transferSupportsAuthcode", IsRequired = true, EmitDefaultValue = true)]
        public bool TransferSupportsAuthcode
        {
            get{ return _TransferSupportsAuthcode;}
            set
            {
                _TransferSupportsAuthcode = value;
                _flagTransferSupportsAuthcode = true;
            }
        }
        private bool _TransferSupportsAuthcode;
        private bool _flagTransferSupportsAuthcode;

        /// <summary>
        /// Whether TransferSupportsAuthcode is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when TransferSupportsAuthcode was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTransferSupportsAuthcode()
        {
            return _flagTransferSupportsAuthcode;
        }
        /// <summary>
        /// If validation is required, the name of the required validation category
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
        /// Set if a zone check is performed by the registry, contains the url to the check form at the registry
        /// </summary>
        [DataMember(Name = "zoneCheck", EmitDefaultValue = false)]
        public string? ZoneCheck
        {
            get{ return _ZoneCheck;}
            set
            {
                _ZoneCheck = value;
                _flagZoneCheck = true;
            }
        }
        private string? _ZoneCheck;
        private bool _flagZoneCheck;

        /// <summary>
        /// Whether ZoneCheck is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ZoneCheck was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeZoneCheck()
        {
            return _flagZoneCheck;
        }
        /// <summary>
        /// The features available for the TLD
        /// </summary>
        [DataMember(Name = "featuresAvailable", IsRequired = true, EmitDefaultValue = true)]
        public List<TldFeature> FeaturesAvailable
        {
            get{ return _FeaturesAvailable;}
            set
            {
                _FeaturesAvailable = value;
                _flagFeaturesAvailable = true;
            }
        }
        private List<TldFeature> _FeaturesAvailable;
        private bool _flagFeaturesAvailable;

        /// <summary>
        /// Whether FeaturesAvailable is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when FeaturesAvailable was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeFeaturesAvailable()
        {
            return _flagFeaturesAvailable;
        }
        /// <summary>
        /// The launch phases available for the TLD
        /// </summary>
        [DataMember(Name = "launchPhases", EmitDefaultValue = false)]
        public List<LaunchPhase>? LaunchPhases
        {
            get{ return _LaunchPhases;}
            set
            {
                _LaunchPhases = value;
                _flagLaunchPhases = true;
            }
        }
        private List<LaunchPhase>? _LaunchPhases;
        private bool _flagLaunchPhases;

        /// <summary>
        /// Whether LaunchPhases is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when LaunchPhases was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLaunchPhases()
        {
            return _flagLaunchPhases;
        }
        /// <summary>
        /// Material changes to registrant data require IRTP-C approval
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
        /// The domain will be locked for transfer after registrant change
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
        /// Applicable jurisdiction for registrations
        /// </summary>
        [DataMember(Name = "jurisdiction", EmitDefaultValue = false)]
        public string? Jurisdiction
        {
            get{ return _Jurisdiction;}
            set
            {
                _Jurisdiction = value;
                _flagJurisdiction = true;
            }
        }
        private string? _Jurisdiction;
        private bool _flagJurisdiction;

        /// <summary>
        /// Whether Jurisdiction is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Jurisdiction was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeJurisdiction()
        {
            return _flagJurisdiction;
        }
        /// <summary>
        /// Link to registry terms of service applicable to registrations
        /// </summary>
        [DataMember(Name = "termsOfService", EmitDefaultValue = false)]
        public string? TermsOfService
        {
            get{ return _TermsOfService;}
            set
            {
                _TermsOfService = value;
                _flagTermsOfService = true;
            }
        }
        private string? _TermsOfService;
        private bool _flagTermsOfService;

        /// <summary>
        /// Whether TermsOfService is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when TermsOfService was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTermsOfService()
        {
            return _flagTermsOfService;
        }
        /// <summary>
        /// Link to registry privacy policy applicable to registrations
        /// </summary>
        [DataMember(Name = "privacyPolicy", EmitDefaultValue = false)]
        public string? PrivacyPolicy
        {
            get{ return _PrivacyPolicy;}
            set
            {
                _PrivacyPolicy = value;
                _flagPrivacyPolicy = true;
            }
        }
        private string? _PrivacyPolicy;
        private bool _flagPrivacyPolicy;

        /// <summary>
        /// Whether PrivacyPolicy is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PrivacyPolicy was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePrivacyPolicy()
        {
            return _flagPrivacyPolicy;
        }
        /// <summary>
        /// Notice that must be shown to the registrant during registration
        /// </summary>
        [DataMember(Name = "registrationNotice", EmitDefaultValue = false)]
        public string? RegistrationNotice
        {
            get{ return _RegistrationNotice;}
            set
            {
                _RegistrationNotice = value;
                _flagRegistrationNotice = true;
            }
        }
        private string? _RegistrationNotice;
        private bool _flagRegistrationNotice;

        /// <summary>
        /// Whether RegistrationNotice is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RegistrationNotice was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistrationNotice()
        {
            return _flagRegistrationNotice;
        }
        /// <summary>
        /// Indicates if the restore fee of a domain includes the renewal fee, or this is charged separately when necessary
        /// </summary>
        [DataMember(Name = "restoreIncludesRenew", IsRequired = true, EmitDefaultValue = true)]
        public bool RestoreIncludesRenew
        {
            get{ return _RestoreIncludesRenew;}
            set
            {
                _RestoreIncludesRenew = value;
                _flagRestoreIncludesRenew = true;
            }
        }
        private bool _RestoreIncludesRenew;
        private bool _flagRestoreIncludesRenew;

        /// <summary>
        /// Whether RestoreIncludesRenew is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RestoreIncludesRenew was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRestoreIncludesRenew()
        {
            return _flagRestoreIncludesRenew;
        }
        /// <summary>
        /// Indicates whether RTR sends WDRP notification emails for this TLD
        /// </summary>
        [DataMember(Name = "sendWdrpNotifications", EmitDefaultValue = true)]
        public bool? SendWdrpNotifications
        {
            get{ return _SendWdrpNotifications;}
            set
            {
                _SendWdrpNotifications = value;
                _flagSendWdrpNotifications = true;
            }
        }
        private bool? _SendWdrpNotifications;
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
        /// Indicates whether RTR sends ERRP notification emails for this TLD
        /// </summary>
        [DataMember(Name = "sendErrpNotifications", EmitDefaultValue = true)]
        public bool? SendErrpNotifications
        {
            get{ return _SendErrpNotifications;}
            set
            {
                _SendErrpNotifications = value;
                _flagSendErrpNotifications = true;
            }
        }
        private bool? _SendErrpNotifications;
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
        /// How long a domain is locked after a transfer, in days
        /// </summary>
        [DataMember(Name = "transferLockDays", EmitDefaultValue = true)]
        public int? TransferLockDays
        {
            get{ return _TransferLockDays;}
            set
            {
                _TransferLockDays = value;
                _flagTransferLockDays = true;
            }
        }
        private int? _TransferLockDays;
        private bool _flagTransferLockDays;

        /// <summary>
        /// Whether TransferLockDays is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when TransferLockDays was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTransferLockDays()
        {
            return _flagTransferLockDays;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class TldMetadata {\n");
            sb.Append("  AddGracePeriod: ").Append(AddGracePeriod).Append("\n");
            sb.Append("  AdjustableAuthCode: ").Append(AdjustableAuthCode).Append("\n");
            sb.Append("  AdminContacts: ").Append(AdminContacts).Append("\n");
            sb.Append("  AllowedDnssecAlgorithms: ").Append(AllowedDnssecAlgorithms).Append("\n");
            sb.Append("  AllowedDnssecRecords: ").Append(AllowedDnssecRecords).Append("\n");
            sb.Append("  AutoRenewDomainPeriods: ").Append(AutoRenewDomainPeriods).Append("\n");
            sb.Append("  AutoRenewGracePeriod: ").Append(AutoRenewGracePeriod).Append("\n");
            sb.Append("  BillingContacts: ").Append(BillingContacts).Append("\n");
            sb.Append("  ContactProperties: ").Append(ContactProperties).Append("\n");
            sb.Append("  CreateDomainPeriods: ").Append(CreateDomainPeriods).Append("\n");
            sb.Append("  CreationRequiresPreValidation: ").Append(CreationRequiresPreValidation).Append("\n");
            sb.Append("  VerificationRequirements: ").Append(VerificationRequirements).Append("\n");
            sb.Append("  CustomAuthcodeSupport: ").Append(CustomAuthcodeSupport).Append("\n");
            sb.Append("  DomainSyntax: ").Append(DomainSyntax).Append("\n");
            sb.Append("  ExpiryDateOffset: ").Append(ExpiryDateOffset).Append("\n");
            sb.Append("  Nameservers: ").Append(Nameservers).Append("\n");
            sb.Append("  Hosts: ").Append(Hosts).Append("\n");
            sb.Append("  PendingDeletePeriod: ").Append(PendingDeletePeriod).Append("\n");
            sb.Append("  PossibleClientDomainStatuses: ").Append(PossibleClientDomainStatuses).Append("\n");
            sb.Append("  RedemptionPeriod: ").Append(RedemptionPeriod).Append("\n");
            sb.Append("  Registrant: ").Append(Registrant).Append("\n");
            sb.Append("  RenewDomainPeriods: ").Append(RenewDomainPeriods).Append("\n");
            sb.Append("  RenewGracePeriod: ").Append(RenewGracePeriod).Append("\n");
            sb.Append("  TechContacts: ").Append(TechContacts).Append("\n");
            sb.Append("  TransferDomainPeriods: ").Append(TransferDomainPeriods).Append("\n");
            sb.Append("  TransferFOA: ").Append(TransferFOA).Append("\n");
            sb.Append("  TransferGracePeriod: ").Append(TransferGracePeriod).Append("\n");
            sb.Append("  TransferRequiresAuthcode: ").Append(TransferRequiresAuthcode).Append("\n");
            sb.Append("  TransferSupportsAuthcode: ").Append(TransferSupportsAuthcode).Append("\n");
            sb.Append("  ValidationCategory: ").Append(ValidationCategory).Append("\n");
            sb.Append("  ZoneCheck: ").Append(ZoneCheck).Append("\n");
            sb.Append("  FeaturesAvailable: ").Append(FeaturesAvailable).Append("\n");
            sb.Append("  LaunchPhases: ").Append(LaunchPhases).Append("\n");
            sb.Append("  RegistrantChangeApprovalRequired: ").Append(RegistrantChangeApprovalRequired).Append("\n");
            sb.Append("  RegistrantChangeTransferLock: ").Append(RegistrantChangeTransferLock).Append("\n");
            sb.Append("  Jurisdiction: ").Append(Jurisdiction).Append("\n");
            sb.Append("  TermsOfService: ").Append(TermsOfService).Append("\n");
            sb.Append("  PrivacyPolicy: ").Append(PrivacyPolicy).Append("\n");
            sb.Append("  WhoisExposure: ").Append(WhoisExposure).Append("\n");
            sb.Append("  GdprCategory: ").Append(GdprCategory).Append("\n");
            sb.Append("  RegistrationNotice: ").Append(RegistrationNotice).Append("\n");
            sb.Append("  PremiumSupport: ").Append(PremiumSupport).Append("\n");
            sb.Append("  RestoreIncludesRenew: ").Append(RestoreIncludesRenew).Append("\n");
            sb.Append("  RenewalOnTransfer: ").Append(RenewalOnTransfer).Append("\n");
            sb.Append("  AllowDesignatedAgent: ").Append(AllowDesignatedAgent).Append("\n");
            sb.Append("  SendWdrpNotifications: ").Append(SendWdrpNotifications).Append("\n");
            sb.Append("  SendErrpNotifications: ").Append(SendErrpNotifications).Append("\n");
            sb.Append("  TransferLockDays: ").Append(TransferLockDays).Append("\n");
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
