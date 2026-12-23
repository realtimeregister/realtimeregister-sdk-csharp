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
    /// How <c>ListSiteLockSites</c> can be ordered: one value per field and direction it
    /// documents, for that listing's <c>order</c> and no other's. Not a model: nothing to
    /// construct, nothing serialized.
    /// </summary>
    public static class SiteLockSiteOrder
    {
        /// <summary>By domainName, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockSiteFilter> DomainName = new("domainName");

        /// <summary>By domainName, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockSiteFilter> DomainNameDesc = new("-domainName");

        /// <summary>By createdDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockSiteFilter> CreatedDate = new("createdDate");

        /// <summary>By createdDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockSiteFilter> CreatedDateDesc = new("-createdDate");

        /// <summary>By updatedDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockSiteFilter> UpdatedDate = new("updatedDate");

        /// <summary>By updatedDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockSiteFilter> UpdatedDateDesc = new("-updatedDate");

        /// <summary>By renewalDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockSiteFilter> RenewalDate = new("renewalDate");

        /// <summary>By renewalDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockSiteFilter> RenewalDateDesc = new("-renewalDate");

        /// <summary>By account, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockSiteFilter> Account = new("account");

        /// <summary>By account, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockSiteFilter> AccountDesc = new("-account");

        /// <summary>By plan, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockSiteFilter> Plan = new("plan");

        /// <summary>By plan, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<SiteLockSiteFilter> PlanDesc = new("-plan");

        /// <summary>A value only known as text: the field name, <c>-</c> before it for descending.</summary>
        public static RealtimeRegister.Client.Order<SiteLockSiteFilter> FromText(string text) => new(text);
    }

}
