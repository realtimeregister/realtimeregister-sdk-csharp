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
    /// Command to reset a SiteLock account password.
    /// </summary>
    [DataContract(Name = "ResetSiteLockAccountPasswordCommand")]
    public partial class ResetSiteLockAccountPasswordCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ResetSiteLockAccountPasswordCommand" /> class.
        /// </summary>
        /// <param name="password">The new password, required. It may contain letters A-Z (both upper and lower case), numbers 0-9 and the special characters @#$&amp;+=!_-.*&lt;&gt;;[]{}\|.</param>
        public ResetSiteLockAccountPasswordCommand(
            string? password = default)
        {
            this._Password = password;
            if (this.Password != null)
            {
                this._flagPassword = true;
            }
        }

        /// <summary>
        /// The new password, required. It may contain letters A-Z (both upper and lower case), numbers 0-9 and the special characters @#$&amp;+=!_-.*&lt;&gt;;[]{}\|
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
            sb.Append("class ResetSiteLockAccountPasswordCommand {\n");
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
            // Password (string) maxLength
            if (this.Password != null && this.Password.Length > 64)
            {
                yield return new ValidationResult("Invalid value for Password, length must be less than 64.", new [] { "Password" });
            }

            // Password (string) minLength
            if (this.Password != null && this.Password.Length < 8)
            {
                yield return new ValidationResult("Invalid value for Password, length must be greater than 8.", new [] { "Password" });
            }

            yield break;
        }
    }

}
