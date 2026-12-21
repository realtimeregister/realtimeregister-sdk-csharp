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
    /// A contact on the domain as known at the registry
    /// </summary>
    [DataContract(Name = "DomainContactInfo")]
    public partial class DomainContactInfo : IValidatableObject
    {

        /// <summary>
        /// The role for the contact
        /// </summary>

        [DataMember(Name = "role", IsRequired = true, EmitDefaultValue = true)]
        public ContactRole Role
        {
            get{ return _Role;}
            set
            {
                _Role = value;
                _flagRole = true;
            }
        }
        private ContactRole _Role;
        private bool _flagRole;

        /// <summary>
        /// Whether Role is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Role was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRole()
        {
            return _flagRole;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="DomainContactInfo" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected DomainContactInfo() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="DomainContactInfo" /> class.
        /// </summary>
        /// <param name="role">The role for the contact (required).</param>
        /// <param name="contact">The contact.</param>
        public DomainContactInfo(
            ContactRole role,
            ContactInfo? contact = default)
        {
            this._Role = role;
            this._flagRole = true;
            this._Contact = contact;
            if (this.Contact != null)
            {
                this._flagContact = true;
            }
        }

        /// <summary>
        /// The contact
        /// </summary>
        [DataMember(Name = "contact", EmitDefaultValue = false)]
        public ContactInfo? Contact
        {
            get{ return _Contact;}
            set
            {
                _Contact = value;
                _flagContact = true;
            }
        }
        private ContactInfo? _Contact;
        private bool _flagContact;

        /// <summary>
        /// Whether Contact is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Contact was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeContact()
        {
            return _flagContact;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class DomainContactInfo {\n");
            sb.Append("  Role: ").Append(Role).Append("\n");
            sb.Append("  Contact: ").Append(Contact).Append("\n");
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
