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
    /// The decoded contents of a Certificate Signing Request.
    /// </summary>
    [DataContract(Name = "CsrInfoResponse")]
    public partial class CsrInfoResponse : IValidatableObject
    {

        /// <summary>
        /// Gets or Sets PublicKeyAlgorithm
        /// </summary>

        [DataMember(Name = "publicKeyAlgorithm", EmitDefaultValue = true)]
        public PublicKeyAlgorithm? PublicKeyAlgorithm
        {
            get{ return _PublicKeyAlgorithm;}
            set
            {
                _PublicKeyAlgorithm = value;
                _flagPublicKeyAlgorithm = true;
            }
        }
        private PublicKeyAlgorithm? _PublicKeyAlgorithm;
        private bool _flagPublicKeyAlgorithm;

        /// <summary>
        /// Whether PublicKeyAlgorithm is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PublicKeyAlgorithm was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePublicKeyAlgorithm()
        {
            return _flagPublicKeyAlgorithm;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="CsrInfoResponse" /> class.
        /// </summary>
        /// <param name="subject">subject.</param>
        /// <param name="country">country.</param>
        /// <param name="state">state.</param>
        /// <param name="locality">locality.</param>
        /// <param name="organization">organization.</param>
        /// <param name="organizationalUnit">organizationalUnit.</param>
        /// <param name="commonName">commonName.</param>
        /// <param name="publicKeySize">The public key size, in bits.</param>
        /// <param name="publicKeyAlgorithm">publicKeyAlgorithm.</param>
        /// <param name="street">street.</param>
        /// <param name="postalCode">postalCode.</param>
        /// <param name="emailAddress">emailAddress.</param>
        /// <param name="altNames">altNames.</param>
        /// <param name="md5">md5.</param>
        /// <param name="sha256">sha256.</param>
        public CsrInfoResponse(
            string? subject = default,
            string? country = default,
            string? state = default,
            string? locality = default,
            string? organization = default,
            string? organizationalUnit = default,
            string? commonName = default,
            int? publicKeySize = default,
            PublicKeyAlgorithm? publicKeyAlgorithm = default,
            List<string>? street = default,
            string? postalCode = default,
            string? emailAddress = default,
            List<string>? altNames = default,
            string? md5 = default,
            string? sha256 = default)
        {
            this._Subject = subject;
            if (this.Subject != null)
            {
                this._flagSubject = true;
            }
            this._Country = country;
            if (this.Country != null)
            {
                this._flagCountry = true;
            }
            this._State = state;
            if (this.State != null)
            {
                this._flagState = true;
            }
            this._Locality = locality;
            if (this.Locality != null)
            {
                this._flagLocality = true;
            }
            this._Organization = organization;
            if (this.Organization != null)
            {
                this._flagOrganization = true;
            }
            this._OrganizationalUnit = organizationalUnit;
            if (this.OrganizationalUnit != null)
            {
                this._flagOrganizationalUnit = true;
            }
            this._CommonName = commonName;
            if (this.CommonName != null)
            {
                this._flagCommonName = true;
            }
            if (publicKeySize != null)
            {
                this._PublicKeySize = publicKeySize.Value;
                this._flagPublicKeySize = true;
            }
            if (publicKeyAlgorithm != null)
            {
                this._PublicKeyAlgorithm = publicKeyAlgorithm.Value;
                this._flagPublicKeyAlgorithm = true;
            }
            this._Street = street;
            if (this.Street != null)
            {
                this._flagStreet = true;
            }
            this._PostalCode = postalCode;
            if (this.PostalCode != null)
            {
                this._flagPostalCode = true;
            }
            this._EmailAddress = emailAddress;
            if (this.EmailAddress != null)
            {
                this._flagEmailAddress = true;
            }
            this._AltNames = altNames;
            if (this.AltNames != null)
            {
                this._flagAltNames = true;
            }
            this._Md5 = md5;
            if (this.Md5 != null)
            {
                this._flagMd5 = true;
            }
            this._Sha256 = sha256;
            if (this.Sha256 != null)
            {
                this._flagSha256 = true;
            }
        }

        /// <summary>
        /// Gets or Sets Subject
        /// </summary>
        [DataMember(Name = "subject", EmitDefaultValue = false)]
        public string? Subject
        {
            get{ return _Subject;}
            set
            {
                _Subject = value;
                _flagSubject = true;
            }
        }
        private string? _Subject;
        private bool _flagSubject;

        /// <summary>
        /// Whether Subject is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Subject was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeSubject()
        {
            return _flagSubject;
        }
        /// <summary>
        /// Gets or Sets Country
        /// </summary>
        [DataMember(Name = "country", EmitDefaultValue = false)]
        public string? Country
        {
            get{ return _Country;}
            set
            {
                _Country = value;
                _flagCountry = true;
            }
        }
        private string? _Country;
        private bool _flagCountry;

        /// <summary>
        /// Whether Country is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Country was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCountry()
        {
            return _flagCountry;
        }
        /// <summary>
        /// Gets or Sets State
        /// </summary>
        [DataMember(Name = "state", EmitDefaultValue = false)]
        public string? State
        {
            get{ return _State;}
            set
            {
                _State = value;
                _flagState = true;
            }
        }
        private string? _State;
        private bool _flagState;

        /// <summary>
        /// Whether State is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when State was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeState()
        {
            return _flagState;
        }
        /// <summary>
        /// Gets or Sets Locality
        /// </summary>
        [DataMember(Name = "locality", EmitDefaultValue = false)]
        public string? Locality
        {
            get{ return _Locality;}
            set
            {
                _Locality = value;
                _flagLocality = true;
            }
        }
        private string? _Locality;
        private bool _flagLocality;

        /// <summary>
        /// Whether Locality is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Locality was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLocality()
        {
            return _flagLocality;
        }
        /// <summary>
        /// Gets or Sets Organization
        /// </summary>
        [DataMember(Name = "organization", EmitDefaultValue = false)]
        public string? Organization
        {
            get{ return _Organization;}
            set
            {
                _Organization = value;
                _flagOrganization = true;
            }
        }
        private string? _Organization;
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
        /// Gets or Sets OrganizationalUnit
        /// </summary>
        [DataMember(Name = "organizationalUnit", EmitDefaultValue = false)]
        public string? OrganizationalUnit
        {
            get{ return _OrganizationalUnit;}
            set
            {
                _OrganizationalUnit = value;
                _flagOrganizationalUnit = true;
            }
        }
        private string? _OrganizationalUnit;
        private bool _flagOrganizationalUnit;

        /// <summary>
        /// Whether OrganizationalUnit is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when OrganizationalUnit was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeOrganizationalUnit()
        {
            return _flagOrganizationalUnit;
        }
        /// <summary>
        /// Gets or Sets CommonName
        /// </summary>
        [DataMember(Name = "commonName", EmitDefaultValue = false)]
        public string? CommonName
        {
            get{ return _CommonName;}
            set
            {
                _CommonName = value;
                _flagCommonName = true;
            }
        }
        private string? _CommonName;
        private bool _flagCommonName;

        /// <summary>
        /// Whether CommonName is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when CommonName was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCommonName()
        {
            return _flagCommonName;
        }
        /// <summary>
        /// The public key size, in bits
        /// </summary>
        [DataMember(Name = "publicKeySize", EmitDefaultValue = true)]
        public int? PublicKeySize
        {
            get{ return _PublicKeySize;}
            set
            {
                _PublicKeySize = value;
                _flagPublicKeySize = true;
            }
        }
        private int? _PublicKeySize;
        private bool _flagPublicKeySize;

        /// <summary>
        /// Whether PublicKeySize is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PublicKeySize was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePublicKeySize()
        {
            return _flagPublicKeySize;
        }
        /// <summary>
        /// Gets or Sets Street
        /// </summary>
        [DataMember(Name = "street", EmitDefaultValue = false)]
        public List<string>? Street
        {
            get{ return _Street;}
            set
            {
                _Street = value;
                _flagStreet = true;
            }
        }
        private List<string>? _Street;
        private bool _flagStreet;

        /// <summary>
        /// Whether Street is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Street was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeStreet()
        {
            return _flagStreet;
        }
        /// <summary>
        /// Gets or Sets PostalCode
        /// </summary>
        [DataMember(Name = "postalCode", EmitDefaultValue = false)]
        public string? PostalCode
        {
            get{ return _PostalCode;}
            set
            {
                _PostalCode = value;
                _flagPostalCode = true;
            }
        }
        private string? _PostalCode;
        private bool _flagPostalCode;

        /// <summary>
        /// Whether PostalCode is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when PostalCode was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePostalCode()
        {
            return _flagPostalCode;
        }
        /// <summary>
        /// Gets or Sets EmailAddress
        /// </summary>
        [DataMember(Name = "emailAddress", EmitDefaultValue = false)]
        public string? EmailAddress
        {
            get{ return _EmailAddress;}
            set
            {
                _EmailAddress = value;
                _flagEmailAddress = true;
            }
        }
        private string? _EmailAddress;
        private bool _flagEmailAddress;

        /// <summary>
        /// Whether EmailAddress is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when EmailAddress was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeEmailAddress()
        {
            return _flagEmailAddress;
        }
        /// <summary>
        /// Gets or Sets AltNames
        /// </summary>
        [DataMember(Name = "altNames", EmitDefaultValue = false)]
        public List<string>? AltNames
        {
            get{ return _AltNames;}
            set
            {
                _AltNames = value;
                _flagAltNames = true;
            }
        }
        private List<string>? _AltNames;
        private bool _flagAltNames;

        /// <summary>
        /// Whether AltNames is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when AltNames was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeAltNames()
        {
            return _flagAltNames;
        }
        /// <summary>
        /// Gets or Sets Md5
        /// </summary>
        [DataMember(Name = "md5", EmitDefaultValue = false)]
        public string? Md5
        {
            get{ return _Md5;}
            set
            {
                _Md5 = value;
                _flagMd5 = true;
            }
        }
        private string? _Md5;
        private bool _flagMd5;

        /// <summary>
        /// Whether Md5 is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Md5 was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeMd5()
        {
            return _flagMd5;
        }
        /// <summary>
        /// Gets or Sets Sha256
        /// </summary>
        [DataMember(Name = "sha256", EmitDefaultValue = false)]
        public string? Sha256
        {
            get{ return _Sha256;}
            set
            {
                _Sha256 = value;
                _flagSha256 = true;
            }
        }
        private string? _Sha256;
        private bool _flagSha256;

        /// <summary>
        /// Whether Sha256 is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Sha256 was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeSha256()
        {
            return _flagSha256;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CsrInfoResponse {\n");
            sb.Append("  Subject: ").Append(Subject).Append("\n");
            sb.Append("  Country: ").Append(Country).Append("\n");
            sb.Append("  State: ").Append(State).Append("\n");
            sb.Append("  Locality: ").Append(Locality).Append("\n");
            sb.Append("  Organization: ").Append(Organization).Append("\n");
            sb.Append("  OrganizationalUnit: ").Append(OrganizationalUnit).Append("\n");
            sb.Append("  CommonName: ").Append(CommonName).Append("\n");
            sb.Append("  PublicKeySize: ").Append(PublicKeySize).Append("\n");
            sb.Append("  PublicKeyAlgorithm: ").Append(PublicKeyAlgorithm).Append("\n");
            sb.Append("  Street: ").Append(Street).Append("\n");
            sb.Append("  PostalCode: ").Append(PostalCode).Append("\n");
            sb.Append("  EmailAddress: ").Append(EmailAddress).Append("\n");
            sb.Append("  AltNames: ").Append(AltNames).Append("\n");
            sb.Append("  Md5: ").Append(Md5).Append("\n");
            sb.Append("  Sha256: ").Append(Sha256).Append("\n");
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
