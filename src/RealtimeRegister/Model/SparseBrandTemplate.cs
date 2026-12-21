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
    /// <para>A brand template</para><para>The shape a <c>fields</c> selection answers with: BrandTemplate with every property optional. Only the guarantee differs - the properties, their types and their documentation are the same. Ask without <c>fields</c> to get a full BrandTemplate and its guarantees back.</para>
    /// </summary>
    [DataContract(Name = "SparseBrandTemplate")]
    public partial class SparseBrandTemplate : IValidatableObject
    {

        /// <summary>
        /// The name of the template
        /// </summary>

        [DataMember(Name = "name", EmitDefaultValue = true)]
        public BrandTemplateName? Name
        {
            get{ return _Name;}
            set
            {
                _Name = value;
                _flagName = true;
            }
        }
        private BrandTemplateName? _Name;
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
        /// Initializes a new instance of the <see cref="SparseBrandTemplate" /> class.
        /// </summary>
        /// <param name="contexts">List of contexts in which this template can be used, "base" is the default, other contexts specify specific registries with a different base template.</param>
        /// <param name="brand">The handle of the brand the template belongs to.</param>
        /// <param name="name">The name of the template.</param>
        /// <param name="subject">The subject, in case of a mail template.</param>
        /// <param name="text">The plain text template, in case of a mail template.</param>
        /// <param name="html">The HTML template.</param>
        /// <param name="media">Media embedded in the template, keyed by name.</param>
        public SparseBrandTemplate(
            List<string>? contexts = default,
            string? brand = default,
            BrandTemplateName? name = default,
            string? subject = default,
            string? text = default,
            string? html = default,
            Dictionary<string, BrandTemplateMedia>? media = default)
        {
            this._Contexts = contexts;
            if (this.Contexts != null)
            {
                this._flagContexts = true;
            }
            this._Brand = brand;
            if (this.Brand != null)
            {
                this._flagBrand = true;
            }
            if (name != null)
            {
                this._Name = name.Value;
                this._flagName = true;
            }
            this._Subject = subject;
            if (this.Subject != null)
            {
                this._flagSubject = true;
            }
            this._Text = text;
            if (this.Text != null)
            {
                this._flagText = true;
            }
            this._Html = html;
            if (this.Html != null)
            {
                this._flagHtml = true;
            }
            this._Media = media;
            if (this.Media != null)
            {
                this._flagMedia = true;
            }
        }

        /// <summary>
        /// List of contexts in which this template can be used, "base" is the default, other contexts specify specific registries with a different base template
        /// </summary>
        [DataMember(Name = "contexts", EmitDefaultValue = false)]
        public List<string>? Contexts
        {
            get{ return _Contexts;}
            set
            {
                _Contexts = value;
                _flagContexts = true;
            }
        }
        private List<string>? _Contexts;
        private bool _flagContexts;

        /// <summary>
        /// Whether Contexts is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Contexts was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeContexts()
        {
            return _flagContexts;
        }
        /// <summary>
        /// The handle of the brand the template belongs to
        /// </summary>
        [DataMember(Name = "brand", EmitDefaultValue = false)]
        public string? Brand
        {
            get{ return _Brand;}
            set
            {
                _Brand = value;
                _flagBrand = true;
            }
        }
        private string? _Brand;
        private bool _flagBrand;

        /// <summary>
        /// Whether Brand is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Brand was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeBrand()
        {
            return _flagBrand;
        }
        /// <summary>
        /// The subject, in case of a mail template
        /// </summary>
        [DataMember(Name = "subject", EmitDefaultValue = false)]
        public string? Subject
        {
            get{ return _Subject;}
            set
            {
                _Subject = value;
                _flagSubject = true;
            }
        }
        private string? _Subject;
        private bool _flagSubject;

        /// <summary>
        /// Whether Subject is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Subject was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeSubject()
        {
            return _flagSubject;
        }
        /// <summary>
        /// The plain text template, in case of a mail template
        /// </summary>
        [DataMember(Name = "text", EmitDefaultValue = false)]
        public string? Text
        {
            get{ return _Text;}
            set
            {
                _Text = value;
                _flagText = true;
            }
        }
        private string? _Text;
        private bool _flagText;

        /// <summary>
        /// Whether Text is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Text was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeText()
        {
            return _flagText;
        }
        /// <summary>
        /// The HTML template
        /// </summary>
        [DataMember(Name = "html", EmitDefaultValue = false)]
        public string? Html
        {
            get{ return _Html;}
            set
            {
                _Html = value;
                _flagHtml = true;
            }
        }
        private string? _Html;
        private bool _flagHtml;

        /// <summary>
        /// Whether Html is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Html was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeHtml()
        {
            return _flagHtml;
        }
        /// <summary>
        /// Media embedded in the template, keyed by name
        /// </summary>
        [DataMember(Name = "media", EmitDefaultValue = false)]
        public Dictionary<string, BrandTemplateMedia>? Media
        {
            get{ return _Media;}
            set
            {
                _Media = value;
                _flagMedia = true;
            }
        }
        private Dictionary<string, BrandTemplateMedia>? _Media;
        private bool _flagMedia;

        /// <summary>
        /// Whether Media is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Media was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMedia()
        {
            return _flagMedia;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SparseBrandTemplate {\n");
            sb.Append("  Contexts: ").Append(Contexts).Append("\n");
            sb.Append("  Brand: ").Append(Brand).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Subject: ").Append(Subject).Append("\n");
            sb.Append("  Text: ").Append(Text).Append("\n");
            sb.Append("  Html: ").Append(Html).Append("\n");
            sb.Append("  Media: ").Append(Media).Append("\n");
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
            // Subject (string) maxLength
            if (this.Subject != null && this.Subject.Length > 255)
            {
                yield return new ValidationResult("Invalid value for Subject, length must be less than 255.", new [] { "Subject" });
            }

            // Subject (string) minLength
            if (this.Subject != null && this.Subject.Length < 1)
            {
                yield return new ValidationResult("Invalid value for Subject, length must be greater than 1.", new [] { "Subject" });
            }

            yield break;
        }
    }

}
