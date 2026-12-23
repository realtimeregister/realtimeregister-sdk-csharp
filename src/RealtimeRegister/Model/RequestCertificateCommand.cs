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
    /// Command to request a certificate.
    /// </summary>
    [DataContract(Name = "RequestCertificateCommand")]
    public partial class RequestCertificateCommand : IValidatableObject
    {

        /// <summary>
        /// Preferred language for validations, if not supplied a default is selected based on the country. Supported languages may differ per provider.
        /// </summary>

        [DataMember(Name = "language", EmitDefaultValue = true)]
        public CertificateRequestLanguage? Language
        {
            get{ return _Language;}
            set
            {
                _Language = value;
                _flagLanguage = true;
            }
        }
        private CertificateRequestLanguage? _Language;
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
        /// Initializes a new instance of the <see cref="RequestCertificateCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected RequestCertificateCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="RequestCertificateCommand" /> class.
        /// </summary>
        /// <param name="billables">Acknowledgment of billables for this request.</param>
        /// <param name="csr">A valid Certificate Signing Request (required).</param>
        /// <param name="domainName">Overrides the common name in the CSR, see requiredFields/optionalFields in the SSL product metadata for supported usage.</param>
        /// <param name="dcv">List of DCVs for this certificate.</param>
        /// <param name="san">List of SAN domains, overrides the alternative names in the CSR, only applicable for multi domain certificates.</param>
        /// <param name="organization">The organization, overrides the Organization field in the CSR.</param>
        /// <param name="state">The state, taken from the CSR when not explicitly passed.</param>
        /// <param name="address">The address, see requiredFields/optionalFields in the SSL product metadata for supported usage.</param>
        /// <param name="postalCode">The postal code, see requiredFields/optionalFields in the SSL product metadata for supported usage.</param>
        /// <param name="city">The city, overrides the City field in the CSR.</param>
        /// <param name="coc">Chamber Of Commerce identifier, see requiredFields/optionalFields in the SSL product metadata for supported usage.</param>
        /// <param name="approver">Approver of the certificate, see requiredFields/optionalFields in the SSL product metadata for usage..</param>
        /// <param name="language">Preferred language for validations, if not supplied a default is selected based on the country. Supported languages may differ per provider..</param>
        /// <param name="authKey">Use auth key validation for direct issuance, see requiredFields/optionalFields in the SSL product metadata for supported usage.</param>
        /// <param name="customer">The customer handle.</param>
        /// <param name="product">The product defines the type of certificate to create (required).</param>
        /// <param name="saEmail">Recipient for the Subscriber Agreement, see requiredFields/optionalFields in the SSL product metadata for supported usage.</param>
        /// <param name="period">The validity period of the certificate in months. Multi year certificates are delivered as a subscription service. (required).</param>
        /// <param name="country">The country, taken from the CSR when not explicitly passed.</param>
        /// <param name="uniqueValue">A unique value used for the file based domain control validation, when not supplied it is generated.</param>
        public RequestCertificateCommand(
            string csr,
            string product,
            int period,
            List<CommandBillable>? billables = default,
            string? domainName = default,
            List<CertificateDcv>? dcv = default,
            List<string>? san = default,
            string? organization = default,
            string? state = default,
            string? address = default,
            string? postalCode = default,
            string? city = default,
            string? coc = default,
            CertificateApprover? approver = default,
            CertificateRequestLanguage? language = default,
            bool? authKey = default,
            string? customer = default,
            string? saEmail = default,
            string? country = default,
            string? uniqueValue = default)
        {
            // to ensure "csr" is required (not null)
            if (csr == null)
            {
                throw new ArgumentNullException(nameof(csr), "RequestCertificateCommand requires csr");
            }
            this._Csr = csr;
            this._flagCsr = true;
            // to ensure "product" is required (not null)
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "RequestCertificateCommand requires product");
            }
            this._Product = product;
            this._flagProduct = true;
            this._Period = period;
            this._flagPeriod = true;
            this._Billables = billables;
            if (this.Billables != null)
            {
                this._flagBillables = true;
            }
            this._DomainName = domainName;
            if (this.DomainName != null)
            {
                this._flagDomainName = true;
            }
            this._Dcv = dcv;
            if (this.Dcv != null)
            {
                this._flagDcv = true;
            }
            this._San = san;
            if (this.San != null)
            {
                this._flagSan = true;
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
            this._Address = address;
            if (this.Address != null)
            {
                this._flagAddress = true;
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
            this._Coc = coc;
            if (this.Coc != null)
            {
                this._flagCoc = true;
            }
            this._Approver = approver;
            if (this.Approver != null)
            {
                this._flagApprover = true;
            }
            if (language != null)
            {
                this._Language = language.Value;
                this._flagLanguage = true;
            }
            if (authKey != null)
            {
                this._AuthKey = authKey.Value;
                this._flagAuthKey = true;
            }
            this._Customer = customer;
            if (this.Customer != null)
            {
                this._flagCustomer = true;
            }
            this._SaEmail = saEmail;
            if (this.SaEmail != null)
            {
                this._flagSaEmail = true;
            }
            this._Country = country;
            if (this.Country != null)
            {
                this._flagCountry = true;
            }
            this._UniqueValue = uniqueValue;
            if (this.UniqueValue != null)
            {
                this._flagUniqueValue = true;
            }
        }

        /// <summary>
        /// Acknowledgment of billables for this request
        /// </summary>
        [DataMember(Name = "billables", EmitDefaultValue = false)]
        public List<CommandBillable>? Billables
        {
            get{ return _Billables;}
            set
            {
                _Billables = value;
                _flagBillables = true;
            }
        }
        private List<CommandBillable>? _Billables;
        private bool _flagBillables;

        /// <summary>
        /// Whether Billables is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Billables was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeBillables()
        {
            return _flagBillables;
        }
        /// <summary>
        /// A valid Certificate Signing Request
        /// </summary>
        [DataMember(Name = "csr", IsRequired = true, EmitDefaultValue = true)]
        public string Csr
        {
            get{ return _Csr;}
            set
            {
                _Csr = value;
                _flagCsr = true;
            }
        }
        private string _Csr;
        private bool _flagCsr;

        /// <summary>
        /// Whether Csr is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Csr was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCsr()
        {
            return _flagCsr;
        }
        /// <summary>
        /// Overrides the common name in the CSR, see requiredFields/optionalFields in the SSL product metadata for supported usage
        /// </summary>
        [DataMember(Name = "domainName", EmitDefaultValue = false)]
        public string? DomainName
        {
            get{ return _DomainName;}
            set
            {
                _DomainName = value;
                _flagDomainName = true;
            }
        }
        private string? _DomainName;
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
        /// List of DCVs for this certificate
        /// </summary>
        [DataMember(Name = "dcv", EmitDefaultValue = false)]
        public List<CertificateDcv>? Dcv
        {
            get{ return _Dcv;}
            set
            {
                _Dcv = value;
                _flagDcv = true;
            }
        }
        private List<CertificateDcv>? _Dcv;
        private bool _flagDcv;

        /// <summary>
        /// Whether Dcv is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Dcv was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDcv()
        {
            return _flagDcv;
        }
        /// <summary>
        /// List of SAN domains, overrides the alternative names in the CSR, only applicable for multi domain certificates
        /// </summary>
        [DataMember(Name = "san", EmitDefaultValue = false)]
        public List<string>? San
        {
            get{ return _San;}
            set
            {
                _San = value;
                _flagSan = true;
            }
        }
        private List<string>? _San;
        private bool _flagSan;

        /// <summary>
        /// Whether San is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when San was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeSan()
        {
            return _flagSan;
        }
        /// <summary>
        /// The organization, overrides the Organization field in the CSR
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
        /// The state, taken from the CSR when not explicitly passed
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
        /// The address, see requiredFields/optionalFields in the SSL product metadata for supported usage
        /// </summary>
        [DataMember(Name = "address", EmitDefaultValue = false)]
        public string? Address
        {
            get{ return _Address;}
            set
            {
                _Address = value;
                _flagAddress = true;
            }
        }
        private string? _Address;
        private bool _flagAddress;

        /// <summary>
        /// Whether Address is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Address was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAddress()
        {
            return _flagAddress;
        }
        /// <summary>
        /// The postal code, see requiredFields/optionalFields in the SSL product metadata for supported usage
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
        /// The city, overrides the City field in the CSR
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
        /// Chamber Of Commerce identifier, see requiredFields/optionalFields in the SSL product metadata for supported usage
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
        /// Approver of the certificate, see requiredFields/optionalFields in the SSL product metadata for usage.
        /// </summary>
        [DataMember(Name = "approver", EmitDefaultValue = false)]
        public CertificateApprover? Approver
        {
            get{ return _Approver;}
            set
            {
                _Approver = value;
                _flagApprover = true;
            }
        }
        private CertificateApprover? _Approver;
        private bool _flagApprover;

        /// <summary>
        /// Whether Approver is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Approver was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeApprover()
        {
            return _flagApprover;
        }
        /// <summary>
        /// Use auth key validation for direct issuance, see requiredFields/optionalFields in the SSL product metadata for supported usage
        /// </summary>
        [DataMember(Name = "authKey", EmitDefaultValue = true)]
        public bool? AuthKey
        {
            get{ return _AuthKey;}
            set
            {
                _AuthKey = value;
                _flagAuthKey = true;
            }
        }
        private bool? _AuthKey;
        private bool _flagAuthKey;

        /// <summary>
        /// Whether AuthKey is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AuthKey was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAuthKey()
        {
            return _flagAuthKey;
        }
        /// <summary>
        /// The customer handle
        /// </summary>
        [DataMember(Name = "customer", EmitDefaultValue = false)]
        public string? Customer
        {
            get{ return _Customer;}
            set
            {
                _Customer = value;
                _flagCustomer = true;
            }
        }
        private string? _Customer;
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
        /// The product defines the type of certificate to create
        /// </summary>
        [DataMember(Name = "product", IsRequired = true, EmitDefaultValue = true)]
        public string Product
        {
            get{ return _Product;}
            set
            {
                _Product = value;
                _flagProduct = true;
            }
        }
        private string _Product;
        private bool _flagProduct;

        /// <summary>
        /// Whether Product is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Product was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProduct()
        {
            return _flagProduct;
        }
        /// <summary>
        /// Recipient for the Subscriber Agreement, see requiredFields/optionalFields in the SSL product metadata for supported usage
        /// </summary>
        [DataMember(Name = "saEmail", EmitDefaultValue = false)]
        public string? SaEmail
        {
            get{ return _SaEmail;}
            set
            {
                _SaEmail = value;
                _flagSaEmail = true;
            }
        }
        private string? _SaEmail;
        private bool _flagSaEmail;

        /// <summary>
        /// Whether SaEmail is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when SaEmail was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeSaEmail()
        {
            return _flagSaEmail;
        }
        /// <summary>
        /// The validity period of the certificate in months. Multi year certificates are delivered as a subscription service.
        /// </summary>
        [DataMember(Name = "period", IsRequired = true, EmitDefaultValue = true)]
        public int Period
        {
            get{ return _Period;}
            set
            {
                _Period = value;
                _flagPeriod = true;
            }
        }
        private int _Period;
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
        /// The country, taken from the CSR when not explicitly passed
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
        /// A unique value used for the file based domain control validation, when not supplied it is generated
        /// </summary>
        [DataMember(Name = "uniqueValue", EmitDefaultValue = false)]
        public string? UniqueValue
        {
            get{ return _UniqueValue;}
            set
            {
                _UniqueValue = value;
                _flagUniqueValue = true;
            }
        }
        private string? _UniqueValue;
        private bool _flagUniqueValue;

        /// <summary>
        /// Whether UniqueValue is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when UniqueValue was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeUniqueValue()
        {
            return _flagUniqueValue;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RequestCertificateCommand {\n");
            sb.Append("  Billables: ").Append(Billables).Append("\n");
            sb.Append("  Csr: ").Append(Csr).Append("\n");
            sb.Append("  DomainName: ").Append(DomainName).Append("\n");
            sb.Append("  Dcv: ").Append(Dcv).Append("\n");
            sb.Append("  San: ").Append(San).Append("\n");
            sb.Append("  Organization: ").Append(Organization).Append("\n");
            sb.Append("  State: ").Append(State).Append("\n");
            sb.Append("  Address: ").Append(Address).Append("\n");
            sb.Append("  PostalCode: ").Append(PostalCode).Append("\n");
            sb.Append("  City: ").Append(City).Append("\n");
            sb.Append("  Coc: ").Append(Coc).Append("\n");
            sb.Append("  Approver: ").Append(Approver).Append("\n");
            sb.Append("  Language: ").Append(Language).Append("\n");
            sb.Append("  AuthKey: ").Append(AuthKey).Append("\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  Product: ").Append(Product).Append("\n");
            sb.Append("  SaEmail: ").Append(SaEmail).Append("\n");
            sb.Append("  Period: ").Append(Period).Append("\n");
            sb.Append("  Country: ").Append(Country).Append("\n");
            sb.Append("  UniqueValue: ").Append(UniqueValue).Append("\n");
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
            if (this.DomainName != null && this.DomainName.Length < 4)
            {
                yield return new ValidationResult("Invalid value for DomainName, length must be greater than 4.", new [] { "DomainName" });
            }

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

            // SaEmail (string) maxLength
            if (this.SaEmail != null && this.SaEmail.Length > 255)
            {
                yield return new ValidationResult("Invalid value for SaEmail, length must be less than 255.", new [] { "SaEmail" });
            }

            // SaEmail (string) minLength
            if (this.SaEmail != null && this.SaEmail.Length < 6)
            {
                yield return new ValidationResult("Invalid value for SaEmail, length must be greater than 6.", new [] { "SaEmail" });
            }

            yield break;
        }
    }

}
