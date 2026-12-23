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
    /// Command to start an incoming domain transfer.
    /// </summary>
    [DataContract(Name = "IncomingTransferDomainCommand")]
    public partial class IncomingTransferDomainCommand : IValidatableObject
    {

        /// <summary>
        /// Indicates for whom you are acting as a designated agent. If a registry does not allow you to be designated agent or interaction with the registrant is still required this parameter is silently ignored. You cannot act as designated agent for the old registrant until the domain is in your account. To use this field with any other value then "NONE" the requesting user must have the <c>DESIGNATED_AGENT</c> permission.
        /// </summary>

        [DataMember(Name = "designatedAgent", EmitDefaultValue = true)]
        public ApprovalType? DesignatedAgent
        {
            get{ return _DesignatedAgent;}
            set
            {
                _DesignatedAgent = value;
                _flagDesignatedAgent = true;
            }
        }
        private ApprovalType? _DesignatedAgent;
        private bool _flagDesignatedAgent;

        /// <summary>
        /// Whether DesignatedAgent is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when DesignatedAgent was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDesignatedAgent()
        {
            return _flagDesignatedAgent;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="IncomingTransferDomainCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected IncomingTransferDomainCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="IncomingTransferDomainCommand" /> class.
        /// </summary>
        /// <param name="billables">Acknowledgment of billables for this request.</param>
        /// <param name="customer">The customer handle.</param>
        /// <param name="registrant">The handle of the contact to use as registrant (required).</param>
        /// <param name="contacts">Domain contacts and their role.</param>
        /// <param name="ns"><para>List of name servers</para><list type="bullet"><item><description>When specified with values, the name servers will be changed during the transfer to the specified list</description></item><item><description>When specified as empty list, the name servers will be removed during the transfer</description></item><item><description>When not specified, the name servers will not be changed during the transfer</description></item></list>.</param>
        /// <param name="keyData"><para>DNSSEC key data</para><list type="bullet"><item><description>When specified with values, the DNSSEC records will be changed during the transfer to the specified list</description></item><item><description>When specified as empty list, the DNSSEC records will be removed during the transfer</description></item><item><description>When not specified, the DNSSEC records will not be changed during the transfer</description></item></list>.</param>
        /// <param name="zone">DNS template to use for the domain name, transform an existing zone of the specified service into a managed zone or creates a new managed zone if not found. Vanity name servers can be specified on the "ns" field..</param>
        /// <param name="authcode">The current auth code for the domain name.</param>
        /// <param name="period">The period to add to the domain during the transfer in months, defaults to the minimum period allowed by the registry.</param>
        /// <param name="autoRenew">If set to False, the domain will not be auto renewed upon expiration, defaults to True.</param>
        /// <param name="privacyProtect">If set to True, privacy protect will be enabled, defaults to the 'Privacy Protect' setting in your account.</param>
        /// <param name="designatedAgent">Indicates for whom you are acting as a designated agent. If a registry does not allow you to be designated agent or interaction with the registrant is still required this parameter is silently ignored. You cannot act as designated agent for the old registrant until the domain is in your account. To use this field with any other value then "NONE" the requesting user must have the <c>DESIGNATED_AGENT</c> permission..</param>
        public IncomingTransferDomainCommand(
            string registrant,
            List<CommandBillable>? billables = default,
            string? customer = default,
            List<DomainContact>? contacts = default,
            List<string>? ns = default,
            List<KeyData>? keyData = default,
            CommandZone? zone = default,
            string? authcode = default,
            int? period = default,
            bool? autoRenew = default,
            bool? privacyProtect = default,
            ApprovalType? designatedAgent = default)
        {
            // to ensure "registrant" is required (not null)
            if (registrant == null)
            {
                throw new ArgumentNullException(nameof(registrant), "IncomingTransferDomainCommand requires registrant");
            }
            this._Registrant = registrant;
            this._flagRegistrant = true;
            this._Billables = billables;
            if (this.Billables != null)
            {
                this._flagBillables = true;
            }
            this._Customer = customer;
            if (this.Customer != null)
            {
                this._flagCustomer = true;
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
            this._Zone = zone;
            if (this.Zone != null)
            {
                this._flagZone = true;
            }
            this._Authcode = authcode;
            if (this.Authcode != null)
            {
                this._flagAuthcode = true;
            }
            if (period != null)
            {
                this._Period = period.Value;
                this._flagPeriod = true;
            }
            if (autoRenew != null)
            {
                this._AutoRenew = autoRenew.Value;
                this._flagAutoRenew = true;
            }
            if (privacyProtect != null)
            {
                this._PrivacyProtect = privacyProtect.Value;
                this._flagPrivacyProtect = true;
            }
            if (designatedAgent != null)
            {
                this._DesignatedAgent = designatedAgent.Value;
                this._flagDesignatedAgent = true;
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
        /// The customer handle
        /// </summary>
        [DataMember(Name = "customer", EmitDefaultValue = false)]
        public string? Customer
        {
            get{ return _Customer;}
            set
            {
                _Customer = value;
                _flagCustomer = true;
            }
        }
        private string? _Customer;
        private bool _flagCustomer;

        /// <summary>
        /// Whether Customer is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Customer was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCustomer()
        {
            return _flagCustomer;
        }
        /// <summary>
        /// The handle of the contact to use as registrant
        /// </summary>
        [DataMember(Name = "registrant", IsRequired = true, EmitDefaultValue = true)]
        public string Registrant
        {
            get{ return _Registrant;}
            set
            {
                _Registrant = value;
                _flagRegistrant = true;
            }
        }
        private string _Registrant;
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
        /// Domain contacts and their role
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
        /// <para>List of name servers</para><list type="bullet"><item><description>When specified with values, the name servers will be changed during the transfer to the specified list</description></item><item><description>When specified as empty list, the name servers will be removed during the transfer</description></item><item><description>When not specified, the name servers will not be changed during the transfer</description></item></list>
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
        /// <para>DNSSEC key data</para><list type="bullet"><item><description>When specified with values, the DNSSEC records will be changed during the transfer to the specified list</description></item><item><description>When specified as empty list, the DNSSEC records will be removed during the transfer</description></item><item><description>When not specified, the DNSSEC records will not be changed during the transfer</description></item></list>
        /// </summary>
        [DataMember(Name = "keyData", EmitDefaultValue = false)]
        public List<KeyData>? KeyData
        {
            get{ return _KeyData;}
            set
            {
                _KeyData = value;
                _flagKeyData = true;
            }
        }
        private List<KeyData>? _KeyData;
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
        /// DNS template to use for the domain name, transform an existing zone of the specified service into a managed zone or creates a new managed zone if not found. Vanity name servers can be specified on the "ns" field.
        /// </summary>
        [DataMember(Name = "zone", EmitDefaultValue = false)]
        public CommandZone? Zone
        {
            get{ return _Zone;}
            set
            {
                _Zone = value;
                _flagZone = true;
            }
        }
        private CommandZone? _Zone;
        private bool _flagZone;

        /// <summary>
        /// Whether Zone is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Zone was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeZone()
        {
            return _flagZone;
        }
        /// <summary>
        /// The current auth code for the domain name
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
        /// The period to add to the domain during the transfer in months, defaults to the minimum period allowed by the registry
        /// </summary>
        [DataMember(Name = "period", EmitDefaultValue = true)]
        public int? Period
        {
            get{ return _Period;}
            set
            {
                _Period = value;
                _flagPeriod = true;
            }
        }
        private int? _Period;
        private bool _flagPeriod;

        /// <summary>
        /// Whether Period is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Period was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePeriod()
        {
            return _flagPeriod;
        }
        /// <summary>
        /// If set to False, the domain will not be auto renewed upon expiration, defaults to True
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
        /// If set to True, privacy protect will be enabled, defaults to the 'Privacy Protect' setting in your account
        /// </summary>
        [DataMember(Name = "privacyProtect", EmitDefaultValue = true)]
        public bool? PrivacyProtect
        {
            get{ return _PrivacyProtect;}
            set
            {
                _PrivacyProtect = value;
                _flagPrivacyProtect = true;
            }
        }
        private bool? _PrivacyProtect;
        private bool _flagPrivacyProtect;

        /// <summary>
        /// Whether PrivacyProtect is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PrivacyProtect was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePrivacyProtect()
        {
            return _flagPrivacyProtect;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class IncomingTransferDomainCommand {\n");
            sb.Append("  Billables: ").Append(Billables).Append("\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  Registrant: ").Append(Registrant).Append("\n");
            sb.Append("  Contacts: ").Append(Contacts).Append("\n");
            sb.Append("  Ns: ").Append(Ns).Append("\n");
            sb.Append("  KeyData: ").Append(KeyData).Append("\n");
            sb.Append("  Zone: ").Append(Zone).Append("\n");
            sb.Append("  Authcode: ").Append(Authcode).Append("\n");
            sb.Append("  Period: ").Append(Period).Append("\n");
            sb.Append("  AutoRenew: ").Append(AutoRenew).Append("\n");
            sb.Append("  PrivacyProtect: ").Append(PrivacyProtect).Append("\n");
            sb.Append("  DesignatedAgent: ").Append(DesignatedAgent).Append("\n");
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
            // Customer (string) maxLength
            if (this.Customer != null && this.Customer.Length > 40)
            {
                yield return new ValidationResult("Invalid value for Customer, length must be less than 40.", new [] { "Customer" });
            }

            // Customer (string) minLength
            if (this.Customer != null && this.Customer.Length < 3)
            {
                yield return new ValidationResult("Invalid value for Customer, length must be greater than 3.", new [] { "Customer" });
            }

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

            // Authcode (string) maxLength
            if (this.Authcode != null && this.Authcode.Length > 64)
            {
                yield return new ValidationResult("Invalid value for Authcode, length must be less than 64.", new [] { "Authcode" });
            }

            // Period (int) minimum
            if (this.Period < (int)0)
            {
                yield return new ValidationResult("Invalid value for Period, must be a value greater than or equal to 0.", new [] { "Period" });
            }

            yield break;
        }
    }

}
