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
    /// What a <c>fields</c> selection of <c>FinancialTransaction</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class FinancialTransactionFields
    {
        private FinancialTransactionFields() { }

        /// <summary><c>id</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<FinancialTransactionFields> Id = new("id");

        /// <summary><c>date</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<FinancialTransactionFields> Date = new("date");

        /// <summary><c>amount</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<FinancialTransactionFields> Amount = new("amount");

        /// <summary><c>processId</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<FinancialTransactionFields> ProcessId = new("processId");

        /// <summary><c>currency</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<FinancialTransactionFields> Currency = new("currency");

        /// <summary><c>customer</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<FinancialTransactionFields> Customer = new("customer");

        /// <summary><c>processAction</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<FinancialTransactionFields> ProcessAction = new("processAction");

        /// <summary><c>processType</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<FinancialTransactionFields> ProcessType = new("processType");

        /// <summary><c>processIdentifier</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<FinancialTransactionFields> ProcessIdentifier = new("processIdentifier");

        /// <summary><c>billables</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<FinancialTransactionFields> Billables = new("billables");

        /// <summary><c>chargesPerAccount</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<FinancialTransactionFields> ChargesPerAccount = new("chargesPerAccount");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<FinancialTransactionFields> FromText(string text) => new(text);
    }

}
