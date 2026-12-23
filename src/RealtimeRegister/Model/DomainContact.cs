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
    /// A contact linked to a domain in a specific role.
    /// </summary>
    [DataContract(Name = "DomainContact")]
    public partial class DomainContact : IValidatableObject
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
        /// Initializes a new instance of the <see cref="DomainContact" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected DomainContact() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="DomainContact" /> class.
        /// </summary>
        /// <param name="role">The role for the contact (required).</param>
        /// <param name="handle">The contact handle (required).</param>
        public DomainContact(
            ContactRole role,
            string handle)
        {
            this._Role = role;
            this._flagRole = true;
            // to ensure "handle" is required (not null)
            if (handle == null)
            {
                throw new ArgumentNullException(nameof(handle), "DomainContact requires handle");
            }
            this._Handle = handle;
            this._flagHandle = true;
        }

        /// <summary>
        /// The contact handle
        /// </summary>
        [DataMember(Name = "handle", IsRequired = true, EmitDefaultValue = true)]
        public string Handle
        {
            get{ return _Handle;}
            set
            {
                _Handle = value;
                _flagHandle = true;
            }
        }
        private string _Handle;
        private bool _flagHandle;

        /// <summary>
        /// Whether Handle is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Handle was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeHandle()
        {
            return _flagHandle;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class DomainContact {\n");
            sb.Append("  Role: ").Append(Role).Append("\n");
            sb.Append("  Handle: ").Append(Handle).Append("\n");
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
            // Handle (string) maxLength
            if (this.Handle != null && this.Handle.Length > 40)
            {
                yield return new ValidationResult("Invalid value for Handle, length must be less than 40.", new [] { "Handle" });
            }

            // Handle (string) minLength
            if (this.Handle != null && this.Handle.Length < 3)
            {
                yield return new ValidationResult("Invalid value for Handle, length must be greater than 3.", new [] { "Handle" });
            }

            yield break;
        }
    }

}
