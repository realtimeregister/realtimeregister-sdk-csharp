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
    /// The command of a notificationSchedule create process.
    /// </summary>
    [DataContract(Name = "CreateNotificationScheduleCommand")]
    public partial class CreateNotificationScheduleCommand : IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Schedule
        /// </summary>

        [DataMember(Name = "schedule", IsRequired = true, EmitDefaultValue = true)]
        public NotificationSchedule Schedule
        {
            get{ return _Schedule;}
            set
            {
                _Schedule = value;
                _flagSchedule = true;
            }
        }
        private NotificationSchedule _Schedule;
        private bool _flagSchedule;

        /// <summary>
        /// Whether Schedule is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Schedule was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeSchedule()
        {
            return _flagSchedule;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateNotificationScheduleCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CreateNotificationScheduleCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateNotificationScheduleCommand" /> class.
        /// </summary>
        /// <param name="eventType">eventType (required).</param>
        /// <param name="schedule">schedule (required).</param>
        /// <param name="periodStartOffset">The offset of the period start date, in days (required).</param>
        /// <param name="periodEndOffset">The offset of the period end date, in days (required).</param>
        public CreateNotificationScheduleCommand(
            string eventType,
            NotificationSchedule schedule,
            int periodStartOffset,
            int periodEndOffset)
        {
            // to ensure "eventType" is required (not null)
            if (eventType == null)
            {
                throw new ArgumentNullException(nameof(eventType), "CreateNotificationScheduleCommand requires eventType");
            }
            this._EventType = eventType;
            this._flagEventType = true;
            this._Schedule = schedule;
            this._flagSchedule = true;
            this._PeriodStartOffset = periodStartOffset;
            this._flagPeriodStartOffset = true;
            this._PeriodEndOffset = periodEndOffset;
            this._flagPeriodEndOffset = true;
        }

        /// <summary>
        /// Gets or Sets EventType
        /// </summary>
        [DataMember(Name = "eventType", IsRequired = true, EmitDefaultValue = true)]
        public string EventType
        {
            get{ return _EventType;}
            set
            {
                _EventType = value;
                _flagEventType = true;
            }
        }
        private string _EventType;
        private bool _flagEventType;

        /// <summary>
        /// Whether EventType is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when EventType was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeEventType()
        {
            return _flagEventType;
        }
        /// <summary>
        /// The offset of the period start date, in days
        /// </summary>
        [DataMember(Name = "periodStartOffset", IsRequired = true, EmitDefaultValue = true)]
        public int PeriodStartOffset
        {
            get{ return _PeriodStartOffset;}
            set
            {
                _PeriodStartOffset = value;
                _flagPeriodStartOffset = true;
            }
        }
        private int _PeriodStartOffset;
        private bool _flagPeriodStartOffset;

        /// <summary>
        /// Whether PeriodStartOffset is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PeriodStartOffset was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePeriodStartOffset()
        {
            return _flagPeriodStartOffset;
        }
        /// <summary>
        /// The offset of the period end date, in days
        /// </summary>
        [DataMember(Name = "periodEndOffset", IsRequired = true, EmitDefaultValue = true)]
        public int PeriodEndOffset
        {
            get{ return _PeriodEndOffset;}
            set
            {
                _PeriodEndOffset = value;
                _flagPeriodEndOffset = true;
            }
        }
        private int _PeriodEndOffset;
        private bool _flagPeriodEndOffset;

        /// <summary>
        /// Whether PeriodEndOffset is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PeriodEndOffset was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePeriodEndOffset()
        {
            return _flagPeriodEndOffset;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreateNotificationScheduleCommand {\n");
            sb.Append("  EventType: ").Append(EventType).Append("\n");
            sb.Append("  Schedule: ").Append(Schedule).Append("\n");
            sb.Append("  PeriodStartOffset: ").Append(PeriodStartOffset).Append("\n");
            sb.Append("  PeriodEndOffset: ").Append(PeriodEndOffset).Append("\n");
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
            // PeriodStartOffset (int) maximum
            if (this.PeriodStartOffset > (int)90)
            {
                yield return new ValidationResult("Invalid value for PeriodStartOffset, must be a value less than or equal to 90.", new [] { "PeriodStartOffset" });
            }

            // PeriodStartOffset (int) minimum
            if (this.PeriodStartOffset < (int)0)
            {
                yield return new ValidationResult("Invalid value for PeriodStartOffset, must be a value greater than or equal to 0.", new [] { "PeriodStartOffset" });
            }

            // PeriodEndOffset (int) maximum
            if (this.PeriodEndOffset > (int)90)
            {
                yield return new ValidationResult("Invalid value for PeriodEndOffset, must be a value less than or equal to 90.", new [] { "PeriodEndOffset" });
            }

            // PeriodEndOffset (int) minimum
            if (this.PeriodEndOffset < (int)1)
            {
                yield return new ValidationResult("Invalid value for PeriodEndOffset, must be a value greater than or equal to 1.", new [] { "PeriodEndOffset" });
            }

            yield break;
        }
    }

}
