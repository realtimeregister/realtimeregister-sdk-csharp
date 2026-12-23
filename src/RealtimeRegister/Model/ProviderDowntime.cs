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
    /// A scheduled provider downtime window
    /// </summary>
    [DataContract(Name = "ProviderDowntime")]
    public partial class ProviderDowntime : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderDowntime" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ProviderDowntime() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderDowntime" /> class.
        /// </summary>
        /// <param name="id">The downtime ID (required).</param>
        /// <param name="provider">The provider the downtime applies to (required).</param>
        /// <param name="startDate">The start date of the downtime (required).</param>
        /// <param name="endDate">The end date of the downtime (required).</param>
        /// <param name="reason">Reason of downtime.</param>
        public ProviderDowntime(
            long id,
            Provider provider,
            DateTime startDate,
            DateTime endDate,
            string? reason = default)
        {
            this._Id = id;
            this._flagId = true;
            // to ensure "provider" is required (not null)
            if (provider == null)
            {
                throw new ArgumentNullException(nameof(provider), "ProviderDowntime requires provider");
            }
            this._Provider = provider;
            this._flagProvider = true;
            this._StartDate = startDate;
            this._flagStartDate = true;
            this._EndDate = endDate;
            this._flagEndDate = true;
            this._Reason = reason;
            if (this.Reason != null)
            {
                this._flagReason = true;
            }
        }

        /// <summary>
        /// The downtime ID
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
        /// The provider the downtime applies to
        /// </summary>
        [DataMember(Name = "provider", IsRequired = true, EmitDefaultValue = true)]
        public Provider Provider
        {
            get{ return _Provider;}
            set
            {
                _Provider = value;
                _flagProvider = true;
            }
        }
        private Provider _Provider;
        private bool _flagProvider;

        /// <summary>
        /// Whether Provider is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Provider was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProvider()
        {
            return _flagProvider;
        }
        /// <summary>
        /// The start date of the downtime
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
        /// The end date of the downtime
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "endDate", IsRequired = true, EmitDefaultValue = true)]
        public DateTime EndDate
        {
            get{ return _EndDate;}
            set
            {
                _EndDate = value;
                _flagEndDate = true;
            }
        }
        private DateTime _EndDate;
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
        /// Reason of downtime
        /// </summary>
        [DataMember(Name = "reason", EmitDefaultValue = false)]
        public string? Reason
        {
            get{ return _Reason;}
            set
            {
                _Reason = value;
                _flagReason = true;
            }
        }
        private string? _Reason;
        private bool _flagReason;

        /// <summary>
        /// Whether Reason is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Reason was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeReason()
        {
            return _flagReason;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ProviderDowntime {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Provider: ").Append(Provider).Append("\n");
            sb.Append("  StartDate: ").Append(StartDate).Append("\n");
            sb.Append("  EndDate: ").Append(EndDate).Append("\n");
            sb.Append("  Reason: ").Append(Reason).Append("\n");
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
