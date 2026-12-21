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
    /// A brand template rendered with example data
    /// </summary>
    [DataContract(Name = "BrandTemplatePreview")]
    public partial class BrandTemplatePreview : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BrandTemplatePreview" /> class.
        /// </summary>
        /// <param name="subject">The rendered subject, in case of a mail template.</param>
        /// <param name="html">The rendered HTML.</param>
        /// <param name="text">The rendered plain text, in case of a mail template.</param>
        public BrandTemplatePreview(
            string? subject = default,
            string? html = default,
            string? text = default)
        {
            this._Subject = subject;
            if (this.Subject != null)
            {
                this._flagSubject = true;
            }
            this._Html = html;
            if (this.Html != null)
            {
                this._flagHtml = true;
            }
            this._Text = text;
            if (this.Text != null)
            {
                this._flagText = true;
            }
        }

        /// <summary>
        /// The rendered subject, in case of a mail template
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
        /// The rendered HTML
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
        /// The rendered plain text, in case of a mail template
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class BrandTemplatePreview {\n");
            sb.Append("  Subject: ").Append(Subject).Append("\n");
            sb.Append("  Html: ").Append(Html).Append("\n");
            sb.Append("  Text: ").Append(Text).Append("\n");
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
