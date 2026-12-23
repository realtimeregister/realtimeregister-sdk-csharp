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
    /// DomainCommandDsData
    /// </summary>
    [DataContract(Name = "DomainCommandDsData")]
    public partial class DomainCommandDsData : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DomainCommandDsData" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected DomainCommandDsData() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="DomainCommandDsData" /> class.
        /// </summary>
        /// <param name="keyTag">keyTag (required).</param>
        /// <param name="algorithm">algorithm (required).</param>
        /// <param name="digestType">digestType (required).</param>
        /// <param name="digest">digest (required).</param>
        public DomainCommandDsData(
            int keyTag,
            int algorithm,
            int digestType,
            string digest)
        {
            this._KeyTag = keyTag;
            this._flagKeyTag = true;
            this._Algorithm = algorithm;
            this._flagAlgorithm = true;
            this._DigestType = digestType;
            this._flagDigestType = true;
            // to ensure "digest" is required (not null)
            if (digest == null)
            {
                throw new ArgumentNullException(nameof(digest), "DomainCommandDsData requires digest");
            }
            this._Digest = digest;
            this._flagDigest = true;
        }

        /// <summary>
        /// Gets or Sets KeyTag
        /// </summary>
        [DataMember(Name = "keyTag", IsRequired = true, EmitDefaultValue = true)]
        public int KeyTag
        {
            get{ return _KeyTag;}
            set
            {
                _KeyTag = value;
                _flagKeyTag = true;
            }
        }
        private int _KeyTag;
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
        /// Gets or Sets Algorithm
        /// </summary>
        [DataMember(Name = "algorithm", IsRequired = true, EmitDefaultValue = true)]
        public int Algorithm
        {
            get{ return _Algorithm;}
            set
            {
                _Algorithm = value;
                _flagAlgorithm = true;
            }
        }
        private int _Algorithm;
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
        /// Gets or Sets DigestType
        /// </summary>
        [DataMember(Name = "digestType", IsRequired = true, EmitDefaultValue = true)]
        public int DigestType
        {
            get{ return _DigestType;}
            set
            {
                _DigestType = value;
                _flagDigestType = true;
            }
        }
        private int _DigestType;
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
        /// Gets or Sets Digest
        /// </summary>
        [DataMember(Name = "digest", IsRequired = true, EmitDefaultValue = true)]
        public string Digest
        {
            get{ return _Digest;}
            set
            {
                _Digest = value;
                _flagDigest = true;
            }
        }
        private string _Digest;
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
            sb.Append("class DomainCommandDsData {\n");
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
            // KeyTag (int) maximum
            if (this.KeyTag > (int)65536)
            {
                yield return new ValidationResult("Invalid value for KeyTag, must be a value less than or equal to 65536.", new [] { "KeyTag" });
            }

            // KeyTag (int) minimum
            if (this.KeyTag < (int)0)
            {
                yield return new ValidationResult("Invalid value for KeyTag, must be a value greater than or equal to 0.", new [] { "KeyTag" });
            }

            yield break;
        }
    }

}
