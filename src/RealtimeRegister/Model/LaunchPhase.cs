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
    /// A launch phase available for the TLD
    /// </summary>
    [DataContract(Name = "LaunchPhase")]
    public partial class LaunchPhase : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LaunchPhase" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected LaunchPhase() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="LaunchPhase" /> class.
        /// </summary>
        /// <param name="phase">Name of the launch phase (required).</param>
        /// <param name="startDate">The date the launch phase starts (required).</param>
        /// <param name="endDate">The date the launch phase ends.</param>
        public LaunchPhase(
            string phase,
            DateTime startDate,
            DateTime? endDate = default)
        {
            // to ensure "phase" is required (not null)
            if (phase == null)
            {
                throw new ArgumentNullException(nameof(phase), "LaunchPhase requires phase");
            }
            this._Phase = phase;
            this._flagPhase = true;
            this._StartDate = startDate;
            this._flagStartDate = true;
            if (endDate != null)
            {
                this._EndDate = endDate.Value;
                this._flagEndDate = true;
            }
        }

        /// <summary>
        /// Name of the launch phase
        /// </summary>
        [DataMember(Name = "phase", IsRequired = true, EmitDefaultValue = true)]
        public string Phase
        {
            get{ return _Phase;}
            set
            {
                _Phase = value;
                _flagPhase = true;
            }
        }
        private string _Phase;
        private bool _flagPhase;

        /// <summary>
        /// Whether Phase is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Phase was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePhase()
        {
            return _flagPhase;
        }
        /// <summary>
        /// The date the launch phase starts
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "startDate", IsRequired = true, EmitDefaultValue = true)]
        public DateTime StartDate
        {
            get{ return _StartDate;}
            set
            {
                _StartDate = value;
                _flagStartDate = true;
            }
        }
        private DateTime _StartDate;
        private bool _flagStartDate;

        /// <summary>
        /// Whether StartDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when StartDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeStartDate()
        {
            return _flagStartDate;
        }
        /// <summary>
        /// The date the launch phase ends
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "endDate", EmitDefaultValue = true)]
        public DateTime? EndDate
        {
            get{ return _EndDate;}
            set
            {
                _EndDate = value;
                _flagEndDate = true;
            }
        }
        private DateTime? _EndDate;
        private bool _flagEndDate;

        /// <summary>
        /// Whether EndDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when EndDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeEndDate()
        {
            return _flagEndDate;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class LaunchPhase {\n");
            sb.Append("  Phase: ").Append(Phase).Append("\n");
            sb.Append("  StartDate: ").Append(StartDate).Append("\n");
            sb.Append("  EndDate: ").Append(EndDate).Append("\n");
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
