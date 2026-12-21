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
    /// Command to resend the domain control validation of a certificate request process.
    /// </summary>
    [DataContract(Name = "ResendCertificateRequestCommand")]
    public partial class ResendCertificateRequestCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ResendCertificateRequestCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ResendCertificateRequestCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ResendCertificateRequestCommand" /> class.
        /// </summary>
        /// <param name="dcv">The domain control validation to use, one entry per common name to resend the validation for (required).</param>
        public ResendCertificateRequestCommand(
            List<CertificateDcv> dcv)
        {
            // to ensure "dcv" is required (not null)
            if (dcv == null)
            {
                throw new ArgumentNullException(nameof(dcv), "ResendCertificateRequestCommand requires dcv");
            }
            this._Dcv = dcv;
            this._flagDcv = true;
        }

        /// <summary>
        /// The domain control validation to use, one entry per common name to resend the validation for
        /// </summary>
        [DataMember(Name = "dcv", IsRequired = true, EmitDefaultValue = true)]
        public List<CertificateDcv> Dcv
        {
            get{ return _Dcv;}
            set
            {
                _Dcv = value;
                _flagDcv = true;
            }
        }
        private List<CertificateDcv> _Dcv;
        private bool _flagDcv;

        /// <summary>
        /// Whether Dcv is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Dcv was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDcv()
        {
            return _flagDcv;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ResendCertificateRequestCommand {\n");
            sb.Append("  Dcv: ").Append(Dcv).Append("\n");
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
