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
    /// DNSSEC key data as known at the registry
    /// </summary>
    [DataContract(Name = "KeyDataInfo")]
    public partial class KeyDataInfo : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="KeyDataInfo" /> class.
        /// </summary>
        /// <param name="flags">The DNSSEC flags.</param>
        /// <param name="protocol">The DNSSEC protocol.</param>
        /// <param name="algorithm">The DNSSEC algorithm.</param>
        /// <param name="publicKey">The base64 encoded public key.</param>
        /// <param name="dsData">The DS data record corresponding to this key.</param>
        public KeyDataInfo(
            int? flags = default,
            int? protocol = default,
            int? algorithm = default,
            string? publicKey = default,
            DsDataInfo? dsData = default)
        {
            if (flags != null)
            {
                this._Flags = flags.Value;
                this._flagFlags = true;
            }
            if (protocol != null)
            {
                this._Protocol = protocol.Value;
                this._flagProtocol = true;
            }
            if (algorithm != null)
            {
                this._Algorithm = algorithm.Value;
                this._flagAlgorithm = true;
            }
            this._PublicKey = publicKey;
            if (this.PublicKey != null)
            {
                this._flagPublicKey = true;
            }
            this._DsData = dsData;
            if (this.DsData != null)
            {
                this._flagDsData = true;
            }
        }

        /// <summary>
        /// The DNSSEC flags
        /// </summary>
        [DataMember(Name = "flags", EmitDefaultValue = true)]
        public int? Flags
        {
            get{ return _Flags;}
            set
            {
                _Flags = value;
                _flagFlags = true;
            }
        }
        private int? _Flags;
        private bool _flagFlags;

        /// <summary>
        /// Whether Flags is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Flags was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeFlags()
        {
            return _flagFlags;
        }
        /// <summary>
        /// The DNSSEC protocol
        /// </summary>
        [DataMember(Name = "protocol", EmitDefaultValue = true)]
        public int? Protocol
        {
            get{ return _Protocol;}
            set
            {
                _Protocol = value;
                _flagProtocol = true;
            }
        }
        private int? _Protocol;
        private bool _flagProtocol;

        /// <summary>
        /// Whether Protocol is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Protocol was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProtocol()
        {
            return _flagProtocol;
        }
        /// <summary>
        /// The DNSSEC algorithm
        /// </summary>
        [DataMember(Name = "algorithm", EmitDefaultValue = true)]
        public int? Algorithm
        {
            get{ return _Algorithm;}
            set
            {
                _Algorithm = value;
                _flagAlgorithm = true;
            }
        }
        private int? _Algorithm;
        private bool _flagAlgorithm;

        /// <summary>
        /// Whether Algorithm is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Algorithm was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAlgorithm()
        {
            return _flagAlgorithm;
        }
        /// <summary>
        /// The base64 encoded public key
        /// </summary>
        [DataMember(Name = "publicKey", EmitDefaultValue = false)]
        public string? PublicKey
        {
            get{ return _PublicKey;}
            set
            {
                _PublicKey = value;
                _flagPublicKey = true;
            }
        }
        private string? _PublicKey;
        private bool _flagPublicKey;

        /// <summary>
        /// Whether PublicKey is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PublicKey was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePublicKey()
        {
            return _flagPublicKey;
        }
        /// <summary>
        /// The DS data record corresponding to this key
        /// </summary>
        [DataMember(Name = "dsData", EmitDefaultValue = false)]
        public DsDataInfo? DsData
        {
            get{ return _DsData;}
            set
            {
                _DsData = value;
                _flagDsData = true;
            }
        }
        private DsDataInfo? _DsData;
        private bool _flagDsData;

        /// <summary>
        /// Whether DsData is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DsData was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDsData()
        {
            return _flagDsData;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class KeyDataInfo {\n");
            sb.Append("  Flags: ").Append(Flags).Append("\n");
            sb.Append("  Protocol: ").Append(Protocol).Append("\n");
            sb.Append("  Algorithm: ").Append(Algorithm).Append("\n");
            sb.Append("  PublicKey: ").Append(PublicKey).Append("\n");
            sb.Append("  DsData: ").Append(DsData).Append("\n");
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
