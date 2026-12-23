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
    /// The Notifications operations: <c>client.Notifications</c>.
    /// </summary>
    public interface INotificationsApi
    {
        /// <summary>
        /// Acknowledge notification
        /// </summary>
        /// <remarks>
        /// Used to ack a single notification
        /// </remarks>
        /// <param name="id">The ID of the notification</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/notifications/ackNotification/">API reference</seealso>
        void AckNotification(long id);

        /// <summary>
        /// Acknowledge notification
        /// </summary>
        /// <remarks>
        /// Used to ack a single notification
        /// </remarks>
        /// <param name="id">The ID of the notification</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/notifications/ackNotification/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> AckNotificationWithHttpInfo(long id);

        /// <summary>
        /// Acknowledge notification
        /// </summary>
        /// <remarks>
        /// Used to ack a single notification
        /// </remarks>
        /// <param name="id">The ID of the notification</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/notifications/ackNotification/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>A task that completes once the api has answered.</returns>
        Task AckNotificationAsync(long id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Acknowledge notification
        /// </summary>
        /// <remarks>
        /// Used to ack a single notification
        /// </remarks>
        /// <param name="id">The ID of the notification</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/notifications/ackNotification/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> AckNotificationWithHttpInfoAsync(long id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get notification
        /// </summary>
        /// <remarks>
        /// Used to retrieve a single notification
        /// </remarks>
        /// <param name="id">The ID of the notification</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/notifications/getNotification/">API reference</seealso>
        /// <returns>The answer.</returns>
        Notification GetNotification(long id);

        /// <summary>
        /// Get notification
        /// </summary>
        /// <remarks>
        /// Used to retrieve a single notification
        /// </remarks>
        /// <param name="id">The ID of the notification</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/notifications/getNotification/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<Notification> GetNotificationWithHttpInfo(long id);

        /// <summary>
        /// Get notification
        /// </summary>
        /// <remarks>
        /// Used to retrieve a single notification
        /// </remarks>
        /// <param name="id">The ID of the notification</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/notifications/getNotification/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<Notification> GetNotificationAsync(long id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get notification
        /// </summary>
        /// <remarks>
        /// Used to retrieve a single notification
        /// </remarks>
        /// <param name="id">The ID of the notification</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/notifications/getNotification/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<Notification>> GetNotificationWithHttpInfoAsync(long id, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetNotification with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseNotification"/>,
        /// whose properties are all optional, where GetNotification answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.NotificationFields"/>; at least one.</param>
        /// <param name="id">The ID of the notification</param>
        /// <seealso href="https://realtimeregister.com/docs/api/notifications/getNotification/">API reference</seealso>
        SparseNotification GetNotificationSparse(long id, IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields);

        /// <summary>GetNotificationSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="id">The ID of the notification</param>
        ApiResponse<SparseNotification> GetNotificationSparseWithHttpInfo(long id, IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields);

        /// <summary>GetNotificationSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="id">The ID of the notification</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseNotification> GetNotificationSparseAsync(long id, IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetNotificationSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="id">The ID of the notification</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseNotification>> GetNotificationSparseWithHttpInfoAsync(long id, IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// List notifications
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search notifications.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>eventType</term><description>String, ✓</description></item><item><term>notificationType</term><description>String, ✓</description></item><item><term>id</term><description>Integer, ✓</description></item><item><term>process</term><description>Integer, ✓</description></item><item><term>fireDate</term><description>Timestamp, ✓</description></item><item><term>readDate</term><description>Timestamp, ✓</description></item><item><term>acknowledgeDate</term><description>Timestamp, ✓</description></item><item><term>message</term><description>String, ✓</description></item><item><term>reason</term><description>String, ✓</description></item><item><term>isAsync</term><description>Boolean, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.NotificationFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.NotificationOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/notifications/listNotifications/">API reference</seealso>
        /// <returns>The answer.</returns>
        NotificationsList ListNotifications(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List notifications
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search notifications.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>eventType</term><description>String, ✓</description></item><item><term>notificationType</term><description>String, ✓</description></item><item><term>id</term><description>Integer, ✓</description></item><item><term>process</term><description>Integer, ✓</description></item><item><term>fireDate</term><description>Timestamp, ✓</description></item><item><term>readDate</term><description>Timestamp, ✓</description></item><item><term>acknowledgeDate</term><description>Timestamp, ✓</description></item><item><term>message</term><description>String, ✓</description></item><item><term>reason</term><description>String, ✓</description></item><item><term>isAsync</term><description>Boolean, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.NotificationFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.NotificationOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/notifications/listNotifications/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<NotificationsList> ListNotificationsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List notifications
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search notifications.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>eventType</term><description>String, ✓</description></item><item><term>notificationType</term><description>String, ✓</description></item><item><term>id</term><description>Integer, ✓</description></item><item><term>process</term><description>Integer, ✓</description></item><item><term>fireDate</term><description>Timestamp, ✓</description></item><item><term>readDate</term><description>Timestamp, ✓</description></item><item><term>acknowledgeDate</term><description>Timestamp, ✓</description></item><item><term>message</term><description>String, ✓</description></item><item><term>reason</term><description>String, ✓</description></item><item><term>isAsync</term><description>Boolean, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.NotificationFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.NotificationOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/notifications/listNotifications/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<NotificationsList> ListNotificationsAsync(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List notifications
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search notifications.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>eventType</term><description>String, ✓</description></item><item><term>notificationType</term><description>String, ✓</description></item><item><term>id</term><description>Integer, ✓</description></item><item><term>process</term><description>Integer, ✓</description></item><item><term>fireDate</term><description>Timestamp, ✓</description></item><item><term>readDate</term><description>Timestamp, ✓</description></item><item><term>acknowledgeDate</term><description>Timestamp, ✓</description></item><item><term>message</term><description>String, ✓</description></item><item><term>reason</term><description>String, ✓</description></item><item><term>isAsync</term><description>Boolean, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.NotificationFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.NotificationOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/notifications/listNotifications/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<NotificationsList>> ListNotificationsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListNotifications with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseNotificationsList"/>,
        /// whose properties are all optional, where ListNotifications answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.NotificationFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.NotificationFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.NotificationOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/notifications/listNotifications/">API reference</seealso>
        SparseNotificationsList ListNotificationsSparse(IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListNotificationsSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.NotificationFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.NotificationOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseNotificationsList> ListNotificationsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListNotificationsSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.NotificationFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.NotificationOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseNotificationsList> ListNotificationsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListNotificationsSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.NotificationFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.NotificationOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseNotificationsList>> ListNotificationsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListNotifications matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountNotifications(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, string? q = default);

        /// <summary>CountNotifications, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountNotificationsAsync(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListNotifications, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportNotifications, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<NotificationsList> ListNotificationsPages(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListNotificationsPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<NotificationsList> ListNotificationsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListNotifications, read a page at a time as they are needed: the
        /// entities of ListNotificationsPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<Notification> ListNotificationsAll(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListNotificationsAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<Notification> ListNotificationsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListNotifications matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseNotification"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseNotification> ExportNotifications(IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, string? q = default);

        /// <summary>ExportNotifications, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseNotification> ExportNotificationsAsync(IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportNotifications written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportNotifications does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportNotificationsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.NotificationFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, string? q = default);

        /// <summary>ExportNotificationsTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportNotificationsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.NotificationFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Poll notifications
        /// </summary>
        /// <remarks>
        /// Used to poll for notifications
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/notifications/pollNotification/">API reference</seealso>
        /// <returns>The answer.</returns>
        NotificationPoll PollNotification();

        /// <summary>
        /// Poll notifications
        /// </summary>
        /// <remarks>
        /// Used to poll for notifications
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/notifications/pollNotification/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<NotificationPoll> PollNotificationWithHttpInfo();

        /// <summary>
        /// Poll notifications
        /// </summary>
        /// <remarks>
        /// Used to poll for notifications
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/notifications/pollNotification/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<NotificationPoll> PollNotificationAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Poll notifications
        /// </summary>
        /// <remarks>
        /// Used to poll for notifications
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/notifications/pollNotification/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<NotificationPoll>> PollNotificationWithHttpInfoAsync(CancellationToken cancellationToken = default);

    }

    internal sealed class NotificationsApi : INotificationsApi
    {
        private readonly ApiClient _client;
        private readonly string? _customer;
        private readonly ICacheProvider _cache;

        internal NotificationsApi(ApiClient client, string? customer, ICacheProvider cache)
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

        /// <summary>The request of AckNotification, which every variant of it sends.</summary>
        private RequestOptions AckNotificationRequest(long id)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            options.PathParameters.Add("id", ClientUtils.ParameterToString(id));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public void AckNotification(long id)
        {
            var response = AckNotificationWithHttpInfo(id);
                    }

        /// <inheritdoc/>
        public ApiResponse<object> AckNotificationWithHttpInfo(long id) =>
            Checked("AckNotification", _client.Send<object>("POST", "/customers/{customer}/notifications/{id}/ack", AckNotificationRequest(id)));

        /// <inheritdoc/>
        public async Task AckNotificationAsync(long id, CancellationToken cancellationToken = default)
        {
            var response = await AckNotificationWithHttpInfoAsync(id, cancellationToken).ConfigureAwait(false);
                    }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> AckNotificationWithHttpInfoAsync(long id, CancellationToken cancellationToken = default) =>
            Checked("AckNotification", await _client.SendAsync<object>("POST", "/customers/{customer}/notifications/{id}/ack", AckNotificationRequest(id), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetNotification, which every variant of it sends.</summary>
        private RequestOptions GetNotificationRequest(long id, string? fields = null)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            options.PathParameters.Add("id", ClientUtils.ParameterToString(id));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public Notification GetNotification(long id)
        {
            var response = GetNotificationWithHttpInfo(id);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<Notification> GetNotificationWithHttpInfo(long id) =>
            Checked("GetNotification", _client.Send<Notification>("GET", "/customers/{customer}/notifications/{id}", GetNotificationRequest(id)));

        /// <inheritdoc/>
        public async Task<Notification> GetNotificationAsync(long id, CancellationToken cancellationToken = default)
        {
            var response = await GetNotificationWithHttpInfoAsync(id, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<Notification>> GetNotificationWithHttpInfoAsync(long id, CancellationToken cancellationToken = default) =>
            Checked("GetNotification", await _client.SendAsync<Notification>("GET", "/customers/{customer}/notifications/{id}", GetNotificationRequest(id), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseNotification GetNotificationSparse(long id, IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields) =>
            GetNotificationSparseWithHttpInfo(id, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseNotification> GetNotificationSparseWithHttpInfo(long id, IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields) =>
            Checked("GetNotificationSparse", _client.Send<SparseNotification>("GET", "/customers/{customer}/notifications/{id}", GetNotificationRequest(id, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseNotification> GetNotificationSparseAsync(long id, IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetNotificationSparseWithHttpInfoAsync(id, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseNotification>> GetNotificationSparseWithHttpInfoAsync(long id, IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetNotificationSparse", await _client.SendAsync<SparseNotification>("GET", "/customers/{customer}/notifications/{id}", GetNotificationRequest(id, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of ListNotifications, which every variant of it sends.</summary>
        private RequestOptions ListNotificationsRequest(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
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
        public NotificationsList ListNotifications(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListNotificationsWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<NotificationsList> ListNotificationsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListNotifications", _client.Send<NotificationsList>("GET", "/customers/{customer}/notifications", ListNotificationsRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<NotificationsList> ListNotificationsAsync(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListNotificationsWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<NotificationsList>> ListNotificationsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListNotifications", await _client.SendAsync<NotificationsList>("GET", "/customers/{customer}/notifications", ListNotificationsRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseNotificationsList ListNotificationsSparse(IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListNotificationsSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseNotificationsList> ListNotificationsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListNotificationsSparse", _client.Send<SparseNotificationsList>("GET", "/customers/{customer}/notifications", ListNotificationsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseNotificationsList> ListNotificationsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListNotificationsSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseNotificationsList>> ListNotificationsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListNotificationsSparse", await _client.SendAsync<SparseNotificationsList>("GET", "/customers/{customer}/notifications", ListNotificationsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountNotifications(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListNotifications", ListNotifications(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountNotificationsAsync(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListNotifications", (await ListNotificationsAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<NotificationsList> ListNotificationsPages(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListNotifications(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<NotificationsList> ListNotificationsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListNotificationsAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<Notification> ListNotificationsAll(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListNotificationsPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<Notification> ListNotificationsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListNotificationsPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListNotifications: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListNotificationsExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order, string? q)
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
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/customers/{customer}/notifications", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseNotification> ExportNotifications(IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, string? q = default)
        {
            var request = ListNotificationsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseNotification>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseNotification> ExportNotificationsAsync(IEnumerable<Field<RealtimeRegister.Model.NotificationFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListNotificationsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseNotification>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportNotificationsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.NotificationFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListNotificationsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportNotificationsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.NotificationFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.NotificationFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.NotificationFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListNotificationsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>The request of PollNotification, which every variant of it sends.</summary>
        private RequestOptions PollNotificationRequest()
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public NotificationPoll PollNotification()
        {
            var response = PollNotificationWithHttpInfo();
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<NotificationPoll> PollNotificationWithHttpInfo() =>
            Checked("PollNotification", _client.Send<NotificationPoll>("GET", "/customers/{customer}/notifications/poll", PollNotificationRequest()));

        /// <inheritdoc/>
        public async Task<NotificationPoll> PollNotificationAsync(CancellationToken cancellationToken = default)
        {
            var response = await PollNotificationWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<NotificationPoll>> PollNotificationWithHttpInfoAsync(CancellationToken cancellationToken = default) =>
            Checked("PollNotification", await _client.SendAsync<NotificationPoll>("GET", "/customers/{customer}/notifications/poll", PollNotificationRequest(), cancellationToken).ConfigureAwait(false));
    }
}
