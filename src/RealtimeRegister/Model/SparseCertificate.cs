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
    /// <para>An SSL certificate</para><para>The shape a <c>fields</c> selection answers with: Certificate with every property optional. Only the guarantee differs - the properties, their types and their documentation are the same. Ask without <c>fields</c> to get a full Certificate and its guarantees back.</para>
    /// </summary>
    [DataContract(Name = "SparseCertificate")]
    public partial class SparseCertificate : IValidatableObject
    {

        /// <summary>
        /// The SSL provider that issued the certificate
        /// </summary>

        [DataMember(Name = "provider", EmitDefaultValue = true)]
        public SslProvider? Provider
        {
            get{ return _Provider;}
            set
            {
                _Provider = value;
                _flagProvider = true;
            }
        }
        private SslProvider? _Provider;
        private bool _flagProvider;

        /// <summary>
        /// Whether Provider is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Provider was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProvider()
        {
            return _flagProvider;
        }

        /// <summary>
        /// The validation type of the certificate
        /// </summary>

        [DataMember(Name = "validationType", EmitDefaultValue = true)]
        public SslValidationType? ValidationType
        {
            get{ return _ValidationType;}
            set
            {
                _ValidationType = value;
                _flagValidationType = true;
            }
        }
        private SslValidationType? _ValidationType;
        private bool _flagValidationType;

        /// <summary>
        /// Whether ValidationType is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ValidationType was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeValidationType()
        {
            return _flagValidationType;
        }

        /// <summary>
        /// The type of certificate
        /// </summary>

        [DataMember(Name = "certificateType", EmitDefaultValue = true)]
        public CertificateType? CertificateType
        {
            get{ return _CertificateType;}
            set
            {
                _CertificateType = value;
                _flagCertificateType = true;
            }
        }
        private CertificateType? _CertificateType;
        private bool _flagCertificateType;

        /// <summary>
        /// Whether CertificateType is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when CertificateType was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCertificateType()
        {
            return _flagCertificateType;
        }

        /// <summary>
        /// The status of the certificate
        /// </summary>

        [DataMember(Name = "status", EmitDefaultValue = true)]
        public CertificateStatus? Status
        {
            get{ return _Status;}
            set
            {
                _Status = value;
                _flagStatus = true;
            }
        }
        private CertificateStatus? _Status;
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
        /// The public key algorithm of the certificate
        /// </summary>

        [DataMember(Name = "publicKeyAlgorithm", EmitDefaultValue = true)]
        public PublicKeyAlgorithm? PublicKeyAlgorithm
        {
            get{ return _PublicKeyAlgorithm;}
            set
            {
                _PublicKeyAlgorithm = value;
                _flagPublicKeyAlgorithm = true;
            }
        }
        private PublicKeyAlgorithm? _PublicKeyAlgorithm;
        private bool _flagPublicKeyAlgorithm;

        /// <summary>
        /// Whether PublicKeyAlgorithm is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PublicKeyAlgorithm was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePublicKeyAlgorithm()
        {
            return _flagPublicKeyAlgorithm;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="SparseCertificate" /> class.
        /// </summary>
        /// <param name="id">The certificate ID.</param>
        /// <param name="provider">The SSL provider that issued the certificate.</param>
        /// <param name="contact">The handle of the contact for the certificate.</param>
        /// <param name="customer">The customer the certificate belongs to.</param>
        /// <param name="validationType">The validation type of the certificate.</param>
        /// <param name="certificateType">The type of certificate.</param>
        /// <param name="product">The product the certificate was requested with.</param>
        /// <param name="csr">The Certificate Signing Request the certificate was issued for.</param>
        /// <param name="domainName">The common name of the certificate.</param>
        /// <param name="organization">The organization.</param>
        /// <param name="department">The department.</param>
        /// <param name="addressLine">The address lines.</param>
        /// <param name="city">The city.</param>
        /// <param name="state">The state or province.</param>
        /// <param name="postalCode">The postal code.</param>
        /// <param name="country">The ISO 3166-1 alpha-2 country code.</param>
        /// <param name="coc">Chamber Of Commerce identifier.</param>
        /// <param name="properties">Provider specific certificate properties.</param>
        /// <param name="providerId">The ID of the certificate at the provider.</param>
        /// <param name="process">The ID of the process the certificate was requested with, absent for certificates from before 2020.</param>
        /// <param name="expiryDate">The date the certificate expires.</param>
        /// <param name="startDate">The date the certificate becomes valid.</param>
        /// <param name="subscriptionEndDate">The date the subscription for the certificate ends.</param>
        /// <param name="san">The subject alternative names of the certificate.</param>
        /// <param name="status">The status of the certificate.</param>
        /// <param name="publicKeyAlgorithm">The public key algorithm of the certificate.</param>
        /// <param name="publicKeySize">The public key size of the certificate, in bits.</param>
        /// <param name="certificate">The issued certificate, PEM encoded.</param>
        /// <param name="fingerprint">The fingerprint of the certificate.</param>
        public SparseCertificate(
            long? id = default,
            SslProvider? provider = default,
            string? contact = default,
            string? customer = default,
            SslValidationType? validationType = default,
            CertificateType? certificateType = default,
            string? product = default,
            string? csr = default,
            string? domainName = default,
            string? organization = default,
            string? department = default,
            List<string>? addressLine = default,
            string? city = default,
            string? state = default,
            string? postalCode = default,
            string? country = default,
            string? coc = default,
            Dictionary<string, string>? properties = default,
            string? providerId = default,
            long? process = default,
            DateTime? expiryDate = default,
            DateTime? startDate = default,
            DateTime? subscriptionEndDate = default,
            List<string>? san = default,
            CertificateStatus? status = default,
            PublicKeyAlgorithm? publicKeyAlgorithm = default,
            int? publicKeySize = default,
            string? certificate = default,
            string? fingerprint = default)
        {
            if (id != null)
            {
                this._Id = id.Value;
                this._flagId = true;
            }
            if (provider != null)
            {
                this._Provider = provider.Value;
                this._flagProvider = true;
            }
            this._Contact = contact;
            if (this.Contact != null)
            {
                this._flagContact = true;
            }
            this._Customer = customer;
            if (this.Customer != null)
            {
                this._flagCustomer = true;
            }
            if (validationType != null)
            {
                this._ValidationType = validationType.Value;
                this._flagValidationType = true;
            }
            if (certificateType != null)
            {
                this._CertificateType = certificateType.Value;
                this._flagCertificateType = true;
            }
            this._Product = product;
            if (this.Product != null)
            {
                this._flagProduct = true;
            }
            this._Csr = csr;
            if (this.Csr != null)
            {
                this._flagCsr = true;
            }
            this._DomainName = domainName;
            if (this.DomainName != null)
            {
                this._flagDomainName = true;
            }
            this._Organization = organization;
            if (this.Organization != null)
            {
                this._flagOrganization = true;
            }
            this._Department = department;
            if (this.Department != null)
            {
                this._flagDepartment = true;
            }
            this._AddressLine = addressLine;
            if (this.AddressLine != null)
            {
                this._flagAddressLine = true;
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
            this._PostalCode = postalCode;
            if (this.PostalCode != null)
            {
                this._flagPostalCode = true;
            }
            this._Country = country;
            if (this.Country != null)
            {
                this._flagCountry = true;
            }
            this._Coc = coc;
            if (this.Coc != null)
            {
                this._flagCoc = true;
            }
            this._Properties = properties;
            if (this.Properties != null)
            {
                this._flagProperties = true;
            }
            this._ProviderId = providerId;
            if (this.ProviderId != null)
            {
                this._flagProviderId = true;
            }
            if (process != null)
            {
                this._Process = process.Value;
                this._flagProcess = true;
            }
            if (expiryDate != null)
            {
                this._ExpiryDate = expiryDate.Value;
                this._flagExpiryDate = true;
            }
            if (startDate != null)
            {
                this._StartDate = startDate.Value;
                this._flagStartDate = true;
            }
            if (subscriptionEndDate != null)
            {
                this._SubscriptionEndDate = subscriptionEndDate.Value;
                this._flagSubscriptionEndDate = true;
            }
            this._San = san;
            if (this.San != null)
            {
                this._flagSan = true;
            }
            if (status != null)
            {
                this._Status = status.Value;
                this._flagStatus = true;
            }
            if (publicKeyAlgorithm != null)
            {
                this._PublicKeyAlgorithm = publicKeyAlgorithm.Value;
                this._flagPublicKeyAlgorithm = true;
            }
            if (publicKeySize != null)
            {
                this._PublicKeySize = publicKeySize.Value;
                this._flagPublicKeySize = true;
            }
            this._Certificate = certificate;
            if (this.Certificate != null)
            {
                this._flagCertificate = true;
            }
            this._Fingerprint = fingerprint;
            if (this.Fingerprint != null)
            {
                this._flagFingerprint = true;
            }
        }

        /// <summary>
        /// The certificate ID
        /// </summary>
        [DataMember(Name = "id", EmitDefaultValue = true)]
        public long? Id
        {
            get{ return _Id;}
            set
            {
                _Id = value;
                _flagId = true;
            }
        }
        private long? _Id;
        private bool _flagId;

        /// <summary>
        /// Whether Id is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Id was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeId()
        {
            return _flagId;
        }
        /// <summary>
        /// The handle of the contact for the certificate
        /// </summary>
        [DataMember(Name = "contact", EmitDefaultValue = false)]
        public string? Contact
        {
            get{ return _Contact;}
            set
            {
                _Contact = value;
                _flagContact = true;
            }
        }
        private string? _Contact;
        private bool _flagContact;

        /// <summary>
        /// Whether Contact is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Contact was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeContact()
        {
            return _flagContact;
        }
        /// <summary>
        /// The customer the certificate belongs to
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
        /// The product the certificate was requested with
        /// </summary>
        [DataMember(Name = "product", EmitDefaultValue = false)]
        public string? Product
        {
            get{ return _Product;}
            set
            {
                _Product = value;
                _flagProduct = true;
            }
        }
        private string? _Product;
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
        /// The Certificate Signing Request the certificate was issued for
        /// </summary>
        [DataMember(Name = "csr", EmitDefaultValue = false)]
        public string? Csr
        {
            get{ return _Csr;}
            set
            {
                _Csr = value;
                _flagCsr = true;
            }
        }
        private string? _Csr;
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
        /// The common name of the certificate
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
        /// The organization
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
        /// The department
        /// </summary>
        [DataMember(Name = "department", EmitDefaultValue = false)]
        public string? Department
        {
            get{ return _Department;}
            set
            {
                _Department = value;
                _flagDepartment = true;
            }
        }
        private string? _Department;
        private bool _flagDepartment;

        /// <summary>
        /// Whether Department is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Department was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDepartment()
        {
            return _flagDepartment;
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
        /// Chamber Of Commerce identifier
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
        /// Provider specific certificate properties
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
        /// The ID of the certificate at the provider
        /// </summary>
        [DataMember(Name = "providerId", EmitDefaultValue = false)]
        public string? ProviderId
        {
            get{ return _ProviderId;}
            set
            {
                _ProviderId = value;
                _flagProviderId = true;
            }
        }
        private string? _ProviderId;
        private bool _flagProviderId;

        /// <summary>
        /// Whether ProviderId is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ProviderId was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProviderId()
        {
            return _flagProviderId;
        }
        /// <summary>
        /// The ID of the process the certificate was requested with, absent for certificates from before 2020
        /// </summary>
        [DataMember(Name = "process", EmitDefaultValue = true)]
        public long? Process
        {
            get{ return _Process;}
            set
            {
                _Process = value;
                _flagProcess = true;
            }
        }
        private long? _Process;
        private bool _flagProcess;

        /// <summary>
        /// Whether Process is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Process was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProcess()
        {
            return _flagProcess;
        }
        /// <summary>
        /// The date the certificate expires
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
        /// The date the certificate becomes valid
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "startDate", EmitDefaultValue = true)]
        public DateTime? StartDate
        {
            get{ return _StartDate;}
            set
            {
                _StartDate = value;
                _flagStartDate = true;
            }
        }
        private DateTime? _StartDate;
        private bool _flagStartDate;

        /// <summary>
        /// Whether StartDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when StartDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeStartDate()
        {
            return _flagStartDate;
        }
        /// <summary>
        /// The date the subscription for the certificate ends
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "subscriptionEndDate", EmitDefaultValue = true)]
        public DateTime? SubscriptionEndDate
        {
            get{ return _SubscriptionEndDate;}
            set
            {
                _SubscriptionEndDate = value;
                _flagSubscriptionEndDate = true;
            }
        }
        private DateTime? _SubscriptionEndDate;
        private bool _flagSubscriptionEndDate;

        /// <summary>
        /// Whether SubscriptionEndDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when SubscriptionEndDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeSubscriptionEndDate()
        {
            return _flagSubscriptionEndDate;
        }
        /// <summary>
        /// The subject alternative names of the certificate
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
        /// The public key size of the certificate, in bits
        /// </summary>
        [DataMember(Name = "publicKeySize", EmitDefaultValue = true)]
        public int? PublicKeySize
        {
            get{ return _PublicKeySize;}
            set
            {
                _PublicKeySize = value;
                _flagPublicKeySize = true;
            }
        }
        private int? _PublicKeySize;
        private bool _flagPublicKeySize;

        /// <summary>
        /// Whether PublicKeySize is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PublicKeySize was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePublicKeySize()
        {
            return _flagPublicKeySize;
        }
        /// <summary>
        /// The issued certificate, PEM encoded
        /// </summary>
        [DataMember(Name = "certificate", EmitDefaultValue = false)]
        public string? Certificate
        {
            get{ return _Certificate;}
            set
            {
                _Certificate = value;
                _flagCertificate = true;
            }
        }
        private string? _Certificate;
        private bool _flagCertificate;

        /// <summary>
        /// Whether Certificate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Certificate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCertificate()
        {
            return _flagCertificate;
        }
        /// <summary>
        /// The fingerprint of the certificate
        /// </summary>
        [DataMember(Name = "fingerprint", EmitDefaultValue = false)]
        public string? Fingerprint
        {
            get{ return _Fingerprint;}
            set
            {
                _Fingerprint = value;
                _flagFingerprint = true;
            }
        }
        private string? _Fingerprint;
        private bool _flagFingerprint;

        /// <summary>
        /// Whether Fingerprint is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Fingerprint was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeFingerprint()
        {
            return _flagFingerprint;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SparseCertificate {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Provider: ").Append(Provider).Append("\n");
            sb.Append("  Contact: ").Append(Contact).Append("\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  ValidationType: ").Append(ValidationType).Append("\n");
            sb.Append("  CertificateType: ").Append(CertificateType).Append("\n");
            sb.Append("  Product: ").Append(Product).Append("\n");
            sb.Append("  Csr: ").Append(Csr).Append("\n");
            sb.Append("  DomainName: ").Append(DomainName).Append("\n");
            sb.Append("  Organization: ").Append(Organization).Append("\n");
            sb.Append("  Department: ").Append(Department).Append("\n");
            sb.Append("  AddressLine: ").Append(AddressLine).Append("\n");
            sb.Append("  City: ").Append(City).Append("\n");
            sb.Append("  State: ").Append(State).Append("\n");
            sb.Append("  PostalCode: ").Append(PostalCode).Append("\n");
            sb.Append("  Country: ").Append(Country).Append("\n");
            sb.Append("  Coc: ").Append(Coc).Append("\n");
            sb.Append("  Properties: ").Append(Properties).Append("\n");
            sb.Append("  ProviderId: ").Append(ProviderId).Append("\n");
            sb.Append("  Process: ").Append(Process).Append("\n");
            sb.Append("  ExpiryDate: ").Append(ExpiryDate).Append("\n");
            sb.Append("  StartDate: ").Append(StartDate).Append("\n");
            sb.Append("  SubscriptionEndDate: ").Append(SubscriptionEndDate).Append("\n");
            sb.Append("  San: ").Append(San).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  PublicKeyAlgorithm: ").Append(PublicKeyAlgorithm).Append("\n");
            sb.Append("  PublicKeySize: ").Append(PublicKeySize).Append("\n");
            sb.Append("  Certificate: ").Append(Certificate).Append("\n");
            sb.Append("  Fingerprint: ").Append(Fingerprint).Append("\n");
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

            yield break;
        }
    }

}
