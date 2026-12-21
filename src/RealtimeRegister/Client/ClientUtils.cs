/*
 * Realtime Register API: the .NET client
 *
 * API version 2.18.0
 */

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace RealtimeRegister.Client
{
    /// <summary>
    /// How a parameter is spelled in a request.
    /// </summary>
    internal static class ClientUtils
    {
        /// <summary>
        /// A path, query or header value as text: a list comma separated, an enum member its
        /// wire value, anything else invariant.
        /// </summary>
        /// <param name="obj">The value.</param>
        public static string ParameterToString(object obj)
        {
            if (obj is bool boolean)
                return boolean ? "true" : "false";
            if (obj is ICollection collection) {
                List<string> entries = new List<string>();
                foreach (var entry in collection)
                    entries.Add(ParameterToString(entry));
                return string.Join(",", entries);
            }
            // an enum value this client does not know stands for no value the api accepts
            if (PlaceholderGuard.Is(obj))
                throw PlaceholderGuard.Refusal();
            // a member its EnumMember value (EnumWire); a value no member has stays its number
            if (obj is Enum member && Enum.IsDefined(member.GetType(), member))
                return EnumWire.Spell(member);

            return Convert.ToString(obj, CultureInfo.InvariantCulture);
        }
    }
}
