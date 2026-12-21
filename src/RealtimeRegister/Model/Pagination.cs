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
    /// Pagination metadata
    /// </summary>
    [DataContract(Name = "Pagination")]
    public partial class Pagination : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Pagination" /> class.
        /// </summary>
        /// <param name="total">The total number of matched entities. Returned by default, absent when the request sets total=false.</param>
        /// <param name="offset">The offset applied. Absent on an export (export=true).</param>
        /// <param name="limit">The maximum number of entities returned. Absent on an export (export=true).</param>
        public Pagination(
            long? total = default,
            int? offset = default,
            int? limit = default)
        {
            if (total != null)
            {
                this._Total = total.Value;
                this._flagTotal = true;
            }
            if (offset != null)
            {
                this._Offset = offset.Value;
                this._flagOffset = true;
            }
            if (limit != null)
            {
                this._Limit = limit.Value;
                this._flagLimit = true;
            }
        }

        /// <summary>
        /// The total number of matched entities. Returned by default, absent when the request sets total=false
        /// </summary>
        [DataMember(Name = "total", EmitDefaultValue = true)]
        public long? Total
        {
            get{ return _Total;}
            set
            {
                _Total = value;
                _flagTotal = true;
            }
        }
        private long? _Total;
        private bool _flagTotal;

        /// <summary>
        /// Whether Total is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Total was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTotal()
        {
            return _flagTotal;
        }
        /// <summary>
        /// The offset applied. Absent on an export (export=true)
        /// </summary>
        [DataMember(Name = "offset", EmitDefaultValue = true)]
        public int? Offset
        {
            get{ return _Offset;}
            set
            {
                _Offset = value;
                _flagOffset = true;
            }
        }
        private int? _Offset;
        private bool _flagOffset;

        /// <summary>
        /// Whether Offset is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Offset was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeOffset()
        {
            return _flagOffset;
        }
        /// <summary>
        /// The maximum number of entities returned. Absent on an export (export=true)
        /// </summary>
        [DataMember(Name = "limit", EmitDefaultValue = true)]
        public int? Limit
        {
            get{ return _Limit;}
            set
            {
                _Limit = value;
                _flagLimit = true;
            }
        }
        private int? _Limit;
        private bool _flagLimit;

        /// <summary>
        /// Whether Limit is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Limit was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLimit()
        {
            return _flagLimit;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class Pagination {\n");
            sb.Append("  Total: ").Append(Total).Append("\n");
            sb.Append("  Offset: ").Append(Offset).Append("\n");
            sb.Append("  Limit: ").Append(Limit).Append("\n");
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
