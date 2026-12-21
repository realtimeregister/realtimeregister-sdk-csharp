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
    /// What a <c>fields</c> selection of <c>SslProduct</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class SslProductFields
    {
        private SslProductFields() { }

        /// <summary><c>product</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SslProductFields> Product = new("product");

        /// <summary><c>brand</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SslProductFields> Brand = new("brand");

        /// <summary><c>name</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SslProductFields> Name = new("name");

        /// <summary><c>validationType</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SslProductFields> ValidationType = new("validationType");

        /// <summary><c>certificateType</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SslProductFields> CertificateType = new("certificateType");

        /// <summary><c>warranty</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SslProductFields> Warranty = new("warranty");

        /// <summary><c>issueTime</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SslProductFields> IssueTime = new("issueTime");

        /// <summary><c>includedDomains</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SslProductFields> IncludedDomains = new("includedDomains");

        /// <summary><c>maxDomains</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SslProductFields> MaxDomains = new("maxDomains");

        /// <summary><c>renewalWindow</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SslProductFields> RenewalWindow = new("renewalWindow");

        /// <summary><c>features</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SslProductFields> Features = new("features");

        /// <summary><c>requiredFields</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SslProductFields> RequiredFields = new("requiredFields");

        /// <summary><c>optionalFields</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SslProductFields> OptionalFields = new("optionalFields");

        /// <summary><c>periods</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SslProductFields> Periods = new("periods");

        /// <summary><c>renewFrom</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<SslProductFields> RenewFrom = new("renewFrom");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<SslProductFields> FromText(string text) => new(text);
    }

}
