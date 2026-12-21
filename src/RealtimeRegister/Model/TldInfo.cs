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
    /// TLD metadata
    /// </summary>
    [DataContract(Name = "TldInfo")]
    public partial class TldInfo : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TldInfo" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected TldInfo() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="TldInfo" /> class.
        /// </summary>
        /// <param name="metadata">The metadata for the TLD (required).</param>
        /// <param name="provider">The provider which offers this tld (required).</param>
        /// <param name="applicableFor">Domain extensions which have the same metadata, may contain multiple levels (e.g. "es" and "com.es") (required).</param>
        public TldInfo(
            TldMetadata metadata,
            string provider,
            List<string> applicableFor)
        {
            // to ensure "metadata" is required (not null)
            if (metadata == null)
            {
                throw new ArgumentNullException(nameof(metadata), "TldInfo requires metadata");
            }
            this._Metadata = metadata;
            this._flagMetadata = true;
            // to ensure "provider" is required (not null)
            if (provider == null)
            {
                throw new ArgumentNullException(nameof(provider), "TldInfo requires provider");
            }
            this._Provider = provider;
            this._flagProvider = true;
            // to ensure "applicableFor" is required (not null)
            if (applicableFor == null)
            {
                throw new ArgumentNullException(nameof(applicableFor), "TldInfo requires applicableFor");
            }
            this._ApplicableFor = applicableFor;
            this._flagApplicableFor = true;
        }

        /// <summary>
        /// The metadata for the TLD
        /// </summary>
        [DataMember(Name = "metadata", IsRequired = true, EmitDefaultValue = true)]
        public TldMetadata Metadata
        {
            get{ return _Metadata;}
            set
            {
                _Metadata = value;
                _flagMetadata = true;
            }
        }
        private TldMetadata _Metadata;
        private bool _flagMetadata;

        /// <summary>
        /// Whether Metadata is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Metadata was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMetadata()
        {
            return _flagMetadata;
        }
        /// <summary>
        /// The provider which offers this tld
        /// </summary>
        [DataMember(Name = "provider", IsRequired = true, EmitDefaultValue = true)]
        public string Provider
        {
            get{ return _Provider;}
            set
            {
                _Provider = value;
                _flagProvider = true;
            }
        }
        private string _Provider;
        private bool _flagProvider;

        /// <summary>
        /// Whether Provider is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Provider was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProvider()
        {
            return _flagProvider;
        }
        /// <summary>
        /// Domain extensions which have the same metadata, may contain multiple levels (e.g. "es" and "com.es")
        /// </summary>
        [DataMember(Name = "applicableFor", IsRequired = true, EmitDefaultValue = true)]
        public List<string> ApplicableFor
        {
            get{ return _ApplicableFor;}
            set
            {
                _ApplicableFor = value;
                _flagApplicableFor = true;
            }
        }
        private List<string> _ApplicableFor;
        private bool _flagApplicableFor;

        /// <summary>
        /// Whether ApplicableFor is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ApplicableFor was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeApplicableFor()
        {
            return _flagApplicableFor;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class TldInfo {\n");
            sb.Append("  Metadata: ").Append(Metadata).Append("\n");
            sb.Append("  Provider: ").Append(Provider).Append("\n");
            sb.Append("  ApplicableFor: ").Append(ApplicableFor).Append("\n");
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
