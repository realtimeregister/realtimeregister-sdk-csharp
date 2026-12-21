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
    /// <para>A host (name server).</para><para>The shape a <c>fields</c> selection answers with: Host with every property optional. Only the guarantee differs - the properties, their types and their documentation are the same. Ask without <c>fields</c> to get a full Host and its guarantees back.</para>
    /// </summary>
    [DataContract(Name = "SparseHost")]
    public partial class SparseHost : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SparseHost" /> class.
        /// </summary>
        /// <param name="hostName">The host name.</param>
        /// <param name="createdDate">The date the host was created.</param>
        /// <param name="updatedDate">The date the host was last updated.</param>
        /// <param name="addresses">The IP addresses of the host, absent when it has none.</param>
        public SparseHost(
            string? hostName = default,
            DateTime? createdDate = default,
            DateTime? updatedDate = default,
            List<HostAddress>? addresses = default)
        {
            this._HostName = hostName;
            if (this.HostName != null)
            {
                this._flagHostName = true;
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
            this._Addresses = addresses;
            if (this.Addresses != null)
            {
                this._flagAddresses = true;
            }
        }

        /// <summary>
        /// The host name
        /// </summary>
        [DataMember(Name = "hostName", EmitDefaultValue = false)]
        public string? HostName
        {
            get{ return _HostName;}
            set
            {
                _HostName = value;
                _flagHostName = true;
            }
        }
        private string? _HostName;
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
        /// The date the host was created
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
        /// The IP addresses of the host, absent when it has none
        /// </summary>
        [DataMember(Name = "addresses", EmitDefaultValue = false)]
        public List<HostAddress>? Addresses
        {
            get{ return _Addresses;}
            set
            {
                _Addresses = value;
                _flagAddresses = true;
            }
        }
        private List<HostAddress>? _Addresses;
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SparseHost {\n");
            sb.Append("  HostName: ").Append(HostName).Append("\n");
            sb.Append("  CreatedDate: ").Append(CreatedDate).Append("\n");
            sb.Append("  UpdatedDate: ").Append(UpdatedDate).Append("\n");
            sb.Append("  Addresses: ").Append(Addresses).Append("\n");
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
            // HostName (string) maxLength
            if (this.HostName != null && this.HostName.Length > 255)
            {
                yield return new ValidationResult("Invalid value for HostName, length must be less than 255.", new [] { "HostName" });
            }

            // HostName (string) minLength
            if (this.HostName != null && this.HostName.Length < 4)
            {
                yield return new ValidationResult("Invalid value for HostName, length must be greater than 4.", new [] { "HostName" });
            }

            yield break;
        }
    }

}
