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
    /// How <c>ListSslProducts</c> can be ordered: one value per field and direction it
    /// documents, for that listing's <c>order</c> and no other's. Not a model: nothing to
    /// construct, nothing serialized.
    /// </summary>
    public static class SslProductOrder
    {
        /// <summary>By product, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SslProductFilter> Product = new("product");

        /// <summary>By product, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SslProductFilter> ProductDesc = new("-product");

        /// <summary>By brand, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SslProductFilter> Brand = new("brand");

        /// <summary>By brand, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SslProductFilter> BrandDesc = new("-brand");

        /// <summary>By name, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SslProductFilter> Name = new("name");

        /// <summary>By name, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SslProductFilter> NameDesc = new("-name");

        /// <summary>By validationType, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SslProductFilter> ValidationType = new("validationType");

        /// <summary>By validationType, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SslProductFilter> ValidationTypeDesc = new("-validationType");

        /// <summary>By certificateType, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SslProductFilter> CertificateType = new("certificateType");

        /// <summary>By certificateType, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SslProductFilter> CertificateTypeDesc = new("-certificateType");

        /// <summary>By warranty, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SslProductFilter> Warranty = new("warranty");

        /// <summary>By warranty, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SslProductFilter> WarrantyDesc = new("-warranty");

        /// <summary>By issueTime, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SslProductFilter> IssueTime = new("issueTime");

        /// <summary>By issueTime, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SslProductFilter> IssueTimeDesc = new("-issueTime");

        /// <summary>By includedDomains, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SslProductFilter> IncludedDomains = new("includedDomains");

        /// <summary>By includedDomains, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SslProductFilter> IncludedDomainsDesc = new("-includedDomains");

        /// <summary>By maxDomains, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SslProductFilter> MaxDomains = new("maxDomains");

        /// <summary>By maxDomains, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SslProductFilter> MaxDomainsDesc = new("-maxDomains");

        /// <summary>A value only known as text: the field name, <c>-</c> before it for descending.</summary>
        public static RealtimeRegister.Client.Order<SslProductFilter> FromText(string text) => new(text);
    }

}
