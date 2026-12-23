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
    /// Type of document provided as proof during contact validation.
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum ContactVerificationProof
    {
        /// <summary>
        /// <c>LOG_RECORD</c>
        /// </summary>
        [EnumMember(Value = "LOG_RECORD")]
        LogRecord = 1,

        /// <summary>
        /// <c>ID_CARD</c>
        /// </summary>
        [EnumMember(Value = "ID_CARD")]
        IdCard = 2,

        /// <summary>
        /// <c>PASSPORT</c>
        /// </summary>
        [EnumMember(Value = "PASSPORT")]
        Passport = 3,

        /// <summary>
        /// <c>POPULATION_REGISTER</c>
        /// </summary>
        [EnumMember(Value = "POPULATION_REGISTER")]
        PopulationRegister = 4,

        /// <summary>
        /// <c>RESIDENCE_PERMIT</c>
        /// </summary>
        [EnumMember(Value = "RESIDENCE_PERMIT")]
        ResidencePermit = 5,

        /// <summary>
        /// <c>DRIVERS_LICENCE</c>
        /// </summary>
        [EnumMember(Value = "DRIVERS_LICENCE")]
        DriversLicence = 6,

        /// <summary>
        /// <c>COMPANY_REGISTER</c>
        /// </summary>
        [EnumMember(Value = "COMPANY_REGISTER")]
        CompanyRegister = 7,

        /// <summary>
        /// <c>COMPANY_STATEMENT</c>
        /// </summary>
        [EnumMember(Value = "COMPANY_STATEMENT")]
        CompanyStatement = 8,

        /// <summary>
        /// <c>BANK_ACCOUNT</c>
        /// </summary>
        [EnumMember(Value = "BANK_ACCOUNT")]
        BankAccount = 9,

        /// <summary>
        /// <c>ONLINE_PAYMENT_ACCOUNT</c>
        /// </summary>
        [EnumMember(Value = "ONLINE_PAYMENT_ACCOUNT")]
        OnlinePaymentAccount = 10,

        /// <summary>
        /// <c>UTILITY_ACCOUNT</c>
        /// </summary>
        [EnumMember(Value = "UTILITY_ACCOUNT")]
        UtilityAccount = 11,

        /// <summary>
        /// <c>BANK_STATEMENT</c>
        /// </summary>
        [EnumMember(Value = "BANK_STATEMENT")]
        BankStatement = 12,

        /// <summary>
        /// <c>TAX_STATEMENT</c>
        /// </summary>
        [EnumMember(Value = "TAX_STATEMENT")]
        TaxStatement = 13,

        /// <summary>
        /// <c>ADDRESS_DATABASE</c>
        /// </summary>
        [EnumMember(Value = "ADDRESS_DATABASE")]
        AddressDatabase = 14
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
