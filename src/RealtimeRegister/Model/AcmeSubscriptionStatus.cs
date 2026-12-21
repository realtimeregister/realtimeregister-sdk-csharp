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
    /// <para>The status of the ACME subscription</para><list type="bullet"><item><description><c>ACTIVE</c> - ACME subscription is active</description></item><item><description><c>SUSPENDED</c> - ACME subscription is suspended</description></item><item><description><c>PENDING_ORGANIZATION_VALIDATION</c> - ACME subscription is pending completion of organization validation</description></item><item><description><c>REVOKED</c> - ACME subscription is revoked</description></item></list>
    /// </summary>
    [JsonConverter(typeof(RealtimeRegister.Client.TolerantEnumConverter))]
    public enum AcmeSubscriptionStatus
    {
        /// <summary>
        /// <c>ACTIVE</c>
        /// </summary>
        [EnumMember(Value = "ACTIVE")]
        Active = 1,

        /// <summary>
        /// <c>SUSPENDED</c>
        /// </summary>
        [EnumMember(Value = "SUSPENDED")]
        Suspended = 2,

        /// <summary>
        /// <c>PENDING_ORGANIZATION_VALIDATION</c>
        /// </summary>
        [EnumMember(Value = "PENDING_ORGANIZATION_VALIDATION")]
        PendingOrganizationValidation = 3,

        /// <summary>
        /// <c>REVOKED</c>
        /// </summary>
        [EnumMember(Value = "REVOKED")]
        Revoked = 4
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
