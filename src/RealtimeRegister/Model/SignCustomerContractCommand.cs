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
    /// The command of a contract sign process.
    /// </summary>
    [DataContract(Name = "SignCustomerContractCommand")]
    public partial class SignCustomerContractCommand : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SignCustomerContractCommand" /> class.
        /// </summary>
        /// <param name="signeeName">signeeName.</param>
        /// <param name="signeeIp">signeeIp.</param>
        public SignCustomerContractCommand(
            string? signeeName = default,
            string? signeeIp = default)
        {
            this._SigneeName = signeeName;
            if (this.SigneeName != null)
            {
                this._flagSigneeName = true;
            }
            this._SigneeIp = signeeIp;
            if (this.SigneeIp != null)
            {
                this._flagSigneeIp = true;
            }
        }

        /// <summary>
        /// Gets or Sets SigneeName
        /// </summary>
        [DataMember(Name = "signeeName", EmitDefaultValue = false)]
        public string? SigneeName
        {
            get{ return _SigneeName;}
            set
            {
                _SigneeName = value;
                _flagSigneeName = true;
            }
        }
        private string? _SigneeName;
        private bool _flagSigneeName;

        /// <summary>
        /// Whether SigneeName is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when SigneeName was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeSigneeName()
        {
            return _flagSigneeName;
        }
        /// <summary>
        /// Gets or Sets SigneeIp
        /// </summary>
        [DataMember(Name = "signeeIp", EmitDefaultValue = false)]
        public string? SigneeIp
        {
            get{ return _SigneeIp;}
            set
            {
                _SigneeIp = value;
                _flagSigneeIp = true;
            }
        }
        private string? _SigneeIp;
        private bool _flagSigneeIp;

        /// <summary>
        /// Whether SigneeIp is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when SigneeIp was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeSigneeIp()
        {
            return _flagSigneeIp;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SignCustomerContractCommand {\n");
            sb.Append("  SigneeName: ").Append(SigneeName).Append("\n");
            sb.Append("  SigneeIp: ").Append(SigneeIp).Append("\n");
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
