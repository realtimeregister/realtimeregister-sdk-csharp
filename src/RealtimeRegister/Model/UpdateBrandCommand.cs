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
    /// Command to update a customer's brand.
    /// </summary>
    [DataContract(Name = "UpdateBrandCommand")]
    public partial class UpdateBrandCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateBrandCommand" /> class.
        /// </summary>
        /// <param name="organization">The name of the organization.</param>
        /// <param name="addressLine">The address lines.</param>
        /// <param name="postalCode">The postal code.</param>
        /// <param name="city">The city.</param>
        /// <param name="state">The state or province.</param>
        /// <param name="country">The ISO 3166-1 alpha-2 country code.</param>
        /// <param name="email">The email address of the brand.</param>
        /// <param name="contactEmail">The contact email address shown to end users.</param>
        /// <param name="replyToEmail">The reply-to email address used in brand emails.</param>
        /// <param name="contactUrl">The contact url shown to end users.</param>
        /// <param name="url">The website url of the brand.</param>
        /// <param name="voice">The telephone number.</param>
        /// <param name="fax">The fax number.</param>
        /// <param name="privacyContact">The handle of the contact used for privacy protection.</param>
        /// <param name="locale">The locale used for the brand templates.</param>
        /// <param name="abuseContact">The handle of the contact used for abuse reports.</param>
        /// <param name="hideOptionalTerms">Whether or not optional terms are hidden in the brand templates.</param>
        public UpdateBrandCommand(
            string? organization = default,
            List<string>? addressLine = default,
            string? postalCode = default,
            string? city = default,
            string? state = default,
            string? country = default,
            string? email = default,
            string? contactEmail = default,
            string? replyToEmail = default,
            string? contactUrl = default,
            string? url = default,
            string? voice = default,
            string? fax = default,
            string? privacyContact = default,
            string? locale = default,
            string? abuseContact = default,
            bool? hideOptionalTerms = default)
        {
            this._Organization = organization;
            if (this.Organization != null)
            {
                this._flagOrganization = true;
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
            this._PrivacyContact = privacyContact;
            if (this.PrivacyContact != null)
            {
                this._flagPrivacyContact = true;
            }
            this._Locale = locale;
            if (this.Locale != null)
            {
                this._flagLocale = true;
            }
            this._AbuseContact = abuseContact;
            if (this.AbuseContact != null)
            {
                this._flagAbuseContact = true;
            }
            if (hideOptionalTerms != null)
            {
                this._HideOptionalTerms = hideOptionalTerms.Value;
                this._flagHideOptionalTerms = true;
            }
        }

        /// <summary>
        /// The name of the organization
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
        /// The address lines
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
        /// The postal code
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
        /// The city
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
        /// The email address of the brand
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
        /// The locale used for the brand templates
        /// </summary>
        [DataMember(Name = "locale", EmitDefaultValue = false)]
        public string? Locale
        {
            get{ return _Locale;}
            set
            {
                _Locale = value;
                _flagLocale = true;
            }
        }
        private string? _Locale;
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
        [DataMember(Name = "hideOptionalTerms", EmitDefaultValue = true)]
        public bool? HideOptionalTerms
        {
            get{ return _HideOptionalTerms;}
            set
            {
                _HideOptionalTerms = value;
                _flagHideOptionalTerms = true;
            }
        }
        private bool? _HideOptionalTerms;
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class UpdateBrandCommand {\n");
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
            sb.Append("  Locale: ").Append(Locale).Append("\n");
            sb.Append("  AbuseContact: ").Append(AbuseContact).Append("\n");
            sb.Append("  HideOptionalTerms: ").Append(HideOptionalTerms).Append("\n");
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

            // PrivacyContact (string) maxLength
            if (this.PrivacyContact != null && this.PrivacyContact.Length > 40)
            {
                yield return new ValidationResult("Invalid value for PrivacyContact, length must be less than 40.", new [] { "PrivacyContact" });
            }

            // AbuseContact (string) maxLength
            if (this.AbuseContact != null && this.AbuseContact.Length > 40)
            {
                yield return new ValidationResult("Invalid value for AbuseContact, length must be less than 40.", new [] { "AbuseContact" });
            }

            yield break;
        }
    }

}
