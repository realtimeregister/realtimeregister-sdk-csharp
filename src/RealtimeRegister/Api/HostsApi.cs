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
    /// The Hosts operations: <c>client.Hosts</c>.
    /// </summary>
    public interface IHostsApi
    {
        /// <summary>
        /// Create a host
        /// </summary>
        /// <remarks>
        /// Used to create a host
        /// </remarks>
        /// <param name="hostName">The host name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/createHost/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse CreateHost(string hostName, CreateHostCommand command);

        /// <summary>
        /// Create a host
        /// </summary>
        /// <remarks>
        /// Used to create a host
        /// </remarks>
        /// <param name="hostName">The host name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/createHost/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> CreateHostWithHttpInfo(string hostName, CreateHostCommand command);

        /// <summary>
        /// Create a host
        /// </summary>
        /// <remarks>
        /// Used to create a host
        /// </remarks>
        /// <param name="hostName">The host name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/createHost/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> CreateHostAsync(string hostName, CreateHostCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a host
        /// </summary>
        /// <remarks>
        /// Used to create a host
        /// </remarks>
        /// <param name="hostName">The host name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/createHost/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> CreateHostWithHttpInfoAsync(string hostName, CreateHostCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete host
        /// </summary>
        /// <remarks>
        /// Used to delete a host
        /// </remarks>
        /// <param name="hostName">The host name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/deleteHost/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse DeleteHost(string hostName);

        /// <summary>
        /// Delete host
        /// </summary>
        /// <remarks>
        /// Used to delete a host
        /// </remarks>
        /// <param name="hostName">The host name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/deleteHost/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> DeleteHostWithHttpInfo(string hostName);

        /// <summary>
        /// Delete host
        /// </summary>
        /// <remarks>
        /// Used to delete a host
        /// </remarks>
        /// <param name="hostName">The host name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/deleteHost/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> DeleteHostAsync(string hostName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete host
        /// </summary>
        /// <remarks>
        /// Used to delete a host
        /// </remarks>
        /// <param name="hostName">The host name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/deleteHost/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> DeleteHostWithHttpInfoAsync(string hostName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get host
        /// </summary>
        /// <remarks>
        /// Used to get a host
        /// </remarks>
        /// <param name="hostName">The host name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/getHost/">API reference</seealso>
        /// <returns>The answer.</returns>
        Host GetHost(string hostName);

        /// <summary>
        /// Get host
        /// </summary>
        /// <remarks>
        /// Used to get a host
        /// </remarks>
        /// <param name="hostName">The host name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/getHost/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<Host> GetHostWithHttpInfo(string hostName);

        /// <summary>
        /// Get host
        /// </summary>
        /// <remarks>
        /// Used to get a host
        /// </remarks>
        /// <param name="hostName">The host name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/getHost/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<Host> GetHostAsync(string hostName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get host
        /// </summary>
        /// <remarks>
        /// Used to get a host
        /// </remarks>
        /// <param name="hostName">The host name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/getHost/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<Host>> GetHostWithHttpInfoAsync(string hostName, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetHost with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseHost"/>,
        /// whose properties are all optional, where GetHost answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.HostFields"/>; at least one.</param>
        /// <param name="hostName">The host name</param>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/getHost/">API reference</seealso>
        SparseHost GetHostSparse(string hostName, IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields);

        /// <summary>GetHostSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="hostName">The host name</param>
        ApiResponse<SparseHost> GetHostSparseWithHttpInfo(string hostName, IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields);

        /// <summary>GetHostSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="hostName">The host name</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseHost> GetHostSparseAsync(string hostName, IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetHostSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="hostName">The host name</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseHost>> GetHostSparseWithHttpInfoAsync(string hostName, IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// List hosts
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search hosts.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>hostName</term><description>String, ✓</description></item><item><term>domain</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.HostFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.HostOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/listHosts/">API reference</seealso>
        /// <returns>The answer.</returns>
        HostsList ListHosts(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List hosts
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search hosts.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>hostName</term><description>String, ✓</description></item><item><term>domain</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.HostFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.HostOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/listHosts/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<HostsList> ListHostsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List hosts
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search hosts.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>hostName</term><description>String, ✓</description></item><item><term>domain</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.HostFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.HostOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/listHosts/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<HostsList> ListHostsAsync(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List hosts
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search hosts.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>hostName</term><description>String, ✓</description></item><item><term>domain</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.HostFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.HostOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/listHosts/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<HostsList>> ListHostsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListHosts with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseHostsList"/>,
        /// whose properties are all optional, where ListHosts answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.HostFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.HostFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.HostOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/listHosts/">API reference</seealso>
        SparseHostsList ListHostsSparse(IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListHostsSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.HostFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.HostOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseHostsList> ListHostsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListHostsSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.HostFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.HostOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseHostsList> ListHostsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListHostsSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.HostFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.HostOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseHostsList>> ListHostsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListHosts matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountHosts(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, string? q = default);

        /// <summary>CountHosts, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountHostsAsync(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListHosts, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportHosts, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<HostsList> ListHostsPages(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListHostsPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<HostsList> ListHostsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListHosts, read a page at a time as they are needed: the
        /// entities of ListHostsPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<Host> ListHostsAll(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListHostsAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<Host> ListHostsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListHosts matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseHost"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseHost> ExportHosts(IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, string? q = default);

        /// <summary>ExportHosts, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseHost> ExportHostsAsync(IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportHosts written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportHosts does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportHostsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.HostFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, string? q = default);

        /// <summary>ExportHostsTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportHostsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.HostFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update host
        /// </summary>
        /// <remarks>
        /// Used to update a host.
        /// </remarks>
        /// <param name="hostName">The host name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/updateHost/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse UpdateHost(string hostName, UpdateHostCommand command);

        /// <summary>
        /// Update host
        /// </summary>
        /// <remarks>
        /// Used to update a host.
        /// </remarks>
        /// <param name="hostName">The host name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/updateHost/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> UpdateHostWithHttpInfo(string hostName, UpdateHostCommand command);

        /// <summary>
        /// Update host
        /// </summary>
        /// <remarks>
        /// Used to update a host.
        /// </remarks>
        /// <param name="hostName">The host name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/updateHost/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> UpdateHostAsync(string hostName, UpdateHostCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update host
        /// </summary>
        /// <remarks>
        /// Used to update a host.
        /// </remarks>
        /// <param name="hostName">The host name</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/hosts/updateHost/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> UpdateHostWithHttpInfoAsync(string hostName, UpdateHostCommand command, CancellationToken cancellationToken = default);

    }

    internal sealed class HostsApi : IHostsApi
    {
        private readonly ApiClient _client;
        private readonly string? _customer;
        private readonly ICacheProvider _cache;

        internal HostsApi(ApiClient client, string? customer, ICacheProvider cache)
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

        /// <summary>The request of CreateHost, which every variant of it sends.</summary>
        private RequestOptions CreateHostRequest(string hostName, CreateHostCommand command)
        {
            if (hostName == null) throw new ArgumentNullException(nameof(hostName));
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("hostName", ClientUtils.ParameterToString(hostName));
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse CreateHost(string hostName, CreateHostCommand command)
        {
            var response = CreateHostWithHttpInfo(hostName, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> CreateHostWithHttpInfo(string hostName, CreateHostCommand command) =>
            Checked("CreateHost", _client.Send<object>("POST", "/hosts/{hostName}", CreateHostRequest(hostName, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> CreateHostAsync(string hostName, CreateHostCommand command, CancellationToken cancellationToken = default)
        {
            var response = await CreateHostWithHttpInfoAsync(hostName, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> CreateHostWithHttpInfoAsync(string hostName, CreateHostCommand command, CancellationToken cancellationToken = default) =>
            Checked("CreateHost", await _client.SendAsync<object>("POST", "/hosts/{hostName}", CreateHostRequest(hostName, command), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of DeleteHost, which every variant of it sends.</summary>
        private RequestOptions DeleteHostRequest(string hostName)
        {
            if (hostName == null) throw new ArgumentNullException(nameof(hostName));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("hostName", ClientUtils.ParameterToString(hostName));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse DeleteHost(string hostName)
        {
            var response = DeleteHostWithHttpInfo(hostName);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> DeleteHostWithHttpInfo(string hostName) =>
            Checked("DeleteHost", _client.Send<object>("DELETE", "/hosts/{hostName}", DeleteHostRequest(hostName)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> DeleteHostAsync(string hostName, CancellationToken cancellationToken = default)
        {
            var response = await DeleteHostWithHttpInfoAsync(hostName, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> DeleteHostWithHttpInfoAsync(string hostName, CancellationToken cancellationToken = default) =>
            Checked("DeleteHost", await _client.SendAsync<object>("DELETE", "/hosts/{hostName}", DeleteHostRequest(hostName), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetHost, which every variant of it sends.</summary>
        private RequestOptions GetHostRequest(string hostName, string? fields = null)
        {
            if (hostName == null) throw new ArgumentNullException(nameof(hostName));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("hostName", ClientUtils.ParameterToString(hostName));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public Host GetHost(string hostName)
        {
            var response = GetHostWithHttpInfo(hostName);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<Host> GetHostWithHttpInfo(string hostName) =>
            Checked("GetHost", _client.Send<Host>("GET", "/hosts/{hostName}", GetHostRequest(hostName)));

        /// <inheritdoc/>
        public async Task<Host> GetHostAsync(string hostName, CancellationToken cancellationToken = default)
        {
            var response = await GetHostWithHttpInfoAsync(hostName, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<Host>> GetHostWithHttpInfoAsync(string hostName, CancellationToken cancellationToken = default) =>
            Checked("GetHost", await _client.SendAsync<Host>("GET", "/hosts/{hostName}", GetHostRequest(hostName), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseHost GetHostSparse(string hostName, IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields) =>
            GetHostSparseWithHttpInfo(hostName, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseHost> GetHostSparseWithHttpInfo(string hostName, IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields) =>
            Checked("GetHostSparse", _client.Send<SparseHost>("GET", "/hosts/{hostName}", GetHostRequest(hostName, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseHost> GetHostSparseAsync(string hostName, IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetHostSparseWithHttpInfoAsync(hostName, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseHost>> GetHostSparseWithHttpInfoAsync(string hostName, IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetHostSparse", await _client.SendAsync<SparseHost>("GET", "/hosts/{hostName}", GetHostRequest(hostName, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of ListHosts, which every variant of it sends.</summary>
        private RequestOptions ListHostsRequest(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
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
        public HostsList ListHosts(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListHostsWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<HostsList> ListHostsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListHosts", _client.Send<HostsList>("GET", "/hosts", ListHostsRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<HostsList> ListHostsAsync(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListHostsWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<HostsList>> ListHostsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListHosts", await _client.SendAsync<HostsList>("GET", "/hosts", ListHostsRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseHostsList ListHostsSparse(IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListHostsSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseHostsList> ListHostsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListHostsSparse", _client.Send<SparseHostsList>("GET", "/hosts", ListHostsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseHostsList> ListHostsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListHostsSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseHostsList>> ListHostsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListHostsSparse", await _client.SendAsync<SparseHostsList>("GET", "/hosts", ListHostsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountHosts(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListHosts", ListHosts(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountHostsAsync(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListHosts", (await ListHostsAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<HostsList> ListHostsPages(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListHosts(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<HostsList> ListHostsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListHostsAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<Host> ListHostsAll(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListHostsPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<Host> ListHostsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListHostsPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListHosts: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListHostsExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order, string? q)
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
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/hosts", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseHost> ExportHosts(IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, string? q = default)
        {
            var request = ListHostsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseHost>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseHost> ExportHostsAsync(IEnumerable<Field<RealtimeRegister.Model.HostFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListHostsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseHost>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportHostsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.HostFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListHostsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportHostsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.HostFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.HostFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.HostFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListHostsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>The request of UpdateHost, which every variant of it sends.</summary>
        private RequestOptions UpdateHostRequest(string hostName, UpdateHostCommand command)
        {
            if (hostName == null) throw new ArgumentNullException(nameof(hostName));
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("hostName", ClientUtils.ParameterToString(hostName));
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse UpdateHost(string hostName, UpdateHostCommand command)
        {
            var response = UpdateHostWithHttpInfo(hostName, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> UpdateHostWithHttpInfo(string hostName, UpdateHostCommand command) =>
            Checked("UpdateHost", _client.Send<object>("POST", "/hosts/{hostName}/update", UpdateHostRequest(hostName, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> UpdateHostAsync(string hostName, UpdateHostCommand command, CancellationToken cancellationToken = default)
        {
            var response = await UpdateHostWithHttpInfoAsync(hostName, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> UpdateHostWithHttpInfoAsync(string hostName, UpdateHostCommand command, CancellationToken cancellationToken = default) =>
            Checked("UpdateHost", await _client.SendAsync<object>("POST", "/hosts/{hostName}/update", UpdateHostRequest(hostName, command), cancellationToken).ConfigureAwait(false));
    }
}
