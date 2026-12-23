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
    /// HostRestrictionsResponse
    /// </summary>
    [DataContract(Name = "HostRestrictionsResponse")]
    public partial class HostRestrictionsResponse : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HostRestrictionsResponse" /> class.
        /// </summary>
        /// <param name="addressesTotal">addressesTotal.</param>
        /// <param name="addressesIPv6">addressesIPv6.</param>
        /// <param name="addressesIPv4">addressesIPv4.</param>
        public HostRestrictionsResponse(
            HostAddressLimits? addressesTotal = default,
            HostAddressLimits? addressesIPv6 = default,
            HostAddressLimits? addressesIPv4 = default)
        {
            this._AddressesTotal = addressesTotal;
            if (this.AddressesTotal != null)
            {
                this._flagAddressesTotal = true;
            }
            this._AddressesIPv6 = addressesIPv6;
            if (this.AddressesIPv6 != null)
            {
                this._flagAddressesIPv6 = true;
            }
            this._AddressesIPv4 = addressesIPv4;
            if (this.AddressesIPv4 != null)
            {
                this._flagAddressesIPv4 = true;
            }
        }

        /// <summary>
        /// Gets or Sets AddressesTotal
        /// </summary>
        [DataMember(Name = "addressesTotal", EmitDefaultValue = false)]
        public HostAddressLimits? AddressesTotal
        {
            get{ return _AddressesTotal;}
            set
            {
                _AddressesTotal = value;
                _flagAddressesTotal = true;
            }
        }
        private HostAddressLimits? _AddressesTotal;
        private bool _flagAddressesTotal;

        /// <summary>
        /// Whether AddressesTotal is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AddressesTotal was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAddressesTotal()
        {
            return _flagAddressesTotal;
        }
        /// <summary>
        /// Gets or Sets AddressesIPv6
        /// </summary>
        [DataMember(Name = "addressesIPv6", EmitDefaultValue = false)]
        public HostAddressLimits? AddressesIPv6
        {
            get{ return _AddressesIPv6;}
            set
            {
                _AddressesIPv6 = value;
                _flagAddressesIPv6 = true;
            }
        }
        private HostAddressLimits? _AddressesIPv6;
        private bool _flagAddressesIPv6;

        /// <summary>
        /// Whether AddressesIPv6 is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AddressesIPv6 was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAddressesIPv6()
        {
            return _flagAddressesIPv6;
        }
        /// <summary>
        /// Gets or Sets AddressesIPv4
        /// </summary>
        [DataMember(Name = "addressesIPv4", EmitDefaultValue = false)]
        public HostAddressLimits? AddressesIPv4
        {
            get{ return _AddressesIPv4;}
            set
            {
                _AddressesIPv4 = value;
                _flagAddressesIPv4 = true;
            }
        }
        private HostAddressLimits? _AddressesIPv4;
        private bool _flagAddressesIPv4;

        /// <summary>
        /// Whether AddressesIPv4 is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AddressesIPv4 was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAddressesIPv4()
        {
            return _flagAddressesIPv4;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class HostRestrictionsResponse {\n");
            sb.Append("  AddressesTotal: ").Append(AddressesTotal).Append("\n");
            sb.Append("  AddressesIPv6: ").Append(AddressesIPv6).Append("\n");
            sb.Append("  AddressesIPv4: ").Append(AddressesIPv4).Append("\n");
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
