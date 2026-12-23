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
    /// Command to create a contact.
    /// </summary>
    [DataContract(Name = "CreateContactCommand")]
    public partial class CreateContactCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateContactCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CreateContactCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateContactCommand" /> class.
        /// </summary>
        /// <param name="brand">The brand to link the contact to, defaults to the brand "default".</param>
        /// <param name="organization">The name of the organization.</param>
        /// <param name="name">The name of the person (required).</param>
        /// <param name="addressLine">The address lines (required).</param>
        /// <param name="postalCode">Postal code (required).</param>
        /// <param name="city">The city (required).</param>
        /// <param name="state">The state.</param>
        /// <param name="country">The ISO 3166-1 alpha-2 country code (required).</param>
        /// <param name="email">The email address (required).</param>
        /// <param name="voice">The voice telephone number, E164a format, eg: +31.384530759 (required).</param>
        /// <param name="fax">The fax telephone number, E164a format, eg: +31.384530759.</param>
        /// <param name="validations">List of categories that have been validated. Only available on accounts with the applicable agreement, and requires the CONTACT_VALIDATION permission..</param>
        /// <param name="disclosedFields">List of fields you wish to disclose (in RDAP) where this contact is used. Country and state are always publicly available..</param>
        /// <param name="verifications">Verifications performed for this contact. Requires the CONTACT_VERIFICATION permission..</param>
        public CreateContactCommand(
            string name,
            List<string> addressLine,
            string postalCode,
            string city,
            string country,
            string email,
            string voice,
            string? brand = default,
            string? organization = default,
            string? state = default,
            string? fax = default,
            List<ContactValidationCommand>? validations = default,
            List<DisclosedField>? disclosedFields = default,
            List<ContactVerificationCommand>? verifications = default)
        {
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name), "CreateContactCommand requires name");
            }
            this._Name = name;
            this._flagName = true;
            // to ensure "addressLine" is required (not null)
            if (addressLine == null)
            {
                throw new ArgumentNullException(nameof(addressLine), "CreateContactCommand requires addressLine");
            }
            this._AddressLine = addressLine;
            this._flagAddressLine = true;
            // to ensure "postalCode" is required (not null)
            if (postalCode == null)
            {
                throw new ArgumentNullException(nameof(postalCode), "CreateContactCommand requires postalCode");
            }
            this._PostalCode = postalCode;
            this._flagPostalCode = true;
            // to ensure "city" is required (not null)
            if (city == null)
            {
                throw new ArgumentNullException(nameof(city), "CreateContactCommand requires city");
            }
            this._City = city;
            this._flagCity = true;
            // to ensure "country" is required (not null)
            if (country == null)
            {
                throw new ArgumentNullException(nameof(country), "CreateContactCommand requires country");
            }
            this._Country = country;
            this._flagCountry = true;
            // to ensure "email" is required (not null)
            if (email == null)
            {
                throw new ArgumentNullException(nameof(email), "CreateContactCommand requires email");
            }
            this._Email = email;
            this._flagEmail = true;
            // to ensure "voice" is required (not null)
            if (voice == null)
            {
                throw new ArgumentNullException(nameof(voice), "CreateContactCommand requires voice");
            }
            this._Voice = voice;
            this._flagVoice = true;
            this._Brand = brand;
            if (this.Brand != null)
            {
                this._flagBrand = true;
            }
            this._Organization = organization;
            if (this.Organization != null)
            {
                this._flagOrganization = true;
            }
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
            this._Validations = validations;
            if (this.Validations != null)
            {
                this._flagValidations = true;
            }
            this._DisclosedFields = disclosedFields;
            if (this.DisclosedFields != null)
            {
                this._flagDisclosedFields = true;
            }
            this._Verifications = verifications;
            if (this.Verifications != null)
            {
                this._flagVerifications = true;
            }
        }

        /// <summary>
        /// The brand to link the contact to, defaults to the brand "default"
        /// </summary>
        [DataMember(Name = "brand", EmitDefaultValue = false)]
        public string? Brand
        {
            get{ return _Brand;}
            set
            {
                _Brand = value;
                _flagBrand = true;
            }
        }
        private string? _Brand;
        private bool _flagBrand;

        /// <summary>
        /// Whether Brand is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Brand was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeBrand()
        {
            return _flagBrand;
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
        /// Postal code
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
        /// The state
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
        /// The voice telephone number, E164a format, eg: +31.384530759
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
        /// The fax telephone number, E164a format, eg: +31.384530759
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
        /// List of categories that have been validated. Only available on accounts with the applicable agreement, and requires the CONTACT_VALIDATION permission.
        /// </summary>
        [DataMember(Name = "validations", EmitDefaultValue = false)]
        public List<ContactValidationCommand>? Validations
        {
            get{ return _Validations;}
            set
            {
                _Validations = value;
                _flagValidations = true;
            }
        }
        private List<ContactValidationCommand>? _Validations;
        private bool _flagValidations;

        /// <summary>
        /// Whether Validations is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Validations was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeValidations()
        {
            return _flagValidations;
        }
        /// <summary>
        /// List of fields you wish to disclose (in RDAP) where this contact is used. Country and state are always publicly available.
        /// </summary>
        [DataMember(Name = "disclosedFields", EmitDefaultValue = false)]
        public List<DisclosedField>? DisclosedFields
        {
            get{ return _DisclosedFields;}
            set
            {
                _DisclosedFields = value;
                _flagDisclosedFields = true;
            }
        }
        private List<DisclosedField>? _DisclosedFields;
        private bool _flagDisclosedFields;

        /// <summary>
        /// Whether DisclosedFields is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DisclosedFields was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDisclosedFields()
        {
            return _flagDisclosedFields;
        }
        /// <summary>
        /// Verifications performed for this contact. Requires the CONTACT_VERIFICATION permission.
        /// </summary>
        [DataMember(Name = "verifications", EmitDefaultValue = false)]
        public List<ContactVerificationCommand>? Verifications
        {
            get{ return _Verifications;}
            set
            {
                _Verifications = value;
                _flagVerifications = true;
            }
        }
        private List<ContactVerificationCommand>? _Verifications;
        private bool _flagVerifications;

        /// <summary>
        /// Whether Verifications is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Verifications was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeVerifications()
        {
            return _flagVerifications;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreateContactCommand {\n");
            sb.Append("  Brand: ").Append(Brand).Append("\n");
            sb.Append("  Organization: ").Append(Organization).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  AddressLine: ").Append(AddressLine).Append("\n");
            sb.Append("  PostalCode: ").Append(PostalCode).Append("\n");
            sb.Append("  City: ").Append(City).Append("\n");
            sb.Append("  State: ").Append(State).Append("\n");
            sb.Append("  Country: ").Append(Country).Append("\n");
            sb.Append("  Email: ").Append(Email).Append("\n");
            sb.Append("  Voice: ").Append(Voice).Append("\n");
            sb.Append("  Fax: ").Append(Fax).Append("\n");
            sb.Append("  Validations: ").Append(Validations).Append("\n");
            sb.Append("  DisclosedFields: ").Append(DisclosedFields).Append("\n");
            sb.Append("  Verifications: ").Append(Verifications).Append("\n");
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
            // Brand (string) maxLength
            if (this.Brand != null && this.Brand.Length > 40)
            {
                yield return new ValidationResult("Invalid value for Brand, length must be less than 40.", new [] { "Brand" });
            }

            // Brand (string) minLength
            if (this.Brand != null && this.Brand.Length < 3)
            {
                yield return new ValidationResult("Invalid value for Brand, length must be greater than 3.", new [] { "Brand" });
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

            yield break;
        }
    }

}
