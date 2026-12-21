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
    /// An IP address of a host.
    /// </summary>
    [DataContract(Name = "HostAddress")]
    public partial class HostAddress : IValidatableObject
    {

        /// <summary>
        /// Version of the IP protocol
        /// </summary>

        [DataMember(Name = "ipVersion", IsRequired = true, EmitDefaultValue = true)]
        public IpVersion IpVersion
        {
            get{ return _IpVersion;}
            set
            {
                _IpVersion = value;
                _flagIpVersion = true;
            }
        }
        private IpVersion _IpVersion;
        private bool _flagIpVersion;

        /// <summary>
        /// Whether IpVersion is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when IpVersion was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeIpVersion()
        {
            return _flagIpVersion;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="HostAddress" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected HostAddress() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="HostAddress" /> class.
        /// </summary>
        /// <param name="ipVersion">Version of the IP protocol (required).</param>
        /// <param name="address">The IP Address (required).</param>
        public HostAddress(
            IpVersion ipVersion,
            string address)
        {
            this._IpVersion = ipVersion;
            this._flagIpVersion = true;
            // to ensure "address" is required (not null)
            if (address == null)
            {
                throw new ArgumentNullException(nameof(address), "HostAddress requires address");
            }
            this._Address = address;
            this._flagAddress = true;
        }

        /// <summary>
        /// The IP Address
        /// </summary>
        [DataMember(Name = "address", IsRequired = true, EmitDefaultValue = true)]
        public string Address
        {
            get{ return _Address;}
            set
            {
                _Address = value;
                _flagAddress = true;
            }
        }
        private string _Address;
        private bool _flagAddress;

        /// <summary>
        /// Whether Address is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Address was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAddress()
        {
            return _flagAddress;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class HostAddress {\n");
            sb.Append("  IpVersion: ").Append(IpVersion).Append("\n");
            sb.Append("  Address: ").Append(Address).Append("\n");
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
