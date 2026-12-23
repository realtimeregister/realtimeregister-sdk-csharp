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
    /// How <c>ListFinancialTransactions</c> can be ordered: one value per field and direction it
    /// documents, for that listing's <c>order</c> and no other's. Not a model: nothing to
    /// construct, nothing serialized.
    /// </summary>
    public static class FinancialTransactionOrder
    {
        /// <summary>By id, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<FinancialTransactionFilter> Id = new("id");

        /// <summary>By id, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<FinancialTransactionFilter> IdDesc = new("-id");

        /// <summary>By date, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<FinancialTransactionFilter> Date = new("date");

        /// <summary>By date, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<FinancialTransactionFilter> DateDesc = new("-date");

        /// <summary>By amount, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<FinancialTransactionFilter> Amount = new("amount");

        /// <summary>By amount, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<FinancialTransactionFilter> AmountDesc = new("-amount");

        /// <summary>By processId, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<FinancialTransactionFilter> ProcessId = new("processId");

        /// <summary>By processId, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<FinancialTransactionFilter> ProcessIdDesc = new("-processId");

        /// <summary>By processType, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<FinancialTransactionFilter> ProcessType = new("processType");

        /// <summary>By processType, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<FinancialTransactionFilter> ProcessTypeDesc = new("-processType");

        /// <summary>By processAction, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<FinancialTransactionFilter> ProcessAction = new("processAction");

        /// <summary>By processAction, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<FinancialTransactionFilter> ProcessActionDesc = new("-processAction");

        /// <summary>By processIdentifier, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<FinancialTransactionFilter> ProcessIdentifier = new("processIdentifier");

        /// <summary>By processIdentifier, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<FinancialTransactionFilter> ProcessIdentifierDesc = new("-processIdentifier");

        /// <summary>By currency, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<FinancialTransactionFilter> Currency = new("currency");

        /// <summary>By currency, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<FinancialTransactionFilter> CurrencyDesc = new("-currency");

        /// <summary>A value only known as text: the field name, <c>-</c> before it for descending.</summary>
        public static RealtimeRegister.Client.Order<FinancialTransactionFilter> FromText(string text) => new(text);
    }

}
