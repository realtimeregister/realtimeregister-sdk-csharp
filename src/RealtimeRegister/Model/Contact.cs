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
    /// A contact
    /// </summary>
    [DataContract(Name = "Contact")]
    public partial class Contact : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Contact" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected Contact() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="Contact" /> class.
        /// </summary>
        /// <param name="customer">The customer handle (required).</param>
        /// <param name="brand">The brand the contact belongs to (required).</param>
        /// <param name="handle">The contact handle (required).</param>
        /// <param name="organization">The name of the organization.</param>
        /// <param name="name">The name of the person (required).</param>
        /// <param name="addressLine">The address lines (required).</param>
        /// <param name="postalCode">The postal code (required).</param>
        /// <param name="city">The city (required).</param>
        /// <param name="state">The state or province.</param>
        /// <param name="country">The ISO 3166-1 alpha-2 country code (required).</param>
        /// <param name="email">The email address (required).</param>
        /// <param name="voice">The telephone number (required).</param>
        /// <param name="fax">The fax number.</param>
        /// <param name="createdDate">The date the contact was created (required).</param>
        /// <param name="updatedDate">The date the contact was last updated.</param>
        /// <param name="validations">Categories the contact has validated.</param>
        /// <param name="verifications">Verifications performed for this contact.</param>
        /// <param name="disclosedFields">The fields disclosed in public registry directories, left out when none are.</param>
        /// <param name="registries">The names of the registries this contact is linked to.</param>
        /// <param name="registryAccounts"><i>Gateway</i>: The associated contact objects at registries.</param>
        /// <param name="properties">Contact registry properties, nested map of registry and the contact properties for that registry, left out when there are none.</param>
        public Contact(
            string customer,
            string brand,
            string handle,
            string name,
            List<string> addressLine,
            string postalCode,
            string city,
            string country,
            string email,
            string voice,
            DateTime createdDate,
            string? organization = default,
            string? state = default,
            string? fax = default,
            DateTime? updatedDate = default,
            List<ContactValidation>? validations = default,
            List<ContactVerification>? verifications = default,
            List<DisclosedField>? disclosedFields = default,
            List<string>? registries = default,
            List<ContactRegistryAccount>? registryAccounts = default,
            Dictionary<string, Dictionary<string, string>>? properties = default)
        {
            // to ensure "customer" is required (not null)
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer), "Contact requires customer");
            }
            this._Customer = customer;
            this._flagCustomer = true;
            // to ensure "brand" is required (not null)
            if (brand == null)
            {
                throw new ArgumentNullException(nameof(brand), "Contact requires brand");
            }
            this._Brand = brand;
            this._flagBrand = true;
            // to ensure "handle" is required (not null)
            if (handle == null)
            {
                throw new ArgumentNullException(nameof(handle), "Contact requires handle");
            }
            this._Handle = handle;
            this._flagHandle = true;
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name), "Contact requires name");
            }
            this._Name = name;
            this._flagName = true;
            // to ensure "addressLine" is required (not null)
            if (addressLine == null)
            {
                throw new ArgumentNullException(nameof(addressLine), "Contact requires addressLine");
            }
            this._AddressLine = addressLine;
            this._flagAddressLine = true;
            // to ensure "postalCode" is required (not null)
            if (postalCode == null)
            {
                throw new ArgumentNullException(nameof(postalCode), "Contact requires postalCode");
            }
            this._PostalCode = postalCode;
            this._flagPostalCode = true;
            // to ensure "city" is required (not null)
            if (city == null)
            {
                throw new ArgumentNullException(nameof(city), "Contact requires city");
            }
            this._City = city;
            this._flagCity = true;
            // to ensure "country" is required (not null)
            if (country == null)
            {
                throw new ArgumentNullException(nameof(country), "Contact requires country");
            }
            this._Country = country;
            this._flagCountry = true;
            // to ensure "email" is required (not null)
            if (email == null)
            {
                throw new ArgumentNullException(nameof(email), "Contact requires email");
            }
            this._Email = email;
            this._flagEmail = true;
            // to ensure "voice" is required (not null)
            if (voice == null)
            {
                throw new ArgumentNullException(nameof(voice), "Contact requires voice");
            }
            this._Voice = voice;
            this._flagVoice = true;
            this._CreatedDate = createdDate;
            this._flagCreatedDate = true;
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
            if (updatedDate != null)
            {
                this._UpdatedDate = updatedDate.Value;
                this._flagUpdatedDate = true;
            }
            this._Validations = validations;
            if (this.Validations != null)
            {
                this._flagValidations = true;
            }
            this._Verifications = verifications;
            if (this.Verifications != null)
            {
                this._flagVerifications = true;
            }
            this._DisclosedFields = disclosedFields;
            if (this.DisclosedFields != null)
            {
                this._flagDisclosedFields = true;
            }
            this._Registries = registries;
            if (this.Registries != null)
            {
                this._flagRegistries = true;
            }
            this._RegistryAccounts = registryAccounts;
            if (this.RegistryAccounts != null)
            {
                this._flagRegistryAccounts = true;
            }
            this._Properties = properties;
            if (this.Properties != null)
            {
                this._flagProperties = true;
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
        /// The brand the contact belongs to
        /// </summary>
        [DataMember(Name = "brand", IsRequired = true, EmitDefaultValue = true)]
        public string Brand
        {
            get{ return _Brand;}
            set
            {
                _Brand = value;
                _flagBrand = true;
            }
        }
        private string _Brand;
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
        /// The contact handle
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
        /// The date the contact was created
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
        /// The date the contact was last updated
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
        /// Categories the contact has validated
        /// </summary>
        [DataMember(Name = "validations", EmitDefaultValue = false)]
        public List<ContactValidation>? Validations
        {
            get{ return _Validations;}
            set
            {
                _Validations = value;
                _flagValidations = true;
            }
        }
        private List<ContactValidation>? _Validations;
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
        /// Verifications performed for this contact
        /// </summary>
        [DataMember(Name = "verifications", EmitDefaultValue = false)]
        public List<ContactVerification>? Verifications
        {
            get{ return _Verifications;}
            set
            {
                _Verifications = value;
                _flagVerifications = true;
            }
        }
        private List<ContactVerification>? _Verifications;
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
        /// The fields disclosed in public registry directories, left out when none are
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
        /// The names of the registries this contact is linked to
        /// </summary>
        [DataMember(Name = "registries", EmitDefaultValue = false)]
        public List<string>? Registries
        {
            get{ return _Registries;}
            set
            {
                _Registries = value;
                _flagRegistries = true;
            }
        }
        private List<string>? _Registries;
        private bool _flagRegistries;

        /// <summary>
        /// Whether Registries is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Registries was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistries()
        {
            return _flagRegistries;
        }
        /// <summary>
        /// <i>Gateway</i>: The associated contact objects at registries
        /// </summary>
        [DataMember(Name = "registryAccounts", EmitDefaultValue = false)]
        public List<ContactRegistryAccount>? RegistryAccounts
        {
            get{ return _RegistryAccounts;}
            set
            {
                _RegistryAccounts = value;
                _flagRegistryAccounts = true;
            }
        }
        private List<ContactRegistryAccount>? _RegistryAccounts;
        private bool _flagRegistryAccounts;

        /// <summary>
        /// Whether RegistryAccounts is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RegistryAccounts was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistryAccounts()
        {
            return _flagRegistryAccounts;
        }
        /// <summary>
        /// Contact registry properties, nested map of registry and the contact properties for that registry, left out when there are none
        /// </summary>
        [DataMember(Name = "properties", EmitDefaultValue = false)]
        public Dictionary<string, Dictionary<string, string>>? Properties
        {
            get{ return _Properties;}
            set
            {
                _Properties = value;
                _flagProperties = true;
            }
        }
        private Dictionary<string, Dictionary<string, string>>? _Properties;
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class Contact {\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  Brand: ").Append(Brand).Append("\n");
            sb.Append("  Handle: ").Append(Handle).Append("\n");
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
            sb.Append("  CreatedDate: ").Append(CreatedDate).Append("\n");
            sb.Append("  UpdatedDate: ").Append(UpdatedDate).Append("\n");
            sb.Append("  Validations: ").Append(Validations).Append("\n");
            sb.Append("  Verifications: ").Append(Verifications).Append("\n");
            sb.Append("  DisclosedFields: ").Append(DisclosedFields).Append("\n");
            sb.Append("  Registries: ").Append(Registries).Append("\n");
            sb.Append("  RegistryAccounts: ").Append(RegistryAccounts).Append("\n");
            sb.Append("  Properties: ").Append(Properties).Append("\n");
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

            yield break;
        }
    }

}
