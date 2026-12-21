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
    /// A registry provider
    /// </summary>
    [DataContract(Name = "Registry")]
    public partial class Registry : IValidatableObject
    {

        /// <summary>
        /// The provider type
        /// </summary>

        [DataMember(Name = "providerType", IsRequired = true, EmitDefaultValue = true)]
        public ProviderType ProviderType
        {
            get{ return _ProviderType;}
            set
            {
                _ProviderType = value;
                _flagProviderType = true;
            }
        }
        private ProviderType _ProviderType;
        private bool _flagProviderType;

        /// <summary>
        /// Whether ProviderType is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ProviderType was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProviderType()
        {
            return _flagProviderType;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Registry" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected Registry() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="Registry" /> class.
        /// </summary>
        /// <param name="name">The name of the provider (required).</param>
        /// <param name="providerType">The provider type (required).</param>
        /// <param name="tlds">In case of "REGISTRY" type the list of supported top level domains.</param>
        public Registry(
            string name,
            ProviderType providerType,
            List<Tld>? tlds = default)
        {
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name), "Registry requires name");
            }
            this._Name = name;
            this._flagName = true;
            this._ProviderType = providerType;
            this._flagProviderType = true;
            this._Tlds = tlds;
            if (this.Tlds != null)
            {
                this._flagTlds = true;
            }
        }

        /// <summary>
        /// The name of the provider
        /// </summary>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        public string Name
        {
            get{ return _Name;}
            set
            {
                _Name = value;
                _flagName = true;
            }
        }
        private string _Name;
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
        /// In case of "REGISTRY" type the list of supported top level domains
        /// </summary>
        [DataMember(Name = "tlds", EmitDefaultValue = false)]
        public List<Tld>? Tlds
        {
            get{ return _Tlds;}
            set
            {
                _Tlds = value;
                _flagTlds = true;
            }
        }
        private List<Tld>? _Tlds;
        private bool _flagTlds;

        /// <summary>
        /// Whether Tlds is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Tlds was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTlds()
        {
            return _flagTlds;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class Registry {\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  ProviderType: ").Append(ProviderType).Append("\n");
            sb.Append("  Tlds: ").Append(Tlds).Append("\n");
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
