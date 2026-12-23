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
    /// How <c>ListCertificates</c> can be ordered: one value per field and direction it
    /// documents, for that listing's <c>order</c> and no other's. Not a model: nothing to
    /// construct, nothing serialized.
    /// </summary>
    public static class CertificateOrder
    {
        /// <summary>By id, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> Id = new("id");

        /// <summary>By id, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> IdDesc = new("-id");

        /// <summary>By domainName, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> DomainName = new("domainName");

        /// <summary>By domainName, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> DomainNameDesc = new("-domainName");

        /// <summary>By validationType, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> ValidationType = new("validationType");

        /// <summary>By validationType, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> ValidationTypeDesc = new("-validationType");

        /// <summary>By certificateType, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> CertificateType = new("certificateType");

        /// <summary>By certificateType, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> CertificateTypeDesc = new("-certificateType");

        /// <summary>By product, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> Product = new("product");

        /// <summary>By product, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> ProductDesc = new("-product");

        /// <summary>By organization, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> Organization = new("organization");

        /// <summary>By organization, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> OrganizationDesc = new("-organization");

        /// <summary>By department, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> Department = new("department");

        /// <summary>By department, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> DepartmentDesc = new("-department");

        /// <summary>By providerId, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> ProviderId = new("providerId");

        /// <summary>By providerId, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> ProviderIdDesc = new("-providerId");

        /// <summary>By postalCode, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> PostalCode = new("postalCode");

        /// <summary>By postalCode, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> PostalCodeDesc = new("-postalCode");

        /// <summary>By city, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> City = new("city");

        /// <summary>By city, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> CityDesc = new("-city");

        /// <summary>By state, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> State = new("state");

        /// <summary>By state, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> StateDesc = new("-state");

        /// <summary>By country, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> Country = new("country");

        /// <summary>By country, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> CountryDesc = new("-country");

        /// <summary>By startDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> StartDate = new("startDate");

        /// <summary>By startDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> StartDateDesc = new("-startDate");

        /// <summary>By expiryDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> ExpiryDate = new("expiryDate");

        /// <summary>By expiryDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> ExpiryDateDesc = new("-expiryDate");

        /// <summary>By subscriptionEndDate, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> SubscriptionEndDate = new("subscriptionEndDate");

        /// <summary>By subscriptionEndDate, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> SubscriptionEndDateDesc = new("-subscriptionEndDate");

        /// <summary>By contact, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> Contact = new("contact");

        /// <summary>By contact, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> ContactDesc = new("-contact");

        /// <summary>By coc, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> Coc = new("coc");

        /// <summary>By coc, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> CocDesc = new("-coc");

        /// <summary>By status, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> Status = new("status");

        /// <summary>By status, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> StatusDesc = new("-status");

        /// <summary>By publicKeyAlgorithm, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> PublicKeyAlgorithm = new("publicKeyAlgorithm");

        /// <summary>By publicKeyAlgorithm, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> PublicKeyAlgorithmDesc = new("-publicKeyAlgorithm");

        /// <summary>By publicKeySize, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> PublicKeySize = new("publicKeySize");

        /// <summary>By publicKeySize, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> PublicKeySizeDesc = new("-publicKeySize");

        /// <summary>By fingerprint, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> Fingerprint = new("fingerprint");

        /// <summary>By fingerprint, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> FingerprintDesc = new("-fingerprint");

        /// <summary>By process, ascending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> Process = new("process");

        /// <summary>By process, descending.</summary>
        public static readonly RealtimeRegister.Client.Order<CertificateFilter> ProcessDesc = new("-process");

        /// <summary>A value only known as text: the field name, <c>-</c> before it for descending.</summary>
        public static RealtimeRegister.Client.Order<CertificateFilter> FromText(string text) => new(text);
    }

}
