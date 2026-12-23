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
    /// Command to update a brand template.
    /// </summary>
    [DataContract(Name = "UpdateBrandTemplateCommand")]
    public partial class UpdateBrandTemplateCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateBrandTemplateCommand" /> class.
        /// </summary>
        /// <param name="subject">The subject, in case of a mail template.</param>
        /// <param name="text">The plain text template, in case of a mail template.</param>
        /// <param name="html">The HTML template.</param>
        public UpdateBrandTemplateCommand(
            string? subject = default,
            string? text = default,
            string? html = default)
        {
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class UpdateBrandTemplateCommand {\n");
            sb.Append("  Subject: ").Append(Subject).Append("\n");
            sb.Append("  Text: ").Append(Text).Append("\n");
            sb.Append("  Html: ").Append(Html).Append("\n");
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

            // Text (string) maxLength
            if (this.Text != null && this.Text.Length > 65536)
            {
                yield return new ValidationResult("Invalid value for Text, length must be less than 65536.", new [] { "Text" });
            }

            // Html (string) maxLength
            if (this.Html != null && this.Html.Length > 65536)
            {
                yield return new ValidationResult("Invalid value for Html, length must be less than 65536.", new [] { "Html" });
            }

            yield break;
        }
    }

}
