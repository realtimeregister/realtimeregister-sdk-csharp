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
    /// DNS zone configuration supplied with a domain command.
    /// </summary>
    [DataContract(Name = "CommandZone")]
    public partial class CommandZone : IValidatableObject
    {

        /// <summary>
        /// DNS service to provision, defaults to BASIC
        /// </summary>

        [DataMember(Name = "service", EmitDefaultValue = true)]
        public DnsService? Service
        {
            get{ return _Service;}
            set
            {
                _Service = value;
                _flagService = true;
            }
        }
        private DnsService? _Service;
        private bool _flagService;

        /// <summary>
        /// Whether Service is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Service was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeService()
        {
            return _flagService;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="CommandZone" /> class.
        /// </summary>
        /// <param name="service">DNS service to provision, defaults to BASIC.</param>
        /// <param name="template">In case of a new zone, the template to use.</param>
        /// <param name="link">Unless false, the zone is linked to the template.</param>
        /// <param name="master">In case of a new zone, the IP address of the (hidden) master.</param>
        /// <param name="dnssec">In case of a new zone, provision zone with DNSSEC.</param>
        public CommandZone(
            DnsService? service = default,
            string? template = default,
            bool? link = default,
            string? master = default,
            bool? dnssec = default)
        {
            if (service != null)
            {
                this._Service = service.Value;
                this._flagService = true;
            }
            this._Template = template;
            if (this.Template != null)
            {
                this._flagTemplate = true;
            }
            if (link != null)
            {
                this._Link = link.Value;
                this._flagLink = true;
            }
            this._Master = master;
            if (this.Master != null)
            {
                this._flagMaster = true;
            }
            if (dnssec != null)
            {
                this._Dnssec = dnssec.Value;
                this._flagDnssec = true;
            }
        }

        /// <summary>
        /// In case of a new zone, the template to use
        /// </summary>
        [DataMember(Name = "template", EmitDefaultValue = false)]
        public string? Template
        {
            get{ return _Template;}
            set
            {
                _Template = value;
                _flagTemplate = true;
            }
        }
        private string? _Template;
        private bool _flagTemplate;

        /// <summary>
        /// Whether Template is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Template was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeTemplate()
        {
            return _flagTemplate;
        }
        /// <summary>
        /// Unless false, the zone is linked to the template
        /// </summary>
        [DataMember(Name = "link", EmitDefaultValue = true)]
        public bool? Link
        {
            get{ return _Link;}
            set
            {
                _Link = value;
                _flagLink = true;
            }
        }
        private bool? _Link;
        private bool _flagLink;

        /// <summary>
        /// Whether Link is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Link was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLink()
        {
            return _flagLink;
        }
        /// <summary>
        /// In case of a new zone, the IP address of the (hidden) master
        /// </summary>
        [DataMember(Name = "master", EmitDefaultValue = false)]
        public string? Master
        {
            get{ return _Master;}
            set
            {
                _Master = value;
                _flagMaster = true;
            }
        }
        private string? _Master;
        private bool _flagMaster;

        /// <summary>
        /// Whether Master is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Master was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMaster()
        {
            return _flagMaster;
        }
        /// <summary>
        /// In case of a new zone, provision zone with DNSSEC
        /// </summary>
        [DataMember(Name = "dnssec", EmitDefaultValue = true)]
        public bool? Dnssec
        {
            get{ return _Dnssec;}
            set
            {
                _Dnssec = value;
                _flagDnssec = true;
            }
        }
        private bool? _Dnssec;
        private bool _flagDnssec;

        /// <summary>
        /// Whether Dnssec is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Dnssec was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDnssec()
        {
            return _flagDnssec;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CommandZone {\n");
            sb.Append("  Service: ").Append(Service).Append("\n");
            sb.Append("  Template: ").Append(Template).Append("\n");
            sb.Append("  Link: ").Append(Link).Append("\n");
            sb.Append("  Master: ").Append(Master).Append("\n");
            sb.Append("  Dnssec: ").Append(Dnssec).Append("\n");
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
            // Template (string) maxLength
            if (this.Template != null && this.Template.Length > 40)
            {
                yield return new ValidationResult("Invalid value for Template, length must be less than 40.", new [] { "Template" });
            }

            // Template (string) minLength
            if (this.Template != null && this.Template.Length < 3)
            {
                yield return new ValidationResult("Invalid value for Template, length must be greater than 3.", new [] { "Template" });
            }

            yield break;
        }
    }

}
