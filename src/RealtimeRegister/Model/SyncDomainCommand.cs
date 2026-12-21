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
    /// The command of a domain sync process.
    /// </summary>
    [DataContract(Name = "SyncDomainCommand")]
    public partial class SyncDomainCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SyncDomainCommand" /> class.
        /// </summary>
        /// <param name="customer">customer.</param>
        /// <param name="registryName">registryName.</param>
        /// <param name="registryAccountLoginName">registryAccountLoginName.</param>
        /// <param name="expiryDate">expiryDate.</param>
        /// <param name="registryAccountContactId">registryAccountContactId.</param>
        /// <param name="allowDeleteUnregisteredDomains">allowDeleteUnregisteredDomains.</param>
        /// <param name="registrant">registrant.</param>
        /// <param name="privacyProtect">privacyProtect.</param>
        /// <param name="brand">brand.</param>
        /// <param name="redemptionPeriodEndDate">redemptionPeriodEndDate.</param>
        /// <param name="pendingDeletePeriodEndDate">pendingDeletePeriodEndDate.</param>
        /// <param name="autoRenew">autoRenew.</param>
        public SyncDomainCommand(
            string? customer = default,
            string? registryName = default,
            string? registryAccountLoginName = default,
            DateTime? expiryDate = default,
            string? registryAccountContactId = default,
            bool? allowDeleteUnregisteredDomains = default,
            string? registrant = default,
            bool? privacyProtect = default,
            string? brand = default,
            DateTime? redemptionPeriodEndDate = default,
            DateTime? pendingDeletePeriodEndDate = default,
            bool? autoRenew = default)
        {
            this._Customer = customer;
            if (this.Customer != null)
            {
                this._flagCustomer = true;
            }
            this._RegistryName = registryName;
            if (this.RegistryName != null)
            {
                this._flagRegistryName = true;
            }
            this._RegistryAccountLoginName = registryAccountLoginName;
            if (this.RegistryAccountLoginName != null)
            {
                this._flagRegistryAccountLoginName = true;
            }
            if (expiryDate != null)
            {
                this._ExpiryDate = expiryDate.Value;
                this._flagExpiryDate = true;
            }
            this._RegistryAccountContactId = registryAccountContactId;
            if (this.RegistryAccountContactId != null)
            {
                this._flagRegistryAccountContactId = true;
            }
            if (allowDeleteUnregisteredDomains != null)
            {
                this._AllowDeleteUnregisteredDomains = allowDeleteUnregisteredDomains.Value;
                this._flagAllowDeleteUnregisteredDomains = true;
            }
            this._Registrant = registrant;
            if (this.Registrant != null)
            {
                this._flagRegistrant = true;
            }
            if (privacyProtect != null)
            {
                this._PrivacyProtect = privacyProtect.Value;
                this._flagPrivacyProtect = true;
            }
            this._Brand = brand;
            if (this.Brand != null)
            {
                this._flagBrand = true;
            }
            if (redemptionPeriodEndDate != null)
            {
                this._RedemptionPeriodEndDate = redemptionPeriodEndDate.Value;
                this._flagRedemptionPeriodEndDate = true;
            }
            if (pendingDeletePeriodEndDate != null)
            {
                this._PendingDeletePeriodEndDate = pendingDeletePeriodEndDate.Value;
                this._flagPendingDeletePeriodEndDate = true;
            }
            if (autoRenew != null)
            {
                this._AutoRenew = autoRenew.Value;
                this._flagAutoRenew = true;
            }
        }

        /// <summary>
        /// Gets or Sets Customer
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
        /// Gets or Sets RegistryName
        /// </summary>
        [DataMember(Name = "registryName", EmitDefaultValue = false)]
        public string? RegistryName
        {
            get{ return _RegistryName;}
            set
            {
                _RegistryName = value;
                _flagRegistryName = true;
            }
        }
        private string? _RegistryName;
        private bool _flagRegistryName;

        /// <summary>
        /// Whether RegistryName is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RegistryName was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistryName()
        {
            return _flagRegistryName;
        }
        /// <summary>
        /// Gets or Sets RegistryAccountLoginName
        /// </summary>
        [DataMember(Name = "registryAccountLoginName", EmitDefaultValue = false)]
        public string? RegistryAccountLoginName
        {
            get{ return _RegistryAccountLoginName;}
            set
            {
                _RegistryAccountLoginName = value;
                _flagRegistryAccountLoginName = true;
            }
        }
        private string? _RegistryAccountLoginName;
        private bool _flagRegistryAccountLoginName;

        /// <summary>
        /// Whether RegistryAccountLoginName is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RegistryAccountLoginName was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistryAccountLoginName()
        {
            return _flagRegistryAccountLoginName;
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
        /// Gets or Sets RegistryAccountContactId
        /// </summary>
        [DataMember(Name = "registryAccountContactId", EmitDefaultValue = false)]
        public string? RegistryAccountContactId
        {
            get{ return _RegistryAccountContactId;}
            set
            {
                _RegistryAccountContactId = value;
                _flagRegistryAccountContactId = true;
            }
        }
        private string? _RegistryAccountContactId;
        private bool _flagRegistryAccountContactId;

        /// <summary>
        /// Whether RegistryAccountContactId is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RegistryAccountContactId was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistryAccountContactId()
        {
            return _flagRegistryAccountContactId;
        }
        /// <summary>
        /// Gets or Sets AllowDeleteUnregisteredDomains
        /// </summary>
        [DataMember(Name = "allowDeleteUnregisteredDomains", EmitDefaultValue = true)]
        public bool? AllowDeleteUnregisteredDomains
        {
            get{ return _AllowDeleteUnregisteredDomains;}
            set
            {
                _AllowDeleteUnregisteredDomains = value;
                _flagAllowDeleteUnregisteredDomains = true;
            }
        }
        private bool? _AllowDeleteUnregisteredDomains;
        private bool _flagAllowDeleteUnregisteredDomains;

        /// <summary>
        /// Whether AllowDeleteUnregisteredDomains is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AllowDeleteUnregisteredDomains was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAllowDeleteUnregisteredDomains()
        {
            return _flagAllowDeleteUnregisteredDomains;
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
        /// Gets or Sets PrivacyProtect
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
        /// Gets or Sets Brand
        /// </summary>
        [DataMember(Name = "brand", EmitDefaultValue = false)]
        public string? Brand
        {
            get{ return _Brand;}
            set
            {
                _Brand = value;
                _flagBrand = true;
            }
        }
        private string? _Brand;
        private bool _flagBrand;

        /// <summary>
        /// Whether Brand is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Brand was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeBrand()
        {
            return _flagBrand;
        }
        /// <summary>
        /// Gets or Sets RedemptionPeriodEndDate
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "redemptionPeriodEndDate", EmitDefaultValue = true)]
        public DateTime? RedemptionPeriodEndDate
        {
            get{ return _RedemptionPeriodEndDate;}
            set
            {
                _RedemptionPeriodEndDate = value;
                _flagRedemptionPeriodEndDate = true;
            }
        }
        private DateTime? _RedemptionPeriodEndDate;
        private bool _flagRedemptionPeriodEndDate;

        /// <summary>
        /// Whether RedemptionPeriodEndDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when RedemptionPeriodEndDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRedemptionPeriodEndDate()
        {
            return _flagRedemptionPeriodEndDate;
        }
        /// <summary>
        /// Gets or Sets PendingDeletePeriodEndDate
        /// </summary>
        [JsonConverter(typeof(RealtimeRegister.Client.UtcDateTimeConverter))]
        [DataMember(Name = "pendingDeletePeriodEndDate", EmitDefaultValue = true)]
        public DateTime? PendingDeletePeriodEndDate
        {
            get{ return _PendingDeletePeriodEndDate;}
            set
            {
                _PendingDeletePeriodEndDate = value;
                _flagPendingDeletePeriodEndDate = true;
            }
        }
        private DateTime? _PendingDeletePeriodEndDate;
        private bool _flagPendingDeletePeriodEndDate;

        /// <summary>
        /// Whether PendingDeletePeriodEndDate is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PendingDeletePeriodEndDate was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePendingDeletePeriodEndDate()
        {
            return _flagPendingDeletePeriodEndDate;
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SyncDomainCommand {\n");
            sb.Append("  Customer: ").Append(Customer).Append("\n");
            sb.Append("  RegistryName: ").Append(RegistryName).Append("\n");
            sb.Append("  RegistryAccountLoginName: ").Append(RegistryAccountLoginName).Append("\n");
            sb.Append("  ExpiryDate: ").Append(ExpiryDate).Append("\n");
            sb.Append("  RegistryAccountContactId: ").Append(RegistryAccountContactId).Append("\n");
            sb.Append("  AllowDeleteUnregisteredDomains: ").Append(AllowDeleteUnregisteredDomains).Append("\n");
            sb.Append("  Registrant: ").Append(Registrant).Append("\n");
            sb.Append("  PrivacyProtect: ").Append(PrivacyProtect).Append("\n");
            sb.Append("  Brand: ").Append(Brand).Append("\n");
            sb.Append("  RedemptionPeriodEndDate: ").Append(RedemptionPeriodEndDate).Append("\n");
            sb.Append("  PendingDeletePeriodEndDate: ").Append(PendingDeletePeriodEndDate).Append("\n");
            sb.Append("  AutoRenew: ").Append(AutoRenew).Append("\n");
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

            // Brand (string) maxLength
            if (this.Brand != null && this.Brand.Length > 40)
            {
                yield return new ValidationResult("Invalid value for Brand, length must be less than 40.", new [] { "Brand" });
            }

            // Brand (string) minLength
            if (this.Brand != null && this.Brand.Length < 3)
            {
                yield return new ValidationResult("Invalid value for Brand, length must be greater than 3.", new [] { "Brand" });
            }

            yield break;
        }
    }

}
