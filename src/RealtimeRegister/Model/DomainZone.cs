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
    /// DNS zone associated with the domain
    /// </summary>
    [DataContract(Name = "DomainZone")]
    public partial class DomainZone : IValidatableObject
    {

        /// <summary>
        /// Service associated with the DNS zone
        /// </summary>

        [DataMember(Name = "service", IsRequired = true, EmitDefaultValue = true)]
        public DnsService Service
        {
            get{ return _Service;}
            set
            {
                _Service = value;
                _flagService = true;
            }
        }
        private DnsService _Service;
        private bool _flagService;

        /// <summary>
        /// Whether Service is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Service was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeService()
        {
            return _flagService;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="DomainZone" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected DomainZone() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="DomainZone" /> class.
        /// </summary>
        /// <param name="id">ID of the DNS zone (required).</param>
        /// <param name="service">Service associated with the DNS zone (required).</param>
        /// <param name="dnssec">DNSSEC status of the DNS zone (required).</param>
        /// <param name="template">Name of the template.</param>
        /// <param name="master">IP address of the (hidden) master.</param>
        public DomainZone(
            long id,
            DnsService service,
            bool dnssec,
            string? template = default,
            string? master = default)
        {
            this._Id = id;
            this._flagId = true;
            this._Service = service;
            this._flagService = true;
            this._Dnssec = dnssec;
            this._flagDnssec = true;
            this._Template = template;
            if (this.Template != null)
            {
                this._flagTemplate = true;
            }
            this._Master = master;
            if (this.Master != null)
            {
                this._flagMaster = true;
            }
        }

        /// <summary>
        /// ID of the DNS zone
        /// </summary>
        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        public long Id
        {
            get{ return _Id;}
            set
            {
                _Id = value;
                _flagId = true;
            }
        }
        private long _Id;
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
        /// DNSSEC status of the DNS zone
        /// </summary>
        [DataMember(Name = "dnssec", IsRequired = true, EmitDefaultValue = true)]
        public bool Dnssec
        {
            get{ return _Dnssec;}
            set
            {
                _Dnssec = value;
                _flagDnssec = true;
            }
        }
        private bool _Dnssec;
        private bool _flagDnssec;

        /// <summary>
        /// Whether Dnssec is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Dnssec was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDnssec()
        {
            return _flagDnssec;
        }
        /// <summary>
        /// Name of the template
        /// </summary>
        [DataMember(Name = "template", EmitDefaultValue = false)]
        public string? Template
        {
            get{ return _Template;}
            set
            {
                _Template = value;
                _flagTemplate = true;
            }
        }
        private string? _Template;
        private bool _flagTemplate;

        /// <summary>
        /// Whether Template is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Template was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTemplate()
        {
            return _flagTemplate;
        }
        /// <summary>
        /// IP address of the (hidden) master
        /// </summary>
        [DataMember(Name = "master", EmitDefaultValue = false)]
        public string? Master
        {
            get{ return _Master;}
            set
            {
                _Master = value;
                _flagMaster = true;
            }
        }
        private string? _Master;
        private bool _flagMaster;

        /// <summary>
        /// Whether Master is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Master was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMaster()
        {
            return _flagMaster;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class DomainZone {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Service: ").Append(Service).Append("\n");
            sb.Append("  Dnssec: ").Append(Dnssec).Append("\n");
            sb.Append("  Template: ").Append(Template).Append("\n");
            sb.Append("  Master: ").Append(Master).Append("\n");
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
