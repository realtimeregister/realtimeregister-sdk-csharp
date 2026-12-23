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
    /// The fields listRegistryAccounts filters on, one field handle per field. A handle makes the conditions the listing's <c>filter</c> takes, with a method per operator its type allows; conditions on the same field may repeat.
    /// </summary>
    /// <remarks>
    /// The field handles of <c>ListRegistryAccounts</c>'s <c>filter</c>
    /// (<c>RegistryAccountFilter.Field.Method(value)</c>), for that listing and no other; a name only
    /// known as text goes through <see cref="Field(string)"/>. Not a model: nothing to
    /// construct, nothing serialized.
    /// </remarks>
    public sealed class RegistryAccountFilter
    {
        private RegistryAccountFilter() { }

        /// <summary><c>registry</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<RegistryAccountFilter> Registry = new("registry");

        /// <summary><c>name</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<RegistryAccountFilter> Name = new("name");

        /// <summary><c>loginName</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<RegistryAccountFilter> LoginName = new("loginName");

        /// <summary><c>sendWdrpNotifications</c>, a boolean. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.BooleanField<RegistryAccountFilter> SendWdrpNotifications = new("sendWdrpNotifications");

        /// <summary><c>sendErrpNotifications</c>, a boolean. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.BooleanField<RegistryAccountFilter> SendErrpNotifications = new("sendErrpNotifications");

        /// <summary><c>showRdapReseller</c>, a boolean. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.BooleanField<RegistryAccountFilter> ShowRdapReseller = new("showRdapReseller");

        /// <summary><c>ianaId</c>, an integer. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.NumberField<int, RegistryAccountFilter> IanaId = new("ianaId");

        /// <summary><c>registrarIdentifier</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<RegistryAccountFilter> RegistrarIdentifier = new("registrarIdentifier");

        /// <summary><c>registrarSignature</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<RegistryAccountFilter> RegistrarSignature = new("registrarSignature");

        /// <summary><c>renamedHostDomain</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<RegistryAccountFilter> RenamedHostDomain = new("renamedHostDomain");

        /// <summary><c>validationCategory</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<RegistryAccountFilter> ValidationCategory = new("validationCategory");

        /// <summary><c>registrantChangeApprovalRequired</c>, a boolean. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.BooleanField<RegistryAccountFilter> RegistrantChangeApprovalRequired = new("registrantChangeApprovalRequired");

        /// <summary><c>registrantChangeTransferLock</c>, a boolean. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.BooleanField<RegistryAccountFilter> RegistrantChangeTransferLock = new("registrantChangeTransferLock");

        /// <summary><c>allowDesignatedAgent</c>, an enum value. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.EnumField<ApprovalType, RegistryAccountFilter> AllowDesignatedAgent = new("allowDesignatedAgent");

        /// <summary><c>owner</c>, a string. The listing can also order by it.</summary>
        public static readonly RealtimeRegister.Client.TextField<RegistryAccountFilter> Owner = new("owner");

        /// <summary><c>tlds</c>, a list of values, each a string. A condition on a list matches an entity when any of its values matches; <c>ne</c> and <c>not_in</c> match when none does.</summary>
        public static readonly RealtimeRegister.Client.TextField<RegistryAccountFilter> Tlds = new("tlds");

        /// <summary>
        /// A text handle for a name only known as text. The name must be ASCII letters only
        /// (the filter parameter's pattern).
        /// </summary>
        /// <exception cref="ArgumentException">The name is not ASCII letters only.</exception>
        public static RealtimeRegister.Client.TextField<RegistryAccountFilter> Field(string name) => new(name);
    }

}
