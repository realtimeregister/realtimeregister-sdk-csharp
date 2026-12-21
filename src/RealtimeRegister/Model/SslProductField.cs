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
    /// A field that may be required or optional when ordering an SSL product.
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum SslProductField
    {
        /// <summary>
        /// <c>dcv</c>
        /// </summary>
        [EnumMember(Value = "dcv")]
        Dcv = 1,

        /// <summary>
        /// <c>address</c>
        /// </summary>
        [EnumMember(Value = "address")]
        Address = 2,

        /// <summary>
        /// <c>postalCode</c>
        /// </summary>
        [EnumMember(Value = "postalCode")]
        PostalCode = 3,

        /// <summary>
        /// <c>san</c>
        /// </summary>
        [EnumMember(Value = "san")]
        San = 4,

        /// <summary>
        /// <c>approver</c>
        /// </summary>
        [EnumMember(Value = "approver")]
        Approver = 5,

        /// <summary>
        /// <c>organization</c>
        /// </summary>
        [EnumMember(Value = "organization")]
        Organization = 6,

        /// <summary>
        /// <c>department</c>
        /// </summary>
        [EnumMember(Value = "department")]
        Department = 7,

        /// <summary>
        /// <c>city</c>
        /// </summary>
        [EnumMember(Value = "city")]
        City = 8,

        /// <summary>
        /// <c>coc</c>
        /// </summary>
        [EnumMember(Value = "coc")]
        Coc = 9,

        /// <summary>
        /// <c>saEmail</c>
        /// </summary>
        [EnumMember(Value = "saEmail")]
        SaEmail = 10,

        /// <summary>
        /// <c>country</c>
        /// </summary>
        [EnumMember(Value = "country")]
        Country = 11,

        /// <summary>
        /// <c>state</c>
        /// </summary>
        [EnumMember(Value = "state")]
        State = 12,

        /// <summary>
        /// <c>domainName</c>
        /// </summary>
        [EnumMember(Value = "domainName")]
        DomainName = 13,

        /// <summary>
        /// <c>authKey</c>
        /// </summary>
        [EnumMember(Value = "authKey")]
        AuthKey = 14,

        /// <summary>
        /// <c>uniqueValue</c>
        /// </summary>
        [EnumMember(Value = "uniqueValue")]
        UniqueValue = 15
        ,

        /// <summary>
        /// A value the api sent that this version of the client does not know. It is read
        /// as this member rather than failing the whole answer, and a request carrying it is
        /// refused before it is sent: it stands for no value the api accepts.
        /// </summary>
        [EnumMember(Value = "unrecognized")]
        Unrecognized = 0
    }

}
