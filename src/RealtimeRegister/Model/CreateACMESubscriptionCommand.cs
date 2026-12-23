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
    /// Command to create an ACME subscription.
    /// </summary>
    [DataContract(Name = "CreateACMESubscriptionCommand")]
    public partial class CreateACMESubscriptionCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateACMESubscriptionCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CreateACMESubscriptionCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateACMESubscriptionCommand" /> class.
        /// </summary>
        /// <param name="billables">Acknowledgment of billables for this request.</param>
        /// <param name="domainNames">The domain names to include in the subscription.</param>
        /// <param name="organization">The organization, see requiredFields/optionalFields in the SSL product metadata for supported usage.</param>
        /// <param name="country">The ISO 3166-1 alpha-2 country code, see requiredFields/optionalFields in the SSL product metadata for supported usage.</param>
        /// <param name="state">The state, see requiredFields/optionalFields in the SSL product metadata for supported usage.</param>
        /// <param name="address">The address, see requiredFields/optionalFields in the SSL product metadata for supported usage.</param>
        /// <param name="postalCode">The postal code, see requiredFields/optionalFields in the SSL product metadata for supported usage.</param>
        /// <param name="city">The city, see requiredFields/optionalFields in the SSL product metadata for supported usage.</param>
        /// <param name="approver">The approver of the ACME subscription, see requiredFields/optionalFields in the SSL product metadata for usage.</param>
        /// <param name="autoRenew">Automatically renew the subscription.</param>
        /// <param name="product">The product defines the type of certificate to create (required).</param>
        /// <param name="period">The validity period of the subscription in months (required).</param>
        /// <param name="customer">The customer handle.</param>
        public CreateACMESubscriptionCommand(
            string product,
            int period,
            List<CommandBillable>? billables = default,
            List<string>? domainNames = default,
            string? organization = default,
            string? country = default,
            string? state = default,
            string? address = default,
            string? postalCode = default,
            string? city = default,
            CertificateApprover? approver = default,
            bool? autoRenew = default,
            string? customer = default)
        {
            // to ensure "product" is required (not null)
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "CreateACMESubscriptionCommand requires product");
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
            this._DomainNames = domainNames;
            if (this.DomainNames != null)
            {
                this._flagDomainNames = true;
            }
            this._Organization = organization;
            if (this.Organization != null)
            {
                this._flagOrganization = true;
            }
            this._Country = country;
            if (this.Country != null)
            {
                this._flagCountry = true;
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
            this._Approver = approver;
            if (this.Approver != null)
            {
                this._flagApprover = true;
            }
            if (autoRenew != null)
            {
                this._AutoRenew = autoRenew.Value;
                this._flagAutoRenew = true;
            }
            this._Customer = customer;
            if (this.Customer != null)
            {
                this._flagCustomer = true;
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
        /// The domain names to include in the subscription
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
        /// The organization, see requiredFields/optionalFields in the SSL product metadata for supported usage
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
        /// The ISO 3166-1 alpha-2 country code, see requiredFields/optionalFields in the SSL product metadata for supported usage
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
        /// The state, see requiredFields/optionalFields in the SSL product metadata for supported usage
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
        /// The city, see requiredFields/optionalFields in the SSL product metadata for supported usage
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
        /// Automatically renew the subscription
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
        /// The validity period of the subscription in months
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreateACMESubscriptionCommand {\n");
            sb.Append("  Billables: ").Append(Billables).Append("\n");
            sb.Append("  DomainNames: ").Append(DomainNames).Append("\n");
            sb.Append("  Organization: ").Append(Organization).Append("\n");
            sb.Append("  Country: ").Append(Country).Append("\n");
            sb.Append("  State: ").Append(State).Append("\n");
            sb.Append("  Address: ").Append(Address).Append("\n");
            sb.Append("  PostalCode: ").Append(PostalCode).Append("\n");
            sb.Append("  City: ").Append(City).Append("\n");
            sb.Append("  Approver: ").Append(Approver).Append("\n");
            sb.Append("  AutoRenew: ").Append(AutoRenew).Append("\n");
            sb.Append("  Product: ").Append(Product).Append("\n");
            sb.Append("  Period: ").Append(Period).Append("\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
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
