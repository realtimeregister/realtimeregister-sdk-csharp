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
    /// The payload of an IcannRdeDepositNotification
    /// </summary>
    [DataContract(Name = "IcannRdeDepositNotificationPayload")]
    public partial class IcannRdeDepositNotificationPayload : NotificationPayload, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="IcannRdeDepositNotificationPayload" /> class.
        /// </summary>
        /// <param name="error">The Java exception the deposit failed with, as serialised, including its stack trace.</param>
        /// <param name="status">The status of the deposit.</param>
        /// <param name="ianaId">The IANA ID of the registrar.</param>
        /// <param name="startDate">The start of the deposit.</param>
        /// <param name="endDate">The end of the deposit.</param>
        /// <param name="domainCountPerTld">The number of domains in the deposit, by TLD.</param>
        /// <param name="maxDomainId">The highest domain ID in the deposit.</param>
        /// <param name="incremental">Whether the deposit is incremental.</param>
        /// <param name="files">The files of the deposit: their size in bytes, by file name.</param>
        /// <param name="domainCount">The number of domains in the deposit.</param>
        /// <param name="contactCount">The number of contacts in the deposit.</param>
        /// <param name="data">Additional data of the notification, by name.</param>
        public IcannRdeDepositNotificationPayload(
            Object? error = default,
            string? status = default,
            int? ianaId = default,
            DateTime? startDate = default,
            DateTime? endDate = default,
            Dictionary<string, int>? domainCountPerTld = default,
            long? maxDomainId = default,
            bool? incremental = default,
            Dictionary<string, long>? files = default,
            int? domainCount = default,
            int? contactCount = default,
            Dictionary<string, string>? data = default) : base(
            data: data)
        {
            this._Error = error;
            if (this.Error != null)
            {
                this._flagError = true;
            }
            this._Status = status;
            if (this.Status != null)
            {
                this._flagStatus = true;
            }
            if (ianaId != null)
            {
                this._IanaId = ianaId.Value;
                this._flagIanaId = true;
            }
            if (startDate != null)
            {
                this._StartDate = startDate.Value;
                this._flagStartDate = true;
            }
            if (endDate != null)
            {
                this._EndDate = endDate.Value;
                this._flagEndDate = true;
            }
            this._DomainCountPerTld = domainCountPerTld;
            if (this.DomainCountPerTld != null)
            {
                this._flagDomainCountPerTld = true;
            }
            if (maxDomainId != null)
            {
                this._MaxDomainId = maxDomainId.Value;
                this._flagMaxDomainId = true;
            }
            if (incremental != null)
            {
                this._Incremental = incremental.Value;
                this._flagIncremental = true;
            }
            this._Files = files;
            if (this.Files != null)
            {
                this._flagFiles = true;
            }
            if (domainCount != null)
            {
                this._DomainCount = domainCount.Value;
                this._flagDomainCount = true;
            }
            if (contactCount != null)
            {
                this._ContactCount = contactCount.Value;
                this._flagContactCount = true;
            }
        }

        /// <summary>
        /// The Java exception the deposit failed with, as serialised, including its stack trace
        /// </summary>
        [DataMember(Name = "error", EmitDefaultValue = false)]
        public Object? Error
        {
            get{ return _Error;}
            set
            {
                _Error = value;
                _flagError = true;
            }
        }
        private Object? _Error;
        private bool _flagError;

        /// <summary>
        /// Whether Error is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Error was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeError()
        {
            return _flagError;
        }
        /// <summary>
        /// The status of the deposit
        /// </summary>
        [DataMember(Name = "status", EmitDefaultValue = false)]
        public string? Status
        {
            get{ return _Status;}
            set
            {
                _Status = value;
                _flagStatus = true;
            }
        }
        private string? _Status;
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
        /// The IANA ID of the registrar
        /// </summary>
        [DataMember(Name = "ianaId", EmitDefaultValue = true)]
        public int? IanaId
        {
            get{ return _IanaId;}
            set
            {
                _IanaId = value;
                _flagIanaId = true;
            }
        }
        private int? _IanaId;
        private bool _flagIanaId;

        /// <summary>
        /// Whether IanaId is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when IanaId was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeIanaId()
        {
            return _flagIanaId;
        }
        /// <summary>
        /// The start of the deposit
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "startDate", EmitDefaultValue = true)]
        public DateTime? StartDate
        {
            get{ return _StartDate;}
            set
            {
                _StartDate = value;
                _flagStartDate = true;
            }
        }
        private DateTime? _StartDate;
        private bool _flagStartDate;

        /// <summary>
        /// Whether StartDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when StartDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeStartDate()
        {
            return _flagStartDate;
        }
        /// <summary>
        /// The end of the deposit
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "endDate", EmitDefaultValue = true)]
        public DateTime? EndDate
        {
            get{ return _EndDate;}
            set
            {
                _EndDate = value;
                _flagEndDate = true;
            }
        }
        private DateTime? _EndDate;
        private bool _flagEndDate;

        /// <summary>
        /// Whether EndDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when EndDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeEndDate()
        {
            return _flagEndDate;
        }
        /// <summary>
        /// The number of domains in the deposit, by TLD
        /// </summary>
        [DataMember(Name = "domainCountPerTld", EmitDefaultValue = false)]
        public Dictionary<string, int>? DomainCountPerTld
        {
            get{ return _DomainCountPerTld;}
            set
            {
                _DomainCountPerTld = value;
                _flagDomainCountPerTld = true;
            }
        }
        private Dictionary<string, int>? _DomainCountPerTld;
        private bool _flagDomainCountPerTld;

        /// <summary>
        /// Whether DomainCountPerTld is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DomainCountPerTld was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDomainCountPerTld()
        {
            return _flagDomainCountPerTld;
        }
        /// <summary>
        /// The highest domain ID in the deposit
        /// </summary>
        [DataMember(Name = "maxDomainId", EmitDefaultValue = true)]
        public long? MaxDomainId
        {
            get{ return _MaxDomainId;}
            set
            {
                _MaxDomainId = value;
                _flagMaxDomainId = true;
            }
        }
        private long? _MaxDomainId;
        private bool _flagMaxDomainId;

        /// <summary>
        /// Whether MaxDomainId is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when MaxDomainId was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMaxDomainId()
        {
            return _flagMaxDomainId;
        }
        /// <summary>
        /// Whether the deposit is incremental
        /// </summary>
        [DataMember(Name = "incremental", EmitDefaultValue = true)]
        public bool? Incremental
        {
            get{ return _Incremental;}
            set
            {
                _Incremental = value;
                _flagIncremental = true;
            }
        }
        private bool? _Incremental;
        private bool _flagIncremental;

        /// <summary>
        /// Whether Incremental is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Incremental was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeIncremental()
        {
            return _flagIncremental;
        }
        /// <summary>
        /// The files of the deposit: their size in bytes, by file name
        /// </summary>
        [DataMember(Name = "files", EmitDefaultValue = false)]
        public Dictionary<string, long>? Files
        {
            get{ return _Files;}
            set
            {
                _Files = value;
                _flagFiles = true;
            }
        }
        private Dictionary<string, long>? _Files;
        private bool _flagFiles;

        /// <summary>
        /// Whether Files is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Files was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeFiles()
        {
            return _flagFiles;
        }
        /// <summary>
        /// The number of domains in the deposit
        /// </summary>
        [DataMember(Name = "domainCount", EmitDefaultValue = true)]
        public int? DomainCount
        {
            get{ return _DomainCount;}
            set
            {
                _DomainCount = value;
                _flagDomainCount = true;
            }
        }
        private int? _DomainCount;
        private bool _flagDomainCount;

        /// <summary>
        /// Whether DomainCount is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DomainCount was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDomainCount()
        {
            return _flagDomainCount;
        }
        /// <summary>
        /// The number of contacts in the deposit
        /// </summary>
        [DataMember(Name = "contactCount", EmitDefaultValue = true)]
        public int? ContactCount
        {
            get{ return _ContactCount;}
            set
            {
                _ContactCount = value;
                _flagContactCount = true;
            }
        }
        private int? _ContactCount;
        private bool _flagContactCount;

        /// <summary>
        /// Whether ContactCount is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when ContactCount was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeContactCount()
        {
            return _flagContactCount;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class IcannRdeDepositNotificationPayload {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  Error: ").Append(Error).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  IanaId: ").Append(IanaId).Append("\n");
            sb.Append("  StartDate: ").Append(StartDate).Append("\n");
            sb.Append("  EndDate: ").Append(EndDate).Append("\n");
            sb.Append("  DomainCountPerTld: ").Append(DomainCountPerTld).Append("\n");
            sb.Append("  MaxDomainId: ").Append(MaxDomainId).Append("\n");
            sb.Append("  Incremental: ").Append(Incremental).Append("\n");
            sb.Append("  Files: ").Append(Files).Append("\n");
            sb.Append("  DomainCount: ").Append(DomainCount).Append("\n");
            sb.Append("  ContactCount: ").Append(ContactCount).Append("\n");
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
            return this.BaseValidate(validationContext);
        }

        /// <summary>
        /// To validate all properties of the instance
        /// </summary>
        /// <param name="validationContext">Validation context</param>
        /// <returns>Validation Result</returns>
        protected IEnumerable<ValidationResult> BaseValidate(ValidationContext validationContext)
        {
            yield break;
        }
    }

}
