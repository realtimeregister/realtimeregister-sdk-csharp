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
    /// The command of a customer create process.
    /// </summary>
    [DataContract(Name = "CreateCustomerCommand")]
    public partial class CreateCustomerCommand : IValidatableObject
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
        /// Gets or Sets Language
        /// </summary>

        [DataMember(Name = "language", IsRequired = true, EmitDefaultValue = true)]
        public Language Language
        {
            get{ return _Language;}
            set
            {
                _Language = value;
                _flagLanguage = true;
            }
        }
        private Language _Language;
        private bool _flagLanguage;

        /// <summary>
        /// Whether Language is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Language was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLanguage()
        {
            return _flagLanguage;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateCustomerCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CreateCustomerCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateCustomerCommand" /> class.
        /// </summary>
        /// <param name="organization">organization (required).</param>
        /// <param name="organizationLatin">organizationLatin.</param>
        /// <param name="name">name (required).</param>
        /// <param name="gender">gender.</param>
        /// <param name="addressLine">addressLine (required).</param>
        /// <param name="postalCode">postalCode (required).</param>
        /// <param name="city">city (required).</param>
        /// <param name="state">state.</param>
        /// <param name="country">country (required).</param>
        /// <param name="email">email (required).</param>
        /// <param name="voice">voice (required).</param>
        /// <param name="fax">fax.</param>
        /// <param name="vatNumber">vatNumber.</param>
        /// <param name="coc">coc.</param>
        /// <param name="language">language (required).</param>
        /// <param name="features">features.</param>
        /// <param name="role">role.</param>
        public CreateCustomerCommand(
            string organization,
            string name,
            List<string> addressLine,
            string postalCode,
            string city,
            string country,
            string email,
            string voice,
            Language language,
            string? organizationLatin = default,
            Gender? gender = default,
            string? state = default,
            string? fax = default,
            string? vatNumber = default,
            string? coc = default,
            List<CustomerFeature>? features = default,
            string? role = default)
        {
            // to ensure "organization" is required (not null)
            if (organization == null)
            {
                throw new ArgumentNullException(nameof(organization), "CreateCustomerCommand requires organization");
            }
            this._Organization = organization;
            this._flagOrganization = true;
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name), "CreateCustomerCommand requires name");
            }
            this._Name = name;
            this._flagName = true;
            // to ensure "addressLine" is required (not null)
            if (addressLine == null)
            {
                throw new ArgumentNullException(nameof(addressLine), "CreateCustomerCommand requires addressLine");
            }
            this._AddressLine = addressLine;
            this._flagAddressLine = true;
            // to ensure "postalCode" is required (not null)
            if (postalCode == null)
            {
                throw new ArgumentNullException(nameof(postalCode), "CreateCustomerCommand requires postalCode");
            }
            this._PostalCode = postalCode;
            this._flagPostalCode = true;
            // to ensure "city" is required (not null)
            if (city == null)
            {
                throw new ArgumentNullException(nameof(city), "CreateCustomerCommand requires city");
            }
            this._City = city;
            this._flagCity = true;
            // to ensure "country" is required (not null)
            if (country == null)
            {
                throw new ArgumentNullException(nameof(country), "CreateCustomerCommand requires country");
            }
            this._Country = country;
            this._flagCountry = true;
            // to ensure "email" is required (not null)
            if (email == null)
            {
                throw new ArgumentNullException(nameof(email), "CreateCustomerCommand requires email");
            }
            this._Email = email;
            this._flagEmail = true;
            // to ensure "voice" is required (not null)
            if (voice == null)
            {
                throw new ArgumentNullException(nameof(voice), "CreateCustomerCommand requires voice");
            }
            this._Voice = voice;
            this._flagVoice = true;
            this._Language = language;
            this._flagLanguage = true;
            this._OrganizationLatin = organizationLatin;
            if (this.OrganizationLatin != null)
            {
                this._flagOrganizationLatin = true;
            }
            if (gender != null)
            {
                this._Gender = gender.Value;
                this._flagGender = true;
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
            this._Features = features;
            if (this.Features != null)
            {
                this._flagFeatures = true;
            }
            this._Role = role;
            if (this.Role != null)
            {
                this._flagRole = true;
            }
        }

        /// <summary>
        /// Gets or Sets Organization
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
        /// Gets or Sets OrganizationLatin
        /// </summary>
        [DataMember(Name = "organizationLatin", EmitDefaultValue = false)]
        public string? OrganizationLatin
        {
            get{ return _OrganizationLatin;}
            set
            {
                _OrganizationLatin = value;
                _flagOrganizationLatin = true;
            }
        }
        private string? _OrganizationLatin;
        private bool _flagOrganizationLatin;

        /// <summary>
        /// Whether OrganizationLatin is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when OrganizationLatin was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeOrganizationLatin()
        {
            return _flagOrganizationLatin;
        }
        /// <summary>
        /// Gets or Sets Name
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
        /// Gets or Sets AddressLine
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
        /// Gets or Sets PostalCode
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
        /// Gets or Sets City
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
        /// Gets or Sets Email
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
        /// Gets or Sets Voice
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
        /// Gets or Sets Role
        /// </summary>
        [DataMember(Name = "role", EmitDefaultValue = false)]
        public string? Role
        {
            get{ return _Role;}
            set
            {
                _Role = value;
                _flagRole = true;
            }
        }
        private string? _Role;
        private bool _flagRole;

        /// <summary>
        /// Whether Role is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Role was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRole()
        {
            return _flagRole;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreateCustomerCommand {\n");
            sb.Append("  Organization: ").Append(Organization).Append("\n");
            sb.Append("  OrganizationLatin: ").Append(OrganizationLatin).Append("\n");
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
            sb.Append("  Language: ").Append(Language).Append("\n");
            sb.Append("  Features: ").Append(Features).Append("\n");
            sb.Append("  Role: ").Append(Role).Append("\n");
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

            // Fax (string) minLength
            if (this.Fax != null && this.Fax.Length < 4)
            {
                yield return new ValidationResult("Invalid value for Fax, length must be greater than 4.", new [] { "Fax" });
            }

            // Role (string) maxLength
            if (this.Role != null && this.Role.Length > 40)
            {
                yield return new ValidationResult("Invalid value for Role, length must be less than 40.", new [] { "Role" });
            }

            // Role (string) minLength
            if (this.Role != null && this.Role.Length < 3)
            {
                yield return new ValidationResult("Invalid value for Role, length must be greater than 3.", new [] { "Role" });
            }

            yield break;
        }
    }

}
