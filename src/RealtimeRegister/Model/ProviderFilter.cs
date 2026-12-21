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
    /// The fields listProviders filters on, one field handle per field. A handle makes the conditions the listing's <c>filter</c> takes, with a method per operator its type allows; conditions on the same field may repeat.
    /// </summary>
    /// <remarks>
    /// The field handles of <c>ListProviders</c>'s <c>filter</c>
    /// (<c>ProviderFilter.Field.Method(value)</c>), for that listing and no other; a name only
    /// known as text goes through <see cref="Field(string)"/>. Not a model: nothing to
    /// construct, nothing serialized.
    /// </remarks>
    public sealed class ProviderFilter
    {
        private ProviderFilter() { }

        /// <summary><c>name</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<ProviderFilter> Name = new("name");

        /// <summary><c>providerType</c>, an enum value. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.EnumField<ProviderType, ProviderFilter> ProviderType = new("providerType");

        /// <summary><c>tlds</c>, a list of values, each a string. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.TextField<ProviderFilter> Tlds = new("tlds");

        /// <summary>
        /// A text handle for a name only known as text. The name must be ASCII letters only
        /// (the filter parameter's pattern).
        /// </summary>
        /// <exception cref="ArgumentException">The name is not ASCII letters only.</exception>
        public static RealtimeRegister.Client.TextField<ProviderFilter> Field(string name) => new(name);
    }

}
