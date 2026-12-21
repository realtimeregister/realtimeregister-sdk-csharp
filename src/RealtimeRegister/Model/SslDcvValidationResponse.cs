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
    /// SslDcvValidationResponse
    /// </summary>
    [DataContract(Name = "SslDcvValidationResponse")]
    public partial class SslDcvValidationResponse : IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Type
        /// </summary>

        [DataMember(Name = "type", EmitDefaultValue = true)]
        public DcvType? Type
        {
            get{ return _Type;}
            set
            {
                _Type = value;
                _flagType = true;
            }
        }
        private DcvType? _Type;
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
        /// Gets or Sets Status
        /// </summary>

        [DataMember(Name = "status", EmitDefaultValue = true)]
        public ValidationStatus? Status
        {
            get{ return _Status;}
            set
            {
                _Status = value;
                _flagStatus = true;
            }
        }
        private ValidationStatus? _Status;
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
        /// Gets or Sets DnsType
        /// </summary>

        [DataMember(Name = "dnsType", EmitDefaultValue = true)]
        public DnsRecordType? DnsType
        {
            get{ return _DnsType;}
            set
            {
                _DnsType = value;
                _flagDnsType = true;
            }
        }
        private DnsRecordType? _DnsType;
        private bool _flagDnsType;

        /// <summary>
        /// Whether DnsType is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DnsType was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDnsType()
        {
            return _flagDnsType;
        }

        /// <summary>
        /// Gets or Sets CaaRecordStatus
        /// </summary>

        [DataMember(Name = "caaRecordStatus", EmitDefaultValue = true)]
        public CaaRecordStatus? CaaRecordStatus
        {
            get{ return _CaaRecordStatus;}
            set
            {
                _CaaRecordStatus = value;
                _flagCaaRecordStatus = true;
            }
        }
        private CaaRecordStatus? _CaaRecordStatus;
        private bool _flagCaaRecordStatus;

        /// <summary>
        /// Whether CaaRecordStatus is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when CaaRecordStatus was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCaaRecordStatus()
        {
            return _flagCaaRecordStatus;
        }

        /// <summary>
        /// Gets or Sets RiskStatus
        /// </summary>

        [DataMember(Name = "riskStatus", EmitDefaultValue = true)]
        public RiskStatus? RiskStatus
        {
            get{ return _RiskStatus;}
            set
            {
                _RiskStatus = value;
                _flagRiskStatus = true;
            }
        }
        private RiskStatus? _RiskStatus;
        private bool _flagRiskStatus;

        /// <summary>
        /// Whether RiskStatus is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RiskStatus was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRiskStatus()
        {
            return _flagRiskStatus;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="SslDcvValidationResponse" /> class.
        /// </summary>
        /// <param name="commonName">commonName.</param>
        /// <param name="type">type.</param>
        /// <param name="email">email.</param>
        /// <param name="status">status.</param>
        /// <param name="dnsRecord">dnsRecord.</param>
        /// <param name="dnsType">dnsType.</param>
        /// <param name="dnsContents">dnsContents.</param>
        /// <param name="fileLocation">fileLocation.</param>
        /// <param name="fileContents">fileContents.</param>
        /// <param name="caaRecordStatus">caaRecordStatus.</param>
        /// <param name="riskStatus">riskStatus.</param>
        public SslDcvValidationResponse(
            string? commonName = default,
            DcvType? type = default,
            string? email = default,
            ValidationStatus? status = default,
            string? dnsRecord = default,
            DnsRecordType? dnsType = default,
            string? dnsContents = default,
            string? fileLocation = default,
            string? fileContents = default,
            CaaRecordStatus? caaRecordStatus = default,
            RiskStatus? riskStatus = default)
        {
            this._CommonName = commonName;
            if (this.CommonName != null)
            {
                this._flagCommonName = true;
            }
            if (type != null)
            {
                this._Type = type.Value;
                this._flagType = true;
            }
            this._Email = email;
            if (this.Email != null)
            {
                this._flagEmail = true;
            }
            if (status != null)
            {
                this._Status = status.Value;
                this._flagStatus = true;
            }
            this._DnsRecord = dnsRecord;
            if (this.DnsRecord != null)
            {
                this._flagDnsRecord = true;
            }
            if (dnsType != null)
            {
                this._DnsType = dnsType.Value;
                this._flagDnsType = true;
            }
            this._DnsContents = dnsContents;
            if (this.DnsContents != null)
            {
                this._flagDnsContents = true;
            }
            this._FileLocation = fileLocation;
            if (this.FileLocation != null)
            {
                this._flagFileLocation = true;
            }
            this._FileContents = fileContents;
            if (this.FileContents != null)
            {
                this._flagFileContents = true;
            }
            if (caaRecordStatus != null)
            {
                this._CaaRecordStatus = caaRecordStatus.Value;
                this._flagCaaRecordStatus = true;
            }
            if (riskStatus != null)
            {
                this._RiskStatus = riskStatus.Value;
                this._flagRiskStatus = true;
            }
        }

        /// <summary>
        /// Gets or Sets CommonName
        /// </summary>
        [DataMember(Name = "commonName", EmitDefaultValue = false)]
        public string? CommonName
        {
            get{ return _CommonName;}
            set
            {
                _CommonName = value;
                _flagCommonName = true;
            }
        }
        private string? _CommonName;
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
        /// Gets or Sets Email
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
        /// Gets or Sets DnsRecord
        /// </summary>
        [DataMember(Name = "dnsRecord", EmitDefaultValue = false)]
        public string? DnsRecord
        {
            get{ return _DnsRecord;}
            set
            {
                _DnsRecord = value;
                _flagDnsRecord = true;
            }
        }
        private string? _DnsRecord;
        private bool _flagDnsRecord;

        /// <summary>
        /// Whether DnsRecord is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DnsRecord was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDnsRecord()
        {
            return _flagDnsRecord;
        }
        /// <summary>
        /// Gets or Sets DnsContents
        /// </summary>
        [DataMember(Name = "dnsContents", EmitDefaultValue = false)]
        public string? DnsContents
        {
            get{ return _DnsContents;}
            set
            {
                _DnsContents = value;
                _flagDnsContents = true;
            }
        }
        private string? _DnsContents;
        private bool _flagDnsContents;

        /// <summary>
        /// Whether DnsContents is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DnsContents was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDnsContents()
        {
            return _flagDnsContents;
        }
        /// <summary>
        /// Gets or Sets FileLocation
        /// </summary>
        [DataMember(Name = "fileLocation", EmitDefaultValue = false)]
        public string? FileLocation
        {
            get{ return _FileLocation;}
            set
            {
                _FileLocation = value;
                _flagFileLocation = true;
            }
        }
        private string? _FileLocation;
        private bool _flagFileLocation;

        /// <summary>
        /// Whether FileLocation is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when FileLocation was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeFileLocation()
        {
            return _flagFileLocation;
        }
        /// <summary>
        /// Gets or Sets FileContents
        /// </summary>
        [DataMember(Name = "fileContents", EmitDefaultValue = false)]
        public string? FileContents
        {
            get{ return _FileContents;}
            set
            {
                _FileContents = value;
                _flagFileContents = true;
            }
        }
        private string? _FileContents;
        private bool _flagFileContents;

        /// <summary>
        /// Whether FileContents is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when FileContents was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeFileContents()
        {
            return _flagFileContents;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SslDcvValidationResponse {\n");
            sb.Append("  CommonName: ").Append(CommonName).Append("\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Email: ").Append(Email).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  DnsRecord: ").Append(DnsRecord).Append("\n");
            sb.Append("  DnsType: ").Append(DnsType).Append("\n");
            sb.Append("  DnsContents: ").Append(DnsContents).Append("\n");
            sb.Append("  FileLocation: ").Append(FileLocation).Append("\n");
            sb.Append("  FileContents: ").Append(FileContents).Append("\n");
            sb.Append("  CaaRecordStatus: ").Append(CaaRecordStatus).Append("\n");
            sb.Append("  RiskStatus: ").Append(RiskStatus).Append("\n");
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
