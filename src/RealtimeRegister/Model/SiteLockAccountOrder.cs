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
    /// How <c>ListSiteLockAccounts</c> can be ordered: one value per field and direction it
    /// documents, for that listing's <c>order</c> and no other's. Not a model: nothing to
    /// construct, nothing serialized.
    /// </summary>
    public static class SiteLockAccountOrder
    {
        /// <summary>By brand, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockAccountFilter> Brand = new("brand");

        /// <summary>By brand, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockAccountFilter> BrandDesc = new("-brand");

        /// <summary>By username, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockAccountFilter> Username = new("username");

        /// <summary>By username, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockAccountFilter> UsernameDesc = new("-username");

        /// <summary>By createdDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockAccountFilter> CreatedDate = new("createdDate");

        /// <summary>By createdDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockAccountFilter> CreatedDateDesc = new("-createdDate");

        /// <summary>By updatedDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockAccountFilter> UpdatedDate = new("updatedDate");

        /// <summary>By updatedDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockAccountFilter> UpdatedDateDesc = new("-updatedDate");

        /// <summary>A value only known as text: the field name, <c>-</c> before it for descending.</summary>
        public static RealtimeRegister.Client.Order<SiteLockAccountFilter> FromText(string text) => new(text);
    }

}
