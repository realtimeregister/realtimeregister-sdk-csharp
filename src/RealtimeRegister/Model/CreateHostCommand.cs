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
    /// Command to create a host.
    /// </summary>
    [DataContract(Name = "CreateHostCommand")]
    public partial class CreateHostCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateHostCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CreateHostCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateHostCommand" /> class.
        /// </summary>
        /// <param name="addresses">Host addresses (required).</param>
        public CreateHostCommand(
            List<HostAddress> addresses)
        {
            // to ensure "addresses" is required (not null)
            if (addresses == null)
            {
                throw new ArgumentNullException(nameof(addresses), "CreateHostCommand requires addresses");
            }
            this._Addresses = addresses;
            this._flagAddresses = true;
        }

        /// <summary>
        /// Host addresses
        /// </summary>
        [DataMember(Name = "addresses", IsRequired = true, EmitDefaultValue = true)]
        public List<HostAddress> Addresses
        {
            get{ return _Addresses;}
            set
            {
                _Addresses = value;
                _flagAddresses = true;
            }
        }
        private List<HostAddress> _Addresses;
        private bool _flagAddresses;

        /// <summary>
        /// Whether Addresses is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Addresses was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAddresses()
        {
            return _flagAddresses;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreateHostCommand {\n");
            sb.Append("  Addresses: ").Append(Addresses).Append("\n");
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
