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
    /// CreateNotificationRuleCommandMethod
    /// </summary>
    [DataContract(Name = "CreateNotificationRuleCommandMethod")]
    public partial class CreateNotificationRuleCommandMethod : IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Method
        /// </summary>

        [DataMember(Name = "method", IsRequired = true, EmitDefaultValue = true)]
        public NotificationRuleMethod Method
        {
            get{ return _Method;}
            set
            {
                _Method = value;
                _flagMethod = true;
            }
        }
        private NotificationRuleMethod _Method;
        private bool _flagMethod;

        /// <summary>
        /// Whether Method is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Method was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMethod()
        {
            return _flagMethod;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateNotificationRuleCommandMethod" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CreateNotificationRuleCommandMethod() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateNotificationRuleCommandMethod" /> class.
        /// </summary>
        /// <param name="method">method (required).</param>
        /// <param name="recipients">recipients.</param>
        /// <param name="webhookUrl">webhookUrl.</param>
        public CreateNotificationRuleCommandMethod(
            NotificationRuleMethod method,
            List<string>? recipients = default,
            string? webhookUrl = default)
        {
            this._Method = method;
            this._flagMethod = true;
            this._Recipients = recipients;
            if (this.Recipients != null)
            {
                this._flagRecipients = true;
            }
            this._WebhookUrl = webhookUrl;
            if (this.WebhookUrl != null)
            {
                this._flagWebhookUrl = true;
            }
        }

        /// <summary>
        /// Gets or Sets Recipients
        /// </summary>
        [DataMember(Name = "recipients", EmitDefaultValue = false)]
        public List<string>? Recipients
        {
            get{ return _Recipients;}
            set
            {
                _Recipients = value;
                _flagRecipients = true;
            }
        }
        private List<string>? _Recipients;
        private bool _flagRecipients;

        /// <summary>
        /// Whether Recipients is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Recipients was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRecipients()
        {
            return _flagRecipients;
        }
        /// <summary>
        /// Gets or Sets WebhookUrl
        /// </summary>
        [DataMember(Name = "webhookUrl", EmitDefaultValue = false)]
        public string? WebhookUrl
        {
            get{ return _WebhookUrl;}
            set
            {
                _WebhookUrl = value;
                _flagWebhookUrl = true;
            }
        }
        private string? _WebhookUrl;
        private bool _flagWebhookUrl;

        /// <summary>
        /// Whether WebhookUrl is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when WebhookUrl was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeWebhookUrl()
        {
            return _flagWebhookUrl;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreateNotificationRuleCommandMethod {\n");
            sb.Append("  Method: ").Append(Method).Append("\n");
            sb.Append("  Recipients: ").Append(Recipients).Append("\n");
            sb.Append("  WebhookUrl: ").Append(WebhookUrl).Append("\n");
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
