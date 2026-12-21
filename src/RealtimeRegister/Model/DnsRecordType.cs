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
    /// Type of a DNS resource record.
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum DnsRecordType
    {
        /// <summary>
        /// <c>A</c>
        /// </summary>
        [EnumMember(Value = "A")]
        A = 1,

        /// <summary>
        /// <c>MX</c>
        /// </summary>
        [EnumMember(Value = "MX")]
        Mx = 2,

        /// <summary>
        /// <c>CNAME</c>
        /// </summary>
        [EnumMember(Value = "CNAME")]
        Cname = 3,

        /// <summary>
        /// <c>AAAA</c>
        /// </summary>
        [EnumMember(Value = "AAAA")]
        Aaaa = 4,

        /// <summary>
        /// <c>URL</c>
        /// </summary>
        [EnumMember(Value = "URL")]
        Url = 5,

        /// <summary>
        /// <c>MBOXFW</c>
        /// </summary>
        [EnumMember(Value = "MBOXFW")]
        Mboxfw = 6,

        /// <summary>
        /// <c>HINFO</c>
        /// </summary>
        [EnumMember(Value = "HINFO")]
        Hinfo = 7,

        /// <summary>
        /// <c>NAPTR</c>
        /// </summary>
        [EnumMember(Value = "NAPTR")]
        Naptr = 8,

        /// <summary>
        /// <c>NS</c>
        /// </summary>
        [EnumMember(Value = "NS")]
        Ns = 9,

        /// <summary>
        /// <c>SPF</c>
        /// </summary>
        [EnumMember(Value = "SPF")]
        Spf = 10,

        /// <summary>
        /// <c>SRV</c>
        /// </summary>
        [EnumMember(Value = "SRV")]
        Srv = 11,

        /// <summary>
        /// <c>TXT</c>
        /// </summary>
        [EnumMember(Value = "TXT")]
        Txt = 12,

        /// <summary>
        /// <c>SOA</c>
        /// </summary>
        [EnumMember(Value = "SOA")]
        Soa = 13,

        /// <summary>
        /// <c>CAA</c>
        /// </summary>
        [EnumMember(Value = "CAA")]
        Caa = 14,

        /// <summary>
        /// <c>TLSA</c>
        /// </summary>
        [EnumMember(Value = "TLSA")]
        Tlsa = 15,

        /// <summary>
        /// <c>ALIAS</c>
        /// </summary>
        [EnumMember(Value = "ALIAS")]
        Alias = 16,

        /// <summary>
        /// <c>DNSKEY</c>
        /// </summary>
        [EnumMember(Value = "DNSKEY")]
        Dnskey = 17,

        /// <summary>
        /// <c>CERT</c>
        /// </summary>
        [EnumMember(Value = "CERT")]
        Cert = 18,

        /// <summary>
        /// <c>DS</c>
        /// </summary>
        [EnumMember(Value = "DS")]
        Ds = 19,

        /// <summary>
        /// <c>LOC</c>
        /// </summary>
        [EnumMember(Value = "LOC")]
        Loc = 20,

        /// <summary>
        /// <c>SSHFP</c>
        /// </summary>
        [EnumMember(Value = "SSHFP")]
        Sshfp = 21,

        /// <summary>
        /// <c>URI</c>
        /// </summary>
        [EnumMember(Value = "URI")]
        Uri = 22,

        /// <summary>
        /// <c>HTTPS</c>
        /// </summary>
        [EnumMember(Value = "HTTPS")]
        Https = 23,

        /// <summary>
        /// <c>OPENPGPKEY</c>
        /// </summary>
        [EnumMember(Value = "OPENPGPKEY")]
        Openpgpkey = 24,

        /// <summary>
        /// <c>SVCB</c>
        /// </summary>
        [EnumMember(Value = "SVCB")]
        Svcb = 25,

        /// <summary>
        /// <c>SMIMEA</c>
        /// </summary>
        [EnumMember(Value = "SMIMEA")]
        Smimea = 26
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
