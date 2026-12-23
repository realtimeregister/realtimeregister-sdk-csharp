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
    /// A host as known at the registry
    /// </summary>
    [DataContract(Name = "HostInfo")]
    public partial class HostInfo : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HostInfo" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected HostInfo() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="HostInfo" /> class.
        /// </summary>
        /// <param name="hostName">The host name (required).</param>
        /// <param name="addresses">The IP addresses of the host.</param>
        /// <param name="createdDate">The date the host was created, when the registry returns it.</param>
        /// <param name="updatedDate">The date the host was last updated.</param>
        /// <param name="status">The status of the host.</param>
        /// <param name="superordinateDomain">The superordinate domain of the host.</param>
        public HostInfo(
            string hostName,
            List<HostAddressInfo>? addresses = default,
            DateTime? createdDate = default,
            DateTime? updatedDate = default,
            List<HostStatus>? status = default,
            string? superordinateDomain = default)
        {
            // to ensure "hostName" is required (not null)
            if (hostName == null)
            {
                throw new ArgumentNullException(nameof(hostName), "HostInfo requires hostName");
            }
            this._HostName = hostName;
            this._flagHostName = true;
            this._Addresses = addresses;
            if (this.Addresses != null)
            {
                this._flagAddresses = true;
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
            this._Status = status;
            if (this.Status != null)
            {
                this._flagStatus = true;
            }
            this._SuperordinateDomain = superordinateDomain;
            if (this.SuperordinateDomain != null)
            {
                this._flagSuperordinateDomain = true;
            }
        }

        /// <summary>
        /// The host name
        /// </summary>
        [DataMember(Name = "hostName", IsRequired = true, EmitDefaultValue = true)]
        public string HostName
        {
            get{ return _HostName;}
            set
            {
                _HostName = value;
                _flagHostName = true;
            }
        }
        private string _HostName;
        private bool _flagHostName;

        /// <summary>
        /// Whether HostName is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when HostName was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeHostName()
        {
            return _flagHostName;
        }
        /// <summary>
        /// The IP addresses of the host
        /// </summary>
        [DataMember(Name = "addresses", EmitDefaultValue = false)]
        public List<HostAddressInfo>? Addresses
        {
            get{ return _Addresses;}
            set
            {
                _Addresses = value;
                _flagAddresses = true;
            }
        }
        private List<HostAddressInfo>? _Addresses;
        private bool _flagAddresses;

        /// <summary>
        /// Whether Addresses is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Addresses was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAddresses()
        {
            return _flagAddresses;
        }
        /// <summary>
        /// The date the host was created, when the registry returns it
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
        /// The date the host was last updated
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
        /// The status of the host
        /// </summary>
        [DataMember(Name = "status", EmitDefaultValue = false)]
        public List<HostStatus>? Status
        {
            get{ return _Status;}
            set
            {
                _Status = value;
                _flagStatus = true;
            }
        }
        private List<HostStatus>? _Status;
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
        /// The superordinate domain of the host
        /// </summary>
        [DataMember(Name = "superordinateDomain", EmitDefaultValue = false)]
        public string? SuperordinateDomain
        {
            get{ return _SuperordinateDomain;}
            set
            {
                _SuperordinateDomain = value;
                _flagSuperordinateDomain = true;
            }
        }
        private string? _SuperordinateDomain;
        private bool _flagSuperordinateDomain;

        /// <summary>
        /// Whether SuperordinateDomain is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when SuperordinateDomain was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeSuperordinateDomain()
        {
            return _flagSuperordinateDomain;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class HostInfo {\n");
            sb.Append("  HostName: ").Append(HostName).Append("\n");
            sb.Append("  Addresses: ").Append(Addresses).Append("\n");
            sb.Append("  CreatedDate: ").Append(CreatedDate).Append("\n");
            sb.Append("  UpdatedDate: ").Append(UpdatedDate).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  SuperordinateDomain: ").Append(SuperordinateDomain).Append("\n");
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
