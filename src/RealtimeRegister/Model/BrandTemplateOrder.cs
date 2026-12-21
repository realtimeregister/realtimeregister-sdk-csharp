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
    /// How <c>ListBrandTemplates</c> can be ordered: one value per field and direction it
    /// documents, for that listing's <c>order</c> and no other's. Not a model: nothing to
    /// construct, nothing serialized.
    /// </summary>
    public static class BrandTemplateOrder
    {
        /// <summary>By name, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandTemplateFilter> Name = new("name");

        /// <summary>By name, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandTemplateFilter> NameDesc = new("-name");

        /// <summary>By subject, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandTemplateFilter> Subject = new("subject");

        /// <summary>By subject, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandTemplateFilter> SubjectDesc = new("-subject");

        /// <summary>By text, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandTemplateFilter> Text = new("text");

        /// <summary>By text, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandTemplateFilter> TextDesc = new("-text");

        /// <summary>By html, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandTemplateFilter> Html = new("html");

        /// <summary>By html, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<BrandTemplateFilter> HtmlDesc = new("-html");

        /// <summary>A value only known as text: the field name, <c>-</c> before it for descending.</summary>
        public static RealtimeRegister.Client.Order<BrandTemplateFilter> FromText(string text) => new(text);
    }

}
