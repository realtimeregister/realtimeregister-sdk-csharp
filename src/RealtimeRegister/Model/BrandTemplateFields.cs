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
    /// What a <c>fields</c> selection of <c>BrandTemplate</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class BrandTemplateFields
    {
        private BrandTemplateFields() { }

        /// <summary><c>contexts</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandTemplateFields> Contexts = new("contexts");

        /// <summary><c>brand</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandTemplateFields> Brand = new("brand");

        /// <summary><c>name</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandTemplateFields> Name = new("name");

        /// <summary><c>subject</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandTemplateFields> Subject = new("subject");

        /// <summary><c>text</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandTemplateFields> Text = new("text");

        /// <summary><c>html</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandTemplateFields> Html = new("html");

        /// <summary><c>media</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<BrandTemplateFields> Media = new("media");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<BrandTemplateFields> FromText(string text) => new(text);
    }

}
