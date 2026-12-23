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
    /// The payload of a DomainNotification or TransferDomainNotification, and of a generic Notification with eventType UpdateCustomerEvent, UpdateUserEvent, UserPasswordResetEvent or UpdateContactEvent
    /// </summary>
    [DataContract(Name = "ChangeNotificationPayload")]
    public partial class ChangeNotificationPayload : NotificationPayload, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeNotificationPayload" /> class.
        /// </summary>
        /// <param name="changedPropertiesMap">The properties that changed, by name: an array of the old and the new value.</param>
        /// <param name="empty">Whether no property changed.</param>
        /// <param name="data">Additional data of the notification, by name.</param>
        public ChangeNotificationPayload(
            Dictionary<string, List<string>>? changedPropertiesMap = default,
            bool? empty = default,
            Dictionary<string, string>? data = default) : base(
            data: data)
        {
            this._ChangedPropertiesMap = changedPropertiesMap;
            if (this.ChangedPropertiesMap != null)
            {
                this._flagChangedPropertiesMap = true;
            }
            if (empty != null)
            {
                this._Empty = empty.Value;
                this._flagEmpty = true;
            }
        }

        /// <summary>
        /// The properties that changed, by name: an array of the old and the new value
        /// </summary>
        [DataMember(Name = "changedPropertiesMap", EmitDefaultValue = false)]
        public Dictionary<string, List<string>>? ChangedPropertiesMap
        {
            get{ return _ChangedPropertiesMap;}
            set
            {
                _ChangedPropertiesMap = value;
                _flagChangedPropertiesMap = true;
            }
        }
        private Dictionary<string, List<string>>? _ChangedPropertiesMap;
        private bool _flagChangedPropertiesMap;

        /// <summary>
        /// Whether ChangedPropertiesMap is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ChangedPropertiesMap was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeChangedPropertiesMap()
        {
            return _flagChangedPropertiesMap;
        }
        /// <summary>
        /// Whether no property changed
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
            sb.Append("class ChangeNotificationPayload {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  ChangedPropertiesMap: ").Append(ChangedPropertiesMap).Append("\n");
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
