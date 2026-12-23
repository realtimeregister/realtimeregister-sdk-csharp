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
    /// What a <c>fields</c> selection of <c>Certificate</c> can name, for the selection of an
    /// operation answering with one and no other's. Not a model: nothing to construct, nothing
    /// serialized.
    /// </summary>
    public sealed class CertificateFields
    {
        private CertificateFields() { }

        /// <summary><c>id</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> Id = new("id");

        /// <summary><c>provider</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> Provider = new("provider");

        /// <summary><c>contact</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> Contact = new("contact");

        /// <summary><c>customer</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> Customer = new("customer");

        /// <summary><c>validationType</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> ValidationType = new("validationType");

        /// <summary><c>certificateType</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> CertificateType = new("certificateType");

        /// <summary><c>product</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> Product = new("product");

        /// <summary><c>csr</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> Csr = new("csr");

        /// <summary><c>domainName</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> DomainName = new("domainName");

        /// <summary><c>organization</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> Organization = new("organization");

        /// <summary><c>department</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> Department = new("department");

        /// <summary><c>addressLine</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> AddressLine = new("addressLine");

        /// <summary><c>city</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> City = new("city");

        /// <summary><c>state</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> State = new("state");

        /// <summary><c>postalCode</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> PostalCode = new("postalCode");

        /// <summary><c>country</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> Country = new("country");

        /// <summary><c>coc</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> Coc = new("coc");

        /// <summary><c>properties</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> Properties = new("properties");

        /// <summary><c>providerId</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> ProviderId = new("providerId");

        /// <summary><c>process</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> Process = new("process");

        /// <summary><c>expiryDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> ExpiryDate = new("expiryDate");

        /// <summary><c>startDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> StartDate = new("startDate");

        /// <summary><c>subscriptionEndDate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> SubscriptionEndDate = new("subscriptionEndDate");

        /// <summary><c>san</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> San = new("san");

        /// <summary><c>status</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> Status = new("status");

        /// <summary><c>publicKeyAlgorithm</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> PublicKeyAlgorithm = new("publicKeyAlgorithm");

        /// <summary><c>publicKeySize</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> PublicKeySize = new("publicKeySize");

        /// <summary><c>certificate</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> Certificate = new("certificate");

        /// <summary><c>fingerprint</c>.</summary>
        public static readonly RealtimeRegister.Client.Field<CertificateFields> Fingerprint = new("fingerprint");

        /// <summary>A name only known as text.</summary>
        public static RealtimeRegister.Client.Field<CertificateFields> FromText(string text) => new(text);
    }

}
