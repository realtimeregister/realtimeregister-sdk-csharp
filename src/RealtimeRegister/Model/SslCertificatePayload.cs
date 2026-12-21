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
    /// An SSL certificate in an expiry report
    /// </summary>
    [DataContract(Name = "SslCertificatePayload")]
    public partial class SslCertificatePayload : IValidatableObject
    {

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
        /// The type of the certificate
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
        /// Initializes a new instance of the <see cref="SslCertificatePayload" /> class.
        /// </summary>
        /// <param name="id">The ID of the certificate.</param>
        /// <param name="validationType">The validation type of the certificate.</param>
        /// <param name="certificateType">The type of the certificate.</param>
        /// <param name="product">The product of the certificate.</param>
        /// <param name="domainName">The domain name of the certificate.</param>
        /// <param name="organization">The organization of the certificate.</param>
        /// <param name="addressLine">The address lines of the organization.</param>
        /// <param name="city">The city of the organization.</param>
        /// <param name="state">The state of the organization.</param>
        /// <param name="postalCode">The postal code of the organization.</param>
        /// <param name="country">The ISO 3166-1 alpha-2 country code of the organization.</param>
        /// <param name="properties">The additional properties of the certificate.</param>
        /// <param name="providerId">The ID of the certificate at the provider.</param>
        /// <param name="expiryDate">The end of the validity period of the certificate.</param>
        /// <param name="startDate">The start of the validity period of the certificate.</param>
        /// <param name="subscriptionEndDate">The end of the subscription of the certificate.</param>
        public SslCertificatePayload(
            long? id = default,
            SslValidationType? validationType = default,
            CertificateType? certificateType = default,
            string? product = default,
            string? domainName = default,
            string? organization = default,
            List<string>? addressLine = default,
            string? city = default,
            string? state = default,
            string? postalCode = default,
            string? country = default,
            Dictionary<string, string>? properties = default,
            string? providerId = default,
            DateTime? expiryDate = default,
            DateTime? startDate = default,
            DateTime? subscriptionEndDate = default)
        {
            if (id != null)
            {
                this._Id = id.Value;
                this._flagId = true;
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
            this._SubscriptionEndDate = subscriptionEndDate;
            if (this.SubscriptionEndDate != null)
            {
                this._flagSubscriptionEndDate = true;
            }
        }

        /// <summary>
        /// The ID of the certificate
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
        /// The product of the certificate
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
        /// The domain name of the certificate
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
        /// The organization of the certificate
        /// </summary>
        [DataMember(Name = "organization", EmitDefaultValue = true)]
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
        /// The address lines of the organization
        /// </summary>
        [DataMember(Name = "addressLine", EmitDefaultValue = true)]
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
        /// The city of the organization
        /// </summary>
        [DataMember(Name = "city", EmitDefaultValue = true)]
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
        /// The state of the organization
        /// </summary>
        [DataMember(Name = "state", EmitDefaultValue = true)]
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
        /// The postal code of the organization
        /// </summary>
        [DataMember(Name = "postalCode", EmitDefaultValue = true)]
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
        /// The ISO 3166-1 alpha-2 country code of the organization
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
        /// The additional properties of the certificate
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
        /// The end of the validity period of the certificate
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
        /// The start of the validity period of the certificate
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
        /// The end of the subscription of the certificate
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SslCertificatePayload {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  ValidationType: ").Append(ValidationType).Append("\n");
            sb.Append("  CertificateType: ").Append(CertificateType).Append("\n");
            sb.Append("  Product: ").Append(Product).Append("\n");
            sb.Append("  DomainName: ").Append(DomainName).Append("\n");
            sb.Append("  Organization: ").Append(Organization).Append("\n");
            sb.Append("  AddressLine: ").Append(AddressLine).Append("\n");
            sb.Append("  City: ").Append(City).Append("\n");
            sb.Append("  State: ").Append(State).Append("\n");
            sb.Append("  PostalCode: ").Append(PostalCode).Append("\n");
            sb.Append("  Country: ").Append(Country).Append("\n");
            sb.Append("  Properties: ").Append(Properties).Append("\n");
            sb.Append("  ProviderId: ").Append(ProviderId).Append("\n");
            sb.Append("  ExpiryDate: ").Append(ExpiryDate).Append("\n");
            sb.Append("  StartDate: ").Append(StartDate).Append("\n");
            sb.Append("  SubscriptionEndDate: ").Append(SubscriptionEndDate).Append("\n");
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
