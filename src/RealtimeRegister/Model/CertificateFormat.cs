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
    /// <para>The format to download the certificate in:</para><list type="bullet"><item><description><c>ZIP</c> - A zip archive holding the certificate and its chain, one directory per server type</description></item><item><description><c>CRT</c> - The certificate as PEM text</description></item><item><description><c>CSR</c> - The certificate signing request as PEM text</description></item><item><description><c>PKCS7</c> - The certificate and its chain as a PKCS#7 container in PEM text</description></item><item><description><c>CA</c> - A json array of {Filename, Certificate} entries holding the chain</description></item><item><description><c>CA_BUNDLE</c> - The chain as PEM text</description></item><item><description><c>FULLCHAIN</c> - The certificate followed by its chain as PEM text</description></item></list>
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum CertificateFormat
    {
        /// <summary>
        /// <c>ZIP</c>
        /// </summary>
        [EnumMember(Value = "ZIP")]
        Zip = 1,

        /// <summary>
        /// <c>CRT</c>
        /// </summary>
        [EnumMember(Value = "CRT")]
        Crt = 2,

        /// <summary>
        /// <c>CSR</c>
        /// </summary>
        [EnumMember(Value = "CSR")]
        Csr = 3,

        /// <summary>
        /// <c>PKCS7</c>
        /// </summary>
        [EnumMember(Value = "PKCS7")]
        Pkcs7 = 4,

        /// <summary>
        /// <c>CA</c>
        /// </summary>
        [EnumMember(Value = "CA")]
        Ca = 5,

        /// <summary>
        /// <c>CA_BUNDLE</c>
        /// </summary>
        [EnumMember(Value = "CA_BUNDLE")]
        CaBundle = 6,

        /// <summary>
        /// <c>FULLCHAIN</c>
        /// </summary>
        [EnumMember(Value = "FULLCHAIN")]
        Fullchain = 7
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
