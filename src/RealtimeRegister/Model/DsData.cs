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
    /// DNSSEC delegation signer (DS) data.
    /// </summary>
    [DataContract(Name = "DsData")]
    public partial class DsData : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DsData" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected DsData() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="DsData" /> class.
        /// </summary>
        /// <param name="keyTag">DNSSEC key tag (required).</param>
        /// <param name="algorithm"><para>The DNSSEC algorithm</para><list type="bullet"><item><description><c>3</c> - DSA/SHA1</description></item><item><description><c>5</c> - RSA/SHA-1</description></item><item><description><c>6</c> - DSA-NSEC3-SHA1</description></item><item><description><c>7</c> - RSASHA1-NSEC3-SHA1</description></item><item><description><c>8</c> - RSA/SHA-256</description></item><item><description><c>10</c> - RSA/SHA-512</description></item><item><description><c>12</c> - GOST R 34.10-2001</description></item><item><description><c>13</c> - ECDSA Curve P-256 with SHA-256</description></item><item><description><c>14</c> - ECDSA Curve P-384 with SHA-384</description></item><item><description><c>15</c> - Ed25519</description></item><item><description><c>16</c> - Ed448</description></item><item><description><c>17</c> - SM2 signing algorithm with SM3 hashing algorithm</description></item><item><description><c>23</c> - GOST R 34.10.2012</description></item></list> (required).</param>
        /// <param name="digestType"><para>The DNSSEC digest type</para><list type="bullet"><item><description><c>1</c> - SHA-1</description></item><item><description><c>2</c> - SHA-256</description></item><item><description><c>3</c> - GOST R 34.11-94</description></item><item><description><c>4</c> - SHA-384</description></item></list> (required).</param>
        /// <param name="digest">DNSSEC digest (required).</param>
        public DsData(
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
                throw new ArgumentNullException(nameof(digest), "DsData requires digest");
            }
            this._Digest = digest;
            this._flagDigest = true;
        }

        /// <summary>
        /// DNSSEC key tag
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
        /// <para>The DNSSEC algorithm</para><list type="bullet"><item><description><c>3</c> - DSA/SHA1</description></item><item><description><c>5</c> - RSA/SHA-1</description></item><item><description><c>6</c> - DSA-NSEC3-SHA1</description></item><item><description><c>7</c> - RSASHA1-NSEC3-SHA1</description></item><item><description><c>8</c> - RSA/SHA-256</description></item><item><description><c>10</c> - RSA/SHA-512</description></item><item><description><c>12</c> - GOST R 34.10-2001</description></item><item><description><c>13</c> - ECDSA Curve P-256 with SHA-256</description></item><item><description><c>14</c> - ECDSA Curve P-384 with SHA-384</description></item><item><description><c>15</c> - Ed25519</description></item><item><description><c>16</c> - Ed448</description></item><item><description><c>17</c> - SM2 signing algorithm with SM3 hashing algorithm</description></item><item><description><c>23</c> - GOST R 34.10.2012</description></item></list>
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
        /// <para>The DNSSEC digest type</para><list type="bullet"><item><description><c>1</c> - SHA-1</description></item><item><description><c>2</c> - SHA-256</description></item><item><description><c>3</c> - GOST R 34.11-94</description></item><item><description><c>4</c> - SHA-384</description></item></list>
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
        /// DNSSEC digest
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
            sb.Append("class DsData {\n");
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
