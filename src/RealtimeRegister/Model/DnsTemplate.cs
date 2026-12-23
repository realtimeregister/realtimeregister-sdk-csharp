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
    /// A DNS template
    /// </summary>
    [DataContract(Name = "DnsTemplate")]
    public partial class DnsTemplate : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DnsTemplate" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected DnsTemplate() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="DnsTemplate" /> class.
        /// </summary>
        /// <param name="createdDate">The date the template was created (required).</param>
        /// <param name="updatedDate">The date the template was last updated.</param>
        /// <param name="name">Name of the template (required).</param>
        /// <param name="customer">The customer handle (required).</param>
        /// <param name="hostMaster">The email address of the hostmaster (required).</param>
        /// <param name="refresh">The time when the slave will try to refresh the zone from the master, in seconds (required).</param>
        /// <param name="retry">The time between retries if the slave (secondary) fails to contact the master when refresh has expired, in seconds (required).</param>
        /// <param name="expire">Indicates when the zone data is no longer authoritative, in seconds (required).</param>
        /// <param name="ttl">The duration that the record may be cached, in seconds (required).</param>
        /// <param name="defaultRecords">Default DNS records (required).</param>
        /// <param name="records">DNS records.</param>
        public DnsTemplate(
            DateTime createdDate,
            string name,
            string customer,
            string hostMaster,
            int refresh,
            int retry,
            int expire,
            int ttl,
            List<DnsRecord> defaultRecords,
            DateTime? updatedDate = default,
            List<DnsRecord>? records = default)
        {
            this._CreatedDate = createdDate;
            this._flagCreatedDate = true;
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name), "DnsTemplate requires name");
            }
            this._Name = name;
            this._flagName = true;
            // to ensure "customer" is required (not null)
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer), "DnsTemplate requires customer");
            }
            this._Customer = customer;
            this._flagCustomer = true;
            // to ensure "hostMaster" is required (not null)
            if (hostMaster == null)
            {
                throw new ArgumentNullException(nameof(hostMaster), "DnsTemplate requires hostMaster");
            }
            this._HostMaster = hostMaster;
            this._flagHostMaster = true;
            this._Refresh = refresh;
            this._flagRefresh = true;
            this._Retry = retry;
            this._flagRetry = true;
            this._Expire = expire;
            this._flagExpire = true;
            this._Ttl = ttl;
            this._flagTtl = true;
            // to ensure "defaultRecords" is required (not null)
            if (defaultRecords == null)
            {
                throw new ArgumentNullException(nameof(defaultRecords), "DnsTemplate requires defaultRecords");
            }
            this._DefaultRecords = defaultRecords;
            this._flagDefaultRecords = true;
            if (updatedDate != null)
            {
                this._UpdatedDate = updatedDate.Value;
                this._flagUpdatedDate = true;
            }
            this._Records = records;
            if (this.Records != null)
            {
                this._flagRecords = true;
            }
        }

        /// <summary>
        /// The date the template was created
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "createdDate", IsRequired = true, EmitDefaultValue = true)]
        public DateTime CreatedDate
        {
            get{ return _CreatedDate;}
            set
            {
                _CreatedDate = value;
                _flagCreatedDate = true;
            }
        }
        private DateTime _CreatedDate;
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
        /// The date the template was last updated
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
        /// Name of the template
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
        /// The customer handle
        /// </summary>
        [DataMember(Name = "customer", IsRequired = true, EmitDefaultValue = true)]
        public string Customer
        {
            get{ return _Customer;}
            set
            {
                _Customer = value;
                _flagCustomer = true;
            }
        }
        private string _Customer;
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
        /// The email address of the hostmaster
        /// </summary>
        [DataMember(Name = "hostMaster", IsRequired = true, EmitDefaultValue = true)]
        public string HostMaster
        {
            get{ return _HostMaster;}
            set
            {
                _HostMaster = value;
                _flagHostMaster = true;
            }
        }
        private string _HostMaster;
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
        [DataMember(Name = "refresh", IsRequired = true, EmitDefaultValue = true)]
        public int Refresh
        {
            get{ return _Refresh;}
            set
            {
                _Refresh = value;
                _flagRefresh = true;
            }
        }
        private int _Refresh;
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
        [DataMember(Name = "retry", IsRequired = true, EmitDefaultValue = true)]
        public int Retry
        {
            get{ return _Retry;}
            set
            {
                _Retry = value;
                _flagRetry = true;
            }
        }
        private int _Retry;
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
        [DataMember(Name = "expire", IsRequired = true, EmitDefaultValue = true)]
        public int Expire
        {
            get{ return _Expire;}
            set
            {
                _Expire = value;
                _flagExpire = true;
            }
        }
        private int _Expire;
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
        [DataMember(Name = "ttl", IsRequired = true, EmitDefaultValue = true)]
        public int Ttl
        {
            get{ return _Ttl;}
            set
            {
                _Ttl = value;
                _flagTtl = true;
            }
        }
        private int _Ttl;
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
        /// Default DNS records
        /// </summary>
        [DataMember(Name = "defaultRecords", IsRequired = true, EmitDefaultValue = true)]
        public List<DnsRecord> DefaultRecords
        {
            get{ return _DefaultRecords;}
            set
            {
                _DefaultRecords = value;
                _flagDefaultRecords = true;
            }
        }
        private List<DnsRecord> _DefaultRecords;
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
        /// DNS records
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
            sb.Append("class DnsTemplate {\n");
            sb.Append("  CreatedDate: ").Append(CreatedDate).Append("\n");
            sb.Append("  UpdatedDate: ").Append(UpdatedDate).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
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

            yield break;
        }
    }

}
