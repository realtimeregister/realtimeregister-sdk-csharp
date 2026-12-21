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
    /// The payload of a NotificationReport
    /// </summary>
    [DataContract(Name = "NotificationReportPayload")]
    public partial class NotificationReportPayload : NotificationPayload, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationReportPayload" /> class.
        /// </summary>
        /// <param name="failed">The mails that failed: the reason, by domain name.</param>
        /// <param name="total">The number of mails sent.</param>
        /// <param name="totalSucceeded">The number of mails that succeeded.</param>
        /// <param name="totalFailed">The number of mails that failed.</param>
        /// <param name="data">Additional data of the notification, by name.</param>
        public NotificationReportPayload(
            Dictionary<string, string>? failed = default,
            int? total = default,
            int? totalSucceeded = default,
            int? totalFailed = default,
            Dictionary<string, string>? data = default) : base(
            data: data)
        {
            this._Failed = failed;
            if (this.Failed != null)
            {
                this._flagFailed = true;
            }
            if (total != null)
            {
                this._Total = total.Value;
                this._flagTotal = true;
            }
            if (totalSucceeded != null)
            {
                this._TotalSucceeded = totalSucceeded.Value;
                this._flagTotalSucceeded = true;
            }
            if (totalFailed != null)
            {
                this._TotalFailed = totalFailed.Value;
                this._flagTotalFailed = true;
            }
        }

        /// <summary>
        /// The mails that failed: the reason, by domain name
        /// </summary>
        [DataMember(Name = "failed", EmitDefaultValue = false)]
        public Dictionary<string, string>? Failed
        {
            get{ return _Failed;}
            set
            {
                _Failed = value;
                _flagFailed = true;
            }
        }
        private Dictionary<string, string>? _Failed;
        private bool _flagFailed;

        /// <summary>
        /// Whether Failed is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Failed was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeFailed()
        {
            return _flagFailed;
        }
        /// <summary>
        /// The number of mails sent
        /// </summary>
        [DataMember(Name = "total", EmitDefaultValue = true)]
        public int? Total
        {
            get{ return _Total;}
            set
            {
                _Total = value;
                _flagTotal = true;
            }
        }
        private int? _Total;
        private bool _flagTotal;

        /// <summary>
        /// Whether Total is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Total was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTotal()
        {
            return _flagTotal;
        }
        /// <summary>
        /// The number of mails that succeeded
        /// </summary>
        [DataMember(Name = "totalSucceeded", EmitDefaultValue = true)]
        public int? TotalSucceeded
        {
            get{ return _TotalSucceeded;}
            set
            {
                _TotalSucceeded = value;
                _flagTotalSucceeded = true;
            }
        }
        private int? _TotalSucceeded;
        private bool _flagTotalSucceeded;

        /// <summary>
        /// Whether TotalSucceeded is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when TotalSucceeded was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTotalSucceeded()
        {
            return _flagTotalSucceeded;
        }
        /// <summary>
        /// The number of mails that failed
        /// </summary>
        [DataMember(Name = "totalFailed", EmitDefaultValue = true)]
        public int? TotalFailed
        {
            get{ return _TotalFailed;}
            set
            {
                _TotalFailed = value;
                _flagTotalFailed = true;
            }
        }
        private int? _TotalFailed;
        private bool _flagTotalFailed;

        /// <summary>
        /// Whether TotalFailed is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when TotalFailed was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTotalFailed()
        {
            return _flagTotalFailed;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NotificationReportPayload {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  Failed: ").Append(Failed).Append("\n");
            sb.Append("  Total: ").Append(Total).Append("\n");
            sb.Append("  TotalSucceeded: ").Append(TotalSucceeded).Append("\n");
            sb.Append("  TotalFailed: ").Append(TotalFailed).Append("\n");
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
