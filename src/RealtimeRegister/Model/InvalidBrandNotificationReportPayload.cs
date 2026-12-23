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
    /// The payload of a generic Notification with eventType InvalidBrandEvent
    /// </summary>
    [DataContract(Name = "InvalidBrandNotificationReportPayload")]
    public partial class InvalidBrandNotificationReportPayload : NotificationPayload, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidBrandNotificationReportPayload" /> class.
        /// </summary>
        /// <param name="invalidSpf">The brands with an invalid SPF record: the date the problem was first seen, by brand.</param>
        /// <param name="invalidDkim">The brands with an invalid DKIM record: the date the problem was first seen, by brand.</param>
        /// <param name="missingMailRecord">The brands whose email domain has no MX, A or AAAA record: the date the problem was first seen, by brand.</param>
        /// <param name="resetEmail">The brands whose email settings were reset.</param>
        /// <param name="empty">Whether the report has no entries.</param>
        /// <param name="data">Additional data of the notification, by name.</param>
        public InvalidBrandNotificationReportPayload(
            Dictionary<string, DateTime>? invalidSpf = default,
            Dictionary<string, DateTime>? invalidDkim = default,
            Dictionary<string, DateTime>? missingMailRecord = default,
            List<string>? resetEmail = default,
            bool? empty = default,
            Dictionary<string, string>? data = default) : base(
            data: data)
        {
            this._InvalidSpf = invalidSpf;
            if (this.InvalidSpf != null)
            {
                this._flagInvalidSpf = true;
            }
            this._InvalidDkim = invalidDkim;
            if (this.InvalidDkim != null)
            {
                this._flagInvalidDkim = true;
            }
            this._MissingMailRecord = missingMailRecord;
            if (this.MissingMailRecord != null)
            {
                this._flagMissingMailRecord = true;
            }
            this._ResetEmail = resetEmail;
            if (this.ResetEmail != null)
            {
                this._flagResetEmail = true;
            }
            if (empty != null)
            {
                this._Empty = empty.Value;
                this._flagEmpty = true;
            }
        }

        /// <summary>
        /// The brands with an invalid SPF record: the date the problem was first seen, by brand
        /// </summary>
        [DataMember(Name = "invalidSpf", EmitDefaultValue = false)]
        public Dictionary<string, DateTime>? InvalidSpf
        {
            get{ return _InvalidSpf;}
            set
            {
                _InvalidSpf = value;
                _flagInvalidSpf = true;
            }
        }
        private Dictionary<string, DateTime>? _InvalidSpf;
        private bool _flagInvalidSpf;

        /// <summary>
        /// Whether InvalidSpf is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when InvalidSpf was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeInvalidSpf()
        {
            return _flagInvalidSpf;
        }
        /// <summary>
        /// The brands with an invalid DKIM record: the date the problem was first seen, by brand
        /// </summary>
        [DataMember(Name = "invalidDkim", EmitDefaultValue = false)]
        public Dictionary<string, DateTime>? InvalidDkim
        {
            get{ return _InvalidDkim;}
            set
            {
                _InvalidDkim = value;
                _flagInvalidDkim = true;
            }
        }
        private Dictionary<string, DateTime>? _InvalidDkim;
        private bool _flagInvalidDkim;

        /// <summary>
        /// Whether InvalidDkim is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when InvalidDkim was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeInvalidDkim()
        {
            return _flagInvalidDkim;
        }
        /// <summary>
        /// The brands whose email domain has no MX, A or AAAA record: the date the problem was first seen, by brand
        /// </summary>
        [DataMember(Name = "missingMailRecord", EmitDefaultValue = false)]
        public Dictionary<string, DateTime>? MissingMailRecord
        {
            get{ return _MissingMailRecord;}
            set
            {
                _MissingMailRecord = value;
                _flagMissingMailRecord = true;
            }
        }
        private Dictionary<string, DateTime>? _MissingMailRecord;
        private bool _flagMissingMailRecord;

        /// <summary>
        /// Whether MissingMailRecord is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when MissingMailRecord was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMissingMailRecord()
        {
            return _flagMissingMailRecord;
        }
        /// <summary>
        /// The brands whose email settings were reset
        /// </summary>
        [DataMember(Name = "resetEmail", EmitDefaultValue = false)]
        public List<string>? ResetEmail
        {
            get{ return _ResetEmail;}
            set
            {
                _ResetEmail = value;
                _flagResetEmail = true;
            }
        }
        private List<string>? _ResetEmail;
        private bool _flagResetEmail;

        /// <summary>
        /// Whether ResetEmail is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ResetEmail was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeResetEmail()
        {
            return _flagResetEmail;
        }
        /// <summary>
        /// Whether the report has no entries
        /// </summary>
        [DataMember(Name = "empty", EmitDefaultValue = true)]
        public bool? Empty
        {
            get{ return _Empty;}
            set
            {
                _Empty = value;
                _flagEmpty = true;
            }
        }
        private bool? _Empty;
        private bool _flagEmpty;

        /// <summary>
        /// Whether Empty is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Empty was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeEmpty()
        {
            return _flagEmpty;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class InvalidBrandNotificationReportPayload {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  InvalidSpf: ").Append(InvalidSpf).Append("\n");
            sb.Append("  InvalidDkim: ").Append(InvalidDkim).Append("\n");
            sb.Append("  MissingMailRecord: ").Append(MissingMailRecord).Append("\n");
            sb.Append("  ResetEmail: ").Append(ResetEmail).Append("\n");
            sb.Append("  Empty: ").Append(Empty).Append("\n");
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
            return this.BaseValidate(validationContext);
        }

        /// <summary>
        /// To validate all properties of the instance
        /// </summary>
        /// <param name="validationContext">Validation context</param>
        /// <returns>Validation Result</returns>
        protected IEnumerable<ValidationResult> BaseValidate(ValidationContext validationContext)
        {
            yield break;
        }
    }

}
