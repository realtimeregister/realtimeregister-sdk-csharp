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
    /// Command to revoke a certificate.
    /// </summary>
    [DataContract(Name = "RevokeCertificateCommand")]
    public partial class RevokeCertificateCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RevokeCertificateCommand" /> class.
        /// </summary>
        /// <param name="billables">Acknowledgment of billables for this request.</param>
        /// <param name="reason">The reason the certificate is being revoked.</param>
        public RevokeCertificateCommand(
            List<CommandBillable>? billables = default,
            string? reason = default)
        {
            this._Billables = billables;
            if (this.Billables != null)
            {
                this._flagBillables = true;
            }
            this._Reason = reason;
            if (this.Reason != null)
            {
                this._flagReason = true;
            }
        }

        /// <summary>
        /// Acknowledgment of billables for this request
        /// </summary>
        [DataMember(Name = "billables", EmitDefaultValue = false)]
        public List<CommandBillable>? Billables
        {
            get{ return _Billables;}
            set
            {
                _Billables = value;
                _flagBillables = true;
            }
        }
        private List<CommandBillable>? _Billables;
        private bool _flagBillables;

        /// <summary>
        /// Whether Billables is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Billables was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeBillables()
        {
            return _flagBillables;
        }
        /// <summary>
        /// The reason the certificate is being revoked
        /// </summary>
        [DataMember(Name = "reason", EmitDefaultValue = false)]
        public string? Reason
        {
            get{ return _Reason;}
            set
            {
                _Reason = value;
                _flagReason = true;
            }
        }
        private string? _Reason;
        private bool _flagReason;

        /// <summary>
        /// Whether Reason is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Reason was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeReason()
        {
            return _flagReason;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RevokeCertificateCommand {\n");
            sb.Append("  Billables: ").Append(Billables).Append("\n");
            sb.Append("  Reason: ").Append(Reason).Append("\n");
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
