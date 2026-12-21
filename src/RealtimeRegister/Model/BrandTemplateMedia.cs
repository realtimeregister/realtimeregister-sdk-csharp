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
    /// Media embedded in a brand template
    /// </summary>
    [DataContract(Name = "BrandTemplateMedia")]
    public partial class BrandTemplateMedia : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BrandTemplateMedia" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected BrandTemplateMedia() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="BrandTemplateMedia" /> class.
        /// </summary>
        /// <param name="name">The name of the media, used to reference it from the template (required).</param>
        /// <param name="mimetype">The media type of the media (required).</param>
        /// <param name="size">The size of the media in bytes (required).</param>
        /// <param name="url">The URL the media is served from (required).</param>
        public BrandTemplateMedia(
            string name,
            string mimetype,
            int size,
            string url)
        {
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name), "BrandTemplateMedia requires name");
            }
            this._Name = name;
            this._flagName = true;
            // to ensure "mimetype" is required (not null)
            if (mimetype == null)
            {
                throw new ArgumentNullException(nameof(mimetype), "BrandTemplateMedia requires mimetype");
            }
            this._Mimetype = mimetype;
            this._flagMimetype = true;
            this._Size = size;
            this._flagSize = true;
            // to ensure "url" is required (not null)
            if (url == null)
            {
                throw new ArgumentNullException(nameof(url), "BrandTemplateMedia requires url");
            }
            this._Url = url;
            this._flagUrl = true;
        }

        /// <summary>
        /// The name of the media, used to reference it from the template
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
        /// The media type of the media
        /// </summary>
        [DataMember(Name = "mimetype", IsRequired = true, EmitDefaultValue = true)]
        public string Mimetype
        {
            get{ return _Mimetype;}
            set
            {
                _Mimetype = value;
                _flagMimetype = true;
            }
        }
        private string _Mimetype;
        private bool _flagMimetype;

        /// <summary>
        /// Whether Mimetype is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Mimetype was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMimetype()
        {
            return _flagMimetype;
        }
        /// <summary>
        /// The size of the media in bytes
        /// </summary>
        [DataMember(Name = "size", IsRequired = true, EmitDefaultValue = true)]
        public int Size
        {
            get{ return _Size;}
            set
            {
                _Size = value;
                _flagSize = true;
            }
        }
        private int _Size;
        private bool _flagSize;

        /// <summary>
        /// Whether Size is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Size was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeSize()
        {
            return _flagSize;
        }
        /// <summary>
        /// The URL the media is served from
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
            sb.Append("class BrandTemplateMedia {\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Mimetype: ").Append(Mimetype).Append("\n");
            sb.Append("  Size: ").Append(Size).Append("\n");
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
            // Name (string) maxLength
            if (this.Name != null && this.Name.Length > 40)
            {
                yield return new ValidationResult("Invalid value for Name, length must be less than 40.", new [] { "Name" });
            }

            // Name (string) minLength
            if (this.Name != null && this.Name.Length < 3)
            {
                yield return new ValidationResult("Invalid value for Name, length must be greater than 3.", new [] { "Name" });
            }

            yield break;
        }
    }

}
