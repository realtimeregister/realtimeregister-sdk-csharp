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
    /// Response containing a price quote.
    /// </summary>
    [DataContract(Name = "QuoteResponse")]
    public partial class QuoteResponse : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="QuoteResponse" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected QuoteResponse() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="QuoteResponse" /> class.
        /// </summary>
        /// <param name="command">The command that was quoted (required).</param>
        /// <param name="quote">The quote for the command (required).</param>
        public QuoteResponse(
            string command,
            Quote quote)
        {
            // to ensure "command" is required (not null)
            if (command == null)
            {
                throw new ArgumentNullException(nameof(command), "QuoteResponse requires command");
            }
            this._Command = command;
            this._flagCommand = true;
            // to ensure "quote" is required (not null)
            if (quote == null)
            {
                throw new ArgumentNullException(nameof(quote), "QuoteResponse requires quote");
            }
            this._Quote = quote;
            this._flagQuote = true;
        }

        /// <summary>
        /// The command that was quoted
        /// </summary>
        [DataMember(Name = "command", IsRequired = true, EmitDefaultValue = true)]
        public string Command
        {
            get{ return _Command;}
            set
            {
                _Command = value;
                _flagCommand = true;
            }
        }
        private string _Command;
        private bool _flagCommand;

        /// <summary>
        /// Whether Command is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Command was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCommand()
        {
            return _flagCommand;
        }
        /// <summary>
        /// The quote for the command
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
            sb.Append("class QuoteResponse {\n");
            sb.Append("  Command: ").Append(Command).Append("\n");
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
            yield break;
        }
    }

}
