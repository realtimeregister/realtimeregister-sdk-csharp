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
    /// The Providers operations: <c>client.Providers</c>.
    /// </summary>
    public interface IProvidersApi
    {
        /// <summary>
        /// Get provider
        /// </summary>
        /// <remarks>
        /// Used to get a provider
        /// </remarks>
        /// <param name="name">The name of the provider</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/getProvider/">API reference</seealso>
        /// <returns>The answer.</returns>
        Registry GetProvider(string name);

        /// <summary>
        /// Get provider
        /// </summary>
        /// <remarks>
        /// Used to get a provider
        /// </remarks>
        /// <param name="name">The name of the provider</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/getProvider/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<Registry> GetProviderWithHttpInfo(string name);

        /// <summary>
        /// Get provider
        /// </summary>
        /// <remarks>
        /// Used to get a provider
        /// </remarks>
        /// <param name="name">The name of the provider</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/getProvider/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<Registry> GetProviderAsync(string name, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get provider
        /// </summary>
        /// <remarks>
        /// Used to get a provider
        /// </remarks>
        /// <param name="name">The name of the provider</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/getProvider/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<Registry>> GetProviderWithHttpInfoAsync(string name, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetProvider with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseRegistry"/>,
        /// whose properties are all optional, where GetProvider answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.RegistryFields"/>; at least one.</param>
        /// <param name="name">The name of the provider</param>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/getProvider/">API reference</seealso>
        SparseRegistry GetProviderSparse(string name, IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields);

        /// <summary>GetProviderSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="name">The name of the provider</param>
        ApiResponse<SparseRegistry> GetProviderSparseWithHttpInfo(string name, IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields);

        /// <summary>GetProviderSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="name">The name of the provider</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseRegistry> GetProviderSparseAsync(string name, IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetProviderSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="name">The name of the provider</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseRegistry>> GetProviderSparseWithHttpInfoAsync(string name, IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetProvider, answered from the client's cache for 86400 seconds after the api
        /// answered it. GetProvider itself always asks the api.
        /// </summary>
        /// <param name="name">The name of the provider</param>
        Registry GetProviderCached(string name);

        /// <summary>GetProviderCached, asynchronously.</summary>
        /// <param name="name">The name of the provider</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<Registry> GetProviderCachedAsync(string name, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get provider downtime
        /// </summary>
        /// <remarks>
        /// Used to get a provider downtime window
        /// </remarks>
        /// <param name="id">The downtime ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/getProviderDowntimeWindow/">API reference</seealso>
        /// <returns>The answer.</returns>
        ProviderDowntime GetProviderDowntimeWindow(long id);

        /// <summary>
        /// Get provider downtime
        /// </summary>
        /// <remarks>
        /// Used to get a provider downtime window
        /// </remarks>
        /// <param name="id">The downtime ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/getProviderDowntimeWindow/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<ProviderDowntime> GetProviderDowntimeWindowWithHttpInfo(long id);

        /// <summary>
        /// Get provider downtime
        /// </summary>
        /// <remarks>
        /// Used to get a provider downtime window
        /// </remarks>
        /// <param name="id">The downtime ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/getProviderDowntimeWindow/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<ProviderDowntime> GetProviderDowntimeWindowAsync(long id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get provider downtime
        /// </summary>
        /// <remarks>
        /// Used to get a provider downtime window
        /// </remarks>
        /// <param name="id">The downtime ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/getProviderDowntimeWindow/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<ProviderDowntime>> GetProviderDowntimeWindowWithHttpInfoAsync(long id, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetProviderDowntimeWindow with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseProviderDowntime"/>,
        /// whose properties are all optional, where GetProviderDowntimeWindow answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.ProviderDowntimeFields"/>; at least one.</param>
        /// <param name="id">The downtime ID</param>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/getProviderDowntimeWindow/">API reference</seealso>
        SparseProviderDowntime GetProviderDowntimeWindowSparse(long id, IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields);

        /// <summary>GetProviderDowntimeWindowSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="id">The downtime ID</param>
        ApiResponse<SparseProviderDowntime> GetProviderDowntimeWindowSparseWithHttpInfo(long id, IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields);

        /// <summary>GetProviderDowntimeWindowSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="id">The downtime ID</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseProviderDowntime> GetProviderDowntimeWindowSparseAsync(long id, IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetProviderDowntimeWindowSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="id">The downtime ID</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseProviderDowntime>> GetProviderDowntimeWindowSparseWithHttpInfoAsync(long id, IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get registry account
        /// </summary>
        /// <remarks>
        /// Used to get a registry account
        /// </remarks>
        /// <param name="registry">The name of the registry</param>
        /// <param name="loginName">The registry account login name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/getRegistryAccount/">API reference</seealso>
        /// <returns>The answer.</returns>
        RegistryAccount GetRegistryAccount(string registry, string loginName);

        /// <summary>
        /// Get registry account
        /// </summary>
        /// <remarks>
        /// Used to get a registry account
        /// </remarks>
        /// <param name="registry">The name of the registry</param>
        /// <param name="loginName">The registry account login name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/getRegistryAccount/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<RegistryAccount> GetRegistryAccountWithHttpInfo(string registry, string loginName);

        /// <summary>
        /// Get registry account
        /// </summary>
        /// <remarks>
        /// Used to get a registry account
        /// </remarks>
        /// <param name="registry">The name of the registry</param>
        /// <param name="loginName">The registry account login name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/getRegistryAccount/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<RegistryAccount> GetRegistryAccountAsync(string registry, string loginName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get registry account
        /// </summary>
        /// <remarks>
        /// Used to get a registry account
        /// </remarks>
        /// <param name="registry">The name of the registry</param>
        /// <param name="loginName">The registry account login name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/getRegistryAccount/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<RegistryAccount>> GetRegistryAccountWithHttpInfoAsync(string registry, string loginName, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetRegistryAccount with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseRegistryAccount"/>,
        /// whose properties are all optional, where GetRegistryAccount answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.RegistryAccountFields"/>; at least one.</param>
        /// <param name="registry">The name of the registry</param>
        /// <param name="loginName">The registry account login name</param>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/getRegistryAccount/">API reference</seealso>
        SparseRegistryAccount GetRegistryAccountSparse(string registry, string loginName, IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields);

        /// <summary>GetRegistryAccountSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="registry">The name of the registry</param>
        /// <param name="loginName">The registry account login name</param>
        ApiResponse<SparseRegistryAccount> GetRegistryAccountSparseWithHttpInfo(string registry, string loginName, IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields);

        /// <summary>GetRegistryAccountSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="registry">The name of the registry</param>
        /// <param name="loginName">The registry account login name</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseRegistryAccount> GetRegistryAccountSparseAsync(string registry, string loginName, IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetRegistryAccountSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="registry">The name of the registry</param>
        /// <param name="loginName">The registry account login name</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseRegistryAccount>> GetRegistryAccountSparseWithHttpInfoAsync(string registry, string loginName, IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetRegistryAccount, answered from the client's cache for 86400 seconds after the api
        /// answered it. GetRegistryAccount itself always asks the api.
        /// </summary>
        /// <param name="registry">The name of the registry</param>
        /// <param name="loginName">The registry account login name</param>
        RegistryAccount GetRegistryAccountCached(string registry, string loginName);

        /// <summary>GetRegistryAccountCached, asynchronously.</summary>
        /// <param name="registry">The name of the registry</param>
        /// <param name="loginName">The registry account login name</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<RegistryAccount> GetRegistryAccountCachedAsync(string registry, string loginName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Tld info
        /// </summary>
        /// <remarks>
        /// Used to get TLD metadata.
        /// </remarks>
        /// <param name="tld">The tld without any dot (.)</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/infoTld/">API reference</seealso>
        /// <returns>The answer.</returns>
        TldInfo InfoTld(string tld);

        /// <summary>
        /// Tld info
        /// </summary>
        /// <remarks>
        /// Used to get TLD metadata.
        /// </remarks>
        /// <param name="tld">The tld without any dot (.)</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/infoTld/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<TldInfo> InfoTldWithHttpInfo(string tld);

        /// <summary>
        /// Tld info
        /// </summary>
        /// <remarks>
        /// Used to get TLD metadata.
        /// </remarks>
        /// <param name="tld">The tld without any dot (.)</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/infoTld/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<TldInfo> InfoTldAsync(string tld, CancellationToken cancellationToken = default);

        /// <summary>
        /// Tld info
        /// </summary>
        /// <remarks>
        /// Used to get TLD metadata.
        /// </remarks>
        /// <param name="tld">The tld without any dot (.)</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/infoTld/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<TldInfo>> InfoTldWithHttpInfoAsync(string tld, CancellationToken cancellationToken = default);

        /// <summary>
        /// InfoTld, answered from the client's cache for 86400 seconds after the api
        /// answered it. InfoTld itself always asks the api.
        /// </summary>
        /// <param name="tld">The tld without any dot (.)</param>
        TldInfo InfoTldCached(string tld);

        /// <summary>InfoTldCached, asynchronously.</summary>
        /// <param name="tld">The tld without any dot (.)</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<TldInfo> InfoTldCachedAsync(string tld, CancellationToken cancellationToken = default);

        /// <summary>
        /// List provider downtime windows
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search provider downtime windows.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>startDate</term><description>Timestamp, ✓</description></item><item><term>endDate</term><description>Timestamp, ✓</description></item><item><term>name</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProviderDowntimeWindowFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProviderDowntimeWindowOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/listProviderDowntimeWindows/">API reference</seealso>
        /// <returns>The answer.</returns>
        ProviderDowntimesList ListProviderDowntimeWindows(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List provider downtime windows
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search provider downtime windows.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>startDate</term><description>Timestamp, ✓</description></item><item><term>endDate</term><description>Timestamp, ✓</description></item><item><term>name</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProviderDowntimeWindowFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProviderDowntimeWindowOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/listProviderDowntimeWindows/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<ProviderDowntimesList> ListProviderDowntimeWindowsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List provider downtime windows
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search provider downtime windows.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>startDate</term><description>Timestamp, ✓</description></item><item><term>endDate</term><description>Timestamp, ✓</description></item><item><term>name</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProviderDowntimeWindowFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProviderDowntimeWindowOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/listProviderDowntimeWindows/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<ProviderDowntimesList> ListProviderDowntimeWindowsAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List provider downtime windows
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search provider downtime windows.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>startDate</term><description>Timestamp, ✓</description></item><item><term>endDate</term><description>Timestamp, ✓</description></item><item><term>name</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProviderDowntimeWindowFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProviderDowntimeWindowOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/listProviderDowntimeWindows/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<ProviderDowntimesList>> ListProviderDowntimeWindowsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListProviderDowntimeWindows with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseProviderDowntimesList"/>,
        /// whose properties are all optional, where ListProviderDowntimeWindows answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.ProviderDowntimeFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProviderDowntimeWindowFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProviderDowntimeWindowOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/listProviderDowntimeWindows/">API reference</seealso>
        SparseProviderDowntimesList ListProviderDowntimeWindowsSparse(IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListProviderDowntimeWindowsSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProviderDowntimeWindowFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProviderDowntimeWindowOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseProviderDowntimesList> ListProviderDowntimeWindowsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListProviderDowntimeWindowsSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProviderDowntimeWindowFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProviderDowntimeWindowOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseProviderDowntimesList> ListProviderDowntimeWindowsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListProviderDowntimeWindowsSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProviderDowntimeWindowFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProviderDowntimeWindowOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseProviderDowntimesList>> ListProviderDowntimeWindowsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListProviderDowntimeWindows matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountProviderDowntimeWindows(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, string? q = default);

        /// <summary>CountProviderDowntimeWindows, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountProviderDowntimeWindowsAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListProviderDowntimeWindows, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportProviderDowntimeWindows, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<ProviderDowntimesList> ListProviderDowntimeWindowsPages(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListProviderDowntimeWindowsPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<ProviderDowntimesList> ListProviderDowntimeWindowsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListProviderDowntimeWindows, read a page at a time as they are needed: the
        /// entities of ListProviderDowntimeWindowsPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<ProviderDowntime> ListProviderDowntimeWindowsAll(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListProviderDowntimeWindowsAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<ProviderDowntime> ListProviderDowntimeWindowsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListProviderDowntimeWindows matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseProviderDowntime"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseProviderDowntime> ExportProviderDowntimeWindows(IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, string? q = default);

        /// <summary>ExportProviderDowntimeWindows, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseProviderDowntime> ExportProviderDowntimeWindowsAsync(IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportProviderDowntimeWindows written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportProviderDowntimeWindows does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportProviderDowntimeWindowsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, string? q = default);

        /// <summary>ExportProviderDowntimeWindowsTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportProviderDowntimeWindowsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListProviderDowntimeWindows, answered from the client's cache for 1800 seconds after the api
        /// answered it. ListProviderDowntimeWindows itself always asks the api.
        /// </summary>
        /// <param name="filter"><para>Filtering is used to select a subset of entities. The specific fields that support filtering differ per listing. Specifying multiple filters on the same field is supported.</para><para>Filter parameters are structured so that the key contains the field to filter and the operator separated by a colon (":") and the value is the value to apply the operator to. The colon and operator are optional and will default to the equal ("eq") operator, the allowed operator types differ per field type.</para></param>
        /// <param name="order">The field to use for ordering, default differs per listing. When prefixed with a minus sign ("-") ordering will be descending. To order by multiple fields, pass them as a comma separated list ("order=-createdDate,domainName"); they are applied in the order they appear. For backwards compatibility the parameter may also be repeated ("order=-createdDate&amp;order=domainName").</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ProviderDowntimesList ListProviderDowntimeWindowsCached(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListProviderDowntimeWindowsCached, asynchronously.</summary>
        /// <param name="filter"><para>Filtering is used to select a subset of entities. The specific fields that support filtering differ per listing. Specifying multiple filters on the same field is supported.</para><para>Filter parameters are structured so that the key contains the field to filter and the operator separated by a colon (":") and the value is the value to apply the operator to. The colon and operator are optional and will default to the equal ("eq") operator, the allowed operator types differ per field type.</para></param>
        /// <param name="order">The field to use for ordering, default differs per listing. When prefixed with a minus sign ("-") ordering will be descending. To order by multiple fields, pass them as a comma separated list ("order=-createdDate,domainName"); they are applied in the order they appear. For backwards compatibility the parameter may also be repeated ("order=-createdDate&amp;order=domainName").</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ProviderDowntimesList> ListProviderDowntimeWindowsCachedAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List providers
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search providers.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>name</term><description>String, ✓</description></item><item><term>providerType</term><description>Enum, ✓</description></item><item><term>tlds</term><description>List &lt;String&gt;</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProviderFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProviderOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/listProviders/">API reference</seealso>
        /// <returns>The answer.</returns>
        ProvidersList ListProviders(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List providers
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search providers.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>name</term><description>String, ✓</description></item><item><term>providerType</term><description>Enum, ✓</description></item><item><term>tlds</term><description>List &lt;String&gt;</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProviderFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProviderOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/listProviders/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<ProvidersList> ListProvidersWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List providers
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search providers.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>name</term><description>String, ✓</description></item><item><term>providerType</term><description>Enum, ✓</description></item><item><term>tlds</term><description>List &lt;String&gt;</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProviderFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProviderOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/listProviders/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<ProvidersList> ListProvidersAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List providers
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search providers.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>name</term><description>String, ✓</description></item><item><term>providerType</term><description>Enum, ✓</description></item><item><term>tlds</term><description>List &lt;String&gt;</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProviderFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProviderOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/listProviders/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<ProvidersList>> ListProvidersWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListProviders with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseProvidersList"/>,
        /// whose properties are all optional, where ListProviders answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.RegistryFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProviderFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProviderOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/listProviders/">API reference</seealso>
        SparseProvidersList ListProvidersSparse(IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListProvidersSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProviderFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProviderOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseProvidersList> ListProvidersSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListProvidersSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProviderFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProviderOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseProvidersList> ListProvidersSparseAsync(IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListProvidersSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProviderFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProviderOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseProvidersList>> ListProvidersSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListProviders matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountProviders(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, string? q = default);

        /// <summary>CountProviders, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountProvidersAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListProviders, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportProviders, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<ProvidersList> ListProvidersPages(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListProvidersPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<ProvidersList> ListProvidersPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListProviders, read a page at a time as they are needed: the
        /// entities of ListProvidersPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<Registry> ListProvidersAll(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListProvidersAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<Registry> ListProvidersAllAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListProviders matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseRegistry"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseRegistry> ExportProviders(IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, string? q = default);

        /// <summary>ExportProviders, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseRegistry> ExportProvidersAsync(IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportProviders written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportProviders does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportProvidersTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.RegistryFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, string? q = default);

        /// <summary>ExportProvidersTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportProvidersToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.RegistryFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListProviders, answered from the client's cache for 86400 seconds after the api
        /// answered it. ListProviders itself always asks the api.
        /// </summary>
        /// <param name="filter"><para>Filtering is used to select a subset of entities. The specific fields that support filtering differ per listing. Specifying multiple filters on the same field is supported.</para><para>Filter parameters are structured so that the key contains the field to filter and the operator separated by a colon (":") and the value is the value to apply the operator to. The colon and operator are optional and will default to the equal ("eq") operator, the allowed operator types differ per field type.</para></param>
        /// <param name="order">The field to use for ordering, default differs per listing. When prefixed with a minus sign ("-") ordering will be descending. To order by multiple fields, pass them as a comma separated list ("order=-createdDate,domainName"); they are applied in the order they appear. For backwards compatibility the parameter may also be repeated ("order=-createdDate&amp;order=domainName").</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ProvidersList ListProvidersCached(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListProvidersCached, asynchronously.</summary>
        /// <param name="filter"><para>Filtering is used to select a subset of entities. The specific fields that support filtering differ per listing. Specifying multiple filters on the same field is supported.</para><para>Filter parameters are structured so that the key contains the field to filter and the operator separated by a colon (":") and the value is the value to apply the operator to. The colon and operator are optional and will default to the equal ("eq") operator, the allowed operator types differ per field type.</para></param>
        /// <param name="order">The field to use for ordering, default differs per listing. When prefixed with a minus sign ("-") ordering will be descending. To order by multiple fields, pass them as a comma separated list ("order=-createdDate,domainName"); they are applied in the order they appear. For backwards compatibility the parameter may also be repeated ("order=-createdDate&amp;order=domainName").</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ProvidersList> ListProvidersCachedAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List registry accounts
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search registry accounts.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>registry</term><description>String, ✓</description></item><item><term>name</term><description>String, ✓</description></item><item><term>loginName</term><description>String, ✓</description></item><item><term>sendWdrpNotifications</term><description>Boolean, ✓</description></item><item><term>sendErrpNotifications</term><description>Boolean, ✓</description></item><item><term>showRdapReseller</term><description>Boolean, ✓</description></item><item><term>ianaId</term><description>Integer, ✓</description></item><item><term>registrarIdentifier</term><description>String, ✓</description></item><item><term>registrarSignature</term><description>String, ✓</description></item><item><term>renamedHostDomain</term><description>String, ✓</description></item><item><term>validationCategory</term><description>String, ✓</description></item><item><term>registrantChangeApprovalRequired</term><description>Boolean, ✓</description></item><item><term>registrantChangeTransferLock</term><description>Boolean, ✓</description></item><item><term>allowDesignatedAgent</term><description>Enum, ✓</description></item><item><term>owner</term><description>String, ✓</description></item><item><term>tlds</term><description>List &lt;String&gt;</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.RegistryAccountFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.RegistryAccountOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/listRegistryAccounts/">API reference</seealso>
        /// <returns>The answer.</returns>
        RegistryAccountsList ListRegistryAccounts(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List registry accounts
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search registry accounts.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>registry</term><description>String, ✓</description></item><item><term>name</term><description>String, ✓</description></item><item><term>loginName</term><description>String, ✓</description></item><item><term>sendWdrpNotifications</term><description>Boolean, ✓</description></item><item><term>sendErrpNotifications</term><description>Boolean, ✓</description></item><item><term>showRdapReseller</term><description>Boolean, ✓</description></item><item><term>ianaId</term><description>Integer, ✓</description></item><item><term>registrarIdentifier</term><description>String, ✓</description></item><item><term>registrarSignature</term><description>String, ✓</description></item><item><term>renamedHostDomain</term><description>String, ✓</description></item><item><term>validationCategory</term><description>String, ✓</description></item><item><term>registrantChangeApprovalRequired</term><description>Boolean, ✓</description></item><item><term>registrantChangeTransferLock</term><description>Boolean, ✓</description></item><item><term>allowDesignatedAgent</term><description>Enum, ✓</description></item><item><term>owner</term><description>String, ✓</description></item><item><term>tlds</term><description>List &lt;String&gt;</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.RegistryAccountFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.RegistryAccountOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/listRegistryAccounts/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<RegistryAccountsList> ListRegistryAccountsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List registry accounts
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search registry accounts.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>registry</term><description>String, ✓</description></item><item><term>name</term><description>String, ✓</description></item><item><term>loginName</term><description>String, ✓</description></item><item><term>sendWdrpNotifications</term><description>Boolean, ✓</description></item><item><term>sendErrpNotifications</term><description>Boolean, ✓</description></item><item><term>showRdapReseller</term><description>Boolean, ✓</description></item><item><term>ianaId</term><description>Integer, ✓</description></item><item><term>registrarIdentifier</term><description>String, ✓</description></item><item><term>registrarSignature</term><description>String, ✓</description></item><item><term>renamedHostDomain</term><description>String, ✓</description></item><item><term>validationCategory</term><description>String, ✓</description></item><item><term>registrantChangeApprovalRequired</term><description>Boolean, ✓</description></item><item><term>registrantChangeTransferLock</term><description>Boolean, ✓</description></item><item><term>allowDesignatedAgent</term><description>Enum, ✓</description></item><item><term>owner</term><description>String, ✓</description></item><item><term>tlds</term><description>List &lt;String&gt;</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.RegistryAccountFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.RegistryAccountOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/listRegistryAccounts/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<RegistryAccountsList> ListRegistryAccountsAsync(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List registry accounts
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search registry accounts.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>registry</term><description>String, ✓</description></item><item><term>name</term><description>String, ✓</description></item><item><term>loginName</term><description>String, ✓</description></item><item><term>sendWdrpNotifications</term><description>Boolean, ✓</description></item><item><term>sendErrpNotifications</term><description>Boolean, ✓</description></item><item><term>showRdapReseller</term><description>Boolean, ✓</description></item><item><term>ianaId</term><description>Integer, ✓</description></item><item><term>registrarIdentifier</term><description>String, ✓</description></item><item><term>registrarSignature</term><description>String, ✓</description></item><item><term>renamedHostDomain</term><description>String, ✓</description></item><item><term>validationCategory</term><description>String, ✓</description></item><item><term>registrantChangeApprovalRequired</term><description>Boolean, ✓</description></item><item><term>registrantChangeTransferLock</term><description>Boolean, ✓</description></item><item><term>allowDesignatedAgent</term><description>Enum, ✓</description></item><item><term>owner</term><description>String, ✓</description></item><item><term>tlds</term><description>List &lt;String&gt;</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.RegistryAccountFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.RegistryAccountOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/listRegistryAccounts/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<RegistryAccountsList>> ListRegistryAccountsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListRegistryAccounts with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseRegistryAccountsList"/>,
        /// whose properties are all optional, where ListRegistryAccounts answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.RegistryAccountFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.RegistryAccountFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.RegistryAccountOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/providers/listRegistryAccounts/">API reference</seealso>
        SparseRegistryAccountsList ListRegistryAccountsSparse(IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListRegistryAccountsSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.RegistryAccountFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.RegistryAccountOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseRegistryAccountsList> ListRegistryAccountsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListRegistryAccountsSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.RegistryAccountFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.RegistryAccountOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseRegistryAccountsList> ListRegistryAccountsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListRegistryAccountsSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.RegistryAccountFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.RegistryAccountOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseRegistryAccountsList>> ListRegistryAccountsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListRegistryAccounts matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountRegistryAccounts(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, string? q = default);

        /// <summary>CountRegistryAccounts, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountRegistryAccountsAsync(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListRegistryAccounts, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportRegistryAccounts, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<RegistryAccountsList> ListRegistryAccountsPages(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListRegistryAccountsPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<RegistryAccountsList> ListRegistryAccountsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListRegistryAccounts, read a page at a time as they are needed: the
        /// entities of ListRegistryAccountsPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<RegistryAccount> ListRegistryAccountsAll(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListRegistryAccountsAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<RegistryAccount> ListRegistryAccountsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListRegistryAccounts matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseRegistryAccount"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseRegistryAccount> ExportRegistryAccounts(IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, string? q = default);

        /// <summary>ExportRegistryAccounts, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseRegistryAccount> ExportRegistryAccountsAsync(IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportRegistryAccounts written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportRegistryAccounts does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportRegistryAccountsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, string? q = default);

        /// <summary>ExportRegistryAccountsTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportRegistryAccountsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListRegistryAccounts, answered from the client's cache for 86400 seconds after the api
        /// answered it. ListRegistryAccounts itself always asks the api.
        /// </summary>
        /// <param name="filter"><para>Filtering is used to select a subset of entities. The specific fields that support filtering differ per listing. Specifying multiple filters on the same field is supported.</para><para>Filter parameters are structured so that the key contains the field to filter and the operator separated by a colon (":") and the value is the value to apply the operator to. The colon and operator are optional and will default to the equal ("eq") operator, the allowed operator types differ per field type.</para></param>
        /// <param name="order">The field to use for ordering, default differs per listing. When prefixed with a minus sign ("-") ordering will be descending. To order by multiple fields, pass them as a comma separated list ("order=-createdDate,domainName"); they are applied in the order they appear. For backwards compatibility the parameter may also be repeated ("order=-createdDate&amp;order=domainName").</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        RegistryAccountsList ListRegistryAccountsCached(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListRegistryAccountsCached, asynchronously.</summary>
        /// <param name="filter"><para>Filtering is used to select a subset of entities. The specific fields that support filtering differ per listing. Specifying multiple filters on the same field is supported.</para><para>Filter parameters are structured so that the key contains the field to filter and the operator separated by a colon (":") and the value is the value to apply the operator to. The colon and operator are optional and will default to the equal ("eq") operator, the allowed operator types differ per field type.</para></param>
        /// <param name="order">The field to use for ordering, default differs per listing. When prefixed with a minus sign ("-") ordering will be descending. To order by multiple fields, pass them as a comma separated list ("order=-createdDate,domainName"); they are applied in the order they appear. For backwards compatibility the parameter may also be repeated ("order=-createdDate&amp;order=domainName").</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<RegistryAccountsList> ListRegistryAccountsCachedAsync(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

    }

    internal sealed class ProvidersApi : IProvidersApi
    {
        private readonly ApiClient _client;
        private readonly string? _customer;
        private readonly ICacheProvider _cache;

        internal ProvidersApi(ApiClient client, string? customer, ICacheProvider cache)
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

        /// <summary>The request of GetProvider, which every variant of it sends.</summary>
        private RequestOptions GetProviderRequest(string name, string? fields = null)
        {
            if (name == null) throw new ArgumentNullException(nameof(name));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("name", ClientUtils.ParameterToString(name));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public Registry GetProvider(string name)
        {
            var response = GetProviderWithHttpInfo(name);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<Registry> GetProviderWithHttpInfo(string name) =>
            Checked("GetProvider", _client.Send<Registry>("GET", "/providers/REGISTRY/{name}", GetProviderRequest(name)));

        /// <inheritdoc/>
        public async Task<Registry> GetProviderAsync(string name, CancellationToken cancellationToken = default)
        {
            var response = await GetProviderWithHttpInfoAsync(name, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<Registry>> GetProviderWithHttpInfoAsync(string name, CancellationToken cancellationToken = default) =>
            Checked("GetProvider", await _client.SendAsync<Registry>("GET", "/providers/REGISTRY/{name}", GetProviderRequest(name), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseRegistry GetProviderSparse(string name, IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields) =>
            GetProviderSparseWithHttpInfo(name, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseRegistry> GetProviderSparseWithHttpInfo(string name, IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields) =>
            Checked("GetProviderSparse", _client.Send<SparseRegistry>("GET", "/providers/REGISTRY/{name}", GetProviderRequest(name, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseRegistry> GetProviderSparseAsync(string name, IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetProviderSparseWithHttpInfoAsync(name, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseRegistry>> GetProviderSparseWithHttpInfoAsync(string name, IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetProviderSparse", await _client.SendAsync<SparseRegistry>("GET", "/providers/REGISTRY/{name}", GetProviderRequest(name, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public Registry GetProviderCached(string name) =>
            Sync.Run(() => GetProviderCachedAsync(name, CancellationToken.None));

        /// <inheritdoc/>
        public async Task<Registry> GetProviderCachedAsync(string name, CancellationToken cancellationToken = default)
        {
            // the base url first: one cache can serve clients of two environments with one customer handle
            var key = Caching.Key(_client.BaseUrl, _customer, "GetProvider", name);
            if (Caching.Read<Registry>(await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false)) is { } cached)
            {
                return cached;
            }
            var result = await GetProviderAsync(name, cancellationToken).ConfigureAwait(false);
            // the answer as text, so a caller changing the model it was handed cannot change the cache
            await _cache.SetAsync(key, Json.Serialize(result), TimeSpan.FromSeconds(86400), cancellationToken).ConfigureAwait(false);
            return result;
        }

        /// <summary>The request of GetProviderDowntimeWindow, which every variant of it sends.</summary>
        private RequestOptions GetProviderDowntimeWindowRequest(long id, string? fields = null)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("id", ClientUtils.ParameterToString(id));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProviderDowntime GetProviderDowntimeWindow(long id)
        {
            var response = GetProviderDowntimeWindowWithHttpInfo(id);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<ProviderDowntime> GetProviderDowntimeWindowWithHttpInfo(long id) =>
            Checked("GetProviderDowntimeWindow", _client.Send<ProviderDowntime>("GET", "/providers/downtime/{id}", GetProviderDowntimeWindowRequest(id)));

        /// <inheritdoc/>
        public async Task<ProviderDowntime> GetProviderDowntimeWindowAsync(long id, CancellationToken cancellationToken = default)
        {
            var response = await GetProviderDowntimeWindowWithHttpInfoAsync(id, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<ProviderDowntime>> GetProviderDowntimeWindowWithHttpInfoAsync(long id, CancellationToken cancellationToken = default) =>
            Checked("GetProviderDowntimeWindow", await _client.SendAsync<ProviderDowntime>("GET", "/providers/downtime/{id}", GetProviderDowntimeWindowRequest(id), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseProviderDowntime GetProviderDowntimeWindowSparse(long id, IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields) =>
            GetProviderDowntimeWindowSparseWithHttpInfo(id, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseProviderDowntime> GetProviderDowntimeWindowSparseWithHttpInfo(long id, IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields) =>
            Checked("GetProviderDowntimeWindowSparse", _client.Send<SparseProviderDowntime>("GET", "/providers/downtime/{id}", GetProviderDowntimeWindowRequest(id, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseProviderDowntime> GetProviderDowntimeWindowSparseAsync(long id, IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetProviderDowntimeWindowSparseWithHttpInfoAsync(id, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseProviderDowntime>> GetProviderDowntimeWindowSparseWithHttpInfoAsync(long id, IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetProviderDowntimeWindowSparse", await _client.SendAsync<SparseProviderDowntime>("GET", "/providers/downtime/{id}", GetProviderDowntimeWindowRequest(id, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetRegistryAccount, which every variant of it sends.</summary>
        private RequestOptions GetRegistryAccountRequest(string registry, string loginName, string? fields = null)
        {
            if (registry == null) throw new ArgumentNullException(nameof(registry));
            if (loginName == null) throw new ArgumentNullException(nameof(loginName));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("registry", ClientUtils.ParameterToString(registry));
            options.PathParameters.Add("loginName", ClientUtils.ParameterToString(loginName));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public RegistryAccount GetRegistryAccount(string registry, string loginName)
        {
            var response = GetRegistryAccountWithHttpInfo(registry, loginName);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<RegistryAccount> GetRegistryAccountWithHttpInfo(string registry, string loginName) =>
            Checked("GetRegistryAccount", _client.Send<RegistryAccount>("GET", "/registryAccounts/{registry}/{loginName}", GetRegistryAccountRequest(registry, loginName)));

        /// <inheritdoc/>
        public async Task<RegistryAccount> GetRegistryAccountAsync(string registry, string loginName, CancellationToken cancellationToken = default)
        {
            var response = await GetRegistryAccountWithHttpInfoAsync(registry, loginName, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<RegistryAccount>> GetRegistryAccountWithHttpInfoAsync(string registry, string loginName, CancellationToken cancellationToken = default) =>
            Checked("GetRegistryAccount", await _client.SendAsync<RegistryAccount>("GET", "/registryAccounts/{registry}/{loginName}", GetRegistryAccountRequest(registry, loginName), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseRegistryAccount GetRegistryAccountSparse(string registry, string loginName, IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields) =>
            GetRegistryAccountSparseWithHttpInfo(registry, loginName, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseRegistryAccount> GetRegistryAccountSparseWithHttpInfo(string registry, string loginName, IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields) =>
            Checked("GetRegistryAccountSparse", _client.Send<SparseRegistryAccount>("GET", "/registryAccounts/{registry}/{loginName}", GetRegistryAccountRequest(registry, loginName, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseRegistryAccount> GetRegistryAccountSparseAsync(string registry, string loginName, IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetRegistryAccountSparseWithHttpInfoAsync(registry, loginName, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseRegistryAccount>> GetRegistryAccountSparseWithHttpInfoAsync(string registry, string loginName, IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetRegistryAccountSparse", await _client.SendAsync<SparseRegistryAccount>("GET", "/registryAccounts/{registry}/{loginName}", GetRegistryAccountRequest(registry, loginName, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public RegistryAccount GetRegistryAccountCached(string registry, string loginName) =>
            Sync.Run(() => GetRegistryAccountCachedAsync(registry, loginName, CancellationToken.None));

        /// <inheritdoc/>
        public async Task<RegistryAccount> GetRegistryAccountCachedAsync(string registry, string loginName, CancellationToken cancellationToken = default)
        {
            // the base url first: one cache can serve clients of two environments with one customer handle
            var key = Caching.Key(_client.BaseUrl, _customer, "GetRegistryAccount", registry, loginName);
            if (Caching.Read<RegistryAccount>(await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false)) is { } cached)
            {
                return cached;
            }
            var result = await GetRegistryAccountAsync(registry, loginName, cancellationToken).ConfigureAwait(false);
            // the answer as text, so a caller changing the model it was handed cannot change the cache
            await _cache.SetAsync(key, Json.Serialize(result), TimeSpan.FromSeconds(86400), cancellationToken).ConfigureAwait(false);
            return result;
        }

        /// <summary>The request of InfoTld, which every variant of it sends.</summary>
        private RequestOptions InfoTldRequest(string tld)
        {
            if (tld == null) throw new ArgumentNullException(nameof(tld));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("tld", ClientUtils.ParameterToString(tld));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public TldInfo InfoTld(string tld)
        {
            var response = InfoTldWithHttpInfo(tld);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<TldInfo> InfoTldWithHttpInfo(string tld) =>
            Checked("InfoTld", _client.Send<TldInfo>("GET", "/tlds/{tld}/info", InfoTldRequest(tld)));

        /// <inheritdoc/>
        public async Task<TldInfo> InfoTldAsync(string tld, CancellationToken cancellationToken = default)
        {
            var response = await InfoTldWithHttpInfoAsync(tld, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<TldInfo>> InfoTldWithHttpInfoAsync(string tld, CancellationToken cancellationToken = default) =>
            Checked("InfoTld", await _client.SendAsync<TldInfo>("GET", "/tlds/{tld}/info", InfoTldRequest(tld), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public TldInfo InfoTldCached(string tld) =>
            Sync.Run(() => InfoTldCachedAsync(tld, CancellationToken.None));

        /// <inheritdoc/>
        public async Task<TldInfo> InfoTldCachedAsync(string tld, CancellationToken cancellationToken = default)
        {
            // the base url first: one cache can serve clients of two environments with one customer handle
            var key = Caching.Key(_client.BaseUrl, _customer, "InfoTld", tld);
            if (Caching.Read<TldInfo>(await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false)) is { } cached)
            {
                return cached;
            }
            var result = await InfoTldAsync(tld, cancellationToken).ConfigureAwait(false);
            // the answer as text, so a caller changing the model it was handed cannot change the cache
            await _cache.SetAsync(key, Json.Serialize(result), TimeSpan.FromSeconds(86400), cancellationToken).ConfigureAwait(false);
            return result;
        }

        /// <summary>The request of ListProviderDowntimeWindows, which every variant of it sends.</summary>
        private RequestOptions ListProviderDowntimeWindowsRequest(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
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
        public ProviderDowntimesList ListProviderDowntimeWindows(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListProviderDowntimeWindowsWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<ProviderDowntimesList> ListProviderDowntimeWindowsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListProviderDowntimeWindows", _client.Send<ProviderDowntimesList>("GET", "/providers/downtime", ListProviderDowntimeWindowsRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<ProviderDowntimesList> ListProviderDowntimeWindowsAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListProviderDowntimeWindowsWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<ProviderDowntimesList>> ListProviderDowntimeWindowsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListProviderDowntimeWindows", await _client.SendAsync<ProviderDowntimesList>("GET", "/providers/downtime", ListProviderDowntimeWindowsRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseProviderDowntimesList ListProviderDowntimeWindowsSparse(IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListProviderDowntimeWindowsSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseProviderDowntimesList> ListProviderDowntimeWindowsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListProviderDowntimeWindowsSparse", _client.Send<SparseProviderDowntimesList>("GET", "/providers/downtime", ListProviderDowntimeWindowsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseProviderDowntimesList> ListProviderDowntimeWindowsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListProviderDowntimeWindowsSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseProviderDowntimesList>> ListProviderDowntimeWindowsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListProviderDowntimeWindowsSparse", await _client.SendAsync<SparseProviderDowntimesList>("GET", "/providers/downtime", ListProviderDowntimeWindowsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountProviderDowntimeWindows(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListProviderDowntimeWindows", ListProviderDowntimeWindows(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountProviderDowntimeWindowsAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListProviderDowntimeWindows", (await ListProviderDowntimeWindowsAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<ProviderDowntimesList> ListProviderDowntimeWindowsPages(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListProviderDowntimeWindows(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<ProviderDowntimesList> ListProviderDowntimeWindowsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListProviderDowntimeWindowsAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<ProviderDowntime> ListProviderDowntimeWindowsAll(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListProviderDowntimeWindowsPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<ProviderDowntime> ListProviderDowntimeWindowsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListProviderDowntimeWindowsPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListProviderDowntimeWindows: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListProviderDowntimeWindowsExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order, string? q)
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
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/providers/downtime", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseProviderDowntime> ExportProviderDowntimeWindows(IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, string? q = default)
        {
            var request = ListProviderDowntimeWindowsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseProviderDowntime>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseProviderDowntime> ExportProviderDowntimeWindowsAsync(IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListProviderDowntimeWindowsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseProviderDowntime>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportProviderDowntimeWindowsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListProviderDowntimeWindowsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportProviderDowntimeWindowsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.ProviderDowntimeFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListProviderDowntimeWindowsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public ProviderDowntimesList ListProviderDowntimeWindowsCached(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Sync.Run(() => ListProviderDowntimeWindowsCachedAsync(filter, order, offset, limit, q, total, CancellationToken.None));

        /// <inheritdoc/>
        public async Task<ProviderDowntimesList> ListProviderDowntimeWindowsCachedAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderDowntimeWindowFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            // the base url first: one cache can serve clients of two environments with one customer handle
            var key = Caching.Key(_client.BaseUrl, _customer, "ListProviderDowntimeWindows", filter, order, offset, limit, q, total);
            if (Caching.Read<ProviderDowntimesList>(await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false)) is { } cached)
            {
                return cached;
            }
            var result = await ListProviderDowntimeWindowsAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            // the answer as text, so a caller changing the model it was handed cannot change the cache
            await _cache.SetAsync(key, Json.Serialize(result), TimeSpan.FromSeconds(1800), cancellationToken).ConfigureAwait(false);
            return result;
        }

        /// <summary>The request of ListProviders, which every variant of it sends.</summary>
        private RequestOptions ListProvidersRequest(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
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
        public ProvidersList ListProviders(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListProvidersWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<ProvidersList> ListProvidersWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListProviders", _client.Send<ProvidersList>("GET", "/providers", ListProvidersRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<ProvidersList> ListProvidersAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListProvidersWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<ProvidersList>> ListProvidersWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListProviders", await _client.SendAsync<ProvidersList>("GET", "/providers", ListProvidersRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseProvidersList ListProvidersSparse(IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListProvidersSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseProvidersList> ListProvidersSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListProvidersSparse", _client.Send<SparseProvidersList>("GET", "/providers", ListProvidersRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseProvidersList> ListProvidersSparseAsync(IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListProvidersSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseProvidersList>> ListProvidersSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListProvidersSparse", await _client.SendAsync<SparseProvidersList>("GET", "/providers", ListProvidersRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountProviders(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListProviders", ListProviders(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountProvidersAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListProviders", (await ListProvidersAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<ProvidersList> ListProvidersPages(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListProviders(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<ProvidersList> ListProvidersPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListProvidersAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<Registry> ListProvidersAll(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListProvidersPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<Registry> ListProvidersAllAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListProvidersPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListProviders: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListProvidersExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order, string? q)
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
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/providers", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseRegistry> ExportProviders(IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, string? q = default)
        {
            var request = ListProvidersExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseRegistry>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseRegistry> ExportProvidersAsync(IEnumerable<Field<RealtimeRegister.Model.RegistryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListProvidersExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseRegistry>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportProvidersTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.RegistryFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListProvidersExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportProvidersToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.RegistryFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListProvidersExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public ProvidersList ListProvidersCached(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Sync.Run(() => ListProvidersCachedAsync(filter, order, offset, limit, q, total, CancellationToken.None));

        /// <inheritdoc/>
        public async Task<ProvidersList> ListProvidersCachedAsync(IEnumerable<Filter<RealtimeRegister.Model.ProviderFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProviderFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            // the base url first: one cache can serve clients of two environments with one customer handle
            var key = Caching.Key(_client.BaseUrl, _customer, "ListProviders", filter, order, offset, limit, q, total);
            if (Caching.Read<ProvidersList>(await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false)) is { } cached)
            {
                return cached;
            }
            var result = await ListProvidersAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            // the answer as text, so a caller changing the model it was handed cannot change the cache
            await _cache.SetAsync(key, Json.Serialize(result), TimeSpan.FromSeconds(86400), cancellationToken).ConfigureAwait(false);
            return result;
        }

        /// <summary>The request of ListRegistryAccounts, which every variant of it sends.</summary>
        private RequestOptions ListRegistryAccountsRequest(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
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
        public RegistryAccountsList ListRegistryAccounts(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListRegistryAccountsWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<RegistryAccountsList> ListRegistryAccountsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListRegistryAccounts", _client.Send<RegistryAccountsList>("GET", "/registryAccounts", ListRegistryAccountsRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<RegistryAccountsList> ListRegistryAccountsAsync(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListRegistryAccountsWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<RegistryAccountsList>> ListRegistryAccountsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListRegistryAccounts", await _client.SendAsync<RegistryAccountsList>("GET", "/registryAccounts", ListRegistryAccountsRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseRegistryAccountsList ListRegistryAccountsSparse(IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListRegistryAccountsSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseRegistryAccountsList> ListRegistryAccountsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListRegistryAccountsSparse", _client.Send<SparseRegistryAccountsList>("GET", "/registryAccounts", ListRegistryAccountsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseRegistryAccountsList> ListRegistryAccountsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListRegistryAccountsSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseRegistryAccountsList>> ListRegistryAccountsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListRegistryAccountsSparse", await _client.SendAsync<SparseRegistryAccountsList>("GET", "/registryAccounts", ListRegistryAccountsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountRegistryAccounts(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListRegistryAccounts", ListRegistryAccounts(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountRegistryAccountsAsync(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListRegistryAccounts", (await ListRegistryAccountsAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<RegistryAccountsList> ListRegistryAccountsPages(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListRegistryAccounts(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<RegistryAccountsList> ListRegistryAccountsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListRegistryAccountsAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<RegistryAccount> ListRegistryAccountsAll(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListRegistryAccountsPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<RegistryAccount> ListRegistryAccountsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListRegistryAccountsPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListRegistryAccounts: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListRegistryAccountsExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order, string? q)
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
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/registryAccounts", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseRegistryAccount> ExportRegistryAccounts(IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, string? q = default)
        {
            var request = ListRegistryAccountsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseRegistryAccount>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseRegistryAccount> ExportRegistryAccountsAsync(IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListRegistryAccountsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseRegistryAccount>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportRegistryAccountsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListRegistryAccountsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportRegistryAccountsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.RegistryAccountFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListRegistryAccountsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public RegistryAccountsList ListRegistryAccountsCached(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Sync.Run(() => ListRegistryAccountsCachedAsync(filter, order, offset, limit, q, total, CancellationToken.None));

        /// <inheritdoc/>
        public async Task<RegistryAccountsList> ListRegistryAccountsCachedAsync(IEnumerable<Filter<RealtimeRegister.Model.RegistryAccountFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.RegistryAccountFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            // the base url first: one cache can serve clients of two environments with one customer handle
            var key = Caching.Key(_client.BaseUrl, _customer, "ListRegistryAccounts", filter, order, offset, limit, q, total);
            if (Caching.Read<RegistryAccountsList>(await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false)) is { } cached)
            {
                return cached;
            }
            var result = await ListRegistryAccountsAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            // the answer as text, so a caller changing the model it was handed cannot change the cache
            await _cache.SetAsync(key, Json.Serialize(result), TimeSpan.FromSeconds(86400), cancellationToken).ConfigureAwait(false);
            return result;
        }
    }
}
