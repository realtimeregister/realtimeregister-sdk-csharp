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
    /// An SSL product
    /// </summary>
    [DataContract(Name = "SslProduct")]
    public partial class SslProduct : IValidatableObject
    {

        /// <summary>
        /// The type of validation
        /// </summary>

        [DataMember(Name = "validationType", IsRequired = true, EmitDefaultValue = true)]
        public SslValidationType ValidationType
        {
            get{ return _ValidationType;}
            set
            {
                _ValidationType = value;
                _flagValidationType = true;
            }
        }
        private SslValidationType _ValidationType;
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

        [DataMember(Name = "certificateType", IsRequired = true, EmitDefaultValue = true)]
        public CertificateType CertificateType
        {
            get{ return _CertificateType;}
            set
            {
                _CertificateType = value;
                _flagCertificateType = true;
            }
        }
        private CertificateType _CertificateType;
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
        /// Initializes a new instance of the <see cref="SslProduct" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected SslProduct() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="SslProduct" /> class.
        /// </summary>
        /// <param name="product">SSL product identifier (required).</param>
        /// <param name="brand">SSL supplier brand (required).</param>
        /// <param name="name">Product name (required).</param>
        /// <param name="validationType">The type of validation (required).</param>
        /// <param name="certificateType">The type of certificate (required).</param>
        /// <param name="warranty">The maximum amount of insurance in US dollars that will be paid to end users when a certificate is issued in error (required).</param>
        /// <param name="issueTime">An indication of the time required for issuing a certificate during business hours (required).</param>
        /// <param name="includedDomains">Number of included domains (multi domain only).</param>
        /// <param name="maxDomains">Maximum number of domains (multi domain only).</param>
        /// <param name="renewalWindow">The amount of days before the certificate can be renewed (required).</param>
        /// <param name="features">Features available.</param>
        /// <param name="requiredFields">Certificate request fields that are required for this product.</param>
        /// <param name="optionalFields">Certificate request fields that can optionally be specified for this product.</param>
        /// <param name="periods">Periods available, in months (required).</param>
        /// <param name="renewFrom">List of product identifiers that can renew to this product.</param>
        public SslProduct(
            string product,
            string brand,
            string name,
            SslValidationType validationType,
            CertificateType certificateType,
            long warranty,
            string issueTime,
            int renewalWindow,
            List<int> periods,
            long? includedDomains = default,
            long? maxDomains = default,
            List<SslProductFeature>? features = default,
            List<SslProductField>? requiredFields = default,
            List<SslProductField>? optionalFields = default,
            List<string>? renewFrom = default)
        {
            // to ensure "product" is required (not null)
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "SslProduct requires product");
            }
            this._Product = product;
            this._flagProduct = true;
            // to ensure "brand" is required (not null)
            if (brand == null)
            {
                throw new ArgumentNullException(nameof(brand), "SslProduct requires brand");
            }
            this._Brand = brand;
            this._flagBrand = true;
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name), "SslProduct requires name");
            }
            this._Name = name;
            this._flagName = true;
            this._ValidationType = validationType;
            this._flagValidationType = true;
            this._CertificateType = certificateType;
            this._flagCertificateType = true;
            this._Warranty = warranty;
            this._flagWarranty = true;
            // to ensure "issueTime" is required (not null)
            if (issueTime == null)
            {
                throw new ArgumentNullException(nameof(issueTime), "SslProduct requires issueTime");
            }
            this._IssueTime = issueTime;
            this._flagIssueTime = true;
            this._RenewalWindow = renewalWindow;
            this._flagRenewalWindow = true;
            // to ensure "periods" is required (not null)
            if (periods == null)
            {
                throw new ArgumentNullException(nameof(periods), "SslProduct requires periods");
            }
            this._Periods = periods;
            this._flagPeriods = true;
            if (includedDomains != null)
            {
                this._IncludedDomains = includedDomains.Value;
                this._flagIncludedDomains = true;
            }
            if (maxDomains != null)
            {
                this._MaxDomains = maxDomains.Value;
                this._flagMaxDomains = true;
            }
            this._Features = features;
            if (this.Features != null)
            {
                this._flagFeatures = true;
            }
            this._RequiredFields = requiredFields;
            if (this.RequiredFields != null)
            {
                this._flagRequiredFields = true;
            }
            this._OptionalFields = optionalFields;
            if (this.OptionalFields != null)
            {
                this._flagOptionalFields = true;
            }
            this._RenewFrom = renewFrom;
            if (this.RenewFrom != null)
            {
                this._flagRenewFrom = true;
            }
        }

        /// <summary>
        /// SSL product identifier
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
        /// SSL supplier brand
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
        /// Product name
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
        /// The maximum amount of insurance in US dollars that will be paid to end users when a certificate is issued in error
        /// </summary>
        [DataMember(Name = "warranty", IsRequired = true, EmitDefaultValue = true)]
        public long Warranty
        {
            get{ return _Warranty;}
            set
            {
                _Warranty = value;
                _flagWarranty = true;
            }
        }
        private long _Warranty;
        private bool _flagWarranty;

        /// <summary>
        /// Whether Warranty is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Warranty was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeWarranty()
        {
            return _flagWarranty;
        }
        /// <summary>
        /// An indication of the time required for issuing a certificate during business hours
        /// </summary>
        [DataMember(Name = "issueTime", IsRequired = true, EmitDefaultValue = true)]
        public string IssueTime
        {
            get{ return _IssueTime;}
            set
            {
                _IssueTime = value;
                _flagIssueTime = true;
            }
        }
        private string _IssueTime;
        private bool _flagIssueTime;

        /// <summary>
        /// Whether IssueTime is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when IssueTime was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeIssueTime()
        {
            return _flagIssueTime;
        }
        /// <summary>
        /// Number of included domains (multi domain only)
        /// </summary>
        [DataMember(Name = "includedDomains", EmitDefaultValue = true)]
        public long? IncludedDomains
        {
            get{ return _IncludedDomains;}
            set
            {
                _IncludedDomains = value;
                _flagIncludedDomains = true;
            }
        }
        private long? _IncludedDomains;
        private bool _flagIncludedDomains;

        /// <summary>
        /// Whether IncludedDomains is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when IncludedDomains was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeIncludedDomains()
        {
            return _flagIncludedDomains;
        }
        /// <summary>
        /// Maximum number of domains (multi domain only)
        /// </summary>
        [DataMember(Name = "maxDomains", EmitDefaultValue = true)]
        public long? MaxDomains
        {
            get{ return _MaxDomains;}
            set
            {
                _MaxDomains = value;
                _flagMaxDomains = true;
            }
        }
        private long? _MaxDomains;
        private bool _flagMaxDomains;

        /// <summary>
        /// Whether MaxDomains is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when MaxDomains was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMaxDomains()
        {
            return _flagMaxDomains;
        }
        /// <summary>
        /// The amount of days before the certificate can be renewed
        /// </summary>
        [DataMember(Name = "renewalWindow", IsRequired = true, EmitDefaultValue = true)]
        public int RenewalWindow
        {
            get{ return _RenewalWindow;}
            set
            {
                _RenewalWindow = value;
                _flagRenewalWindow = true;
            }
        }
        private int _RenewalWindow;
        private bool _flagRenewalWindow;

        /// <summary>
        /// Whether RenewalWindow is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RenewalWindow was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRenewalWindow()
        {
            return _flagRenewalWindow;
        }
        /// <summary>
        /// Features available
        /// </summary>
        [DataMember(Name = "features", EmitDefaultValue = false)]
        public List<SslProductFeature>? Features
        {
            get{ return _Features;}
            set
            {
                _Features = value;
                _flagFeatures = true;
            }
        }
        private List<SslProductFeature>? _Features;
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
        /// Certificate request fields that are required for this product
        /// </summary>
        [DataMember(Name = "requiredFields", EmitDefaultValue = false)]
        public List<SslProductField>? RequiredFields
        {
            get{ return _RequiredFields;}
            set
            {
                _RequiredFields = value;
                _flagRequiredFields = true;
            }
        }
        private List<SslProductField>? _RequiredFields;
        private bool _flagRequiredFields;

        /// <summary>
        /// Whether RequiredFields is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RequiredFields was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRequiredFields()
        {
            return _flagRequiredFields;
        }
        /// <summary>
        /// Certificate request fields that can optionally be specified for this product
        /// </summary>
        [DataMember(Name = "optionalFields", EmitDefaultValue = false)]
        public List<SslProductField>? OptionalFields
        {
            get{ return _OptionalFields;}
            set
            {
                _OptionalFields = value;
                _flagOptionalFields = true;
            }
        }
        private List<SslProductField>? _OptionalFields;
        private bool _flagOptionalFields;

        /// <summary>
        /// Whether OptionalFields is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when OptionalFields was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeOptionalFields()
        {
            return _flagOptionalFields;
        }
        /// <summary>
        /// Periods available, in months
        /// </summary>
        [DataMember(Name = "periods", IsRequired = true, EmitDefaultValue = true)]
        public List<int> Periods
        {
            get{ return _Periods;}
            set
            {
                _Periods = value;
                _flagPeriods = true;
            }
        }
        private List<int> _Periods;
        private bool _flagPeriods;

        /// <summary>
        /// Whether Periods is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Periods was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePeriods()
        {
            return _flagPeriods;
        }
        /// <summary>
        /// List of product identifiers that can renew to this product
        /// </summary>
        [DataMember(Name = "renewFrom", EmitDefaultValue = false)]
        public List<string>? RenewFrom
        {
            get{ return _RenewFrom;}
            set
            {
                _RenewFrom = value;
                _flagRenewFrom = true;
            }
        }
        private List<string>? _RenewFrom;
        private bool _flagRenewFrom;

        /// <summary>
        /// Whether RenewFrom is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RenewFrom was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRenewFrom()
        {
            return _flagRenewFrom;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SslProduct {\n");
            sb.Append("  Product: ").Append(Product).Append("\n");
            sb.Append("  Brand: ").Append(Brand).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  ValidationType: ").Append(ValidationType).Append("\n");
            sb.Append("  CertificateType: ").Append(CertificateType).Append("\n");
            sb.Append("  Warranty: ").Append(Warranty).Append("\n");
            sb.Append("  IssueTime: ").Append(IssueTime).Append("\n");
            sb.Append("  IncludedDomains: ").Append(IncludedDomains).Append("\n");
            sb.Append("  MaxDomains: ").Append(MaxDomains).Append("\n");
            sb.Append("  RenewalWindow: ").Append(RenewalWindow).Append("\n");
            sb.Append("  Features: ").Append(Features).Append("\n");
            sb.Append("  RequiredFields: ").Append(RequiredFields).Append("\n");
            sb.Append("  OptionalFields: ").Append(OptionalFields).Append("\n");
            sb.Append("  Periods: ").Append(Periods).Append("\n");
            sb.Append("  RenewFrom: ").Append(RenewFrom).Append("\n");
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
