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
    /// <para>The response follows the generic listing response format, each item in the entities element is in the response format of the get request</para><para>The shape a <c>fields</c> selection answers with: DnsTemplatesList with every property optional. Only the guarantee differs - the properties, their types and their documentation are the same. Ask without <c>fields</c> to get a full DnsTemplatesList and its guarantees back.</para>
    /// </summary>
    [DataContract(Name = "SparseDnsTemplatesList")]
    public partial class SparseDnsTemplatesList : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SparseDnsTemplatesList" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected SparseDnsTemplatesList() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="SparseDnsTemplatesList" /> class.
        /// </summary>
        /// <param name="pagination">pagination (required).</param>
        /// <param name="entities">The DNS templates matching the request (required).</param>
        public SparseDnsTemplatesList(
            Pagination pagination,
            List<SparseDnsTemplate>? entities = default)
        {
            // to ensure "pagination" is required (not null)
            if (pagination == null)
            {
                throw new ArgumentNullException(nameof(pagination), "SparseDnsTemplatesList requires pagination");
            }
            this._Pagination = pagination;
            this._flagPagination = true;
            entities ??= new List<SparseDnsTemplate>();
            this._Entities = entities;
            this._flagEntities = true;
        }

        /// <summary>
        /// Gets or Sets Pagination
        /// </summary>
        [DataMember(Name = "pagination", IsRequired = true, EmitDefaultValue = true)]
        public Pagination Pagination
        {
            get{ return _Pagination;}
            set
            {
                _Pagination = value;
                _flagPagination = true;
            }
        }
        private Pagination _Pagination;
        private bool _flagPagination;

        /// <summary>
        /// Whether Pagination is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Pagination was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePagination()
        {
            return _flagPagination;
        }
        /// <summary>
        /// The DNS templates matching the request
        /// </summary>
        [DataMember(Name = "entities", EmitDefaultValue = true)]
        public List<SparseDnsTemplate> Entities
        {
            get{ return _Entities;}
            set
            {
                _Entities = value;
                _flagEntities = true;
            }
        }
        private List<SparseDnsTemplate> _Entities = new List<SparseDnsTemplate>();
        private bool _flagEntities = true;

        /// <summary>
        /// Whether Entities is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Entities was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeEntities()
        {
            return _flagEntities;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SparseDnsTemplatesList {\n");
            sb.Append("  Pagination: ").Append(Pagination).Append("\n");
            sb.Append("  Entities: ").Append(Entities).Append("\n");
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
