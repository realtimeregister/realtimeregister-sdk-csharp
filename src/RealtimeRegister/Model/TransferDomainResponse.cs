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
    /// Response returned when transferring a domain.
    /// </summary>
    [DataContract(Name = "TransferDomainResponse")]
    public partial class TransferDomainResponse : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TransferDomainResponse" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected TransferDomainResponse() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="TransferDomainResponse" /> class.
        /// </summary>
        /// <param name="domainName">The domain name (required).</param>
        /// <param name="expiryDate">The expiry date of the domain name.</param>
        /// <param name="requestedDate">The date the transfer was initiated (required).</param>
        /// <param name="actionDate">The date the current status will expire.</param>
        /// <param name="registrar">The name of the new registrar, only available if this is an outgoing transfer.</param>
        /// <param name="type"><para>The type of transfer:</para><list type="bullet"><item><description><c>IN</c> - Transfer to your account</description></item><item><description><c>OUT</c> - Transfer away from your account</description></item></list> (required).</param>
        /// <param name="log">The log messages recorded during the transfer.</param>
        /// <param name="processId">The process ID of the transfer (required).</param>
        /// <param name="status"><para>The status of the transfer:</para><list type="bullet"><item><description><c>pendingfoa</c> - Transfer is pending approval from authorized contact</description></item><item><description><c>pendingvalidation</c> - Transfer is pending registrant validation</description></item><item><description><c>pending</c> - Transfer is pending at the registry</description></item><item><description><c>approved</c> - Transfer has been approved by authorized contact</description></item><item><description><c>cancelled</c> - Transfer has been cancelled by customer</description></item><item><description><c>rejected</c> - Transfer has been rejected by registry or registrant</description></item><item><description><c>failed</c> - Transfer has failed</description></item><item><description><c>completed</c> - Transfer is completed</description></item></list> (required).</param>
        public TransferDomainResponse(
            string domainName,
            DateTime requestedDate,
            string type,
            long processId,
            string status,
            DateTime? expiryDate = default,
            DateTime? actionDate = default,
            string? registrar = default,
            List<ProcessLog>? log = default)
        {
            // to ensure "domainName" is required (not null)
            if (domainName == null)
            {
                throw new ArgumentNullException(nameof(domainName), "TransferDomainResponse requires domainName");
            }
            this._DomainName = domainName;
            this._flagDomainName = true;
            this._RequestedDate = requestedDate;
            this._flagRequestedDate = true;
            // to ensure "type" is required (not null)
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type), "TransferDomainResponse requires type");
            }
            this._Type = type;
            this._flagType = true;
            this._ProcessId = processId;
            this._flagProcessId = true;
            // to ensure "status" is required (not null)
            if (status == null)
            {
                throw new ArgumentNullException(nameof(status), "TransferDomainResponse requires status");
            }
            this._Status = status;
            this._flagStatus = true;
            if (expiryDate != null)
            {
                this._ExpiryDate = expiryDate.Value;
                this._flagExpiryDate = true;
            }
            if (actionDate != null)
            {
                this._ActionDate = actionDate.Value;
                this._flagActionDate = true;
            }
            this._Registrar = registrar;
            if (this.Registrar != null)
            {
                this._flagRegistrar = true;
            }
            this._Log = log;
            if (this.Log != null)
            {
                this._flagLog = true;
            }
        }

        /// <summary>
        /// The domain name
        /// </summary>
        [DataMember(Name = "domainName", IsRequired = true, EmitDefaultValue = true)]
        public string DomainName
        {
            get{ return _DomainName;}
            set
            {
                _DomainName = value;
                _flagDomainName = true;
            }
        }
        private string _DomainName;
        private bool _flagDomainName;

        /// <summary>
        /// Whether DomainName is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DomainName was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDomainName()
        {
            return _flagDomainName;
        }
        /// <summary>
        /// The expiry date of the domain name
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
        /// The date the transfer was initiated
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "requestedDate", IsRequired = true, EmitDefaultValue = true)]
        public DateTime RequestedDate
        {
            get{ return _RequestedDate;}
            set
            {
                _RequestedDate = value;
                _flagRequestedDate = true;
            }
        }
        private DateTime _RequestedDate;
        private bool _flagRequestedDate;

        /// <summary>
        /// Whether RequestedDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RequestedDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRequestedDate()
        {
            return _flagRequestedDate;
        }
        /// <summary>
        /// The date the current status will expire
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
        /// The name of the new registrar, only available if this is an outgoing transfer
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
        /// <para>The type of transfer:</para><list type="bullet"><item><description><c>IN</c> - Transfer to your account</description></item><item><description><c>OUT</c> - Transfer away from your account</description></item></list>
        /// </summary>
        [DataMember(Name = "type", IsRequired = true, EmitDefaultValue = true)]
        public string Type
        {
            get{ return _Type;}
            set
            {
                _Type = value;
                _flagType = true;
            }
        }
        private string _Type;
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
        /// The log messages recorded during the transfer
        /// </summary>
        [DataMember(Name = "log", EmitDefaultValue = false)]
        public List<ProcessLog>? Log
        {
            get{ return _Log;}
            set
            {
                _Log = value;
                _flagLog = true;
            }
        }
        private List<ProcessLog>? _Log;
        private bool _flagLog;

        /// <summary>
        /// Whether Log is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Log was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLog()
        {
            return _flagLog;
        }
        /// <summary>
        /// The process ID of the transfer
        /// </summary>
        [DataMember(Name = "processId", IsRequired = true, EmitDefaultValue = true)]
        public long ProcessId
        {
            get{ return _ProcessId;}
            set
            {
                _ProcessId = value;
                _flagProcessId = true;
            }
        }
        private long _ProcessId;
        private bool _flagProcessId;

        /// <summary>
        /// Whether ProcessId is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ProcessId was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeProcessId()
        {
            return _flagProcessId;
        }
        /// <summary>
        /// <para>The status of the transfer:</para><list type="bullet"><item><description><c>pendingfoa</c> - Transfer is pending approval from authorized contact</description></item><item><description><c>pendingvalidation</c> - Transfer is pending registrant validation</description></item><item><description><c>pending</c> - Transfer is pending at the registry</description></item><item><description><c>approved</c> - Transfer has been approved by authorized contact</description></item><item><description><c>cancelled</c> - Transfer has been cancelled by customer</description></item><item><description><c>rejected</c> - Transfer has been rejected by registry or registrant</description></item><item><description><c>failed</c> - Transfer has failed</description></item><item><description><c>completed</c> - Transfer is completed</description></item></list>
        /// </summary>
        [DataMember(Name = "status", IsRequired = true, EmitDefaultValue = true)]
        public string Status
        {
            get{ return _Status;}
            set
            {
                _Status = value;
                _flagStatus = true;
            }
        }
        private string _Status;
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class TransferDomainResponse {\n");
            sb.Append("  DomainName: ").Append(DomainName).Append("\n");
            sb.Append("  ExpiryDate: ").Append(ExpiryDate).Append("\n");
            sb.Append("  RequestedDate: ").Append(RequestedDate).Append("\n");
            sb.Append("  ActionDate: ").Append(ActionDate).Append("\n");
            sb.Append("  Registrar: ").Append(Registrar).Append("\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Log: ").Append(Log).Append("\n");
            sb.Append("  ProcessId: ").Append(ProcessId).Append("\n");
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
