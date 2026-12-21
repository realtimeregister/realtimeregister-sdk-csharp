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
    /// The payload of an AbuseDomainEvent: the abuse indicators found for the domain
    /// </summary>
    [DataContract(Name = "AbuseDomainNotificationPayload")]
    public partial class AbuseDomainNotificationPayload : NotificationPayload, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AbuseDomainNotificationPayload" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AbuseDomainNotificationPayload() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AbuseDomainNotificationPayload" /> class.
        /// </summary>
        /// <param name="indicators">The abuse indicators found for the domain (required).</param>
        /// <param name="data">Additional data of the notification, by name.</param>
        public AbuseDomainNotificationPayload(
            List<AbuseDomainNotificationIndicator> indicators,
            Dictionary<string, string>? data = default) : base(
            data: data)
        {
            // to ensure "indicators" is required (not null)
            if (indicators == null)
            {
                throw new ArgumentNullException(nameof(indicators), "AbuseDomainNotificationPayload requires indicators");
            }
            this._Indicators = indicators;
            this._flagIndicators = true;
        }

        /// <summary>
        /// The abuse indicators found for the domain
        /// </summary>
        [DataMember(Name = "indicators", IsRequired = true, EmitDefaultValue = true)]
        public List<AbuseDomainNotificationIndicator> Indicators
        {
            get{ return _Indicators;}
            set
            {
                _Indicators = value;
                _flagIndicators = true;
            }
        }
        private List<AbuseDomainNotificationIndicator> _Indicators;
        private bool _flagIndicators;

        /// <summary>
        /// Whether Indicators is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Indicators was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeIndicators()
        {
            return _flagIndicators;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class AbuseDomainNotificationPayload {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  Indicators: ").Append(Indicators).Append("\n");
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
