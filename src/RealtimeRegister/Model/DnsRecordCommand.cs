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
    /// A DNS record
    /// </summary>
    [DataContract(Name = "DnsRecordCommand")]
    public partial class DnsRecordCommand : IValidatableObject
    {

        /// <summary>
        /// The record type
        /// </summary>

        [DataMember(Name = "type", IsRequired = true, EmitDefaultValue = true)]
        public DnsRecordType Type
        {
            get{ return _Type;}
            set
            {
                _Type = value;
                _flagType = true;
            }
        }
        private DnsRecordType _Type;
        private bool _flagType;

        /// <summary>
        /// Whether Type is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Type was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeType()
        {
            return _flagType;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="DnsRecordCommand" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected DnsRecordCommand() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="DnsRecordCommand" /> class.
        /// </summary>
        /// <param name="type">The record type (required).</param>
        /// <param name="content">Type specific content of the record (required).</param>
        /// <param name="name">The record name. ##DOMAIN## will be replaced by the domain name to which this template will be applied (required).</param>
        /// <param name="ttl">The duration that the record may be cached, in seconds (if not set, the default ttl of the template is used).</param>
        /// <param name="prio">The priority, mandatory if "type" is MX or SRV.</param>
        public DnsRecordCommand(
            DnsRecordType type,
            string content,
            string name,
            int? ttl = default,
            int? prio = default)
        {
            this._Type = type;
            this._flagType = true;
            // to ensure "content" is required (not null)
            if (content == null)
            {
                throw new ArgumentNullException(nameof(content), "DnsRecordCommand requires content");
            }
            this._Content = content;
            this._flagContent = true;
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name), "DnsRecordCommand requires name");
            }
            this._Name = name;
            this._flagName = true;
            if (ttl != null)
            {
                this._Ttl = ttl.Value;
                this._flagTtl = true;
            }
            if (prio != null)
            {
                this._Prio = prio.Value;
                this._flagPrio = true;
            }
        }

        /// <summary>
        /// Type specific content of the record
        /// </summary>
        [DataMember(Name = "content", IsRequired = true, EmitDefaultValue = true)]
        public string Content
        {
            get{ return _Content;}
            set
            {
                _Content = value;
                _flagContent = true;
            }
        }
        private string _Content;
        private bool _flagContent;

        /// <summary>
        /// Whether Content is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Content was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeContent()
        {
            return _flagContent;
        }
        /// <summary>
        /// The record name. ##DOMAIN## will be replaced by the domain name to which this template will be applied
        /// </summary>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        public string Name
        {
            get{ return _Name;}
            set
            {
                _Name = value;
                _flagName = true;
            }
        }
        private string _Name;
        private bool _flagName;

        /// <summary>
        /// Whether Name is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Name was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeName()
        {
            return _flagName;
        }
        /// <summary>
        /// The duration that the record may be cached, in seconds (if not set, the default ttl of the template is used)
        /// </summary>
        [DataMember(Name = "ttl", EmitDefaultValue = true)]
        public int? Ttl
        {
            get{ return _Ttl;}
            set
            {
                _Ttl = value;
                _flagTtl = true;
            }
        }
        private int? _Ttl;
        private bool _flagTtl;

        /// <summary>
        /// Whether Ttl is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Ttl was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTtl()
        {
            return _flagTtl;
        }
        /// <summary>
        /// The priority, mandatory if "type" is MX or SRV
        /// </summary>
        [DataMember(Name = "prio", EmitDefaultValue = true)]
        public int? Prio
        {
            get{ return _Prio;}
            set
            {
                _Prio = value;
                _flagPrio = true;
            }
        }
        private int? _Prio;
        private bool _flagPrio;

        /// <summary>
        /// Whether Prio is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Prio was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePrio()
        {
            return _flagPrio;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class DnsRecordCommand {\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Content: ").Append(Content).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Ttl: ").Append(Ttl).Append("\n");
            sb.Append("  Prio: ").Append(Prio).Append("\n");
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
            // Ttl (int) maximum
            if (this.Ttl > (int)2419200)
            {
                yield return new ValidationResult("Invalid value for Ttl, must be a value less than or equal to 2419200.", new [] { "Ttl" });
            }

            // Ttl (int) minimum
            if (this.Ttl < (int)60)
            {
                yield return new ValidationResult("Invalid value for Ttl, must be a value greater than or equal to 60.", new [] { "Ttl" });
            }

            // Prio (int) maximum
            if (this.Prio > (int)65535)
            {
                yield return new ValidationResult("Invalid value for Prio, must be a value less than or equal to 65535.", new [] { "Prio" });
            }

            // Prio (int) minimum
            if (this.Prio < (int)0)
            {
                yield return new ValidationResult("Invalid value for Prio, must be a value greater than or equal to 0.", new [] { "Prio" });
            }

            yield break;
        }
    }

}
