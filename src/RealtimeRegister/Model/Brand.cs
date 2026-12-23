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
    /// A brand
    /// </summary>
    [DataContract(Name = "Brand")]
    public partial class Brand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Brand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected Brand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="Brand" /> class.
        /// </summary>
        /// <param name="customer">The customer handle (required).</param>
        /// <param name="handle">The brand handle (required).</param>
        /// <param name="organization">The name of the organization (required).</param>
        /// <param name="addressLine">The address lines (required).</param>
        /// <param name="postalCode">The postal code (required).</param>
        /// <param name="city">The city (required).</param>
        /// <param name="state">The state or province.</param>
        /// <param name="country">The ISO 3166-1 alpha-2 country code (required).</param>
        /// <param name="email">The email address of the brand (required).</param>
        /// <param name="contactEmail">The contact email address shown to end users.</param>
        /// <param name="replyToEmail">The reply-to email address used in brand emails.</param>
        /// <param name="contactUrl">The contact url shown to end users.</param>
        /// <param name="url">The website url of the brand.</param>
        /// <param name="voice">The telephone number (required).</param>
        /// <param name="fax">The fax number.</param>
        /// <param name="privacyContact">The handle of the contact used for privacy protection.</param>
        /// <param name="createdDate">The date the brand was created (required).</param>
        /// <param name="updatedDate">The date the brand was last updated.</param>
        /// <param name="locale">The locale used for the brand templates (required).</param>
        /// <param name="abuseContact">The handle of the contact used for abuse reports.</param>
        /// <param name="hideOptionalTerms">Whether or not optional terms are hidden in the brand templates (required).</param>
        /// <param name="spfInvalidSince">The date the SPF record of the brand email domain became invalid.</param>
        /// <param name="dkimInvalidSince">The date the DKIM record of the brand email domain became invalid.</param>
        /// <param name="missingMailRecordSince">The date the brand email domain was first seen without an MX, A or AAAA record.</param>
        /// <param name="dkimSelector">The DKIM selector of the brand email domain.</param>
        public Brand(
            string customer,
            string handle,
            string organization,
            List<string> addressLine,
            string postalCode,
            string city,
            string country,
            string email,
            string voice,
            DateTime createdDate,
            string locale,
            bool hideOptionalTerms,
            string? state = default,
            string? contactEmail = default,
            string? replyToEmail = default,
            string? contactUrl = default,
            string? url = default,
            string? fax = default,
            string? privacyContact = default,
            DateTime? updatedDate = default,
            string? abuseContact = default,
            DateTime? spfInvalidSince = default,
            DateTime? dkimInvalidSince = default,
            DateTime? missingMailRecordSince = default,
            string? dkimSelector = default)
        {
            // to ensure "customer" is required (not null)
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer), "Brand requires customer");
            }
            this._Customer = customer;
            this._flagCustomer = true;
            // to ensure "handle" is required (not null)
            if (handle == null)
            {
                throw new ArgumentNullException(nameof(handle), "Brand requires handle");
            }
            this._Handle = handle;
            this._flagHandle = true;
            // to ensure "organization" is required (not null)
            if (organization == null)
            {
                throw new ArgumentNullException(nameof(organization), "Brand requires organization");
            }
            this._Organization = organization;
            this._flagOrganization = true;
            // to ensure "addressLine" is required (not null)
            if (addressLine == null)
            {
                throw new ArgumentNullException(nameof(addressLine), "Brand requires addressLine");
            }
            this._AddressLine = addressLine;
            this._flagAddressLine = true;
            // to ensure "postalCode" is required (not null)
            if (postalCode == null)
            {
                throw new ArgumentNullException(nameof(postalCode), "Brand requires postalCode");
            }
            this._PostalCode = postalCode;
            this._flagPostalCode = true;
            // to ensure "city" is required (not null)
            if (city == null)
            {
                throw new ArgumentNullException(nameof(city), "Brand requires city");
            }
            this._City = city;
            this._flagCity = true;
            // to ensure "country" is required (not null)
            if (country == null)
            {
                throw new ArgumentNullException(nameof(country), "Brand requires country");
            }
            this._Country = country;
            this._flagCountry = true;
            // to ensure "email" is required (not null)
            if (email == null)
            {
                throw new ArgumentNullException(nameof(email), "Brand requires email");
            }
            this._Email = email;
            this._flagEmail = true;
            // to ensure "voice" is required (not null)
            if (voice == null)
            {
                throw new ArgumentNullException(nameof(voice), "Brand requires voice");
            }
            this._Voice = voice;
            this._flagVoice = true;
            this._CreatedDate = createdDate;
            this._flagCreatedDate = true;
            // to ensure "locale" is required (not null)
            if (locale == null)
            {
                throw new ArgumentNullException(nameof(locale), "Brand requires locale");
            }
            this._Locale = locale;
            this._flagLocale = true;
            this._HideOptionalTerms = hideOptionalTerms;
            this._flagHideOptionalTerms = true;
            this._State = state;
            if (this.State != null)
            {
                this._flagState = true;
            }
            this._ContactEmail = contactEmail;
            if (this.ContactEmail != null)
            {
                this._flagContactEmail = true;
            }
            this._ReplyToEmail = replyToEmail;
            if (this.ReplyToEmail != null)
            {
                this._flagReplyToEmail = true;
            }
            this._ContactUrl = contactUrl;
            if (this.ContactUrl != null)
            {
                this._flagContactUrl = true;
            }
            this._Url = url;
            if (this.Url != null)
            {
                this._flagUrl = true;
            }
            this._Fax = fax;
            if (this.Fax != null)
            {
                this._flagFax = true;
            }
            this._PrivacyContact = privacyContact;
            if (this.PrivacyContact != null)
            {
                this._flagPrivacyContact = true;
            }
            if (updatedDate != null)
            {
                this._UpdatedDate = updatedDate.Value;
                this._flagUpdatedDate = true;
            }
            this._AbuseContact = abuseContact;
            if (this.AbuseContact != null)
            {
                this._flagAbuseContact = true;
            }
            if (spfInvalidSince != null)
            {
                this._SpfInvalidSince = spfInvalidSince.Value;
                this._flagSpfInvalidSince = true;
            }
            if (dkimInvalidSince != null)
            {
                this._DkimInvalidSince = dkimInvalidSince.Value;
                this._flagDkimInvalidSince = true;
            }
            if (missingMailRecordSince != null)
            {
                this._MissingMailRecordSince = missingMailRecordSince.Value;
                this._flagMissingMailRecordSince = true;
            }
            this._DkimSelector = dkimSelector;
            if (this.DkimSelector != null)
            {
                this._flagDkimSelector = true;
            }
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
        /// The brand handle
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
        /// The email address of the brand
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
        /// The contact email address shown to end users
        /// </summary>
        [DataMember(Name = "contactEmail", EmitDefaultValue = false)]
        public string? ContactEmail
        {
            get{ return _ContactEmail;}
            set
            {
                _ContactEmail = value;
                _flagContactEmail = true;
            }
        }
        private string? _ContactEmail;
        private bool _flagContactEmail;

        /// <summary>
        /// Whether ContactEmail is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ContactEmail was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeContactEmail()
        {
            return _flagContactEmail;
        }
        /// <summary>
        /// The reply-to email address used in brand emails
        /// </summary>
        [DataMember(Name = "replyToEmail", EmitDefaultValue = false)]
        public string? ReplyToEmail
        {
            get{ return _ReplyToEmail;}
            set
            {
                _ReplyToEmail = value;
                _flagReplyToEmail = true;
            }
        }
        private string? _ReplyToEmail;
        private bool _flagReplyToEmail;

        /// <summary>
        /// Whether ReplyToEmail is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ReplyToEmail was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeReplyToEmail()
        {
            return _flagReplyToEmail;
        }
        /// <summary>
        /// The contact url shown to end users
        /// </summary>
        [DataMember(Name = "contactUrl", EmitDefaultValue = false)]
        public string? ContactUrl
        {
            get{ return _ContactUrl;}
            set
            {
                _ContactUrl = value;
                _flagContactUrl = true;
            }
        }
        private string? _ContactUrl;
        private bool _flagContactUrl;

        /// <summary>
        /// Whether ContactUrl is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ContactUrl was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeContactUrl()
        {
            return _flagContactUrl;
        }
        /// <summary>
        /// The website url of the brand
        /// </summary>
        [DataMember(Name = "url", EmitDefaultValue = false)]
        public string? Url
        {
            get{ return _Url;}
            set
            {
                _Url = value;
                _flagUrl = true;
            }
        }
        private string? _Url;
        private bool _flagUrl;

        /// <summary>
        /// Whether Url is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Url was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeUrl()
        {
            return _flagUrl;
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
        /// The handle of the contact used for privacy protection
        /// </summary>
        [DataMember(Name = "privacyContact", EmitDefaultValue = false)]
        public string? PrivacyContact
        {
            get{ return _PrivacyContact;}
            set
            {
                _PrivacyContact = value;
                _flagPrivacyContact = true;
            }
        }
        private string? _PrivacyContact;
        private bool _flagPrivacyContact;

        /// <summary>
        /// Whether PrivacyContact is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PrivacyContact was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePrivacyContact()
        {
            return _flagPrivacyContact;
        }
        /// <summary>
        /// The date the brand was created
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
        /// The date the brand was last updated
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
        /// The locale used for the brand templates
        /// </summary>
        [DataMember(Name = "locale", IsRequired = true, EmitDefaultValue = true)]
        public string Locale
        {
            get{ return _Locale;}
            set
            {
                _Locale = value;
                _flagLocale = true;
            }
        }
        private string _Locale;
        private bool _flagLocale;

        /// <summary>
        /// Whether Locale is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Locale was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLocale()
        {
            return _flagLocale;
        }
        /// <summary>
        /// The handle of the contact used for abuse reports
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
        /// Whether or not optional terms are hidden in the brand templates
        /// </summary>
        [DataMember(Name = "hideOptionalTerms", IsRequired = true, EmitDefaultValue = true)]
        public bool HideOptionalTerms
        {
            get{ return _HideOptionalTerms;}
            set
            {
                _HideOptionalTerms = value;
                _flagHideOptionalTerms = true;
            }
        }
        private bool _HideOptionalTerms;
        private bool _flagHideOptionalTerms;

        /// <summary>
        /// Whether HideOptionalTerms is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when HideOptionalTerms was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeHideOptionalTerms()
        {
            return _flagHideOptionalTerms;
        }
        /// <summary>
        /// The date the SPF record of the brand email domain became invalid
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "spfInvalidSince", EmitDefaultValue = true)]
        public DateTime? SpfInvalidSince
        {
            get{ return _SpfInvalidSince;}
            set
            {
                _SpfInvalidSince = value;
                _flagSpfInvalidSince = true;
            }
        }
        private DateTime? _SpfInvalidSince;
        private bool _flagSpfInvalidSince;

        /// <summary>
        /// Whether SpfInvalidSince is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when SpfInvalidSince was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeSpfInvalidSince()
        {
            return _flagSpfInvalidSince;
        }
        /// <summary>
        /// The date the DKIM record of the brand email domain became invalid
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "dkimInvalidSince", EmitDefaultValue = true)]
        public DateTime? DkimInvalidSince
        {
            get{ return _DkimInvalidSince;}
            set
            {
                _DkimInvalidSince = value;
                _flagDkimInvalidSince = true;
            }
        }
        private DateTime? _DkimInvalidSince;
        private bool _flagDkimInvalidSince;

        /// <summary>
        /// Whether DkimInvalidSince is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DkimInvalidSince was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDkimInvalidSince()
        {
            return _flagDkimInvalidSince;
        }
        /// <summary>
        /// The date the brand email domain was first seen without an MX, A or AAAA record
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "missingMailRecordSince", EmitDefaultValue = true)]
        public DateTime? MissingMailRecordSince
        {
            get{ return _MissingMailRecordSince;}
            set
            {
                _MissingMailRecordSince = value;
                _flagMissingMailRecordSince = true;
            }
        }
        private DateTime? _MissingMailRecordSince;
        private bool _flagMissingMailRecordSince;

        /// <summary>
        /// Whether MissingMailRecordSince is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when MissingMailRecordSince was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMissingMailRecordSince()
        {
            return _flagMissingMailRecordSince;
        }
        /// <summary>
        /// The DKIM selector of the brand email domain
        /// </summary>
        [DataMember(Name = "dkimSelector", EmitDefaultValue = false)]
        public string? DkimSelector
        {
            get{ return _DkimSelector;}
            set
            {
                _DkimSelector = value;
                _flagDkimSelector = true;
            }
        }
        private string? _DkimSelector;
        private bool _flagDkimSelector;

        /// <summary>
        /// Whether DkimSelector is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DkimSelector was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDkimSelector()
        {
            return _flagDkimSelector;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class Brand {\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  Handle: ").Append(Handle).Append("\n");
            sb.Append("  Organization: ").Append(Organization).Append("\n");
            sb.Append("  AddressLine: ").Append(AddressLine).Append("\n");
            sb.Append("  PostalCode: ").Append(PostalCode).Append("\n");
            sb.Append("  City: ").Append(City).Append("\n");
            sb.Append("  State: ").Append(State).Append("\n");
            sb.Append("  Country: ").Append(Country).Append("\n");
            sb.Append("  Email: ").Append(Email).Append("\n");
            sb.Append("  ContactEmail: ").Append(ContactEmail).Append("\n");
            sb.Append("  ReplyToEmail: ").Append(ReplyToEmail).Append("\n");
            sb.Append("  ContactUrl: ").Append(ContactUrl).Append("\n");
            sb.Append("  Url: ").Append(Url).Append("\n");
            sb.Append("  Voice: ").Append(Voice).Append("\n");
            sb.Append("  Fax: ").Append(Fax).Append("\n");
            sb.Append("  PrivacyContact: ").Append(PrivacyContact).Append("\n");
            sb.Append("  CreatedDate: ").Append(CreatedDate).Append("\n");
            sb.Append("  UpdatedDate: ").Append(UpdatedDate).Append("\n");
            sb.Append("  Locale: ").Append(Locale).Append("\n");
            sb.Append("  AbuseContact: ").Append(AbuseContact).Append("\n");
            sb.Append("  HideOptionalTerms: ").Append(HideOptionalTerms).Append("\n");
            sb.Append("  SpfInvalidSince: ").Append(SpfInvalidSince).Append("\n");
            sb.Append("  DkimInvalidSince: ").Append(DkimInvalidSince).Append("\n");
            sb.Append("  MissingMailRecordSince: ").Append(MissingMailRecordSince).Append("\n");
            sb.Append("  DkimSelector: ").Append(DkimSelector).Append("\n");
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
            // Customer (string) maxLength
            if (this.Customer != null && this.Customer.Length > 40)
            {
                yield return new ValidationResult("Invalid value for Customer, length must be less than 40.", new [] { "Customer" });
            }

            // Customer (string) minLength
            if (this.Customer != null && this.Customer.Length < 3)
            {
                yield return new ValidationResult("Invalid value for Customer, length must be greater than 3.", new [] { "Customer" });
            }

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

            // ContactEmail (string) maxLength
            if (this.ContactEmail != null && this.ContactEmail.Length > 255)
            {
                yield return new ValidationResult("Invalid value for ContactEmail, length must be less than 255.", new [] { "ContactEmail" });
            }

            // ContactEmail (string) minLength
            if (this.ContactEmail != null && this.ContactEmail.Length < 6)
            {
                yield return new ValidationResult("Invalid value for ContactEmail, length must be greater than 6.", new [] { "ContactEmail" });
            }

            // ReplyToEmail (string) maxLength
            if (this.ReplyToEmail != null && this.ReplyToEmail.Length > 255)
            {
                yield return new ValidationResult("Invalid value for ReplyToEmail, length must be less than 255.", new [] { "ReplyToEmail" });
            }

            // ReplyToEmail (string) minLength
            if (this.ReplyToEmail != null && this.ReplyToEmail.Length < 6)
            {
                yield return new ValidationResult("Invalid value for ReplyToEmail, length must be greater than 6.", new [] { "ReplyToEmail" });
            }

            yield break;
        }
    }

}
