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
    /// The fields listFinancialTransactions filters on, one field handle per field. A handle makes the conditions the listing's <c>filter</c> takes, with a method per operator its type allows; conditions on the same field may repeat.
    /// </summary>
    /// <remarks>
    /// The field handles of <c>ListFinancialTransactions</c>'s <c>filter</c>
    /// (<c>FinancialTransactionFilter.Field.Method(value)</c>), for that listing and no other; a name only
    /// known as text goes through <see cref="Field(string)"/>. Not a model: nothing to
    /// construct, nothing serialized.
    /// </remarks>
    public sealed class FinancialTransactionFilter
    {
        private FinancialTransactionFilter() { }

        /// <summary><c>id</c>, an integer. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.NumberField<long, FinancialTransactionFilter> Id = new("id");

        /// <summary><c>date</c>, a timestamp. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TimeField<FinancialTransactionFilter> Date = new("date");

        /// <summary><c>amount</c>, an integer. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.NumberField<long, FinancialTransactionFilter> Amount = new("amount");

        /// <summary><c>processId</c>, an integer. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.NumberField<long, FinancialTransactionFilter> ProcessId = new("processId");

        /// <summary><c>processType</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<FinancialTransactionFilter> ProcessType = new("processType");

        /// <summary><c>processAction</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<FinancialTransactionFilter> ProcessAction = new("processAction");

        /// <summary><c>processIdentifier</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<FinancialTransactionFilter> ProcessIdentifier = new("processIdentifier");

        /// <summary><c>billableAmount</c>, a list of values, each an integer. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.NumberField<long, FinancialTransactionFilter> BillableAmount = new("billableAmount");

        /// <summary><c>billableProduct</c>, a string.</summary>
        public static readonly RealtimeRegister.Client.TextField<FinancialTransactionFilter> BillableProduct = new("billableProduct");

        /// <summary><c>billableAction</c>, a string.</summary>
        public static readonly RealtimeRegister.Client.TextField<FinancialTransactionFilter> BillableAction = new("billableAction");

        /// <summary><c>billableProviderName</c>, a string.</summary>
        public static readonly RealtimeRegister.Client.TextField<FinancialTransactionFilter> BillableProviderName = new("billableProviderName");

        /// <summary><c>currency</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<FinancialTransactionFilter> Currency = new("currency");

        /// <summary>
        /// A text handle for a name only known as text. The name must be ASCII letters only
        /// (the filter parameter's pattern).
        /// </summary>
        /// <exception cref="ArgumentException">The name is not ASCII letters only.</exception>
        public static RealtimeRegister.Client.TextField<FinancialTransactionFilter> Field(string name) => new(name);
    }

}
