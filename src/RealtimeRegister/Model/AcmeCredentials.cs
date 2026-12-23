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
    /// The ACME external account binding credentials
    /// </summary>
    [DataContract(Name = "AcmeCredentials")]
    public partial class AcmeCredentials : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AcmeCredentials" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AcmeCredentials() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AcmeCredentials" /> class.
        /// </summary>
        /// <param name="id">The ID of the subscription, only returned when the subscription is created.</param>
        /// <param name="directoryUrl">The ACME directory URL (required).</param>
        /// <param name="accountKey">Key identifier for the external account binding. Securely store this credential, it is only returned in this call. (required).</param>
        /// <param name="hmacKey">HMAC key for the external account binding. Securely store this credential, it is only returned in this call. (required).</param>
        public AcmeCredentials(
            string directoryUrl,
            string accountKey,
            string hmacKey,
            long? id = default)
        {
            // to ensure "directoryUrl" is required (not null)
            if (directoryUrl == null)
            {
                throw new ArgumentNullException(nameof(directoryUrl), "AcmeCredentials requires directoryUrl");
            }
            this._DirectoryUrl = directoryUrl;
            this._flagDirectoryUrl = true;
            // to ensure "accountKey" is required (not null)
            if (accountKey == null)
            {
                throw new ArgumentNullException(nameof(accountKey), "AcmeCredentials requires accountKey");
            }
            this._AccountKey = accountKey;
            this._flagAccountKey = true;
            // to ensure "hmacKey" is required (not null)
            if (hmacKey == null)
            {
                throw new ArgumentNullException(nameof(hmacKey), "AcmeCredentials requires hmacKey");
            }
            this._HmacKey = hmacKey;
            this._flagHmacKey = true;
            if (id != null)
            {
                this._Id = id.Value;
                this._flagId = true;
            }
        }

        /// <summary>
        /// The ID of the subscription, only returned when the subscription is created
        /// </summary>
        [DataMember(Name = "id", EmitDefaultValue = true)]
        public long? Id
        {
            get{ return _Id;}
            set
            {
                _Id = value;
                _flagId = true;
            }
        }
        private long? _Id;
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
        /// The ACME directory URL
        /// </summary>
        [DataMember(Name = "directoryUrl", IsRequired = true, EmitDefaultValue = true)]
        public string DirectoryUrl
        {
            get{ return _DirectoryUrl;}
            set
            {
                _DirectoryUrl = value;
                _flagDirectoryUrl = true;
            }
        }
        private string _DirectoryUrl;
        private bool _flagDirectoryUrl;

        /// <summary>
        /// Whether DirectoryUrl is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DirectoryUrl was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDirectoryUrl()
        {
            return _flagDirectoryUrl;
        }
        /// <summary>
        /// Key identifier for the external account binding. Securely store this credential, it is only returned in this call.
        /// </summary>
        [DataMember(Name = "accountKey", IsRequired = true, EmitDefaultValue = true)]
        public string AccountKey
        {
            get{ return _AccountKey;}
            set
            {
                _AccountKey = value;
                _flagAccountKey = true;
            }
        }
        private string _AccountKey;
        private bool _flagAccountKey;

        /// <summary>
        /// Whether AccountKey is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AccountKey was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAccountKey()
        {
            return _flagAccountKey;
        }
        /// <summary>
        /// HMAC key for the external account binding. Securely store this credential, it is only returned in this call.
        /// </summary>
        [DataMember(Name = "hmacKey", IsRequired = true, EmitDefaultValue = true)]
        public string HmacKey
        {
            get{ return _HmacKey;}
            set
            {
                _HmacKey = value;
                _flagHmacKey = true;
            }
        }
        private string _HmacKey;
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class AcmeCredentials {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  DirectoryUrl: ").Append(DirectoryUrl).Append("\n");
            sb.Append("  AccountKey: ").Append(AccountKey).Append("\n");
            sb.Append("  HmacKey: ").Append(HmacKey).Append("\n");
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
