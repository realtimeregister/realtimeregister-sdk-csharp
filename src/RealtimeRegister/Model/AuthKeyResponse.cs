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
    /// An authentication key for immediate certificate issuance.
    /// </summary>
    [DataContract(Name = "AuthKeyResponse")]
    public partial class AuthKeyResponse : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AuthKeyResponse" /> class.
        /// </summary>
        /// <param name="authKey">authKey.</param>
        /// <param name="validity">validity.</param>
        public AuthKeyResponse(
            string? authKey = default,
            DateTime? validity = default)
        {
            this._AuthKey = authKey;
            if (this.AuthKey != null)
            {
                this._flagAuthKey = true;
            }
            if (validity != null)
            {
                this._Validity = validity.Value;
                this._flagValidity = true;
            }
        }

        /// <summary>
        /// Gets or Sets AuthKey
        /// </summary>
        [DataMember(Name = "authKey", EmitDefaultValue = false)]
        public string? AuthKey
        {
            get{ return _AuthKey;}
            set
            {
                _AuthKey = value;
                _flagAuthKey = true;
            }
        }
        private string? _AuthKey;
        private bool _flagAuthKey;

        /// <summary>
        /// Whether AuthKey is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AuthKey was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAuthKey()
        {
            return _flagAuthKey;
        }
        /// <summary>
        /// Gets or Sets Validity
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "validity", EmitDefaultValue = true)]
        public DateTime? Validity
        {
            get{ return _Validity;}
            set
            {
                _Validity = value;
                _flagValidity = true;
            }
        }
        private DateTime? _Validity;
        private bool _flagValidity;

        /// <summary>
        /// Whether Validity is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Validity was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeValidity()
        {
            return _flagValidity;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class AuthKeyResponse {\n");
            sb.Append("  AuthKey: ").Append(AuthKey).Append("\n");
            sb.Append("  Validity: ").Append(Validity).Append("\n");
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
