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
    /// The command of a customer update process.
    /// </summary>
    [DataContract(Name = "UpdateCustomerCommand")]
    public partial class UpdateCustomerCommand : IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Gender
        /// </summary>

        [DataMember(Name = "gender", EmitDefaultValue = true)]
        public Gender? Gender
        {
            get{ return _Gender;}
            set
            {
                _Gender = value;
                _flagGender = true;
            }
        }
        private Gender? _Gender;
        private bool _flagGender;

        /// <summary>
        /// Whether Gender is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Gender was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeGender()
        {
            return _flagGender;
        }

        /// <summary>
        /// Gets or Sets DefaultPrivacyProtectSetting
        /// </summary>

        [DataMember(Name = "defaultPrivacyProtectSetting", EmitDefaultValue = true)]
        public PrivacyProtectSetting? DefaultPrivacyProtectSetting
        {
            get{ return _DefaultPrivacyProtectSetting;}
            set
            {
                _DefaultPrivacyProtectSetting = value;
                _flagDefaultPrivacyProtectSetting = true;
            }
        }
        private PrivacyProtectSetting? _DefaultPrivacyProtectSetting;
        private bool _flagDefaultPrivacyProtectSetting;

        /// <summary>
        /// Whether DefaultPrivacyProtectSetting is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DefaultPrivacyProtectSetting was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDefaultPrivacyProtectSetting()
        {
            return _flagDefaultPrivacyProtectSetting;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateCustomerCommand" /> class.
        /// </summary>
        /// <param name="organization">organization.</param>
        /// <param name="name">name.</param>
        /// <param name="gender">gender.</param>
        /// <param name="addressLine">addressLine.</param>
        /// <param name="postalCode">postalCode.</param>
        /// <param name="city">city.</param>
        /// <param name="state">state.</param>
        /// <param name="country">country.</param>
        /// <param name="email">email.</param>
        /// <param name="voice">voice.</param>
        /// <param name="fax">fax.</param>
        /// <param name="vatNumber">vatNumber.</param>
        /// <param name="roles">roles.</param>
        /// <param name="coc">coc.</param>
        /// <param name="features">features.</param>
        /// <param name="properties">properties.</param>
        /// <param name="sendErrpNotifications">sendErrpNotifications.</param>
        /// <param name="defaultPrivacyProtectSetting">defaultPrivacyProtectSetting.</param>
        /// <param name="abuseContact">abuseContact.</param>
        /// <param name="dataProtectionOfficer">dataProtectionOfficer.</param>
        /// <param name="gdprRepresentative">gdprRepresentative.</param>
        /// <param name="concurrencyLimit">concurrencyLimit.</param>
        /// <param name="allowInternalTransfer">allowInternalTransfer.</param>
        /// <param name="autoAddClientTransferProhibited">autoAddClientTransferProhibited.</param>
        /// <param name="pleskAccount">pleskAccount.</param>
        /// <param name="webhookSettings">webhookSettings.</param>
        public UpdateCustomerCommand(
            string? organization = default,
            string? name = default,
            Gender? gender = default,
            List<string>? addressLine = default,
            string? postalCode = default,
            string? city = default,
            string? state = default,
            string? country = default,
            string? email = default,
            string? voice = default,
            string? fax = default,
            string? vatNumber = default,
            List<string>? roles = default,
            string? coc = default,
            List<CustomerFeature>? features = default,
            Dictionary<string, string>? properties = default,
            bool? sendErrpNotifications = default,
            PrivacyProtectSetting? defaultPrivacyProtectSetting = default,
            string? abuseContact = default,
            string? dataProtectionOfficer = default,
            string? gdprRepresentative = default,
            int? concurrencyLimit = default,
            bool? allowInternalTransfer = default,
            bool? autoAddClientTransferProhibited = default,
            string? pleskAccount = default,
            WebhookSettings? webhookSettings = default)
        {
            this._Organization = organization;
            if (this.Organization != null)
            {
                this._flagOrganization = true;
            }
            this._Name = name;
            if (this.Name != null)
            {
                this._flagName = true;
            }
            if (gender != null)
            {
                this._Gender = gender.Value;
                this._flagGender = true;
            }
            this._AddressLine = addressLine;
            if (this.AddressLine != null)
            {
                this._flagAddressLine = true;
            }
            this._PostalCode = postalCode;
            if (this.PostalCode != null)
            {
                this._flagPostalCode = true;
            }
            this._City = city;
            if (this.City != null)
            {
                this._flagCity = true;
            }
            this._State = state;
            if (this.State != null)
            {
                this._flagState = true;
            }
            this._Country = country;
            if (this.Country != null)
            {
                this._flagCountry = true;
            }
            this._Email = email;
            if (this.Email != null)
            {
                this._flagEmail = true;
            }
            this._Voice = voice;
            if (this.Voice != null)
            {
                this._flagVoice = true;
            }
            this._Fax = fax;
            if (this.Fax != null)
            {
                this._flagFax = true;
            }
            this._VatNumber = vatNumber;
            if (this.VatNumber != null)
            {
                this._flagVatNumber = true;
            }
            this._Roles = roles;
            if (this.Roles != null)
            {
                this._flagRoles = true;
            }
            this._Coc = coc;
            if (this.Coc != null)
            {
                this._flagCoc = true;
            }
            this._Features = features;
            if (this.Features != null)
            {
                this._flagFeatures = true;
            }
            this._Properties = properties;
            if (this.Properties != null)
            {
                this._flagProperties = true;
            }
            if (sendErrpNotifications != null)
            {
                this._SendErrpNotifications = sendErrpNotifications.Value;
                this._flagSendErrpNotifications = true;
            }
            if (defaultPrivacyProtectSetting != null)
            {
                this._DefaultPrivacyProtectSetting = defaultPrivacyProtectSetting.Value;
                this._flagDefaultPrivacyProtectSetting = true;
            }
            this._AbuseContact = abuseContact;
            if (this.AbuseContact != null)
            {
                this._flagAbuseContact = true;
            }
            this._DataProtectionOfficer = dataProtectionOfficer;
            if (this.DataProtectionOfficer != null)
            {
                this._flagDataProtectionOfficer = true;
            }
            this._GdprRepresentative = gdprRepresentative;
            if (this.GdprRepresentative != null)
            {
                this._flagGdprRepresentative = true;
            }
            if (concurrencyLimit != null)
            {
                this._ConcurrencyLimit = concurrencyLimit.Value;
                this._flagConcurrencyLimit = true;
            }
            if (allowInternalTransfer != null)
            {
                this._AllowInternalTransfer = allowInternalTransfer.Value;
                this._flagAllowInternalTransfer = true;
            }
            if (autoAddClientTransferProhibited != null)
            {
                this._AutoAddClientTransferProhibited = autoAddClientTransferProhibited.Value;
                this._flagAutoAddClientTransferProhibited = true;
            }
            this._PleskAccount = pleskAccount;
            if (this.PleskAccount != null)
            {
                this._flagPleskAccount = true;
            }
            this._WebhookSettings = webhookSettings;
            if (this.WebhookSettings != null)
            {
                this._flagWebhookSettings = true;
            }
        }

        /// <summary>
        /// Gets or Sets Organization
        /// </summary>
        [DataMember(Name = "organization", EmitDefaultValue = false)]
        public string? Organization
        {
            get{ return _Organization;}
            set
            {
                _Organization = value;
                _flagOrganization = true;
            }
        }
        private string? _Organization;
        private bool _flagOrganization;

        /// <summary>
        /// Whether Organization is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Organization was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeOrganization()
        {
            return _flagOrganization;
        }
        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        [DataMember(Name = "name", EmitDefaultValue = false)]
        public string? Name
        {
            get{ return _Name;}
            set
            {
                _Name = value;
                _flagName = true;
            }
        }
        private string? _Name;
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
        /// Gets or Sets AddressLine
        /// </summary>
        [DataMember(Name = "addressLine", EmitDefaultValue = false)]
        public List<string>? AddressLine
        {
            get{ return _AddressLine;}
            set
            {
                _AddressLine = value;
                _flagAddressLine = true;
            }
        }
        private List<string>? _AddressLine;
        private bool _flagAddressLine;

        /// <summary>
        /// Whether AddressLine is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AddressLine was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAddressLine()
        {
            return _flagAddressLine;
        }
        /// <summary>
        /// Gets or Sets PostalCode
        /// </summary>
        [DataMember(Name = "postalCode", EmitDefaultValue = false)]
        public string? PostalCode
        {
            get{ return _PostalCode;}
            set
            {
                _PostalCode = value;
                _flagPostalCode = true;
            }
        }
        private string? _PostalCode;
        private bool _flagPostalCode;

        /// <summary>
        /// Whether PostalCode is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PostalCode was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePostalCode()
        {
            return _flagPostalCode;
        }
        /// <summary>
        /// Gets or Sets City
        /// </summary>
        [DataMember(Name = "city", EmitDefaultValue = false)]
        public string? City
        {
            get{ return _City;}
            set
            {
                _City = value;
                _flagCity = true;
            }
        }
        private string? _City;
        private bool _flagCity;

        /// <summary>
        /// Whether City is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when City was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCity()
        {
            return _flagCity;
        }
        /// <summary>
        /// Gets or Sets State
        /// </summary>
        [DataMember(Name = "state", EmitDefaultValue = false)]
        public string? State
        {
            get{ return _State;}
            set
            {
                _State = value;
                _flagState = true;
            }
        }
        private string? _State;
        private bool _flagState;

        /// <summary>
        /// Whether State is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when State was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeState()
        {
            return _flagState;
        }
        /// <summary>
        /// Gets or Sets Country
        /// </summary>
        [DataMember(Name = "country", EmitDefaultValue = false)]
        public string? Country
        {
            get{ return _Country;}
            set
            {
                _Country = value;
                _flagCountry = true;
            }
        }
        private string? _Country;
        private bool _flagCountry;

        /// <summary>
        /// Whether Country is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Country was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCountry()
        {
            return _flagCountry;
        }
        /// <summary>
        /// Gets or Sets Email
        /// </summary>
        [DataMember(Name = "email", EmitDefaultValue = false)]
        public string? Email
        {
            get{ return _Email;}
            set
            {
                _Email = value;
                _flagEmail = true;
            }
        }
        private string? _Email;
        private bool _flagEmail;

        /// <summary>
        /// Whether Email is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Email was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeEmail()
        {
            return _flagEmail;
        }
        /// <summary>
        /// Gets or Sets Voice
        /// </summary>
        [DataMember(Name = "voice", EmitDefaultValue = false)]
        public string? Voice
        {
            get{ return _Voice;}
            set
            {
                _Voice = value;
                _flagVoice = true;
            }
        }
        private string? _Voice;
        private bool _flagVoice;

        /// <summary>
        /// Whether Voice is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Voice was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeVoice()
        {
            return _flagVoice;
        }
        /// <summary>
        /// Gets or Sets Fax
        /// </summary>
        [DataMember(Name = "fax", EmitDefaultValue = false)]
        public string? Fax
        {
            get{ return _Fax;}
            set
            {
                _Fax = value;
                _flagFax = true;
            }
        }
        private string? _Fax;
        private bool _flagFax;

        /// <summary>
        /// Whether Fax is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Fax was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeFax()
        {
            return _flagFax;
        }
        /// <summary>
        /// Gets or Sets VatNumber
        /// </summary>
        [DataMember(Name = "vatNumber", EmitDefaultValue = false)]
        public string? VatNumber
        {
            get{ return _VatNumber;}
            set
            {
                _VatNumber = value;
                _flagVatNumber = true;
            }
        }
        private string? _VatNumber;
        private bool _flagVatNumber;

        /// <summary>
        /// Whether VatNumber is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when VatNumber was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeVatNumber()
        {
            return _flagVatNumber;
        }
        /// <summary>
        /// Gets or Sets Roles
        /// </summary>
        [DataMember(Name = "roles", EmitDefaultValue = false)]
        public List<string>? Roles
        {
            get{ return _Roles;}
            set
            {
                _Roles = value;
                _flagRoles = true;
            }
        }
        private List<string>? _Roles;
        private bool _flagRoles;

        /// <summary>
        /// Whether Roles is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Roles was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRoles()
        {
            return _flagRoles;
        }
        /// <summary>
        /// Gets or Sets Coc
        /// </summary>
        [DataMember(Name = "coc", EmitDefaultValue = false)]
        public string? Coc
        {
            get{ return _Coc;}
            set
            {
                _Coc = value;
                _flagCoc = true;
            }
        }
        private string? _Coc;
        private bool _flagCoc;

        /// <summary>
        /// Whether Coc is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Coc was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCoc()
        {
            return _flagCoc;
        }
        /// <summary>
        /// Gets or Sets Features
        /// </summary>
        [DataMember(Name = "features", EmitDefaultValue = false)]
        public List<CustomerFeature>? Features
        {
            get{ return _Features;}
            set
            {
                _Features = value;
                _flagFeatures = true;
            }
        }
        private List<CustomerFeature>? _Features;
        private bool _flagFeatures;

        /// <summary>
        /// Whether Features is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Features was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeFeatures()
        {
            return _flagFeatures;
        }
        /// <summary>
        /// Gets or Sets Properties
        /// </summary>
        [DataMember(Name = "properties", EmitDefaultValue = false)]
        public Dictionary<string, string>? Properties
        {
            get{ return _Properties;}
            set
            {
                _Properties = value;
                _flagProperties = true;
            }
        }
        private Dictionary<string, string>? _Properties;
        private bool _flagProperties;

        /// <summary>
        /// Whether Properties is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Properties was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProperties()
        {
            return _flagProperties;
        }
        /// <summary>
        /// Gets or Sets SendErrpNotifications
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
        /// Gets or Sets AbuseContact
        /// </summary>
        [DataMember(Name = "abuseContact", EmitDefaultValue = false)]
        public string? AbuseContact
        {
            get{ return _AbuseContact;}
            set
            {
                _AbuseContact = value;
                _flagAbuseContact = true;
            }
        }
        private string? _AbuseContact;
        private bool _flagAbuseContact;

        /// <summary>
        /// Whether AbuseContact is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AbuseContact was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAbuseContact()
        {
            return _flagAbuseContact;
        }
        /// <summary>
        /// Gets or Sets DataProtectionOfficer
        /// </summary>
        [DataMember(Name = "dataProtectionOfficer", EmitDefaultValue = false)]
        public string? DataProtectionOfficer
        {
            get{ return _DataProtectionOfficer;}
            set
            {
                _DataProtectionOfficer = value;
                _flagDataProtectionOfficer = true;
            }
        }
        private string? _DataProtectionOfficer;
        private bool _flagDataProtectionOfficer;

        /// <summary>
        /// Whether DataProtectionOfficer is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DataProtectionOfficer was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDataProtectionOfficer()
        {
            return _flagDataProtectionOfficer;
        }
        /// <summary>
        /// Gets or Sets GdprRepresentative
        /// </summary>
        [DataMember(Name = "gdprRepresentative", EmitDefaultValue = false)]
        public string? GdprRepresentative
        {
            get{ return _GdprRepresentative;}
            set
            {
                _GdprRepresentative = value;
                _flagGdprRepresentative = true;
            }
        }
        private string? _GdprRepresentative;
        private bool _flagGdprRepresentative;

        /// <summary>
        /// Whether GdprRepresentative is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when GdprRepresentative was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeGdprRepresentative()
        {
            return _flagGdprRepresentative;
        }
        /// <summary>
        /// Gets or Sets ConcurrencyLimit
        /// </summary>
        [DataMember(Name = "concurrencyLimit", EmitDefaultValue = true)]
        public int? ConcurrencyLimit
        {
            get{ return _ConcurrencyLimit;}
            set
            {
                _ConcurrencyLimit = value;
                _flagConcurrencyLimit = true;
            }
        }
        private int? _ConcurrencyLimit;
        private bool _flagConcurrencyLimit;

        /// <summary>
        /// Whether ConcurrencyLimit is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ConcurrencyLimit was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeConcurrencyLimit()
        {
            return _flagConcurrencyLimit;
        }
        /// <summary>
        /// Gets or Sets AllowInternalTransfer
        /// </summary>
        [DataMember(Name = "allowInternalTransfer", EmitDefaultValue = true)]
        public bool? AllowInternalTransfer
        {
            get{ return _AllowInternalTransfer;}
            set
            {
                _AllowInternalTransfer = value;
                _flagAllowInternalTransfer = true;
            }
        }
        private bool? _AllowInternalTransfer;
        private bool _flagAllowInternalTransfer;

        /// <summary>
        /// Whether AllowInternalTransfer is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AllowInternalTransfer was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAllowInternalTransfer()
        {
            return _flagAllowInternalTransfer;
        }
        /// <summary>
        /// Gets or Sets AutoAddClientTransferProhibited
        /// </summary>
        [DataMember(Name = "autoAddClientTransferProhibited", EmitDefaultValue = true)]
        public bool? AutoAddClientTransferProhibited
        {
            get{ return _AutoAddClientTransferProhibited;}
            set
            {
                _AutoAddClientTransferProhibited = value;
                _flagAutoAddClientTransferProhibited = true;
            }
        }
        private bool? _AutoAddClientTransferProhibited;
        private bool _flagAutoAddClientTransferProhibited;

        /// <summary>
        /// Whether AutoAddClientTransferProhibited is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AutoAddClientTransferProhibited was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoAddClientTransferProhibited()
        {
            return _flagAutoAddClientTransferProhibited;
        }
        /// <summary>
        /// Gets or Sets PleskAccount
        /// </summary>
        [DataMember(Name = "pleskAccount", EmitDefaultValue = false)]
        public string? PleskAccount
        {
            get{ return _PleskAccount;}
            set
            {
                _PleskAccount = value;
                _flagPleskAccount = true;
            }
        }
        private string? _PleskAccount;
        private bool _flagPleskAccount;

        /// <summary>
        /// Whether PleskAccount is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PleskAccount was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePleskAccount()
        {
            return _flagPleskAccount;
        }
        /// <summary>
        /// Gets or Sets WebhookSettings
        /// </summary>
        [DataMember(Name = "webhookSettings", EmitDefaultValue = false)]
        public WebhookSettings? WebhookSettings
        {
            get{ return _WebhookSettings;}
            set
            {
                _WebhookSettings = value;
                _flagWebhookSettings = true;
            }
        }
        private WebhookSettings? _WebhookSettings;
        private bool _flagWebhookSettings;

        /// <summary>
        /// Whether WebhookSettings is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when WebhookSettings was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeWebhookSettings()
        {
            return _flagWebhookSettings;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class UpdateCustomerCommand {\n");
            sb.Append("  Organization: ").Append(Organization).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Gender: ").Append(Gender).Append("\n");
            sb.Append("  AddressLine: ").Append(AddressLine).Append("\n");
            sb.Append("  PostalCode: ").Append(PostalCode).Append("\n");
            sb.Append("  City: ").Append(City).Append("\n");
            sb.Append("  State: ").Append(State).Append("\n");
            sb.Append("  Country: ").Append(Country).Append("\n");
            sb.Append("  Email: ").Append(Email).Append("\n");
            sb.Append("  Voice: ").Append(Voice).Append("\n");
            sb.Append("  Fax: ").Append(Fax).Append("\n");
            sb.Append("  VatNumber: ").Append(VatNumber).Append("\n");
            sb.Append("  Roles: ").Append(Roles).Append("\n");
            sb.Append("  Coc: ").Append(Coc).Append("\n");
            sb.Append("  Features: ").Append(Features).Append("\n");
            sb.Append("  Properties: ").Append(Properties).Append("\n");
            sb.Append("  SendErrpNotifications: ").Append(SendErrpNotifications).Append("\n");
            sb.Append("  DefaultPrivacyProtectSetting: ").Append(DefaultPrivacyProtectSetting).Append("\n");
            sb.Append("  AbuseContact: ").Append(AbuseContact).Append("\n");
            sb.Append("  DataProtectionOfficer: ").Append(DataProtectionOfficer).Append("\n");
            sb.Append("  GdprRepresentative: ").Append(GdprRepresentative).Append("\n");
            sb.Append("  ConcurrencyLimit: ").Append(ConcurrencyLimit).Append("\n");
            sb.Append("  AllowInternalTransfer: ").Append(AllowInternalTransfer).Append("\n");
            sb.Append("  AutoAddClientTransferProhibited: ").Append(AutoAddClientTransferProhibited).Append("\n");
            sb.Append("  PleskAccount: ").Append(PleskAccount).Append("\n");
            sb.Append("  WebhookSettings: ").Append(WebhookSettings).Append("\n");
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
            // Email (string) maxLength
            if (this.Email != null && this.Email.Length > 255)
            {
                yield return new ValidationResult("Invalid value for Email, length must be less than 255.", new [] { "Email" });
            }

            // Email (string) minLength
            if (this.Email != null && this.Email.Length < 6)
            {
                yield return new ValidationResult("Invalid value for Email, length must be greater than 6.", new [] { "Email" });
            }

            // Voice (string) maxLength
            if (this.Voice != null && this.Voice.Length > 17)
            {
                yield return new ValidationResult("Invalid value for Voice, length must be less than 17.", new [] { "Voice" });
            }

            // Voice (string) minLength
            if (this.Voice != null && this.Voice.Length < 4)
            {
                yield return new ValidationResult("Invalid value for Voice, length must be greater than 4.", new [] { "Voice" });
            }

            // Fax (string) maxLength
            if (this.Fax != null && this.Fax.Length > 17)
            {
                yield return new ValidationResult("Invalid value for Fax, length must be less than 17.", new [] { "Fax" });
            }

            // AbuseContact (string) maxLength
            if (this.AbuseContact != null && this.AbuseContact.Length > 40)
            {
                yield return new ValidationResult("Invalid value for AbuseContact, length must be less than 40.", new [] { "AbuseContact" });
            }

            // DataProtectionOfficer (string) maxLength
            if (this.DataProtectionOfficer != null && this.DataProtectionOfficer.Length > 40)
            {
                yield return new ValidationResult("Invalid value for DataProtectionOfficer, length must be less than 40.", new [] { "DataProtectionOfficer" });
            }

            // GdprRepresentative (string) maxLength
            if (this.GdprRepresentative != null && this.GdprRepresentative.Length > 40)
            {
                yield return new ValidationResult("Invalid value for GdprRepresentative, length must be less than 40.", new [] { "GdprRepresentative" });
            }

            // ConcurrencyLimit (int) minimum
            if (this.ConcurrencyLimit < (int)1)
            {
                yield return new ValidationResult("Invalid value for ConcurrencyLimit, must be a value greater than or equal to 1.", new [] { "ConcurrencyLimit" });
            }

            yield break;
        }
    }

}
