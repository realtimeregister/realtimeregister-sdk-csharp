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
    /// The settings for webhook notifications
    /// </summary>
    [DataContract(Name = "WebhookSettings")]
    public partial class WebhookSettings : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookSettings" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected WebhookSettings() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookSettings" /> class.
        /// </summary>
        /// <param name="hmacKey">Whether an HMAC key has been generated (required).</param>
        /// <param name="username">The username for authenticating webhook requests.</param>
        /// <param name="password">The password for authenticating webhook requests.</param>
        public WebhookSettings(
            bool hmacKey,
            string? username = default,
            string? password = default)
        {
            this._HmacKey = hmacKey;
            this._flagHmacKey = true;
            this._Username = username;
            if (this.Username != null)
            {
                this._flagUsername = true;
            }
            this._Password = password;
            if (this.Password != null)
            {
                this._flagPassword = true;
            }
        }

        /// <summary>
        /// Whether an HMAC key has been generated
        /// </summary>
        [DataMember(Name = "hmacKey", IsRequired = true, EmitDefaultValue = true)]
        public bool HmacKey
        {
            get{ return _HmacKey;}
            set
            {
                _HmacKey = value;
                _flagHmacKey = true;
            }
        }
        private bool _HmacKey;
        private bool _flagHmacKey;

        /// <summary>
        /// Whether HmacKey is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when HmacKey was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeHmacKey()
        {
            return _flagHmacKey;
        }
        /// <summary>
        /// The username for authenticating webhook requests
        /// </summary>
        [DataMember(Name = "username", EmitDefaultValue = false)]
        public string? Username
        {
            get{ return _Username;}
            set
            {
                _Username = value;
                _flagUsername = true;
            }
        }
        private string? _Username;
        private bool _flagUsername;

        /// <summary>
        /// Whether Username is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Username was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeUsername()
        {
            return _flagUsername;
        }
        /// <summary>
        /// The password for authenticating webhook requests
        /// </summary>
        [DataMember(Name = "password", EmitDefaultValue = false)]
        public string? Password
        {
            get{ return _Password;}
            set
            {
                _Password = value;
                _flagPassword = true;
            }
        }
        private string? _Password;
        private bool _flagPassword;

        /// <summary>
        /// Whether Password is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Password was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePassword()
        {
            return _flagPassword;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class WebhookSettings {\n");
            sb.Append("  HmacKey: ").Append(HmacKey).Append("\n");
            sb.Append("  Username: ").Append(Username).Append("\n");
            sb.Append("  Password: ").Append(Password).Append("\n");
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
