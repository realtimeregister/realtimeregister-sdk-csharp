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
using JsonSubTypes;
using System.ComponentModel.DataAnnotations;
using FileParameter = RealtimeRegister.Client.FileParameter;
using OpenAPIDateConverter = RealtimeRegister.Client.OpenAPIDateConverter;

namespace RealtimeRegister.Model
{
    /// <summary>
    /// <para>This error is caused by a mechanism designed to prevent unintentional charges to your account, in certain cases we need explicit consent to charges being made. Generally speaking actions you explicitly request and are commonly charged do not need consent, implicit charges need consent. Within the response body a quote for the requested action is included.</para><para>Renew domain, automatic domain renewal and restore domain never need explicit consent, you have already consented to the charges when the domain was created or transferred.</para><para>When needed you can further restrict yourself by adding billables that normally do not need consent with a quantity of zero (0), when you do this and a billable of that type would need be charged it will trigger this error.</para><para>*<b>Requests using this mechanism</b>*</para><list type="table"><listheader><term>Request</term><description>Actions without need for consent, Actions with need for consent</description></listheader><item><term>Register domain</term><description>CREATE (non-premium), RENEW, PRIVACY_PROTECT, LOCAL_CONTACT, CREATE (premium)</description></item><item><term>Update domain</term><description>UPDATE, REGISTRANT_CHANGE, PRIVACY_PROTECT, LOCAL_CONTACT</description></item><item><term>Renew domain</term><description>RENEW (non-premium), RENEW (premium)</description></item><item><term>Transfer domain</term><description>TRANSFER (non-premium), RENEW, PRIVACY_PROTECT, TRANSFER (premium), LOCAL_CONTACT, TRANSFER_RESTORE</description></item></list>
    /// </summary>
    [DataContract(Name = "BillableAcknowledgmentNeededDetails")]
    public partial class BillableAcknowledgmentNeededDetails : SrsError, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BillableAcknowledgmentNeededDetails" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected BillableAcknowledgmentNeededDetails() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="BillableAcknowledgmentNeededDetails" /> class.
        /// </summary>
        /// <param name="quote">The quote (required).</param>
        /// <param name="type">The type of error (required) (by default the one value the api gives this type, when there is only one).</param>
        /// <param name="message">The textual error message (required).</param>
        public BillableAcknowledgmentNeededDetails(
            Quote quote,
            string message,
            string? type = default) : base(
            type: type,
            message: message)
        {
            // to ensure "quote" is required (not null)
            if (quote == null)
            {
                throw new ArgumentNullException(nameof(quote), "BillableAcknowledgmentNeededDetails requires quote");
            }
            this._Quote = quote;
            this._flagQuote = true;
        }

        /// <summary>
        /// The quote
        /// </summary>
        [DataMember(Name = "quote", IsRequired = true, EmitDefaultValue = true)]
        public Quote Quote
        {
            get{ return _Quote;}
            set
            {
                _Quote = value;
                _flagQuote = true;
            }
        }
        private Quote _Quote;
        private bool _flagQuote;

        /// <summary>
        /// Whether Quote is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Quote was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeQuote()
        {
            return _flagQuote;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class BillableAcknowledgmentNeededDetails {\n");
            sb.Append("  ").Append(base.ToString().Replace("\n", "\n  ")).Append("\n");
            sb.Append("  Quote: ").Append(Quote).Append("\n");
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
            return this.BaseValidate(validationContext);
        }

        /// <summary>
        /// To validate all properties of the instance
        /// </summary>
        /// <param name="validationContext">Validation context</param>
        /// <returns>Validation Result</returns>
        protected new IEnumerable<ValidationResult> BaseValidate(ValidationContext validationContext)
        {
            foreach (var x in base.BaseValidate(validationContext))
            {
                yield return x;
            }
            yield break;
        }
    }

}
