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
    /// SslValidationResponse
    /// </summary>
    [DataContract(Name = "SslValidationResponse")]
    public partial class SslValidationResponse : IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Organization
        /// </summary>

        [DataMember(Name = "organization", EmitDefaultValue = true)]
        public ValidationStatus? Organization
        {
            get{ return _Organization;}
            set
            {
                _Organization = value;
                _flagOrganization = true;
            }
        }
        private ValidationStatus? _Organization;
        private bool _flagOrganization;

        /// <summary>
        /// Whether Organization is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Organization was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeOrganization()
        {
            return _flagOrganization;
        }

        /// <summary>
        /// Gets or Sets Docs
        /// </summary>

        [DataMember(Name = "docs", EmitDefaultValue = true)]
        public ValidationStatus? Docs
        {
            get{ return _Docs;}
            set
            {
                _Docs = value;
                _flagDocs = true;
            }
        }
        private ValidationStatus? _Docs;
        private bool _flagDocs;

        /// <summary>
        /// Whether Docs is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Docs was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDocs()
        {
            return _flagDocs;
        }

        /// <summary>
        /// Gets or Sets Voice
        /// </summary>

        [DataMember(Name = "voice", EmitDefaultValue = true)]
        public ValidationStatus? Voice
        {
            get{ return _Voice;}
            set
            {
                _Voice = value;
                _flagVoice = true;
            }
        }
        private ValidationStatus? _Voice;
        private bool _flagVoice;

        /// <summary>
        /// Whether Voice is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Voice was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeVoice()
        {
            return _flagVoice;
        }

        /// <summary>
        /// Gets or Sets Whois
        /// </summary>

        [DataMember(Name = "whois", EmitDefaultValue = true)]
        public ValidationStatus? Whois
        {
            get{ return _Whois;}
            set
            {
                _Whois = value;
                _flagWhois = true;
            }
        }
        private ValidationStatus? _Whois;
        private bool _flagWhois;

        /// <summary>
        /// Whether Whois is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Whois was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeWhois()
        {
            return _flagWhois;
        }

        /// <summary>
        /// Gets or Sets Agreement
        /// </summary>

        [DataMember(Name = "agreement", EmitDefaultValue = true)]
        public ValidationStatus? Agreement
        {
            get{ return _Agreement;}
            set
            {
                _Agreement = value;
                _flagAgreement = true;
            }
        }
        private ValidationStatus? _Agreement;
        private bool _flagAgreement;

        /// <summary>
        /// Whether Agreement is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Agreement was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAgreement()
        {
            return _flagAgreement;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="SslValidationResponse" /> class.
        /// </summary>
        /// <param name="organization">organization.</param>
        /// <param name="docs">docs.</param>
        /// <param name="voice">voice.</param>
        /// <param name="whois">whois.</param>
        /// <param name="agreement">agreement.</param>
        /// <param name="dcv">dcv.</param>
        public SslValidationResponse(
            ValidationStatus? organization = default,
            ValidationStatus? docs = default,
            ValidationStatus? voice = default,
            ValidationStatus? whois = default,
            ValidationStatus? agreement = default,
            List<SslDcvValidationResponse>? dcv = default)
        {
            if (organization != null)
            {
                this._Organization = organization.Value;
                this._flagOrganization = true;
            }
            if (docs != null)
            {
                this._Docs = docs.Value;
                this._flagDocs = true;
            }
            if (voice != null)
            {
                this._Voice = voice.Value;
                this._flagVoice = true;
            }
            if (whois != null)
            {
                this._Whois = whois.Value;
                this._flagWhois = true;
            }
            if (agreement != null)
            {
                this._Agreement = agreement.Value;
                this._flagAgreement = true;
            }
            this._Dcv = dcv;
            if (this.Dcv != null)
            {
                this._flagDcv = true;
            }
        }

        /// <summary>
        /// Gets or Sets Dcv
        /// </summary>
        [DataMember(Name = "dcv", EmitDefaultValue = false)]
        public List<SslDcvValidationResponse>? Dcv
        {
            get{ return _Dcv;}
            set
            {
                _Dcv = value;
                _flagDcv = true;
            }
        }
        private List<SslDcvValidationResponse>? _Dcv;
        private bool _flagDcv;

        /// <summary>
        /// Whether Dcv is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Dcv was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDcv()
        {
            return _flagDcv;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SslValidationResponse {\n");
            sb.Append("  Organization: ").Append(Organization).Append("\n");
            sb.Append("  Docs: ").Append(Docs).Append("\n");
            sb.Append("  Voice: ").Append(Voice).Append("\n");
            sb.Append("  Whois: ").Append(Whois).Append("\n");
            sb.Append("  Agreement: ").Append(Agreement).Append("\n");
            sb.Append("  Dcv: ").Append(Dcv).Append("\n");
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
