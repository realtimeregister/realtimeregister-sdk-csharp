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
    /// A customer account
    /// </summary>
    [DataContract(Name = "Customer")]
    public partial class Customer : IValidatableObject
    {

        /// <summary>
        /// The gender of the person
        /// </summary>

        [DataMember(Name = "gender", IsRequired = true, EmitDefaultValue = true)]
        public Gender Gender
        {
            get{ return _Gender;}
            set
            {
                _Gender = value;
                _flagGender = true;
            }
        }
        private Gender _Gender;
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
        /// Whether privacy protect is enabled by default on new domains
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
        /// Initializes a new instance of the <see cref="Customer" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected Customer() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="Customer" /> class.
        /// </summary>
        /// <param name="handle">The customer handle (required).</param>
        /// <param name="organization">The name of the organization (required).</param>
        /// <param name="name">The name of the person (required).</param>
        /// <param name="gender">The gender of the person (required).</param>
        /// <param name="addressLine">The address lines (required).</param>
        /// <param name="postalCode">The postal code (required).</param>
        /// <param name="city">The city (required).</param>
        /// <param name="state">The state or province.</param>
        /// <param name="country">The ISO 3166-1 alpha-2 country code (required).</param>
        /// <param name="email">The email address (required).</param>
        /// <param name="voice">The telephone number (required).</param>
        /// <param name="fax">The fax number.</param>
        /// <param name="vatNumber">The VAT number.</param>
        /// <param name="coc">The chamber of commerce number.</param>
        /// <param name="active">Whether the customer account is active (required).</param>
        /// <param name="createdDate">The date the customer was created (required).</param>
        /// <param name="updatedDate">The date the customer was last updated.</param>
        /// <param name="roles">The names of the roles of the customer.</param>
        /// <param name="features">The features enabled for the customer.</param>
        /// <param name="defaultPrivacyProtectSetting">Whether privacy protect is enabled by default on new domains.</param>
        /// <param name="abuseContact">The handle of the abuse contact.</param>
        /// <param name="dataProtectionOfficer">The handle of the data protection officer.</param>
        /// <param name="gdprRepresentative">The handle of the GDPR representative.</param>
        /// <param name="allowInternalTransfer">Whether a domain in this account may be transferred to another registrant within the same account.</param>
        /// <param name="autoAddClientTransferProhibited">Whether the clientTransferProhibited status is added to new registrations and transfers.</param>
        /// <param name="pleskAccount">The username or email address of the linked Plesk account.</param>
        /// <param name="webhookSettings">The settings for webhook notifications.</param>
        /// <param name="permissions">The names of the permissions granted by the roles of the customer.</param>
        public Customer(
            string handle,
            string organization,
            string name,
            Gender gender,
            List<string> addressLine,
            string postalCode,
            string city,
            string country,
            string email,
            string voice,
            bool active,
            DateTime createdDate,
            string? state = default,
            string? fax = default,
            string? vatNumber = default,
            string? coc = default,
            DateTime? updatedDate = default,
            List<string>? roles = default,
            List<CustomerFeature>? features = default,
            PrivacyProtectSetting? defaultPrivacyProtectSetting = default,
            string? abuseContact = default,
            string? dataProtectionOfficer = default,
            string? gdprRepresentative = default,
            bool? allowInternalTransfer = default,
            bool? autoAddClientTransferProhibited = default,
            string? pleskAccount = default,
            WebhookSettings? webhookSettings = default,
            List<string>? permissions = default)
        {
            // to ensure "handle" is required (not null)
            if (handle == null)
            {
                throw new ArgumentNullException(nameof(handle), "Customer requires handle");
            }
            this._Handle = handle;
            this._flagHandle = true;
            // to ensure "organization" is required (not null)
            if (organization == null)
            {
                throw new ArgumentNullException(nameof(organization), "Customer requires organization");
            }
            this._Organization = organization;
            this._flagOrganization = true;
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name), "Customer requires name");
            }
            this._Name = name;
            this._flagName = true;
            this._Gender = gender;
            this._flagGender = true;
            // to ensure "addressLine" is required (not null)
            if (addressLine == null)
            {
                throw new ArgumentNullException(nameof(addressLine), "Customer requires addressLine");
            }
            this._AddressLine = addressLine;
            this._flagAddressLine = true;
            // to ensure "postalCode" is required (not null)
            if (postalCode == null)
            {
                throw new ArgumentNullException(nameof(postalCode), "Customer requires postalCode");
            }
            this._PostalCode = postalCode;
            this._flagPostalCode = true;
            // to ensure "city" is required (not null)
            if (city == null)
            {
                throw new ArgumentNullException(nameof(city), "Customer requires city");
            }
            this._City = city;
            this._flagCity = true;
            // to ensure "country" is required (not null)
            if (country == null)
            {
                throw new ArgumentNullException(nameof(country), "Customer requires country");
            }
            this._Country = country;
            this._flagCountry = true;
            // to ensure "email" is required (not null)
            if (email == null)
            {
                throw new ArgumentNullException(nameof(email), "Customer requires email");
            }
            this._Email = email;
            this._flagEmail = true;
            // to ensure "voice" is required (not null)
            if (voice == null)
            {
                throw new ArgumentNullException(nameof(voice), "Customer requires voice");
            }
            this._Voice = voice;
            this._flagVoice = true;
            this._Active = active;
            this._flagActive = true;
            this._CreatedDate = createdDate;
            this._flagCreatedDate = true;
            this._State = state;
            if (this.State != null)
            {
                this._flagState = true;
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
            this._Coc = coc;
            if (this.Coc != null)
            {
                this._flagCoc = true;
            }
            if (updatedDate != null)
            {
                this._UpdatedDate = updatedDate.Value;
                this._flagUpdatedDate = true;
            }
            this._Roles = roles;
            if (this.Roles != null)
            {
                this._flagRoles = true;
            }
            this._Features = features;
            if (this.Features != null)
            {
                this._flagFeatures = true;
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
            this._Permissions = permissions;
            if (this.Permissions != null)
            {
                this._flagPermissions = true;
            }
        }

        /// <summary>
        /// The customer handle
        /// </summary>
        [DataMember(Name = "handle", IsRequired = true, EmitDefaultValue = true)]
        public string Handle
        {
            get{ return _Handle;}
            set
            {
                _Handle = value;
                _flagHandle = true;
            }
        }
        private string _Handle;
        private bool _flagHandle;

        /// <summary>
        /// Whether Handle is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Handle was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeHandle()
        {
            return _flagHandle;
        }
        /// <summary>
        /// The name of the organization
        /// </summary>
        [DataMember(Name = "organization", IsRequired = true, EmitDefaultValue = true)]
        public string Organization
        {
            get{ return _Organization;}
            set
            {
                _Organization = value;
                _flagOrganization = true;
            }
        }
        private string _Organization;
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
        /// The name of the person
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
        /// The address lines
        /// </summary>
        [DataMember(Name = "addressLine", IsRequired = true, EmitDefaultValue = true)]
        public List<string> AddressLine
        {
            get{ return _AddressLine;}
            set
            {
                _AddressLine = value;
                _flagAddressLine = true;
            }
        }
        private List<string> _AddressLine;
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
        /// The postal code
        /// </summary>
        [DataMember(Name = "postalCode", IsRequired = true, EmitDefaultValue = true)]
        public string PostalCode
        {
            get{ return _PostalCode;}
            set
            {
                _PostalCode = value;
                _flagPostalCode = true;
            }
        }
        private string _PostalCode;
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
        /// The city
        /// </summary>
        [DataMember(Name = "city", IsRequired = true, EmitDefaultValue = true)]
        public string City
        {
            get{ return _City;}
            set
            {
                _City = value;
                _flagCity = true;
            }
        }
        private string _City;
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
        /// The state or province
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
        /// The ISO 3166-1 alpha-2 country code
        /// </summary>
        [DataMember(Name = "country", IsRequired = true, EmitDefaultValue = true)]
        public string Country
        {
            get{ return _Country;}
            set
            {
                _Country = value;
                _flagCountry = true;
            }
        }
        private string _Country;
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
        /// The email address
        /// </summary>
        [DataMember(Name = "email", IsRequired = true, EmitDefaultValue = true)]
        public string Email
        {
            get{ return _Email;}
            set
            {
                _Email = value;
                _flagEmail = true;
            }
        }
        private string _Email;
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
        /// The telephone number
        /// </summary>
        [DataMember(Name = "voice", IsRequired = true, EmitDefaultValue = true)]
        public string Voice
        {
            get{ return _Voice;}
            set
            {
                _Voice = value;
                _flagVoice = true;
            }
        }
        private string _Voice;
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
        /// The fax number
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
        /// The VAT number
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
        /// The chamber of commerce number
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
        /// Whether the customer account is active
        /// </summary>
        [DataMember(Name = "active", IsRequired = true, EmitDefaultValue = true)]
        public bool Active
        {
            get{ return _Active;}
            set
            {
                _Active = value;
                _flagActive = true;
            }
        }
        private bool _Active;
        private bool _flagActive;

        /// <summary>
        /// Whether Active is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Active was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeActive()
        {
            return _flagActive;
        }
        /// <summary>
        /// The date the customer was created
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
        /// The date the customer was last updated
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
        /// The names of the roles of the customer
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
        /// The features enabled for the customer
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
        /// The handle of the abuse contact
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
        /// The handle of the data protection officer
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
        /// The handle of the GDPR representative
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
        /// Whether a domain in this account may be transferred to another registrant within the same account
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
        /// Whether the clientTransferProhibited status is added to new registrations and transfers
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
        /// The username or email address of the linked Plesk account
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
        /// The settings for webhook notifications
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
        /// The names of the permissions granted by the roles of the customer
        /// </summary>
        [DataMember(Name = "permissions", EmitDefaultValue = false)]
        public List<string>? Permissions
        {
            get{ return _Permissions;}
            set
            {
                _Permissions = value;
                _flagPermissions = true;
            }
        }
        private List<string>? _Permissions;
        private bool _flagPermissions;

        /// <summary>
        /// Whether Permissions is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Permissions was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePermissions()
        {
            return _flagPermissions;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class Customer {\n");
            sb.Append("  Handle: ").Append(Handle).Append("\n");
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
            sb.Append("  Coc: ").Append(Coc).Append("\n");
            sb.Append("  Active: ").Append(Active).Append("\n");
            sb.Append("  CreatedDate: ").Append(CreatedDate).Append("\n");
            sb.Append("  UpdatedDate: ").Append(UpdatedDate).Append("\n");
            sb.Append("  Roles: ").Append(Roles).Append("\n");
            sb.Append("  Features: ").Append(Features).Append("\n");
            sb.Append("  DefaultPrivacyProtectSetting: ").Append(DefaultPrivacyProtectSetting).Append("\n");
            sb.Append("  AbuseContact: ").Append(AbuseContact).Append("\n");
            sb.Append("  DataProtectionOfficer: ").Append(DataProtectionOfficer).Append("\n");
            sb.Append("  GdprRepresentative: ").Append(GdprRepresentative).Append("\n");
            sb.Append("  AllowInternalTransfer: ").Append(AllowInternalTransfer).Append("\n");
            sb.Append("  AutoAddClientTransferProhibited: ").Append(AutoAddClientTransferProhibited).Append("\n");
            sb.Append("  PleskAccount: ").Append(PleskAccount).Append("\n");
            sb.Append("  WebhookSettings: ").Append(WebhookSettings).Append("\n");
            sb.Append("  Permissions: ").Append(Permissions).Append("\n");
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
            // Handle (string) maxLength
            if (this.Handle != null && this.Handle.Length > 40)
            {
                yield return new ValidationResult("Invalid value for Handle, length must be less than 40.", new [] { "Handle" });
            }

            // Handle (string) minLength
            if (this.Handle != null && this.Handle.Length < 3)
            {
                yield return new ValidationResult("Invalid value for Handle, length must be greater than 3.", new [] { "Handle" });
            }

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

            // Fax (string) minLength
            if (this.Fax != null && this.Fax.Length < 4)
            {
                yield return new ValidationResult("Invalid value for Fax, length must be greater than 4.", new [] { "Fax" });
            }

            // AbuseContact (string) maxLength
            if (this.AbuseContact != null && this.AbuseContact.Length > 40)
            {
                yield return new ValidationResult("Invalid value for AbuseContact, length must be less than 40.", new [] { "AbuseContact" });
            }

            // AbuseContact (string) minLength
            if (this.AbuseContact != null && this.AbuseContact.Length < 3)
            {
                yield return new ValidationResult("Invalid value for AbuseContact, length must be greater than 3.", new [] { "AbuseContact" });
            }

            // DataProtectionOfficer (string) maxLength
            if (this.DataProtectionOfficer != null && this.DataProtectionOfficer.Length > 40)
            {
                yield return new ValidationResult("Invalid value for DataProtectionOfficer, length must be less than 40.", new [] { "DataProtectionOfficer" });
            }

            // DataProtectionOfficer (string) minLength
            if (this.DataProtectionOfficer != null && this.DataProtectionOfficer.Length < 3)
            {
                yield return new ValidationResult("Invalid value for DataProtectionOfficer, length must be greater than 3.", new [] { "DataProtectionOfficer" });
            }

            // GdprRepresentative (string) maxLength
            if (this.GdprRepresentative != null && this.GdprRepresentative.Length > 40)
            {
                yield return new ValidationResult("Invalid value for GdprRepresentative, length must be less than 40.", new [] { "GdprRepresentative" });
            }

            // GdprRepresentative (string) minLength
            if (this.GdprRepresentative != null && this.GdprRepresentative.Length < 3)
            {
                yield return new ValidationResult("Invalid value for GdprRepresentative, length must be greater than 3.", new [] { "GdprRepresentative" });
            }

            yield break;
        }
    }

}
