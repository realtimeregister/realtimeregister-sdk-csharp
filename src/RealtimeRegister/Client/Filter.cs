// The conditions a listing's `filter` takes, and the field handles that build them.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;

namespace RealtimeRegister.Client
{
    /// <summary>
    /// One condition of a listing's <c>filter</c>: a field, an operator and a value, sent as
    /// one query parameter (<c>field=value</c> for <c>eq</c>, <c>field:op=value</c> otherwise).
    /// Immutable; built by a field handle of a listing's filter class
    /// (<c>DomainFilter.DomainName.NotLike("a%")</c>, or its <c>Field(name)</c> for a name only
    /// known as text) and passed to that listing as a list, in which the same field may repeat:
    /// the api ANDs the conditions. <typeparamref name="TListing"/> is that class, so a condition fits
    /// the listing it was built for and no other.
    /// </summary>
    /// <remarks>
    /// A handle refuses what the api would misread before anything is sent, with an
    /// <see cref="ArgumentException"/>: a field name that is not ASCII letters, an empty
    /// <c>IsIn</c>/<c>NotIn</c>, and a value of one that contains a comma (the api splits
    /// those values on commas). Times go out in UTC with a <c>Z</c>, to the second, with
    /// milliseconds only when there are any.
    /// </remarks>
    public sealed class Filter<TListing> : IFilterCondition
    {
        internal Filter(string key, string value)
        {
            Key = key;
            Value = value;
        }

        /// <summary>The query parameter name: the field, then <c>:</c> and the operator unless it is <c>eq</c>.</summary>
        public string Key { get; }

        /// <summary>The query parameter value, formatted for the wire.</summary>
        public string Value { get; }

        /// <inheritdoc/>
        public override string ToString() => Key + "=" + Value;
    }

    /// <summary>What the conditions of every listing share: the query parameter they are sent as.</summary>
    internal interface IFilterCondition
    {
        /// <summary>The query parameter name.</summary>
        string Key { get; }

        /// <summary>The query parameter value, formatted for the wire.</summary>
        string Value { get; }
    }

    /// <summary>
    /// One value a listing sorts on: a field, ascending or descending. The listing's
    /// order class holds the values it documents (<c>DomainOrder.ExpiryDateDesc</c>), and its
    /// <c>FromText</c> one only known as text. <typeparamref name="TListing"/> is the listing's filter
    /// class, as for <see cref="Filter{TListing}"/>.
    /// </summary>
    public sealed class Order<TListing> : IOrderValue
    {
        internal Order(string value) { Value = value ?? throw new ArgumentNullException(nameof(value)); }

        /// <summary>The value on the wire: the field name, <c>-</c> before it for descending.</summary>
        public string Value { get; }

        /// <inheritdoc/>
        public override string ToString() => Value;
    }

    /// <summary>
    /// One name of a <c>fields</c> selection. An entity's fields class hold the names it
    /// documents (<c>DomainFields</c> for a domain, its <c>FromText</c> for one only known as
    /// text); <typeparamref name="TListing"/> is that class, so another's does not fit.
    /// </summary>
    public sealed class Field<TListing>
    {
        internal Field(string value) { Value = value ?? throw new ArgumentNullException(nameof(value)); }

        /// <summary>The name on the wire.</summary>
        public string Value { get; }

        /// <inheritdoc/>
        public override string ToString() => Value;
    }

    /// <summary>What the order values of every listing share: the text they are sent as.</summary>
    internal interface IOrderValue
    {
        /// <summary>The value on the wire.</summary>
        string Value { get; }
    }

    /// <summary>What the field handles and the listings share.</summary>
    internal static class Filter
    {
        private static readonly Regex FieldName = new Regex("^[a-zA-Z]+$", RegexOptions.CultureInvariant);

        internal static string CheckField(string name)
        {
            if (name == null || !FieldName.IsMatch(name))
            {
                throw new ArgumentException($"a filter field name is ASCII letters only, got `{name}`", nameof(name));
            }
            return name;
        }

        internal static Filter<TListing> Of<TListing>(string field, string op, string value) =>
            new Filter<TListing>(op == "eq" ? field : field + ":" + op, value);

