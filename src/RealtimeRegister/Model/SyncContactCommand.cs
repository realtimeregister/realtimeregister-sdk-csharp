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
    /// The command of a contact sync process.
    /// </summary>
    [DataContract(Name = "SyncContactCommand")]
    public partial class SyncContactCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SyncContactCommand" /> class.
        /// </summary>
        /// <param name="registryName">registryName.</param>
        /// <param name="registryAccountLoginName">registryAccountLoginName.</param>
        /// <param name="registryAccountContactId">registryAccountContactId.</param>
        /// <param name="brand">brand.</param>
        public SyncContactCommand(
            string? registryName = default,
            string? registryAccountLoginName = default,
            string? registryAccountContactId = default,
            string? brand = default)
        {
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
            this._RegistryAccountContactId = registryAccountContactId;
            if (this.RegistryAccountContactId != null)
            {
                this._flagRegistryAccountContactId = true;
            }
            this._Brand = brand;
            if (this.Brand != null)
            {
                this._flagBrand = true;
            }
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SyncContactCommand {\n");
            sb.Append("  RegistryName: ").Append(RegistryName).Append("\n");
            sb.Append("  RegistryAccountLoginName: ").Append(RegistryAccountLoginName).Append("\n");
            sb.Append("  RegistryAccountContactId: ").Append(RegistryAccountContactId).Append("\n");
            sb.Append("  Brand: ").Append(Brand).Append("\n");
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
