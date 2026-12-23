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
    /// The Acme operations: <c>client.Acme</c>.
    /// </summary>
    public interface IAcmeApi
    {
        /// <summary>
        /// Create ACME Subscription
        /// </summary>
        /// <remarks>
        /// Used to create an ACME subscription
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/createAcmeSubscription/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        ProcessResponse<AcmeCredentials> CreateAcmeSubscription(CreateACMESubscriptionCommand command);

        /// <summary>
        /// Create ACME Subscription
        /// </summary>
        /// <remarks>
        /// Used to create an ACME subscription
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/createAcmeSubscription/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<AcmeCredentials> CreateAcmeSubscriptionWithHttpInfo(CreateACMESubscriptionCommand command);

        /// <summary>
        /// Create ACME Subscription
        /// </summary>
        /// <remarks>
        /// Used to create an ACME subscription
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/createAcmeSubscription/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        Task<ProcessResponse<AcmeCredentials>> CreateAcmeSubscriptionAsync(CreateACMESubscriptionCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create ACME Subscription
        /// </summary>
        /// <remarks>
        /// Used to create an ACME subscription
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/createAcmeSubscription/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<AcmeCredentials>> CreateAcmeSubscriptionWithHttpInfoAsync(CreateACMESubscriptionCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// What CreateAcmeSubscription would cost, without carrying it out: the same request, which the
        /// api prices instead of executing.
        /// </summary>
        /// <param name="command"></param>
        QuoteResponse CreateAcmeSubscriptionAsQuote(CreateACMESubscriptionCommand command);

        /// <summary>CreateAcmeSubscriptionAsQuote, with the response's status and headers.</summary>
        /// <param name="command"></param>
        ApiResponse<QuoteResponse> CreateAcmeSubscriptionAsQuoteWithHttpInfo(CreateACMESubscriptionCommand command);

        /// <summary>CreateAcmeSubscriptionAsQuote, asynchronously.</summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<QuoteResponse> CreateAcmeSubscriptionAsQuoteAsync(CreateACMESubscriptionCommand command, CancellationToken cancellationToken = default);

        /// <summary>CreateAcmeSubscriptionAsQuoteWithHttpInfo, asynchronously.</summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<QuoteResponse>> CreateAcmeSubscriptionAsQuoteWithHttpInfoAsync(CreateACMESubscriptionCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete ACME Subscription
        /// </summary>
        /// <remarks>
        /// Used to delete an ACME subscription
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/deleteAcmeSubscription/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse DeleteAcmeSubscription(long acmeSubscriptionId);

        /// <summary>
        /// Delete ACME Subscription
        /// </summary>
        /// <remarks>
        /// Used to delete an ACME subscription
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/deleteAcmeSubscription/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> DeleteAcmeSubscriptionWithHttpInfo(long acmeSubscriptionId);

        /// <summary>
        /// Delete ACME Subscription
        /// </summary>
        /// <remarks>
        /// Used to delete an ACME subscription
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/deleteAcmeSubscription/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> DeleteAcmeSubscriptionAsync(long acmeSubscriptionId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete ACME Subscription
        /// </summary>
        /// <remarks>
        /// Used to delete an ACME subscription
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/deleteAcmeSubscription/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> DeleteAcmeSubscriptionWithHttpInfoAsync(long acmeSubscriptionId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get
        /// </summary>
        /// <remarks>
        /// Used to get information about an ACME subscription
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/getAcmeSubscription/">API reference</seealso>
        /// <returns>The answer.</returns>
        AcmeSubscription GetAcmeSubscription(long acmeSubscriptionId);

        /// <summary>
        /// Get
        /// </summary>
        /// <remarks>
        /// Used to get information about an ACME subscription
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/getAcmeSubscription/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<AcmeSubscription> GetAcmeSubscriptionWithHttpInfo(long acmeSubscriptionId);

        /// <summary>
        /// Get
        /// </summary>
        /// <remarks>
        /// Used to get information about an ACME subscription
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/getAcmeSubscription/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<AcmeSubscription> GetAcmeSubscriptionAsync(long acmeSubscriptionId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get
        /// </summary>
        /// <remarks>
        /// Used to get information about an ACME subscription
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/getAcmeSubscription/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<AcmeSubscription>> GetAcmeSubscriptionWithHttpInfoAsync(long acmeSubscriptionId, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetAcmeSubscription with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseAcmeSubscription"/>,
        /// whose properties are all optional, where GetAcmeSubscription answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.AcmeSubscriptionFields"/>; at least one.</param>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/getAcmeSubscription/">API reference</seealso>
        SparseAcmeSubscription GetAcmeSubscriptionSparse(long acmeSubscriptionId, IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields);

        /// <summary>GetAcmeSubscriptionSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        ApiResponse<SparseAcmeSubscription> GetAcmeSubscriptionSparseWithHttpInfo(long acmeSubscriptionId, IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields);

        /// <summary>GetAcmeSubscriptionSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseAcmeSubscription> GetAcmeSubscriptionSparseAsync(long acmeSubscriptionId, IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetAcmeSubscriptionSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseAcmeSubscription>> GetAcmeSubscriptionSparseWithHttpInfoAsync(long acmeSubscriptionId, IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// List ACME Subscriptions
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search ACME subscriptions.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>domainNames</term><description>List &lt;String&gt;</description></item><item><term>product</term><description>String, ✓</description></item><item><term>organization</term><description>String, ✓</description></item><item><term>postalCode</term><description>String, ✓</description></item><item><term>city</term><description>String, ✓</description></item><item><term>state</term><description>String, ✓</description></item><item><term>address</term><description>String, ✓</description></item><item><term>status</term><description>Enum, ✓</description></item><item><term>country</term><description>String, ✓</description></item><item><term>expiryDate</term><description>Timestamp, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>period</term><description>Integer, ✓</description></item><item><term>directoryUrl</term><description>String, ✓</description></item><item><term>autoRenew</term><description>Boolean, ✓</description></item><item><term>orgValidUntil</term><description>Timestamp, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.AcmeSubscriptionFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.AcmeSubscriptionOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/listAcmeSubscriptions/">API reference</seealso>
        /// <returns>The answer.</returns>
        AcmeSubscriptionsList ListAcmeSubscriptions(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List ACME Subscriptions
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search ACME subscriptions.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>domainNames</term><description>List &lt;String&gt;</description></item><item><term>product</term><description>String, ✓</description></item><item><term>organization</term><description>String, ✓</description></item><item><term>postalCode</term><description>String, ✓</description></item><item><term>city</term><description>String, ✓</description></item><item><term>state</term><description>String, ✓</description></item><item><term>address</term><description>String, ✓</description></item><item><term>status</term><description>Enum, ✓</description></item><item><term>country</term><description>String, ✓</description></item><item><term>expiryDate</term><description>Timestamp, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>period</term><description>Integer, ✓</description></item><item><term>directoryUrl</term><description>String, ✓</description></item><item><term>autoRenew</term><description>Boolean, ✓</description></item><item><term>orgValidUntil</term><description>Timestamp, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.AcmeSubscriptionFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.AcmeSubscriptionOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/listAcmeSubscriptions/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<AcmeSubscriptionsList> ListAcmeSubscriptionsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List ACME Subscriptions
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search ACME subscriptions.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>domainNames</term><description>List &lt;String&gt;</description></item><item><term>product</term><description>String, ✓</description></item><item><term>organization</term><description>String, ✓</description></item><item><term>postalCode</term><description>String, ✓</description></item><item><term>city</term><description>String, ✓</description></item><item><term>state</term><description>String, ✓</description></item><item><term>address</term><description>String, ✓</description></item><item><term>status</term><description>Enum, ✓</description></item><item><term>country</term><description>String, ✓</description></item><item><term>expiryDate</term><description>Timestamp, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>period</term><description>Integer, ✓</description></item><item><term>directoryUrl</term><description>String, ✓</description></item><item><term>autoRenew</term><description>Boolean, ✓</description></item><item><term>orgValidUntil</term><description>Timestamp, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.AcmeSubscriptionFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.AcmeSubscriptionOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/listAcmeSubscriptions/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<AcmeSubscriptionsList> ListAcmeSubscriptionsAsync(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List ACME Subscriptions
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search ACME subscriptions.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>domainNames</term><description>List &lt;String&gt;</description></item><item><term>product</term><description>String, ✓</description></item><item><term>organization</term><description>String, ✓</description></item><item><term>postalCode</term><description>String, ✓</description></item><item><term>city</term><description>String, ✓</description></item><item><term>state</term><description>String, ✓</description></item><item><term>address</term><description>String, ✓</description></item><item><term>status</term><description>Enum, ✓</description></item><item><term>country</term><description>String, ✓</description></item><item><term>expiryDate</term><description>Timestamp, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>period</term><description>Integer, ✓</description></item><item><term>directoryUrl</term><description>String, ✓</description></item><item><term>autoRenew</term><description>Boolean, ✓</description></item><item><term>orgValidUntil</term><description>Timestamp, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.AcmeSubscriptionFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.AcmeSubscriptionOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/listAcmeSubscriptions/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<AcmeSubscriptionsList>> ListAcmeSubscriptionsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListAcmeSubscriptions with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseAcmeSubscriptionsList"/>,
        /// whose properties are all optional, where ListAcmeSubscriptions answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.AcmeSubscriptionFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.AcmeSubscriptionFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.AcmeSubscriptionOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/listAcmeSubscriptions/">API reference</seealso>
        SparseAcmeSubscriptionsList ListAcmeSubscriptionsSparse(IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListAcmeSubscriptionsSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.AcmeSubscriptionFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.AcmeSubscriptionOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseAcmeSubscriptionsList> ListAcmeSubscriptionsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListAcmeSubscriptionsSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.AcmeSubscriptionFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.AcmeSubscriptionOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseAcmeSubscriptionsList> ListAcmeSubscriptionsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListAcmeSubscriptionsSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.AcmeSubscriptionFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.AcmeSubscriptionOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseAcmeSubscriptionsList>> ListAcmeSubscriptionsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListAcmeSubscriptions matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountAcmeSubscriptions(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, string? q = default);

        /// <summary>CountAcmeSubscriptions, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountAcmeSubscriptionsAsync(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListAcmeSubscriptions, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportAcmeSubscriptions, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<AcmeSubscriptionsList> ListAcmeSubscriptionsPages(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListAcmeSubscriptionsPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<AcmeSubscriptionsList> ListAcmeSubscriptionsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListAcmeSubscriptions, read a page at a time as they are needed: the
        /// entities of ListAcmeSubscriptionsPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<AcmeSubscription> ListAcmeSubscriptionsAll(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListAcmeSubscriptionsAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<AcmeSubscription> ListAcmeSubscriptionsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListAcmeSubscriptions matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseAcmeSubscription"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseAcmeSubscription> ExportAcmeSubscriptions(IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, string? q = default);

        /// <summary>ExportAcmeSubscriptions, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseAcmeSubscription> ExportAcmeSubscriptionsAsync(IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportAcmeSubscriptions written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportAcmeSubscriptions does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportAcmeSubscriptionsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, string? q = default);

        /// <summary>ExportAcmeSubscriptionsTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportAcmeSubscriptionsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Recreate/Get ACME credentials
        /// </summary>
        /// <remarks>
        /// Used to retrieve ACME subscription credentials for the subscription in case they are lost. For Sectigo the existing credentials are returned, for other brands new credentials are created and the old are invalidated.
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/recreateAcmeCredentials/">API reference</seealso>
        /// <returns>The answer.</returns>
        AcmeCredentials RecreateAcmeCredentials(long acmeSubscriptionId);

        /// <summary>
        /// Recreate/Get ACME credentials
        /// </summary>
        /// <remarks>
        /// Used to retrieve ACME subscription credentials for the subscription in case they are lost. For Sectigo the existing credentials are returned, for other brands new credentials are created and the old are invalidated.
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/recreateAcmeCredentials/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<AcmeCredentials> RecreateAcmeCredentialsWithHttpInfo(long acmeSubscriptionId);

        /// <summary>
        /// Recreate/Get ACME credentials
        /// </summary>
        /// <remarks>
        /// Used to retrieve ACME subscription credentials for the subscription in case they are lost. For Sectigo the existing credentials are returned, for other brands new credentials are created and the old are invalidated.
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/recreateAcmeCredentials/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<AcmeCredentials> RecreateAcmeCredentialsAsync(long acmeSubscriptionId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Recreate/Get ACME credentials
        /// </summary>
        /// <remarks>
        /// Used to retrieve ACME subscription credentials for the subscription in case they are lost. For Sectigo the existing credentials are returned, for other brands new credentials are created and the old are invalidated.
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/recreateAcmeCredentials/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<AcmeCredentials>> RecreateAcmeCredentialsWithHttpInfoAsync(long acmeSubscriptionId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Renew ACME Subscription
        /// </summary>
        /// <remarks>
        /// Used to renew an ACME subscription
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/renewAcmeSubscription/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse RenewAcmeSubscription(long acmeSubscriptionId, RenewACMESubscriptionCommand command);

        /// <summary>
        /// Renew ACME Subscription
        /// </summary>
        /// <remarks>
        /// Used to renew an ACME subscription
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/renewAcmeSubscription/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> RenewAcmeSubscriptionWithHttpInfo(long acmeSubscriptionId, RenewACMESubscriptionCommand command);

        /// <summary>
        /// Renew ACME Subscription
        /// </summary>
        /// <remarks>
        /// Used to renew an ACME subscription
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/renewAcmeSubscription/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> RenewAcmeSubscriptionAsync(long acmeSubscriptionId, RenewACMESubscriptionCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Renew ACME Subscription
        /// </summary>
        /// <remarks>
        /// Used to renew an ACME subscription
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/renewAcmeSubscription/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> RenewAcmeSubscriptionWithHttpInfoAsync(long acmeSubscriptionId, RenewACMESubscriptionCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// What RenewAcmeSubscription would cost, without carrying it out: the same request, which the
        /// api prices instead of executing.
        /// </summary>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <param name="command"></param>
        QuoteResponse RenewAcmeSubscriptionAsQuote(long acmeSubscriptionId, RenewACMESubscriptionCommand command);

        /// <summary>RenewAcmeSubscriptionAsQuote, with the response's status and headers.</summary>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <param name="command"></param>
        ApiResponse<QuoteResponse> RenewAcmeSubscriptionAsQuoteWithHttpInfo(long acmeSubscriptionId, RenewACMESubscriptionCommand command);

        /// <summary>RenewAcmeSubscriptionAsQuote, asynchronously.</summary>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<QuoteResponse> RenewAcmeSubscriptionAsQuoteAsync(long acmeSubscriptionId, RenewACMESubscriptionCommand command, CancellationToken cancellationToken = default);

        /// <summary>RenewAcmeSubscriptionAsQuoteWithHttpInfo, asynchronously.</summary>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<QuoteResponse>> RenewAcmeSubscriptionAsQuoteWithHttpInfoAsync(long acmeSubscriptionId, RenewACMESubscriptionCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update ACME Subscription
        /// </summary>
        /// <remarks>
        /// Used to update an ACME subscription
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/updateAcmeSubscription/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse UpdateAcmeSubscription(long acmeSubscriptionId, UpdateACMESubscriptionCommand command);

        /// <summary>
        /// Update ACME Subscription
        /// </summary>
        /// <remarks>
        /// Used to update an ACME subscription
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/updateAcmeSubscription/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> UpdateAcmeSubscriptionWithHttpInfo(long acmeSubscriptionId, UpdateACMESubscriptionCommand command);

        /// <summary>
        /// Update ACME Subscription
        /// </summary>
        /// <remarks>
        /// Used to update an ACME subscription
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/updateAcmeSubscription/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> UpdateAcmeSubscriptionAsync(long acmeSubscriptionId, UpdateACMESubscriptionCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update ACME Subscription
        /// </summary>
        /// <remarks>
        /// Used to update an ACME subscription
        /// </remarks>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/acme/updateAcmeSubscription/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> UpdateAcmeSubscriptionWithHttpInfoAsync(long acmeSubscriptionId, UpdateACMESubscriptionCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// What UpdateAcmeSubscription would cost, without carrying it out: the same request, which the
        /// api prices instead of executing.
        /// </summary>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <param name="command"></param>
        QuoteResponse UpdateAcmeSubscriptionAsQuote(long acmeSubscriptionId, UpdateACMESubscriptionCommand command);

        /// <summary>UpdateAcmeSubscriptionAsQuote, with the response's status and headers.</summary>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <param name="command"></param>
        ApiResponse<QuoteResponse> UpdateAcmeSubscriptionAsQuoteWithHttpInfo(long acmeSubscriptionId, UpdateACMESubscriptionCommand command);

        /// <summary>UpdateAcmeSubscriptionAsQuote, asynchronously.</summary>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<QuoteResponse> UpdateAcmeSubscriptionAsQuoteAsync(long acmeSubscriptionId, UpdateACMESubscriptionCommand command, CancellationToken cancellationToken = default);

        /// <summary>UpdateAcmeSubscriptionAsQuoteWithHttpInfo, asynchronously.</summary>
        /// <param name="acmeSubscriptionId">The ID of the ACME subscription</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<QuoteResponse>> UpdateAcmeSubscriptionAsQuoteWithHttpInfoAsync(long acmeSubscriptionId, UpdateACMESubscriptionCommand command, CancellationToken cancellationToken = default);

    }

    internal sealed class AcmeApi : IAcmeApi
    {
        private readonly ApiClient _client;
        private readonly string? _customer;
        private readonly ICacheProvider _cache;

        internal AcmeApi(ApiClient client, string? customer, ICacheProvider cache)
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

        /// <summary>The request of CreateAcmeSubscription, which every variant of it sends.</summary>
        private RequestOptions CreateAcmeSubscriptionRequest(CreateACMESubscriptionCommand command, bool quote = false)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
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
        public ProcessResponse<AcmeCredentials> CreateAcmeSubscription(CreateACMESubscriptionCommand command)
        {
            var response = CreateAcmeSubscriptionWithHttpInfo(command);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public ApiResponse<AcmeCredentials> CreateAcmeSubscriptionWithHttpInfo(CreateACMESubscriptionCommand command) =>
            Checked("CreateAcmeSubscription", _client.Send<AcmeCredentials>("POST", "/ssl/acme", CreateAcmeSubscriptionRequest(command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse<AcmeCredentials>> CreateAcmeSubscriptionAsync(CreateACMESubscriptionCommand command, CancellationToken cancellationToken = default)
        {
            var response = await CreateAcmeSubscriptionWithHttpInfoAsync(command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<AcmeCredentials>> CreateAcmeSubscriptionWithHttpInfoAsync(CreateACMESubscriptionCommand command, CancellationToken cancellationToken = default) =>
            Checked("CreateAcmeSubscription", await _client.SendAsync<AcmeCredentials>("POST", "/ssl/acme", CreateAcmeSubscriptionRequest(command), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public QuoteResponse CreateAcmeSubscriptionAsQuote(CreateACMESubscriptionCommand command) =>
            CreateAcmeSubscriptionAsQuoteWithHttpInfo(command).Data;

        /// <inheritdoc/>
        public ApiResponse<QuoteResponse> CreateAcmeSubscriptionAsQuoteWithHttpInfo(CreateACMESubscriptionCommand command) =>
            Checked("CreateAcmeSubscriptionAsQuote", _client.Send<QuoteResponse>("POST", "/ssl/acme", CreateAcmeSubscriptionRequest(command, quote: true)));

        /// <inheritdoc/>
        public async Task<QuoteResponse> CreateAcmeSubscriptionAsQuoteAsync(CreateACMESubscriptionCommand command, CancellationToken cancellationToken = default) =>
            (await CreateAcmeSubscriptionAsQuoteWithHttpInfoAsync(command, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<QuoteResponse>> CreateAcmeSubscriptionAsQuoteWithHttpInfoAsync(CreateACMESubscriptionCommand command, CancellationToken cancellationToken = default) =>
            Checked("CreateAcmeSubscriptionAsQuote", await _client.SendAsync<QuoteResponse>("POST", "/ssl/acme", CreateAcmeSubscriptionRequest(command, quote: true), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of DeleteAcmeSubscription, which every variant of it sends.</summary>
        private RequestOptions DeleteAcmeSubscriptionRequest(long acmeSubscriptionId)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("acmeSubscriptionId", ClientUtils.ParameterToString(acmeSubscriptionId));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse DeleteAcmeSubscription(long acmeSubscriptionId)
        {
            var response = DeleteAcmeSubscriptionWithHttpInfo(acmeSubscriptionId);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> DeleteAcmeSubscriptionWithHttpInfo(long acmeSubscriptionId) =>
            Checked("DeleteAcmeSubscription", _client.Send<object>("DELETE", "/ssl/acme/{acmeSubscriptionId}", DeleteAcmeSubscriptionRequest(acmeSubscriptionId)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> DeleteAcmeSubscriptionAsync(long acmeSubscriptionId, CancellationToken cancellationToken = default)
        {
            var response = await DeleteAcmeSubscriptionWithHttpInfoAsync(acmeSubscriptionId, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> DeleteAcmeSubscriptionWithHttpInfoAsync(long acmeSubscriptionId, CancellationToken cancellationToken = default) =>
            Checked("DeleteAcmeSubscription", await _client.SendAsync<object>("DELETE", "/ssl/acme/{acmeSubscriptionId}", DeleteAcmeSubscriptionRequest(acmeSubscriptionId), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetAcmeSubscription, which every variant of it sends.</summary>
        private RequestOptions GetAcmeSubscriptionRequest(long acmeSubscriptionId, string? fields = null)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("acmeSubscriptionId", ClientUtils.ParameterToString(acmeSubscriptionId));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public AcmeSubscription GetAcmeSubscription(long acmeSubscriptionId)
        {
            var response = GetAcmeSubscriptionWithHttpInfo(acmeSubscriptionId);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<AcmeSubscription> GetAcmeSubscriptionWithHttpInfo(long acmeSubscriptionId) =>
            Checked("GetAcmeSubscription", _client.Send<AcmeSubscription>("GET", "/ssl/acme/{acmeSubscriptionId}", GetAcmeSubscriptionRequest(acmeSubscriptionId)));

        /// <inheritdoc/>
        public async Task<AcmeSubscription> GetAcmeSubscriptionAsync(long acmeSubscriptionId, CancellationToken cancellationToken = default)
        {
            var response = await GetAcmeSubscriptionWithHttpInfoAsync(acmeSubscriptionId, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<AcmeSubscription>> GetAcmeSubscriptionWithHttpInfoAsync(long acmeSubscriptionId, CancellationToken cancellationToken = default) =>
            Checked("GetAcmeSubscription", await _client.SendAsync<AcmeSubscription>("GET", "/ssl/acme/{acmeSubscriptionId}", GetAcmeSubscriptionRequest(acmeSubscriptionId), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseAcmeSubscription GetAcmeSubscriptionSparse(long acmeSubscriptionId, IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields) =>
            GetAcmeSubscriptionSparseWithHttpInfo(acmeSubscriptionId, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseAcmeSubscription> GetAcmeSubscriptionSparseWithHttpInfo(long acmeSubscriptionId, IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields) =>
            Checked("GetAcmeSubscriptionSparse", _client.Send<SparseAcmeSubscription>("GET", "/ssl/acme/{acmeSubscriptionId}", GetAcmeSubscriptionRequest(acmeSubscriptionId, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseAcmeSubscription> GetAcmeSubscriptionSparseAsync(long acmeSubscriptionId, IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetAcmeSubscriptionSparseWithHttpInfoAsync(acmeSubscriptionId, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseAcmeSubscription>> GetAcmeSubscriptionSparseWithHttpInfoAsync(long acmeSubscriptionId, IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetAcmeSubscriptionSparse", await _client.SendAsync<SparseAcmeSubscription>("GET", "/ssl/acme/{acmeSubscriptionId}", GetAcmeSubscriptionRequest(acmeSubscriptionId, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of ListAcmeSubscriptions, which every variant of it sends.</summary>
        private RequestOptions ListAcmeSubscriptionsRequest(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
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
        public AcmeSubscriptionsList ListAcmeSubscriptions(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListAcmeSubscriptionsWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<AcmeSubscriptionsList> ListAcmeSubscriptionsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListAcmeSubscriptions", _client.Send<AcmeSubscriptionsList>("GET", "/ssl/acme", ListAcmeSubscriptionsRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<AcmeSubscriptionsList> ListAcmeSubscriptionsAsync(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListAcmeSubscriptionsWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<AcmeSubscriptionsList>> ListAcmeSubscriptionsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListAcmeSubscriptions", await _client.SendAsync<AcmeSubscriptionsList>("GET", "/ssl/acme", ListAcmeSubscriptionsRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseAcmeSubscriptionsList ListAcmeSubscriptionsSparse(IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListAcmeSubscriptionsSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseAcmeSubscriptionsList> ListAcmeSubscriptionsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListAcmeSubscriptionsSparse", _client.Send<SparseAcmeSubscriptionsList>("GET", "/ssl/acme", ListAcmeSubscriptionsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseAcmeSubscriptionsList> ListAcmeSubscriptionsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListAcmeSubscriptionsSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseAcmeSubscriptionsList>> ListAcmeSubscriptionsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListAcmeSubscriptionsSparse", await _client.SendAsync<SparseAcmeSubscriptionsList>("GET", "/ssl/acme", ListAcmeSubscriptionsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountAcmeSubscriptions(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListAcmeSubscriptions", ListAcmeSubscriptions(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountAcmeSubscriptionsAsync(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListAcmeSubscriptions", (await ListAcmeSubscriptionsAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<AcmeSubscriptionsList> ListAcmeSubscriptionsPages(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListAcmeSubscriptions(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<AcmeSubscriptionsList> ListAcmeSubscriptionsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListAcmeSubscriptionsAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<AcmeSubscription> ListAcmeSubscriptionsAll(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListAcmeSubscriptionsPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<AcmeSubscription> ListAcmeSubscriptionsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListAcmeSubscriptionsPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListAcmeSubscriptions: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListAcmeSubscriptionsExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order, string? q)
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
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/ssl/acme", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseAcmeSubscription> ExportAcmeSubscriptions(IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, string? q = default)
        {
            var request = ListAcmeSubscriptionsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseAcmeSubscription>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseAcmeSubscription> ExportAcmeSubscriptionsAsync(IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListAcmeSubscriptionsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseAcmeSubscription>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportAcmeSubscriptionsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListAcmeSubscriptionsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportAcmeSubscriptionsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.AcmeSubscriptionFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.AcmeSubscriptionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.AcmeSubscriptionFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListAcmeSubscriptionsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>The request of RecreateAcmeCredentials, which every variant of it sends.</summary>
        private RequestOptions RecreateAcmeCredentialsRequest(long acmeSubscriptionId)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("acmeSubscriptionId", ClientUtils.ParameterToString(acmeSubscriptionId));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public AcmeCredentials RecreateAcmeCredentials(long acmeSubscriptionId)
        {
            var response = RecreateAcmeCredentialsWithHttpInfo(acmeSubscriptionId);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<AcmeCredentials> RecreateAcmeCredentialsWithHttpInfo(long acmeSubscriptionId) =>
            Checked("RecreateAcmeCredentials", _client.Send<AcmeCredentials>("POST", "/ssl/acme/{acmeSubscriptionId}/credentials", RecreateAcmeCredentialsRequest(acmeSubscriptionId)));

        /// <inheritdoc/>
        public async Task<AcmeCredentials> RecreateAcmeCredentialsAsync(long acmeSubscriptionId, CancellationToken cancellationToken = default)
        {
            var response = await RecreateAcmeCredentialsWithHttpInfoAsync(acmeSubscriptionId, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<AcmeCredentials>> RecreateAcmeCredentialsWithHttpInfoAsync(long acmeSubscriptionId, CancellationToken cancellationToken = default) =>
            Checked("RecreateAcmeCredentials", await _client.SendAsync<AcmeCredentials>("POST", "/ssl/acme/{acmeSubscriptionId}/credentials", RecreateAcmeCredentialsRequest(acmeSubscriptionId), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of RenewAcmeSubscription, which every variant of it sends.</summary>
        private RequestOptions RenewAcmeSubscriptionRequest(long acmeSubscriptionId, RenewACMESubscriptionCommand command, bool quote = false)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("acmeSubscriptionId", ClientUtils.ParameterToString(acmeSubscriptionId));
            options.Data = command;
            // the api's own quote form: the same request, priced instead of carried out
            if (quote) options.QueryParameters.Add("quote", "true");
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse RenewAcmeSubscription(long acmeSubscriptionId, RenewACMESubscriptionCommand command)
        {
            var response = RenewAcmeSubscriptionWithHttpInfo(acmeSubscriptionId, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> RenewAcmeSubscriptionWithHttpInfo(long acmeSubscriptionId, RenewACMESubscriptionCommand command) =>
            Checked("RenewAcmeSubscription", _client.Send<object>("POST", "/ssl/acme/{acmeSubscriptionId}/renew", RenewAcmeSubscriptionRequest(acmeSubscriptionId, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> RenewAcmeSubscriptionAsync(long acmeSubscriptionId, RenewACMESubscriptionCommand command, CancellationToken cancellationToken = default)
        {
            var response = await RenewAcmeSubscriptionWithHttpInfoAsync(acmeSubscriptionId, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> RenewAcmeSubscriptionWithHttpInfoAsync(long acmeSubscriptionId, RenewACMESubscriptionCommand command, CancellationToken cancellationToken = default) =>
            Checked("RenewAcmeSubscription", await _client.SendAsync<object>("POST", "/ssl/acme/{acmeSubscriptionId}/renew", RenewAcmeSubscriptionRequest(acmeSubscriptionId, command), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public QuoteResponse RenewAcmeSubscriptionAsQuote(long acmeSubscriptionId, RenewACMESubscriptionCommand command) =>
            RenewAcmeSubscriptionAsQuoteWithHttpInfo(acmeSubscriptionId, command).Data;

        /// <inheritdoc/>
        public ApiResponse<QuoteResponse> RenewAcmeSubscriptionAsQuoteWithHttpInfo(long acmeSubscriptionId, RenewACMESubscriptionCommand command) =>
            Checked("RenewAcmeSubscriptionAsQuote", _client.Send<QuoteResponse>("POST", "/ssl/acme/{acmeSubscriptionId}/renew", RenewAcmeSubscriptionRequest(acmeSubscriptionId, command, quote: true)));

        /// <inheritdoc/>
        public async Task<QuoteResponse> RenewAcmeSubscriptionAsQuoteAsync(long acmeSubscriptionId, RenewACMESubscriptionCommand command, CancellationToken cancellationToken = default) =>
            (await RenewAcmeSubscriptionAsQuoteWithHttpInfoAsync(acmeSubscriptionId, command, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<QuoteResponse>> RenewAcmeSubscriptionAsQuoteWithHttpInfoAsync(long acmeSubscriptionId, RenewACMESubscriptionCommand command, CancellationToken cancellationToken = default) =>
            Checked("RenewAcmeSubscriptionAsQuote", await _client.SendAsync<QuoteResponse>("POST", "/ssl/acme/{acmeSubscriptionId}/renew", RenewAcmeSubscriptionRequest(acmeSubscriptionId, command, quote: true), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of UpdateAcmeSubscription, which every variant of it sends.</summary>
        private RequestOptions UpdateAcmeSubscriptionRequest(long acmeSubscriptionId, UpdateACMESubscriptionCommand command, bool quote = false)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("acmeSubscriptionId", ClientUtils.ParameterToString(acmeSubscriptionId));
            options.Data = command;
            // the api's own quote form: the same request, priced instead of carried out
            if (quote) options.QueryParameters.Add("quote", "true");
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse UpdateAcmeSubscription(long acmeSubscriptionId, UpdateACMESubscriptionCommand command)
        {
            var response = UpdateAcmeSubscriptionWithHttpInfo(acmeSubscriptionId, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> UpdateAcmeSubscriptionWithHttpInfo(long acmeSubscriptionId, UpdateACMESubscriptionCommand command) =>
            Checked("UpdateAcmeSubscription", _client.Send<object>("POST", "/ssl/acme/{acmeSubscriptionId}/update", UpdateAcmeSubscriptionRequest(acmeSubscriptionId, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> UpdateAcmeSubscriptionAsync(long acmeSubscriptionId, UpdateACMESubscriptionCommand command, CancellationToken cancellationToken = default)
        {
            var response = await UpdateAcmeSubscriptionWithHttpInfoAsync(acmeSubscriptionId, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> UpdateAcmeSubscriptionWithHttpInfoAsync(long acmeSubscriptionId, UpdateACMESubscriptionCommand command, CancellationToken cancellationToken = default) =>
            Checked("UpdateAcmeSubscription", await _client.SendAsync<object>("POST", "/ssl/acme/{acmeSubscriptionId}/update", UpdateAcmeSubscriptionRequest(acmeSubscriptionId, command), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public QuoteResponse UpdateAcmeSubscriptionAsQuote(long acmeSubscriptionId, UpdateACMESubscriptionCommand command) =>
            UpdateAcmeSubscriptionAsQuoteWithHttpInfo(acmeSubscriptionId, command).Data;

        /// <inheritdoc/>
        public ApiResponse<QuoteResponse> UpdateAcmeSubscriptionAsQuoteWithHttpInfo(long acmeSubscriptionId, UpdateACMESubscriptionCommand command) =>
            Checked("UpdateAcmeSubscriptionAsQuote", _client.Send<QuoteResponse>("POST", "/ssl/acme/{acmeSubscriptionId}/update", UpdateAcmeSubscriptionRequest(acmeSubscriptionId, command, quote: true)));

        /// <inheritdoc/>
        public async Task<QuoteResponse> UpdateAcmeSubscriptionAsQuoteAsync(long acmeSubscriptionId, UpdateACMESubscriptionCommand command, CancellationToken cancellationToken = default) =>
            (await UpdateAcmeSubscriptionAsQuoteWithHttpInfoAsync(acmeSubscriptionId, command, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<QuoteResponse>> UpdateAcmeSubscriptionAsQuoteWithHttpInfoAsync(long acmeSubscriptionId, UpdateACMESubscriptionCommand command, CancellationToken cancellationToken = default) =>
            Checked("UpdateAcmeSubscriptionAsQuote", await _client.SendAsync<QuoteResponse>("POST", "/ssl/acme/{acmeSubscriptionId}/update", UpdateAcmeSubscriptionRequest(acmeSubscriptionId, command, quote: true), cancellationToken).ConfigureAwait(false));
    }
}
