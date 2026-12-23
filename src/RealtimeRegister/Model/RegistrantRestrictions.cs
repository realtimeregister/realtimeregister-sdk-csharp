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
    /// Restrictions on the registrant contact
    /// </summary>
    [DataContract(Name = "RegistrantRestrictions")]
    public partial class RegistrantRestrictions : IValidatableObject
    {

        /// <summary>
        /// The scope for the usage of this contact
        /// </summary>

        [DataMember(Name = "scope", IsRequired = true, EmitDefaultValue = true)]
        public ContactScope Scope
        {
            get{ return _Scope;}
            set
            {
                _Scope = value;
                _flagScope = true;
            }
        }
        private ContactScope _Scope;
        private bool _flagScope;

        /// <summary>
        /// Whether Scope is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Scope was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeScope()
        {
            return _flagScope;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="RegistrantRestrictions" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected RegistrantRestrictions() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="RegistrantRestrictions" /> class.
        /// </summary>
        /// <param name="organizationRequired">Is the contact required to be an organization (required).</param>
        /// <param name="organizationAllowed">Is the contact allowed to be an organization (required).</param>
        /// <param name="allowedCountries">The countries allowed for the contact.</param>
        /// <param name="scope">The scope for the usage of this contact (required).</param>
        public RegistrantRestrictions(
            bool organizationRequired,
            bool organizationAllowed,
            ContactScope scope,
            List<string>? allowedCountries = default)
        {
            this._OrganizationRequired = organizationRequired;
            this._flagOrganizationRequired = true;
            this._OrganizationAllowed = organizationAllowed;
            this._flagOrganizationAllowed = true;
            this._Scope = scope;
            this._flagScope = true;
            this._AllowedCountries = allowedCountries;
            if (this.AllowedCountries != null)
            {
                this._flagAllowedCountries = true;
            }
        }

        /// <summary>
        /// Is the contact required to be an organization
        /// </summary>
        [DataMember(Name = "organizationRequired", IsRequired = true, EmitDefaultValue = true)]
        public bool OrganizationRequired
        {
            get{ return _OrganizationRequired;}
            set
            {
                _OrganizationRequired = value;
                _flagOrganizationRequired = true;
            }
        }
        private bool _OrganizationRequired;
        private bool _flagOrganizationRequired;

        /// <summary>
        /// Whether OrganizationRequired is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when OrganizationRequired was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeOrganizationRequired()
        {
            return _flagOrganizationRequired;
        }
        /// <summary>
        /// Is the contact allowed to be an organization
        /// </summary>
        [DataMember(Name = "organizationAllowed", IsRequired = true, EmitDefaultValue = true)]
        public bool OrganizationAllowed
        {
            get{ return _OrganizationAllowed;}
            set
            {
                _OrganizationAllowed = value;
                _flagOrganizationAllowed = true;
            }
        }
        private bool _OrganizationAllowed;
        private bool _flagOrganizationAllowed;

        /// <summary>
        /// Whether OrganizationAllowed is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when OrganizationAllowed was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeOrganizationAllowed()
        {
            return _flagOrganizationAllowed;
        }
        /// <summary>
        /// The countries allowed for the contact
        /// </summary>
        [DataMember(Name = "allowedCountries", EmitDefaultValue = false)]
        public List<string>? AllowedCountries
        {
            get{ return _AllowedCountries;}
            set
            {
                _AllowedCountries = value;
                _flagAllowedCountries = true;
            }
        }
        private List<string>? _AllowedCountries;
        private bool _flagAllowedCountries;

        /// <summary>
        /// Whether AllowedCountries is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AllowedCountries was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAllowedCountries()
        {
            return _flagAllowedCountries;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RegistrantRestrictions {\n");
            sb.Append("  OrganizationRequired: ").Append(OrganizationRequired).Append("\n");
            sb.Append("  OrganizationAllowed: ").Append(OrganizationAllowed).Append("\n");
            sb.Append("  AllowedCountries: ").Append(AllowedCountries).Append("\n");
            sb.Append("  Scope: ").Append(Scope).Append("\n");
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
