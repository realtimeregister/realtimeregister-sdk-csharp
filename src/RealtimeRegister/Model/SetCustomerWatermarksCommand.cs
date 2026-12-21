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
    /// The command of a billing watermarks process.
    /// </summary>
    [DataContract(Name = "SetCustomerWatermarksCommand")]
    public partial class SetCustomerWatermarksCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SetCustomerWatermarksCommand" /> class.
        /// </summary>
        /// <param name="watermarks">watermarks.</param>
        public SetCustomerWatermarksCommand(
            List<long>? watermarks = default)
        {
            this._Watermarks = watermarks;
            if (this.Watermarks != null)
            {
                this._flagWatermarks = true;
            }
        }

        /// <summary>
        /// Gets or Sets Watermarks
        /// </summary>
        [DataMember(Name = "watermarks", EmitDefaultValue = false)]
        public List<long>? Watermarks
        {
            get{ return _Watermarks;}
            set
            {
                _Watermarks = value;
                _flagWatermarks = true;
            }
        }
        private List<long>? _Watermarks;
        private bool _flagWatermarks;

        /// <summary>
        /// Whether Watermarks is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Watermarks was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeWatermarks()
        {
            return _flagWatermarks;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SetCustomerWatermarksCommand {\n");
            sb.Append("  Watermarks: ").Append(Watermarks).Append("\n");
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
