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
    /// Command to create a DNS template.
    /// </summary>
    [DataContract(Name = "CreateTemplateCommand")]
    public partial class CreateTemplateCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTemplateCommand" /> class.
        /// </summary>
        /// <param name="hostMaster">The email address of the hostmaster (default to &quot;hostmaster@##DOMAIN##&quot;).</param>
        /// <param name="refresh">The time when the slave will try to refresh the zone from the master, in seconds (default to 3600).</param>
        /// <param name="retry">The time between retries if the slave (secondary) fails to contact the master when refresh has expired, in seconds (default to 3600).</param>
        /// <param name="expire">Indicates when the zone data is no longer authoritative, in seconds (default to 1209600).</param>
        /// <param name="ttl">The duration that the record may be cached, in seconds (default to 3600).</param>
        /// <param name="records">DNS records.</param>
        public CreateTemplateCommand(
            string? hostMaster = default,
            int? refresh = default,
            int? retry = default,
            int? expire = default,
            int? ttl = default,
            List<DnsRecordCommand>? records = default)
        {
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
            this._Records = records;
            if (this.Records != null)
            {
                this._flagRecords = true;
            }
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
        /// DNS records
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
            sb.Append("class CreateTemplateCommand {\n");
            sb.Append("  HostMaster: ").Append(HostMaster).Append("\n");
            sb.Append("  Refresh: ").Append(Refresh).Append("\n");
            sb.Append("  Retry: ").Append(Retry).Append("\n");
            sb.Append("  Expire: ").Append(Expire).Append("\n");
            sb.Append("  Ttl: ").Append(Ttl).Append("\n");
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
