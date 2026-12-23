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
    /// Command to split a contact.
    /// </summary>
    [DataContract(Name = "SplitContactCommand")]
    public partial class SplitContactCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SplitContactCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected SplitContactCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="SplitContactCommand" /> class.
        /// </summary>
        /// <param name="newHandle">The handle for the new contact (required).</param>
        /// <param name="registries">The registries to move to the new contact.</param>
        public SplitContactCommand(
            string newHandle,
            List<string>? registries = default)
        {
            // to ensure "newHandle" is required (not null)
            if (newHandle == null)
            {
                throw new ArgumentNullException(nameof(newHandle), "SplitContactCommand requires newHandle");
            }
            this._NewHandle = newHandle;
            this._flagNewHandle = true;
            this._Registries = registries;
            if (this.Registries != null)
            {
                this._flagRegistries = true;
            }
        }

        /// <summary>
        /// The handle for the new contact
        /// </summary>
        [DataMember(Name = "newHandle", IsRequired = true, EmitDefaultValue = true)]
        public string NewHandle
        {
            get{ return _NewHandle;}
            set
            {
                _NewHandle = value;
                _flagNewHandle = true;
            }
        }
        private string _NewHandle;
        private bool _flagNewHandle;

        /// <summary>
        /// Whether NewHandle is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when NewHandle was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeNewHandle()
        {
            return _flagNewHandle;
        }
        /// <summary>
        /// The registries to move to the new contact
        /// </summary>
        [DataMember(Name = "registries", EmitDefaultValue = false)]
        public List<string>? Registries
        {
            get{ return _Registries;}
            set
            {
                _Registries = value;
                _flagRegistries = true;
            }
        }
        private List<string>? _Registries;
        private bool _flagRegistries;

        /// <summary>
        /// Whether Registries is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Registries was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRegistries()
        {
            return _flagRegistries;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SplitContactCommand {\n");
            sb.Append("  NewHandle: ").Append(NewHandle).Append("\n");
            sb.Append("  Registries: ").Append(Registries).Append("\n");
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
            // NewHandle (string) maxLength
            if (this.NewHandle != null && this.NewHandle.Length > 40)
            {
                yield return new ValidationResult("Invalid value for NewHandle, length must be less than 40.", new [] { "NewHandle" });
            }

            // NewHandle (string) minLength
            if (this.NewHandle != null && this.NewHandle.Length < 3)
            {
                yield return new ValidationResult("Invalid value for NewHandle, length must be greater than 3.", new [] { "NewHandle" });
            }

            yield break;
        }
    }

}
