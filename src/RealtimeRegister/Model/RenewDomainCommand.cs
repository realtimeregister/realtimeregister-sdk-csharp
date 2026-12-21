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
    /// Command to renew a domain.
    /// </summary>
    [DataContract(Name = "RenewDomainCommand")]
    public partial class RenewDomainCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RenewDomainCommand" /> class.
        /// </summary>
        /// <param name="billables">Acknowledgment of billables for this request.</param>
        /// <param name="period">The period the domain has to be renewed for in months, if not specified the minimum renew length for the TLD will be used.</param>
        /// <param name="expiryDate">The expiry date of the domain before the processing of the renew command. This optional field serves to prevent duplicate renews when reattempting a renew..</param>
        public RenewDomainCommand(
            List<CommandBillable>? billables = default,
            int? period = default,
            DateTime? expiryDate = default)
        {
            this._Billables = billables;
            if (this.Billables != null)
            {
                this._flagBillables = true;
            }
            if (period != null)
            {
                this._Period = period.Value;
                this._flagPeriod = true;
            }
            if (expiryDate != null)
            {
                this._ExpiryDate = expiryDate.Value;
                this._flagExpiryDate = true;
            }
        }

        /// <summary>
        /// Acknowledgment of billables for this request
        /// </summary>
        [DataMember(Name = "billables", EmitDefaultValue = false)]
        public List<CommandBillable>? Billables
        {
            get{ return _Billables;}
            set
            {
                _Billables = value;
                _flagBillables = true;
            }
        }
        private List<CommandBillable>? _Billables;
        private bool _flagBillables;

        /// <summary>
        /// Whether Billables is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Billables was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeBillables()
        {
            return _flagBillables;
        }
        /// <summary>
        /// The period the domain has to be renewed for in months, if not specified the minimum renew length for the TLD will be used
        /// </summary>
        [DataMember(Name = "period", EmitDefaultValue = true)]
        public int? Period
        {
            get{ return _Period;}
            set
            {
                _Period = value;
                _flagPeriod = true;
            }
        }
        private int? _Period;
        private bool _flagPeriod;

        /// <summary>
        /// Whether Period is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Period was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePeriod()
        {
            return _flagPeriod;
        }
        /// <summary>
        /// The expiry date of the domain before the processing of the renew command. This optional field serves to prevent duplicate renews when reattempting a renew.
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "expiryDate", EmitDefaultValue = true)]
        public DateTime? ExpiryDate
        {
            get{ return _ExpiryDate;}
            set
            {
                _ExpiryDate = value;
                _flagExpiryDate = true;
            }
        }
        private DateTime? _ExpiryDate;
        private bool _flagExpiryDate;

        /// <summary>
        /// Whether ExpiryDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ExpiryDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeExpiryDate()
        {
            return _flagExpiryDate;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RenewDomainCommand {\n");
            sb.Append("  Billables: ").Append(Billables).Append("\n");
            sb.Append("  Period: ").Append(Period).Append("\n");
            sb.Append("  ExpiryDate: ").Append(ExpiryDate).Append("\n");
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
            // Period (int) minimum
            if (this.Period < (int)1)
            {
                yield return new ValidationResult("Invalid value for Period, must be a value greater than or equal to 1.", new [] { "Period" });
            }

            yield break;
        }
    }

}
