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
    /// The Processes operations: <c>client.Processes</c>.
    /// </summary>
    public interface IProcessesApi
    {
        /// <summary>
        /// Cancel process
        /// </summary>
        /// <remarks>
        /// Used to cancel a process. A process can be cancelled when the resumeType "CANCEL" is set.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/cancelProcess/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse CancelProcess(long processId);

        /// <summary>
        /// Cancel process
        /// </summary>
        /// <remarks>
        /// Used to cancel a process. A process can be cancelled when the resumeType "CANCEL" is set.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/cancelProcess/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> CancelProcessWithHttpInfo(long processId);

        /// <summary>
        /// Cancel process
        /// </summary>
        /// <remarks>
        /// Used to cancel a process. A process can be cancelled when the resumeType "CANCEL" is set.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/cancelProcess/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> CancelProcessAsync(long processId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Cancel process
        /// </summary>
        /// <remarks>
        /// Used to cancel a process. A process can be cancelled when the resumeType "CANCEL" is set.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/cancelProcess/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> CancelProcessWithHttpInfoAsync(long processId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get process
        /// </summary>
        /// <remarks>
        /// Used to get a process
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/getProcess/">API reference</seealso>
        /// <returns>The answer.</returns>
        Process GetProcess(long processId);

        /// <summary>
        /// Get process
        /// </summary>
        /// <remarks>
        /// Used to get a process
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/getProcess/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<Process> GetProcessWithHttpInfo(long processId);

        /// <summary>
        /// Get process
        /// </summary>
        /// <remarks>
        /// Used to get a process
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/getProcess/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<Process> GetProcessAsync(long processId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get process
        /// </summary>
        /// <remarks>
        /// Used to get a process
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/getProcess/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<Process>> GetProcessWithHttpInfoAsync(long processId, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetProcess with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseProcess"/>,
        /// whose properties are all optional, where GetProcess answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.ProcessFields"/>; at least one.</param>
        /// <param name="processId">The process ID</param>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/getProcess/">API reference</seealso>
        SparseProcess GetProcessSparse(long processId, IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields);

        /// <summary>GetProcessSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="processId">The process ID</param>
        ApiResponse<SparseProcess> GetProcessSparseWithHttpInfo(long processId, IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields);

        /// <summary>GetProcessSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="processId">The process ID</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseProcess> GetProcessSparseAsync(long processId, IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetProcessSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="processId">The process ID</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseProcess>> GetProcessSparseWithHttpInfoAsync(long processId, IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// Info process
        /// </summary>
        /// <remarks>
        /// <para>Used to get context specific info on a process.</para><para>The response to this request depends on the process type, currently only certificate and ACME request info responses are supported.</para>
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/infoProcess/">API reference</seealso>
        /// <returns>The answer.</returns>
        Object InfoProcess(long processId);

        /// <summary>
        /// Info process
        /// </summary>
        /// <remarks>
        /// <para>Used to get context specific info on a process.</para><para>The response to this request depends on the process type, currently only certificate and ACME request info responses are supported.</para>
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/infoProcess/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<Object> InfoProcessWithHttpInfo(long processId);

        /// <summary>
        /// Info process
        /// </summary>
        /// <remarks>
        /// <para>Used to get context specific info on a process.</para><para>The response to this request depends on the process type, currently only certificate and ACME request info responses are supported.</para>
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/infoProcess/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<Object> InfoProcessAsync(long processId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Info process
        /// </summary>
        /// <remarks>
        /// <para>Used to get context specific info on a process.</para><para>The response to this request depends on the process type, currently only certificate and ACME request info responses are supported.</para>
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/infoProcess/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<Object>> InfoProcessWithHttpInfoAsync(long processId, CancellationToken cancellationToken = default);

        /// <summary>
        /// List processes
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search processes.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>status</term><description>Enum, ✓</description></item><item><term>statusDetail</term><description>String, ✓</description></item><item><term>id</term><description>Integer, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>startedDate</term><description>Timestamp, ✓</description></item><item><term>error</term><description>String</description></item><item><term>type</term><description>String, ✓</description></item><item><term>action</term><description>String, ✓</description></item><item><term>identifier</term><description>String, ✓</description></item><item><term>userLogin</term><description>String, ✓</description></item><item><term>accountLogin</term><description>String, ✓</description></item><item><term>billableAction</term><description>String</description></item><item><term>billableProduct</term><description>String</description></item><item><term>billableProvider</term><description>String</description></item><item><term>billableQuantity</term><description>Integer</description></item><item><term>refunded</term><description>Boolean, ✓</description></item><item><term>detailStatus</term><description>Enum</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProcessFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProcessOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/listProcesses/">API reference</seealso>
        /// <returns>The answer.</returns>
        ProcessesList ListProcesses(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List processes
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search processes.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>status</term><description>Enum, ✓</description></item><item><term>statusDetail</term><description>String, ✓</description></item><item><term>id</term><description>Integer, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>startedDate</term><description>Timestamp, ✓</description></item><item><term>error</term><description>String</description></item><item><term>type</term><description>String, ✓</description></item><item><term>action</term><description>String, ✓</description></item><item><term>identifier</term><description>String, ✓</description></item><item><term>userLogin</term><description>String, ✓</description></item><item><term>accountLogin</term><description>String, ✓</description></item><item><term>billableAction</term><description>String</description></item><item><term>billableProduct</term><description>String</description></item><item><term>billableProvider</term><description>String</description></item><item><term>billableQuantity</term><description>Integer</description></item><item><term>refunded</term><description>Boolean, ✓</description></item><item><term>detailStatus</term><description>Enum</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProcessFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProcessOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/listProcesses/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<ProcessesList> ListProcessesWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List processes
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search processes.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>status</term><description>Enum, ✓</description></item><item><term>statusDetail</term><description>String, ✓</description></item><item><term>id</term><description>Integer, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>startedDate</term><description>Timestamp, ✓</description></item><item><term>error</term><description>String</description></item><item><term>type</term><description>String, ✓</description></item><item><term>action</term><description>String, ✓</description></item><item><term>identifier</term><description>String, ✓</description></item><item><term>userLogin</term><description>String, ✓</description></item><item><term>accountLogin</term><description>String, ✓</description></item><item><term>billableAction</term><description>String</description></item><item><term>billableProduct</term><description>String</description></item><item><term>billableProvider</term><description>String</description></item><item><term>billableQuantity</term><description>Integer</description></item><item><term>refunded</term><description>Boolean, ✓</description></item><item><term>detailStatus</term><description>Enum</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProcessFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProcessOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/listProcesses/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<ProcessesList> ListProcessesAsync(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List processes
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search processes.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>status</term><description>Enum, ✓</description></item><item><term>statusDetail</term><description>String, ✓</description></item><item><term>id</term><description>Integer, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>startedDate</term><description>Timestamp, ✓</description></item><item><term>error</term><description>String</description></item><item><term>type</term><description>String, ✓</description></item><item><term>action</term><description>String, ✓</description></item><item><term>identifier</term><description>String, ✓</description></item><item><term>userLogin</term><description>String, ✓</description></item><item><term>accountLogin</term><description>String, ✓</description></item><item><term>billableAction</term><description>String</description></item><item><term>billableProduct</term><description>String</description></item><item><term>billableProvider</term><description>String</description></item><item><term>billableQuantity</term><description>Integer</description></item><item><term>refunded</term><description>Boolean, ✓</description></item><item><term>detailStatus</term><description>Enum</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProcessFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProcessOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/listProcesses/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<ProcessesList>> ListProcessesWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListProcesses with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseProcessesList"/>,
        /// whose properties are all optional, where ListProcesses answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.ProcessFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProcessFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProcessOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/listProcesses/">API reference</seealso>
        SparseProcessesList ListProcessesSparse(IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListProcessesSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProcessFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProcessOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseProcessesList> ListProcessesSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListProcessesSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProcessFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProcessOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseProcessesList> ListProcessesSparseAsync(IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListProcessesSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ProcessFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ProcessOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseProcessesList>> ListProcessesSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListProcesses matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountProcesses(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, string? q = default);

        /// <summary>CountProcesses, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountProcessesAsync(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListProcesses, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportProcesses, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<ProcessesList> ListProcessesPages(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListProcessesPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<ProcessesList> ListProcessesPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListProcesses, read a page at a time as they are needed: the
        /// entities of ListProcessesPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<Process> ListProcessesAll(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListProcessesAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<Process> ListProcessesAllAsync(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListProcesses matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseProcess"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseProcess> ExportProcesses(IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, string? q = default);

        /// <summary>ExportProcesses, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseProcess> ExportProcessesAsync(IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportProcesses written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportProcesses does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportProcessesTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.ProcessFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, string? q = default);

        /// <summary>ExportProcessesTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportProcessesToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.ProcessFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Resend process
        /// </summary>
        /// <remarks>
        /// Used to resend the request the process is pending on, e.g. a FOA mail to a registrant. A process can be resent when the resumeType "RESEND" is set.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/resendProcess/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        ProcessResponse<WarningResponse> ResendProcess(long processId, ResendCertificateRequestCommand? command = default);

        /// <summary>
        /// Resend process
        /// </summary>
        /// <remarks>
        /// Used to resend the request the process is pending on, e.g. a FOA mail to a registrant. A process can be resent when the resumeType "RESEND" is set.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/resendProcess/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<WarningResponse> ResendProcessWithHttpInfo(long processId, ResendCertificateRequestCommand? command = default);

        /// <summary>
        /// Resend process
        /// </summary>
        /// <remarks>
        /// Used to resend the request the process is pending on, e.g. a FOA mail to a registrant. A process can be resent when the resumeType "RESEND" is set.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/resendProcess/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        Task<ProcessResponse<WarningResponse>> ResendProcessAsync(long processId, ResendCertificateRequestCommand? command = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Resend process
        /// </summary>
        /// <remarks>
        /// Used to resend the request the process is pending on, e.g. a FOA mail to a registrant. A process can be resent when the resumeType "RESEND" is set.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/processes/resendProcess/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<WarningResponse>> ResendProcessWithHttpInfoAsync(long processId, ResendCertificateRequestCommand? command = default, CancellationToken cancellationToken = default);

    }

    internal sealed class ProcessesApi : IProcessesApi
    {
        private readonly ApiClient _client;
        private readonly string? _customer;
        private readonly ICacheProvider _cache;

        internal ProcessesApi(ApiClient client, string? customer, ICacheProvider cache)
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

        /// <summary>The request of CancelProcess, which every variant of it sends.</summary>
        private RequestOptions CancelProcessRequest(long processId)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("processId", ClientUtils.ParameterToString(processId));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse CancelProcess(long processId)
        {
            var response = CancelProcessWithHttpInfo(processId);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> CancelProcessWithHttpInfo(long processId) =>
            Checked("CancelProcess", _client.Send<object>("DELETE", "/processes/{processId}", CancelProcessRequest(processId)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> CancelProcessAsync(long processId, CancellationToken cancellationToken = default)
        {
            var response = await CancelProcessWithHttpInfoAsync(processId, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> CancelProcessWithHttpInfoAsync(long processId, CancellationToken cancellationToken = default) =>
            Checked("CancelProcess", await _client.SendAsync<object>("DELETE", "/processes/{processId}", CancelProcessRequest(processId), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetProcess, which every variant of it sends.</summary>
        private RequestOptions GetProcessRequest(long processId, string? fields = null)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("processId", ClientUtils.ParameterToString(processId));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public Process GetProcess(long processId)
        {
            var response = GetProcessWithHttpInfo(processId);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<Process> GetProcessWithHttpInfo(long processId) =>
            Checked("GetProcess", _client.Send<Process>("GET", "/processes/{processId}", GetProcessRequest(processId)));

        /// <inheritdoc/>
        public async Task<Process> GetProcessAsync(long processId, CancellationToken cancellationToken = default)
        {
            var response = await GetProcessWithHttpInfoAsync(processId, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<Process>> GetProcessWithHttpInfoAsync(long processId, CancellationToken cancellationToken = default) =>
            Checked("GetProcess", await _client.SendAsync<Process>("GET", "/processes/{processId}", GetProcessRequest(processId), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseProcess GetProcessSparse(long processId, IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields) =>
            GetProcessSparseWithHttpInfo(processId, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseProcess> GetProcessSparseWithHttpInfo(long processId, IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields) =>
            Checked("GetProcessSparse", _client.Send<SparseProcess>("GET", "/processes/{processId}", GetProcessRequest(processId, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseProcess> GetProcessSparseAsync(long processId, IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetProcessSparseWithHttpInfoAsync(processId, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseProcess>> GetProcessSparseWithHttpInfoAsync(long processId, IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetProcessSparse", await _client.SendAsync<SparseProcess>("GET", "/processes/{processId}", GetProcessRequest(processId, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of InfoProcess, which every variant of it sends.</summary>
        private RequestOptions InfoProcessRequest(long processId)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("processId", ClientUtils.ParameterToString(processId));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public Object InfoProcess(long processId)
        {
            var response = InfoProcessWithHttpInfo(processId);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<Object> InfoProcessWithHttpInfo(long processId) =>
            Checked("InfoProcess", _client.Send<Object>("GET", "/processes/{processId}/info", InfoProcessRequest(processId)));

        /// <inheritdoc/>
        public async Task<Object> InfoProcessAsync(long processId, CancellationToken cancellationToken = default)
        {
            var response = await InfoProcessWithHttpInfoAsync(processId, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<Object>> InfoProcessWithHttpInfoAsync(long processId, CancellationToken cancellationToken = default) =>
            Checked("InfoProcess", await _client.SendAsync<Object>("GET", "/processes/{processId}/info", InfoProcessRequest(processId), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of ListProcesses, which every variant of it sends.</summary>
        private RequestOptions ListProcessesRequest(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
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
        public ProcessesList ListProcesses(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListProcessesWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<ProcessesList> ListProcessesWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListProcesses", _client.Send<ProcessesList>("GET", "/processes", ListProcessesRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<ProcessesList> ListProcessesAsync(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListProcessesWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<ProcessesList>> ListProcessesWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListProcesses", await _client.SendAsync<ProcessesList>("GET", "/processes", ListProcessesRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseProcessesList ListProcessesSparse(IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListProcessesSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseProcessesList> ListProcessesSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListProcessesSparse", _client.Send<SparseProcessesList>("GET", "/processes", ListProcessesRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseProcessesList> ListProcessesSparseAsync(IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListProcessesSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseProcessesList>> ListProcessesSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListProcessesSparse", await _client.SendAsync<SparseProcessesList>("GET", "/processes", ListProcessesRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountProcesses(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListProcesses", ListProcesses(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountProcessesAsync(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListProcesses", (await ListProcessesAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<ProcessesList> ListProcessesPages(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListProcesses(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<ProcessesList> ListProcessesPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListProcessesAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<Process> ListProcessesAll(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListProcessesPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<Process> ListProcessesAllAsync(IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListProcessesPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListProcesses: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListProcessesExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order, string? q)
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
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/processes", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseProcess> ExportProcesses(IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, string? q = default)
        {
            var request = ListProcessesExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseProcess>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseProcess> ExportProcessesAsync(IEnumerable<Field<RealtimeRegister.Model.ProcessFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListProcessesExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseProcess>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportProcessesTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.ProcessFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListProcessesExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportProcessesToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.ProcessFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ProcessFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ProcessFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListProcessesExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>The request of ResendProcess, which every variant of it sends.</summary>
        private RequestOptions ResendProcessRequest(long processId, ResendCertificateRequestCommand? command)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("processId", ClientUtils.ParameterToString(processId));
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse<WarningResponse> ResendProcess(long processId, ResendCertificateRequestCommand? command = default)
        {
            var response = ResendProcessWithHttpInfo(processId, command);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public ApiResponse<WarningResponse> ResendProcessWithHttpInfo(long processId, ResendCertificateRequestCommand? command = default) =>
            Checked("ResendProcess", _client.Send<WarningResponse>("POST", "/processes/{processId}/resend", ResendProcessRequest(processId, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse<WarningResponse>> ResendProcessAsync(long processId, ResendCertificateRequestCommand? command = default, CancellationToken cancellationToken = default)
        {
            var response = await ResendProcessWithHttpInfoAsync(processId, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<WarningResponse>> ResendProcessWithHttpInfoAsync(long processId, ResendCertificateRequestCommand? command = default, CancellationToken cancellationToken = default) =>
            Checked("ResendProcess", await _client.SendAsync<WarningResponse>("POST", "/processes/{processId}/resend", ResendProcessRequest(processId, command), cancellationToken).ConfigureAwait(false));
    }
}
