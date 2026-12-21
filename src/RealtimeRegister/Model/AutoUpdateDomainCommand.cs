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
    /// The command of a domain autoUpdate process.
    /// </summary>
    [DataContract(Name = "AutoUpdateDomainCommand")]
    public partial class AutoUpdateDomainCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AutoUpdateDomainCommand" /> class.
        /// </summary>
        /// <param name="registrant">registrant.</param>
        /// <param name="contacts">contacts.</param>
        /// <param name="ns">List of name servers to use for the domain name.</param>
        /// <param name="keyData">keyData.</param>
        /// <param name="dsData">dsData.</param>
        /// <param name="authcode">authcode.</param>
        /// <param name="status">status.</param>
        /// <param name="autoRenew">autoRenew.</param>
        /// <param name="autoRenewPeriod">Auto renewal period in months.</param>
        public AutoUpdateDomainCommand(
            string? registrant = default,
            List<DomainContact>? contacts = default,
            List<string>? ns = default,
            List<DomainCommandKeyData>? keyData = default,
            List<DomainCommandDsData>? dsData = default,
            string? authcode = default,
            List<DomainStatus>? status = default,
            bool? autoRenew = default,
            int? autoRenewPeriod = default)
        {
            this._Registrant = registrant;
            if (this.Registrant != null)
            {
                this._flagRegistrant = true;
            }
            this._Contacts = contacts;
            if (this.Contacts != null)
            {
                this._flagContacts = true;
            }
            this._Ns = ns;
            if (this.Ns != null)
            {
                this._flagNs = true;
            }
            this._KeyData = keyData;
            if (this.KeyData != null)
            {
                this._flagKeyData = true;
            }
            this._DsData = dsData;
            if (this.DsData != null)
            {
                this._flagDsData = true;
            }
            this._Authcode = authcode;
            if (this.Authcode != null)
            {
                this._flagAuthcode = true;
            }
            this._Status = status;
            if (this.Status != null)
            {
                this._flagStatus = true;
            }
            if (autoRenew != null)
            {
                this._AutoRenew = autoRenew.Value;
                this._flagAutoRenew = true;
            }
            if (autoRenewPeriod != null)
            {
                this._AutoRenewPeriod = autoRenewPeriod.Value;
                this._flagAutoRenewPeriod = true;
            }
        }

        /// <summary>
        /// Gets or Sets Registrant
        /// </summary>
        [DataMember(Name = "registrant", EmitDefaultValue = false)]
        public string? Registrant
        {
            get{ return _Registrant;}
            set
            {
                _Registrant = value;
                _flagRegistrant = true;
            }
        }
        private string? _Registrant;
        private bool _flagRegistrant;

        /// <summary>
        /// Whether Registrant is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Registrant was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistrant()
        {
            return _flagRegistrant;
        }
        /// <summary>
        /// Gets or Sets Contacts
        /// </summary>
        [DataMember(Name = "contacts", EmitDefaultValue = false)]
        public List<DomainContact>? Contacts
        {
            get{ return _Contacts;}
            set
            {
                _Contacts = value;
                _flagContacts = true;
            }
        }
        private List<DomainContact>? _Contacts;
        private bool _flagContacts;

        /// <summary>
        /// Whether Contacts is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Contacts was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeContacts()
        {
            return _flagContacts;
        }
        /// <summary>
        /// List of name servers to use for the domain name
        /// </summary>
        [DataMember(Name = "ns", EmitDefaultValue = false)]
        public List<string>? Ns
        {
            get{ return _Ns;}
            set
            {
                _Ns = value;
                _flagNs = true;
            }
        }
        private List<string>? _Ns;
        private bool _flagNs;

        /// <summary>
        /// Whether Ns is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Ns was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeNs()
        {
            return _flagNs;
        }
        /// <summary>
        /// Gets or Sets KeyData
        /// </summary>
        [DataMember(Name = "keyData", EmitDefaultValue = false)]
        public List<DomainCommandKeyData>? KeyData
        {
            get{ return _KeyData;}
            set
            {
                _KeyData = value;
                _flagKeyData = true;
            }
        }
        private List<DomainCommandKeyData>? _KeyData;
        private bool _flagKeyData;

        /// <summary>
        /// Whether KeyData is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when KeyData was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeKeyData()
        {
            return _flagKeyData;
        }
        /// <summary>
        /// Gets or Sets DsData
        /// </summary>
        [DataMember(Name = "dsData", EmitDefaultValue = false)]
        public List<DomainCommandDsData>? DsData
        {
            get{ return _DsData;}
            set
            {
                _DsData = value;
                _flagDsData = true;
            }
        }
        private List<DomainCommandDsData>? _DsData;
        private bool _flagDsData;

        /// <summary>
        /// Whether DsData is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DsData was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDsData()
        {
            return _flagDsData;
        }
        /// <summary>
        /// Gets or Sets Authcode
        /// </summary>
        [DataMember(Name = "authcode", EmitDefaultValue = false)]
        public string? Authcode
        {
            get{ return _Authcode;}
            set
            {
                _Authcode = value;
                _flagAuthcode = true;
            }
        }
        private string? _Authcode;
        private bool _flagAuthcode;

        /// <summary>
        /// Whether Authcode is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Authcode was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAuthcode()
        {
            return _flagAuthcode;
        }
        /// <summary>
        /// Gets or Sets Status
        /// </summary>
        [DataMember(Name = "status", EmitDefaultValue = false)]
        public List<DomainStatus>? Status
        {
            get{ return _Status;}
            set
            {
                _Status = value;
                _flagStatus = true;
            }
        }
        private List<DomainStatus>? _Status;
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
        /// Gets or Sets AutoRenew
        /// </summary>
        [DataMember(Name = "autoRenew", EmitDefaultValue = true)]
        public bool? AutoRenew
        {
            get{ return _AutoRenew;}
            set
            {
                _AutoRenew = value;
                _flagAutoRenew = true;
            }
        }
        private bool? _AutoRenew;
        private bool _flagAutoRenew;

        /// <summary>
        /// Whether AutoRenew is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AutoRenew was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoRenew()
        {
            return _flagAutoRenew;
        }
        /// <summary>
        /// Auto renewal period in months
        /// </summary>
        [DataMember(Name = "autoRenewPeriod", EmitDefaultValue = true)]
        public int? AutoRenewPeriod
        {
            get{ return _AutoRenewPeriod;}
            set
            {
                _AutoRenewPeriod = value;
                _flagAutoRenewPeriod = true;
            }
        }
        private int? _AutoRenewPeriod;
        private bool _flagAutoRenewPeriod;

        /// <summary>
        /// Whether AutoRenewPeriod is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AutoRenewPeriod was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoRenewPeriod()
        {
            return _flagAutoRenewPeriod;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class AutoUpdateDomainCommand {\n");
            sb.Append("  Registrant: ").Append(Registrant).Append("\n");
            sb.Append("  Contacts: ").Append(Contacts).Append("\n");
            sb.Append("  Ns: ").Append(Ns).Append("\n");
            sb.Append("  KeyData: ").Append(KeyData).Append("\n");
            sb.Append("  DsData: ").Append(DsData).Append("\n");
            sb.Append("  Authcode: ").Append(Authcode).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  AutoRenew: ").Append(AutoRenew).Append("\n");
            sb.Append("  AutoRenewPeriod: ").Append(AutoRenewPeriod).Append("\n");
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
            // Registrant (string) maxLength
            if (this.Registrant != null && this.Registrant.Length > 40)
            {
                yield return new ValidationResult("Invalid value for Registrant, length must be less than 40.", new [] { "Registrant" });
            }

            // Registrant (string) minLength
            if (this.Registrant != null && this.Registrant.Length < 3)
            {
                yield return new ValidationResult("Invalid value for Registrant, length must be greater than 3.", new [] { "Registrant" });
            }

            // AutoRenewPeriod (int) minimum
            if (this.AutoRenewPeriod < (int)1)
            {
                yield return new ValidationResult("Invalid value for AutoRenewPeriod, must be a value greater than or equal to 1.", new [] { "AutoRenewPeriod" });
            }

            yield break;
        }
    }

}
