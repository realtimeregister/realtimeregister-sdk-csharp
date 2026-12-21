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
    /// DNSSEC key data.
    /// </summary>
    [DataContract(Name = "KeyData")]
    public partial class KeyData : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="KeyData" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected KeyData() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="KeyData" /> class.
        /// </summary>
        /// <param name="flags"><para>The DNSSEC flags:</para><list type="bullet"><item><description><c>256</c> - Zone Signing Key (ZSK)</description></item><item><description><c>257</c> - Key Signing Key (KSK)</description></item></list> (required).</param>
        /// <param name="protocol"><para>The DNSSEC protocol:</para><list type="bullet"><item><description><c>3</c> - Next Secure v3 (NSEC3)</description></item></list> (required) (default to 3).</param>
        /// <param name="algorithm"><para>The DNSSEC algorithm</para><list type="bullet"><item><description><c>3</c> - DSA/SHA1</description></item><item><description><c>5</c> - RSA/SHA-1</description></item><item><description><c>6</c> - DSA-NSEC3-SHA1</description></item><item><description><c>7</c> - RSASHA1-NSEC3-SHA1</description></item><item><description><c>8</c> - RSA/SHA-256</description></item><item><description><c>10</c> - RSA/SHA-512</description></item><item><description><c>12</c> - GOST R 34.10-2001</description></item><item><description><c>13</c> - ECDSA Curve P-256 with SHA-256</description></item><item><description><c>14</c> - ECDSA Curve P-384 with SHA-384</description></item><item><description><c>15</c> - Ed25519</description></item><item><description><c>16</c> - Ed448</description></item><item><description><c>17</c> - SM2 signing algorithm with SM3 hashing algorithm</description></item><item><description><c>23</c> - GOST R 34.10.2012</description></item></list> (required).</param>
        /// <param name="publicKey">The base64 encoded public key (required).</param>
        public KeyData(
            int flags,
            int algorithm,
            string publicKey,
            int protocol = 3)
        {
            this._Flags = flags;
            this._flagFlags = true;
            this._Protocol = protocol;
            this._flagProtocol = true;
            this._Algorithm = algorithm;
            this._flagAlgorithm = true;
            // to ensure "publicKey" is required (not null)
            if (publicKey == null)
            {
                throw new ArgumentNullException(nameof(publicKey), "KeyData requires publicKey");
            }
            this._PublicKey = publicKey;
            this._flagPublicKey = true;
        }

        /// <summary>
        /// <para>The DNSSEC flags:</para><list type="bullet"><item><description><c>256</c> - Zone Signing Key (ZSK)</description></item><item><description><c>257</c> - Key Signing Key (KSK)</description></item></list>
        /// </summary>
        [DataMember(Name = "flags", IsRequired = true, EmitDefaultValue = true)]
        public int Flags
        {
            get{ return _Flags;}
            set
            {
                _Flags = value;
                _flagFlags = true;
            }
        }
        private int _Flags;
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
        /// <para>The DNSSEC protocol:</para><list type="bullet"><item><description><c>3</c> - Next Secure v3 (NSEC3)</description></item></list>
        /// </summary>
        [DataMember(Name = "protocol", IsRequired = true, EmitDefaultValue = true)]
        public int Protocol
        {
            get{ return _Protocol;}
            set
            {
                _Protocol = value;
                _flagProtocol = true;
            }
        }
        private int _Protocol;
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
        /// The base64 encoded public key
        /// </summary>
        [DataMember(Name = "publicKey", IsRequired = true, EmitDefaultValue = true)]
        public string PublicKey
        {
            get{ return _PublicKey;}
            set
            {
                _PublicKey = value;
                _flagPublicKey = true;
            }
        }
        private string _PublicKey;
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class KeyData {\n");
            sb.Append("  Flags: ").Append(Flags).Append("\n");
            sb.Append("  Protocol: ").Append(Protocol).Append("\n");
            sb.Append("  Algorithm: ").Append(Algorithm).Append("\n");
            sb.Append("  PublicKey: ").Append(PublicKey).Append("\n");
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
