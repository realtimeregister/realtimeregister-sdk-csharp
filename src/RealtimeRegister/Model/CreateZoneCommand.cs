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
    /// Command to create a DNS zone.
    /// </summary>
    [DataContract(Name = "CreateZoneCommand")]
    public partial class CreateZoneCommand : IValidatableObject
    {

        /// <summary>
        /// The DNS service to provision, defaults to BASIC
        /// </summary>

        [DataMember(Name = "service", EmitDefaultValue = true)]
        public DnsService? Service
        {
            get{ return _Service;}
            set
            {
                _Service = value;
                _flagService = true;
            }
        }
        private DnsService? _Service;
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
        /// Initializes a new instance of the <see cref="CreateZoneCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CreateZoneCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateZoneCommand" /> class.
        /// </summary>
        /// <param name="name">Name of the DNS zone (required).</param>
        /// <param name="service">The DNS service to provision, defaults to BASIC.</param>
        /// <param name="template">Name of the template to use.</param>
        /// <param name="link">Unless false, the zone is linked to the template.</param>
        /// <param name="master">IP address of the (hidden) master.</param>
        /// <param name="ns">List of name servers for the DNS zone.</param>
        /// <param name="hostMaster">The email address of the hostmaster.</param>
        /// <param name="refresh">The time when the slave will try to refresh the zone from the master, in seconds.</param>
        /// <param name="retry">The time between retries if the slave (secondary) fails to contact the master when refresh has expired, in seconds.</param>
        /// <param name="expire">Indicates when the zone data is no longer authoritative, in seconds.</param>
        /// <param name="ttl">The duration that the record may be cached, in seconds.</param>
        /// <param name="dnssec">Provision zone with DNSSEC.</param>
        /// <param name="records">The DNS records of the zone.</param>
        public CreateZoneCommand(
            string name,
            DnsService? service = default,
            string? template = default,
            bool? link = default,
            string? master = default,
            List<string>? ns = default,
            string? hostMaster = default,
            int? refresh = default,
            int? retry = default,
            int? expire = default,
            int? ttl = default,
            bool? dnssec = default,
            List<DnsRecordCommand>? records = default)
        {
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name), "CreateZoneCommand requires name");
            }
            this._Name = name;
            this._flagName = true;
            if (service != null)
            {
                this._Service = service.Value;
                this._flagService = true;
            }
            this._Template = template;
            if (this.Template != null)
            {
                this._flagTemplate = true;
            }
            if (link != null)
            {
                this._Link = link.Value;
                this._flagLink = true;
            }
            this._Master = master;
            if (this.Master != null)
            {
                this._flagMaster = true;
            }
            this._Ns = ns;
            if (this.Ns != null)
            {
                this._flagNs = true;
            }
            this._HostMaster = hostMaster;
            if (this.HostMaster != null)
            {
                this._flagHostMaster = true;
            }
            if (refresh != null)
            {
                this._Refresh = refresh.Value;
                this._flagRefresh = true;
            }
            if (retry != null)
            {
                this._Retry = retry.Value;
                this._flagRetry = true;
            }
            if (expire != null)
            {
                this._Expire = expire.Value;
                this._flagExpire = true;
            }
            if (ttl != null)
            {
                this._Ttl = ttl.Value;
                this._flagTtl = true;
            }
            if (dnssec != null)
            {
                this._Dnssec = dnssec.Value;
                this._flagDnssec = true;
            }
            this._Records = records;
            if (this.Records != null)
            {
                this._flagRecords = true;
            }
        }

        /// <summary>
        /// Name of the DNS zone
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
        /// Name of the template to use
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
        /// Unless false, the zone is linked to the template
        /// </summary>
        [DataMember(Name = "link", EmitDefaultValue = true)]
        public bool? Link
        {
            get{ return _Link;}
            set
            {
                _Link = value;
                _flagLink = true;
            }
        }
        private bool? _Link;
        private bool _flagLink;

        /// <summary>
        /// Whether Link is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Link was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLink()
        {
            return _flagLink;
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
        /// List of name servers for the DNS zone
        /// </summary>
        [DataMember(Name = "ns", EmitDefaultValue = false)]
        public List<string>? Ns
        {
            get{ return _Ns;}
            set
            {
                _Ns = value;
                _flagNs = true;
            }
        }
        private List<string>? _Ns;
        private bool _flagNs;

        /// <summary>
        /// Whether Ns is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Ns was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeNs()
        {
            return _flagNs;
        }
        /// <summary>
        /// The email address of the hostmaster
        /// </summary>
        [DataMember(Name = "hostMaster", EmitDefaultValue = false)]
        public string? HostMaster
        {
            get{ return _HostMaster;}
            set
            {
                _HostMaster = value;
                _flagHostMaster = true;
            }
        }
        private string? _HostMaster;
        private bool _flagHostMaster;

        /// <summary>
        /// Whether HostMaster is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when HostMaster was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeHostMaster()
        {
            return _flagHostMaster;
        }
        /// <summary>
        /// The time when the slave will try to refresh the zone from the master, in seconds
        /// </summary>
        [DataMember(Name = "refresh", EmitDefaultValue = true)]
        public int? Refresh
        {
            get{ return _Refresh;}
            set
            {
                _Refresh = value;
                _flagRefresh = true;
            }
        }
        private int? _Refresh;
        private bool _flagRefresh;

        /// <summary>
        /// Whether Refresh is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Refresh was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRefresh()
        {
            return _flagRefresh;
        }
        /// <summary>
        /// The time between retries if the slave (secondary) fails to contact the master when refresh has expired, in seconds
        /// </summary>
        [DataMember(Name = "retry", EmitDefaultValue = true)]
        public int? Retry
        {
            get{ return _Retry;}
            set
            {
                _Retry = value;
                _flagRetry = true;
            }
        }
        private int? _Retry;
        private bool _flagRetry;

        /// <summary>
        /// Whether Retry is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Retry was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRetry()
        {
            return _flagRetry;
        }
        /// <summary>
        /// Indicates when the zone data is no longer authoritative, in seconds
        /// </summary>
        [DataMember(Name = "expire", EmitDefaultValue = true)]
        public int? Expire
        {
            get{ return _Expire;}
            set
            {
                _Expire = value;
                _flagExpire = true;
            }
        }
        private int? _Expire;
        private bool _flagExpire;

        /// <summary>
        /// Whether Expire is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Expire was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeExpire()
        {
            return _flagExpire;
        }
        /// <summary>
        /// The duration that the record may be cached, in seconds
        /// </summary>
        [DataMember(Name = "ttl", EmitDefaultValue = true)]
        public int? Ttl
        {
            get{ return _Ttl;}
            set
            {
                _Ttl = value;
                _flagTtl = true;
            }
        }
        private int? _Ttl;
        private bool _flagTtl;

        /// <summary>
        /// Whether Ttl is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Ttl was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTtl()
        {
            return _flagTtl;
        }
        /// <summary>
        /// Provision zone with DNSSEC
        /// </summary>
        [DataMember(Name = "dnssec", EmitDefaultValue = true)]
        public bool? Dnssec
        {
            get{ return _Dnssec;}
            set
            {
                _Dnssec = value;
                _flagDnssec = true;
            }
        }
        private bool? _Dnssec;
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
        /// The DNS records of the zone
        /// </summary>
        [DataMember(Name = "records", EmitDefaultValue = false)]
        public List<DnsRecordCommand>? Records
        {
            get{ return _Records;}
            set
            {
                _Records = value;
                _flagRecords = true;
            }
        }
        private List<DnsRecordCommand>? _Records;
        private bool _flagRecords;

        /// <summary>
        /// Whether Records is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Records was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRecords()
        {
            return _flagRecords;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreateZoneCommand {\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Service: ").Append(Service).Append("\n");
            sb.Append("  Template: ").Append(Template).Append("\n");
            sb.Append("  Link: ").Append(Link).Append("\n");
            sb.Append("  Master: ").Append(Master).Append("\n");
            sb.Append("  Ns: ").Append(Ns).Append("\n");
            sb.Append("  HostMaster: ").Append(HostMaster).Append("\n");
            sb.Append("  Refresh: ").Append(Refresh).Append("\n");
            sb.Append("  Retry: ").Append(Retry).Append("\n");
            sb.Append("  Expire: ").Append(Expire).Append("\n");
            sb.Append("  Ttl: ").Append(Ttl).Append("\n");
            sb.Append("  Dnssec: ").Append(Dnssec).Append("\n");
            sb.Append("  Records: ").Append(Records).Append("\n");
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
            // Name (string) maxLength
            if (this.Name != null && this.Name.Length > 255)
            {
                yield return new ValidationResult("Invalid value for Name, length must be less than 255.", new [] { "Name" });
            }

            // Name (string) minLength
            if (this.Name != null && this.Name.Length < 3)
            {
                yield return new ValidationResult("Invalid value for Name, length must be greater than 3.", new [] { "Name" });
            }

            // Template (string) maxLength
            if (this.Template != null && this.Template.Length > 40)
            {
                yield return new ValidationResult("Invalid value for Template, length must be less than 40.", new [] { "Template" });
            }

            // Template (string) minLength
            if (this.Template != null && this.Template.Length < 3)
            {
                yield return new ValidationResult("Invalid value for Template, length must be greater than 3.", new [] { "Template" });
            }

            // Retry (int) minimum
            if (this.Retry < (int)1)
            {
                yield return new ValidationResult("Invalid value for Retry, must be a value greater than or equal to 1.", new [] { "Retry" });
            }

            // Expire (int) maximum
            if (this.Expire > (int)4838400)
            {
                yield return new ValidationResult("Invalid value for Expire, must be a value less than or equal to 4838400.", new [] { "Expire" });
            }

            // Expire (int) minimum
            if (this.Expire < (int)86400)
            {
                yield return new ValidationResult("Invalid value for Expire, must be a value greater than or equal to 86400.", new [] { "Expire" });
            }

            // Ttl (int) maximum
            if (this.Ttl > (int)2419200)
            {
                yield return new ValidationResult("Invalid value for Ttl, must be a value less than or equal to 2419200.", new [] { "Ttl" });
            }

            // Ttl (int) minimum
            if (this.Ttl < (int)60)
            {
                yield return new ValidationResult("Invalid value for Ttl, must be a value greater than or equal to 60.", new [] { "Ttl" });
            }

            yield break;
        }
    }

}
