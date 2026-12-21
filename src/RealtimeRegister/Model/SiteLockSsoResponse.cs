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
    /// A single sign-on SiteLock url.
    /// </summary>
    [DataContract(Name = "SiteLockSsoResponse")]
    public partial class SiteLockSsoResponse : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SiteLockSsoResponse" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected SiteLockSsoResponse() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="SiteLockSsoResponse" /> class.
        /// </summary>
        /// <param name="url">The url to sign on to SiteLock with (required).</param>
        public SiteLockSsoResponse(
            string url)
        {
            // to ensure "url" is required (not null)
            if (url == null)
            {
                throw new ArgumentNullException(nameof(url), "SiteLockSsoResponse requires url");
            }
            this._Url = url;
            this._flagUrl = true;
        }

        /// <summary>
        /// The url to sign on to SiteLock with
        /// </summary>
        [DataMember(Name = "url", IsRequired = true, EmitDefaultValue = true)]
        public string Url
        {
            get{ return _Url;}
            set
            {
                _Url = value;
                _flagUrl = true;
            }
        }
        private string _Url;
        private bool _flagUrl;

        /// <summary>
        /// Whether Url is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Url was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeUrl()
        {
            return _flagUrl;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SiteLockSsoResponse {\n");
            sb.Append("  Url: ").Append(Url).Append("\n");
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
