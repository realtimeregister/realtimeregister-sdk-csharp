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
    /// A log message recorded while the process ran
    /// </summary>
    [DataContract(Name = "ProcessLog")]
    public partial class ProcessLog : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProcessLog" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ProcessLog() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ProcessLog" /> class.
        /// </summary>
        /// <param name="date">The date the message was logged (required).</param>
        /// <param name="status">The status of the process at the time of the message (required).</param>
        /// <param name="message">The log message (required).</param>
        public ProcessLog(
            DateTime date,
            string status,
            string message)
        {
            this._Date = date;
            this._flagDate = true;
            // to ensure "status" is required (not null)
            if (status == null)
            {
                throw new ArgumentNullException(nameof(status), "ProcessLog requires status");
            }
            this._Status = status;
            this._flagStatus = true;
            // to ensure "message" is required (not null)
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message), "ProcessLog requires message");
            }
            this._Message = message;
            this._flagMessage = true;
        }

        /// <summary>
        /// The date the message was logged
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "date", IsRequired = true, EmitDefaultValue = true)]
        public DateTime Date
        {
            get{ return _Date;}
            set
            {
                _Date = value;
                _flagDate = true;
            }
        }
        private DateTime _Date;
        private bool _flagDate;

        /// <summary>
        /// Whether Date is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Date was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDate()
        {
            return _flagDate;
        }
        /// <summary>
        /// The status of the process at the time of the message
        /// </summary>
        [DataMember(Name = "status", IsRequired = true, EmitDefaultValue = true)]
        public string Status
        {
            get{ return _Status;}
            set
            {
                _Status = value;
                _flagStatus = true;
            }
        }
        private string _Status;
        private bool _flagStatus;

        /// <summary>
        /// Whether Status is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Status was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeStatus()
        {
            return _flagStatus;
        }
        /// <summary>
        /// The log message
        /// </summary>
        [DataMember(Name = "message", IsRequired = true, EmitDefaultValue = true)]
        public string Message
        {
            get{ return _Message;}
            set
            {
                _Message = value;
                _flagMessage = true;
            }
        }
        private string _Message;
        private bool _flagMessage;

        /// <summary>
        /// Whether Message is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Message was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMessage()
        {
            return _flagMessage;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ProcessLog {\n");
            sb.Append("  Date: ").Append(Date).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  Message: ").Append(Message).Append("\n");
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