        internal static Filter<TListing> OfList<TListing>(string field, string op, IEnumerable<string> values)
        {
            if (values == null) throw new ArgumentNullException(nameof(values));
            var list = values.ToList();
            if (list.Count == 0)
            {
                throw new ArgumentException($"`{field}:{op}` needs at least one value, the list is empty", nameof(values));
            }
            foreach (var value in list)
            {
                if (value.Contains(','))
                {
                    throw new ArgumentException($"`{field}:{op}` value `{value}` contains a comma, and the api splits the list on commas", nameof(values));
                }
            }
            return Of<TListing>(field, op, string.Join(",", list));
        }

        internal static Filter<TListing> OfNull<TListing>(string field, string op) => Of<TListing>(field, op, "true");

        internal static string FormatText(string value) => value ?? throw new ArgumentNullException(nameof(value));

        internal static string FormatNumber<T>(T value) where T : struct, IFormattable =>
            value.ToString(null, CultureInfo.InvariantCulture);

        internal static string FormatBoolean(bool value) => value ? "true" : "false";

        /// <summary>An enum's wire value (its EnumMember value), a string as given.</summary>
        internal static string FormatEnum<T>(T value) where T : notnull
        {
            if (value == null) throw new ArgumentNullException(nameof(value));
            if (value is string text) return text;
            // an enum value this client does not know stands for no value the api accepts
            if (PlaceholderGuard.Is(value)) throw PlaceholderGuard.Refusal();
            if (value is System.Enum member) return EnumWire.Spell(member);
            return Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
        }

        /// <summary>UTC with a Z; Unspecified is taken as UTC, Local converted from local time.</summary>
        internal static string FormatTime(DateTime value)
        {
            var utc = value.Kind switch
            {
                DateTimeKind.Local => value.ToUniversalTime(),
                DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),
                _ => value,
            };
            var truncated = new DateTime(utc.Ticks - utc.Ticks % TimeSpan.TicksPerMillisecond, DateTimeKind.Utc);
            return truncated.ToString(
                truncated.Millisecond != 0 ? "yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fff'Z'" : "yyyy'-'MM'-'dd'T'HH':'mm':'ss'Z'",
                CultureInfo.InvariantCulture);
        }

        internal static string FormatTime(DateTimeOffset value) => FormatTime(value.UtcDateTime);

        /// <summary>The query parameters of a listing's conditions, one per condition, in order.</summary>
        internal static Multimap<string, string> ToMultiMap(IEnumerable<IFilterCondition> conditions)
        {
            var parameters = new Multimap<string, string>();
            foreach (var condition in conditions)
            {
                if (condition == null) throw new ArgumentException("a filter condition is null", nameof(conditions));
                parameters.Add(condition.Key, condition.Value);
            }
            return parameters;
        }

        /// <summary>A selection for the query: comma separated, empty when it names nothing.</summary>
        internal static string FieldsText<TListing>(IEnumerable<Field<TListing>>? fields) =>
            fields == null ? "" : string.Join(",", fields.Select(field =>
                field?.Value ?? throw new ArgumentException("a field is null", nameof(fields))));

        /// <summary>A selection that has to name something: a sparse read, an export.</summary>
        internal static string RequiredFieldsText<TListing>(IEnumerable<Field<TListing>> fields)
        {
            if (fields == null) throw new ArgumentNullException(nameof(fields));
            var text = FieldsText(fields);
            if (text.Length == 0) throw new ArgumentException("a selection names at least one field", nameof(fields));
            return text;
        }

