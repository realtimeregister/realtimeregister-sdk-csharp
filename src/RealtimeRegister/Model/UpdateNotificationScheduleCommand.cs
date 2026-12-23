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
    /// The command of a notificationSchedule update process.
    /// </summary>
    [DataContract(Name = "UpdateNotificationScheduleCommand")]
    public partial class UpdateNotificationScheduleCommand : IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Schedule
        /// </summary>

        [DataMember(Name = "schedule", EmitDefaultValue = true)]
        public NotificationSchedule? Schedule
        {
            get{ return _Schedule;}
            set
            {
                _Schedule = value;
                _flagSchedule = true;
            }
        }
        private NotificationSchedule? _Schedule;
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
        /// Initializes a new instance of the <see cref="UpdateNotificationScheduleCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected UpdateNotificationScheduleCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateNotificationScheduleCommand" /> class.
        /// </summary>
        /// <param name="id">id (required).</param>
        /// <param name="schedule">schedule.</param>
        /// <param name="periodStartOffset">The offset of the period start date, in days.</param>
        /// <param name="periodEndOffset">The offset of the period end date, in days.</param>
        public UpdateNotificationScheduleCommand(
            long id,
            NotificationSchedule? schedule = default,
            int? periodStartOffset = default,
            int? periodEndOffset = default)
        {
            this._Id = id;
            this._flagId = true;
            if (schedule != null)
            {
                this._Schedule = schedule.Value;
                this._flagSchedule = true;
            }
            if (periodStartOffset != null)
            {
                this._PeriodStartOffset = periodStartOffset.Value;
                this._flagPeriodStartOffset = true;
            }
            if (periodEndOffset != null)
            {
                this._PeriodEndOffset = periodEndOffset.Value;
                this._flagPeriodEndOffset = true;
            }
        }

        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        public long Id
        {
            get{ return _Id;}
            set
            {
                _Id = value;
                _flagId = true;
            }
        }
        private long _Id;
        private bool _flagId;

        /// <summary>
        /// Whether Id is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Id was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeId()
        {
            return _flagId;
        }
        /// <summary>
        /// The offset of the period start date, in days
        /// </summary>
        [DataMember(Name = "periodStartOffset", EmitDefaultValue = true)]
        public int? PeriodStartOffset
        {
            get{ return _PeriodStartOffset;}
            set
            {
                _PeriodStartOffset = value;
                _flagPeriodStartOffset = true;
            }
        }
        private int? _PeriodStartOffset;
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
        [DataMember(Name = "periodEndOffset", EmitDefaultValue = true)]
        public int? PeriodEndOffset
        {
            get{ return _PeriodEndOffset;}
            set
            {
                _PeriodEndOffset = value;
                _flagPeriodEndOffset = true;
            }
        }
        private int? _PeriodEndOffset;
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
            sb.Append("class UpdateNotificationScheduleCommand {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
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
