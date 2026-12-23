/*
 * Realtime Register API: the .NET client
 *
 * API version 2.18.1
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
    /// The Domains operations: <c>client.Domains</c>.
    /// </summary>
    public interface IDomainsApi
    {
        /// <summary>
        /// Transfer authorization
        /// </summary>
        /// <remarks>
        /// Used to approve or reject a domain transfer
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="processId">Process ID of the transfer</param>
        /// <param name="action">The action</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/authorizeDomainTransfer/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse AuthorizeDomainTransfer(string domainName, long processId, TransferAction action);

        /// <summary>
        /// Transfer authorization
        /// </summary>
        /// <remarks>
        /// Used to approve or reject a domain transfer
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="processId">Process ID of the transfer</param>
        /// <param name="action">The action</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/authorizeDomainTransfer/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> AuthorizeDomainTransferWithHttpInfo(string domainName, long processId, TransferAction action);

        /// <summary>
        /// Transfer authorization
        /// </summary>
        /// <remarks>
        /// Used to approve or reject a domain transfer
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="processId">Process ID of the transfer</param>
        /// <param name="action">The action</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/authorizeDomainTransfer/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> AuthorizeDomainTransferAsync(string domainName, long processId, TransferAction action, CancellationToken cancellationToken = default);

        /// <summary>
        /// Transfer authorization
        /// </summary>
        /// <remarks>
        /// Used to approve or reject a domain transfer
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="processId">Process ID of the transfer</param>
        /// <param name="action">The action</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/authorizeDomainTransfer/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> AuthorizeDomainTransferWithHttpInfoAsync(string domainName, long processId, TransferAction action, CancellationToken cancellationToken = default);

        /// <summary>
        /// Check Domain Availability
        /// </summary>
        /// <remarks>
        /// Used to check availability of a domain name
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="languageCode">For IDN domains, the TLD specific language code for the domain name</param>
        /// <param name="renewPrice">If true, for available premium domains include a renewal price alongside the acquisition price</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/checkDomain/">API reference</seealso>
        /// <returns>The answer.</returns>
        CheckDomainResponse CheckDomain(string domainName, string? languageCode = default, bool? renewPrice = default);

        /// <summary>
        /// Check Domain Availability
        /// </summary>
        /// <remarks>
        /// Used to check availability of a domain name
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="languageCode">For IDN domains, the TLD specific language code for the domain name</param>
        /// <param name="renewPrice">If true, for available premium domains include a renewal price alongside the acquisition price</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/checkDomain/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<CheckDomainResponse> CheckDomainWithHttpInfo(string domainName, string? languageCode = default, bool? renewPrice = default);

        /// <summary>
        /// Check Domain Availability
        /// </summary>
        /// <remarks>
        /// Used to check availability of a domain name
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="languageCode">For IDN domains, the TLD specific language code for the domain name</param>
        /// <param name="renewPrice">If true, for available premium domains include a renewal price alongside the acquisition price</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/checkDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<CheckDomainResponse> CheckDomainAsync(string domainName, string? languageCode = default, bool? renewPrice = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Check Domain Availability
        /// </summary>
        /// <remarks>
        /// Used to check availability of a domain name
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="languageCode">For IDN domains, the TLD specific language code for the domain name</param>
        /// <param name="renewPrice">If true, for available premium domains include a renewal price alongside the acquisition price</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/checkDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<CheckDomainResponse>> CheckDomainWithHttpInfoAsync(string domainName, string? languageCode = default, bool? renewPrice = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Domain
        /// </summary>
        /// <remarks>
        /// <para>Used to register a new domain name</para><para>For more information about DNS zone operations and the interactions with domains see our <see href="https://kb.realtimeregister.com/article/355-dns-zones">Knowledge Base</see>.</para>
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/createDomain/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        ProcessResponse<CreateDomainResponse> CreateDomain(string domainName, CreateDomainCommand command);

        /// <summary>
        /// Create Domain
        /// </summary>
        /// <remarks>
        /// <para>Used to register a new domain name</para><para>For more information about DNS zone operations and the interactions with domains see our <see href="https://kb.realtimeregister.com/article/355-dns-zones">Knowledge Base</see>.</para>
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/createDomain/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<CreateDomainResponse> CreateDomainWithHttpInfo(string domainName, CreateDomainCommand command);

        /// <summary>
        /// Create Domain
        /// </summary>
        /// <remarks>
        /// <para>Used to register a new domain name</para><para>For more information about DNS zone operations and the interactions with domains see our <see href="https://kb.realtimeregister.com/article/355-dns-zones">Knowledge Base</see>.</para>
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/createDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        Task<ProcessResponse<CreateDomainResponse>> CreateDomainAsync(string domainName, CreateDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Domain
        /// </summary>
        /// <remarks>
        /// <para>Used to register a new domain name</para><para>For more information about DNS zone operations and the interactions with domains see our <see href="https://kb.realtimeregister.com/article/355-dns-zones">Knowledge Base</see>.</para>
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/createDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<CreateDomainResponse>> CreateDomainWithHttpInfoAsync(string domainName, CreateDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// What CreateDomain would cost, without carrying it out: the same request, which the
        /// api prices instead of executing.
        /// </summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        QuoteResponse CreateDomainAsQuote(string domainName, CreateDomainCommand command);

        /// <summary>CreateDomainAsQuote, with the response's status and headers.</summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        ApiResponse<QuoteResponse> CreateDomainAsQuoteWithHttpInfo(string domainName, CreateDomainCommand command);

        /// <summary>CreateDomainAsQuote, asynchronously.</summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<QuoteResponse> CreateDomainAsQuoteAsync(string domainName, CreateDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>CreateDomainAsQuoteWithHttpInfo, asynchronously.</summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<QuoteResponse>> CreateDomainAsQuoteWithHttpInfoAsync(string domainName, CreateDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete Domain
        /// </summary>
        /// <remarks>
        /// Used to delete a domain
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/deleteDomain/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        ProcessResponse<DomainResponse> DeleteDomain(string domainName);

        /// <summary>
        /// Delete Domain
        /// </summary>
        /// <remarks>
        /// Used to delete a domain
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/deleteDomain/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<DomainResponse> DeleteDomainWithHttpInfo(string domainName);

        /// <summary>
        /// Delete Domain
        /// </summary>
        /// <remarks>
        /// Used to delete a domain
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/deleteDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        Task<ProcessResponse<DomainResponse>> DeleteDomainAsync(string domainName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete Domain
        /// </summary>
        /// <remarks>
        /// Used to delete a domain
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/deleteDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<DomainResponse>> DeleteDomainWithHttpInfoAsync(string domainName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get domain
        /// </summary>
        /// <remarks>
        /// The response fields marked with <i>Gateway</i> are only available on gateway accounts and only for users with the <c>VIEW_REGISTRY_ACCOUNT</c> permission.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/getDomain/">API reference</seealso>
        /// <returns>The answer.</returns>
        Domain GetDomain(string domainName);

        /// <summary>
        /// Get domain
        /// </summary>
        /// <remarks>
        /// The response fields marked with <i>Gateway</i> are only available on gateway accounts and only for users with the <c>VIEW_REGISTRY_ACCOUNT</c> permission.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/getDomain/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<Domain> GetDomainWithHttpInfo(string domainName);

        /// <summary>
        /// Get domain
        /// </summary>
        /// <remarks>
        /// The response fields marked with <i>Gateway</i> are only available on gateway accounts and only for users with the <c>VIEW_REGISTRY_ACCOUNT</c> permission.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/getDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<Domain> GetDomainAsync(string domainName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get domain
        /// </summary>
        /// <remarks>
        /// The response fields marked with <i>Gateway</i> are only available on gateway accounts and only for users with the <c>VIEW_REGISTRY_ACCOUNT</c> permission.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/getDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<Domain>> GetDomainWithHttpInfoAsync(string domainName, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetDomain with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseDomain"/>,
        /// whose properties are all optional, where GetDomain answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.DomainFields"/>; at least one.</param>
        /// <param name="domainName">The domain name</param>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/getDomain/">API reference</seealso>
        SparseDomain GetDomainSparse(string domainName, IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields);

        /// <summary>GetDomainSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="domainName">The domain name</param>
        ApiResponse<SparseDomain> GetDomainSparseWithHttpInfo(string domainName, IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields);

        /// <summary>GetDomainSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="domainName">The domain name</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseDomain> GetDomainSparseAsync(string domainName, IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetDomainSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="domainName">The domain name</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseDomain>> GetDomainSparseWithHttpInfoAsync(string domainName, IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get domain transfer information
        /// </summary>
        /// <remarks>
        /// Used to get the status of a domain transfer. Omit the process ID (use the variant of this call without it) to retrieve the most recent transfer for the domain.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="processId">Process ID of the transfer</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/getDomainTransferInfo/">API reference</seealso>
        /// <returns>The answer.</returns>
        TransferDomainResponse GetDomainTransferInfo(string domainName, long processId);

        /// <summary>
        /// Get domain transfer information
        /// </summary>
        /// <remarks>
        /// Used to get the status of a domain transfer. Omit the process ID (use the variant of this call without it) to retrieve the most recent transfer for the domain.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="processId">Process ID of the transfer</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/getDomainTransferInfo/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<TransferDomainResponse> GetDomainTransferInfoWithHttpInfo(string domainName, long processId);

        /// <summary>
        /// Get domain transfer information
        /// </summary>
        /// <remarks>
        /// Used to get the status of a domain transfer. Omit the process ID (use the variant of this call without it) to retrieve the most recent transfer for the domain.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="processId">Process ID of the transfer</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/getDomainTransferInfo/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<TransferDomainResponse> GetDomainTransferInfoAsync(string domainName, long processId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get domain transfer information
        /// </summary>
        /// <remarks>
        /// Used to get the status of a domain transfer. Omit the process ID (use the variant of this call without it) to retrieve the most recent transfer for the domain.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="processId">Process ID of the transfer</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/getDomainTransferInfo/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<TransferDomainResponse>> GetDomainTransferInfoWithHttpInfoAsync(string domainName, long processId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get domain DNS zone
        /// </summary>
        /// <remarks>
        /// Used to get the managed DNS zone of a domain, without having to look up the ID of the zone
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/getDomainZone/">API reference</seealso>
        /// <returns>The answer.</returns>
        DnsZone GetDomainZone(string domainName);

        /// <summary>
        /// Get domain DNS zone
        /// </summary>
        /// <remarks>
        /// Used to get the managed DNS zone of a domain, without having to look up the ID of the zone
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/getDomainZone/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<DnsZone> GetDomainZoneWithHttpInfo(string domainName);

        /// <summary>
        /// Get domain DNS zone
        /// </summary>
        /// <remarks>
        /// Used to get the managed DNS zone of a domain, without having to look up the ID of the zone
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/getDomainZone/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<DnsZone> GetDomainZoneAsync(string domainName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get domain DNS zone
        /// </summary>
        /// <remarks>
        /// Used to get the managed DNS zone of a domain, without having to look up the ID of the zone
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/getDomainZone/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<DnsZone>> GetDomainZoneWithHttpInfoAsync(string domainName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get domain transfer information
        /// </summary>
        /// <remarks>
        /// Used to get the status of a domain transfer. This variant returns the most recent transfer for the domain; to retrieve a specific one, use the variant that takes a process ID.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/getLatestDomainTransferInfo/">API reference</seealso>
        /// <returns>The answer.</returns>
        TransferDomainResponse GetLatestDomainTransferInfo(string domainName);

        /// <summary>
        /// Get domain transfer information
        /// </summary>
        /// <remarks>
        /// Used to get the status of a domain transfer. This variant returns the most recent transfer for the domain; to retrieve a specific one, use the variant that takes a process ID.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/getLatestDomainTransferInfo/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<TransferDomainResponse> GetLatestDomainTransferInfoWithHttpInfo(string domainName);

        /// <summary>
        /// Get domain transfer information
        /// </summary>
        /// <remarks>
        /// Used to get the status of a domain transfer. This variant returns the most recent transfer for the domain; to retrieve a specific one, use the variant that takes a process ID.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/getLatestDomainTransferInfo/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<TransferDomainResponse> GetLatestDomainTransferInfoAsync(string domainName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get domain transfer information
        /// </summary>
        /// <remarks>
        /// Used to get the status of a domain transfer. This variant returns the most recent transfer for the domain; to retrieve a specific one, use the variant that takes a process ID.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/getLatestDomainTransferInfo/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<TransferDomainResponse>> GetLatestDomainTransferInfoWithHttpInfoAsync(string domainName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Info Domain
        /// </summary>
        /// <remarks>
        /// Info domain call at registry of a domain name.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="authcode">The auth code for a domain name when checking an external domain</param>
        /// <param name="type">The recursion type for recursive registry calls.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/infoDomain/">API reference</seealso>
        /// <returns>The answer.</returns>
        DomainInfo InfoDomain(string domainName, string? authcode = default, RecursiveType? type = default);

        /// <summary>
        /// Info Domain
        /// </summary>
        /// <remarks>
        /// Info domain call at registry of a domain name.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="authcode">The auth code for a domain name when checking an external domain</param>
        /// <param name="type">The recursion type for recursive registry calls.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/infoDomain/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<DomainInfo> InfoDomainWithHttpInfo(string domainName, string? authcode = default, RecursiveType? type = default);

        /// <summary>
        /// Info Domain
        /// </summary>
        /// <remarks>
        /// Info domain call at registry of a domain name.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="authcode">The auth code for a domain name when checking an external domain</param>
        /// <param name="type">The recursion type for recursive registry calls.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/infoDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<DomainInfo> InfoDomainAsync(string domainName, string? authcode = default, RecursiveType? type = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Info Domain
        /// </summary>
        /// <remarks>
        /// Info domain call at registry of a domain name.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="authcode">The auth code for a domain name when checking an external domain</param>
        /// <param name="type">The recursion type for recursive registry calls.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/infoDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<DomainInfo>> InfoDomainWithHttpInfoAsync(string domainName, string? authcode = default, RecursiveType? type = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List domains
        /// </summary>
        /// <remarks>
        /// <para>The response fields marked with <i>Gateway</i> are only available on gateway accounts and only for users with the <c>VIEW_REGISTRY_ACCOUNT</c> permission.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>domainName</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>expiryDate</term><description>Timestamp, ✓</description></item><item><term>registrant</term><description>String, ✓</description></item><item><term>brand</term><description>String, ✓</description></item><item><term>autoRenew</term><description>Boolean, ✓</description></item><item><term>childHosts</term><description>List &lt;String&gt;</description></item><item><term>languageCode</term><description>String, ✓</description></item><item><term>ns</term><description>List &lt;String&gt;</description></item><item><term>publicKey</term><description>List &lt;String&gt;</description></item><item><term>status</term><description>List &lt;Enum&gt;</description></item><item><term>admin</term><description>String</description></item><item><term>billing</term><description>String</description></item><item><term>tech</term><description>String</description></item><item><term>dnsSec</term><description>Boolean</description></item><item><term>privacyProtect</term><description>Boolean</description></item><item><term>premium</term><description>Boolean</description></item><item><term>gateway</term><description>Boolean</description></item><item><term>tld</term><description>String, ✓</description></item><item><term>sld</term><description>String, ✓</description></item><item><term>autoRenewPeriod</term><description>Integer</description></item><item><term>registryAccount</term><description>String, ✓</description></item><item><term>registry</term><description>String, ✓</description></item><item><term>zone</term><description>Enum, ✓</description></item><item><term>template</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DomainFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DomainOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/listDomains/">API reference</seealso>
        /// <returns>The answer.</returns>
        DomainsList ListDomains(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List domains
        /// </summary>
        /// <remarks>
        /// <para>The response fields marked with <i>Gateway</i> are only available on gateway accounts and only for users with the <c>VIEW_REGISTRY_ACCOUNT</c> permission.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>domainName</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>expiryDate</term><description>Timestamp, ✓</description></item><item><term>registrant</term><description>String, ✓</description></item><item><term>brand</term><description>String, ✓</description></item><item><term>autoRenew</term><description>Boolean, ✓</description></item><item><term>childHosts</term><description>List &lt;String&gt;</description></item><item><term>languageCode</term><description>String, ✓</description></item><item><term>ns</term><description>List &lt;String&gt;</description></item><item><term>publicKey</term><description>List &lt;String&gt;</description></item><item><term>status</term><description>List &lt;Enum&gt;</description></item><item><term>admin</term><description>String</description></item><item><term>billing</term><description>String</description></item><item><term>tech</term><description>String</description></item><item><term>dnsSec</term><description>Boolean</description></item><item><term>privacyProtect</term><description>Boolean</description></item><item><term>premium</term><description>Boolean</description></item><item><term>gateway</term><description>Boolean</description></item><item><term>tld</term><description>String, ✓</description></item><item><term>sld</term><description>String, ✓</description></item><item><term>autoRenewPeriod</term><description>Integer</description></item><item><term>registryAccount</term><description>String, ✓</description></item><item><term>registry</term><description>String, ✓</description></item><item><term>zone</term><description>Enum, ✓</description></item><item><term>template</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DomainFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DomainOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/listDomains/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<DomainsList> ListDomainsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List domains
        /// </summary>
        /// <remarks>
        /// <para>The response fields marked with <i>Gateway</i> are only available on gateway accounts and only for users with the <c>VIEW_REGISTRY_ACCOUNT</c> permission.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>domainName</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>expiryDate</term><description>Timestamp, ✓</description></item><item><term>registrant</term><description>String, ✓</description></item><item><term>brand</term><description>String, ✓</description></item><item><term>autoRenew</term><description>Boolean, ✓</description></item><item><term>childHosts</term><description>List &lt;String&gt;</description></item><item><term>languageCode</term><description>String, ✓</description></item><item><term>ns</term><description>List &lt;String&gt;</description></item><item><term>publicKey</term><description>List &lt;String&gt;</description></item><item><term>status</term><description>List &lt;Enum&gt;</description></item><item><term>admin</term><description>String</description></item><item><term>billing</term><description>String</description></item><item><term>tech</term><description>String</description></item><item><term>dnsSec</term><description>Boolean</description></item><item><term>privacyProtect</term><description>Boolean</description></item><item><term>premium</term><description>Boolean</description></item><item><term>gateway</term><description>Boolean</description></item><item><term>tld</term><description>String, ✓</description></item><item><term>sld</term><description>String, ✓</description></item><item><term>autoRenewPeriod</term><description>Integer</description></item><item><term>registryAccount</term><description>String, ✓</description></item><item><term>registry</term><description>String, ✓</description></item><item><term>zone</term><description>Enum, ✓</description></item><item><term>template</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DomainFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DomainOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/listDomains/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<DomainsList> ListDomainsAsync(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List domains
        /// </summary>
        /// <remarks>
        /// <para>The response fields marked with <i>Gateway</i> are only available on gateway accounts and only for users with the <c>VIEW_REGISTRY_ACCOUNT</c> permission.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>domainName</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>expiryDate</term><description>Timestamp, ✓</description></item><item><term>registrant</term><description>String, ✓</description></item><item><term>brand</term><description>String, ✓</description></item><item><term>autoRenew</term><description>Boolean, ✓</description></item><item><term>childHosts</term><description>List &lt;String&gt;</description></item><item><term>languageCode</term><description>String, ✓</description></item><item><term>ns</term><description>List &lt;String&gt;</description></item><item><term>publicKey</term><description>List &lt;String&gt;</description></item><item><term>status</term><description>List &lt;Enum&gt;</description></item><item><term>admin</term><description>String</description></item><item><term>billing</term><description>String</description></item><item><term>tech</term><description>String</description></item><item><term>dnsSec</term><description>Boolean</description></item><item><term>privacyProtect</term><description>Boolean</description></item><item><term>premium</term><description>Boolean</description></item><item><term>gateway</term><description>Boolean</description></item><item><term>tld</term><description>String, ✓</description></item><item><term>sld</term><description>String, ✓</description></item><item><term>autoRenewPeriod</term><description>Integer</description></item><item><term>registryAccount</term><description>String, ✓</description></item><item><term>registry</term><description>String, ✓</description></item><item><term>zone</term><description>Enum, ✓</description></item><item><term>template</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DomainFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DomainOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/listDomains/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<DomainsList>> ListDomainsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListDomains with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseDomainsList"/>,
        /// whose properties are all optional, where ListDomains answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.DomainFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DomainFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DomainOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/listDomains/">API reference</seealso>
        SparseDomainsList ListDomainsSparse(IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListDomainsSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DomainFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DomainOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseDomainsList> ListDomainsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListDomainsSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DomainFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DomainOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseDomainsList> ListDomainsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListDomainsSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.DomainFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.DomainOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseDomainsList>> ListDomainsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListDomains matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountDomains(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, string? q = default);

        /// <summary>CountDomains, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountDomainsAsync(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListDomains, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportDomains, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<DomainsList> ListDomainsPages(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListDomainsPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<DomainsList> ListDomainsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListDomains, read a page at a time as they are needed: the
        /// entities of ListDomainsPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<Domain> ListDomainsAll(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListDomainsAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<Domain> ListDomainsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListDomains matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseDomain"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseDomain> ExportDomains(IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, string? q = default);

        /// <summary>ExportDomains, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseDomain> ExportDomainsAsync(IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportDomains written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportDomains does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportDomainsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.DomainFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, string? q = default);

        /// <summary>ExportDomainsTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportDomainsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.DomainFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Push transfer domain
        /// </summary>
        /// <remarks>
        /// Used to initiate a push transfer of a domain
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/pushTransferDomain/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        ProcessResponse<TransferDomainResponse> PushTransferDomain(string domainName, PushTransferDomainCommand command);

        /// <summary>
        /// Push transfer domain
        /// </summary>
        /// <remarks>
        /// Used to initiate a push transfer of a domain
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/pushTransferDomain/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<TransferDomainResponse> PushTransferDomainWithHttpInfo(string domainName, PushTransferDomainCommand command);

        /// <summary>
        /// Push transfer domain
        /// </summary>
        /// <remarks>
        /// Used to initiate a push transfer of a domain
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/pushTransferDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        Task<ProcessResponse<TransferDomainResponse>> PushTransferDomainAsync(string domainName, PushTransferDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Push transfer domain
        /// </summary>
        /// <remarks>
        /// Used to initiate a push transfer of a domain
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/pushTransferDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<TransferDomainResponse>> PushTransferDomainWithHttpInfoAsync(string domainName, PushTransferDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Renew Domain
        /// </summary>
        /// <remarks>
        /// Used to renew a domain
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/renewDomain/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        ProcessResponse<DomainResponse> RenewDomain(string domainName, RenewDomainCommand command);

        /// <summary>
        /// Renew Domain
        /// </summary>
        /// <remarks>
        /// Used to renew a domain
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/renewDomain/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<DomainResponse> RenewDomainWithHttpInfo(string domainName, RenewDomainCommand command);

        /// <summary>
        /// Renew Domain
        /// </summary>
        /// <remarks>
        /// Used to renew a domain
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/renewDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        Task<ProcessResponse<DomainResponse>> RenewDomainAsync(string domainName, RenewDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Renew Domain
        /// </summary>
        /// <remarks>
        /// Used to renew a domain
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/renewDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<DomainResponse>> RenewDomainWithHttpInfoAsync(string domainName, RenewDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// What RenewDomain would cost, without carrying it out: the same request, which the
        /// api prices instead of executing.
        /// </summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        QuoteResponse RenewDomainAsQuote(string domainName, RenewDomainCommand command);

        /// <summary>RenewDomainAsQuote, with the response's status and headers.</summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        ApiResponse<QuoteResponse> RenewDomainAsQuoteWithHttpInfo(string domainName, RenewDomainCommand command);

        /// <summary>RenewDomainAsQuote, asynchronously.</summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<QuoteResponse> RenewDomainAsQuoteAsync(string domainName, RenewDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>RenewDomainAsQuoteWithHttpInfo, asynchronously.</summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<QuoteResponse>> RenewDomainAsQuoteWithHttpInfoAsync(string domainName, RenewDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Restore Domain
        /// </summary>
        /// <remarks>
        /// Used to restore a domain
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/restoreDomain/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        ProcessResponse<DomainResponse> RestoreDomain(string domainName, RestoreDomainCommand command);

        /// <summary>
        /// Restore Domain
        /// </summary>
        /// <remarks>
        /// Used to restore a domain
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/restoreDomain/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<DomainResponse> RestoreDomainWithHttpInfo(string domainName, RestoreDomainCommand command);

        /// <summary>
        /// Restore Domain
        /// </summary>
        /// <remarks>
        /// Used to restore a domain
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/restoreDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        Task<ProcessResponse<DomainResponse>> RestoreDomainAsync(string domainName, RestoreDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Restore Domain
        /// </summary>
        /// <remarks>
        /// Used to restore a domain
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/restoreDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<DomainResponse>> RestoreDomainWithHttpInfoAsync(string domainName, RestoreDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// What RestoreDomain would cost, without carrying it out: the same request, which the
        /// api prices instead of executing.
        /// </summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        QuoteResponse RestoreDomainAsQuote(string domainName, RestoreDomainCommand command);

        /// <summary>RestoreDomainAsQuote, with the response's status and headers.</summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        ApiResponse<QuoteResponse> RestoreDomainAsQuoteWithHttpInfo(string domainName, RestoreDomainCommand command);

        /// <summary>RestoreDomainAsQuote, asynchronously.</summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<QuoteResponse> RestoreDomainAsQuoteAsync(string domainName, RestoreDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>RestoreDomainAsQuoteWithHttpInfo, asynchronously.</summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<QuoteResponse>> RestoreDomainAsQuoteWithHttpInfoAsync(string domainName, RestoreDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Transfer Domain
        /// </summary>
        /// <remarks>
        /// Used to transfer a domain name to your account
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/transferDomain/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        ProcessResponse<TransferDomainResponse> TransferDomain(string domainName, IncomingTransferDomainCommand command);

        /// <summary>
        /// Transfer Domain
        /// </summary>
        /// <remarks>
        /// Used to transfer a domain name to your account
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/transferDomain/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<TransferDomainResponse> TransferDomainWithHttpInfo(string domainName, IncomingTransferDomainCommand command);

        /// <summary>
        /// Transfer Domain
        /// </summary>
        /// <remarks>
        /// Used to transfer a domain name to your account
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/transferDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        Task<ProcessResponse<TransferDomainResponse>> TransferDomainAsync(string domainName, IncomingTransferDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Transfer Domain
        /// </summary>
        /// <remarks>
        /// Used to transfer a domain name to your account
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/transferDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<TransferDomainResponse>> TransferDomainWithHttpInfoAsync(string domainName, IncomingTransferDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// What TransferDomain would cost, without carrying it out: the same request, which the
        /// api prices instead of executing.
        /// </summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        QuoteResponse TransferDomainAsQuote(string domainName, IncomingTransferDomainCommand command);

        /// <summary>TransferDomainAsQuote, with the response's status and headers.</summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        ApiResponse<QuoteResponse> TransferDomainAsQuoteWithHttpInfo(string domainName, IncomingTransferDomainCommand command);

        /// <summary>TransferDomainAsQuote, asynchronously.</summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<QuoteResponse> TransferDomainAsQuoteAsync(string domainName, IncomingTransferDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>TransferDomainAsQuoteWithHttpInfo, asynchronously.</summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<QuoteResponse>> TransferDomainAsQuoteWithHttpInfoAsync(string domainName, IncomingTransferDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Domain
        /// </summary>
        /// <remarks>
        /// Used to update a domain name. Only specified fields are updated, to remove an optional field specify it as empty.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/updateDomain/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        ProcessResponse<DomainResponse> UpdateDomain(string domainName, UpdateDomainCommand command);

        /// <summary>
        /// Update Domain
        /// </summary>
        /// <remarks>
        /// Used to update a domain name. Only specified fields are updated, to remove an optional field specify it as empty.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/updateDomain/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<DomainResponse> UpdateDomainWithHttpInfo(string domainName, UpdateDomainCommand command);

        /// <summary>
        /// Update Domain
        /// </summary>
        /// <remarks>
        /// Used to update a domain name. Only specified fields are updated, to remove an optional field specify it as empty.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/updateDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        Task<ProcessResponse<DomainResponse>> UpdateDomainAsync(string domainName, UpdateDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Domain
        /// </summary>
        /// <remarks>
        /// Used to update a domain name. Only specified fields are updated, to remove an optional field specify it as empty.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/updateDomain/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<DomainResponse>> UpdateDomainWithHttpInfoAsync(string domainName, UpdateDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// What UpdateDomain would cost, without carrying it out: the same request, which the
        /// api prices instead of executing.
        /// </summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        QuoteResponse UpdateDomainAsQuote(string domainName, UpdateDomainCommand command);

        /// <summary>UpdateDomainAsQuote, with the response's status and headers.</summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        ApiResponse<QuoteResponse> UpdateDomainAsQuoteWithHttpInfo(string domainName, UpdateDomainCommand command);

        /// <summary>UpdateDomainAsQuote, asynchronously.</summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<QuoteResponse> UpdateDomainAsQuoteAsync(string domainName, UpdateDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>UpdateDomainAsQuoteWithHttpInfo, asynchronously.</summary>
        /// <param name="domainName">The domain name</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<QuoteResponse>> UpdateDomainAsQuoteWithHttpInfoAsync(string domainName, UpdateDomainCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update domain DNS zone
        /// </summary>
        /// <remarks>
        /// Used to update the managed DNS zone of a domain, without having to look up the ID of the zone. Behaves the same as updating the DNS zone by its ID.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/updateDomainZone/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse UpdateDomainZone(string domainName, UpdateZoneCommand command);

        /// <summary>
        /// Update domain DNS zone
        /// </summary>
        /// <remarks>
        /// Used to update the managed DNS zone of a domain, without having to look up the ID of the zone. Behaves the same as updating the DNS zone by its ID.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/updateDomainZone/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> UpdateDomainZoneWithHttpInfo(string domainName, UpdateZoneCommand command);

        /// <summary>
        /// Update domain DNS zone
        /// </summary>
        /// <remarks>
        /// Used to update the managed DNS zone of a domain, without having to look up the ID of the zone. Behaves the same as updating the DNS zone by its ID.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/updateDomainZone/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> UpdateDomainZoneAsync(string domainName, UpdateZoneCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update domain DNS zone
        /// </summary>
        /// <remarks>
        /// Used to update the managed DNS zone of a domain, without having to look up the ID of the zone. Behaves the same as updating the DNS zone by its ID.
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/domains/updateDomainZone/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> UpdateDomainZoneWithHttpInfoAsync(string domainName, UpdateZoneCommand command, CancellationToken cancellationToken = default);

    }

    internal sealed class DomainsApi : IDomainsApi
    {
        private readonly ApiClient _client;
        private readonly string? _customer;
        private readonly ICacheProvider _cache;

        internal DomainsApi(ApiClient client, string? customer, ICacheProvider cache)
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

        /// <summary>The request of AuthorizeDomainTransfer, which every variant of it sends.</summary>
        private RequestOptions AuthorizeDomainTransferRequest(string domainName, long processId, TransferAction action)
        {
            if (domainName == null) throw new ArgumentNullException(nameof(domainName));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("domainName", ClientUtils.ParameterToString(domainName));
            options.PathParameters.Add("processId", ClientUtils.ParameterToString(processId));
            options.PathParameters.Add("action", ClientUtils.ParameterToString(action));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse AuthorizeDomainTransfer(string domainName, long processId, TransferAction action)
        {
            var response = AuthorizeDomainTransferWithHttpInfo(domainName, processId, action);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> AuthorizeDomainTransferWithHttpInfo(string domainName, long processId, TransferAction action) =>
            Checked("AuthorizeDomainTransfer", _client.Send<object>("POST", "/domains/{domainName}/transfer/{processId}/{action}", AuthorizeDomainTransferRequest(domainName, processId, action)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> AuthorizeDomainTransferAsync(string domainName, long processId, TransferAction action, CancellationToken cancellationToken = default)
        {
            var response = await AuthorizeDomainTransferWithHttpInfoAsync(domainName, processId, action, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> AuthorizeDomainTransferWithHttpInfoAsync(string domainName, long processId, TransferAction action, CancellationToken cancellationToken = default) =>
            Checked("AuthorizeDomainTransfer", await _client.SendAsync<object>("POST", "/domains/{domainName}/transfer/{processId}/{action}", AuthorizeDomainTransferRequest(domainName, processId, action), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of CheckDomain, which every variant of it sends.</summary>
        private RequestOptions CheckDomainRequest(string domainName, string? languageCode, bool? renewPrice)
        {
            if (domainName == null) throw new ArgumentNullException(nameof(domainName));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("domainName", ClientUtils.ParameterToString(domainName));
            if (languageCode != null)
            options.QueryParameters.Add("languageCode", ClientUtils.ParameterToString(languageCode));
            if (renewPrice != null)
            options.QueryParameters.Add("renewPrice", ClientUtils.ParameterToString(renewPrice));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public CheckDomainResponse CheckDomain(string domainName, string? languageCode = default, bool? renewPrice = default)
        {
            var response = CheckDomainWithHttpInfo(domainName, languageCode, renewPrice);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<CheckDomainResponse> CheckDomainWithHttpInfo(string domainName, string? languageCode = default, bool? renewPrice = default) =>
            Checked("CheckDomain", _client.Send<CheckDomainResponse>("GET", "/domains/{domainName}/check", CheckDomainRequest(domainName, languageCode, renewPrice)));

        /// <inheritdoc/>
        public async Task<CheckDomainResponse> CheckDomainAsync(string domainName, string? languageCode = default, bool? renewPrice = default, CancellationToken cancellationToken = default)
        {
            var response = await CheckDomainWithHttpInfoAsync(domainName, languageCode, renewPrice, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<CheckDomainResponse>> CheckDomainWithHttpInfoAsync(string domainName, string? languageCode = default, bool? renewPrice = default, CancellationToken cancellationToken = default) =>
            Checked("CheckDomain", await _client.SendAsync<CheckDomainResponse>("GET", "/domains/{domainName}/check", CheckDomainRequest(domainName, languageCode, renewPrice), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of CreateDomain, which every variant of it sends.</summary>
        private RequestOptions CreateDomainRequest(string domainName, CreateDomainCommand command, bool quote = false)
        {
            if (domainName == null) throw new ArgumentNullException(nameof(domainName));
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("domainName", ClientUtils.ParameterToString(domainName));
            // the command carries the customer: the client's when the caller left it unset,
            // never over one they set
            if (command != null && command.Customer == null) { command = CopyCommand(command); command.Customer = RequireCustomer(); }
            options.Data = command;
            // the api's own quote form: the same request, priced instead of carried out
            if (quote) options.QueryParameters.Add("quote", "true");
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse<CreateDomainResponse> CreateDomain(string domainName, CreateDomainCommand command)
        {
            var response = CreateDomainWithHttpInfo(domainName, command);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public ApiResponse<CreateDomainResponse> CreateDomainWithHttpInfo(string domainName, CreateDomainCommand command) =>
            Checked("CreateDomain", _client.Send<CreateDomainResponse>("POST", "/domains/{domainName}", CreateDomainRequest(domainName, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse<CreateDomainResponse>> CreateDomainAsync(string domainName, CreateDomainCommand command, CancellationToken cancellationToken = default)
        {
            var response = await CreateDomainWithHttpInfoAsync(domainName, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<CreateDomainResponse>> CreateDomainWithHttpInfoAsync(string domainName, CreateDomainCommand command, CancellationToken cancellationToken = default) =>
            Checked("CreateDomain", await _client.SendAsync<CreateDomainResponse>("POST", "/domains/{domainName}", CreateDomainRequest(domainName, command), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public QuoteResponse CreateDomainAsQuote(string domainName, CreateDomainCommand command) =>
            CreateDomainAsQuoteWithHttpInfo(domainName, command).Data;

        /// <inheritdoc/>
        public ApiResponse<QuoteResponse> CreateDomainAsQuoteWithHttpInfo(string domainName, CreateDomainCommand command) =>
            Checked("CreateDomainAsQuote", _client.Send<QuoteResponse>("POST", "/domains/{domainName}", CreateDomainRequest(domainName, command, quote: true)));

        /// <inheritdoc/>
        public async Task<QuoteResponse> CreateDomainAsQuoteAsync(string domainName, CreateDomainCommand command, CancellationToken cancellationToken = default) =>
            (await CreateDomainAsQuoteWithHttpInfoAsync(domainName, command, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<QuoteResponse>> CreateDomainAsQuoteWithHttpInfoAsync(string domainName, CreateDomainCommand command, CancellationToken cancellationToken = default) =>
            Checked("CreateDomainAsQuote", await _client.SendAsync<QuoteResponse>("POST", "/domains/{domainName}", CreateDomainRequest(domainName, command, quote: true), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of DeleteDomain, which every variant of it sends.</summary>
        private RequestOptions DeleteDomainRequest(string domainName)
        {
            if (domainName == null) throw new ArgumentNullException(nameof(domainName));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("domainName", ClientUtils.ParameterToString(domainName));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse<DomainResponse> DeleteDomain(string domainName)
        {
            var response = DeleteDomainWithHttpInfo(domainName);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public ApiResponse<DomainResponse> DeleteDomainWithHttpInfo(string domainName) =>
            Checked("DeleteDomain", _client.Send<DomainResponse>("DELETE", "/domains/{domainName}", DeleteDomainRequest(domainName)));

        /// <inheritdoc/>
        public async Task<ProcessResponse<DomainResponse>> DeleteDomainAsync(string domainName, CancellationToken cancellationToken = default)
        {
            var response = await DeleteDomainWithHttpInfoAsync(domainName, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<DomainResponse>> DeleteDomainWithHttpInfoAsync(string domainName, CancellationToken cancellationToken = default) =>
            Checked("DeleteDomain", await _client.SendAsync<DomainResponse>("DELETE", "/domains/{domainName}", DeleteDomainRequest(domainName), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetDomain, which every variant of it sends.</summary>
        private RequestOptions GetDomainRequest(string domainName, string? fields = null)
        {
            if (domainName == null) throw new ArgumentNullException(nameof(domainName));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("domainName", ClientUtils.ParameterToString(domainName));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public Domain GetDomain(string domainName)
        {
            var response = GetDomainWithHttpInfo(domainName);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<Domain> GetDomainWithHttpInfo(string domainName) =>
            Checked("GetDomain", _client.Send<Domain>("GET", "/domains/{domainName}", GetDomainRequest(domainName)));

        /// <inheritdoc/>
        public async Task<Domain> GetDomainAsync(string domainName, CancellationToken cancellationToken = default)
        {
            var response = await GetDomainWithHttpInfoAsync(domainName, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<Domain>> GetDomainWithHttpInfoAsync(string domainName, CancellationToken cancellationToken = default) =>
            Checked("GetDomain", await _client.SendAsync<Domain>("GET", "/domains/{domainName}", GetDomainRequest(domainName), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseDomain GetDomainSparse(string domainName, IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields) =>
            GetDomainSparseWithHttpInfo(domainName, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseDomain> GetDomainSparseWithHttpInfo(string domainName, IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields) =>
            Checked("GetDomainSparse", _client.Send<SparseDomain>("GET", "/domains/{domainName}", GetDomainRequest(domainName, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseDomain> GetDomainSparseAsync(string domainName, IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetDomainSparseWithHttpInfoAsync(domainName, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseDomain>> GetDomainSparseWithHttpInfoAsync(string domainName, IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetDomainSparse", await _client.SendAsync<SparseDomain>("GET", "/domains/{domainName}", GetDomainRequest(domainName, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetDomainTransferInfo, which every variant of it sends.</summary>
        private RequestOptions GetDomainTransferInfoRequest(string domainName, long processId)
        {
            if (domainName == null) throw new ArgumentNullException(nameof(domainName));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("domainName", ClientUtils.ParameterToString(domainName));
            options.PathParameters.Add("processId", ClientUtils.ParameterToString(processId));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public TransferDomainResponse GetDomainTransferInfo(string domainName, long processId)
        {
            var response = GetDomainTransferInfoWithHttpInfo(domainName, processId);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<TransferDomainResponse> GetDomainTransferInfoWithHttpInfo(string domainName, long processId) =>
            Checked("GetDomainTransferInfo", _client.Send<TransferDomainResponse>("GET", "/domains/{domainName}/transfer/{processId}", GetDomainTransferInfoRequest(domainName, processId)));

        /// <inheritdoc/>
        public async Task<TransferDomainResponse> GetDomainTransferInfoAsync(string domainName, long processId, CancellationToken cancellationToken = default)
        {
            var response = await GetDomainTransferInfoWithHttpInfoAsync(domainName, processId, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<TransferDomainResponse>> GetDomainTransferInfoWithHttpInfoAsync(string domainName, long processId, CancellationToken cancellationToken = default) =>
            Checked("GetDomainTransferInfo", await _client.SendAsync<TransferDomainResponse>("GET", "/domains/{domainName}/transfer/{processId}", GetDomainTransferInfoRequest(domainName, processId), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetDomainZone, which every variant of it sends.</summary>
        private RequestOptions GetDomainZoneRequest(string domainName)
        {
            if (domainName == null) throw new ArgumentNullException(nameof(domainName));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("domainName", ClientUtils.ParameterToString(domainName));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public DnsZone GetDomainZone(string domainName)
        {
            var response = GetDomainZoneWithHttpInfo(domainName);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<DnsZone> GetDomainZoneWithHttpInfo(string domainName) =>
            Checked("GetDomainZone", _client.Send<DnsZone>("GET", "/domains/{domainName}/zone", GetDomainZoneRequest(domainName)));

        /// <inheritdoc/>
        public async Task<DnsZone> GetDomainZoneAsync(string domainName, CancellationToken cancellationToken = default)
        {
            var response = await GetDomainZoneWithHttpInfoAsync(domainName, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<DnsZone>> GetDomainZoneWithHttpInfoAsync(string domainName, CancellationToken cancellationToken = default) =>
            Checked("GetDomainZone", await _client.SendAsync<DnsZone>("GET", "/domains/{domainName}/zone", GetDomainZoneRequest(domainName), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetLatestDomainTransferInfo, which every variant of it sends.</summary>
        private RequestOptions GetLatestDomainTransferInfoRequest(string domainName)
        {
            if (domainName == null) throw new ArgumentNullException(nameof(domainName));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("domainName", ClientUtils.ParameterToString(domainName));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public TransferDomainResponse GetLatestDomainTransferInfo(string domainName)
        {
            var response = GetLatestDomainTransferInfoWithHttpInfo(domainName);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<TransferDomainResponse> GetLatestDomainTransferInfoWithHttpInfo(string domainName) =>
            Checked("GetLatestDomainTransferInfo", _client.Send<TransferDomainResponse>("GET", "/domains/{domainName}/transfer", GetLatestDomainTransferInfoRequest(domainName)));

        /// <inheritdoc/>
        public async Task<TransferDomainResponse> GetLatestDomainTransferInfoAsync(string domainName, CancellationToken cancellationToken = default)
        {
            var response = await GetLatestDomainTransferInfoWithHttpInfoAsync(domainName, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<TransferDomainResponse>> GetLatestDomainTransferInfoWithHttpInfoAsync(string domainName, CancellationToken cancellationToken = default) =>
            Checked("GetLatestDomainTransferInfo", await _client.SendAsync<TransferDomainResponse>("GET", "/domains/{domainName}/transfer", GetLatestDomainTransferInfoRequest(domainName), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of InfoDomain, which every variant of it sends.</summary>
        private RequestOptions InfoDomainRequest(string domainName, string? authcode, RecursiveType? type)
        {
            if (domainName == null) throw new ArgumentNullException(nameof(domainName));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("domainName", ClientUtils.ParameterToString(domainName));
            if (authcode != null)
            options.QueryParameters.Add("authcode", ClientUtils.ParameterToString(authcode));
            if (type != null)
            options.QueryParameters.Add("type", ClientUtils.ParameterToString(type));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public DomainInfo InfoDomain(string domainName, string? authcode = default, RecursiveType? type = default)
        {
            var response = InfoDomainWithHttpInfo(domainName, authcode, type);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<DomainInfo> InfoDomainWithHttpInfo(string domainName, string? authcode = default, RecursiveType? type = default) =>
            Checked("InfoDomain", _client.Send<DomainInfo>("GET", "/domains/{domainName}/info", InfoDomainRequest(domainName, authcode, type)));

        /// <inheritdoc/>
        public async Task<DomainInfo> InfoDomainAsync(string domainName, string? authcode = default, RecursiveType? type = default, CancellationToken cancellationToken = default)
        {
            var response = await InfoDomainWithHttpInfoAsync(domainName, authcode, type, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<DomainInfo>> InfoDomainWithHttpInfoAsync(string domainName, string? authcode = default, RecursiveType? type = default, CancellationToken cancellationToken = default) =>
            Checked("InfoDomain", await _client.SendAsync<DomainInfo>("GET", "/domains/{domainName}/info", InfoDomainRequest(domainName, authcode, type), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of ListDomains, which every variant of it sends.</summary>
        private RequestOptions ListDomainsRequest(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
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
        public DomainsList ListDomains(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListDomainsWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<DomainsList> ListDomainsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListDomains", _client.Send<DomainsList>("GET", "/domains", ListDomainsRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<DomainsList> ListDomainsAsync(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListDomainsWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<DomainsList>> ListDomainsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListDomains", await _client.SendAsync<DomainsList>("GET", "/domains", ListDomainsRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseDomainsList ListDomainsSparse(IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListDomainsSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseDomainsList> ListDomainsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListDomainsSparse", _client.Send<SparseDomainsList>("GET", "/domains", ListDomainsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseDomainsList> ListDomainsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListDomainsSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseDomainsList>> ListDomainsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListDomainsSparse", await _client.SendAsync<SparseDomainsList>("GET", "/domains", ListDomainsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountDomains(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListDomains", ListDomains(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountDomainsAsync(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListDomains", (await ListDomainsAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<DomainsList> ListDomainsPages(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListDomains(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<DomainsList> ListDomainsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListDomainsAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<Domain> ListDomainsAll(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListDomainsPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<Domain> ListDomainsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListDomainsPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListDomains: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListDomainsExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order, string? q)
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
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/domains", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseDomain> ExportDomains(IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, string? q = default)
        {
            var request = ListDomainsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseDomain>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseDomain> ExportDomainsAsync(IEnumerable<Field<RealtimeRegister.Model.DomainFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListDomainsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseDomain>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportDomainsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.DomainFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListDomainsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportDomainsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.DomainFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.DomainFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.DomainFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListDomainsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>The request of PushTransferDomain, which every variant of it sends.</summary>
        private RequestOptions PushTransferDomainRequest(string domainName, PushTransferDomainCommand command)
        {
            if (domainName == null) throw new ArgumentNullException(nameof(domainName));
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("domainName", ClientUtils.ParameterToString(domainName));
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse<TransferDomainResponse> PushTransferDomain(string domainName, PushTransferDomainCommand command)
        {
            var response = PushTransferDomainWithHttpInfo(domainName, command);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public ApiResponse<TransferDomainResponse> PushTransferDomainWithHttpInfo(string domainName, PushTransferDomainCommand command) =>
            Checked("PushTransferDomain", _client.Send<TransferDomainResponse>("POST", "/domains/{domainName}/transfer/push", PushTransferDomainRequest(domainName, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse<TransferDomainResponse>> PushTransferDomainAsync(string domainName, PushTransferDomainCommand command, CancellationToken cancellationToken = default)
        {
            var response = await PushTransferDomainWithHttpInfoAsync(domainName, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<TransferDomainResponse>> PushTransferDomainWithHttpInfoAsync(string domainName, PushTransferDomainCommand command, CancellationToken cancellationToken = default) =>
            Checked("PushTransferDomain", await _client.SendAsync<TransferDomainResponse>("POST", "/domains/{domainName}/transfer/push", PushTransferDomainRequest(domainName, command), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of RenewDomain, which every variant of it sends.</summary>
        private RequestOptions RenewDomainRequest(string domainName, RenewDomainCommand command, bool quote = false)
        {
            if (domainName == null) throw new ArgumentNullException(nameof(domainName));
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("domainName", ClientUtils.ParameterToString(domainName));
            options.Data = command;
            // the api's own quote form: the same request, priced instead of carried out
            if (quote) options.QueryParameters.Add("quote", "true");
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse<DomainResponse> RenewDomain(string domainName, RenewDomainCommand command)
        {
            var response = RenewDomainWithHttpInfo(domainName, command);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public ApiResponse<DomainResponse> RenewDomainWithHttpInfo(string domainName, RenewDomainCommand command) =>
            Checked("RenewDomain", _client.Send<DomainResponse>("POST", "/domains/{domainName}/renew", RenewDomainRequest(domainName, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse<DomainResponse>> RenewDomainAsync(string domainName, RenewDomainCommand command, CancellationToken cancellationToken = default)
        {
            var response = await RenewDomainWithHttpInfoAsync(domainName, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<DomainResponse>> RenewDomainWithHttpInfoAsync(string domainName, RenewDomainCommand command, CancellationToken cancellationToken = default) =>
            Checked("RenewDomain", await _client.SendAsync<DomainResponse>("POST", "/domains/{domainName}/renew", RenewDomainRequest(domainName, command), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public QuoteResponse RenewDomainAsQuote(string domainName, RenewDomainCommand command) =>
            RenewDomainAsQuoteWithHttpInfo(domainName, command).Data;

        /// <inheritdoc/>
        public ApiResponse<QuoteResponse> RenewDomainAsQuoteWithHttpInfo(string domainName, RenewDomainCommand command) =>
            Checked("RenewDomainAsQuote", _client.Send<QuoteResponse>("POST", "/domains/{domainName}/renew", RenewDomainRequest(domainName, command, quote: true)));

        /// <inheritdoc/>
        public async Task<QuoteResponse> RenewDomainAsQuoteAsync(string domainName, RenewDomainCommand command, CancellationToken cancellationToken = default) =>
            (await RenewDomainAsQuoteWithHttpInfoAsync(domainName, command, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<QuoteResponse>> RenewDomainAsQuoteWithHttpInfoAsync(string domainName, RenewDomainCommand command, CancellationToken cancellationToken = default) =>
            Checked("RenewDomainAsQuote", await _client.SendAsync<QuoteResponse>("POST", "/domains/{domainName}/renew", RenewDomainRequest(domainName, command, quote: true), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of RestoreDomain, which every variant of it sends.</summary>
        private RequestOptions RestoreDomainRequest(string domainName, RestoreDomainCommand command, bool quote = false)
        {
            if (domainName == null) throw new ArgumentNullException(nameof(domainName));
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("domainName", ClientUtils.ParameterToString(domainName));
            options.Data = command;
            // the api's own quote form: the same request, priced instead of carried out
            if (quote) options.QueryParameters.Add("quote", "true");
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse<DomainResponse> RestoreDomain(string domainName, RestoreDomainCommand command)
        {
            var response = RestoreDomainWithHttpInfo(domainName, command);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public ApiResponse<DomainResponse> RestoreDomainWithHttpInfo(string domainName, RestoreDomainCommand command) =>
            Checked("RestoreDomain", _client.Send<DomainResponse>("POST", "/domains/{domainName}/restore", RestoreDomainRequest(domainName, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse<DomainResponse>> RestoreDomainAsync(string domainName, RestoreDomainCommand command, CancellationToken cancellationToken = default)
        {
            var response = await RestoreDomainWithHttpInfoAsync(domainName, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<DomainResponse>> RestoreDomainWithHttpInfoAsync(string domainName, RestoreDomainCommand command, CancellationToken cancellationToken = default) =>
            Checked("RestoreDomain", await _client.SendAsync<DomainResponse>("POST", "/domains/{domainName}/restore", RestoreDomainRequest(domainName, command), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public QuoteResponse RestoreDomainAsQuote(string domainName, RestoreDomainCommand command) =>
            RestoreDomainAsQuoteWithHttpInfo(domainName, command).Data;

        /// <inheritdoc/>
        public ApiResponse<QuoteResponse> RestoreDomainAsQuoteWithHttpInfo(string domainName, RestoreDomainCommand command) =>
            Checked("RestoreDomainAsQuote", _client.Send<QuoteResponse>("POST", "/domains/{domainName}/restore", RestoreDomainRequest(domainName, command, quote: true)));

        /// <inheritdoc/>
        public async Task<QuoteResponse> RestoreDomainAsQuoteAsync(string domainName, RestoreDomainCommand command, CancellationToken cancellationToken = default) =>
            (await RestoreDomainAsQuoteWithHttpInfoAsync(domainName, command, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<QuoteResponse>> RestoreDomainAsQuoteWithHttpInfoAsync(string domainName, RestoreDomainCommand command, CancellationToken cancellationToken = default) =>
            Checked("RestoreDomainAsQuote", await _client.SendAsync<QuoteResponse>("POST", "/domains/{domainName}/restore", RestoreDomainRequest(domainName, command, quote: true), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of TransferDomain, which every variant of it sends.</summary>
        private RequestOptions TransferDomainRequest(string domainName, IncomingTransferDomainCommand command, bool quote = false)
        {
            if (domainName == null) throw new ArgumentNullException(nameof(domainName));
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("domainName", ClientUtils.ParameterToString(domainName));
            // the command carries the customer: the client's when the caller left it unset,
            // never over one they set
            if (command != null && command.Customer == null) { command = CopyCommand(command); command.Customer = RequireCustomer(); }
            options.Data = command;
            // the api's own quote form: the same request, priced instead of carried out
            if (quote) options.QueryParameters.Add("quote", "true");
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse<TransferDomainResponse> TransferDomain(string domainName, IncomingTransferDomainCommand command)
        {
            var response = TransferDomainWithHttpInfo(domainName, command);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public ApiResponse<TransferDomainResponse> TransferDomainWithHttpInfo(string domainName, IncomingTransferDomainCommand command) =>
            Checked("TransferDomain", _client.Send<TransferDomainResponse>("POST", "/domains/{domainName}/transfer", TransferDomainRequest(domainName, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse<TransferDomainResponse>> TransferDomainAsync(string domainName, IncomingTransferDomainCommand command, CancellationToken cancellationToken = default)
        {
            var response = await TransferDomainWithHttpInfoAsync(domainName, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<TransferDomainResponse>> TransferDomainWithHttpInfoAsync(string domainName, IncomingTransferDomainCommand command, CancellationToken cancellationToken = default) =>
            Checked("TransferDomain", await _client.SendAsync<TransferDomainResponse>("POST", "/domains/{domainName}/transfer", TransferDomainRequest(domainName, command), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public QuoteResponse TransferDomainAsQuote(string domainName, IncomingTransferDomainCommand command) =>
            TransferDomainAsQuoteWithHttpInfo(domainName, command).Data;

        /// <inheritdoc/>
        public ApiResponse<QuoteResponse> TransferDomainAsQuoteWithHttpInfo(string domainName, IncomingTransferDomainCommand command) =>
            Checked("TransferDomainAsQuote", _client.Send<QuoteResponse>("POST", "/domains/{domainName}/transfer", TransferDomainRequest(domainName, command, quote: true)));

        /// <inheritdoc/>
        public async Task<QuoteResponse> TransferDomainAsQuoteAsync(string domainName, IncomingTransferDomainCommand command, CancellationToken cancellationToken = default) =>
            (await TransferDomainAsQuoteWithHttpInfoAsync(domainName, command, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<QuoteResponse>> TransferDomainAsQuoteWithHttpInfoAsync(string domainName, IncomingTransferDomainCommand command, CancellationToken cancellationToken = default) =>
            Checked("TransferDomainAsQuote", await _client.SendAsync<QuoteResponse>("POST", "/domains/{domainName}/transfer", TransferDomainRequest(domainName, command, quote: true), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of UpdateDomain, which every variant of it sends.</summary>
        private RequestOptions UpdateDomainRequest(string domainName, UpdateDomainCommand command, bool quote = false)
        {
            if (domainName == null) throw new ArgumentNullException(nameof(domainName));
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("domainName", ClientUtils.ParameterToString(domainName));
            options.Data = command;
            // the api's own quote form: the same request, priced instead of carried out
            if (quote) options.QueryParameters.Add("quote", "true");
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse<DomainResponse> UpdateDomain(string domainName, UpdateDomainCommand command)
        {
            var response = UpdateDomainWithHttpInfo(domainName, command);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public ApiResponse<DomainResponse> UpdateDomainWithHttpInfo(string domainName, UpdateDomainCommand command) =>
            Checked("UpdateDomain", _client.Send<DomainResponse>("POST", "/domains/{domainName}/update", UpdateDomainRequest(domainName, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse<DomainResponse>> UpdateDomainAsync(string domainName, UpdateDomainCommand command, CancellationToken cancellationToken = default)
        {
            var response = await UpdateDomainWithHttpInfoAsync(domainName, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<DomainResponse>> UpdateDomainWithHttpInfoAsync(string domainName, UpdateDomainCommand command, CancellationToken cancellationToken = default) =>
            Checked("UpdateDomain", await _client.SendAsync<DomainResponse>("POST", "/domains/{domainName}/update", UpdateDomainRequest(domainName, command), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public QuoteResponse UpdateDomainAsQuote(string domainName, UpdateDomainCommand command) =>
            UpdateDomainAsQuoteWithHttpInfo(domainName, command).Data;

        /// <inheritdoc/>
        public ApiResponse<QuoteResponse> UpdateDomainAsQuoteWithHttpInfo(string domainName, UpdateDomainCommand command) =>
            Checked("UpdateDomainAsQuote", _client.Send<QuoteResponse>("POST", "/domains/{domainName}/update", UpdateDomainRequest(domainName, command, quote: true)));

        /// <inheritdoc/>
        public async Task<QuoteResponse> UpdateDomainAsQuoteAsync(string domainName, UpdateDomainCommand command, CancellationToken cancellationToken = default) =>
            (await UpdateDomainAsQuoteWithHttpInfoAsync(domainName, command, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<QuoteResponse>> UpdateDomainAsQuoteWithHttpInfoAsync(string domainName, UpdateDomainCommand command, CancellationToken cancellationToken = default) =>
            Checked("UpdateDomainAsQuote", await _client.SendAsync<QuoteResponse>("POST", "/domains/{domainName}/update", UpdateDomainRequest(domainName, command, quote: true), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of UpdateDomainZone, which every variant of it sends.</summary>
        private RequestOptions UpdateDomainZoneRequest(string domainName, UpdateZoneCommand command)
        {
            if (domainName == null) throw new ArgumentNullException(nameof(domainName));
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("domainName", ClientUtils.ParameterToString(domainName));
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse UpdateDomainZone(string domainName, UpdateZoneCommand command)
        {
            var response = UpdateDomainZoneWithHttpInfo(domainName, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> UpdateDomainZoneWithHttpInfo(string domainName, UpdateZoneCommand command) =>
            Checked("UpdateDomainZone", _client.Send<object>("POST", "/domains/{domainName}/zone/update", UpdateDomainZoneRequest(domainName, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> UpdateDomainZoneAsync(string domainName, UpdateZoneCommand command, CancellationToken cancellationToken = default)
        {
            var response = await UpdateDomainZoneWithHttpInfoAsync(domainName, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> UpdateDomainZoneWithHttpInfoAsync(string domainName, UpdateZoneCommand command, CancellationToken cancellationToken = default) =>
            Checked("UpdateDomainZone", await _client.SendAsync<object>("POST", "/domains/{domainName}/zone/update", UpdateDomainZoneRequest(domainName, command), cancellationToken).ConfigureAwait(false));
    }
}