        /// <summary>The query parameter of a listing's order: the values comma separated, the form the api documents.</summary>
        internal static Multimap<string, string> OrderToMultiMap(string name, IEnumerable<IOrderValue> order)
        {
            var parameters = new Multimap<string, string>();
            var values = order.Select(sort =>
                sort?.Value ?? throw new ArgumentException("an order value is null", nameof(order))).ToList();
            if (values.Count > 0) parameters.Add(name, string.Join(",", values));
            return parameters;
        }
    }

    /// <summary>
    /// A text field: <c>Eq Ne Like NotLike Gt Lt Gte Lte IsIn NotIn IsNull NotNull</c>.
    /// A listing's <c>Field(name)</c> is one too.
    /// </summary>
    public sealed class TextField<TListing>
    {
        internal TextField(string name) { Name = Filter.CheckField(name); }

        /// <summary>The field's wire name.</summary>
        public string Name { get; }

        /// <summary><c>field=value</c></summary>
        public Filter<TListing> Eq(string value) => Filter.Of<TListing>(Name, "eq", Filter.FormatText(value));
        /// <summary><c>field:ne=value</c></summary>
        public Filter<TListing> Ne(string value) => Filter.Of<TListing>(Name, "ne", Filter.FormatText(value));
        /// <summary><c>field:like=pattern</c>, <c>%</c> the wildcard</summary>
        public Filter<TListing> Like(string pattern) => Filter.Of<TListing>(Name, "like", Filter.FormatText(pattern));
        /// <summary><c>field:not_like=pattern</c>, <c>%</c> the wildcard</summary>
        public Filter<TListing> NotLike(string pattern) => Filter.Of<TListing>(Name, "not_like", Filter.FormatText(pattern));
        /// <summary><c>field:gt=value</c></summary>
        public Filter<TListing> Gt(string value) => Filter.Of<TListing>(Name, "gt", Filter.FormatText(value));
        /// <summary><c>field:lt=value</c></summary>
        public Filter<TListing> Lt(string value) => Filter.Of<TListing>(Name, "lt", Filter.FormatText(value));
        /// <summary><c>field:gte=value</c></summary>
        public Filter<TListing> Gte(string value) => Filter.Of<TListing>(Name, "gte", Filter.FormatText(value));
        /// <summary><c>field:lte=value</c></summary>
        public Filter<TListing> Lte(string value) => Filter.Of<TListing>(Name, "lte", Filter.FormatText(value));
        /// <summary><c>field:in=a,b</c>; refuses an empty list and a value with a comma</summary>
        public Filter<TListing> IsIn(params string[] values) => IsIn((IEnumerable<string>)values);
        /// <summary><c>field:in=a,b</c>; refuses an empty list and a value with a comma</summary>
        public Filter<TListing> IsIn(IEnumerable<string> values) => Filter.OfList<TListing>(Name, "in", Texts(values));
        /// <summary><c>field:not_in=a,b</c>; refuses an empty list and a value with a comma</summary>
        public Filter<TListing> NotIn(params string[] values) => NotIn((IEnumerable<string>)values);
        /// <summary><c>field:not_in=a,b</c>; refuses an empty list and a value with a comma</summary>
        public Filter<TListing> NotIn(IEnumerable<string> values) => Filter.OfList<TListing>(Name, "not_in", Texts(values));
        /// <summary><c>field:null=true</c></summary>
        public Filter<TListing> IsNull() => Filter.OfNull<TListing>(Name, "null");
        /// <summary><c>field:not_null=true</c></summary>
        public Filter<TListing> NotNull() => Filter.OfNull<TListing>(Name, "not_null");

        private static IEnumerable<string> Texts(IEnumerable<string> values) =>
            (values ?? throw new ArgumentNullException(nameof(values))).Select(Filter.FormatText);
    }

    /// <summary>
    /// A number field over <typeparamref name="T"/>: <c>Eq Ne Gt Lt Gte Lte IsIn NotIn IsNull NotNull</c>.
    /// Values go out as invariant-culture decimals.
    /// </summary>
    public sealed class NumberField<T, TListing> where T : struct, IFormattable
    {
        internal NumberField(string name) { Name = Filter.CheckField(name); }

        /// <summary>The field's wire name.</summary>
        public string Name { get; }

        /// <summary><c>field=value</c></summary>
        public Filter<TListing> Eq(T value) => Filter.Of<TListing>(Name, "eq", Filter.FormatNumber(value));
        /// <summary><c>field:ne=value</c></summary>
        public Filter<TListing> Ne(T value) => Filter.Of<TListing>(Name, "ne", Filter.FormatNumber(value));
        /// <summary><c>field:gt=value</c></summary>
        public Filter<TListing> Gt(T value) => Filter.Of<TListing>(Name, "gt", Filter.FormatNumber(value));
        /// <summary><c>field:lt=value</c></summary>
        public Filter<TListing> Lt(T value) => Filter.Of<TListing>(Name, "lt", Filter.FormatNumber(value));
        /// <summary><c>field:gte=value</c></summary>
        public Filter<TListing> Gte(T value) => Filter.Of<TListing>(Name, "gte", Filter.FormatNumber(value));
        /// <summary><c>field:lte=value</c></summary>
        public Filter<TListing> Lte(T value) => Filter.Of<TListing>(Name, "lte", Filter.FormatNumber(value));
        /// <summary><c>field:in=1,2</c>; refuses an empty list</summary>
        public Filter<TListing> IsIn(params T[] values) => IsIn((IEnumerable<T>)values);
        /// <summary><c>field:in=1,2</c>; refuses an empty list</summary>
        public Filter<TListing> IsIn(IEnumerable<T> values) => Filter.OfList<TListing>(Name, "in", Numbers(values));
        /// <summary><c>field:not_in=1,2</c>; refuses an empty list</summary>
        public Filter<TListing> NotIn(params T[] values) => NotIn((IEnumerable<T>)values);
        /// <summary><c>field:not_in=1,2</c>; refuses an empty list</summary>
        public Filter<TListing> NotIn(IEnumerable<T> values) => Filter.OfList<TListing>(Name, "not_in", Numbers(values));
        /// <summary><c>field:null=true</c></summary>
        public Filter<TListing> IsNull() => Filter.OfNull<TListing>(Name, "null");
        /// <summary><c>field:not_null=true</c></summary>
        public Filter<TListing> NotNull() => Filter.OfNull<TListing>(Name, "not_null");

        private static IEnumerable<string> Numbers(IEnumerable<T> values) =>
            (values ?? throw new ArgumentNullException(nameof(values))).Select(value => Filter.FormatNumber(value));
    }

    /// <summary>
    /// A time field: <c>Eq Gt Lt Gte Lte IsNull NotNull</c>. A value goes out in UTC with a
    /// <c>Z</c>, to the second, with milliseconds only when there are any: a
    /// <see cref="DateTimeOffset"/> is converted from its offset, a <see cref="DateTime"/>
    /// of kind Local from local time, and one of kind Unspecified is taken as UTC.
    /// </summary>
    public sealed class TimeField<TListing>
    {
        internal TimeField(string name) { Name = Filter.CheckField(name); }

        /// <summary>The field's wire name.</summary>
        public string Name { get; }

        /// <summary><c>field=time</c></summary>
        public Filter<TListing> Eq(DateTime value) => Filter.Of<TListing>(Name, "eq", Filter.FormatTime(value));
        /// <summary><c>field=time</c></summary>
        public Filter<TListing> Eq(DateTimeOffset value) => Filter.Of<TListing>(Name, "eq", Filter.FormatTime(value));
        /// <summary><c>field:gt=time</c></summary>
        public Filter<TListing> Gt(DateTime value) => Filter.Of<TListing>(Name, "gt", Filter.FormatTime(value));
        /// <summary><c>field:gt=time</c></summary>
        public Filter<TListing> Gt(DateTimeOffset value) => Filter.Of<TListing>(Name, "gt", Filter.FormatTime(value));
        /// <summary><c>field:lt=time</c></summary>
        public Filter<TListing> Lt(DateTime value) => Filter.Of<TListing>(Name, "lt", Filter.FormatTime(value));
        /// <summary><c>field:lt=time</c></summary>
        public Filter<TListing> Lt(DateTimeOffset value) => Filter.Of<TListing>(Name, "lt", Filter.FormatTime(value));
        /// <summary><c>field:gte=time</c></summary>
        public Filter<TListing> Gte(DateTime value) => Filter.Of<TListing>(Name, "gte", Filter.FormatTime(value));
        /// <summary><c>field:gte=time</c></summary>
        public Filter<TListing> Gte(DateTimeOffset value) => Filter.Of<TListing>(Name, "gte", Filter.FormatTime(value));
        /// <summary><c>field:lte=time</c></summary>
        public Filter<TListing> Lte(DateTime value) => Filter.Of<TListing>(Name, "lte", Filter.FormatTime(value));
        /// <summary><c>field:lte=time</c></summary>
        public Filter<TListing> Lte(DateTimeOffset value) => Filter.Of<TListing>(Name, "lte", Filter.FormatTime(value));
        /// <summary><c>field:null=true</c></summary>
        public Filter<TListing> IsNull() => Filter.OfNull<TListing>(Name, "null");
        /// <summary><c>field:not_null=true</c></summary>
        public Filter<TListing> NotNull() => Filter.OfNull<TListing>(Name, "not_null");
    }

    /// <summary>A boolean field: <c>Eq Ne IsNull NotNull</c>, sent as <c>true</c>/<c>false</c>.</summary>
    public sealed class BooleanField<TListing>
    {
        internal BooleanField(string name) { Name = Filter.CheckField(name); }

        /// <summary>The field's wire name.</summary>
        public string Name { get; }

        /// <summary><c>field=true|false</c></summary>
        public Filter<TListing> Eq(bool value) => Filter.Of<TListing>(Name, "eq", Filter.FormatBoolean(value));
        /// <summary><c>field:ne=true|false</c></summary>
        public Filter<TListing> Ne(bool value) => Filter.Of<TListing>(Name, "ne", Filter.FormatBoolean(value));
        /// <summary><c>field:null=true</c></summary>
        public Filter<TListing> IsNull() => Filter.OfNull<TListing>(Name, "null");
        /// <summary><c>field:not_null=true</c></summary>
        public Filter<TListing> NotNull() => Filter.OfNull<TListing>(Name, "not_null");
    }

    /// <summary>
    /// An enum field over <typeparamref name="T"/>: <c>Eq Ne Like NotLike IsIn NotIn IsNull NotNull</c>.
    /// A value goes out as its wire value (the enum's EnumMember value); a field whose
    /// values have no enum type of their own is a field over strings. <c>Like</c>/<c>NotLike</c> take a
    /// pattern string, not a value.
    /// </summary>
    public sealed class EnumField<T, TListing> where T : notnull
    {
        internal EnumField(string name) { Name = Filter.CheckField(name); }

        /// <summary>The field's wire name.</summary>
        public string Name { get; }

        /// <summary><c>field=value</c></summary>
        public Filter<TListing> Eq(T value) => Filter.Of<TListing>(Name, "eq", Filter.FormatEnum(value));
        /// <summary><c>field:ne=value</c></summary>
        public Filter<TListing> Ne(T value) => Filter.Of<TListing>(Name, "ne", Filter.FormatEnum(value));
        /// <summary><c>field:like=pattern</c>, <c>%</c> the wildcard</summary>
        public Filter<TListing> Like(string pattern) => Filter.Of<TListing>(Name, "like", Filter.FormatText(pattern));
        /// <summary><c>field:not_like=pattern</c>, <c>%</c> the wildcard</summary>
        public Filter<TListing> NotLike(string pattern) => Filter.Of<TListing>(Name, "not_like", Filter.FormatText(pattern));
        /// <summary><c>field:in=A,B</c>; refuses an empty list and a value with a comma</summary>
        public Filter<TListing> IsIn(params T[] values) => IsIn((IEnumerable<T>)values);
        /// <summary><c>field:in=A,B</c>; refuses an empty list and a value with a comma</summary>
        public Filter<TListing> IsIn(IEnumerable<T> values) => Filter.OfList<TListing>(Name, "in", Values(values));
        /// <summary><c>field:not_in=A,B</c>; refuses an empty list and a value with a comma</summary>
        public Filter<TListing> NotIn(params T[] values) => NotIn((IEnumerable<T>)values);
        /// <summary><c>field:not_in=A,B</c>; refuses an empty list and a value with a comma</summary>
        public Filter<TListing> NotIn(IEnumerable<T> values) => Filter.OfList<TListing>(Name, "not_in", Values(values));
        /// <summary><c>field:null=true</c></summary>
        public Filter<TListing> IsNull() => Filter.OfNull<TListing>(Name, "null");
        /// <summary><c>field:not_null=true</c></summary>
        public Filter<TListing> NotNull() => Filter.OfNull<TListing>(Name, "not_null");

        private static IEnumerable<string> Values(IEnumerable<T> values) =>
            (values ?? throw new ArgumentNullException(nameof(values))).Select(value => Filter.FormatEnum(value));
    }
}
