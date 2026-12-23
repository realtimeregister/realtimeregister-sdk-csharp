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
    /// Restrictions on the amount of entries
    /// </summary>
    [DataContract(Name = "NameserverRestrictions")]
    public partial class NameserverRestrictions : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NameserverRestrictions" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NameserverRestrictions() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NameserverRestrictions" /> class.
        /// </summary>
        /// <param name="min">Minimum amount of entries to be supplied (required).</param>
        /// <param name="max">Maximum amount of entries to be supplied (required).</param>
        /// <param name="required">It is possible that a value is not required but there is a minimum specified, this means that if a value is supplied it should have at least the minimum amount (required).</param>
        public NameserverRestrictions(
            int min,
            int max,
            bool required)
        {
            this._Min = min;
            this._flagMin = true;
            this._Max = max;
            this._flagMax = true;
            this._Required = required;
            this._flagRequired = true;
        }

        /// <summary>
        /// Minimum amount of entries to be supplied
        /// </summary>
        [DataMember(Name = "min", IsRequired = true, EmitDefaultValue = true)]
        public int Min
        {
            get{ return _Min;}
            set
            {
                _Min = value;
                _flagMin = true;
            }
        }
        private int _Min;
        private bool _flagMin;

        /// <summary>
        /// Whether Min is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Min was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMin()
        {
            return _flagMin;
        }
        /// <summary>
        /// Maximum amount of entries to be supplied
        /// </summary>
        [DataMember(Name = "max", IsRequired = true, EmitDefaultValue = true)]
        public int Max
        {
            get{ return _Max;}
            set
            {
                _Max = value;
                _flagMax = true;
            }
        }
        private int _Max;
        private bool _flagMax;

        /// <summary>
        /// Whether Max is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Max was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMax()
        {
            return _flagMax;
        }
        /// <summary>
        /// It is possible that a value is not required but there is a minimum specified, this means that if a value is supplied it should have at least the minimum amount
        /// </summary>
        [DataMember(Name = "required", IsRequired = true, EmitDefaultValue = true)]
        public bool Required
        {
            get{ return _Required;}
            set
            {
                _Required = value;
                _flagRequired = true;
            }
        }
        private bool _Required;
        private bool _flagRequired;

        /// <summary>
        /// Whether Required is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Required was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRequired()
        {
            return _flagRequired;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NameserverRestrictions {\n");
            sb.Append("  Min: ").Append(Min).Append("\n");
            sb.Append("  Max: ").Append(Max).Append("\n");
            sb.Append("  Required: ").Append(Required).Append("\n");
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
