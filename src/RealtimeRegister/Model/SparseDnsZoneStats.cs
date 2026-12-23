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
    /// <para>DNS zone statistics</para><para>The shape a <c>fields</c> selection answers with: DnsZoneStats with every property optional. Only the guarantee differs - the properties, their types and their documentation are the same. Ask without <c>fields</c> to get a full DnsZoneStats and its guarantees back.</para>
    /// </summary>
    [DataContract(Name = "SparseDnsZoneStats")]
    public partial class SparseDnsZoneStats : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SparseDnsZoneStats" /> class.
        /// </summary>
        /// <param name="queries">Queries statistics.</param>
        public SparseDnsZoneStats(
            List<DnsZoneQueryCount>? queries = default)
        {
            this._Queries = queries;
            if (this.Queries != null)
            {
                this._flagQueries = true;
            }
        }

        /// <summary>
        /// Queries statistics
        /// </summary>
        [DataMember(Name = "queries", EmitDefaultValue = false)]
        public List<DnsZoneQueryCount>? Queries
        {
            get{ return _Queries;}
            set
            {
                _Queries = value;
                _flagQueries = true;
            }
        }
        private List<DnsZoneQueryCount>? _Queries;
        private bool _flagQueries;

        /// <summary>
        /// Whether Queries is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Queries was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeQueries()
        {
            return _flagQueries;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SparseDnsZoneStats {\n");
            sb.Append("  Queries: ").Append(Queries).Append("\n");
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
