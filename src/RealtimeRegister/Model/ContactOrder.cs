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
    /// How <c>ListContacts</c> can be ordered: one value per field and direction it
    /// documents, for that listing's <c>order</c> and no other's. Not a model: nothing to
    /// construct, nothing serialized.
    /// </summary>
    public static class ContactOrder
    {
        /// <summary>By handle, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> Handle = new("handle");

        /// <summary>By handle, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> HandleDesc = new("-handle");

        /// <summary>By organization, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> Organization = new("organization");

        /// <summary>By organization, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> OrganizationDesc = new("-organization");

        /// <summary>By name, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> Name = new("name");

        /// <summary>By name, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> NameDesc = new("-name");

        /// <summary>By postalCode, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> PostalCode = new("postalCode");

        /// <summary>By postalCode, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> PostalCodeDesc = new("-postalCode");

        /// <summary>By city, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> City = new("city");

        /// <summary>By city, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> CityDesc = new("-city");

        /// <summary>By state, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> State = new("state");

        /// <summary>By state, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> StateDesc = new("-state");

        /// <summary>By country, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> Country = new("country");

        /// <summary>By country, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> CountryDesc = new("-country");

        /// <summary>By email, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> Email = new("email");

        /// <summary>By email, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> EmailDesc = new("-email");

        /// <summary>By voice, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> Voice = new("voice");

        /// <summary>By voice, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> VoiceDesc = new("-voice");

        /// <summary>By fax, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> Fax = new("fax");

        /// <summary>By fax, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> FaxDesc = new("-fax");

        /// <summary>By brand, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> Brand = new("brand");

        /// <summary>By brand, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> BrandDesc = new("-brand");

        /// <summary>By createdDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> CreatedDate = new("createdDate");

        /// <summary>By createdDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> CreatedDateDesc = new("-createdDate");

        /// <summary>By updatedDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> UpdatedDate = new("updatedDate");

        /// <summary>By updatedDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<ContactFilter> UpdatedDateDesc = new("-updatedDate");

        /// <summary>A value only known as text: the field name, <c>-</c> before it for descending.</summary>
        public static RealtimeRegister.Client.Order<ContactFilter> FromText(string text) => new(text);
    }

}
