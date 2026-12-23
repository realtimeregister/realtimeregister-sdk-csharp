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
    /// The Brands operations: <c>client.Brands</c>.
    /// </summary>
    public interface IBrandsApi
    {
        /// <summary>
        /// Create Brand
        /// </summary>
        /// <remarks>
        /// Used to create a new brand
        /// </remarks>
        /// <param name="handle">The brand handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/createBrand/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse CreateBrand(string handle, CreateBrandCommand command);

        /// <summary>
        /// Create Brand
        /// </summary>
        /// <remarks>
        /// Used to create a new brand
        /// </remarks>
        /// <param name="handle">The brand handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/createBrand/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> CreateBrandWithHttpInfo(string handle, CreateBrandCommand command);

        /// <summary>
        /// Create Brand
        /// </summary>
        /// <remarks>
        /// Used to create a new brand
        /// </remarks>
        /// <param name="handle">The brand handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/createBrand/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> CreateBrandAsync(string handle, CreateBrandCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Brand
        /// </summary>
        /// <remarks>
        /// Used to create a new brand
        /// </remarks>
        /// <param name="handle">The brand handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/createBrand/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> CreateBrandWithHttpInfoAsync(string handle, CreateBrandCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete Brand
        /// </summary>
        /// <remarks>
        /// Used to delete a brand
        /// </remarks>
        /// <param name="handle">The brand handle</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/deleteBrand/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse DeleteBrand(string handle);

        /// <summary>
        /// Delete Brand
        /// </summary>
        /// <remarks>
        /// Used to delete a brand
        /// </remarks>
        /// <param name="handle">The brand handle</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/deleteBrand/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> DeleteBrandWithHttpInfo(string handle);

        /// <summary>
        /// Delete Brand
        /// </summary>
        /// <remarks>
        /// Used to delete a brand
        /// </remarks>
        /// <param name="handle">The brand handle</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/deleteBrand/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> DeleteBrandAsync(string handle, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete Brand
        /// </summary>
        /// <remarks>
        /// Used to delete a brand
        /// </remarks>
        /// <param name="handle">The brand handle</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/deleteBrand/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> DeleteBrandWithHttpInfoAsync(string handle, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Brand
        /// </summary>
        /// <remarks>
        /// Used to get a brand
        /// </remarks>
        /// <param name="handle">The brand handle</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/getBrand/">API reference</seealso>
        /// <returns>The answer.</returns>
        Brand GetBrand(string handle);

        /// <summary>
        /// Get Brand
        /// </summary>
        /// <remarks>
        /// Used to get a brand
        /// </remarks>
        /// <param name="handle">The brand handle</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/getBrand/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<Brand> GetBrandWithHttpInfo(string handle);

        /// <summary>
        /// Get Brand
        /// </summary>
        /// <remarks>
        /// Used to get a brand
        /// </remarks>
        /// <param name="handle">The brand handle</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/getBrand/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<Brand> GetBrandAsync(string handle, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Brand
        /// </summary>
        /// <remarks>
        /// Used to get a brand
        /// </remarks>
        /// <param name="handle">The brand handle</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/getBrand/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<Brand>> GetBrandWithHttpInfoAsync(string handle, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetBrand with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseBrand"/>,
        /// whose properties are all optional, where GetBrand answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.BrandFields"/>; at least one.</param>
        /// <param name="handle">The brand handle</param>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/getBrand/">API reference</seealso>
        SparseBrand GetBrandSparse(string handle, IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields);

        /// <summary>GetBrandSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="handle">The brand handle</param>
        ApiResponse<SparseBrand> GetBrandSparseWithHttpInfo(string handle, IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields);

        /// <summary>GetBrandSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="handle">The brand handle</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseBrand> GetBrandSparseAsync(string handle, IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetBrandSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="handle">The brand handle</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseBrand>> GetBrandSparseWithHttpInfoAsync(string handle, IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Brand template
        /// </summary>
        /// <remarks>
        /// Used to retrieve a brand's template
        /// </remarks>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="name">The name of the template</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/getBrandTemplate/">API reference</seealso>
        /// <returns>The answer.</returns>
        BrandTemplate GetBrandTemplate(string brand, BrandTemplateName name);

        /// <summary>
        /// Get Brand template
        /// </summary>
        /// <remarks>
        /// Used to retrieve a brand's template
        /// </remarks>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="name">The name of the template</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/getBrandTemplate/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<BrandTemplate> GetBrandTemplateWithHttpInfo(string brand, BrandTemplateName name);

        /// <summary>
        /// Get Brand template
        /// </summary>
        /// <remarks>
        /// Used to retrieve a brand's template
        /// </remarks>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="name">The name of the template</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/getBrandTemplate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<BrandTemplate> GetBrandTemplateAsync(string brand, BrandTemplateName name, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Brand template
        /// </summary>
        /// <remarks>
        /// Used to retrieve a brand's template
        /// </remarks>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="name">The name of the template</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/getBrandTemplate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<BrandTemplate>> GetBrandTemplateWithHttpInfoAsync(string brand, BrandTemplateName name, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetBrandTemplate with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseBrandTemplate"/>,
        /// whose properties are all optional, where GetBrandTemplate answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.BrandTemplateFields"/>; at least one.</param>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="name">The name of the template</param>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/getBrandTemplate/">API reference</seealso>
        SparseBrandTemplate GetBrandTemplateSparse(string brand, BrandTemplateName name, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields);

        /// <summary>GetBrandTemplateSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="name">The name of the template</param>
        ApiResponse<SparseBrandTemplate> GetBrandTemplateSparseWithHttpInfo(string brand, BrandTemplateName name, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields);

        /// <summary>GetBrandTemplateSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="name">The name of the template</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseBrandTemplate> GetBrandTemplateSparseAsync(string brand, BrandTemplateName name, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetBrandTemplateSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="name">The name of the template</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseBrandTemplate>> GetBrandTemplateSparseWithHttpInfoAsync(string brand, BrandTemplateName name, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// List brand templates
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search a brand's templates.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>name</term><description>Enum, ✓</description></item><item><term>subject</term><description>String, ✓</description></item><item><term>text</term><description>String, ✓</description></item><item><term>html</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.BrandTemplateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.BrandTemplateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/listBrandTemplates/">API reference</seealso>
        /// <returns>The answer.</returns>
        BrandTemplatesList ListBrandTemplates(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List brand templates
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search a brand's templates.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>name</term><description>Enum, ✓</description></item><item><term>subject</term><description>String, ✓</description></item><item><term>text</term><description>String, ✓</description></item><item><term>html</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.BrandTemplateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.BrandTemplateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/listBrandTemplates/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<BrandTemplatesList> ListBrandTemplatesWithHttpInfo(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List brand templates
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search a brand's templates.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>name</term><description>Enum, ✓</description></item><item><term>subject</term><description>String, ✓</description></item><item><term>text</term><description>String, ✓</description></item><item><term>html</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.BrandTemplateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.BrandTemplateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/listBrandTemplates/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<BrandTemplatesList> ListBrandTemplatesAsync(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List brand templates
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search a brand's templates.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>name</term><description>Enum, ✓</description></item><item><term>subject</term><description>String, ✓</description></item><item><term>text</term><description>String, ✓</description></item><item><term>html</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.BrandTemplateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.BrandTemplateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/listBrandTemplates/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<BrandTemplatesList>> ListBrandTemplatesWithHttpInfoAsync(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListBrandTemplates with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseBrandTemplatesList"/>,
        /// whose properties are all optional, where ListBrandTemplates answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.BrandTemplateFields"/>; at least one.</param>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.BrandTemplateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.BrandTemplateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/listBrandTemplates/">API reference</seealso>
        SparseBrandTemplatesList ListBrandTemplatesSparse(string brand, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListBrandTemplatesSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.BrandTemplateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.BrandTemplateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseBrandTemplatesList> ListBrandTemplatesSparseWithHttpInfo(string brand, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListBrandTemplatesSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.BrandTemplateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.BrandTemplateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseBrandTemplatesList> ListBrandTemplatesSparseAsync(string brand, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListBrandTemplatesSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.BrandTemplateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.BrandTemplateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseBrandTemplatesList>> ListBrandTemplatesSparseWithHttpInfoAsync(string brand, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListBrandTemplates matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountBrandTemplates(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, string? q = default);

        /// <summary>CountBrandTemplates, asynchronously.</summary>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountBrandTemplatesAsync(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListBrandTemplates, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportBrandTemplates, one request.
        /// </remarks>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<BrandTemplatesList> ListBrandTemplatesPages(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListBrandTemplatesPages, asynchronously.</summary>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<BrandTemplatesList> ListBrandTemplatesPagesAsync(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListBrandTemplates, read a page at a time as they are needed: the
        /// entities of ListBrandTemplatesPages, one after another.
        /// </summary>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<BrandTemplate> ListBrandTemplatesAll(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListBrandTemplatesAll, asynchronously.</summary>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<BrandTemplate> ListBrandTemplatesAllAsync(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListBrandTemplates matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseBrandTemplate"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseBrandTemplate> ExportBrandTemplates(string brand, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, string? q = default);

        /// <summary>ExportBrandTemplates, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseBrandTemplate> ExportBrandTemplatesAsync(string brand, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportBrandTemplates written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportBrandTemplates does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportBrandTemplatesTo(System.IO.Stream sink, string brand, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, string? q = default);

        /// <summary>ExportBrandTemplatesTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportBrandTemplatesToAsync(System.IO.Stream sink, string brand, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List Brands
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search brands.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>handle</term><description>String, ✓</description></item><item><term>locale</term><description>Enum, ✓</description></item><item><term>hideOptionalTerms</term><description>Boolean, ✓</description></item><item><term>organization</term><description>String, ✓</description></item><item><term>addressLine</term><description>List &lt;String&gt;</description></item><item><term>postalCode</term><description>String, ✓</description></item><item><term>city</term><description>String, ✓</description></item><item><term>state</term><description>String, ✓</description></item><item><term>country</term><description>String, ✓</description></item><item><term>contactUrl</term><description>String, ✓</description></item><item><term>url</term><description>String, ✓</description></item><item><term>email</term><description>String, ✓</description></item><item><term>contactEmail</term><description>String, ✓</description></item><item><term>replyToEmail</term><description>String, ✓</description></item><item><term>voice</term><description>String, ✓</description></item><item><term>fax</term><description>String, ✓</description></item><item><term>privacyContact</term><description>String, ✓</description></item><item><term>abuseContact</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>spfInvalidSince</term><description>Timestamp, ✓</description></item><item><term>dkimInvalidSince</term><description>Timestamp, ✓</description></item><item><term>dkimSelector</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.BrandFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.BrandOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/listBrands/">API reference</seealso>
        /// <returns>The answer.</returns>
        BrandsList ListBrands(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List Brands
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search brands.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>handle</term><description>String, ✓</description></item><item><term>locale</term><description>Enum, ✓</description></item><item><term>hideOptionalTerms</term><description>Boolean, ✓</description></item><item><term>organization</term><description>String, ✓</description></item><item><term>addressLine</term><description>List &lt;String&gt;</description></item><item><term>postalCode</term><description>String, ✓</description></item><item><term>city</term><description>String, ✓</description></item><item><term>state</term><description>String, ✓</description></item><item><term>country</term><description>String, ✓</description></item><item><term>contactUrl</term><description>String, ✓</description></item><item><term>url</term><description>String, ✓</description></item><item><term>email</term><description>String, ✓</description></item><item><term>contactEmail</term><description>String, ✓</description></item><item><term>replyToEmail</term><description>String, ✓</description></item><item><term>voice</term><description>String, ✓</description></item><item><term>fax</term><description>String, ✓</description></item><item><term>privacyContact</term><description>String, ✓</description></item><item><term>abuseContact</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>spfInvalidSince</term><description>Timestamp, ✓</description></item><item><term>dkimInvalidSince</term><description>Timestamp, ✓</description></item><item><term>dkimSelector</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.BrandFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.BrandOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/listBrands/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<BrandsList> ListBrandsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List Brands
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search brands.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>handle</term><description>String, ✓</description></item><item><term>locale</term><description>Enum, ✓</description></item><item><term>hideOptionalTerms</term><description>Boolean, ✓</description></item><item><term>organization</term><description>String, ✓</description></item><item><term>addressLine</term><description>List &lt;String&gt;</description></item><item><term>postalCode</term><description>String, ✓</description></item><item><term>city</term><description>String, ✓</description></item><item><term>state</term><description>String, ✓</description></item><item><term>country</term><description>String, ✓</description></item><item><term>contactUrl</term><description>String, ✓</description></item><item><term>url</term><description>String, ✓</description></item><item><term>email</term><description>String, ✓</description></item><item><term>contactEmail</term><description>String, ✓</description></item><item><term>replyToEmail</term><description>String, ✓</description></item><item><term>voice</term><description>String, ✓</description></item><item><term>fax</term><description>String, ✓</description></item><item><term>privacyContact</term><description>String, ✓</description></item><item><term>abuseContact</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>spfInvalidSince</term><description>Timestamp, ✓</description></item><item><term>dkimInvalidSince</term><description>Timestamp, ✓</description></item><item><term>dkimSelector</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.BrandFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.BrandOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/listBrands/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<BrandsList> ListBrandsAsync(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List Brands
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search brands.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>handle</term><description>String, ✓</description></item><item><term>locale</term><description>Enum, ✓</description></item><item><term>hideOptionalTerms</term><description>Boolean, ✓</description></item><item><term>organization</term><description>String, ✓</description></item><item><term>addressLine</term><description>List &lt;String&gt;</description></item><item><term>postalCode</term><description>String, ✓</description></item><item><term>city</term><description>String, ✓</description></item><item><term>state</term><description>String, ✓</description></item><item><term>country</term><description>String, ✓</description></item><item><term>contactUrl</term><description>String, ✓</description></item><item><term>url</term><description>String, ✓</description></item><item><term>email</term><description>String, ✓</description></item><item><term>contactEmail</term><description>String, ✓</description></item><item><term>replyToEmail</term><description>String, ✓</description></item><item><term>voice</term><description>String, ✓</description></item><item><term>fax</term><description>String, ✓</description></item><item><term>privacyContact</term><description>String, ✓</description></item><item><term>abuseContact</term><description>String, ✓</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>spfInvalidSince</term><description>Timestamp, ✓</description></item><item><term>dkimInvalidSince</term><description>Timestamp, ✓</description></item><item><term>dkimSelector</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.BrandFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.BrandOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/listBrands/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<BrandsList>> ListBrandsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListBrands with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseBrandsList"/>,
        /// whose properties are all optional, where ListBrands answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.BrandFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.BrandFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.BrandOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/listBrands/">API reference</seealso>
        SparseBrandsList ListBrandsSparse(IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListBrandsSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.BrandFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.BrandOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseBrandsList> ListBrandsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListBrandsSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.BrandFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.BrandOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseBrandsList> ListBrandsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListBrandsSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.BrandFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.BrandOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseBrandsList>> ListBrandsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListBrands matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountBrands(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, string? q = default);

        /// <summary>CountBrands, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountBrandsAsync(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListBrands, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportBrands, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<BrandsList> ListBrandsPages(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListBrandsPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<BrandsList> ListBrandsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListBrands, read a page at a time as they are needed: the
        /// entities of ListBrandsPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<Brand> ListBrandsAll(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListBrandsAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<Brand> ListBrandsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListBrands matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseBrand"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseBrand> ExportBrands(IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, string? q = default);

        /// <summary>ExportBrands, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseBrand> ExportBrandsAsync(IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportBrands written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportBrands does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportBrandsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.BrandFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, string? q = default);

        /// <summary>ExportBrandsTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportBrandsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.BrandFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List locales
        /// </summary>
        /// <remarks>
        /// List all possibles locales than can be used in brand templates
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/listLocales/">API reference</seealso>
        /// <returns>The answer.</returns>
        List<Locale> ListLocales();

        /// <summary>
        /// List locales
        /// </summary>
        /// <remarks>
        /// List all possibles locales than can be used in brand templates
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/listLocales/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<List<Locale>> ListLocalesWithHttpInfo();

        /// <summary>
        /// List locales
        /// </summary>
        /// <remarks>
        /// List all possibles locales than can be used in brand templates
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/listLocales/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<List<Locale>> ListLocalesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// List locales
        /// </summary>
        /// <remarks>
        /// List all possibles locales than can be used in brand templates
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/listLocales/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<List<Locale>>> ListLocalesWithHttpInfoAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// ListLocales, answered from the client's cache for 86400 seconds after the api
        /// answered it. ListLocales itself always asks the api.
        /// </summary>
        List<Locale> ListLocalesCached();

        /// <summary>ListLocalesCached, asynchronously.</summary>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<List<Locale>> ListLocalesCachedAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Preview Brand template
        /// </summary>
        /// <remarks>
        /// Used to preview a brand's template, preview is available for all templates except HEADER and FOOTER templates
        /// </remarks>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="name">The name of the template</param>
        /// <param name="context">The context to request a preview for</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/previewBrandTemplate/">API reference</seealso>
        /// <returns>The answer.</returns>
        BrandTemplatePreview PreviewBrandTemplate(string brand, BrandTemplateName name, string? context = default);

        /// <summary>
        /// Preview Brand template
        /// </summary>
        /// <remarks>
        /// Used to preview a brand's template, preview is available for all templates except HEADER and FOOTER templates
        /// </remarks>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="name">The name of the template</param>
        /// <param name="context">The context to request a preview for</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/previewBrandTemplate/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<BrandTemplatePreview> PreviewBrandTemplateWithHttpInfo(string brand, BrandTemplateName name, string? context = default);

        /// <summary>
        /// Preview Brand template
        /// </summary>
        /// <remarks>
        /// Used to preview a brand's template, preview is available for all templates except HEADER and FOOTER templates
        /// </remarks>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="name">The name of the template</param>
        /// <param name="context">The context to request a preview for</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/previewBrandTemplate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<BrandTemplatePreview> PreviewBrandTemplateAsync(string brand, BrandTemplateName name, string? context = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Preview Brand template
        /// </summary>
        /// <remarks>
        /// Used to preview a brand's template, preview is available for all templates except HEADER and FOOTER templates
        /// </remarks>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="name">The name of the template</param>
        /// <param name="context">The context to request a preview for</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/previewBrandTemplate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<BrandTemplatePreview>> PreviewBrandTemplateWithHttpInfoAsync(string brand, BrandTemplateName name, string? context = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Brand
        /// </summary>
        /// <remarks>
        /// Used to update an existing brand. Only specified fields are updated, to remove an optional field specify it as an empty string ("")
        /// </remarks>
        /// <param name="handle">The brand handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/updateBrand/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse UpdateBrand(string handle, UpdateBrandCommand command);

        /// <summary>
        /// Update Brand
        /// </summary>
        /// <remarks>
        /// Used to update an existing brand. Only specified fields are updated, to remove an optional field specify it as an empty string ("")
        /// </remarks>
        /// <param name="handle">The brand handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/updateBrand/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> UpdateBrandWithHttpInfo(string handle, UpdateBrandCommand command);

        /// <summary>
        /// Update Brand
        /// </summary>
        /// <remarks>
        /// Used to update an existing brand. Only specified fields are updated, to remove an optional field specify it as an empty string ("")
        /// </remarks>
        /// <param name="handle">The brand handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/updateBrand/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> UpdateBrandAsync(string handle, UpdateBrandCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Brand
        /// </summary>
        /// <remarks>
        /// Used to update an existing brand. Only specified fields are updated, to remove an optional field specify it as an empty string ("")
        /// </remarks>
        /// <param name="handle">The brand handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/updateBrand/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> UpdateBrandWithHttpInfoAsync(string handle, UpdateBrandCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update brand template
        /// </summary>
        /// <remarks>
        /// Used to update a template for in the brand
        /// </remarks>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="name">The name of the template</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/updateBrandTemplate/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse UpdateBrandTemplate(string brand, BrandTemplateName name, UpdateBrandTemplateCommand command);

        /// <summary>
        /// Update brand template
        /// </summary>
        /// <remarks>
        /// Used to update a template for in the brand
        /// </remarks>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="name">The name of the template</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/updateBrandTemplate/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> UpdateBrandTemplateWithHttpInfo(string brand, BrandTemplateName name, UpdateBrandTemplateCommand command);

        /// <summary>
        /// Update brand template
        /// </summary>
        /// <remarks>
        /// Used to update a template for in the brand
        /// </remarks>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="name">The name of the template</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/updateBrandTemplate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> UpdateBrandTemplateAsync(string brand, BrandTemplateName name, UpdateBrandTemplateCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update brand template
        /// </summary>
        /// <remarks>
        /// Used to update a template for in the brand
        /// </remarks>
        /// <param name="brand">The handle of the brand</param>
        /// <param name="name">The name of the template</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/brands/updateBrandTemplate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> UpdateBrandTemplateWithHttpInfoAsync(string brand, BrandTemplateName name, UpdateBrandTemplateCommand command, CancellationToken cancellationToken = default);

    }

    internal sealed class BrandsApi : IBrandsApi
    {
        private readonly ApiClient _client;
        private readonly string? _customer;
        private readonly ICacheProvider _cache;

        internal BrandsApi(ApiClient client, string? customer, ICacheProvider cache)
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

        /// <summary>The request of CreateBrand, which every variant of it sends.</summary>
        private RequestOptions CreateBrandRequest(string handle, CreateBrandCommand command)
        {
            if (handle == null) throw new ArgumentNullException(nameof(handle));
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            options.PathParameters.Add("handle", ClientUtils.ParameterToString(handle));
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse CreateBrand(string handle, CreateBrandCommand command)
        {
            var response = CreateBrandWithHttpInfo(handle, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> CreateBrandWithHttpInfo(string handle, CreateBrandCommand command) =>
            Checked("CreateBrand", _client.Send<object>("POST", "/customers/{customer}/brands/{handle}", CreateBrandRequest(handle, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> CreateBrandAsync(string handle, CreateBrandCommand command, CancellationToken cancellationToken = default)
        {
            var response = await CreateBrandWithHttpInfoAsync(handle, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> CreateBrandWithHttpInfoAsync(string handle, CreateBrandCommand command, CancellationToken cancellationToken = default) =>
            Checked("CreateBrand", await _client.SendAsync<object>("POST", "/customers/{customer}/brands/{handle}", CreateBrandRequest(handle, command), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of DeleteBrand, which every variant of it sends.</summary>
        private RequestOptions DeleteBrandRequest(string handle)
        {
            if (handle == null) throw new ArgumentNullException(nameof(handle));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            options.PathParameters.Add("handle", ClientUtils.ParameterToString(handle));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse DeleteBrand(string handle)
        {
            var response = DeleteBrandWithHttpInfo(handle);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> DeleteBrandWithHttpInfo(string handle) =>
            Checked("DeleteBrand", _client.Send<object>("DELETE", "/customers/{customer}/brands/{handle}", DeleteBrandRequest(handle)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> DeleteBrandAsync(string handle, CancellationToken cancellationToken = default)
        {
            var response = await DeleteBrandWithHttpInfoAsync(handle, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> DeleteBrandWithHttpInfoAsync(string handle, CancellationToken cancellationToken = default) =>
            Checked("DeleteBrand", await _client.SendAsync<object>("DELETE", "/customers/{customer}/brands/{handle}", DeleteBrandRequest(handle), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetBrand, which every variant of it sends.</summary>
        private RequestOptions GetBrandRequest(string handle, string? fields = null)
        {
            if (handle == null) throw new ArgumentNullException(nameof(handle));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            options.PathParameters.Add("handle", ClientUtils.ParameterToString(handle));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public Brand GetBrand(string handle)
        {
            var response = GetBrandWithHttpInfo(handle);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<Brand> GetBrandWithHttpInfo(string handle) =>
            Checked("GetBrand", _client.Send<Brand>("GET", "/customers/{customer}/brands/{handle}", GetBrandRequest(handle)));

        /// <inheritdoc/>
        public async Task<Brand> GetBrandAsync(string handle, CancellationToken cancellationToken = default)
        {
            var response = await GetBrandWithHttpInfoAsync(handle, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<Brand>> GetBrandWithHttpInfoAsync(string handle, CancellationToken cancellationToken = default) =>
            Checked("GetBrand", await _client.SendAsync<Brand>("GET", "/customers/{customer}/brands/{handle}", GetBrandRequest(handle), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseBrand GetBrandSparse(string handle, IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields) =>
            GetBrandSparseWithHttpInfo(handle, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseBrand> GetBrandSparseWithHttpInfo(string handle, IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields) =>
            Checked("GetBrandSparse", _client.Send<SparseBrand>("GET", "/customers/{customer}/brands/{handle}", GetBrandRequest(handle, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseBrand> GetBrandSparseAsync(string handle, IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetBrandSparseWithHttpInfoAsync(handle, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseBrand>> GetBrandSparseWithHttpInfoAsync(string handle, IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetBrandSparse", await _client.SendAsync<SparseBrand>("GET", "/customers/{customer}/brands/{handle}", GetBrandRequest(handle, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetBrandTemplate, which every variant of it sends.</summary>
        private RequestOptions GetBrandTemplateRequest(string brand, BrandTemplateName name, string? fields = null)
        {
            if (brand == null) throw new ArgumentNullException(nameof(brand));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            options.PathParameters.Add("brand", ClientUtils.ParameterToString(brand));
            options.PathParameters.Add("name", ClientUtils.ParameterToString(name));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public BrandTemplate GetBrandTemplate(string brand, BrandTemplateName name)
        {
            var response = GetBrandTemplateWithHttpInfo(brand, name);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<BrandTemplate> GetBrandTemplateWithHttpInfo(string brand, BrandTemplateName name) =>
            Checked("GetBrandTemplate", _client.Send<BrandTemplate>("GET", "/customers/{customer}/brands/{brand}/templates/{name}", GetBrandTemplateRequest(brand, name)));

        /// <inheritdoc/>
        public async Task<BrandTemplate> GetBrandTemplateAsync(string brand, BrandTemplateName name, CancellationToken cancellationToken = default)
        {
            var response = await GetBrandTemplateWithHttpInfoAsync(brand, name, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<BrandTemplate>> GetBrandTemplateWithHttpInfoAsync(string brand, BrandTemplateName name, CancellationToken cancellationToken = default) =>
            Checked("GetBrandTemplate", await _client.SendAsync<BrandTemplate>("GET", "/customers/{customer}/brands/{brand}/templates/{name}", GetBrandTemplateRequest(brand, name), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseBrandTemplate GetBrandTemplateSparse(string brand, BrandTemplateName name, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields) =>
            GetBrandTemplateSparseWithHttpInfo(brand, name, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseBrandTemplate> GetBrandTemplateSparseWithHttpInfo(string brand, BrandTemplateName name, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields) =>
            Checked("GetBrandTemplateSparse", _client.Send<SparseBrandTemplate>("GET", "/customers/{customer}/brands/{brand}/templates/{name}", GetBrandTemplateRequest(brand, name, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseBrandTemplate> GetBrandTemplateSparseAsync(string brand, BrandTemplateName name, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetBrandTemplateSparseWithHttpInfoAsync(brand, name, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseBrandTemplate>> GetBrandTemplateSparseWithHttpInfoAsync(string brand, BrandTemplateName name, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetBrandTemplateSparse", await _client.SendAsync<SparseBrandTemplate>("GET", "/customers/{customer}/brands/{brand}/templates/{name}", GetBrandTemplateRequest(brand, name, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of ListBrandTemplates, which every variant of it sends.</summary>
        private RequestOptions ListBrandTemplatesRequest(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
        {
            if (brand == null) throw new ArgumentNullException(nameof(brand));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            options.PathParameters.Add("brand", ClientUtils.ParameterToString(brand));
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
        public BrandTemplatesList ListBrandTemplates(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListBrandTemplatesWithHttpInfo(brand, filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<BrandTemplatesList> ListBrandTemplatesWithHttpInfo(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListBrandTemplates", _client.Send<BrandTemplatesList>("GET", "/customers/{customer}/brands/{brand}/templates", ListBrandTemplatesRequest(brand, filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<BrandTemplatesList> ListBrandTemplatesAsync(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListBrandTemplatesWithHttpInfoAsync(brand, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<BrandTemplatesList>> ListBrandTemplatesWithHttpInfoAsync(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListBrandTemplates", await _client.SendAsync<BrandTemplatesList>("GET", "/customers/{customer}/brands/{brand}/templates", ListBrandTemplatesRequest(brand, filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseBrandTemplatesList ListBrandTemplatesSparse(string brand, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListBrandTemplatesSparseWithHttpInfo(brand, fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseBrandTemplatesList> ListBrandTemplatesSparseWithHttpInfo(string brand, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListBrandTemplatesSparse", _client.Send<SparseBrandTemplatesList>("GET", "/customers/{customer}/brands/{brand}/templates", ListBrandTemplatesRequest(brand, filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseBrandTemplatesList> ListBrandTemplatesSparseAsync(string brand, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListBrandTemplatesSparseWithHttpInfoAsync(brand, fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseBrandTemplatesList>> ListBrandTemplatesSparseWithHttpInfoAsync(string brand, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListBrandTemplatesSparse", await _client.SendAsync<SparseBrandTemplatesList>("GET", "/customers/{customer}/brands/{brand}/templates", ListBrandTemplatesRequest(brand, filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountBrandTemplates(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListBrandTemplates", ListBrandTemplates(brand, filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountBrandTemplatesAsync(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListBrandTemplates", (await ListBrandTemplatesAsync(brand, filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<BrandTemplatesList> ListBrandTemplatesPages(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListBrandTemplates(brand, filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<BrandTemplatesList> ListBrandTemplatesPagesAsync(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListBrandTemplatesAsync(brand, filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<BrandTemplate> ListBrandTemplatesAll(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListBrandTemplatesPages(brand, filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<BrandTemplate> ListBrandTemplatesAllAsync(string brand, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListBrandTemplatesPagesAsync(brand, filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListBrandTemplates: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListBrandTemplatesExportRequest(string brand, string? fields, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order, string? q)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("customer", RequireCustomer());
            options.PathParameters.Add("brand", ClientUtils.ParameterToString(brand));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            options.QueryParameters.Add("export", "true");
            if (order != null) options.QueryParameters.Add(Filter.OrderToMultiMap("order", order));
            if (q != null) options.QueryParameters.Add("q", q);
            // one query parameter per condition, in the order given, as the listing sends them
            if (filter != null) options.QueryParameters.Add(Filter.ToMultiMap(filter));
            PlaceholderGuard.Refuse(options);
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/customers/{customer}/brands/{brand}/templates", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseBrandTemplate> ExportBrandTemplates(string brand, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, string? q = default)
        {
            var request = ListBrandTemplatesExportRequest(brand, Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseBrandTemplate>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseBrandTemplate> ExportBrandTemplatesAsync(string brand, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListBrandTemplatesExportRequest(brand, Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseBrandTemplate>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportBrandTemplatesTo(System.IO.Stream sink, string brand, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListBrandTemplatesExportRequest(brand, Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportBrandTemplatesToAsync(System.IO.Stream sink, string brand, IEnumerable<Field<RealtimeRegister.Model.BrandTemplateFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.BrandTemplateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandTemplateFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListBrandTemplatesExportRequest(brand, Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>The request of ListBrands, which every variant of it sends.</summary>
        private RequestOptions ListBrandsRequest(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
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
        public BrandsList ListBrands(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListBrandsWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<BrandsList> ListBrandsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListBrands", _client.Send<BrandsList>("GET", "/customers/{customer}/brands", ListBrandsRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<BrandsList> ListBrandsAsync(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListBrandsWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<BrandsList>> ListBrandsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListBrands", await _client.SendAsync<BrandsList>("GET", "/customers/{customer}/brands", ListBrandsRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseBrandsList ListBrandsSparse(IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListBrandsSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseBrandsList> ListBrandsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListBrandsSparse", _client.Send<SparseBrandsList>("GET", "/customers/{customer}/brands", ListBrandsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseBrandsList> ListBrandsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListBrandsSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseBrandsList>> ListBrandsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListBrandsSparse", await _client.SendAsync<SparseBrandsList>("GET", "/customers/{customer}/brands", ListBrandsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountBrands(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListBrands", ListBrands(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountBrandsAsync(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListBrands", (await ListBrandsAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<BrandsList> ListBrandsPages(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListBrands(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<BrandsList> ListBrandsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListBrandsAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<Brand> ListBrandsAll(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListBrandsPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<Brand> ListBrandsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListBrandsPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListBrands: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListBrandsExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order, string? q)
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
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/customers/{customer}/brands", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseBrand> ExportBrands(IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, string? q = default)
        {
            var request = ListBrandsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseBrand>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseBrand> ExportBrandsAsync(IEnumerable<Field<RealtimeRegister.Model.BrandFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListBrandsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseBrand>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportBrandsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.BrandFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListBrandsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportBrandsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.BrandFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.BrandFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.BrandFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListBrandsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>The request of ListLocales, which every variant of it sends.</summary>
        private RequestOptions ListLocalesRequest()
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public List<Locale> ListLocales()
        {
            var response = ListLocalesWithHttpInfo();
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<List<Locale>> ListLocalesWithHttpInfo() =>
            Checked("ListLocales", _client.Send<List<Locale>>("GET", "/brands/locales", ListLocalesRequest()));

        /// <inheritdoc/>
        public async Task<List<Locale>> ListLocalesAsync(CancellationToken cancellationToken = default)
        {
            var response = await ListLocalesWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<List<Locale>>> ListLocalesWithHttpInfoAsync(CancellationToken cancellationToken = default) =>
            Checked("ListLocales", await _client.SendAsync<List<Locale>>("GET", "/brands/locales", ListLocalesRequest(), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public List<Locale> ListLocalesCached() =>
            Sync.Run(() => ListLocalesCachedAsync(CancellationToken.None));

        /// <inheritdoc/>
        public async Task<List<Locale>> ListLocalesCachedAsync(CancellationToken cancellationToken = default)
        {
            // the base url first: one cache can serve clients of two environments with one customer handle
            var key = Caching.Key(_client.BaseUrl, _customer, "ListLocales");
            if (Caching.Read<List<Locale>>(await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false)) is { } cached)
            {
                return cached;
            }
            var result = await ListLocalesAsync(cancellationToken).ConfigureAwait(false);
            // the answer as text, so a caller changing the model it was handed cannot change the cache
            await _cache.SetAsync(key, Json.Serialize(result), TimeSpan.FromSeconds(86400), cancellationToken).ConfigureAwait(false);
            return result;
        }

        /// <summary>The request of PreviewBrandTemplate, which every variant of it sends.</summary>
        private RequestOptions PreviewBrandTemplateRequest(string brand, BrandTemplateName name, string? context)
        {
            if (brand == null) throw new ArgumentNullException(nameof(brand));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            options.PathParameters.Add("brand", ClientUtils.ParameterToString(brand));
            options.PathParameters.Add("name", ClientUtils.ParameterToString(name));
            if (context != null)
            options.QueryParameters.Add("context", ClientUtils.ParameterToString(context));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public BrandTemplatePreview PreviewBrandTemplate(string brand, BrandTemplateName name, string? context = default)
        {
            var response = PreviewBrandTemplateWithHttpInfo(brand, name, context);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<BrandTemplatePreview> PreviewBrandTemplateWithHttpInfo(string brand, BrandTemplateName name, string? context = default) =>
            Checked("PreviewBrandTemplate", _client.Send<BrandTemplatePreview>("GET", "/customers/{customer}/brands/{brand}/templates/{name}/preview", PreviewBrandTemplateRequest(brand, name, context)));

        /// <inheritdoc/>
        public async Task<BrandTemplatePreview> PreviewBrandTemplateAsync(string brand, BrandTemplateName name, string? context = default, CancellationToken cancellationToken = default)
        {
            var response = await PreviewBrandTemplateWithHttpInfoAsync(brand, name, context, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<BrandTemplatePreview>> PreviewBrandTemplateWithHttpInfoAsync(string brand, BrandTemplateName name, string? context = default, CancellationToken cancellationToken = default) =>
            Checked("PreviewBrandTemplate", await _client.SendAsync<BrandTemplatePreview>("GET", "/customers/{customer}/brands/{brand}/templates/{name}/preview", PreviewBrandTemplateRequest(brand, name, context), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of UpdateBrand, which every variant of it sends.</summary>
        private RequestOptions UpdateBrandRequest(string handle, UpdateBrandCommand command)
        {
            if (handle == null) throw new ArgumentNullException(nameof(handle));
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            options.PathParameters.Add("handle", ClientUtils.ParameterToString(handle));
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse UpdateBrand(string handle, UpdateBrandCommand command)
        {
            var response = UpdateBrandWithHttpInfo(handle, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> UpdateBrandWithHttpInfo(string handle, UpdateBrandCommand command) =>
            Checked("UpdateBrand", _client.Send<object>("POST", "/customers/{customer}/brands/{handle}/update", UpdateBrandRequest(handle, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> UpdateBrandAsync(string handle, UpdateBrandCommand command, CancellationToken cancellationToken = default)
        {
            var response = await UpdateBrandWithHttpInfoAsync(handle, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> UpdateBrandWithHttpInfoAsync(string handle, UpdateBrandCommand command, CancellationToken cancellationToken = default) =>
            Checked("UpdateBrand", await _client.SendAsync<object>("POST", "/customers/{customer}/brands/{handle}/update", UpdateBrandRequest(handle, command), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of UpdateBrandTemplate, which every variant of it sends.</summary>
        private RequestOptions UpdateBrandTemplateRequest(string brand, BrandTemplateName name, UpdateBrandTemplateCommand command)
        {
            if (brand == null) throw new ArgumentNullException(nameof(brand));
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            options.PathParameters.Add("brand", ClientUtils.ParameterToString(brand));
            options.PathParameters.Add("name", ClientUtils.ParameterToString(name));
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse UpdateBrandTemplate(string brand, BrandTemplateName name, UpdateBrandTemplateCommand command)
        {
            var response = UpdateBrandTemplateWithHttpInfo(brand, name, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> UpdateBrandTemplateWithHttpInfo(string brand, BrandTemplateName name, UpdateBrandTemplateCommand command) =>
            Checked("UpdateBrandTemplate", _client.Send<object>("POST", "/customers/{customer}/brands/{brand}/templates/{name}/update", UpdateBrandTemplateRequest(brand, name, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> UpdateBrandTemplateAsync(string brand, BrandTemplateName name, UpdateBrandTemplateCommand command, CancellationToken cancellationToken = default)
        {
            var response = await UpdateBrandTemplateWithHttpInfoAsync(brand, name, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> UpdateBrandTemplateWithHttpInfoAsync(string brand, BrandTemplateName name, UpdateBrandTemplateCommand command, CancellationToken cancellationToken = default) =>
            Checked("UpdateBrandTemplate", await _client.SendAsync<object>("POST", "/customers/{customer}/brands/{brand}/templates/{name}/update", UpdateBrandTemplateRequest(brand, name, command), cancellationToken).ConfigureAwait(false));
    }
}
