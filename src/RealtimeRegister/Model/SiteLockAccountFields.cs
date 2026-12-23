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
    /// What a <c>fields</c> selection of <c>SiteLockAccount</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class SiteLockAccountFields
    {
        private SiteLockAccountFields() { }

        /// <summary><c>createdDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SiteLockAccountFields> CreatedDate = new("createdDate");

        /// <summary><c>updatedDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SiteLockAccountFields> UpdatedDate = new("updatedDate");

        /// <summary><c>customer</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SiteLockAccountFields> Customer = new("customer");

        /// <summary><c>brand</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SiteLockAccountFields> Brand = new("brand");

        /// <summary><c>username</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SiteLockAccountFields> Username = new("username");

        /// <summary><c>sites</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SiteLockAccountFields> Sites = new("sites");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<SiteLockAccountFields> FromText(string text) => new(text);
    }

}
