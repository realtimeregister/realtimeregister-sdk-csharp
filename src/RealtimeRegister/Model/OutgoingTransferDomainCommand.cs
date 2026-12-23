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
    /// The command of a domain outgoingTransfer process.
    /// </summary>
    [DataContract(Name = "OutgoingTransferDomainCommand")]
    public partial class OutgoingTransferDomainCommand : IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Status
        /// </summary>

        [DataMember(Name = "status", EmitDefaultValue = true)]
        public RegistryStatus? Status
        {
            get{ return _Status;}
            set
            {
                _Status = value;
                _flagStatus = true;
            }
        }
        private RegistryStatus? _Status;
        private bool _flagStatus;

        /// <summary>
        /// Whether Status is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Status was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeStatus()
        {
            return _flagStatus;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="OutgoingTransferDomainCommand" /> class.
        /// </summary>
        /// <param name="registrar">registrar.</param>
        /// <param name="requestDate">requestDate.</param>
        /// <param name="actionDate">actionDate.</param>
        /// <param name="expiryDate">expiryDate.</param>
        /// <param name="status">status.</param>
        public OutgoingTransferDomainCommand(
            string? registrar = default,
            DateTime? requestDate = default,
            DateTime? actionDate = default,
            DateTime? expiryDate = default,
            RegistryStatus? status = default)
        {
            this._Registrar = registrar;
            if (this.Registrar != null)
            {
                this._flagRegistrar = true;
            }
            if (requestDate != null)
            {
                this._RequestDate = requestDate.Value;
                this._flagRequestDate = true;
            }
            if (actionDate != null)
            {
                this._ActionDate = actionDate.Value;
                this._flagActionDate = true;
            }
            if (expiryDate != null)
            {
                this._ExpiryDate = expiryDate.Value;
                this._flagExpiryDate = true;
            }
            if (status != null)
            {
                this._Status = status.Value;
                this._flagStatus = true;
            }
        }

        /// <summary>
        /// Gets or Sets Registrar
        /// </summary>
        [DataMember(Name = "registrar", EmitDefaultValue = false)]
        public string? Registrar
        {
            get{ return _Registrar;}
            set
            {
                _Registrar = value;
                _flagRegistrar = true;
            }
        }
        private string? _Registrar;
        private bool _flagRegistrar;

        /// <summary>
        /// Whether Registrar is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Registrar was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistrar()
        {
            return _flagRegistrar;
        }
        /// <summary>
        /// Gets or Sets RequestDate
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "requestDate", EmitDefaultValue = true)]
        public DateTime? RequestDate
        {
            get{ return _RequestDate;}
            set
            {
                _RequestDate = value;
                _flagRequestDate = true;
            }
        }
        private DateTime? _RequestDate;
        private bool _flagRequestDate;

        /// <summary>
        /// Whether RequestDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RequestDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRequestDate()
        {
            return _flagRequestDate;
        }
        /// <summary>
        /// Gets or Sets ActionDate
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "actionDate", EmitDefaultValue = true)]
        public DateTime? ActionDate
        {
            get{ return _ActionDate;}
            set
            {
                _ActionDate = value;
                _flagActionDate = true;
            }
        }
        private DateTime? _ActionDate;
        private bool _flagActionDate;

        /// <summary>
        /// Whether ActionDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ActionDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeActionDate()
        {
            return _flagActionDate;
        }
        /// <summary>
        /// Gets or Sets ExpiryDate
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "expiryDate", EmitDefaultValue = true)]
        public DateTime? ExpiryDate
        {
            get{ return _ExpiryDate;}
            set
            {
                _ExpiryDate = value;
                _flagExpiryDate = true;
            }
        }
        private DateTime? _ExpiryDate;
        private bool _flagExpiryDate;

        /// <summary>
        /// Whether ExpiryDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ExpiryDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeExpiryDate()
        {
            return _flagExpiryDate;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class OutgoingTransferDomainCommand {\n");
            sb.Append("  Registrar: ").Append(Registrar).Append("\n");
            sb.Append("  RequestDate: ").Append(RequestDate).Append("\n");
            sb.Append("  ActionDate: ").Append(ActionDate).Append("\n");
            sb.Append("  ExpiryDate: ").Append(ExpiryDate).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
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
