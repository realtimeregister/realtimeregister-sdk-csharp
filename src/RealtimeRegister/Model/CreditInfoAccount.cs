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
    /// The credit for one currency account
    /// </summary>
    [DataContract(Name = "CreditInfoAccount")]
    public partial class CreditInfoAccount : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreditInfoAccount" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CreditInfoAccount() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreditInfoAccount" /> class.
        /// </summary>
        /// <param name="currency">The currency (required).</param>
        /// <param name="balance">The balance in the specified currency account, in cents (required).</param>
        /// <param name="reservation">The reservation in the specified currency account, in cents. This corresponds to funds reserved for in-process transactions (required).</param>
        /// <param name="locked">The locked funds in the specified currency, in cents. This will get credited to the customers account when it gets approved by the authorised person (required).</param>
        /// <param name="primary">Whether this is the primary currency account.</param>
        public CreditInfoAccount(
            string currency,
            long balance,
            long reservation,
            long locked,
            bool? primary = default)
        {
            // to ensure "currency" is required (not null)
            if (currency == null)
            {
                throw new ArgumentNullException(nameof(currency), "CreditInfoAccount requires currency");
            }
            this._Currency = currency;
            this._flagCurrency = true;
            this._Balance = balance;
            this._flagBalance = true;
            this._Reservation = reservation;
            this._flagReservation = true;
            this._Locked = locked;
            this._flagLocked = true;
            if (primary != null)
            {
                this._Primary = primary.Value;
                this._flagPrimary = true;
            }
        }

        /// <summary>
        /// The currency
        /// </summary>
        [DataMember(Name = "currency", IsRequired = true, EmitDefaultValue = true)]
        public string Currency
        {
            get{ return _Currency;}
            set
            {
                _Currency = value;
                _flagCurrency = true;
            }
        }
        private string _Currency;
        private bool _flagCurrency;

        /// <summary>
        /// Whether Currency is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Currency was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeCurrency()
        {
            return _flagCurrency;
        }
        /// <summary>
        /// The balance in the specified currency account, in cents
        /// </summary>
        [DataMember(Name = "balance", IsRequired = true, EmitDefaultValue = true)]
        public long Balance
        {
            get{ return _Balance;}
            set
            {
                _Balance = value;
                _flagBalance = true;
            }
        }
        private long _Balance;
        private bool _flagBalance;

        /// <summary>
        /// Whether Balance is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Balance was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeBalance()
        {
            return _flagBalance;
        }
        /// <summary>
        /// The reservation in the specified currency account, in cents. This corresponds to funds reserved for in-process transactions
        /// </summary>
        [DataMember(Name = "reservation", IsRequired = true, EmitDefaultValue = true)]
        public long Reservation
        {
            get{ return _Reservation;}
            set
            {
                _Reservation = value;
                _flagReservation = true;
            }
        }
        private long _Reservation;
        private bool _flagReservation;

        /// <summary>
        /// Whether Reservation is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Reservation was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeReservation()
        {
            return _flagReservation;
        }
        /// <summary>
        /// The locked funds in the specified currency, in cents. This will get credited to the customers account when it gets approved by the authorised person
        /// </summary>
        [DataMember(Name = "locked", IsRequired = true, EmitDefaultValue = true)]
        public long Locked
        {
            get{ return _Locked;}
            set
            {
                _Locked = value;
                _flagLocked = true;
            }
        }
        private long _Locked;
        private bool _flagLocked;

        /// <summary>
        /// Whether Locked is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Locked was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializeLocked()
        {
            return _flagLocked;
        }
        /// <summary>
        /// Whether this is the primary currency account
        /// </summary>
        [DataMember(Name = "primary", EmitDefaultValue = true)]
        public bool? Primary
        {
            get{ return _Primary;}
            set
            {
                _Primary = value;
                _flagPrimary = true;
            }
        }
        private bool? _Primary;
        private bool _flagPrimary;

        /// <summary>
        /// Whether Primary is serialized: true once it was set, by a setter, the
        /// constructor or the json it was read from.
        /// </summary>
        /// <returns>true when Primary was set</returns>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public bool ShouldSerializePrimary()
        {
            return _flagPrimary;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreditInfoAccount {\n");
            sb.Append("  Currency: ").Append(Currency).Append("\n");
            sb.Append("  Balance: ").Append(Balance).Append("\n");
            sb.Append("  Reservation: ").Append(Reservation).Append("\n");
            sb.Append("  Locked: ").Append(Locked).Append("\n");
            sb.Append("  Primary: ").Append(Primary).Append("\n");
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
