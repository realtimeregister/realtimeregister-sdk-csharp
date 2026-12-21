/*
 * Realtime Register API: the .NET client
 *
 * API version 2.18.0
 */


using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using RealtimeRegister.Client;
using RealtimeRegister.Model;

namespace RealtimeRegister.Api
{
    /// <summary>
    /// The Dns operations: <c>client.Dns</c>.
    /// </summary>
    public interface IDnsApi
    {
        /// <summary>
        /// Acknowledge DS update
        /// </summary>
        /// <remarks>
        /// Used to notify the DNS service the DS record / Key Data has been updated at the domain provider and the key rollover can continue. Only applicable to unmanaged zones.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/ackDsUpdate/">API reference</seealso>
        void AckDsUpdate(long processId);

        /// <summary>
        /// Acknowledge DS update
        /// </summary>
        /// <remarks>
        /// Used to notify the DNS service the DS record / Key Data has been updated at the domain provider and the key rollover can continue. Only applicable to unmanaged zones.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/ackDsUpdate/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> AckDsUpdateWithHttpInfo(long processId);

        /// <summary>
        /// Acknowledge DS update
        /// </summary>
        /// <remarks>
        /// Used to notify the DNS service the DS record / Key Data has been updated at the domain provider and the key rollover can continue. Only applicable to unmanaged zones.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/ackDsUpdate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>A task that completes once the api has answered.</returns>
        Task AckDsUpdateAsync(long processId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Acknowledge DS update
        /// </summary>
        /// <remarks>
        /// Used to notify the DNS service the DS record / Key Data has been updated at the domain provider and the key rollover can continue. Only applicable to unmanaged zones.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/ackDsUpdate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> AckDsUpdateWithHttpInfoAsync(long processId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create DNS template
        /// </summary>
        /// <remarks>
        /// <para>Used to create a DNS template.</para><para>DNS templates are used as a template of DNS-records to create/update Premium or Basic DNS-zones when creating/updating domains with a Premium or Basic DNS-zone.</para>
        /// </remarks>
        /// <param name="name">The name of the template</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/createDnsTemplate/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse CreateDnsTemplate(string name, CreateTemplateCommand command);

        /// <summary>
        /// Create DNS template
        /// </summary>
        /// <remarks>
        /// <para>Used to create a DNS template.</para><para>DNS templates are used as a template of DNS-records to create/update Premium or Basic DNS-zones when creating/updating domains with a Premium or Basic DNS-zone.</para>
        /// </remarks>
        /// <param name="name">The name of the template</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/createDnsTemplate/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> CreateDnsTemplateWithHttpInfo(string name, CreateTemplateCommand command);

        /// <summary>
        /// Create DNS template
        /// </summary>
        /// <remarks>
        /// <para>Used to create a DNS template.</para><para>DNS templates are used as a template of DNS-records to create/update Premium or Basic DNS-zones when creating/updating domains with a Premium or Basic DNS-zone.</para>
        /// </remarks>
        /// <param name="name">The name of the template</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/createDnsTemplate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> CreateDnsTemplateAsync(string name, CreateTemplateCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create DNS template
        /// </summary>
        /// <remarks>
        /// <para>Used to create a DNS template.</para><para>DNS templates are used as a template of DNS-records to create/update Premium or Basic DNS-zones when creating/updating domains with a Premium or Basic DNS-zone.</para>
        /// </remarks>
        /// <param name="name">The name of the template</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/createDnsTemplate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> CreateDnsTemplateWithHttpInfoAsync(string name, CreateTemplateCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create DNS zone
        /// </summary>
        /// <remarks>
        /// <para>Used to create an unmanaged DNS zone, only one zone can exist per service. If a zone exists for the specified service that is pending deletion, the existing zone is removed immediately in order to allow the creation of the new zone.</para><para>For a description of the different DNS services and their capabilities, see our <see href="https://kb.realtimeregister.com/article/355-dns-zones">Knowledge Base</see>.</para>
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/createDnsZone/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        ProcessResponse<CreateDnsZoneResponse> CreateDnsZone(CreateZoneCommand command);

        /// <summary>
        /// Create DNS zone
        /// </summary>
        /// <remarks>
        /// <para>Used to create an unmanaged DNS zone, only one zone can exist per service. If a zone exists for the specified service that is pending deletion, the existing zone is removed immediately in order to allow the creation of the new zone.</para><para>For a description of the different DNS services and their capabilities, see our <see href="https://kb.realtimeregister.com/article/355-dns-zones">Knowledge Base</see>.</para>
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/createDnsZone/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<CreateDnsZoneResponse> CreateDnsZoneWithHttpInfo(CreateZoneCommand command);

        /// <summary>
        /// Create DNS zone
        /// </summary>
        /// <remarks>
        /// <para>Used to create an unmanaged DNS zone, only one zone can exist per service. If a zone exists for the specified service that is pending deletion, the existing zone is removed immediately in order to allow the creation of the new zone.</para><para>For a description of the different DNS services and their capabilities, see our <see href="https://kb.realtimeregister.com/article/355-dns-zones">Knowledge Base</see>.</para>
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/createDnsZone/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        Task<ProcessResponse<CreateDnsZoneResponse>> CreateDnsZoneAsync(CreateZoneCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create DNS zone
        /// </summary>
        /// <remarks>
        /// <para>Used to create an unmanaged DNS zone, only one zone can exist per service. If a zone exists for the specified service that is pending deletion, the existing zone is removed immediately in order to allow the creation of the new zone.</para><para>For a description of the different DNS services and their capabilities, see our <see href="https://kb.realtimeregister.com/article/355-dns-zones">Knowledge Base</see>.</para>
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/createDnsZone/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<CreateDnsZoneResponse>> CreateDnsZoneWithHttpInfoAsync(CreateZoneCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete DNS template
        /// </summary>
        /// <remarks>
        /// Used to delete a DNS template
        /// </remarks>
        /// <param name="name">The name of the template</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/deleteDnsTemplate/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse DeleteDnsTemplate(string name);

        /// <summary>
        /// Delete DNS template
        /// </summary>
        /// <remarks>
        /// Used to delete a DNS template
        /// </remarks>
        /// <param name="name">The name of the template</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/deleteDnsTemplate/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> DeleteDnsTemplateWithHttpInfo(string name);

        /// <summary>
        /// Delete DNS template
        /// </summary>
        /// <remarks>
        /// Used to delete a DNS template
        /// </remarks>
        /// <param name="name">The name of the template</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/deleteDnsTemplate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> DeleteDnsTemplateAsync(string name, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete DNS template
        /// </summary>
        /// <remarks>
        /// Used to delete a DNS template
        /// </remarks>
        /// <param name="name">The name of the template</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/deleteDnsTemplate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> DeleteDnsTemplateWithHttpInfoAsync(string name, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete DNS zone
        /// </summary>
        /// <remarks>
        /// <para>Used to delete a DNS zone.</para><para>Managed zones can only be removed through <see href="https://realtimeregister.com/docs/api/domains/updateDomain/">domain update</see> and are automatically removed when the domain is deleted or transferred out.</para>
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/deleteDnsZone/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse DeleteDnsZone(long zoneId);

        /// <summary>
        /// Delete DNS zone
        /// </summary>
        /// <remarks>
        /// <para>Used to delete a DNS zone.</para><para>Managed zones can only be removed through <see href="https://realtimeregister.com/docs/api/domains/updateDomain/">domain update</see> and are automatically removed when the domain is deleted or transferred out.</para>
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/deleteDnsZone/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> DeleteDnsZoneWithHttpInfo(long zoneId);

        /// <summary>
        /// Delete DNS zone
        /// </summary>
        /// <remarks>
        /// <para>Used to delete a DNS zone.</para><para>Managed zones can only be removed through <see href="https://realtimeregister.com/docs/api/domains/updateDomain/">domain update</see> and are automatically removed when the domain is deleted or transferred out.</para>
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/deleteDnsZone/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> DeleteDnsZoneAsync(long zoneId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete DNS zone
        /// </summary>
        /// <remarks>
        /// <para>Used to delete a DNS zone.</para><para>Managed zones can only be removed through <see href="https://realtimeregister.com/docs/api/domains/updateDomain/">domain update</see> and are automatically removed when the domain is deleted or transferred out.</para>
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/deleteDnsZone/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> DeleteDnsZoneWithHttpInfoAsync(long zoneId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get template
        /// </summary>
        /// <remarks>
        /// Used to get a template
        /// </remarks>
        /// <param name="name">The name of the template</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/getDnsTemplate/">API reference</seealso>
        /// <returns>The answer.</returns>
        DnsTemplate GetDnsTemplate(string name);

        /// <summary>
        /// Get template
        /// </summary>
        /// <remarks>
        /// Used to get a template
        /// </remarks>
        /// <param name="name">The name of the template</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/getDnsTemplate/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<DnsTemplate> GetDnsTemplateWithHttpInfo(string name);

        /// <summary>
        /// Get template
        /// </summary>
        /// <remarks>
        /// Used to get a template
        /// </remarks>
        /// <param name="name">The name of the template</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/getDnsTemplate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<DnsTemplate> GetDnsTemplateAsync(string name, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get template
        /// </summary>
        /// <remarks>
        /// Used to get a template
        /// </remarks>
        /// <param name="name">The name of the template</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/getDnsTemplate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<DnsTemplate>> GetDnsTemplateWithHttpInfoAsync(string name, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetDnsTemplate with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseDnsTemplate"/>,
        /// whose properties are all optional, where GetDnsTemplate answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.DnsTemplateFields"/>; at least one.</param>
        /// <param name="name">The name of the template</param>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/getDnsTemplate/">API reference</seealso>
        SparseDnsTemplate GetDnsTemplateSparse(string name, IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields);

        /// <summary>GetDnsTemplateSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="name">The name of the template</param>
        ApiResponse<SparseDnsTemplate> GetDnsTemplateSparseWithHttpInfo(string name, IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields);

        /// <summary>GetDnsTemplateSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="name">The name of the template</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseDnsTemplate> GetDnsTemplateSparseAsync(string name, IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetDnsTemplateSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="name">The name of the template</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseDnsTemplate>> GetDnsTemplateSparseWithHttpInfoAsync(string name, IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get DNS zone
        /// </summary>
        /// <remarks>
        /// Used to get a DNS zone. For managed zones this call is also available on the url <c>/domains/{domainName}/zone</c>.
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/getDnsZone/">API reference</seealso>
        /// <returns>The answer.</returns>
        DnsZone GetDnsZone(long zoneId);

        /// <summary>
        /// Get DNS zone
        /// </summary>
        /// <remarks>
        /// Used to get a DNS zone. For managed zones this call is also available on the url <c>/domains/{domainName}/zone</c>.
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/getDnsZone/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<DnsZone> GetDnsZoneWithHttpInfo(long zoneId);

        /// <summary>
        /// Get DNS zone
        /// </summary>
        /// <remarks>
        /// Used to get a DNS zone. For managed zones this call is also available on the url <c>/domains/{domainName}/zone</c>.
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/getDnsZone/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<DnsZone> GetDnsZoneAsync(long zoneId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get DNS zone
        /// </summary>
        /// <remarks>
        /// Used to get a DNS zone. For managed zones this call is also available on the url <c>/domains/{domainName}/zone</c>.
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/getDnsZone/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<DnsZone>> GetDnsZoneWithHttpInfoAsync(long zoneId, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetDnsZone with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseDnsZone"/>,
        /// whose properties are all optional, where GetDnsZone answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.DnsZoneFields"/>; at least one.</param>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/getDnsZone/">API reference</seealso>
        SparseDnsZone GetDnsZoneSparse(long zoneId, IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields);

        /// <summary>GetDnsZoneSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="zoneId">The DNS zone ID</param>
        ApiResponse<SparseDnsZone> GetDnsZoneSparseWithHttpInfo(long zoneId, IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields);

        /// <summary>GetDnsZoneSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseDnsZone> GetDnsZoneSparseAsync(long zoneId, IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetDnsZoneSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseDnsZone>> GetDnsZoneSparseWithHttpInfoAsync(long zoneId, IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get DNS zone statistics
        /// </summary>
        /// <remarks>
        /// Used to get DNS zone statistics
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/getDnsZoneStatistics/">API reference</seealso>
        /// <returns>The answer.</returns>
        DnsZoneStats GetDnsZoneStatistics(long zoneId);

        /// <summary>
        /// Get DNS zone statistics
        /// </summary>
        /// <remarks>
        /// Used to get DNS zone statistics
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/getDnsZoneStatistics/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<DnsZoneStats> GetDnsZoneStatisticsWithHttpInfo(long zoneId);

        /// <summary>
        /// Get DNS zone statistics
        /// </summary>
        /// <remarks>
        /// Used to get DNS zone statistics
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/getDnsZoneStatistics/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<DnsZoneStats> GetDnsZoneStatisticsAsync(long zoneId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get DNS zone statistics
        /// </summary>
        /// <remarks>
        /// Used to get DNS zone statistics
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/getDnsZoneStatistics/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<DnsZoneStats>> GetDnsZoneStatisticsWithHttpInfoAsync(long zoneId, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetDnsZoneStatistics with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseDnsZoneStats"/>,
        /// whose properties are all optional, where GetDnsZoneStatistics answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.DnsZoneStatsFields"/>; at least one.</param>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/getDnsZoneStatistics/">API reference</seealso>
        SparseDnsZoneStats GetDnsZoneStatisticsSparse(long zoneId, IEnumerable<Field<RealtimeRegister.Model.DnsZoneStatsFields>> fields);

        /// <summary>GetDnsZoneStatisticsSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="zoneId">The DNS zone ID</param>
        ApiResponse<SparseDnsZoneStats> GetDnsZoneStatisticsSparseWithHttpInfo(long zoneId, IEnumerable<Field<RealtimeRegister.Model.DnsZoneStatsFields>> fields);

        /// <summary>GetDnsZoneStatisticsSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseDnsZoneStats> GetDnsZoneStatisticsSparseAsync(long zoneId, IEnumerable<Field<RealtimeRegister.Model.DnsZoneStatsFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetDnsZoneStatisticsSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseDnsZoneStats>> GetDnsZoneStatisticsSparseWithHttpInfoAsync(long zoneId, IEnumerable<Field<RealtimeRegister.Model.DnsZoneStatsFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// Request a key rollover for a DNSSEC signed zone
        /// </summary>
        /// <remarks>
        /// Request a key rollover for a DNSSEC signed zone. Normally this is initiated by the DNS service when necessary, this call can however be used to initiate the process to test your key rollover automation for unmanaged zones.
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/keyRolloverDnsZone/">API reference</seealso>
        void KeyRolloverDnsZone(long zoneId);

        /// <summary>
        /// Request a key rollover for a DNSSEC signed zone
        /// </summary>
        /// <remarks>
        /// Request a key rollover for a DNSSEC signed zone. Normally this is initiated by the DNS service when necessary, this call can however be used to initiate the process to test your key rollover automation for unmanaged zones.
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/keyRolloverDnsZone/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> KeyRolloverDnsZoneWithHttpInfo(long zoneId);

        /// <summary>
        /// Request a key rollover for a DNSSEC signed zone
        /// </summary>
        /// <remarks>
        /// Request a key rollover for a DNSSEC signed zone. Normally this is initiated by the DNS service when necessary, this call can however be used to initiate the process to test your key rollover automation for unmanaged zones.
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/keyRolloverDnsZone/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>A task that completes once the api has answered.</returns>
        Task KeyRolloverDnsZoneAsync(long zoneId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Request a key rollover for a DNSSEC signed zone
        /// </summary>
        /// <remarks>
        /// Request a key rollover for a DNSSEC signed zone. Normally this is initiated by the DNS service when necessary, this call can however be used to initiate the process to test your key rollover automation for unmanaged zones.
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/keyRolloverDnsZone/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> KeyRolloverDnsZoneWithHttpInfoAsync(long zoneId, CancellationToken cancellationToken = default);

        /// <summary>
        /// List templates
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search templates.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>name</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DnsTemplateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DnsTemplateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/listDnsTemplates/">API reference</seealso>
        /// <returns>The answer.</returns>
        DnsTemplatesList ListDnsTemplates(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List templates
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search templates.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>name</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DnsTemplateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DnsTemplateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/listDnsTemplates/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<DnsTemplatesList> ListDnsTemplatesWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List templates
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search templates.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>name</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DnsTemplateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DnsTemplateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/listDnsTemplates/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<DnsTemplatesList> ListDnsTemplatesAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List templates
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search templates.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>name</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DnsTemplateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DnsTemplateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/listDnsTemplates/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<DnsTemplatesList>> ListDnsTemplatesWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListDnsTemplates with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseDnsTemplatesList"/>,
        /// whose properties are all optional, where ListDnsTemplates answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.DnsTemplateFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DnsTemplateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DnsTemplateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/listDnsTemplates/">API reference</seealso>
        SparseDnsTemplatesList ListDnsTemplatesSparse(IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListDnsTemplatesSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DnsTemplateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DnsTemplateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseDnsTemplatesList> ListDnsTemplatesSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListDnsTemplatesSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DnsTemplateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DnsTemplateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseDnsTemplatesList> ListDnsTemplatesSparseAsync(IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListDnsTemplatesSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DnsTemplateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DnsTemplateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseDnsTemplatesList>> ListDnsTemplatesSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListDnsTemplates matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountDnsTemplates(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, string? q = default);

        /// <summary>CountDnsTemplates, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountDnsTemplatesAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListDnsTemplates, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportDnsTemplates, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<DnsTemplatesList> ListDnsTemplatesPages(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListDnsTemplatesPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<DnsTemplatesList> ListDnsTemplatesPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListDnsTemplates, read a page at a time as they are needed: the
        /// entities of ListDnsTemplatesPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<DnsTemplate> ListDnsTemplatesAll(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListDnsTemplatesAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<DnsTemplate> ListDnsTemplatesAllAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListDnsTemplates matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseDnsTemplate"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseDnsTemplate> ExportDnsTemplates(IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, string? q = default);

        /// <summary>ExportDnsTemplates, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseDnsTemplate> ExportDnsTemplatesAsync(IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportDnsTemplates written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportDnsTemplates does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportDnsTemplatesTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, string? q = default);

        /// <summary>ExportDnsTemplatesTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportDnsTemplatesToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List DNS zones
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search DNS zones.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>name</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>deletionDate</term><description>Timestamp, ✓</description></item><item><term>service</term><description>Enum, ✓</description></item><item><term>template</term><description>String, ✓</description></item><item><term>master</term><description>String, ✓</description></item><item><term>dnssec</term><description>Boolean, ✓</description></item><item><term>ns</term><description>List &lt;String&gt;</description></item><item><term>managed</term><description>Boolean, ✓</description></item><item><term>content</term><description>List &lt;String&gt;</description></item><item><term>publicKey</term><description>List &lt;String&gt;</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DnsZoneFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DnsZoneOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/listDnsZones/">API reference</seealso>
        /// <returns>The answer.</returns>
        DnsZonesList ListDnsZones(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List DNS zones
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search DNS zones.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>name</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>deletionDate</term><description>Timestamp, ✓</description></item><item><term>service</term><description>Enum, ✓</description></item><item><term>template</term><description>String, ✓</description></item><item><term>master</term><description>String, ✓</description></item><item><term>dnssec</term><description>Boolean, ✓</description></item><item><term>ns</term><description>List &lt;String&gt;</description></item><item><term>managed</term><description>Boolean, ✓</description></item><item><term>content</term><description>List &lt;String&gt;</description></item><item><term>publicKey</term><description>List &lt;String&gt;</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DnsZoneFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DnsZoneOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/listDnsZones/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<DnsZonesList> ListDnsZonesWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List DNS zones
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search DNS zones.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>name</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>deletionDate</term><description>Timestamp, ✓</description></item><item><term>service</term><description>Enum, ✓</description></item><item><term>template</term><description>String, ✓</description></item><item><term>master</term><description>String, ✓</description></item><item><term>dnssec</term><description>Boolean, ✓</description></item><item><term>ns</term><description>List &lt;String&gt;</description></item><item><term>managed</term><description>Boolean, ✓</description></item><item><term>content</term><description>List &lt;String&gt;</description></item><item><term>publicKey</term><description>List &lt;String&gt;</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DnsZoneFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DnsZoneOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/listDnsZones/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<DnsZonesList> ListDnsZonesAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List DNS zones
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search DNS zones.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>name</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>deletionDate</term><description>Timestamp, ✓</description></item><item><term>service</term><description>Enum, ✓</description></item><item><term>template</term><description>String, ✓</description></item><item><term>master</term><description>String, ✓</description></item><item><term>dnssec</term><description>Boolean, ✓</description></item><item><term>ns</term><description>List &lt;String&gt;</description></item><item><term>managed</term><description>Boolean, ✓</description></item><item><term>content</term><description>List &lt;String&gt;</description></item><item><term>publicKey</term><description>List &lt;String&gt;</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DnsZoneFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DnsZoneOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/listDnsZones/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<DnsZonesList>> ListDnsZonesWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListDnsZones with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseDnsZonesList"/>,
        /// whose properties are all optional, where ListDnsZones answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.DnsZoneFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DnsZoneFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DnsZoneOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/listDnsZones/">API reference</seealso>
        SparseDnsZonesList ListDnsZonesSparse(IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListDnsZonesSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DnsZoneFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DnsZoneOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseDnsZonesList> ListDnsZonesSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListDnsZonesSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DnsZoneFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DnsZoneOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseDnsZonesList> ListDnsZonesSparseAsync(IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListDnsZonesSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DnsZoneFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DnsZoneOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseDnsZonesList>> ListDnsZonesSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListDnsZones matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountDnsZones(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, string? q = default);

        /// <summary>CountDnsZones, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountDnsZonesAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListDnsZones, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportDnsZones, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<DnsZonesList> ListDnsZonesPages(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListDnsZonesPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<DnsZonesList> ListDnsZonesPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListDnsZones, read a page at a time as they are needed: the
        /// entities of ListDnsZonesPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<DnsZone> ListDnsZonesAll(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListDnsZonesAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<DnsZone> ListDnsZonesAllAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListDnsZones matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseDnsZone"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseDnsZone> ExportDnsZones(IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, string? q = default);

        /// <summary>ExportDnsZones, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseDnsZone> ExportDnsZonesAsync(IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportDnsZones written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportDnsZones does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportDnsZonesTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, string? q = default);

        /// <summary>ExportDnsZonesTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportDnsZonesToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieve a zone from its master
        /// </summary>
        /// <remarks>
        /// Initiate a retrieval from the master. Normally this is initiated via DNS NOTIFY, this call can however be used for debugging purposes.
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/retrieveDnsZone/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse RetrieveDnsZone(long zoneId);

        /// <summary>
        /// Retrieve a zone from its master
        /// </summary>
        /// <remarks>
        /// Initiate a retrieval from the master. Normally this is initiated via DNS NOTIFY, this call can however be used for debugging purposes.
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/retrieveDnsZone/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> RetrieveDnsZoneWithHttpInfo(long zoneId);

        /// <summary>
        /// Retrieve a zone from its master
        /// </summary>
        /// <remarks>
        /// Initiate a retrieval from the master. Normally this is initiated via DNS NOTIFY, this call can however be used for debugging purposes.
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/retrieveDnsZone/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> RetrieveDnsZoneAsync(long zoneId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieve a zone from its master
        /// </summary>
        /// <remarks>
        /// Initiate a retrieval from the master. Normally this is initiated via DNS NOTIFY, this call can however be used for debugging purposes.
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/retrieveDnsZone/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> RetrieveDnsZoneWithHttpInfoAsync(long zoneId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update DNS template
        /// </summary>
        /// <remarks>
        /// <para>Used to update a DNS template.</para><para>DNS templates can be linked to multiple zones. When a DNS-template is then updated, the update will be forced to all zones connected to that template.</para>
        /// </remarks>
        /// <param name="name">The name of the template</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/updateDnsTemplate/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse UpdateDnsTemplate(string name, UpdateTemplateCommand command);

        /// <summary>
        /// Update DNS template
        /// </summary>
        /// <remarks>
        /// <para>Used to update a DNS template.</para><para>DNS templates can be linked to multiple zones. When a DNS-template is then updated, the update will be forced to all zones connected to that template.</para>
        /// </remarks>
        /// <param name="name">The name of the template</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/updateDnsTemplate/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> UpdateDnsTemplateWithHttpInfo(string name, UpdateTemplateCommand command);

        /// <summary>
        /// Update DNS template
        /// </summary>
        /// <remarks>
        /// <para>Used to update a DNS template.</para><para>DNS templates can be linked to multiple zones. When a DNS-template is then updated, the update will be forced to all zones connected to that template.</para>
        /// </remarks>
        /// <param name="name">The name of the template</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/updateDnsTemplate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> UpdateDnsTemplateAsync(string name, UpdateTemplateCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update DNS template
        /// </summary>
        /// <remarks>
        /// <para>Used to update a DNS template.</para><para>DNS templates can be linked to multiple zones. When a DNS-template is then updated, the update will be forced to all zones connected to that template.</para>
        /// </remarks>
        /// <param name="name">The name of the template</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/updateDnsTemplate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> UpdateDnsTemplateWithHttpInfoAsync(string name, UpdateTemplateCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update DNS zone
        /// </summary>
        /// <remarks>
        /// <para>Used to update a DNS zone. For managed zones this call is also available on the url <c>/domains/{domainName}/zone/update</c>.</para><para>For managed zones the name servers and DNSSEC settings can only be changed through <see href="https://realtimeregister.com/docs/api/domains/updateDomain/">domain update</see>.</para>
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/updateDnsZone/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse UpdateDnsZone(long zoneId, UpdateZoneCommand command);

        /// <summary>
        /// Update DNS zone
        /// </summary>
        /// <remarks>
        /// <para>Used to update a DNS zone. For managed zones this call is also available on the url <c>/domains/{domainName}/zone/update</c>.</para><para>For managed zones the name servers and DNSSEC settings can only be changed through <see href="https://realtimeregister.com/docs/api/domains/updateDomain/">domain update</see>.</para>
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/updateDnsZone/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> UpdateDnsZoneWithHttpInfo(long zoneId, UpdateZoneCommand command);

        /// <summary>
        /// Update DNS zone
        /// </summary>
        /// <remarks>
        /// <para>Used to update a DNS zone. For managed zones this call is also available on the url <c>/domains/{domainName}/zone/update</c>.</para><para>For managed zones the name servers and DNSSEC settings can only be changed through <see href="https://realtimeregister.com/docs/api/domains/updateDomain/">domain update</see>.</para>
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/updateDnsZone/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> UpdateDnsZoneAsync(long zoneId, UpdateZoneCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update DNS zone
        /// </summary>
        /// <remarks>
        /// <para>Used to update a DNS zone. For managed zones this call is also available on the url <c>/domains/{domainName}/zone/update</c>.</para><para>For managed zones the name servers and DNSSEC settings can only be changed through <see href="https://realtimeregister.com/docs/api/domains/updateDomain/">domain update</see>.</para>
        /// </remarks>
        /// <param name="zoneId">The DNS zone ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/dns/updateDnsZone/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> UpdateDnsZoneWithHttpInfoAsync(long zoneId, UpdateZoneCommand command, CancellationToken cancellationToken = default);

    }

    internal sealed class DnsApi : IDnsApi
    {
        private readonly ApiClient _client;
        private readonly string? _customer;
        private readonly ICacheProvider _cache;

        internal DnsApi(ApiClient client, string? customer, ICacheProvider cache)
        {
            _client = client;
            _customer = customer;
            _cache = cache;
        }

        /// <summary>The customer an operation scoped to one acts for.</summary>
        private string RequireCustomer()
        {
            if (string.IsNullOrEmpty(_customer))
            {
                throw new InvalidOperationException("this operation acts for a customer, and the client was built"
                    + " without one: new RealtimeRegisterClient(apiKey, customer: \"<your customer handle>\")");
            }
            return _customer;
        }

        /// <summary>
        /// A copy of a command to fill the customer in on, made through json: the fill belongs to
        /// the request, and a command sent again through a client for another customer must not
        /// carry this one's.
        /// </summary>
        private static T CopyCommand<T>(T command) => Json.Deserialize<T>(Json.Serialize(command));

        private static ApiResponse<T> Checked<T>(string operation, ApiResponse<T> response)
        {
            var error = TypedExceptions.For(operation, response);
            if (error != null) throw error;
            return response;
        }

        /// <summary>The request of AckDsUpdate, which every variant of it sends.</summary>
        private RequestOptions AckDsUpdateRequest(long processId)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("processId", ClientUtils.ParameterToString(processId));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public void AckDsUpdate(long processId)
        {
            var response = AckDsUpdateWithHttpInfo(processId);
                    }

        /// <inheritdoc/>
        public ApiResponse<object> AckDsUpdateWithHttpInfo(long processId) =>
            Checked("AckDsUpdate", _client.Send<object>("POST", "/processes/{processId}/ack-ds-update", AckDsUpdateRequest(processId)));

        /// <inheritdoc/>
        public async Task AckDsUpdateAsync(long processId, CancellationToken cancellationToken = default)
        {
            var response = await AckDsUpdateWithHttpInfoAsync(processId, cancellationToken).ConfigureAwait(false);
                    }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> AckDsUpdateWithHttpInfoAsync(long processId, CancellationToken cancellationToken = default) =>
            Checked("AckDsUpdate", await _client.SendAsync<object>("POST", "/processes/{processId}/ack-ds-update", AckDsUpdateRequest(processId), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of CreateDnsTemplate, which every variant of it sends.</summary>
        private RequestOptions CreateDnsTemplateRequest(string name, CreateTemplateCommand command)
        {
            if (name == null) throw new ArgumentNullException(nameof(name));
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            options.PathParameters.Add("name", ClientUtils.ParameterToString(name));
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse CreateDnsTemplate(string name, CreateTemplateCommand command)
        {
            var response = CreateDnsTemplateWithHttpInfo(name, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> CreateDnsTemplateWithHttpInfo(string name, CreateTemplateCommand command) =>
            Checked("CreateDnsTemplate", _client.Send<object>("POST", "/customers/{customer}/dnstemplates/{name}", CreateDnsTemplateRequest(name, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> CreateDnsTemplateAsync(string name, CreateTemplateCommand command, CancellationToken cancellationToken = default)
        {
            var response = await CreateDnsTemplateWithHttpInfoAsync(name, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> CreateDnsTemplateWithHttpInfoAsync(string name, CreateTemplateCommand command, CancellationToken cancellationToken = default) =>
            Checked("CreateDnsTemplate", await _client.SendAsync<object>("POST", "/customers/{customer}/dnstemplates/{name}", CreateDnsTemplateRequest(name, command), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of CreateDnsZone, which every variant of it sends.</summary>
        private RequestOptions CreateDnsZoneRequest(CreateZoneCommand command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse<CreateDnsZoneResponse> CreateDnsZone(CreateZoneCommand command)
        {
            var response = CreateDnsZoneWithHttpInfo(command);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public ApiResponse<CreateDnsZoneResponse> CreateDnsZoneWithHttpInfo(CreateZoneCommand command) =>
            Checked("CreateDnsZone", _client.Send<CreateDnsZoneResponse>("POST", "/dns/zones", CreateDnsZoneRequest(command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse<CreateDnsZoneResponse>> CreateDnsZoneAsync(CreateZoneCommand command, CancellationToken cancellationToken = default)
        {
            var response = await CreateDnsZoneWithHttpInfoAsync(command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<CreateDnsZoneResponse>> CreateDnsZoneWithHttpInfoAsync(CreateZoneCommand command, CancellationToken cancellationToken = default) =>
            Checked("CreateDnsZone", await _client.SendAsync<CreateDnsZoneResponse>("POST", "/dns/zones", CreateDnsZoneRequest(command), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of DeleteDnsTemplate, which every variant of it sends.</summary>
        private RequestOptions DeleteDnsTemplateRequest(string name)
        {
            if (name == null) throw new ArgumentNullException(nameof(name));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            options.PathParameters.Add("name", ClientUtils.ParameterToString(name));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse DeleteDnsTemplate(string name)
        {
            var response = DeleteDnsTemplateWithHttpInfo(name);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> DeleteDnsTemplateWithHttpInfo(string name) =>
            Checked("DeleteDnsTemplate", _client.Send<object>("DELETE", "/customers/{customer}/dnstemplates/{name}", DeleteDnsTemplateRequest(name)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> DeleteDnsTemplateAsync(string name, CancellationToken cancellationToken = default)
        {
            var response = await DeleteDnsTemplateWithHttpInfoAsync(name, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> DeleteDnsTemplateWithHttpInfoAsync(string name, CancellationToken cancellationToken = default) =>
            Checked("DeleteDnsTemplate", await _client.SendAsync<object>("DELETE", "/customers/{customer}/dnstemplates/{name}", DeleteDnsTemplateRequest(name), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of DeleteDnsZone, which every variant of it sends.</summary>
        private RequestOptions DeleteDnsZoneRequest(long zoneId)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("zoneId", ClientUtils.ParameterToString(zoneId));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse DeleteDnsZone(long zoneId)
        {
            var response = DeleteDnsZoneWithHttpInfo(zoneId);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> DeleteDnsZoneWithHttpInfo(long zoneId) =>
            Checked("DeleteDnsZone", _client.Send<object>("DELETE", "/dns/zones/{zoneId}", DeleteDnsZoneRequest(zoneId)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> DeleteDnsZoneAsync(long zoneId, CancellationToken cancellationToken = default)
        {
            var response = await DeleteDnsZoneWithHttpInfoAsync(zoneId, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> DeleteDnsZoneWithHttpInfoAsync(long zoneId, CancellationToken cancellationToken = default) =>
            Checked("DeleteDnsZone", await _client.SendAsync<object>("DELETE", "/dns/zones/{zoneId}", DeleteDnsZoneRequest(zoneId), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetDnsTemplate, which every variant of it sends.</summary>
        private RequestOptions GetDnsTemplateRequest(string name, string? fields = null)
        {
            if (name == null) throw new ArgumentNullException(nameof(name));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            options.PathParameters.Add("name", ClientUtils.ParameterToString(name));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public DnsTemplate GetDnsTemplate(string name)
        {
            var response = GetDnsTemplateWithHttpInfo(name);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<DnsTemplate> GetDnsTemplateWithHttpInfo(string name) =>
            Checked("GetDnsTemplate", _client.Send<DnsTemplate>("GET", "/customers/{customer}/dnstemplates/{name}", GetDnsTemplateRequest(name)));

        /// <inheritdoc/>
        public async Task<DnsTemplate> GetDnsTemplateAsync(string name, CancellationToken cancellationToken = default)
        {
            var response = await GetDnsTemplateWithHttpInfoAsync(name, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<DnsTemplate>> GetDnsTemplateWithHttpInfoAsync(string name, CancellationToken cancellationToken = default) =>
            Checked("GetDnsTemplate", await _client.SendAsync<DnsTemplate>("GET", "/customers/{customer}/dnstemplates/{name}", GetDnsTemplateRequest(name), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseDnsTemplate GetDnsTemplateSparse(string name, IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields) =>
            GetDnsTemplateSparseWithHttpInfo(name, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseDnsTemplate> GetDnsTemplateSparseWithHttpInfo(string name, IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields) =>
            Checked("GetDnsTemplateSparse", _client.Send<SparseDnsTemplate>("GET", "/customers/{customer}/dnstemplates/{name}", GetDnsTemplateRequest(name, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseDnsTemplate> GetDnsTemplateSparseAsync(string name, IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetDnsTemplateSparseWithHttpInfoAsync(name, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseDnsTemplate>> GetDnsTemplateSparseWithHttpInfoAsync(string name, IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetDnsTemplateSparse", await _client.SendAsync<SparseDnsTemplate>("GET", "/customers/{customer}/dnstemplates/{name}", GetDnsTemplateRequest(name, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetDnsZone, which every variant of it sends.</summary>
        private RequestOptions GetDnsZoneRequest(long zoneId, string? fields = null)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("zoneId", ClientUtils.ParameterToString(zoneId));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public DnsZone GetDnsZone(long zoneId)
        {
            var response = GetDnsZoneWithHttpInfo(zoneId);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<DnsZone> GetDnsZoneWithHttpInfo(long zoneId) =>
            Checked("GetDnsZone", _client.Send<DnsZone>("GET", "/dns/zones/{zoneId}", GetDnsZoneRequest(zoneId)));

        /// <inheritdoc/>
        public async Task<DnsZone> GetDnsZoneAsync(long zoneId, CancellationToken cancellationToken = default)
        {
            var response = await GetDnsZoneWithHttpInfoAsync(zoneId, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<DnsZone>> GetDnsZoneWithHttpInfoAsync(long zoneId, CancellationToken cancellationToken = default) =>
            Checked("GetDnsZone", await _client.SendAsync<DnsZone>("GET", "/dns/zones/{zoneId}", GetDnsZoneRequest(zoneId), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseDnsZone GetDnsZoneSparse(long zoneId, IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields) =>
            GetDnsZoneSparseWithHttpInfo(zoneId, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseDnsZone> GetDnsZoneSparseWithHttpInfo(long zoneId, IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields) =>
            Checked("GetDnsZoneSparse", _client.Send<SparseDnsZone>("GET", "/dns/zones/{zoneId}", GetDnsZoneRequest(zoneId, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseDnsZone> GetDnsZoneSparseAsync(long zoneId, IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetDnsZoneSparseWithHttpInfoAsync(zoneId, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseDnsZone>> GetDnsZoneSparseWithHttpInfoAsync(long zoneId, IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetDnsZoneSparse", await _client.SendAsync<SparseDnsZone>("GET", "/dns/zones/{zoneId}", GetDnsZoneRequest(zoneId, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetDnsZoneStatistics, which every variant of it sends.</summary>
        private RequestOptions GetDnsZoneStatisticsRequest(long zoneId, string? fields = null)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("zoneId", ClientUtils.ParameterToString(zoneId));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public DnsZoneStats GetDnsZoneStatistics(long zoneId)
        {
            var response = GetDnsZoneStatisticsWithHttpInfo(zoneId);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<DnsZoneStats> GetDnsZoneStatisticsWithHttpInfo(long zoneId) =>
            Checked("GetDnsZoneStatistics", _client.Send<DnsZoneStats>("GET", "/dns/zones/{zoneId}/stats", GetDnsZoneStatisticsRequest(zoneId)));

        /// <inheritdoc/>
        public async Task<DnsZoneStats> GetDnsZoneStatisticsAsync(long zoneId, CancellationToken cancellationToken = default)
        {
            var response = await GetDnsZoneStatisticsWithHttpInfoAsync(zoneId, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<DnsZoneStats>> GetDnsZoneStatisticsWithHttpInfoAsync(long zoneId, CancellationToken cancellationToken = default) =>
            Checked("GetDnsZoneStatistics", await _client.SendAsync<DnsZoneStats>("GET", "/dns/zones/{zoneId}/stats", GetDnsZoneStatisticsRequest(zoneId), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseDnsZoneStats GetDnsZoneStatisticsSparse(long zoneId, IEnumerable<Field<RealtimeRegister.Model.DnsZoneStatsFields>> fields) =>
            GetDnsZoneStatisticsSparseWithHttpInfo(zoneId, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseDnsZoneStats> GetDnsZoneStatisticsSparseWithHttpInfo(long zoneId, IEnumerable<Field<RealtimeRegister.Model.DnsZoneStatsFields>> fields) =>
            Checked("GetDnsZoneStatisticsSparse", _client.Send<SparseDnsZoneStats>("GET", "/dns/zones/{zoneId}/stats", GetDnsZoneStatisticsRequest(zoneId, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseDnsZoneStats> GetDnsZoneStatisticsSparseAsync(long zoneId, IEnumerable<Field<RealtimeRegister.Model.DnsZoneStatsFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetDnsZoneStatisticsSparseWithHttpInfoAsync(zoneId, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseDnsZoneStats>> GetDnsZoneStatisticsSparseWithHttpInfoAsync(long zoneId, IEnumerable<Field<RealtimeRegister.Model.DnsZoneStatsFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetDnsZoneStatisticsSparse", await _client.SendAsync<SparseDnsZoneStats>("GET", "/dns/zones/{zoneId}/stats", GetDnsZoneStatisticsRequest(zoneId, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of KeyRolloverDnsZone, which every variant of it sends.</summary>
        private RequestOptions KeyRolloverDnsZoneRequest(long zoneId)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("zoneId", ClientUtils.ParameterToString(zoneId));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public void KeyRolloverDnsZone(long zoneId)
        {
            var response = KeyRolloverDnsZoneWithHttpInfo(zoneId);
                    }

        /// <inheritdoc/>
        public ApiResponse<object> KeyRolloverDnsZoneWithHttpInfo(long zoneId) =>
            Checked("KeyRolloverDnsZone", _client.Send<object>("POST", "/dns/zones/{zoneId}/key-rollover", KeyRolloverDnsZoneRequest(zoneId)));

        /// <inheritdoc/>
        public async Task KeyRolloverDnsZoneAsync(long zoneId, CancellationToken cancellationToken = default)
        {
            var response = await KeyRolloverDnsZoneWithHttpInfoAsync(zoneId, cancellationToken).ConfigureAwait(false);
                    }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> KeyRolloverDnsZoneWithHttpInfoAsync(long zoneId, CancellationToken cancellationToken = default) =>
            Checked("KeyRolloverDnsZone", await _client.SendAsync<object>("POST", "/dns/zones/{zoneId}/key-rollover", KeyRolloverDnsZoneRequest(zoneId), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of ListDnsTemplates, which every variant of it sends.</summary>
        private RequestOptions ListDnsTemplatesRequest(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            if (filter != null)
            options.QueryParameters.Add(Filter.ToMultiMap(filter));
            if (order != null)
            options.QueryParameters.Add(Filter.OrderToMultiMap("order", order));
            if (offset != null)
            options.QueryParameters.Add("offset", ClientUtils.ParameterToString(offset));
            if (limit != null)
            options.QueryParameters.Add("limit", ClientUtils.ParameterToString(limit));
            if (q != null)
            options.QueryParameters.Add("q", ClientUtils.ParameterToString(q));
            if (total != null)
            options.QueryParameters.Add("total", ClientUtils.ParameterToString(total));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public DnsTemplatesList ListDnsTemplates(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListDnsTemplatesWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<DnsTemplatesList> ListDnsTemplatesWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListDnsTemplates", _client.Send<DnsTemplatesList>("GET", "/customers/{customer}/dnstemplates", ListDnsTemplatesRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<DnsTemplatesList> ListDnsTemplatesAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListDnsTemplatesWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<DnsTemplatesList>> ListDnsTemplatesWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListDnsTemplates", await _client.SendAsync<DnsTemplatesList>("GET", "/customers/{customer}/dnstemplates", ListDnsTemplatesRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseDnsTemplatesList ListDnsTemplatesSparse(IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListDnsTemplatesSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseDnsTemplatesList> ListDnsTemplatesSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListDnsTemplatesSparse", _client.Send<SparseDnsTemplatesList>("GET", "/customers/{customer}/dnstemplates", ListDnsTemplatesRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseDnsTemplatesList> ListDnsTemplatesSparseAsync(IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListDnsTemplatesSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseDnsTemplatesList>> ListDnsTemplatesSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListDnsTemplatesSparse", await _client.SendAsync<SparseDnsTemplatesList>("GET", "/customers/{customer}/dnstemplates", ListDnsTemplatesRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountDnsTemplates(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListDnsTemplates", ListDnsTemplates(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountDnsTemplatesAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListDnsTemplates", (await ListDnsTemplatesAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<DnsTemplatesList> ListDnsTemplatesPages(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListDnsTemplates(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<DnsTemplatesList> ListDnsTemplatesPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListDnsTemplatesAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<DnsTemplate> ListDnsTemplatesAll(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListDnsTemplatesPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<DnsTemplate> ListDnsTemplatesAllAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListDnsTemplatesPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListDnsTemplates: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListDnsTemplatesExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order, string? q)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("customer", RequireCustomer());
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            options.QueryParameters.Add("export", "true");
            if (order != null) options.QueryParameters.Add(Filter.OrderToMultiMap("order", order));
            if (q != null) options.QueryParameters.Add("q", q);
            // one query parameter per condition, in the order given, as the listing sends them
            if (filter != null) options.QueryParameters.Add(Filter.ToMultiMap(filter));
            PlaceholderGuard.Refuse(options);
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/customers/{customer}/dnstemplates", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseDnsTemplate> ExportDnsTemplates(IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, string? q = default)
        {
            var request = ListDnsTemplatesExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseDnsTemplate>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseDnsTemplate> ExportDnsTemplatesAsync(IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListDnsTemplatesExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseDnsTemplate>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportDnsTemplatesTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListDnsTemplatesExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportDnsTemplatesToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.DnsTemplateFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.DnsTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsTemplateFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListDnsTemplatesExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>The request of ListDnsZones, which every variant of it sends.</summary>
        private RequestOptions ListDnsZonesRequest(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            if (filter != null)
            options.QueryParameters.Add(Filter.ToMultiMap(filter));
            if (order != null)
            options.QueryParameters.Add(Filter.OrderToMultiMap("order", order));
            if (offset != null)
            options.QueryParameters.Add("offset", ClientUtils.ParameterToString(offset));
            if (limit != null)
            options.QueryParameters.Add("limit", ClientUtils.ParameterToString(limit));
            if (q != null)
            options.QueryParameters.Add("q", ClientUtils.ParameterToString(q));
            if (total != null)
            options.QueryParameters.Add("total", ClientUtils.ParameterToString(total));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public DnsZonesList ListDnsZones(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListDnsZonesWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<DnsZonesList> ListDnsZonesWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListDnsZones", _client.Send<DnsZonesList>("GET", "/dns/zones", ListDnsZonesRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<DnsZonesList> ListDnsZonesAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListDnsZonesWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<DnsZonesList>> ListDnsZonesWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListDnsZones", await _client.SendAsync<DnsZonesList>("GET", "/dns/zones", ListDnsZonesRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseDnsZonesList ListDnsZonesSparse(IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListDnsZonesSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseDnsZonesList> ListDnsZonesSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListDnsZonesSparse", _client.Send<SparseDnsZonesList>("GET", "/dns/zones", ListDnsZonesRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseDnsZonesList> ListDnsZonesSparseAsync(IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListDnsZonesSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseDnsZonesList>> ListDnsZonesSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListDnsZonesSparse", await _client.SendAsync<SparseDnsZonesList>("GET", "/dns/zones", ListDnsZonesRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountDnsZones(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListDnsZones", ListDnsZones(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountDnsZonesAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListDnsZones", (await ListDnsZonesAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<DnsZonesList> ListDnsZonesPages(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListDnsZones(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<DnsZonesList> ListDnsZonesPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListDnsZonesAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<DnsZone> ListDnsZonesAll(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListDnsZonesPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<DnsZone> ListDnsZonesAllAsync(IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListDnsZonesPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListDnsZones: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListDnsZonesExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order, string? q)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            options.QueryParameters.Add("export", "true");
            if (order != null) options.QueryParameters.Add(Filter.OrderToMultiMap("order", order));
            if (q != null) options.QueryParameters.Add("q", q);
            // one query parameter per condition, in the order given, as the listing sends them
            if (filter != null) options.QueryParameters.Add(Filter.ToMultiMap(filter));
            PlaceholderGuard.Refuse(options);
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/dns/zones", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseDnsZone> ExportDnsZones(IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, string? q = default)
        {
            var request = ListDnsZonesExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseDnsZone>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseDnsZone> ExportDnsZonesAsync(IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListDnsZonesExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseDnsZone>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportDnsZonesTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListDnsZonesExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportDnsZonesToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.DnsZoneFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.DnsZoneFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DnsZoneFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListDnsZonesExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>The request of RetrieveDnsZone, which every variant of it sends.</summary>
        private RequestOptions RetrieveDnsZoneRequest(long zoneId)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("zoneId", ClientUtils.ParameterToString(zoneId));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse RetrieveDnsZone(long zoneId)
        {
            var response = RetrieveDnsZoneWithHttpInfo(zoneId);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> RetrieveDnsZoneWithHttpInfo(long zoneId) =>
            Checked("RetrieveDnsZone", _client.Send<object>("POST", "/dns/zones/{zoneId}/retrieve", RetrieveDnsZoneRequest(zoneId)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> RetrieveDnsZoneAsync(long zoneId, CancellationToken cancellationToken = default)
        {
            var response = await RetrieveDnsZoneWithHttpInfoAsync(zoneId, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> RetrieveDnsZoneWithHttpInfoAsync(long zoneId, CancellationToken cancellationToken = default) =>
            Checked("RetrieveDnsZone", await _client.SendAsync<object>("POST", "/dns/zones/{zoneId}/retrieve", RetrieveDnsZoneRequest(zoneId), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of UpdateDnsTemplate, which every variant of it sends.</summary>
        private RequestOptions UpdateDnsTemplateRequest(string name, UpdateTemplateCommand command)
        {
            if (name == null) throw new ArgumentNullException(nameof(name));
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            options.PathParameters.Add("name", ClientUtils.ParameterToString(name));
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse UpdateDnsTemplate(string name, UpdateTemplateCommand command)
        {
            var response = UpdateDnsTemplateWithHttpInfo(name, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> UpdateDnsTemplateWithHttpInfo(string name, UpdateTemplateCommand command) =>
            Checked("UpdateDnsTemplate", _client.Send<object>("POST", "/customers/{customer}/dnstemplates/{name}/update", UpdateDnsTemplateRequest(name, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> UpdateDnsTemplateAsync(string name, UpdateTemplateCommand command, CancellationToken cancellationToken = default)
        {
            var response = await UpdateDnsTemplateWithHttpInfoAsync(name, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> UpdateDnsTemplateWithHttpInfoAsync(string name, UpdateTemplateCommand command, CancellationToken cancellationToken = default) =>
            Checked("UpdateDnsTemplate", await _client.SendAsync<object>("POST", "/customers/{customer}/dnstemplates/{name}/update", UpdateDnsTemplateRequest(name, command), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of UpdateDnsZone, which every variant of it sends.</summary>
        private RequestOptions UpdateDnsZoneRequest(long zoneId, UpdateZoneCommand command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("zoneId", ClientUtils.ParameterToString(zoneId));
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse UpdateDnsZone(long zoneId, UpdateZoneCommand command)
        {
            var response = UpdateDnsZoneWithHttpInfo(zoneId, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> UpdateDnsZoneWithHttpInfo(long zoneId, UpdateZoneCommand command) =>
            Checked("UpdateDnsZone", _client.Send<object>("POST", "/dns/zones/{zoneId}/update", UpdateDnsZoneRequest(zoneId, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> UpdateDnsZoneAsync(long zoneId, UpdateZoneCommand command, CancellationToken cancellationToken = default)
        {
            var response = await UpdateDnsZoneWithHttpInfoAsync(zoneId, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> UpdateDnsZoneWithHttpInfoAsync(long zoneId, UpdateZoneCommand command, CancellationToken cancellationToken = default) =>
            Checked("UpdateDnsZone", await _client.SendAsync<object>("POST", "/dns/zones/{zoneId}/update", UpdateDnsZoneRequest(zoneId, command), cancellationToken).ConfigureAwait(false));
    }
}
