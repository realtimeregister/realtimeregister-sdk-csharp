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
    /// DnsZoneQueryCount
    /// </summary>
    [DataContract(Name = "DnsZoneQueryCount")]
    public partial class DnsZoneQueryCount : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DnsZoneQueryCount" /> class.
        /// </summary>
        /// <param name="date">date.</param>
        /// <param name="qcount">qcount.</param>
        /// <param name="nxcount">nxcount.</param>
        public DnsZoneQueryCount(
            string? date = default,
            decimal? qcount = default,
            decimal? nxcount = default)
        {
            this._Date = date;
            if (this.Date != null)
            {
                this._flagDate = true;
            }
            if (qcount != null)
            {
                this._Qcount = qcount.Value;
                this._flagQcount = true;
            }
            if (nxcount != null)
            {
                this._Nxcount = nxcount.Value;
                this._flagNxcount = true;
            }
        }

        /// <summary>
        /// Gets or Sets Date
        /// </summary>
        [DataMember(Name = "date", EmitDefaultValue = false)]
        public string? Date
        {
            get{ return _Date;}
            set
            {
                _Date = value;
                _flagDate = true;
            }
        }
        private string? _Date;
        private bool _flagDate;

        /// <summary>
        /// Whether Date is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Date was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDate()
        {
            return _flagDate;
        }
        /// <summary>
        /// Gets or Sets Qcount
        /// </summary>
        [DataMember(Name = "qcount", EmitDefaultValue = true)]
        public decimal? Qcount
        {
            get{ return _Qcount;}
            set
            {
                _Qcount = value;
                _flagQcount = true;
            }
        }
        private decimal? _Qcount;
        private bool _flagQcount;

        /// <summary>
        /// Whether Qcount is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Qcount was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeQcount()
        {
            return _flagQcount;
        }
        /// <summary>
        /// Gets or Sets Nxcount
        /// </summary>
        [DataMember(Name = "nxcount", EmitDefaultValue = true)]
        public decimal? Nxcount
        {
            get{ return _Nxcount;}
            set
            {
                _Nxcount = value;
                _flagNxcount = true;
            }
        }
        private decimal? _Nxcount;
        private bool _flagNxcount;

        /// <summary>
        /// Whether Nxcount is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Nxcount was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeNxcount()
        {
            return _flagNxcount;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class DnsZoneQueryCount {\n");
            sb.Append("  Date: ").Append(Date).Append("\n");
            sb.Append("  Qcount: ").Append(Qcount).Append("\n");
            sb.Append("  Nxcount: ").Append(Nxcount).Append("\n");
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
