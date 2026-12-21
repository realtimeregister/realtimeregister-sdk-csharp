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
    /// A Domain Control Validation entry
    /// </summary>
    [DataContract(Name = "CertificateDcv")]
    public partial class CertificateDcv : IValidatableObject
    {

        /// <summary>
        /// The validation type used for this DCV entry
        /// </summary>

        [DataMember(Name = "type", IsRequired = true, EmitDefaultValue = true)]
        public DcvType Type
        {
            get{ return _Type;}
            set
            {
                _Type = value;
                _flagType = true;
            }
        }
        private DcvType _Type;
        private bool _flagType;

        /// <summary>
        /// Whether Type is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Type was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeType()
        {
            return _flagType;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="CertificateDcv" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CertificateDcv() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CertificateDcv" /> class.
        /// </summary>
        /// <param name="commonName">The common name for this DCV entry (required).</param>
        /// <param name="type">The validation type used for this DCV entry (required).</param>
        /// <param name="email">The email address for this DCV entry, required if "type" is set to "EMAIL".</param>
        public CertificateDcv(
            string commonName,
            DcvType type,
            string? email = default)
        {
            // to ensure "commonName" is required (not null)
            if (commonName == null)
            {
                throw new ArgumentNullException(nameof(commonName), "CertificateDcv requires commonName");
            }
            this._CommonName = commonName;
            this._flagCommonName = true;
            this._Type = type;
            this._flagType = true;
            this._Email = email;
            if (this.Email != null)
            {
                this._flagEmail = true;
            }
        }

        /// <summary>
        /// The common name for this DCV entry
        /// </summary>
        [DataMember(Name = "commonName", IsRequired = true, EmitDefaultValue = true)]
        public string CommonName
        {
            get{ return _CommonName;}
            set
            {
                _CommonName = value;
                _flagCommonName = true;
            }
        }
        private string _CommonName;
        private bool _flagCommonName;

        /// <summary>
        /// Whether CommonName is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when CommonName was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCommonName()
        {
            return _flagCommonName;
        }
        /// <summary>
        /// The email address for this DCV entry, required if "type" is set to "EMAIL"
        /// </summary>
        [DataMember(Name = "email", EmitDefaultValue = false)]
        public string? Email
        {
            get{ return _Email;}
            set
            {
                _Email = value;
                _flagEmail = true;
            }
        }
        private string? _Email;
        private bool _flagEmail;

        /// <summary>
        /// Whether Email is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Email was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeEmail()
        {
            return _flagEmail;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CertificateDcv {\n");
            sb.Append("  CommonName: ").Append(CommonName).Append("\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Email: ").Append(Email).Append("\n");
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
            // CommonName (string) maxLength
            if (this.CommonName != null && this.CommonName.Length > 255)
            {
                yield return new ValidationResult("Invalid value for CommonName, length must be less than 255.", new [] { "CommonName" });
            }

            // CommonName (string) minLength
            if (this.CommonName != null && this.CommonName.Length < 4)
            {
                yield return new ValidationResult("Invalid value for CommonName, length must be greater than 4.", new [] { "CommonName" });
            }

            // Email (string) maxLength
            if (this.Email != null && this.Email.Length > 255)
            {
                yield return new ValidationResult("Invalid value for Email, length must be less than 255.", new [] { "Email" });
            }

            // Email (string) minLength
            if (this.Email != null && this.Email.Length < 6)
            {
                yield return new ValidationResult("Invalid value for Email, length must be greater than 6.", new [] { "Email" });
            }

            yield break;
        }
    }

}
