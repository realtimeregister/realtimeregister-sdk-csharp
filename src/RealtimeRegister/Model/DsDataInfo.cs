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
    /// DNSSEC DS data as known at the registry
    /// </summary>
    [DataContract(Name = "DsDataInfo")]
    public partial class DsDataInfo : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DsDataInfo" /> class.
        /// </summary>
        /// <param name="keyTag">DNSSEC key tag.</param>
        /// <param name="algorithm">The DNSSEC algorithm.</param>
        /// <param name="digestType">The DNSSEC digest type.</param>
        /// <param name="digest">DNSSEC digest.</param>
        public DsDataInfo(
            int? keyTag = default,
            int? algorithm = default,
            int? digestType = default,
            string? digest = default)
        {
            if (keyTag != null)
            {
                this._KeyTag = keyTag.Value;
                this._flagKeyTag = true;
            }
            if (algorithm != null)
            {
                this._Algorithm = algorithm.Value;
                this._flagAlgorithm = true;
            }
            if (digestType != null)
            {
                this._DigestType = digestType.Value;
                this._flagDigestType = true;
            }
            this._Digest = digest;
            if (this.Digest != null)
            {
                this._flagDigest = true;
            }
        }

        /// <summary>
        /// DNSSEC key tag
        /// </summary>
        [DataMember(Name = "keyTag", EmitDefaultValue = true)]
        public int? KeyTag
        {
            get{ return _KeyTag;}
            set
            {
                _KeyTag = value;
                _flagKeyTag = true;
            }
        }
        private int? _KeyTag;
        private bool _flagKeyTag;

        /// <summary>
        /// Whether KeyTag is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when KeyTag was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeKeyTag()
        {
            return _flagKeyTag;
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
        /// The DNSSEC digest type
        /// </summary>
        [DataMember(Name = "digestType", EmitDefaultValue = true)]
        public int? DigestType
        {
            get{ return _DigestType;}
            set
            {
                _DigestType = value;
                _flagDigestType = true;
            }
        }
        private int? _DigestType;
        private bool _flagDigestType;

        /// <summary>
        /// Whether DigestType is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DigestType was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDigestType()
        {
            return _flagDigestType;
        }
        /// <summary>
        /// DNSSEC digest
        /// </summary>
        [DataMember(Name = "digest", EmitDefaultValue = false)]
        public string? Digest
        {
            get{ return _Digest;}
            set
            {
                _Digest = value;
                _flagDigest = true;
            }
        }
        private string? _Digest;
        private bool _flagDigest;

        /// <summary>
        /// Whether Digest is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Digest was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDigest()
        {
            return _flagDigest;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class DsDataInfo {\n");
            sb.Append("  KeyTag: ").Append(KeyTag).Append("\n");
            sb.Append("  Algorithm: ").Append(Algorithm).Append("\n");
            sb.Append("  DigestType: ").Append(DigestType).Append("\n");
            sb.Append("  Digest: ").Append(Digest).Append("\n");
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
