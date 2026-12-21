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
    /// The payload of a DnsZoneNotification
    /// </summary>
    [DataContract(Name = "DnsZoneNotificationPayload")]
    public partial class DnsZoneNotificationPayload : NotificationPayload, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DnsZoneNotificationPayload" /> class.
        /// </summary>
        /// <param name="keyData">The DNSSEC key data of the zone.</param>
        /// <param name="data">Additional data of the notification, by name.</param>
        public DnsZoneNotificationPayload(
            List<KeyData>? keyData = default,
            Dictionary<string, string>? data = default) : base(
            data: data)
        {
            this._KeyData = keyData;
            if (this.KeyData != null)
            {
                this._flagKeyData = true;
            }
        }

        /// <summary>
        /// The DNSSEC key data of the zone
        /// </summary>
        [DataMember(Name = "keyData", EmitDefaultValue = false)]
        public List<KeyData>? KeyData
        {
            get{ return _KeyData;}
            set
            {
                _KeyData = value;
                _flagKeyData = true;
            }
        }
        private List<KeyData>? _KeyData;
        private bool _flagKeyData;

        /// <summary>
        /// Whether KeyData is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when KeyData was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeKeyData()
        {
            return _flagKeyData;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class DnsZoneNotificationPayload {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  KeyData: ").Append(KeyData).Append("\n");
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
