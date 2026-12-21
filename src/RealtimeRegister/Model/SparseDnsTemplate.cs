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
    /// <para>A DNS template</para><para>The shape a <c>fields</c> selection answers with: DnsTemplate with every property optional. Only the guarantee differs - the properties, their types and their documentation are the same. Ask without <c>fields</c> to get a full DnsTemplate and its guarantees back.</para>
    /// </summary>
    [DataContract(Name = "SparseDnsTemplate")]
    public partial class SparseDnsTemplate : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SparseDnsTemplate" /> class.
        /// </summary>
        /// <param name="createdDate">The date the template was created.</param>
        /// <param name="updatedDate">The date the template was last updated.</param>
        /// <param name="name">Name of the template.</param>
        /// <param name="customer">The customer handle.</param>
        /// <param name="hostMaster">The email address of the hostmaster.</param>
        /// <param name="refresh">The time when the slave will try to refresh the zone from the master, in seconds.</param>
        /// <param name="retry">The time between retries if the slave (secondary) fails to contact the master when refresh has expired, in seconds.</param>
        /// <param name="expire">Indicates when the zone data is no longer authoritative, in seconds.</param>
        /// <param name="ttl">The duration that the record may be cached, in seconds.</param>
        /// <param name="defaultRecords">Default DNS records.</param>
        /// <param name="records">DNS records.</param>
        public SparseDnsTemplate(
            DateTime? createdDate = default,
            DateTime? updatedDate = default,
            string? name = default,
            string? customer = default,
            string? hostMaster = default,
            int? refresh = default,
            int? retry = default,
            int? expire = default,
            int? ttl = default,
            List<DnsRecord>? defaultRecords = default,
            List<DnsRecord>? records = default)
        {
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
            this._Name = name;
            if (this.Name != null)
            {
                this._flagName = true;
            }
            this._Customer = customer;
            if (this.Customer != null)
            {
                this._flagCustomer = true;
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
        /// The date the template was created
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
        /// Default DNS records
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
            sb.Append("class SparseDnsTemplate {\n");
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
