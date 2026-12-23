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
    /// The Sitelock operations: <c>client.Sitelock</c>.
    /// </summary>
    public interface ISitelockApi
    {
        /// <summary>
        /// Create Account
        /// </summary>
        /// <remarks>
        /// Used to create a new SiteLock account with a site
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/createSiteLockAccount/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse CreateSiteLockAccount(string username, CreateSiteLockAccountCommand command);

        /// <summary>
        /// Create Account
        /// </summary>
        /// <remarks>
        /// Used to create a new SiteLock account with a site
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/createSiteLockAccount/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> CreateSiteLockAccountWithHttpInfo(string username, CreateSiteLockAccountCommand command);

        /// <summary>
        /// Create Account
        /// </summary>
        /// <remarks>
        /// Used to create a new SiteLock account with a site
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/createSiteLockAccount/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> CreateSiteLockAccountAsync(string username, CreateSiteLockAccountCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Account
        /// </summary>
        /// <remarks>
        /// Used to create a new SiteLock account with a site
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/createSiteLockAccount/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> CreateSiteLockAccountWithHttpInfoAsync(string username, CreateSiteLockAccountCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// What CreateSiteLockAccount would cost, without carrying it out: the same request, which the
        /// api prices instead of executing.
        /// </summary>
        /// <param name="username">The username of the account</param>
        /// <param name="command"></param>
        QuoteResponse CreateSiteLockAccountAsQuote(string username, CreateSiteLockAccountCommand command);

        /// <summary>CreateSiteLockAccountAsQuote, with the response's status and headers.</summary>
        /// <param name="username">The username of the account</param>
        /// <param name="command"></param>
        ApiResponse<QuoteResponse> CreateSiteLockAccountAsQuoteWithHttpInfo(string username, CreateSiteLockAccountCommand command);

        /// <summary>CreateSiteLockAccountAsQuote, asynchronously.</summary>
        /// <param name="username">The username of the account</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<QuoteResponse> CreateSiteLockAccountAsQuoteAsync(string username, CreateSiteLockAccountCommand command, CancellationToken cancellationToken = default);

        /// <summary>CreateSiteLockAccountAsQuoteWithHttpInfo, asynchronously.</summary>
        /// <param name="username">The username of the account</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<QuoteResponse>> CreateSiteLockAccountAsQuoteWithHttpInfoAsync(string username, CreateSiteLockAccountCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Site
        /// </summary>
        /// <remarks>
        /// Used to create a new SiteLock site
        /// </remarks>
        /// <param name="domainName">The domain name of the site</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/createSiteLockSite/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse CreateSiteLockSite(string domainName, CreateSiteLockSiteCommand command);

        /// <summary>
        /// Create Site
        /// </summary>
        /// <remarks>
        /// Used to create a new SiteLock site
        /// </remarks>
        /// <param name="domainName">The domain name of the site</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/createSiteLockSite/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> CreateSiteLockSiteWithHttpInfo(string domainName, CreateSiteLockSiteCommand command);

        /// <summary>
        /// Create Site
        /// </summary>
        /// <remarks>
        /// Used to create a new SiteLock site
        /// </remarks>
        /// <param name="domainName">The domain name of the site</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/createSiteLockSite/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> CreateSiteLockSiteAsync(string domainName, CreateSiteLockSiteCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Site
        /// </summary>
        /// <remarks>
        /// Used to create a new SiteLock site
        /// </remarks>
        /// <param name="domainName">The domain name of the site</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/createSiteLockSite/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> CreateSiteLockSiteWithHttpInfoAsync(string domainName, CreateSiteLockSiteCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// What CreateSiteLockSite would cost, without carrying it out: the same request, which the
        /// api prices instead of executing.
        /// </summary>
        /// <param name="domainName">The domain name of the site</param>
        /// <param name="command"></param>
        QuoteResponse CreateSiteLockSiteAsQuote(string domainName, CreateSiteLockSiteCommand command);

        /// <summary>CreateSiteLockSiteAsQuote, with the response's status and headers.</summary>
        /// <param name="domainName">The domain name of the site</param>
        /// <param name="command"></param>
        ApiResponse<QuoteResponse> CreateSiteLockSiteAsQuoteWithHttpInfo(string domainName, CreateSiteLockSiteCommand command);

        /// <summary>CreateSiteLockSiteAsQuote, asynchronously.</summary>
        /// <param name="domainName">The domain name of the site</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<QuoteResponse> CreateSiteLockSiteAsQuoteAsync(string domainName, CreateSiteLockSiteCommand command, CancellationToken cancellationToken = default);

        /// <summary>CreateSiteLockSiteAsQuoteWithHttpInfo, asynchronously.</summary>
        /// <param name="domainName">The domain name of the site</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<QuoteResponse>> CreateSiteLockSiteAsQuoteWithHttpInfoAsync(string domainName, CreateSiteLockSiteCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create SiteLock SSO
        /// </summary>
        /// <remarks>
        /// Used to create a single sign-on SiteLock url to login with.
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <param name="site">The site to open after signing on</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/createSiteLockSso/">API reference</seealso>
        /// <returns>The answer.</returns>
        SiteLockSsoResponse CreateSiteLockSso(string username, string? site = default);

        /// <summary>
        /// Create SiteLock SSO
        /// </summary>
        /// <remarks>
        /// Used to create a single sign-on SiteLock url to login with.
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <param name="site">The site to open after signing on</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/createSiteLockSso/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<SiteLockSsoResponse> CreateSiteLockSsoWithHttpInfo(string username, string? site = default);

        /// <summary>
        /// Create SiteLock SSO
        /// </summary>
        /// <remarks>
        /// Used to create a single sign-on SiteLock url to login with.
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <param name="site">The site to open after signing on</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/createSiteLockSso/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<SiteLockSsoResponse> CreateSiteLockSsoAsync(string username, string? site = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create SiteLock SSO
        /// </summary>
        /// <remarks>
        /// Used to create a single sign-on SiteLock url to login with.
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <param name="site">The site to open after signing on</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/createSiteLockSso/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<SiteLockSsoResponse>> CreateSiteLockSsoWithHttpInfoAsync(string username, string? site = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete SiteLock account
        /// </summary>
        /// <remarks>
        /// Used to delete a SiteLock account, all sites must be removed before a account can be deleted.
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/deleteSiteLockAccount/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse DeleteSiteLockAccount(string username);

        /// <summary>
        /// Delete SiteLock account
        /// </summary>
        /// <remarks>
        /// Used to delete a SiteLock account, all sites must be removed before a account can be deleted.
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/deleteSiteLockAccount/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> DeleteSiteLockAccountWithHttpInfo(string username);

        /// <summary>
        /// Delete SiteLock account
        /// </summary>
        /// <remarks>
        /// Used to delete a SiteLock account, all sites must be removed before a account can be deleted.
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/deleteSiteLockAccount/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> DeleteSiteLockAccountAsync(string username, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete SiteLock account
        /// </summary>
        /// <remarks>
        /// Used to delete a SiteLock account, all sites must be removed before a account can be deleted.
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/deleteSiteLockAccount/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> DeleteSiteLockAccountWithHttpInfoAsync(string username, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete SiteLock site
        /// </summary>
        /// <remarks>
        /// Used to delete a SiteLock site and all its addOns
        /// </remarks>
        /// <param name="domainName">The domain name of the site</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/deleteSiteLockSite/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse DeleteSiteLockSite(string domainName);

        /// <summary>
        /// Delete SiteLock site
        /// </summary>
        /// <remarks>
        /// Used to delete a SiteLock site and all its addOns
        /// </remarks>
        /// <param name="domainName">The domain name of the site</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/deleteSiteLockSite/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> DeleteSiteLockSiteWithHttpInfo(string domainName);

        /// <summary>
        /// Delete SiteLock site
        /// </summary>
        /// <remarks>
        /// Used to delete a SiteLock site and all its addOns
        /// </remarks>
        /// <param name="domainName">The domain name of the site</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/deleteSiteLockSite/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> DeleteSiteLockSiteAsync(string domainName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete SiteLock site
        /// </summary>
        /// <remarks>
        /// Used to delete a SiteLock site and all its addOns
        /// </remarks>
        /// <param name="domainName">The domain name of the site</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/deleteSiteLockSite/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> DeleteSiteLockSiteWithHttpInfoAsync(string domainName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get SiteLock account
        /// </summary>
        /// <remarks>
        /// Used to get a SiteLock account
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/getSiteLockAccount/">API reference</seealso>
        /// <returns>The answer.</returns>
        SiteLockAccount GetSiteLockAccount(string username);

        /// <summary>
        /// Get SiteLock account
        /// </summary>
        /// <remarks>
        /// Used to get a SiteLock account
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/getSiteLockAccount/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<SiteLockAccount> GetSiteLockAccountWithHttpInfo(string username);

        /// <summary>
        /// Get SiteLock account
        /// </summary>
        /// <remarks>
        /// Used to get a SiteLock account
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/getSiteLockAccount/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<SiteLockAccount> GetSiteLockAccountAsync(string username, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get SiteLock account
        /// </summary>
        /// <remarks>
        /// Used to get a SiteLock account
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/getSiteLockAccount/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<SiteLockAccount>> GetSiteLockAccountWithHttpInfoAsync(string username, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetSiteLockAccount with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseSiteLockAccount"/>,
        /// whose properties are all optional, where GetSiteLockAccount answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.SiteLockAccountFields"/>; at least one.</param>
        /// <param name="username">The username of the account</param>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/getSiteLockAccount/">API reference</seealso>
        SparseSiteLockAccount GetSiteLockAccountSparse(string username, IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields);

        /// <summary>GetSiteLockAccountSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="username">The username of the account</param>
        ApiResponse<SparseSiteLockAccount> GetSiteLockAccountSparseWithHttpInfo(string username, IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields);

        /// <summary>GetSiteLockAccountSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="username">The username of the account</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseSiteLockAccount> GetSiteLockAccountSparseAsync(string username, IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetSiteLockAccountSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="username">The username of the account</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseSiteLockAccount>> GetSiteLockAccountSparseWithHttpInfoAsync(string username, IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get SiteLock site
        /// </summary>
        /// <remarks>
        /// Used to get a SiteLock site
        /// </remarks>
        /// <param name="domainName">The domain name of the site</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/getSiteLockSite/">API reference</seealso>
        /// <returns>The answer.</returns>
        SiteLockSite GetSiteLockSite(string domainName);

        /// <summary>
        /// Get SiteLock site
        /// </summary>
        /// <remarks>
        /// Used to get a SiteLock site
        /// </remarks>
        /// <param name="domainName">The domain name of the site</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/getSiteLockSite/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<SiteLockSite> GetSiteLockSiteWithHttpInfo(string domainName);

        /// <summary>
        /// Get SiteLock site
        /// </summary>
        /// <remarks>
        /// Used to get a SiteLock site
        /// </remarks>
        /// <param name="domainName">The domain name of the site</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/getSiteLockSite/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<SiteLockSite> GetSiteLockSiteAsync(string domainName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get SiteLock site
        /// </summary>
        /// <remarks>
        /// Used to get a SiteLock site
        /// </remarks>
        /// <param name="domainName">The domain name of the site</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/getSiteLockSite/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<SiteLockSite>> GetSiteLockSiteWithHttpInfoAsync(string domainName, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetSiteLockSite with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseSiteLockSite"/>,
        /// whose properties are all optional, where GetSiteLockSite answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.SiteLockSiteFields"/>; at least one.</param>
        /// <param name="domainName">The domain name of the site</param>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/getSiteLockSite/">API reference</seealso>
        SparseSiteLockSite GetSiteLockSiteSparse(string domainName, IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields);

        /// <summary>GetSiteLockSiteSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="domainName">The domain name of the site</param>
        ApiResponse<SparseSiteLockSite> GetSiteLockSiteSparseWithHttpInfo(string domainName, IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields);

        /// <summary>GetSiteLockSiteSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="domainName">The domain name of the site</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseSiteLockSite> GetSiteLockSiteSparseAsync(string domainName, IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetSiteLockSiteSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="domainName">The domain name of the site</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseSiteLockSite>> GetSiteLockSiteSparseWithHttpInfoAsync(string domainName, IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// List SiteLock accounts
        /// </summary>
        /// <remarks>
        /// <para>Used to list SiteLock accounts.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>brand</term><description>String, ✓</description></item><item><term>username</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>site</term><description>List &lt;String&gt;</description></item><item><term>plan</term><description>String</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SiteLockAccountFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SiteLockAccountOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/listSiteLockAccounts/">API reference</seealso>
        /// <returns>The answer.</returns>
        SiteLockAccountsList ListSiteLockAccounts(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List SiteLock accounts
        /// </summary>
        /// <remarks>
        /// <para>Used to list SiteLock accounts.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>brand</term><description>String, ✓</description></item><item><term>username</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>site</term><description>List &lt;String&gt;</description></item><item><term>plan</term><description>String</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SiteLockAccountFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SiteLockAccountOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/listSiteLockAccounts/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<SiteLockAccountsList> ListSiteLockAccountsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List SiteLock accounts
        /// </summary>
        /// <remarks>
        /// <para>Used to list SiteLock accounts.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>brand</term><description>String, ✓</description></item><item><term>username</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>site</term><description>List &lt;String&gt;</description></item><item><term>plan</term><description>String</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SiteLockAccountFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SiteLockAccountOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/listSiteLockAccounts/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<SiteLockAccountsList> ListSiteLockAccountsAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List SiteLock accounts
        /// </summary>
        /// <remarks>
        /// <para>Used to list SiteLock accounts.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>brand</term><description>String, ✓</description></item><item><term>username</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>site</term><description>List &lt;String&gt;</description></item><item><term>plan</term><description>String</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SiteLockAccountFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SiteLockAccountOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/listSiteLockAccounts/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<SiteLockAccountsList>> ListSiteLockAccountsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListSiteLockAccounts with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseSiteLockAccountsList"/>,
        /// whose properties are all optional, where ListSiteLockAccounts answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.SiteLockAccountFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SiteLockAccountFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SiteLockAccountOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/listSiteLockAccounts/">API reference</seealso>
        SparseSiteLockAccountsList ListSiteLockAccountsSparse(IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListSiteLockAccountsSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SiteLockAccountFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SiteLockAccountOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseSiteLockAccountsList> ListSiteLockAccountsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListSiteLockAccountsSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SiteLockAccountFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SiteLockAccountOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseSiteLockAccountsList> ListSiteLockAccountsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListSiteLockAccountsSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SiteLockAccountFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SiteLockAccountOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseSiteLockAccountsList>> ListSiteLockAccountsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListSiteLockAccounts matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountSiteLockAccounts(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, string? q = default);

        /// <summary>CountSiteLockAccounts, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountSiteLockAccountsAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListSiteLockAccounts, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportSiteLockAccounts, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SiteLockAccountsList> ListSiteLockAccountsPages(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListSiteLockAccountsPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<SiteLockAccountsList> ListSiteLockAccountsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListSiteLockAccounts, read a page at a time as they are needed: the
        /// entities of ListSiteLockAccountsPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SiteLockAccount> ListSiteLockAccountsAll(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListSiteLockAccountsAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<SiteLockAccount> ListSiteLockAccountsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListSiteLockAccounts matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseSiteLockAccount"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseSiteLockAccount> ExportSiteLockAccounts(IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, string? q = default);

        /// <summary>ExportSiteLockAccounts, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseSiteLockAccount> ExportSiteLockAccountsAsync(IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportSiteLockAccounts written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportSiteLockAccounts does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportSiteLockAccountsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, string? q = default);

        /// <summary>ExportSiteLockAccountsTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportSiteLockAccountsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List SiteLock sites
        /// </summary>
        /// <remarks>
        /// <para>Used to list SiteLock sites.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>domainName</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>renewalDate</term><description>Timestamp, ✓</description></item><item><term>account</term><description>String, ✓</description></item><item><term>plan</term><description>String, ✓</description></item><item><term>addOnId</term><description>List &lt;Integer&gt;</description></item><item><term>addOnRenewalDate</term><description>List &lt;Timestamp&gt;</description></item><item><term>addOnProduct</term><description>String</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SiteLockSiteFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SiteLockSiteOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/listSiteLockSites/">API reference</seealso>
        /// <returns>The answer.</returns>
        SiteLockSitesList ListSiteLockSites(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List SiteLock sites
        /// </summary>
        /// <remarks>
        /// <para>Used to list SiteLock sites.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>domainName</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>renewalDate</term><description>Timestamp, ✓</description></item><item><term>account</term><description>String, ✓</description></item><item><term>plan</term><description>String, ✓</description></item><item><term>addOnId</term><description>List &lt;Integer&gt;</description></item><item><term>addOnRenewalDate</term><description>List &lt;Timestamp&gt;</description></item><item><term>addOnProduct</term><description>String</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SiteLockSiteFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SiteLockSiteOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/listSiteLockSites/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<SiteLockSitesList> ListSiteLockSitesWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List SiteLock sites
        /// </summary>
        /// <remarks>
        /// <para>Used to list SiteLock sites.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>domainName</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>renewalDate</term><description>Timestamp, ✓</description></item><item><term>account</term><description>String, ✓</description></item><item><term>plan</term><description>String, ✓</description></item><item><term>addOnId</term><description>List &lt;Integer&gt;</description></item><item><term>addOnRenewalDate</term><description>List &lt;Timestamp&gt;</description></item><item><term>addOnProduct</term><description>String</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SiteLockSiteFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SiteLockSiteOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/listSiteLockSites/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<SiteLockSitesList> ListSiteLockSitesAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List SiteLock sites
        /// </summary>
        /// <remarks>
        /// <para>Used to list SiteLock sites.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>domainName</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>renewalDate</term><description>Timestamp, ✓</description></item><item><term>account</term><description>String, ✓</description></item><item><term>plan</term><description>String, ✓</description></item><item><term>addOnId</term><description>List &lt;Integer&gt;</description></item><item><term>addOnRenewalDate</term><description>List &lt;Timestamp&gt;</description></item><item><term>addOnProduct</term><description>String</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SiteLockSiteFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SiteLockSiteOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/listSiteLockSites/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<SiteLockSitesList>> ListSiteLockSitesWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListSiteLockSites with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseSiteLockSitesList"/>,
        /// whose properties are all optional, where ListSiteLockSites answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.SiteLockSiteFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SiteLockSiteFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SiteLockSiteOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/listSiteLockSites/">API reference</seealso>
        SparseSiteLockSitesList ListSiteLockSitesSparse(IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListSiteLockSitesSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SiteLockSiteFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SiteLockSiteOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseSiteLockSitesList> ListSiteLockSitesSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListSiteLockSitesSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SiteLockSiteFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SiteLockSiteOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseSiteLockSitesList> ListSiteLockSitesSparseAsync(IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListSiteLockSitesSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SiteLockSiteFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SiteLockSiteOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseSiteLockSitesList>> ListSiteLockSitesSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListSiteLockSites matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountSiteLockSites(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, string? q = default);

        /// <summary>CountSiteLockSites, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountSiteLockSitesAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListSiteLockSites, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportSiteLockSites, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SiteLockSitesList> ListSiteLockSitesPages(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListSiteLockSitesPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<SiteLockSitesList> ListSiteLockSitesPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListSiteLockSites, read a page at a time as they are needed: the
        /// entities of ListSiteLockSitesPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SiteLockSite> ListSiteLockSitesAll(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListSiteLockSitesAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<SiteLockSite> ListSiteLockSitesAllAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListSiteLockSites matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseSiteLockSite"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseSiteLockSite> ExportSiteLockSites(IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, string? q = default);

        /// <summary>ExportSiteLockSites, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseSiteLockSite> ExportSiteLockSitesAsync(IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportSiteLockSites written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportSiteLockSites does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportSiteLockSitesTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, string? q = default);

        /// <summary>ExportSiteLockSitesTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportSiteLockSitesToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Account password reset
        /// </summary>
        /// <remarks>
        /// Used to reset the password of a sitelock account.
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/resetSiteLockAccountPassword/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse ResetSiteLockAccountPassword(string username, ResetSiteLockAccountPasswordCommand command);

        /// <summary>
        /// Account password reset
        /// </summary>
        /// <remarks>
        /// Used to reset the password of a sitelock account.
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/resetSiteLockAccountPassword/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> ResetSiteLockAccountPasswordWithHttpInfo(string username, ResetSiteLockAccountPasswordCommand command);

        /// <summary>
        /// Account password reset
        /// </summary>
        /// <remarks>
        /// Used to reset the password of a sitelock account.
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/resetSiteLockAccountPassword/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> ResetSiteLockAccountPasswordAsync(string username, ResetSiteLockAccountPasswordCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Account password reset
        /// </summary>
        /// <remarks>
        /// Used to reset the password of a sitelock account.
        /// </remarks>
        /// <param name="username">The username of the account</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/resetSiteLockAccountPassword/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> ResetSiteLockAccountPasswordWithHttpInfoAsync(string username, ResetSiteLockAccountPasswordCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Site
        /// </summary>
        /// <remarks>
        /// Used to update a SiteLock site
        /// </remarks>
        /// <param name="domainName">The domain name of the site</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/updateSiteLockSite/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse UpdateSiteLockSite(string domainName, UpdateSiteLockSiteCommand command);

        /// <summary>
        /// Update Site
        /// </summary>
        /// <remarks>
        /// Used to update a SiteLock site
        /// </remarks>
        /// <param name="domainName">The domain name of the site</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/updateSiteLockSite/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> UpdateSiteLockSiteWithHttpInfo(string domainName, UpdateSiteLockSiteCommand command);

        /// <summary>
        /// Update Site
        /// </summary>
        /// <remarks>
        /// Used to update a SiteLock site
        /// </remarks>
        /// <param name="domainName">The domain name of the site</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/updateSiteLockSite/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> UpdateSiteLockSiteAsync(string domainName, UpdateSiteLockSiteCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Site
        /// </summary>
        /// <remarks>
        /// Used to update a SiteLock site
        /// </remarks>
        /// <param name="domainName">The domain name of the site</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/sitelock/updateSiteLockSite/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> UpdateSiteLockSiteWithHttpInfoAsync(string domainName, UpdateSiteLockSiteCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// What UpdateSiteLockSite would cost, without carrying it out: the same request, which the
        /// api prices instead of executing.
        /// </summary>
        /// <param name="domainName">The domain name of the site</param>
        /// <param name="command"></param>
        QuoteResponse UpdateSiteLockSiteAsQuote(string domainName, UpdateSiteLockSiteCommand command);

        /// <summary>UpdateSiteLockSiteAsQuote, with the response's status and headers.</summary>
        /// <param name="domainName">The domain name of the site</param>
        /// <param name="command"></param>
        ApiResponse<QuoteResponse> UpdateSiteLockSiteAsQuoteWithHttpInfo(string domainName, UpdateSiteLockSiteCommand command);

        /// <summary>UpdateSiteLockSiteAsQuote, asynchronously.</summary>
        /// <param name="domainName">The domain name of the site</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<QuoteResponse> UpdateSiteLockSiteAsQuoteAsync(string domainName, UpdateSiteLockSiteCommand command, CancellationToken cancellationToken = default);

        /// <summary>UpdateSiteLockSiteAsQuoteWithHttpInfo, asynchronously.</summary>
        /// <param name="domainName">The domain name of the site</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<QuoteResponse>> UpdateSiteLockSiteAsQuoteWithHttpInfoAsync(string domainName, UpdateSiteLockSiteCommand command, CancellationToken cancellationToken = default);

    }

    internal sealed class SitelockApi : ISitelockApi
    {
        private readonly ApiClient _client;
        private readonly string? _customer;
        private readonly ICacheProvider _cache;

        internal SitelockApi(ApiClient client, string? customer, ICacheProvider cache)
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

        /// <summary>The request of CreateSiteLockAccount, which every variant of it sends.</summary>
        private RequestOptions CreateSiteLockAccountRequest(string username, CreateSiteLockAccountCommand command, bool quote = false)
        {
            if (username == null) throw new ArgumentNullException(nameof(username));
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("username", ClientUtils.ParameterToString(username));
            options.Data = command;
            // the api's own quote form: the same request, priced instead of carried out
            if (quote) options.QueryParameters.Add("quote", "true");
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse CreateSiteLockAccount(string username, CreateSiteLockAccountCommand command)
        {
            var response = CreateSiteLockAccountWithHttpInfo(username, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> CreateSiteLockAccountWithHttpInfo(string username, CreateSiteLockAccountCommand command) =>
            Checked("CreateSiteLockAccount", _client.Send<object>("POST", "/sitelock/accounts/{username}", CreateSiteLockAccountRequest(username, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> CreateSiteLockAccountAsync(string username, CreateSiteLockAccountCommand command, CancellationToken cancellationToken = default)
        {
            var response = await CreateSiteLockAccountWithHttpInfoAsync(username, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> CreateSiteLockAccountWithHttpInfoAsync(string username, CreateSiteLockAccountCommand command, CancellationToken cancellationToken = default) =>
            Checked("CreateSiteLockAccount", await _client.SendAsync<object>("POST", "/sitelock/accounts/{username}", CreateSiteLockAccountRequest(username, command), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public QuoteResponse CreateSiteLockAccountAsQuote(string username, CreateSiteLockAccountCommand command) =>
            CreateSiteLockAccountAsQuoteWithHttpInfo(username, command).Data;

        /// <inheritdoc/>
        public ApiResponse<QuoteResponse> CreateSiteLockAccountAsQuoteWithHttpInfo(string username, CreateSiteLockAccountCommand command) =>
            Checked("CreateSiteLockAccountAsQuote", _client.Send<QuoteResponse>("POST", "/sitelock/accounts/{username}", CreateSiteLockAccountRequest(username, command, quote: true)));

        /// <inheritdoc/>
        public async Task<QuoteResponse> CreateSiteLockAccountAsQuoteAsync(string username, CreateSiteLockAccountCommand command, CancellationToken cancellationToken = default) =>
            (await CreateSiteLockAccountAsQuoteWithHttpInfoAsync(username, command, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<QuoteResponse>> CreateSiteLockAccountAsQuoteWithHttpInfoAsync(string username, CreateSiteLockAccountCommand command, CancellationToken cancellationToken = default) =>
            Checked("CreateSiteLockAccountAsQuote", await _client.SendAsync<QuoteResponse>("POST", "/sitelock/accounts/{username}", CreateSiteLockAccountRequest(username, command, quote: true), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of CreateSiteLockSite, which every variant of it sends.</summary>
        private RequestOptions CreateSiteLockSiteRequest(string domainName, CreateSiteLockSiteCommand command, bool quote = false)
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
        public ProcessResponse CreateSiteLockSite(string domainName, CreateSiteLockSiteCommand command)
        {
            var response = CreateSiteLockSiteWithHttpInfo(domainName, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> CreateSiteLockSiteWithHttpInfo(string domainName, CreateSiteLockSiteCommand command) =>
            Checked("CreateSiteLockSite", _client.Send<object>("POST", "/sitelock/sites/{domainName}", CreateSiteLockSiteRequest(domainName, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> CreateSiteLockSiteAsync(string domainName, CreateSiteLockSiteCommand command, CancellationToken cancellationToken = default)
        {
            var response = await CreateSiteLockSiteWithHttpInfoAsync(domainName, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> CreateSiteLockSiteWithHttpInfoAsync(string domainName, CreateSiteLockSiteCommand command, CancellationToken cancellationToken = default) =>
            Checked("CreateSiteLockSite", await _client.SendAsync<object>("POST", "/sitelock/sites/{domainName}", CreateSiteLockSiteRequest(domainName, command), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public QuoteResponse CreateSiteLockSiteAsQuote(string domainName, CreateSiteLockSiteCommand command) =>
            CreateSiteLockSiteAsQuoteWithHttpInfo(domainName, command).Data;

        /// <inheritdoc/>
        public ApiResponse<QuoteResponse> CreateSiteLockSiteAsQuoteWithHttpInfo(string domainName, CreateSiteLockSiteCommand command) =>
            Checked("CreateSiteLockSiteAsQuote", _client.Send<QuoteResponse>("POST", "/sitelock/sites/{domainName}", CreateSiteLockSiteRequest(domainName, command, quote: true)));

        /// <inheritdoc/>
        public async Task<QuoteResponse> CreateSiteLockSiteAsQuoteAsync(string domainName, CreateSiteLockSiteCommand command, CancellationToken cancellationToken = default) =>
            (await CreateSiteLockSiteAsQuoteWithHttpInfoAsync(domainName, command, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<QuoteResponse>> CreateSiteLockSiteAsQuoteWithHttpInfoAsync(string domainName, CreateSiteLockSiteCommand command, CancellationToken cancellationToken = default) =>
            Checked("CreateSiteLockSiteAsQuote", await _client.SendAsync<QuoteResponse>("POST", "/sitelock/sites/{domainName}", CreateSiteLockSiteRequest(domainName, command, quote: true), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of CreateSiteLockSso, which every variant of it sends.</summary>
        private RequestOptions CreateSiteLockSsoRequest(string username, string? site)
        {
            if (username == null) throw new ArgumentNullException(nameof(username));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("username", ClientUtils.ParameterToString(username));
            if (site != null)
            options.QueryParameters.Add("site", ClientUtils.ParameterToString(site));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public SiteLockSsoResponse CreateSiteLockSso(string username, string? site = default)
        {
            var response = CreateSiteLockSsoWithHttpInfo(username, site);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<SiteLockSsoResponse> CreateSiteLockSsoWithHttpInfo(string username, string? site = default) =>
            Checked("CreateSiteLockSso", _client.Send<SiteLockSsoResponse>("POST", "/sitelock/accounts/{username}/sso", CreateSiteLockSsoRequest(username, site)));

        /// <inheritdoc/>
        public async Task<SiteLockSsoResponse> CreateSiteLockSsoAsync(string username, string? site = default, CancellationToken cancellationToken = default)
        {
            var response = await CreateSiteLockSsoWithHttpInfoAsync(username, site, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<SiteLockSsoResponse>> CreateSiteLockSsoWithHttpInfoAsync(string username, string? site = default, CancellationToken cancellationToken = default) =>
            Checked("CreateSiteLockSso", await _client.SendAsync<SiteLockSsoResponse>("POST", "/sitelock/accounts/{username}/sso", CreateSiteLockSsoRequest(username, site), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of DeleteSiteLockAccount, which every variant of it sends.</summary>
        private RequestOptions DeleteSiteLockAccountRequest(string username)
        {
            if (username == null) throw new ArgumentNullException(nameof(username));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("username", ClientUtils.ParameterToString(username));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse DeleteSiteLockAccount(string username)
        {
            var response = DeleteSiteLockAccountWithHttpInfo(username);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> DeleteSiteLockAccountWithHttpInfo(string username) =>
            Checked("DeleteSiteLockAccount", _client.Send<object>("DELETE", "/sitelock/accounts/{username}", DeleteSiteLockAccountRequest(username)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> DeleteSiteLockAccountAsync(string username, CancellationToken cancellationToken = default)
        {
            var response = await DeleteSiteLockAccountWithHttpInfoAsync(username, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> DeleteSiteLockAccountWithHttpInfoAsync(string username, CancellationToken cancellationToken = default) =>
            Checked("DeleteSiteLockAccount", await _client.SendAsync<object>("DELETE", "/sitelock/accounts/{username}", DeleteSiteLockAccountRequest(username), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of DeleteSiteLockSite, which every variant of it sends.</summary>
        private RequestOptions DeleteSiteLockSiteRequest(string domainName)
        {
            if (domainName == null) throw new ArgumentNullException(nameof(domainName));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("domainName", ClientUtils.ParameterToString(domainName));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse DeleteSiteLockSite(string domainName)
        {
            var response = DeleteSiteLockSiteWithHttpInfo(domainName);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> DeleteSiteLockSiteWithHttpInfo(string domainName) =>
            Checked("DeleteSiteLockSite", _client.Send<object>("DELETE", "/sitelock/sites/{domainName}", DeleteSiteLockSiteRequest(domainName)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> DeleteSiteLockSiteAsync(string domainName, CancellationToken cancellationToken = default)
        {
            var response = await DeleteSiteLockSiteWithHttpInfoAsync(domainName, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> DeleteSiteLockSiteWithHttpInfoAsync(string domainName, CancellationToken cancellationToken = default) =>
            Checked("DeleteSiteLockSite", await _client.SendAsync<object>("DELETE", "/sitelock/sites/{domainName}", DeleteSiteLockSiteRequest(domainName), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetSiteLockAccount, which every variant of it sends.</summary>
        private RequestOptions GetSiteLockAccountRequest(string username, string? fields = null)
        {
            if (username == null) throw new ArgumentNullException(nameof(username));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("username", ClientUtils.ParameterToString(username));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public SiteLockAccount GetSiteLockAccount(string username)
        {
            var response = GetSiteLockAccountWithHttpInfo(username);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<SiteLockAccount> GetSiteLockAccountWithHttpInfo(string username) =>
            Checked("GetSiteLockAccount", _client.Send<SiteLockAccount>("GET", "/sitelock/accounts/{username}", GetSiteLockAccountRequest(username)));

        /// <inheritdoc/>
        public async Task<SiteLockAccount> GetSiteLockAccountAsync(string username, CancellationToken cancellationToken = default)
        {
            var response = await GetSiteLockAccountWithHttpInfoAsync(username, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<SiteLockAccount>> GetSiteLockAccountWithHttpInfoAsync(string username, CancellationToken cancellationToken = default) =>
            Checked("GetSiteLockAccount", await _client.SendAsync<SiteLockAccount>("GET", "/sitelock/accounts/{username}", GetSiteLockAccountRequest(username), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseSiteLockAccount GetSiteLockAccountSparse(string username, IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields) =>
            GetSiteLockAccountSparseWithHttpInfo(username, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseSiteLockAccount> GetSiteLockAccountSparseWithHttpInfo(string username, IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields) =>
            Checked("GetSiteLockAccountSparse", _client.Send<SparseSiteLockAccount>("GET", "/sitelock/accounts/{username}", GetSiteLockAccountRequest(username, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseSiteLockAccount> GetSiteLockAccountSparseAsync(string username, IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetSiteLockAccountSparseWithHttpInfoAsync(username, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseSiteLockAccount>> GetSiteLockAccountSparseWithHttpInfoAsync(string username, IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetSiteLockAccountSparse", await _client.SendAsync<SparseSiteLockAccount>("GET", "/sitelock/accounts/{username}", GetSiteLockAccountRequest(username, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetSiteLockSite, which every variant of it sends.</summary>
        private RequestOptions GetSiteLockSiteRequest(string domainName, string? fields = null)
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
        public SiteLockSite GetSiteLockSite(string domainName)
        {
            var response = GetSiteLockSiteWithHttpInfo(domainName);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<SiteLockSite> GetSiteLockSiteWithHttpInfo(string domainName) =>
            Checked("GetSiteLockSite", _client.Send<SiteLockSite>("GET", "/sitelock/sites/{domainName}", GetSiteLockSiteRequest(domainName)));

        /// <inheritdoc/>
        public async Task<SiteLockSite> GetSiteLockSiteAsync(string domainName, CancellationToken cancellationToken = default)
        {
            var response = await GetSiteLockSiteWithHttpInfoAsync(domainName, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<SiteLockSite>> GetSiteLockSiteWithHttpInfoAsync(string domainName, CancellationToken cancellationToken = default) =>
            Checked("GetSiteLockSite", await _client.SendAsync<SiteLockSite>("GET", "/sitelock/sites/{domainName}", GetSiteLockSiteRequest(domainName), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseSiteLockSite GetSiteLockSiteSparse(string domainName, IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields) =>
            GetSiteLockSiteSparseWithHttpInfo(domainName, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseSiteLockSite> GetSiteLockSiteSparseWithHttpInfo(string domainName, IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields) =>
            Checked("GetSiteLockSiteSparse", _client.Send<SparseSiteLockSite>("GET", "/sitelock/sites/{domainName}", GetSiteLockSiteRequest(domainName, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseSiteLockSite> GetSiteLockSiteSparseAsync(string domainName, IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetSiteLockSiteSparseWithHttpInfoAsync(domainName, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseSiteLockSite>> GetSiteLockSiteSparseWithHttpInfoAsync(string domainName, IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetSiteLockSiteSparse", await _client.SendAsync<SparseSiteLockSite>("GET", "/sitelock/sites/{domainName}", GetSiteLockSiteRequest(domainName, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of ListSiteLockAccounts, which every variant of it sends.</summary>
        private RequestOptions ListSiteLockAccountsRequest(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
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
        public SiteLockAccountsList ListSiteLockAccounts(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListSiteLockAccountsWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<SiteLockAccountsList> ListSiteLockAccountsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListSiteLockAccounts", _client.Send<SiteLockAccountsList>("GET", "/sitelock/accounts", ListSiteLockAccountsRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<SiteLockAccountsList> ListSiteLockAccountsAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListSiteLockAccountsWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<SiteLockAccountsList>> ListSiteLockAccountsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListSiteLockAccounts", await _client.SendAsync<SiteLockAccountsList>("GET", "/sitelock/accounts", ListSiteLockAccountsRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseSiteLockAccountsList ListSiteLockAccountsSparse(IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListSiteLockAccountsSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseSiteLockAccountsList> ListSiteLockAccountsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListSiteLockAccountsSparse", _client.Send<SparseSiteLockAccountsList>("GET", "/sitelock/accounts", ListSiteLockAccountsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseSiteLockAccountsList> ListSiteLockAccountsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListSiteLockAccountsSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseSiteLockAccountsList>> ListSiteLockAccountsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListSiteLockAccountsSparse", await _client.SendAsync<SparseSiteLockAccountsList>("GET", "/sitelock/accounts", ListSiteLockAccountsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountSiteLockAccounts(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListSiteLockAccounts", ListSiteLockAccounts(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountSiteLockAccountsAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListSiteLockAccounts", (await ListSiteLockAccountsAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<SiteLockAccountsList> ListSiteLockAccountsPages(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListSiteLockAccounts(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<SiteLockAccountsList> ListSiteLockAccountsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListSiteLockAccountsAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<SiteLockAccount> ListSiteLockAccountsAll(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListSiteLockAccountsPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<SiteLockAccount> ListSiteLockAccountsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListSiteLockAccountsPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListSiteLockAccounts: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListSiteLockAccountsExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order, string? q)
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
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/sitelock/accounts", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseSiteLockAccount> ExportSiteLockAccounts(IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, string? q = default)
        {
            var request = ListSiteLockAccountsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseSiteLockAccount>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseSiteLockAccount> ExportSiteLockAccountsAsync(IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListSiteLockAccountsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseSiteLockAccount>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportSiteLockAccountsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListSiteLockAccountsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportSiteLockAccountsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.SiteLockAccountFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.SiteLockAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockAccountFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListSiteLockAccountsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>The request of ListSiteLockSites, which every variant of it sends.</summary>
        private RequestOptions ListSiteLockSitesRequest(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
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
        public SiteLockSitesList ListSiteLockSites(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListSiteLockSitesWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<SiteLockSitesList> ListSiteLockSitesWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListSiteLockSites", _client.Send<SiteLockSitesList>("GET", "/sitelock/sites", ListSiteLockSitesRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<SiteLockSitesList> ListSiteLockSitesAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListSiteLockSitesWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<SiteLockSitesList>> ListSiteLockSitesWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListSiteLockSites", await _client.SendAsync<SiteLockSitesList>("GET", "/sitelock/sites", ListSiteLockSitesRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseSiteLockSitesList ListSiteLockSitesSparse(IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListSiteLockSitesSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseSiteLockSitesList> ListSiteLockSitesSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListSiteLockSitesSparse", _client.Send<SparseSiteLockSitesList>("GET", "/sitelock/sites", ListSiteLockSitesRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseSiteLockSitesList> ListSiteLockSitesSparseAsync(IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListSiteLockSitesSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseSiteLockSitesList>> ListSiteLockSitesSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListSiteLockSitesSparse", await _client.SendAsync<SparseSiteLockSitesList>("GET", "/sitelock/sites", ListSiteLockSitesRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountSiteLockSites(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListSiteLockSites", ListSiteLockSites(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountSiteLockSitesAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListSiteLockSites", (await ListSiteLockSitesAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<SiteLockSitesList> ListSiteLockSitesPages(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListSiteLockSites(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<SiteLockSitesList> ListSiteLockSitesPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListSiteLockSitesAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<SiteLockSite> ListSiteLockSitesAll(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListSiteLockSitesPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<SiteLockSite> ListSiteLockSitesAllAsync(IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListSiteLockSitesPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListSiteLockSites: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListSiteLockSitesExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order, string? q)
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
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/sitelock/sites", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseSiteLockSite> ExportSiteLockSites(IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, string? q = default)
        {
            var request = ListSiteLockSitesExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseSiteLockSite>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseSiteLockSite> ExportSiteLockSitesAsync(IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListSiteLockSitesExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseSiteLockSite>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportSiteLockSitesTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListSiteLockSitesExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportSiteLockSitesToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.SiteLockSiteFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.SiteLockSiteFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SiteLockSiteFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListSiteLockSitesExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>The request of ResetSiteLockAccountPassword, which every variant of it sends.</summary>
        private RequestOptions ResetSiteLockAccountPasswordRequest(string username, ResetSiteLockAccountPasswordCommand command)
        {
            if (username == null) throw new ArgumentNullException(nameof(username));
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("username", ClientUtils.ParameterToString(username));
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse ResetSiteLockAccountPassword(string username, ResetSiteLockAccountPasswordCommand command)
        {
            var response = ResetSiteLockAccountPasswordWithHttpInfo(username, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> ResetSiteLockAccountPasswordWithHttpInfo(string username, ResetSiteLockAccountPasswordCommand command) =>
            Checked("ResetSiteLockAccountPassword", _client.Send<object>("POST", "/sitelock/accounts/{username}/resetpassword", ResetSiteLockAccountPasswordRequest(username, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> ResetSiteLockAccountPasswordAsync(string username, ResetSiteLockAccountPasswordCommand command, CancellationToken cancellationToken = default)
        {
            var response = await ResetSiteLockAccountPasswordWithHttpInfoAsync(username, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> ResetSiteLockAccountPasswordWithHttpInfoAsync(string username, ResetSiteLockAccountPasswordCommand command, CancellationToken cancellationToken = default) =>
            Checked("ResetSiteLockAccountPassword", await _client.SendAsync<object>("POST", "/sitelock/accounts/{username}/resetpassword", ResetSiteLockAccountPasswordRequest(username, command), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of UpdateSiteLockSite, which every variant of it sends.</summary>
        private RequestOptions UpdateSiteLockSiteRequest(string domainName, UpdateSiteLockSiteCommand command, bool quote = false)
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
        public ProcessResponse UpdateSiteLockSite(string domainName, UpdateSiteLockSiteCommand command)
        {
            var response = UpdateSiteLockSiteWithHttpInfo(domainName, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> UpdateSiteLockSiteWithHttpInfo(string domainName, UpdateSiteLockSiteCommand command) =>
            Checked("UpdateSiteLockSite", _client.Send<object>("POST", "/sitelock/sites/{domainName}/update", UpdateSiteLockSiteRequest(domainName, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> UpdateSiteLockSiteAsync(string domainName, UpdateSiteLockSiteCommand command, CancellationToken cancellationToken = default)
        {
            var response = await UpdateSiteLockSiteWithHttpInfoAsync(domainName, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> UpdateSiteLockSiteWithHttpInfoAsync(string domainName, UpdateSiteLockSiteCommand command, CancellationToken cancellationToken = default) =>
            Checked("UpdateSiteLockSite", await _client.SendAsync<object>("POST", "/sitelock/sites/{domainName}/update", UpdateSiteLockSiteRequest(domainName, command), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public QuoteResponse UpdateSiteLockSiteAsQuote(string domainName, UpdateSiteLockSiteCommand command) =>
            UpdateSiteLockSiteAsQuoteWithHttpInfo(domainName, command).Data;

        /// <inheritdoc/>
        public ApiResponse<QuoteResponse> UpdateSiteLockSiteAsQuoteWithHttpInfo(string domainName, UpdateSiteLockSiteCommand command) =>
            Checked("UpdateSiteLockSiteAsQuote", _client.Send<QuoteResponse>("POST", "/sitelock/sites/{domainName}/update", UpdateSiteLockSiteRequest(domainName, command, quote: true)));

        /// <inheritdoc/>
        public async Task<QuoteResponse> UpdateSiteLockSiteAsQuoteAsync(string domainName, UpdateSiteLockSiteCommand command, CancellationToken cancellationToken = default) =>
            (await UpdateSiteLockSiteAsQuoteWithHttpInfoAsync(domainName, command, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<QuoteResponse>> UpdateSiteLockSiteAsQuoteWithHttpInfoAsync(string domainName, UpdateSiteLockSiteCommand command, CancellationToken cancellationToken = default) =>
            Checked("UpdateSiteLockSiteAsQuote", await _client.SendAsync<QuoteResponse>("POST", "/sitelock/sites/{domainName}/update", UpdateSiteLockSiteRequest(domainName, command, quote: true), cancellationToken).ConfigureAwait(false));
    }
}
