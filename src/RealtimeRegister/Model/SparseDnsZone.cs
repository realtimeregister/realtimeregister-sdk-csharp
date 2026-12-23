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
    /// <para>A DNS zone</para><para>The shape a <c>fields</c> selection answers with: DnsZone with every property optional. Only the guarantee differs - the properties, their types and their documentation are the same. Ask without <c>fields</c> to get a full DnsZone and its guarantees back.</para>
    /// </summary>
    [DataContract(Name = "SparseDnsZone")]
    public partial class SparseDnsZone : IValidatableObject
    {

        /// <summary>
        /// The DNS service of the zone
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
        /// Initializes a new instance of the <see cref="SparseDnsZone" /> class.
        /// </summary>
        /// <param name="id">The DNS zone ID.</param>
        /// <param name="createdDate">The date the zone was created.</param>
        /// <param name="updatedDate">The date the zone was last updated.</param>
        /// <param name="deletionDate">The date the (previously managed) zone will be removed.</param>
        /// <param name="customer">The customer handle.</param>
        /// <param name="name">Name of the DNS zone.</param>
        /// <param name="service">The DNS service of the zone.</param>
        /// <param name="template">Name of the template the zone is linked to.</param>
        /// <param name="master">IP address of the (hidden) master.</param>
        /// <param name="ns">List of name servers for the DNS zone.</param>
        /// <param name="keyData">DNSSEC key data for the zone.</param>
        /// <param name="dnssec">Whether or not the zone is signed with DNSSEC.</param>
        /// <param name="managed">Whether or not the zone is managed through the domain.</param>
        /// <param name="hostMaster">The email address of the hostmaster, absent on a zone with a master when records have not yet been synced.</param>
        /// <param name="refresh">The time when the slave will try to refresh the zone from the master, in seconds, absent on a zone with a master when records have not yet been synced.</param>
        /// <param name="retry">The time between retries if the slave (secondary) fails to contact the master when refresh has expired, in seconds, absent on a zone with a master when records have not yet been synced.</param>
        /// <param name="expire">Indicates when the zone data is no longer authoritative, in seconds, absent on a zone with a master when records have not yet been synced.</param>
        /// <param name="ttl">The duration that the record may be cached, in seconds, absent on a zone with a master when records have not yet been synced.</param>
        /// <param name="defaultRecords">The default DNS records of the zone, absent on a zone with a master when records have not yet been synced.</param>
        /// <param name="records">The DNS records of the zone.</param>
        public SparseDnsZone(
            long? id = default,
            DateTime? createdDate = default,
            DateTime? updatedDate = default,
            DateTime? deletionDate = default,
            string? customer = default,
            string? name = default,
            DnsService? service = default,
            string? template = default,
            string? master = default,
            List<string>? ns = default,
            List<KeyData>? keyData = default,
            bool? dnssec = default,
            bool? managed = default,
            string? hostMaster = default,
            int? refresh = default,
            int? retry = default,
            int? expire = default,
            int? ttl = default,
            List<DnsRecord>? defaultRecords = default,
            List<DnsRecord>? records = default)
        {
            if (id != null)
            {
                this._Id = id.Value;
                this._flagId = true;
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
            if (deletionDate != null)
            {
                this._DeletionDate = deletionDate.Value;
                this._flagDeletionDate = true;
            }
            this._Customer = customer;
            if (this.Customer != null)
            {
                this._flagCustomer = true;
            }
            this._Name = name;
            if (this.Name != null)
            {
                this._flagName = true;
            }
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
            this._KeyData = keyData;
            if (this.KeyData != null)
            {
                this._flagKeyData = true;
            }
            if (dnssec != null)
            {
                this._Dnssec = dnssec.Value;
                this._flagDnssec = true;
            }
            if (managed != null)
            {
                this._Managed = managed.Value;
                this._flagManaged = true;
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
            this._DefaultRecords = defaultRecords;
            if (this.DefaultRecords != null)
            {
                this._flagDefaultRecords = true;
            }
            this._Records = records;
            if (this.Records != null)
            {
                this._flagRecords = true;
            }
        }

        /// <summary>
        /// The DNS zone ID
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
        /// The date the zone was created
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
        /// The date the zone was last updated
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
        /// The date the (previously managed) zone will be removed
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "deletionDate", EmitDefaultValue = true)]
        public DateTime? DeletionDate
        {
            get{ return _DeletionDate;}
            set
            {
                _DeletionDate = value;
                _flagDeletionDate = true;
            }
        }
        private DateTime? _DeletionDate;
        private bool _flagDeletionDate;

        /// <summary>
        /// Whether DeletionDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DeletionDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDeletionDate()
        {
            return _flagDeletionDate;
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
        /// Name of the DNS zone
        /// </summary>
        [DataMember(Name = "name", EmitDefaultValue = false)]
        public string? Name
        {
            get{ return _Name;}
            set
            {
                _Name = value;
                _flagName = true;
            }
        }
        private string? _Name;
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
        /// Name of the template the zone is linked to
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
        /// DNSSEC key data for the zone
        /// </summary>
        [DataMember(Name = "keyData", EmitDefaultValue = false)]
        public List<KeyData>? KeyData
        {
            get{ return _KeyData;}
            set
            {
                _KeyData = value;
                _flagKeyData = true;
            }
        }
        private List<KeyData>? _KeyData;
        private bool _flagKeyData;

        /// <summary>
        /// Whether KeyData is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when KeyData was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeKeyData()
        {
            return _flagKeyData;
        }
        /// <summary>
        /// Whether or not the zone is signed with DNSSEC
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
        /// Whether or not the zone is managed through the domain
        /// </summary>
        [DataMember(Name = "managed", EmitDefaultValue = true)]
        public bool? Managed
        {
            get{ return _Managed;}
            set
            {
                _Managed = value;
                _flagManaged = true;
            }
        }
        private bool? _Managed;
        private bool _flagManaged;

        /// <summary>
        /// Whether Managed is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Managed was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeManaged()
        {
            return _flagManaged;
        }
        /// <summary>
        /// The email address of the hostmaster, absent on a zone with a master when records have not yet been synced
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
        /// The time when the slave will try to refresh the zone from the master, in seconds, absent on a zone with a master when records have not yet been synced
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
        /// The time between retries if the slave (secondary) fails to contact the master when refresh has expired, in seconds, absent on a zone with a master when records have not yet been synced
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
        /// Indicates when the zone data is no longer authoritative, in seconds, absent on a zone with a master when records have not yet been synced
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
        /// The duration that the record may be cached, in seconds, absent on a zone with a master when records have not yet been synced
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
        /// The default DNS records of the zone, absent on a zone with a master when records have not yet been synced
        /// </summary>
        [DataMember(Name = "defaultRecords", EmitDefaultValue = false)]
        public List<DnsRecord>? DefaultRecords
        {
            get{ return _DefaultRecords;}
            set
            {
                _DefaultRecords = value;
                _flagDefaultRecords = true;
            }
        }
        private List<DnsRecord>? _DefaultRecords;
        private bool _flagDefaultRecords;

        /// <summary>
        /// Whether DefaultRecords is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DefaultRecords was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDefaultRecords()
        {
            return _flagDefaultRecords;
        }
        /// <summary>
        /// The DNS records of the zone
        /// </summary>
        [DataMember(Name = "records", EmitDefaultValue = false)]
        public List<DnsRecord>? Records
        {
            get{ return _Records;}
            set
            {
                _Records = value;
                _flagRecords = true;
            }
        }
        private List<DnsRecord>? _Records;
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
            sb.Append("class SparseDnsZone {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  CreatedDate: ").Append(CreatedDate).Append("\n");
            sb.Append("  UpdatedDate: ").Append(UpdatedDate).Append("\n");
            sb.Append("  DeletionDate: ").Append(DeletionDate).Append("\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Service: ").Append(Service).Append("\n");
            sb.Append("  Template: ").Append(Template).Append("\n");
            sb.Append("  Master: ").Append(Master).Append("\n");
            sb.Append("  Ns: ").Append(Ns).Append("\n");
            sb.Append("  KeyData: ").Append(KeyData).Append("\n");
            sb.Append("  Dnssec: ").Append(Dnssec).Append("\n");
            sb.Append("  Managed: ").Append(Managed).Append("\n");
            sb.Append("  HostMaster: ").Append(HostMaster).Append("\n");
            sb.Append("  Refresh: ").Append(Refresh).Append("\n");
            sb.Append("  Retry: ").Append(Retry).Append("\n");
            sb.Append("  Expire: ").Append(Expire).Append("\n");
            sb.Append("  Ttl: ").Append(Ttl).Append("\n");
            sb.Append("  DefaultRecords: ").Append(DefaultRecords).Append("\n");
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

            yield break;
        }
    }

}
