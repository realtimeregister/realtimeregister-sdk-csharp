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
    /// An IP address of a host at the registry
    /// </summary>
    [DataContract(Name = "HostAddressInfo")]
    public partial class HostAddressInfo : IValidatableObject
    {

        /// <summary>
        /// The IP version of the address
        /// </summary>

        [DataMember(Name = "ipVersion", EmitDefaultValue = true)]
        public IpVersion? IpVersion
        {
            get{ return _IpVersion;}
            set
            {
                _IpVersion = value;
                _flagIpVersion = true;
            }
        }
        private IpVersion? _IpVersion;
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
        /// Initializes a new instance of the <see cref="HostAddressInfo" /> class.
        /// </summary>
        /// <param name="ipVersion">The IP version of the address.</param>
        /// <param name="address">The IP address.</param>
        public HostAddressInfo(
            IpVersion? ipVersion = default,
            string? address = default)
        {
            if (ipVersion != null)
            {
                this._IpVersion = ipVersion.Value;
                this._flagIpVersion = true;
            }
            this._Address = address;
            if (this.Address != null)
            {
                this._flagAddress = true;
            }
        }

        /// <summary>
        /// The IP address
        /// </summary>
        [DataMember(Name = "address", EmitDefaultValue = false)]
        public string? Address
        {
            get{ return _Address;}
            set
            {
                _Address = value;
                _flagAddress = true;
            }
        }
        private string? _Address;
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
            sb.Append("class HostAddressInfo {\n");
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
