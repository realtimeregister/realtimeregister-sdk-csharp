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
    /// An abuse indicator found for a domain
    /// </summary>
    [DataContract(Name = "AbuseDomainNotificationIndicator")]
    public partial class AbuseDomainNotificationIndicator : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AbuseDomainNotificationIndicator" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AbuseDomainNotificationIndicator() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AbuseDomainNotificationIndicator" /> class.
        /// </summary>
        /// <param name="category">The category of the abuse (required).</param>
        /// <param name="details">A URL with the details of the abuse.</param>
        /// <param name="feed">The name of the feed that reported the abuse (required).</param>
        /// <param name="indicator">The indicator, for example the URL that was flagged (required).</param>
        /// <param name="risk">The risk level (required).</param>
        /// <param name="type">The type of the indicator (required).</param>
        public AbuseDomainNotificationIndicator(
            string category,
            string feed,
            string indicator,
            string risk,
            string type,
            string? details = default)
        {
            // to ensure "category" is required (not null)
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category), "AbuseDomainNotificationIndicator requires category");
            }
            this._Category = category;
            this._flagCategory = true;
            // to ensure "feed" is required (not null)
            if (feed == null)
            {
                throw new ArgumentNullException(nameof(feed), "AbuseDomainNotificationIndicator requires feed");
            }
            this._Feed = feed;
            this._flagFeed = true;
            // to ensure "indicator" is required (not null)
            if (indicator == null)
            {
                throw new ArgumentNullException(nameof(indicator), "AbuseDomainNotificationIndicator requires indicator");
            }
            this._Indicator = indicator;
            this._flagIndicator = true;
            // to ensure "risk" is required (not null)
            if (risk == null)
            {
                throw new ArgumentNullException(nameof(risk), "AbuseDomainNotificationIndicator requires risk");
            }
            this._Risk = risk;
            this._flagRisk = true;
            // to ensure "type" is required (not null)
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type), "AbuseDomainNotificationIndicator requires type");
            }
            this._Type = type;
            this._flagType = true;
            this._Details = details;
            if (this.Details != null)
            {
                this._flagDetails = true;
            }
        }

        /// <summary>
        /// The category of the abuse
        /// </summary>
        [DataMember(Name = "category", IsRequired = true, EmitDefaultValue = true)]
        public string Category
        {
            get{ return _Category;}
            set
            {
                _Category = value;
                _flagCategory = true;
            }
        }
        private string _Category;
        private bool _flagCategory;

        /// <summary>
        /// Whether Category is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Category was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCategory()
        {
            return _flagCategory;
        }
        /// <summary>
        /// A URL with the details of the abuse
        /// </summary>
        [DataMember(Name = "details", EmitDefaultValue = false)]
        public string? Details
        {
            get{ return _Details;}
            set
            {
                _Details = value;
                _flagDetails = true;
            }
        }
        private string? _Details;
        private bool _flagDetails;

        /// <summary>
        /// Whether Details is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Details was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeDetails()
        {
            return _flagDetails;
        }
        /// <summary>
        /// The name of the feed that reported the abuse
        /// </summary>
        [DataMember(Name = "feed", IsRequired = true, EmitDefaultValue = true)]
        public string Feed
        {
            get{ return _Feed;}
            set
            {
                _Feed = value;
                _flagFeed = true;
            }
        }
        private string _Feed;
        private bool _flagFeed;

        /// <summary>
        /// Whether Feed is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Feed was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeFeed()
        {
            return _flagFeed;
        }
        /// <summary>
        /// The indicator, for example the URL that was flagged
        /// </summary>
        [DataMember(Name = "indicator", IsRequired = true, EmitDefaultValue = true)]
        public string Indicator
        {
            get{ return _Indicator;}
            set
            {
                _Indicator = value;
                _flagIndicator = true;
            }
        }
        private string _Indicator;
        private bool _flagIndicator;

        /// <summary>
        /// Whether Indicator is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Indicator was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeIndicator()
        {
            return _flagIndicator;
        }
        /// <summary>
        /// The risk level
        /// </summary>
        [DataMember(Name = "risk", IsRequired = true, EmitDefaultValue = true)]
        public string Risk
        {
            get{ return _Risk;}
            set
            {
                _Risk = value;
                _flagRisk = true;
            }
        }
        private string _Risk;
        private bool _flagRisk;

        /// <summary>
        /// Whether Risk is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Risk was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeRisk()
        {
            return _flagRisk;
        }
        /// <summary>
        /// The type of the indicator
        /// </summary>
        [DataMember(Name = "type", IsRequired = true, EmitDefaultValue = true)]
        public string Type
        {
            get{ return _Type;}
            set
            {
                _Type = value;
                _flagType = true;
            }
        }
        private string _Type;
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class AbuseDomainNotificationIndicator {\n");
            sb.Append("  Category: ").Append(Category).Append("\n");
            sb.Append("  Details: ").Append(Details).Append("\n");
            sb.Append("  Feed: ").Append(Feed).Append("\n");
            sb.Append("  Indicator: ").Append(Indicator).Append("\n");
            sb.Append("  Risk: ").Append(Risk).Append("\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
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
