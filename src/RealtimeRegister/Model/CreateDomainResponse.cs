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
    /// Response returned when creating a domain.
    /// </summary>
    [DataContract(Name = "CreateDomainResponse")]
    public partial class CreateDomainResponse : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDomainResponse" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CreateDomainResponse() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDomainResponse" /> class.
        /// </summary>
        /// <param name="domainName">The domain name (required).</param>
        /// <param name="expiryDate">The expiry date of the domain name.</param>
        /// <param name="status">The domain status.</param>
        public CreateDomainResponse(
            string domainName,
            DateTime? expiryDate = default,
            List<DomainStatus>? status = default)
        {
            // to ensure "domainName" is required (not null)
            if (domainName == null)
            {
                throw new ArgumentNullException(nameof(domainName), "CreateDomainResponse requires domainName");
            }
            this._DomainName = domainName;
            this._flagDomainName = true;
            if (expiryDate != null)
            {
                this._ExpiryDate = expiryDate.Value;
                this._flagExpiryDate = true;
            }
            this._Status = status;
            if (this.Status != null)
            {
                this._flagStatus = true;
            }
        }

        /// <summary>
        /// The domain name
        /// </summary>
        [DataMember(Name = "domainName", IsRequired = true, EmitDefaultValue = true)]
        public string DomainName
        {
            get{ return _DomainName;}
            set
            {
                _DomainName = value;
                _flagDomainName = true;
            }
        }
        private string _DomainName;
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
        /// The expiry date of the domain name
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
        /// The domain status
        /// </summary>
        [DataMember(Name = "status", EmitDefaultValue = false)]
        public List<DomainStatus>? Status
        {
            get{ return _Status;}
            set
            {
                _Status = value;
                _flagStatus = true;
            }
        }
        private List<DomainStatus>? _Status;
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreateDomainResponse {\n");
            sb.Append("  DomainName: ").Append(DomainName).Append("\n");
            sb.Append("  ExpiryDate: ").Append(ExpiryDate).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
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
