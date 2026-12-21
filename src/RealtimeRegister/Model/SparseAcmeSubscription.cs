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
    /// <para>An ACME subscription</para><para>The shape a <c>fields</c> selection answers with: AcmeSubscription with every property optional. Only the guarantee differs - the properties, their types and their documentation are the same. Ask without <c>fields</c> to get a full AcmeSubscription and its guarantees back.</para>
    /// </summary>
    [DataContract(Name = "SparseAcmeSubscription")]
    public partial class SparseAcmeSubscription : IValidatableObject
    {

        /// <summary>
        /// The SSL provider of the subscription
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
        /// The status of the subscription
        /// </summary>

        [DataMember(Name = "status", EmitDefaultValue = true)]
        public AcmeSubscriptionStatus? Status
        {
            get{ return _Status;}
            set
            {
                _Status = value;
                _flagStatus = true;
            }
        }
        private AcmeSubscriptionStatus? _Status;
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
        /// Initializes a new instance of the <see cref="SparseAcmeSubscription" /> class.
        /// </summary>
        /// <param name="id">The ID of the subscription.</param>
        /// <param name="provider">The SSL provider of the subscription.</param>
        /// <param name="customer">The customer the subscription belongs to.</param>
        /// <param name="product">The product the subscription was created with.</param>
        /// <param name="organization">The organization or individual name.</param>
        /// <param name="address">The street address.</param>
        /// <param name="city">The city.</param>
        /// <param name="state">The state or province.</param>
        /// <param name="postalCode">The postal or ZIP code.</param>
        /// <param name="country">The ISO 3166-1 alpha-2 country code.</param>
        /// <param name="approver">The approver of the ACME subscription, see requiredFields/optionalFields in the SSL product metadata for usage.</param>
        /// <param name="expiryDate">The date the subscription expires.</param>
        /// <param name="createdDate">The date the subscription was created.</param>
        /// <param name="updatedDate">The date the subscription was last updated.</param>
        /// <param name="period">The validity period of the subscription in months.</param>
        /// <param name="directoryUrl">The ACME directory endpoint.</param>
        /// <param name="autoRenew">Whether the subscription is renewed automatically.</param>
        /// <param name="orgValidUntil">The date the organization validation expires, for OV and EV subscriptions.</param>
        /// <param name="status">The status of the subscription.</param>
        /// <param name="domainNames">The domain names included in the subscription.</param>
        public SparseAcmeSubscription(
            long? id = default,
            SslProvider? provider = default,
            string? customer = default,
            string? product = default,
            string? organization = default,
            string? address = default,
            string? city = default,
            string? state = default,
            string? postalCode = default,
            string? country = default,
            CertificateApprover? approver = default,
            DateTime? expiryDate = default,
            DateTime? createdDate = default,
            DateTime? updatedDate = default,
            int? period = default,
            string? directoryUrl = default,
            bool? autoRenew = default,
            DateTime? orgValidUntil = default,
            AcmeSubscriptionStatus? status = default,
            List<string>? domainNames = default)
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
            this._Customer = customer;
            if (this.Customer != null)
            {
                this._flagCustomer = true;
            }
            this._Product = product;
            if (this.Product != null)
            {
                this._flagProduct = true;
            }
            this._Organization = organization;
            if (this.Organization != null)
            {
                this._flagOrganization = true;
            }
            this._Address = address;
            if (this.Address != null)
            {
                this._flagAddress = true;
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
            this._Approver = approver;
            if (this.Approver != null)
            {
                this._flagApprover = true;
            }
            if (expiryDate != null)
            {
                this._ExpiryDate = expiryDate.Value;
                this._flagExpiryDate = true;
            }
            if (createdDate != null)
            {
                this._CreatedDate = createdDate.Value;
                this._flagCreatedDate = true;
            }
            if (updatedDate != null)
            {
                this._UpdatedDate = updatedDate.Value;
                this._flagUpdatedDate = true;
            }
            if (period != null)
            {
                this._Period = period.Value;
                this._flagPeriod = true;
            }
            this._DirectoryUrl = directoryUrl;
            if (this.DirectoryUrl != null)
            {
                this._flagDirectoryUrl = true;
            }
            if (autoRenew != null)
            {
                this._AutoRenew = autoRenew.Value;
                this._flagAutoRenew = true;
            }
            if (orgValidUntil != null)
            {
                this._OrgValidUntil = orgValidUntil.Value;
                this._flagOrgValidUntil = true;
            }
            if (status != null)
            {
                this._Status = status.Value;
                this._flagStatus = true;
            }
            this._DomainNames = domainNames;
            if (this.DomainNames != null)
            {
                this._flagDomainNames = true;
            }
        }

        /// <summary>
        /// The ID of the subscription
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
        /// The customer the subscription belongs to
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
        /// The product the subscription was created with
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
        /// The organization or individual name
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
        /// The street address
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
        /// The postal or ZIP code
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
        /// The approver of the ACME subscription, see requiredFields/optionalFields in the SSL product metadata for usage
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
        /// The date the subscription expires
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
        /// The date the subscription was created
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "createdDate", EmitDefaultValue = true)]
        public DateTime? CreatedDate
        {
            get{ return _CreatedDate;}
            set
            {
                _CreatedDate = value;
                _flagCreatedDate = true;
            }
        }
        private DateTime? _CreatedDate;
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
        /// The date the subscription was last updated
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
        /// The validity period of the subscription in months
        /// </summary>
        [DataMember(Name = "period", EmitDefaultValue = true)]
        public int? Period
        {
            get{ return _Period;}
            set
            {
                _Period = value;
                _flagPeriod = true;
            }
        }
        private int? _Period;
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
        /// The ACME directory endpoint
        /// </summary>
        [DataMember(Name = "directoryUrl", EmitDefaultValue = false)]
        public string? DirectoryUrl
        {
            get{ return _DirectoryUrl;}
            set
            {
                _DirectoryUrl = value;
                _flagDirectoryUrl = true;
            }
        }
        private string? _DirectoryUrl;
        private bool _flagDirectoryUrl;

        /// <summary>
        /// Whether DirectoryUrl is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DirectoryUrl was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDirectoryUrl()
        {
            return _flagDirectoryUrl;
        }
        /// <summary>
        /// Whether the subscription is renewed automatically
        /// </summary>
        [DataMember(Name = "autoRenew", EmitDefaultValue = true)]
        public bool? AutoRenew
        {
            get{ return _AutoRenew;}
            set
            {
                _AutoRenew = value;
                _flagAutoRenew = true;
            }
        }
        private bool? _AutoRenew;
        private bool _flagAutoRenew;

        /// <summary>
        /// Whether AutoRenew is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AutoRenew was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoRenew()
        {
            return _flagAutoRenew;
        }
        /// <summary>
        /// The date the organization validation expires, for OV and EV subscriptions
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "orgValidUntil", EmitDefaultValue = true)]
        public DateTime? OrgValidUntil
        {
            get{ return _OrgValidUntil;}
            set
            {
                _OrgValidUntil = value;
                _flagOrgValidUntil = true;
            }
        }
        private DateTime? _OrgValidUntil;
        private bool _flagOrgValidUntil;

        /// <summary>
        /// Whether OrgValidUntil is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when OrgValidUntil was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeOrgValidUntil()
        {
            return _flagOrgValidUntil;
        }
        /// <summary>
        /// The domain names included in the subscription
        /// </summary>
        [DataMember(Name = "domainNames", EmitDefaultValue = false)]
        public List<string>? DomainNames
        {
            get{ return _DomainNames;}
            set
            {
                _DomainNames = value;
                _flagDomainNames = true;
            }
        }
        private List<string>? _DomainNames;
        private bool _flagDomainNames;

        /// <summary>
        /// Whether DomainNames is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DomainNames was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDomainNames()
        {
            return _flagDomainNames;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SparseAcmeSubscription {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Provider: ").Append(Provider).Append("\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  Product: ").Append(Product).Append("\n");
            sb.Append("  Organization: ").Append(Organization).Append("\n");
            sb.Append("  Address: ").Append(Address).Append("\n");
            sb.Append("  City: ").Append(City).Append("\n");
            sb.Append("  State: ").Append(State).Append("\n");
            sb.Append("  PostalCode: ").Append(PostalCode).Append("\n");
            sb.Append("  Country: ").Append(Country).Append("\n");
            sb.Append("  Approver: ").Append(Approver).Append("\n");
            sb.Append("  ExpiryDate: ").Append(ExpiryDate).Append("\n");
            sb.Append("  CreatedDate: ").Append(CreatedDate).Append("\n");
            sb.Append("  UpdatedDate: ").Append(UpdatedDate).Append("\n");
            sb.Append("  Period: ").Append(Period).Append("\n");
            sb.Append("  DirectoryUrl: ").Append(DirectoryUrl).Append("\n");
            sb.Append("  AutoRenew: ").Append(AutoRenew).Append("\n");
            sb.Append("  OrgValidUntil: ").Append(OrgValidUntil).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  DomainNames: ").Append(DomainNames).Append("\n");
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
