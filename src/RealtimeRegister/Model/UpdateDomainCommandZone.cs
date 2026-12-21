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
    /// DNS zone configuration supplied with an update-domain command.
    /// </summary>
    [DataContract(Name = "UpdateDomainCommandZone")]
    public partial class UpdateDomainCommandZone : IValidatableObject
    {

        /// <summary>
        /// DNS service to provision, defaults to BASIC for new zone, otherwise the service of the existing managed zone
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
        /// Initializes a new instance of the <see cref="UpdateDomainCommandZone" /> class.
        /// </summary>
        /// <param name="service">DNS service to provision, defaults to BASIC for new zone, otherwise the service of the existing managed zone.</param>
        /// <param name="template">The template to use, removes any existing records/master.</param>
        /// <param name="link">Unless false, the zone is linked to the template.</param>
        /// <param name="master">The IP address of the (hidden) master, removes any existing records/template.</param>
        /// <param name="dnssec">DNSSEC signing service for zone.</param>
        /// <param name="managed">Used to convert a managed zone to unmanaged by specifying as 'false'.</param>
        public UpdateDomainCommandZone(
            DnsService? service = default,
            string? template = default,
            bool? link = default,
            string? master = default,
            bool? dnssec = default,
            bool? managed = default)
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
            if (managed != null)
            {
                this._Managed = managed.Value;
                this._flagManaged = true;
            }
        }

        /// <summary>
        /// The template to use, removes any existing records/master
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
        /// The IP address of the (hidden) master, removes any existing records/template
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
        /// DNSSEC signing service for zone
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
        /// Used to convert a managed zone to unmanaged by specifying as 'false'
        /// </summary>
        [DataMember(Name = "managed", EmitDefaultValue = true)]
        public bool? Managed
        {
            get{ return _Managed;}
            set
            {
                _Managed = value;
                _flagManaged = true;
            }
        }
        private bool? _Managed;
        private bool _flagManaged;

        /// <summary>
        /// Whether Managed is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Managed was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeManaged()
        {
            return _flagManaged;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class UpdateDomainCommandZone {\n");
            sb.Append("  Service: ").Append(Service).Append("\n");
            sb.Append("  Template: ").Append(Template).Append("\n");
            sb.Append("  Link: ").Append(Link).Append("\n");
            sb.Append("  Master: ").Append(Master).Append("\n");
            sb.Append("  Dnssec: ").Append(Dnssec).Append("\n");
            sb.Append("  Managed: ").Append(Managed).Append("\n");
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
