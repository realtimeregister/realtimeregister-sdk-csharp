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
    /// Identifies a brand notification template.
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum BrandTemplateName
    {
        /// <summary>
        /// <c>ERRP_WEEK</c>
        /// </summary>
        [EnumMember(Value = "ERRP_WEEK")]
        ErrpWeek = 1,

        /// <summary>
        /// <c>ERRP_MONTH</c>
        /// </summary>
        [EnumMember(Value = "ERRP_MONTH")]
        ErrpMonth = 2,

        /// <summary>
        /// <c>ERRP_CUSTOM</c>
        /// </summary>
        [EnumMember(Value = "ERRP_CUSTOM")]
        ErrpCustom = 3,

        /// <summary>
        /// <c>ERRP_EXPIRED</c>
        /// </summary>
        [EnumMember(Value = "ERRP_EXPIRED")]
        ErrpExpired = 4,

        /// <summary>
        /// <c>EXPIRED_PAGE</c>
        /// </summary>
        [EnumMember(Value = "EXPIRED_PAGE")]
        ExpiredPage = 5,

        /// <summary>
        /// <c>EMAIL_HEADER</c>
        /// </summary>
        [EnumMember(Value = "EMAIL_HEADER")]
        EmailHeader = 6,

        /// <summary>
        /// <c>EMAIL_FOOTER</c>
        /// </summary>
        [EnumMember(Value = "EMAIL_FOOTER")]
        EmailFooter = 7,

        /// <summary>
        /// <c>INCOMING_FOA</c>
        /// </summary>
        [EnumMember(Value = "INCOMING_FOA")]
        IncomingFoa = 8,

        /// <summary>
        /// <c>INCOMING_TOKEN</c>
        /// </summary>
        [EnumMember(Value = "INCOMING_TOKEN")]
        IncomingToken = 9,

        /// <summary>
        /// <c>OUTGOING_FOA</c>
        /// </summary>
        [EnumMember(Value = "OUTGOING_FOA")]
        OutgoingFoa = 10,

        /// <summary>
        /// <c>INTERNAL_FOA</c>
        /// </summary>
        [EnumMember(Value = "INTERNAL_FOA")]
        InternalFoa = 11,

        /// <summary>
        /// <c>WEB_HEADER</c>
        /// </summary>
        [EnumMember(Value = "WEB_HEADER")]
        WebHeader = 12,

        /// <summary>
        /// <c>WEB_FOOTER</c>
        /// </summary>
        [EnumMember(Value = "WEB_FOOTER")]
        WebFooter = 13,

        /// <summary>
        /// <c>INCOMING_FOA_FORM</c>
        /// </summary>
        [EnumMember(Value = "INCOMING_FOA_FORM")]
        IncomingFoaForm = 14,

        /// <summary>
        /// <c>INCOMING_TOKEN_FORM</c>
        /// </summary>
        [EnumMember(Value = "INCOMING_TOKEN_FORM")]
        IncomingTokenForm = 15,

        /// <summary>
        /// <c>OUTGOING_FOA_FORM</c>
        /// </summary>
        [EnumMember(Value = "OUTGOING_FOA_FORM")]
        OutgoingFoaForm = 16,

        /// <summary>
        /// <c>UPDATE_DOMAIN_TOKEN_FORM</c>
        /// </summary>
        [EnumMember(Value = "UPDATE_DOMAIN_TOKEN_FORM")]
        UpdateDomainTokenForm = 17,

        /// <summary>
        /// <c>INTERNAL_FOA_FORM</c>
        /// </summary>
        [EnumMember(Value = "INTERNAL_FOA_FORM")]
        InternalFoaForm = 18,

        /// <summary>
        /// <c>INTERNAL_TOKEN_FORM</c>
        /// </summary>
        [EnumMember(Value = "INTERNAL_TOKEN_FORM")]
        InternalTokenForm = 19,

        /// <summary>
        /// <c>CONFIRM_BRAND</c>
        /// </summary>
        [EnumMember(Value = "CONFIRM_BRAND")]
        ConfirmBrand = 20,

        /// <summary>
        /// <c>CONFIRM_BRAND_FORM</c>
        /// </summary>
        [EnumMember(Value = "CONFIRM_BRAND_FORM")]
        ConfirmBrandForm = 21,

        /// <summary>
        /// <c>VALIDATE_CONTACT</c>
        /// </summary>
        [EnumMember(Value = "VALIDATE_CONTACT")]
        ValidateContact = 22,

        /// <summary>
        /// <c>VALIDATE_CONTACT_FORM</c>
        /// </summary>
        [EnumMember(Value = "VALIDATE_CONTACT_FORM")]
        ValidateContactForm = 23,

        /// <summary>
        /// <c>WDRP</c>
        /// </summary>
        [EnumMember(Value = "WDRP")]
        Wdrp = 24,

        /// <summary>
        /// <c>THANK_YOU_PAGE</c>
        /// </summary>
        [EnumMember(Value = "THANK_YOU_PAGE")]
        ThankYouPage = 25,

        /// <summary>
        /// <c>ERROR_PAGE</c>
        /// </summary>
        [EnumMember(Value = "ERROR_PAGE")]
        ErrorPage = 26,

        /// <summary>
        /// <c>PENDING_VALIDATION</c>
        /// </summary>
        [EnumMember(Value = "PENDING_VALIDATION")]
        PendingValidation = 27,

        /// <summary>
        /// <c>TMCH_CLAIM_ACK</c>
        /// </summary>
        [EnumMember(Value = "TMCH_CLAIM_ACK")]
        TmchClaimAck = 28,

        /// <summary>
        /// <c>TMCH_CLAIM_ACK_FORM</c>
        /// </summary>
        [EnumMember(Value = "TMCH_CLAIM_ACK_FORM")]
        TmchClaimAckForm = 29,

        /// <summary>
        /// <c>TMCH_CLAIM_ACK_AND_VALIDATION</c>
        /// </summary>
        [EnumMember(Value = "TMCH_CLAIM_ACK_AND_VALIDATION")]
        TmchClaimAckAndValidation = 30,

        /// <summary>
        /// <c>TMCH_CLAIM_ACK_AND_VALIDATION_FORM</c>
        /// </summary>
        [EnumMember(Value = "TMCH_CLAIM_ACK_AND_VALIDATION_FORM")]
        TmchClaimAckAndValidationForm = 31,

        /// <summary>
        /// <c>CLEAR_DOMAIN_REGISTRANT</c>
        /// </summary>
        [EnumMember(Value = "CLEAR_DOMAIN_REGISTRANT")]
        ClearDomainRegistrant = 32,

        /// <summary>
        /// <c>CLEAR_DOMAIN_REGISTRANT_FORM</c>
        /// </summary>
        [EnumMember(Value = "CLEAR_DOMAIN_REGISTRANT_FORM")]
        ClearDomainRegistrantForm = 33,

        /// <summary>
        /// <c>CLEAR_DOMAIN_REGISTRANT_CONFIRMATION</c>
        /// </summary>
        [EnumMember(Value = "CLEAR_DOMAIN_REGISTRANT_CONFIRMATION")]
        ClearDomainRegistrantConfirmation = 34,

        /// <summary>
        /// <c>UPDATE_DOMAIN</c>
        /// </summary>
        [EnumMember(Value = "UPDATE_DOMAIN")]
        UpdateDomain = 35,

        /// <summary>
        /// <c>UPDATE_DOMAIN_OLD_REGISTRANT</c>
        /// </summary>
        [EnumMember(Value = "UPDATE_DOMAIN_OLD_REGISTRANT")]
        UpdateDomainOldRegistrant = 36,

        /// <summary>
        /// <c>UPDATE_DOMAIN_OLD_REGISTRANT_FORM</c>
        /// </summary>
        [EnumMember(Value = "UPDATE_DOMAIN_OLD_REGISTRANT_FORM")]
        UpdateDomainOldRegistrantForm = 37,

        /// <summary>
        /// <c>UPDATE_DOMAIN_NEW_REGISTRANT</c>
        /// </summary>
        [EnumMember(Value = "UPDATE_DOMAIN_NEW_REGISTRANT")]
        UpdateDomainNewRegistrant = 38,

        /// <summary>
        /// <c>UPDATE_DOMAIN_NEW_REGISTRANT_FORM</c>
        /// </summary>
        [EnumMember(Value = "UPDATE_DOMAIN_NEW_REGISTRANT_FORM")]
        UpdateDomainNewRegistrantForm = 39,

        /// <summary>
        /// <c>OLD_REGISTRANT_CHANGE_NOTIFICATION</c>
        /// </summary>
        [EnumMember(Value = "OLD_REGISTRANT_CHANGE_NOTIFICATION")]
        OldRegistrantChangeNotification = 40,

        /// <summary>
        /// <c>NEW_REGISTRANT_CHANGE_NOTIFICATION</c>
        /// </summary>
        [EnumMember(Value = "NEW_REGISTRANT_CHANGE_NOTIFICATION")]
        NewRegistrantChangeNotification = 41,

        /// <summary>
        /// <c>UPDATE_CONTACT_OLD_REGISTRANT</c>
        /// </summary>
        [EnumMember(Value = "UPDATE_CONTACT_OLD_REGISTRANT")]
        UpdateContactOldRegistrant = 42,

        /// <summary>
        /// <c>UPDATE_CONTACT_OLD_REGISTRANT_FORM</c>
        /// </summary>
        [EnumMember(Value = "UPDATE_CONTACT_OLD_REGISTRANT_FORM")]
        UpdateContactOldRegistrantForm = 43,

        /// <summary>
        /// <c>UPDATE_CONTACT_NEW_REGISTRANT</c>
        /// </summary>
        [EnumMember(Value = "UPDATE_CONTACT_NEW_REGISTRANT")]
        UpdateContactNewRegistrant = 44,

        /// <summary>
        /// <c>UPDATE_CONTACT_NEW_REGISTRANT_FORM</c>
        /// </summary>
        [EnumMember(Value = "UPDATE_CONTACT_NEW_REGISTRANT_FORM")]
        UpdateContactNewRegistrantForm = 45,

        /// <summary>
        /// <c>INTERNAL_TRANSFER_NEW_REGISTRANT</c>
        /// </summary>
        [EnumMember(Value = "INTERNAL_TRANSFER_NEW_REGISTRANT")]
        InternalTransferNewRegistrant = 46,

        /// <summary>
        /// <c>INTERNAL_TRANSFER_NEW_REGISTRANT_FORM</c>
        /// </summary>
        [EnumMember(Value = "INTERNAL_TRANSFER_NEW_REGISTRANT_FORM")]
        InternalTransferNewRegistrantForm = 47,

        /// <summary>
        /// <c>INCOMING_TRANSFER_NEW_REGISTRANT</c>
        /// </summary>
        [EnumMember(Value = "INCOMING_TRANSFER_NEW_REGISTRANT")]
        IncomingTransferNewRegistrant = 48,

        /// <summary>
        /// <c>INCOMING_TRANSFER_NEW_REGISTRANT_FORM</c>
        /// </summary>
        [EnumMember(Value = "INCOMING_TRANSFER_NEW_REGISTRANT_FORM")]
        IncomingTransferNewRegistrantForm = 49,

        /// <summary>
        /// <c>OUTGOING_TRANSFER_PRIVACY_PROTECT</c>
        /// </summary>
        [EnumMember(Value = "OUTGOING_TRANSFER_PRIVACY_PROTECT")]
        OutgoingTransferPrivacyProtect = 50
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
