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
    /// What a <c>fields</c> selection of <c>ValidationCategory</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class ValidationCategoryFields
    {
        private ValidationCategoryFields() { }

        /// <summary><c>name</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ValidationCategoryFields> Name = new("name");

        /// <summary><c>description</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ValidationCategoryFields> Description = new("description");

        /// <summary><c>fields</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ValidationCategoryFields> Fields = new("fields");

        /// <summary><c>terms</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ValidationCategoryFields> Terms = new("terms");

        /// <summary><c>maxAge</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<ValidationCategoryFields> MaxAge = new("maxAge");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<ValidationCategoryFields> FromText(string text) => new(text);
    }

}
