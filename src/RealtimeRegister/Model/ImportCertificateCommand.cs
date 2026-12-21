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
    /// Command to import an existing certificate.
    /// </summary>
    [DataContract(Name = "ImportCertificateCommand")]
    public partial class ImportCertificateCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImportCertificateCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ImportCertificateCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ImportCertificateCommand" /> class.
        /// </summary>
        /// <param name="customer">The customer handle.</param>
        /// <param name="certificate">The certificate to import, PEM encoded (required).</param>
        /// <param name="csr">The Certificate Signing Request the certificate was issued for.</param>
        /// <param name="coc">Chamber Of Commerce identifier.</param>
        /// <param name="domainName">The common name of the certificate. When omitted, the common name is taken from the certificate, or else from the subject alternative name with the fewest labels.</param>
        public ImportCertificateCommand(
            string certificate,
            string? customer = default,
            string? csr = default,
            string? coc = default,
            string? domainName = default)
        {
            // to ensure "certificate" is required (not null)
            if (certificate == null)
            {
                throw new ArgumentNullException(nameof(certificate), "ImportCertificateCommand requires certificate");
            }
            this._Certificate = certificate;
            this._flagCertificate = true;
            this._Customer = customer;
            if (this.Customer != null)
            {
                this._flagCustomer = true;
            }
            this._Csr = csr;
            if (this.Csr != null)
            {
                this._flagCsr = true;
            }
            this._Coc = coc;
            if (this.Coc != null)
            {
                this._flagCoc = true;
            }
            this._DomainName = domainName;
            if (this.DomainName != null)
            {
                this._flagDomainName = true;
            }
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
        /// The certificate to import, PEM encoded
        /// </summary>
        [DataMember(Name = "certificate", IsRequired = true, EmitDefaultValue = true)]
        public string Certificate
        {
            get{ return _Certificate;}
            set
            {
                _Certificate = value;
                _flagCertificate = true;
            }
        }
        private string _Certificate;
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
        /// The common name of the certificate. When omitted, the common name is taken from the certificate, or else from the subject alternative name with the fewest labels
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ImportCertificateCommand {\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  Certificate: ").Append(Certificate).Append("\n");
            sb.Append("  Csr: ").Append(Csr).Append("\n");
            sb.Append("  Coc: ").Append(Coc).Append("\n");
            sb.Append("  DomainName: ").Append(DomainName).Append("\n");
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

            yield break;
        }
    }

}
