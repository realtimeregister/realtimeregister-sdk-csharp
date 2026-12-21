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
    /// The Ssl operations: <c>client.Ssl</c>.
    /// </summary>
    public interface ISslApi
    {
        /// <summary>
        /// Decode CSR
        /// </summary>
        /// <remarks>
        /// Used to decode a Certificate Signing Request.
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/decodeCsr/">API reference</seealso>
        /// <returns>The answer.</returns>
        CsrInfoResponse DecodeCsr(DecodeCsrCommand command);

        /// <summary>
        /// Decode CSR
        /// </summary>
        /// <remarks>
        /// Used to decode a Certificate Signing Request.
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/decodeCsr/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<CsrInfoResponse> DecodeCsrWithHttpInfo(DecodeCsrCommand command);

        /// <summary>
        /// Decode CSR
        /// </summary>
        /// <remarks>
        /// Used to decode a Certificate Signing Request.
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/decodeCsr/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<CsrInfoResponse> DecodeCsrAsync(DecodeCsrCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Decode CSR
        /// </summary>
        /// <remarks>
        /// Used to decode a Certificate Signing Request.
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/decodeCsr/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<CsrInfoResponse>> DecodeCsrWithHttpInfoAsync(DecodeCsrCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Download
        /// </summary>
        /// <remarks>
        /// Used to download a certificate
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="format">The format to download the certificate in</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/downloadCertificate/">API reference</seealso>
        /// <returns>The bytes the base64 body decodes to (DownloadCertificateWithHttpInfo keeps the base64 text). A body that is not base64 is an <see cref="RealtimeRegister.Client.ApiException"/>.</returns>
        byte[] DownloadCertificate(long certificateId, CertificateFormat? format = default);

        /// <summary>
        /// Download
        /// </summary>
        /// <remarks>
        /// Used to download a certificate
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="format">The format to download the certificate in</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/downloadCertificate/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body as the api sent it, base64 text.</returns>
        ApiResponse<byte[]> DownloadCertificateWithHttpInfo(long certificateId, CertificateFormat? format = default);

        /// <summary>
        /// Download
        /// </summary>
        /// <remarks>
        /// Used to download a certificate
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="format">The format to download the certificate in</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/downloadCertificate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The bytes the base64 body decodes to (DownloadCertificateWithHttpInfo keeps the base64 text). A body that is not base64 is an <see cref="RealtimeRegister.Client.ApiException"/>.</returns>
        Task<byte[]> DownloadCertificateAsync(long certificateId, CertificateFormat? format = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Download
        /// </summary>
        /// <remarks>
        /// Used to download a certificate
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="format">The format to download the certificate in</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/downloadCertificate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body as the api sent it, base64 text.</returns>
        Task<ApiResponse<byte[]>> DownloadCertificateWithHttpInfoAsync(long certificateId, CertificateFormat? format = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Generate authKey
        /// </summary>
        /// <remarks>
        /// Used to generate an authKey for immediate issuance certificates.
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/generateAuthKey/">API reference</seealso>
        /// <returns>The answer.</returns>
        AuthKeyResponse GenerateAuthKey(GenerateAuthKeyCommand command);

        /// <summary>
        /// Generate authKey
        /// </summary>
        /// <remarks>
        /// Used to generate an authKey for immediate issuance certificates.
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/generateAuthKey/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<AuthKeyResponse> GenerateAuthKeyWithHttpInfo(GenerateAuthKeyCommand command);

        /// <summary>
        /// Generate authKey
        /// </summary>
        /// <remarks>
        /// Used to generate an authKey for immediate issuance certificates.
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/generateAuthKey/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<AuthKeyResponse> GenerateAuthKeyAsync(GenerateAuthKeyCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Generate authKey
        /// </summary>
        /// <remarks>
        /// Used to generate an authKey for immediate issuance certificates.
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/generateAuthKey/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<AuthKeyResponse>> GenerateAuthKeyWithHttpInfoAsync(GenerateAuthKeyCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get
        /// </summary>
        /// <remarks>
        /// Used to get information about a certificate
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/getCertificate/">API reference</seealso>
        /// <returns>The answer.</returns>
        Certificate GetCertificate(long certificateId);

        /// <summary>
        /// Get
        /// </summary>
        /// <remarks>
        /// Used to get information about a certificate
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/getCertificate/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<Certificate> GetCertificateWithHttpInfo(long certificateId);

        /// <summary>
        /// Get
        /// </summary>
        /// <remarks>
        /// Used to get information about a certificate
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/getCertificate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<Certificate> GetCertificateAsync(long certificateId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get
        /// </summary>
        /// <remarks>
        /// Used to get information about a certificate
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/getCertificate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<Certificate>> GetCertificateWithHttpInfoAsync(long certificateId, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetCertificate with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseCertificate"/>,
        /// whose properties are all optional, where GetCertificate answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.CertificateFields"/>; at least one.</param>
        /// <param name="certificateId">The certificate ID</param>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/getCertificate/">API reference</seealso>
        SparseCertificate GetCertificateSparse(long certificateId, IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields);

        /// <summary>GetCertificateSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="certificateId">The certificate ID</param>
        ApiResponse<SparseCertificate> GetCertificateSparseWithHttpInfo(long certificateId, IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields);

        /// <summary>GetCertificateSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseCertificate> GetCertificateSparseAsync(long certificateId, IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetCertificateSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseCertificate>> GetCertificateSparseWithHttpInfoAsync(long certificateId, IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get SSL Product
        /// </summary>
        /// <remarks>
        /// Used to get information about a SSL product
        /// </remarks>
        /// <param name="product">SSL product identifier</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/getSslProduct/">API reference</seealso>
        /// <returns>The answer.</returns>
        SslProduct GetSslProduct(string product);

        /// <summary>
        /// Get SSL Product
        /// </summary>
        /// <remarks>
        /// Used to get information about a SSL product
        /// </remarks>
        /// <param name="product">SSL product identifier</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/getSslProduct/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<SslProduct> GetSslProductWithHttpInfo(string product);

        /// <summary>
        /// Get SSL Product
        /// </summary>
        /// <remarks>
        /// Used to get information about a SSL product
        /// </remarks>
        /// <param name="product">SSL product identifier</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/getSslProduct/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<SslProduct> GetSslProductAsync(string product, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get SSL Product
        /// </summary>
        /// <remarks>
        /// Used to get information about a SSL product
        /// </remarks>
        /// <param name="product">SSL product identifier</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/getSslProduct/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<SslProduct>> GetSslProductWithHttpInfoAsync(string product, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetSslProduct with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseSslProduct"/>,
        /// whose properties are all optional, where GetSslProduct answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.SslProductFields"/>; at least one.</param>
        /// <param name="product">SSL product identifier</param>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/getSslProduct/">API reference</seealso>
        SparseSslProduct GetSslProductSparse(string product, IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields);

        /// <summary>GetSslProductSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="product">SSL product identifier</param>
        ApiResponse<SparseSslProduct> GetSslProductSparseWithHttpInfo(string product, IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields);

        /// <summary>GetSslProductSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="product">SSL product identifier</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseSslProduct> GetSslProductSparseAsync(string product, IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetSslProductSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="product">SSL product identifier</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseSslProduct>> GetSslProductSparseWithHttpInfoAsync(string product, IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetSslProduct, answered from the client's cache for 86400 seconds after the api
        /// answered it. GetSslProduct itself always asks the api.
        /// </summary>
        /// <param name="product">SSL product identifier</param>
        SslProduct GetSslProductCached(string product);

        /// <summary>GetSslProductCached, asynchronously.</summary>
        /// <param name="product">SSL product identifier</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SslProduct> GetSslProductCachedAsync(string product, CancellationToken cancellationToken = default);

        /// <summary>
        /// Import SSL certificate
        /// </summary>
        /// <remarks>
        /// Existing SSL certificates can be imported when migrating to Realtime Register. This can help maintain a complete overview of your certificates.
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/importCertificate/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse ImportCertificate(ImportCertificateCommand command);

        /// <summary>
        /// Import SSL certificate
        /// </summary>
        /// <remarks>
        /// Existing SSL certificates can be imported when migrating to Realtime Register. This can help maintain a complete overview of your certificates.
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/importCertificate/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> ImportCertificateWithHttpInfo(ImportCertificateCommand command);

        /// <summary>
        /// Import SSL certificate
        /// </summary>
        /// <remarks>
        /// Existing SSL certificates can be imported when migrating to Realtime Register. This can help maintain a complete overview of your certificates.
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/importCertificate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> ImportCertificateAsync(ImportCertificateCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Import SSL certificate
        /// </summary>
        /// <remarks>
        /// Existing SSL certificates can be imported when migrating to Realtime Register. This can help maintain a complete overview of your certificates.
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/importCertificate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> ImportCertificateWithHttpInfoAsync(ImportCertificateCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// List certificates
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search certificates.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>domainName</term><description>String, ✓</description></item><item><term>validationType</term><description>Enum, ✓</description></item><item><term>certificateType</term><description>Enum, ✓</description></item><item><term>product</term><description>String, ✓</description></item><item><term>organization</term><description>String, ✓</description></item><item><term>department</term><description>String, ✓</description></item><item><term>providerId</term><description>String, ✓</description></item><item><term>postalCode</term><description>String, ✓</description></item><item><term>city</term><description>String, ✓</description></item><item><term>state</term><description>String, ✓</description></item><item><term>country</term><description>String, ✓</description></item><item><term>startDate</term><description>Timestamp, ✓</description></item><item><term>expiryDate</term><description>Timestamp, ✓</description></item><item><term>subscriptionEndDate</term><description>Timestamp, ✓</description></item><item><term>contact</term><description>String, ✓</description></item><item><term>coc</term><description>String, ✓</description></item><item><term>status</term><description>Enum, ✓</description></item><item><term>publicKeyAlgorithm</term><description>Enum, ✓</description></item><item><term>publicKeySize</term><description>Integer, ✓</description></item><item><term>fingerprint</term><description>String, ✓</description></item><item><term>process</term><description>Integer, ✓</description></item><item><term>addressLine</term><description>List &lt;String&gt;</description></item><item><term>san</term><description>List &lt;String&gt;</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.CertificateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.CertificateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/listCertificates/">API reference</seealso>
        /// <returns>The answer.</returns>
        CertificatesList ListCertificates(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List certificates
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search certificates.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>domainName</term><description>String, ✓</description></item><item><term>validationType</term><description>Enum, ✓</description></item><item><term>certificateType</term><description>Enum, ✓</description></item><item><term>product</term><description>String, ✓</description></item><item><term>organization</term><description>String, ✓</description></item><item><term>department</term><description>String, ✓</description></item><item><term>providerId</term><description>String, ✓</description></item><item><term>postalCode</term><description>String, ✓</description></item><item><term>city</term><description>String, ✓</description></item><item><term>state</term><description>String, ✓</description></item><item><term>country</term><description>String, ✓</description></item><item><term>startDate</term><description>Timestamp, ✓</description></item><item><term>expiryDate</term><description>Timestamp, ✓</description></item><item><term>subscriptionEndDate</term><description>Timestamp, ✓</description></item><item><term>contact</term><description>String, ✓</description></item><item><term>coc</term><description>String, ✓</description></item><item><term>status</term><description>Enum, ✓</description></item><item><term>publicKeyAlgorithm</term><description>Enum, ✓</description></item><item><term>publicKeySize</term><description>Integer, ✓</description></item><item><term>fingerprint</term><description>String, ✓</description></item><item><term>process</term><description>Integer, ✓</description></item><item><term>addressLine</term><description>List &lt;String&gt;</description></item><item><term>san</term><description>List &lt;String&gt;</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.CertificateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.CertificateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/listCertificates/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<CertificatesList> ListCertificatesWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List certificates
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search certificates.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>domainName</term><description>String, ✓</description></item><item><term>validationType</term><description>Enum, ✓</description></item><item><term>certificateType</term><description>Enum, ✓</description></item><item><term>product</term><description>String, ✓</description></item><item><term>organization</term><description>String, ✓</description></item><item><term>department</term><description>String, ✓</description></item><item><term>providerId</term><description>String, ✓</description></item><item><term>postalCode</term><description>String, ✓</description></item><item><term>city</term><description>String, ✓</description></item><item><term>state</term><description>String, ✓</description></item><item><term>country</term><description>String, ✓</description></item><item><term>startDate</term><description>Timestamp, ✓</description></item><item><term>expiryDate</term><description>Timestamp, ✓</description></item><item><term>subscriptionEndDate</term><description>Timestamp, ✓</description></item><item><term>contact</term><description>String, ✓</description></item><item><term>coc</term><description>String, ✓</description></item><item><term>status</term><description>Enum, ✓</description></item><item><term>publicKeyAlgorithm</term><description>Enum, ✓</description></item><item><term>publicKeySize</term><description>Integer, ✓</description></item><item><term>fingerprint</term><description>String, ✓</description></item><item><term>process</term><description>Integer, ✓</description></item><item><term>addressLine</term><description>List &lt;String&gt;</description></item><item><term>san</term><description>List &lt;String&gt;</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.CertificateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.CertificateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/listCertificates/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<CertificatesList> ListCertificatesAsync(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List certificates
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search certificates.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>domainName</term><description>String, ✓</description></item><item><term>validationType</term><description>Enum, ✓</description></item><item><term>certificateType</term><description>Enum, ✓</description></item><item><term>product</term><description>String, ✓</description></item><item><term>organization</term><description>String, ✓</description></item><item><term>department</term><description>String, ✓</description></item><item><term>providerId</term><description>String, ✓</description></item><item><term>postalCode</term><description>String, ✓</description></item><item><term>city</term><description>String, ✓</description></item><item><term>state</term><description>String, ✓</description></item><item><term>country</term><description>String, ✓</description></item><item><term>startDate</term><description>Timestamp, ✓</description></item><item><term>expiryDate</term><description>Timestamp, ✓</description></item><item><term>subscriptionEndDate</term><description>Timestamp, ✓</description></item><item><term>contact</term><description>String, ✓</description></item><item><term>coc</term><description>String, ✓</description></item><item><term>status</term><description>Enum, ✓</description></item><item><term>publicKeyAlgorithm</term><description>Enum, ✓</description></item><item><term>publicKeySize</term><description>Integer, ✓</description></item><item><term>fingerprint</term><description>String, ✓</description></item><item><term>process</term><description>Integer, ✓</description></item><item><term>addressLine</term><description>List &lt;String&gt;</description></item><item><term>san</term><description>List &lt;String&gt;</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.CertificateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.CertificateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/listCertificates/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<CertificatesList>> ListCertificatesWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListCertificates with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseCertificatesList"/>,
        /// whose properties are all optional, where ListCertificates answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.CertificateFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.CertificateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.CertificateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/listCertificates/">API reference</seealso>
        SparseCertificatesList ListCertificatesSparse(IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListCertificatesSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.CertificateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.CertificateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseCertificatesList> ListCertificatesSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListCertificatesSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.CertificateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.CertificateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseCertificatesList> ListCertificatesSparseAsync(IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListCertificatesSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.CertificateFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.CertificateOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseCertificatesList>> ListCertificatesSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListCertificates matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountCertificates(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, string? q = default);

        /// <summary>CountCertificates, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountCertificatesAsync(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListCertificates, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportCertificates, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<CertificatesList> ListCertificatesPages(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListCertificatesPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<CertificatesList> ListCertificatesPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListCertificates, read a page at a time as they are needed: the
        /// entities of ListCertificatesPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<Certificate> ListCertificatesAll(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListCertificatesAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<Certificate> ListCertificatesAllAsync(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListCertificates matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseCertificate"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseCertificate> ExportCertificates(IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, string? q = default);

        /// <summary>ExportCertificates, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseCertificate> ExportCertificatesAsync(IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportCertificates written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportCertificates does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportCertificatesTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.CertificateFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, string? q = default);

        /// <summary>ExportCertificatesTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportCertificatesToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.CertificateFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List DCV email addresses
        /// </summary>
        /// <remarks>
        /// Used to get a list of the email addresses that can be used for email based domain control validation
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="product">The product to get the email addresses for, this determines the certificate authority that is asked</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/listDcvEmailAddresses/">API reference</seealso>
        /// <returns>The answer.</returns>
        List<string> ListDcvEmailAddresses(string domainName, string? product = default);

        /// <summary>
        /// List DCV email addresses
        /// </summary>
        /// <remarks>
        /// Used to get a list of the email addresses that can be used for email based domain control validation
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="product">The product to get the email addresses for, this determines the certificate authority that is asked</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/listDcvEmailAddresses/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<List<string>> ListDcvEmailAddressesWithHttpInfo(string domainName, string? product = default);

        /// <summary>
        /// List DCV email addresses
        /// </summary>
        /// <remarks>
        /// Used to get a list of the email addresses that can be used for email based domain control validation
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="product">The product to get the email addresses for, this determines the certificate authority that is asked</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/listDcvEmailAddresses/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<List<string>> ListDcvEmailAddressesAsync(string domainName, string? product = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List DCV email addresses
        /// </summary>
        /// <remarks>
        /// Used to get a list of the email addresses that can be used for email based domain control validation
        /// </remarks>
        /// <param name="domainName">The domain name</param>
        /// <param name="product">The product to get the email addresses for, this determines the certificate authority that is asked</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/listDcvEmailAddresses/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<List<string>>> ListDcvEmailAddressesWithHttpInfoAsync(string domainName, string? product = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List SSL Products
        /// </summary>
        /// <remarks>
        /// <para>Used to list ssl products.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>product</term><description>String, ✓</description></item><item><term>brand</term><description>String, ✓</description></item><item><term>name</term><description>String, ✓</description></item><item><term>validationType</term><description>Enum, ✓</description></item><item><term>certificateType</term><description>Enum, ✓</description></item><item><term>features</term><description>List &lt;Enum&gt;</description></item><item><term>periods</term><description>List &lt;Integer&gt;</description></item><item><term>renewFrom</term><description>List &lt;String&gt;</description></item><item><term>warranty</term><description>Integer, ✓</description></item><item><term>issueTime</term><description>String, ✓</description></item><item><term>includedDomains</term><description>Integer, ✓</description></item><item><term>maxDomains</term><description>Integer, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SslProductFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SslProductOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/listSslProducts/">API reference</seealso>
        /// <returns>The answer.</returns>
        SslProductsList ListSslProducts(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List SSL Products
        /// </summary>
        /// <remarks>
        /// <para>Used to list ssl products.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>product</term><description>String, ✓</description></item><item><term>brand</term><description>String, ✓</description></item><item><term>name</term><description>String, ✓</description></item><item><term>validationType</term><description>Enum, ✓</description></item><item><term>certificateType</term><description>Enum, ✓</description></item><item><term>features</term><description>List &lt;Enum&gt;</description></item><item><term>periods</term><description>List &lt;Integer&gt;</description></item><item><term>renewFrom</term><description>List &lt;String&gt;</description></item><item><term>warranty</term><description>Integer, ✓</description></item><item><term>issueTime</term><description>String, ✓</description></item><item><term>includedDomains</term><description>Integer, ✓</description></item><item><term>maxDomains</term><description>Integer, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SslProductFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SslProductOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/listSslProducts/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<SslProductsList> ListSslProductsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List SSL Products
        /// </summary>
        /// <remarks>
        /// <para>Used to list ssl products.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>product</term><description>String, ✓</description></item><item><term>brand</term><description>String, ✓</description></item><item><term>name</term><description>String, ✓</description></item><item><term>validationType</term><description>Enum, ✓</description></item><item><term>certificateType</term><description>Enum, ✓</description></item><item><term>features</term><description>List &lt;Enum&gt;</description></item><item><term>periods</term><description>List &lt;Integer&gt;</description></item><item><term>renewFrom</term><description>List &lt;String&gt;</description></item><item><term>warranty</term><description>Integer, ✓</description></item><item><term>issueTime</term><description>String, ✓</description></item><item><term>includedDomains</term><description>Integer, ✓</description></item><item><term>maxDomains</term><description>Integer, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SslProductFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SslProductOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/listSslProducts/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<SslProductsList> ListSslProductsAsync(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List SSL Products
        /// </summary>
        /// <remarks>
        /// <para>Used to list ssl products.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>product</term><description>String, ✓</description></item><item><term>brand</term><description>String, ✓</description></item><item><term>name</term><description>String, ✓</description></item><item><term>validationType</term><description>Enum, ✓</description></item><item><term>certificateType</term><description>Enum, ✓</description></item><item><term>features</term><description>List &lt;Enum&gt;</description></item><item><term>periods</term><description>List &lt;Integer&gt;</description></item><item><term>renewFrom</term><description>List &lt;String&gt;</description></item><item><term>warranty</term><description>Integer, ✓</description></item><item><term>issueTime</term><description>String, ✓</description></item><item><term>includedDomains</term><description>Integer, ✓</description></item><item><term>maxDomains</term><description>Integer, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SslProductFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SslProductOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/listSslProducts/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<SslProductsList>> ListSslProductsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListSslProducts with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseSslProductsList"/>,
        /// whose properties are all optional, where ListSslProducts answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.SslProductFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SslProductFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SslProductOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/listSslProducts/">API reference</seealso>
        SparseSslProductsList ListSslProductsSparse(IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListSslProductsSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SslProductFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SslProductOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseSslProductsList> ListSslProductsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListSslProductsSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SslProductFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SslProductOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseSslProductsList> ListSslProductsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListSslProductsSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.SslProductFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.SslProductOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseSslProductsList>> ListSslProductsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListSslProducts matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountSslProducts(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, string? q = default);

        /// <summary>CountSslProducts, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountSslProductsAsync(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListSslProducts, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportSslProducts, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SslProductsList> ListSslProductsPages(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListSslProductsPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<SslProductsList> ListSslProductsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListSslProducts, read a page at a time as they are needed: the
        /// entities of ListSslProductsPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SslProduct> ListSslProductsAll(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListSslProductsAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<SslProduct> ListSslProductsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListSslProducts matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseSslProduct"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseSslProduct> ExportSslProducts(IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, string? q = default);

        /// <summary>ExportSslProducts, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseSslProduct> ExportSslProductsAsync(IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportSslProducts written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportSslProducts does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportSslProductsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.SslProductFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, string? q = default);

        /// <summary>ExportSslProductsTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportSslProductsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.SslProductFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListSslProducts, answered from the client's cache for 86400 seconds after the api
        /// answered it. ListSslProducts itself always asks the api.
        /// </summary>
        /// <param name="filter"><para>Filtering is used to select a subset of entities. The specific fields that support filtering differ per listing. Specifying multiple filters on the same field is supported.</para><para>Filter parameters are structured so that the key contains the field to filter and the operator separated by a colon (":") and the value is the value to apply the operator to. The colon and operator are optional and will default to the equal ("eq") operator, the allowed operator types differ per field type.</para></param>
        /// <param name="order">The field to use for ordering, default differs per listing. When prefixed with a minus sign ("-") ordering will be descending. To order by multiple fields, pass them as a comma separated list ("order=-createdDate,domainName"); they are applied in the order they appear. For backwards compatibility the parameter may also be repeated ("order=-createdDate&amp;order=domainName").</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        SslProductsList ListSslProductsCached(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListSslProductsCached, asynchronously.</summary>
        /// <param name="filter"><para>Filtering is used to select a subset of entities. The specific fields that support filtering differ per listing. Specifying multiple filters on the same field is supported.</para><para>Filter parameters are structured so that the key contains the field to filter and the operator separated by a colon (":") and the value is the value to apply the operator to. The colon and operator are optional and will default to the equal ("eq") operator, the allowed operator types differ per field type.</para></param>
        /// <param name="order">The field to use for ordering, default differs per listing. When prefixed with a minus sign ("-") ordering will be descending. To order by multiple fields, pass them as a comma separated list ("order=-createdDate,domainName"); they are applied in the order they appear. For backwards compatibility the parameter may also be repeated ("order=-createdDate&amp;order=domainName").</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SslProductsList> ListSslProductsCachedAsync(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Reissue
        /// </summary>
        /// <remarks>
        /// Used to reissue a certificate
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/reissueCertificate/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        ProcessResponse<CertificateResponse> ReissueCertificate(long certificateId, ReissueCertificateCommand command);

        /// <summary>
        /// Reissue
        /// </summary>
        /// <remarks>
        /// Used to reissue a certificate
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/reissueCertificate/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<CertificateResponse> ReissueCertificateWithHttpInfo(long certificateId, ReissueCertificateCommand command);

        /// <summary>
        /// Reissue
        /// </summary>
        /// <remarks>
        /// Used to reissue a certificate
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/reissueCertificate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        Task<ProcessResponse<CertificateResponse>> ReissueCertificateAsync(long certificateId, ReissueCertificateCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Reissue
        /// </summary>
        /// <remarks>
        /// Used to reissue a certificate
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/reissueCertificate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<CertificateResponse>> ReissueCertificateWithHttpInfoAsync(long certificateId, ReissueCertificateCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// What ReissueCertificate would cost, without carrying it out: the same request, which the
        /// api prices instead of executing.
        /// </summary>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command"></param>
        QuoteResponse ReissueCertificateAsQuote(long certificateId, ReissueCertificateCommand command);

        /// <summary>ReissueCertificateAsQuote, with the response's status and headers.</summary>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command"></param>
        ApiResponse<QuoteResponse> ReissueCertificateAsQuoteWithHttpInfo(long certificateId, ReissueCertificateCommand command);

        /// <summary>ReissueCertificateAsQuote, asynchronously.</summary>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<QuoteResponse> ReissueCertificateAsQuoteAsync(long certificateId, ReissueCertificateCommand command, CancellationToken cancellationToken = default);

        /// <summary>ReissueCertificateAsQuoteWithHttpInfo, asynchronously.</summary>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<QuoteResponse>> ReissueCertificateAsQuoteWithHttpInfoAsync(long certificateId, ReissueCertificateCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Renew
        /// </summary>
        /// <remarks>
        /// Used to renew a certificate that is about to expire
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/renewCertificate/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        ProcessResponse<CertificateResponse> RenewCertificate(long certificateId, RenewCertificateCommand command);

        /// <summary>
        /// Renew
        /// </summary>
        /// <remarks>
        /// Used to renew a certificate that is about to expire
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/renewCertificate/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<CertificateResponse> RenewCertificateWithHttpInfo(long certificateId, RenewCertificateCommand command);

        /// <summary>
        /// Renew
        /// </summary>
        /// <remarks>
        /// Used to renew a certificate that is about to expire
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/renewCertificate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        Task<ProcessResponse<CertificateResponse>> RenewCertificateAsync(long certificateId, RenewCertificateCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Renew
        /// </summary>
        /// <remarks>
        /// Used to renew a certificate that is about to expire
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/renewCertificate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<CertificateResponse>> RenewCertificateWithHttpInfoAsync(long certificateId, RenewCertificateCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// What RenewCertificate would cost, without carrying it out: the same request, which the
        /// api prices instead of executing.
        /// </summary>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command"></param>
        QuoteResponse RenewCertificateAsQuote(long certificateId, RenewCertificateCommand command);

        /// <summary>RenewCertificateAsQuote, with the response's status and headers.</summary>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command"></param>
        ApiResponse<QuoteResponse> RenewCertificateAsQuoteWithHttpInfo(long certificateId, RenewCertificateCommand command);

        /// <summary>RenewCertificateAsQuote, asynchronously.</summary>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<QuoteResponse> RenewCertificateAsQuoteAsync(long certificateId, RenewCertificateCommand command, CancellationToken cancellationToken = default);

        /// <summary>RenewCertificateAsQuoteWithHttpInfo, asynchronously.</summary>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<QuoteResponse>> RenewCertificateAsQuoteWithHttpInfoAsync(long certificateId, RenewCertificateCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Request
        /// </summary>
        /// <remarks>
        /// Used to request a certificate
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/requestCertificate/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        ProcessResponse<CertificateResponse> RequestCertificate(RequestCertificateCommand command);

        /// <summary>
        /// Request
        /// </summary>
        /// <remarks>
        /// Used to request a certificate
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/requestCertificate/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<CertificateResponse> RequestCertificateWithHttpInfo(RequestCertificateCommand command);

        /// <summary>
        /// Request
        /// </summary>
        /// <remarks>
        /// Used to request a certificate
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/requestCertificate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows. The answer is on <see cref="RealtimeRegister.Client.ProcessResponse{T}.Result"/>.</returns>
        Task<ProcessResponse<CertificateResponse>> RequestCertificateAsync(RequestCertificateCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Request
        /// </summary>
        /// <remarks>
        /// Used to request a certificate
        /// </remarks>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/requestCertificate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<CertificateResponse>> RequestCertificateWithHttpInfoAsync(RequestCertificateCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// What RequestCertificate would cost, without carrying it out: the same request, which the
        /// api prices instead of executing.
        /// </summary>
        /// <param name="command"></param>
        QuoteResponse RequestCertificateAsQuote(RequestCertificateCommand command);

        /// <summary>RequestCertificateAsQuote, with the response's status and headers.</summary>
        /// <param name="command"></param>
        ApiResponse<QuoteResponse> RequestCertificateAsQuoteWithHttpInfo(RequestCertificateCommand command);

        /// <summary>RequestCertificateAsQuote, asynchronously.</summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<QuoteResponse> RequestCertificateAsQuoteAsync(RequestCertificateCommand command, CancellationToken cancellationToken = default);

        /// <summary>RequestCertificateAsQuoteWithHttpInfo, asynchronously.</summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<QuoteResponse>> RequestCertificateAsQuoteWithHttpInfoAsync(RequestCertificateCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Revoke
        /// </summary>
        /// <remarks>
        /// Used to revoke a certificate
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/revokeCertificate/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse RevokeCertificate(long certificateId, RevokeCertificateCommand command);

        /// <summary>
        /// Revoke
        /// </summary>
        /// <remarks>
        /// Used to revoke a certificate
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/revokeCertificate/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> RevokeCertificateWithHttpInfo(long certificateId, RevokeCertificateCommand command);

        /// <summary>
        /// Revoke
        /// </summary>
        /// <remarks>
        /// Used to revoke a certificate
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/revokeCertificate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> RevokeCertificateAsync(long certificateId, RevokeCertificateCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Revoke
        /// </summary>
        /// <remarks>
        /// Used to revoke a certificate
        /// </remarks>
        /// <param name="certificateId">The certificate ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/revokeCertificate/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> RevokeCertificateWithHttpInfoAsync(long certificateId, RevokeCertificateCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Schedule validation call
        /// </summary>
        /// <remarks>
        /// Used to schedule a validation call. This call is only available for Sectigo products.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/scheduleValidationCall/">API reference</seealso>
        void ScheduleValidationCall(long processId, ScheduleValidationCallCommand command);

        /// <summary>
        /// Schedule validation call
        /// </summary>
        /// <remarks>
        /// Used to schedule a validation call. This call is only available for Sectigo products.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/scheduleValidationCall/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> ScheduleValidationCallWithHttpInfo(long processId, ScheduleValidationCallCommand command);

        /// <summary>
        /// Schedule validation call
        /// </summary>
        /// <remarks>
        /// Used to schedule a validation call. This call is only available for Sectigo products.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/scheduleValidationCall/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>A task that completes once the api has answered.</returns>
        Task ScheduleValidationCallAsync(long processId, ScheduleValidationCallCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Schedule validation call
        /// </summary>
        /// <remarks>
        /// Used to schedule a validation call. This call is only available for Sectigo products.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/scheduleValidationCall/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> ScheduleValidationCallWithHttpInfoAsync(long processId, ScheduleValidationCallCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Send subscriber agreement
        /// </summary>
        /// <remarks>
        /// Used to send a subscriber agreement for a certificate. This call is only available for Sectigo products.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/sendSubscriberAgreement/">API reference</seealso>
        void SendSubscriberAgreement(long processId, SendSubscriberAgreementCommand command);

        /// <summary>
        /// Send subscriber agreement
        /// </summary>
        /// <remarks>
        /// Used to send a subscriber agreement for a certificate. This call is only available for Sectigo products.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/sendSubscriberAgreement/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> SendSubscriberAgreementWithHttpInfo(long processId, SendSubscriberAgreementCommand command);

        /// <summary>
        /// Send subscriber agreement
        /// </summary>
        /// <remarks>
        /// Used to send a subscriber agreement for a certificate. This call is only available for Sectigo products.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/sendSubscriberAgreement/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>A task that completes once the api has answered.</returns>
        Task SendSubscriberAgreementAsync(long processId, SendSubscriberAgreementCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Send subscriber agreement
        /// </summary>
        /// <remarks>
        /// Used to send a subscriber agreement for a certificate. This call is only available for Sectigo products.
        /// </remarks>
        /// <param name="processId">The process ID</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/ssl/sendSubscriberAgreement/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> SendSubscriberAgreementWithHttpInfoAsync(long processId, SendSubscriberAgreementCommand command, CancellationToken cancellationToken = default);

    }

    internal sealed class SslApi : ISslApi
    {
        private readonly ApiClient _client;
        private readonly string? _customer;
        private readonly ICacheProvider _cache;

        internal SslApi(ApiClient client, string? customer, ICacheProvider cache)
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

        /// <summary>The request of DecodeCsr, which every variant of it sends.</summary>
        private RequestOptions DecodeCsrRequest(DecodeCsrCommand command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public CsrInfoResponse DecodeCsr(DecodeCsrCommand command)
        {
            var response = DecodeCsrWithHttpInfo(command);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<CsrInfoResponse> DecodeCsrWithHttpInfo(DecodeCsrCommand command) =>
            Checked("DecodeCsr", _client.Send<CsrInfoResponse>("POST", "/ssl/decodecsr", DecodeCsrRequest(command)));

        /// <inheritdoc/>
        public async Task<CsrInfoResponse> DecodeCsrAsync(DecodeCsrCommand command, CancellationToken cancellationToken = default)
        {
            var response = await DecodeCsrWithHttpInfoAsync(command, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<CsrInfoResponse>> DecodeCsrWithHttpInfoAsync(DecodeCsrCommand command, CancellationToken cancellationToken = default) =>
            Checked("DecodeCsr", await _client.SendAsync<CsrInfoResponse>("POST", "/ssl/decodecsr", DecodeCsrRequest(command), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of DownloadCertificate, which every variant of it sends.</summary>
        private RequestOptions DownloadCertificateRequest(long certificateId, CertificateFormat? format)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/octet-stream");
            options.PathParameters.Add("certificateId", ClientUtils.ParameterToString(certificateId));
            if (format != null)
            options.QueryParameters.Add("format", ClientUtils.ParameterToString(format));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public byte[] DownloadCertificate(long certificateId, CertificateFormat? format = default)
        {
            var response = DownloadCertificateWithHttpInfo(certificateId, format);
            return Base64Body.Decode(response);        }

        /// <inheritdoc/>
        public ApiResponse<byte[]> DownloadCertificateWithHttpInfo(long certificateId, CertificateFormat? format = default) =>
            Checked("DownloadCertificate", _client.Send<byte[]>("GET", "/ssl/certificates/{certificateId}/download", DownloadCertificateRequest(certificateId, format)));

        /// <inheritdoc/>
        public async Task<byte[]> DownloadCertificateAsync(long certificateId, CertificateFormat? format = default, CancellationToken cancellationToken = default)
        {
            var response = await DownloadCertificateWithHttpInfoAsync(certificateId, format, cancellationToken).ConfigureAwait(false);
            return Base64Body.Decode(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<byte[]>> DownloadCertificateWithHttpInfoAsync(long certificateId, CertificateFormat? format = default, CancellationToken cancellationToken = default) =>
            Checked("DownloadCertificate", await _client.SendAsync<byte[]>("GET", "/ssl/certificates/{certificateId}/download", DownloadCertificateRequest(certificateId, format), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GenerateAuthKey, which every variant of it sends.</summary>
        private RequestOptions GenerateAuthKeyRequest(GenerateAuthKeyCommand command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public AuthKeyResponse GenerateAuthKey(GenerateAuthKeyCommand command)
        {
            var response = GenerateAuthKeyWithHttpInfo(command);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<AuthKeyResponse> GenerateAuthKeyWithHttpInfo(GenerateAuthKeyCommand command) =>
            Checked("GenerateAuthKey", _client.Send<AuthKeyResponse>("POST", "/ssl/authkey", GenerateAuthKeyRequest(command)));

        /// <inheritdoc/>
        public async Task<AuthKeyResponse> GenerateAuthKeyAsync(GenerateAuthKeyCommand command, CancellationToken cancellationToken = default)
        {
            var response = await GenerateAuthKeyWithHttpInfoAsync(command, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<AuthKeyResponse>> GenerateAuthKeyWithHttpInfoAsync(GenerateAuthKeyCommand command, CancellationToken cancellationToken = default) =>
            Checked("GenerateAuthKey", await _client.SendAsync<AuthKeyResponse>("POST", "/ssl/authkey", GenerateAuthKeyRequest(command), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetCertificate, which every variant of it sends.</summary>
        private RequestOptions GetCertificateRequest(long certificateId, string? fields = null)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("certificateId", ClientUtils.ParameterToString(certificateId));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public Certificate GetCertificate(long certificateId)
        {
            var response = GetCertificateWithHttpInfo(certificateId);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<Certificate> GetCertificateWithHttpInfo(long certificateId) =>
            Checked("GetCertificate", _client.Send<Certificate>("GET", "/ssl/certificates/{certificateId}", GetCertificateRequest(certificateId)));

        /// <inheritdoc/>
        public async Task<Certificate> GetCertificateAsync(long certificateId, CancellationToken cancellationToken = default)
        {
            var response = await GetCertificateWithHttpInfoAsync(certificateId, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<Certificate>> GetCertificateWithHttpInfoAsync(long certificateId, CancellationToken cancellationToken = default) =>
            Checked("GetCertificate", await _client.SendAsync<Certificate>("GET", "/ssl/certificates/{certificateId}", GetCertificateRequest(certificateId), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseCertificate GetCertificateSparse(long certificateId, IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields) =>
            GetCertificateSparseWithHttpInfo(certificateId, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseCertificate> GetCertificateSparseWithHttpInfo(long certificateId, IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields) =>
            Checked("GetCertificateSparse", _client.Send<SparseCertificate>("GET", "/ssl/certificates/{certificateId}", GetCertificateRequest(certificateId, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseCertificate> GetCertificateSparseAsync(long certificateId, IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetCertificateSparseWithHttpInfoAsync(certificateId, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseCertificate>> GetCertificateSparseWithHttpInfoAsync(long certificateId, IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetCertificateSparse", await _client.SendAsync<SparseCertificate>("GET", "/ssl/certificates/{certificateId}", GetCertificateRequest(certificateId, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetSslProduct, which every variant of it sends.</summary>
        private RequestOptions GetSslProductRequest(string product, string? fields = null)
        {
            if (product == null) throw new ArgumentNullException(nameof(product));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("product", ClientUtils.ParameterToString(product));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public SslProduct GetSslProduct(string product)
        {
            var response = GetSslProductWithHttpInfo(product);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<SslProduct> GetSslProductWithHttpInfo(string product) =>
            Checked("GetSslProduct", _client.Send<SslProduct>("GET", "/ssl/products/{product}", GetSslProductRequest(product)));

        /// <inheritdoc/>
        public async Task<SslProduct> GetSslProductAsync(string product, CancellationToken cancellationToken = default)
        {
            var response = await GetSslProductWithHttpInfoAsync(product, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<SslProduct>> GetSslProductWithHttpInfoAsync(string product, CancellationToken cancellationToken = default) =>
            Checked("GetSslProduct", await _client.SendAsync<SslProduct>("GET", "/ssl/products/{product}", GetSslProductRequest(product), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseSslProduct GetSslProductSparse(string product, IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields) =>
            GetSslProductSparseWithHttpInfo(product, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseSslProduct> GetSslProductSparseWithHttpInfo(string product, IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields) =>
            Checked("GetSslProductSparse", _client.Send<SparseSslProduct>("GET", "/ssl/products/{product}", GetSslProductRequest(product, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseSslProduct> GetSslProductSparseAsync(string product, IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetSslProductSparseWithHttpInfoAsync(product, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseSslProduct>> GetSslProductSparseWithHttpInfoAsync(string product, IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetSslProductSparse", await _client.SendAsync<SparseSslProduct>("GET", "/ssl/products/{product}", GetSslProductRequest(product, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SslProduct GetSslProductCached(string product) =>
            Sync.Run(() => GetSslProductCachedAsync(product, CancellationToken.None));

        /// <inheritdoc/>
        public async Task<SslProduct> GetSslProductCachedAsync(string product, CancellationToken cancellationToken = default)
        {
            // the base url first: one cache can serve clients of two environments with one customer handle
            var key = Caching.Key(_client.BaseUrl, _customer, "GetSslProduct", product);
            if (Caching.Read<SslProduct>(await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false)) is { } cached)
            {
                return cached;
            }
            var result = await GetSslProductAsync(product, cancellationToken).ConfigureAwait(false);
            // the answer as text, so a caller changing the model it was handed cannot change the cache
            await _cache.SetAsync(key, Json.Serialize(result), TimeSpan.FromSeconds(86400), cancellationToken).ConfigureAwait(false);
            return result;
        }

        /// <summary>The request of ImportCertificate, which every variant of it sends.</summary>
        private RequestOptions ImportCertificateRequest(ImportCertificateCommand command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the command carries the customer: the client's when the caller left it unset,
            // never over one they set
            if (command != null && command.Customer == null) { command = CopyCommand(command); command.Customer = RequireCustomer(); }
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse ImportCertificate(ImportCertificateCommand command)
        {
            var response = ImportCertificateWithHttpInfo(command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> ImportCertificateWithHttpInfo(ImportCertificateCommand command) =>
            Checked("ImportCertificate", _client.Send<object>("POST", "/ssl/import", ImportCertificateRequest(command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> ImportCertificateAsync(ImportCertificateCommand command, CancellationToken cancellationToken = default)
        {
            var response = await ImportCertificateWithHttpInfoAsync(command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> ImportCertificateWithHttpInfoAsync(ImportCertificateCommand command, CancellationToken cancellationToken = default) =>
            Checked("ImportCertificate", await _client.SendAsync<object>("POST", "/ssl/import", ImportCertificateRequest(command), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of ListCertificates, which every variant of it sends.</summary>
        private RequestOptions ListCertificatesRequest(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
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
        public CertificatesList ListCertificates(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListCertificatesWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<CertificatesList> ListCertificatesWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListCertificates", _client.Send<CertificatesList>("GET", "/ssl/certificates", ListCertificatesRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<CertificatesList> ListCertificatesAsync(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListCertificatesWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<CertificatesList>> ListCertificatesWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListCertificates", await _client.SendAsync<CertificatesList>("GET", "/ssl/certificates", ListCertificatesRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseCertificatesList ListCertificatesSparse(IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListCertificatesSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseCertificatesList> ListCertificatesSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListCertificatesSparse", _client.Send<SparseCertificatesList>("GET", "/ssl/certificates", ListCertificatesRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseCertificatesList> ListCertificatesSparseAsync(IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListCertificatesSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseCertificatesList>> ListCertificatesSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListCertificatesSparse", await _client.SendAsync<SparseCertificatesList>("GET", "/ssl/certificates", ListCertificatesRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountCertificates(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListCertificates", ListCertificates(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountCertificatesAsync(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListCertificates", (await ListCertificatesAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<CertificatesList> ListCertificatesPages(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListCertificates(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<CertificatesList> ListCertificatesPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListCertificatesAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<Certificate> ListCertificatesAll(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListCertificatesPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<Certificate> ListCertificatesAllAsync(IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListCertificatesPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListCertificates: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListCertificatesExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order, string? q)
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
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/ssl/certificates", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseCertificate> ExportCertificates(IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, string? q = default)
        {
            var request = ListCertificatesExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseCertificate>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseCertificate> ExportCertificatesAsync(IEnumerable<Field<RealtimeRegister.Model.CertificateFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListCertificatesExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseCertificate>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportCertificatesTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.CertificateFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListCertificatesExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportCertificatesToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.CertificateFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.CertificateFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CertificateFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListCertificatesExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>The request of ListDcvEmailAddresses, which every variant of it sends.</summary>
        private RequestOptions ListDcvEmailAddressesRequest(string domainName, string? product)
        {
            if (domainName == null) throw new ArgumentNullException(nameof(domainName));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("domainName", ClientUtils.ParameterToString(domainName));
            if (product != null)
            options.QueryParameters.Add("product", ClientUtils.ParameterToString(product));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public List<string> ListDcvEmailAddresses(string domainName, string? product = default)
        {
            var response = ListDcvEmailAddressesWithHttpInfo(domainName, product);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<List<string>> ListDcvEmailAddressesWithHttpInfo(string domainName, string? product = default) =>
            Checked("ListDcvEmailAddresses", _client.Send<List<string>>("GET", "/ssl/dcvemailaddresslist/{domainName}", ListDcvEmailAddressesRequest(domainName, product)));

        /// <inheritdoc/>
        public async Task<List<string>> ListDcvEmailAddressesAsync(string domainName, string? product = default, CancellationToken cancellationToken = default)
        {
            var response = await ListDcvEmailAddressesWithHttpInfoAsync(domainName, product, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<List<string>>> ListDcvEmailAddressesWithHttpInfoAsync(string domainName, string? product = default, CancellationToken cancellationToken = default) =>
            Checked("ListDcvEmailAddresses", await _client.SendAsync<List<string>>("GET", "/ssl/dcvemailaddresslist/{domainName}", ListDcvEmailAddressesRequest(domainName, product), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of ListSslProducts, which every variant of it sends.</summary>
        private RequestOptions ListSslProductsRequest(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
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
        public SslProductsList ListSslProducts(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListSslProductsWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<SslProductsList> ListSslProductsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListSslProducts", _client.Send<SslProductsList>("GET", "/ssl/products", ListSslProductsRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<SslProductsList> ListSslProductsAsync(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListSslProductsWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<SslProductsList>> ListSslProductsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListSslProducts", await _client.SendAsync<SslProductsList>("GET", "/ssl/products", ListSslProductsRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseSslProductsList ListSslProductsSparse(IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListSslProductsSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseSslProductsList> ListSslProductsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListSslProductsSparse", _client.Send<SparseSslProductsList>("GET", "/ssl/products", ListSslProductsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseSslProductsList> ListSslProductsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListSslProductsSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseSslProductsList>> ListSslProductsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListSslProductsSparse", await _client.SendAsync<SparseSslProductsList>("GET", "/ssl/products", ListSslProductsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountSslProducts(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListSslProducts", ListSslProducts(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountSslProductsAsync(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListSslProducts", (await ListSslProductsAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<SslProductsList> ListSslProductsPages(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListSslProducts(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<SslProductsList> ListSslProductsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListSslProductsAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<SslProduct> ListSslProductsAll(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListSslProductsPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<SslProduct> ListSslProductsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListSslProductsPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListSslProducts: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListSslProductsExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order, string? q)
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
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/ssl/products", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseSslProduct> ExportSslProducts(IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, string? q = default)
        {
            var request = ListSslProductsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseSslProduct>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseSslProduct> ExportSslProductsAsync(IEnumerable<Field<RealtimeRegister.Model.SslProductFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListSslProductsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseSslProduct>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportSslProductsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.SslProductFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListSslProductsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportSslProductsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.SslProductFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListSslProductsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public SslProductsList ListSslProductsCached(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Sync.Run(() => ListSslProductsCachedAsync(filter, order, offset, limit, q, total, CancellationToken.None));

        /// <inheritdoc/>
        public async Task<SslProductsList> ListSslProductsCachedAsync(IEnumerable<Filter<RealtimeRegister.Model.SslProductFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.SslProductFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            // the base url first: one cache can serve clients of two environments with one customer handle
            var key = Caching.Key(_client.BaseUrl, _customer, "ListSslProducts", filter, order, offset, limit, q, total);
            if (Caching.Read<SslProductsList>(await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false)) is { } cached)
            {
                return cached;
            }
            var result = await ListSslProductsAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            // the answer as text, so a caller changing the model it was handed cannot change the cache
            await _cache.SetAsync(key, Json.Serialize(result), TimeSpan.FromSeconds(86400), cancellationToken).ConfigureAwait(false);
            return result;
        }

        /// <summary>The request of ReissueCertificate, which every variant of it sends.</summary>
        private RequestOptions ReissueCertificateRequest(long certificateId, ReissueCertificateCommand command, bool quote = false)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("certificateId", ClientUtils.ParameterToString(certificateId));
            options.Data = command;
            // the api's own quote form: the same request, priced instead of carried out
            if (quote) options.QueryParameters.Add("quote", "true");
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse<CertificateResponse> ReissueCertificate(long certificateId, ReissueCertificateCommand command)
        {
            var response = ReissueCertificateWithHttpInfo(certificateId, command);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public ApiResponse<CertificateResponse> ReissueCertificateWithHttpInfo(long certificateId, ReissueCertificateCommand command) =>
            Checked("ReissueCertificate", _client.Send<CertificateResponse>("POST", "/ssl/certificates/{certificateId}/reissue", ReissueCertificateRequest(certificateId, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse<CertificateResponse>> ReissueCertificateAsync(long certificateId, ReissueCertificateCommand command, CancellationToken cancellationToken = default)
        {
            var response = await ReissueCertificateWithHttpInfoAsync(certificateId, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<CertificateResponse>> ReissueCertificateWithHttpInfoAsync(long certificateId, ReissueCertificateCommand command, CancellationToken cancellationToken = default) =>
            Checked("ReissueCertificate", await _client.SendAsync<CertificateResponse>("POST", "/ssl/certificates/{certificateId}/reissue", ReissueCertificateRequest(certificateId, command), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public QuoteResponse ReissueCertificateAsQuote(long certificateId, ReissueCertificateCommand command) =>
            ReissueCertificateAsQuoteWithHttpInfo(certificateId, command).Data;

        /// <inheritdoc/>
        public ApiResponse<QuoteResponse> ReissueCertificateAsQuoteWithHttpInfo(long certificateId, ReissueCertificateCommand command) =>
            Checked("ReissueCertificateAsQuote", _client.Send<QuoteResponse>("POST", "/ssl/certificates/{certificateId}/reissue", ReissueCertificateRequest(certificateId, command, quote: true)));

        /// <inheritdoc/>
        public async Task<QuoteResponse> ReissueCertificateAsQuoteAsync(long certificateId, ReissueCertificateCommand command, CancellationToken cancellationToken = default) =>
            (await ReissueCertificateAsQuoteWithHttpInfoAsync(certificateId, command, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<QuoteResponse>> ReissueCertificateAsQuoteWithHttpInfoAsync(long certificateId, ReissueCertificateCommand command, CancellationToken cancellationToken = default) =>
            Checked("ReissueCertificateAsQuote", await _client.SendAsync<QuoteResponse>("POST", "/ssl/certificates/{certificateId}/reissue", ReissueCertificateRequest(certificateId, command, quote: true), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of RenewCertificate, which every variant of it sends.</summary>
        private RequestOptions RenewCertificateRequest(long certificateId, RenewCertificateCommand command, bool quote = false)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("certificateId", ClientUtils.ParameterToString(certificateId));
            options.Data = command;
            // the api's own quote form: the same request, priced instead of carried out
            if (quote) options.QueryParameters.Add("quote", "true");
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse<CertificateResponse> RenewCertificate(long certificateId, RenewCertificateCommand command)
        {
            var response = RenewCertificateWithHttpInfo(certificateId, command);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public ApiResponse<CertificateResponse> RenewCertificateWithHttpInfo(long certificateId, RenewCertificateCommand command) =>
            Checked("RenewCertificate", _client.Send<CertificateResponse>("POST", "/ssl/certificates/{certificateId}/renew", RenewCertificateRequest(certificateId, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse<CertificateResponse>> RenewCertificateAsync(long certificateId, RenewCertificateCommand command, CancellationToken cancellationToken = default)
        {
            var response = await RenewCertificateWithHttpInfoAsync(certificateId, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<CertificateResponse>> RenewCertificateWithHttpInfoAsync(long certificateId, RenewCertificateCommand command, CancellationToken cancellationToken = default) =>
            Checked("RenewCertificate", await _client.SendAsync<CertificateResponse>("POST", "/ssl/certificates/{certificateId}/renew", RenewCertificateRequest(certificateId, command), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public QuoteResponse RenewCertificateAsQuote(long certificateId, RenewCertificateCommand command) =>
            RenewCertificateAsQuoteWithHttpInfo(certificateId, command).Data;

        /// <inheritdoc/>
        public ApiResponse<QuoteResponse> RenewCertificateAsQuoteWithHttpInfo(long certificateId, RenewCertificateCommand command) =>
            Checked("RenewCertificateAsQuote", _client.Send<QuoteResponse>("POST", "/ssl/certificates/{certificateId}/renew", RenewCertificateRequest(certificateId, command, quote: true)));

        /// <inheritdoc/>
        public async Task<QuoteResponse> RenewCertificateAsQuoteAsync(long certificateId, RenewCertificateCommand command, CancellationToken cancellationToken = default) =>
            (await RenewCertificateAsQuoteWithHttpInfoAsync(certificateId, command, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<QuoteResponse>> RenewCertificateAsQuoteWithHttpInfoAsync(long certificateId, RenewCertificateCommand command, CancellationToken cancellationToken = default) =>
            Checked("RenewCertificateAsQuote", await _client.SendAsync<QuoteResponse>("POST", "/ssl/certificates/{certificateId}/renew", RenewCertificateRequest(certificateId, command, quote: true), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of RequestCertificate, which every variant of it sends.</summary>
        private RequestOptions RequestCertificateRequest(RequestCertificateCommand command, bool quote = false)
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
        public ProcessResponse<CertificateResponse> RequestCertificate(RequestCertificateCommand command)
        {
            var response = RequestCertificateWithHttpInfo(command);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public ApiResponse<CertificateResponse> RequestCertificateWithHttpInfo(RequestCertificateCommand command) =>
            Checked("RequestCertificate", _client.Send<CertificateResponse>("POST", "/ssl/certificates", RequestCertificateRequest(command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse<CertificateResponse>> RequestCertificateAsync(RequestCertificateCommand command, CancellationToken cancellationToken = default)
        {
            var response = await RequestCertificateWithHttpInfoAsync(command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.WithResult(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<CertificateResponse>> RequestCertificateWithHttpInfoAsync(RequestCertificateCommand command, CancellationToken cancellationToken = default) =>
            Checked("RequestCertificate", await _client.SendAsync<CertificateResponse>("POST", "/ssl/certificates", RequestCertificateRequest(command), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public QuoteResponse RequestCertificateAsQuote(RequestCertificateCommand command) =>
            RequestCertificateAsQuoteWithHttpInfo(command).Data;

        /// <inheritdoc/>
        public ApiResponse<QuoteResponse> RequestCertificateAsQuoteWithHttpInfo(RequestCertificateCommand command) =>
            Checked("RequestCertificateAsQuote", _client.Send<QuoteResponse>("POST", "/ssl/certificates", RequestCertificateRequest(command, quote: true)));

        /// <inheritdoc/>
        public async Task<QuoteResponse> RequestCertificateAsQuoteAsync(RequestCertificateCommand command, CancellationToken cancellationToken = default) =>
            (await RequestCertificateAsQuoteWithHttpInfoAsync(command, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<QuoteResponse>> RequestCertificateAsQuoteWithHttpInfoAsync(RequestCertificateCommand command, CancellationToken cancellationToken = default) =>
            Checked("RequestCertificateAsQuote", await _client.SendAsync<QuoteResponse>("POST", "/ssl/certificates", RequestCertificateRequest(command, quote: true), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of RevokeCertificate, which every variant of it sends.</summary>
        private RequestOptions RevokeCertificateRequest(long certificateId, RevokeCertificateCommand command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("certificateId", ClientUtils.ParameterToString(certificateId));
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse RevokeCertificate(long certificateId, RevokeCertificateCommand command)
        {
            var response = RevokeCertificateWithHttpInfo(certificateId, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> RevokeCertificateWithHttpInfo(long certificateId, RevokeCertificateCommand command) =>
            Checked("RevokeCertificate", _client.Send<object>("DELETE", "/ssl/certificates/{certificateId}", RevokeCertificateRequest(certificateId, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> RevokeCertificateAsync(long certificateId, RevokeCertificateCommand command, CancellationToken cancellationToken = default)
        {
            var response = await RevokeCertificateWithHttpInfoAsync(certificateId, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> RevokeCertificateWithHttpInfoAsync(long certificateId, RevokeCertificateCommand command, CancellationToken cancellationToken = default) =>
            Checked("RevokeCertificate", await _client.SendAsync<object>("DELETE", "/ssl/certificates/{certificateId}", RevokeCertificateRequest(certificateId, command), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of ScheduleValidationCall, which every variant of it sends.</summary>
        private RequestOptions ScheduleValidationCallRequest(long processId, ScheduleValidationCallCommand command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("processId", ClientUtils.ParameterToString(processId));
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public void ScheduleValidationCall(long processId, ScheduleValidationCallCommand command)
        {
            var response = ScheduleValidationCallWithHttpInfo(processId, command);
                    }

        /// <inheritdoc/>
        public ApiResponse<object> ScheduleValidationCallWithHttpInfo(long processId, ScheduleValidationCallCommand command) =>
            Checked("ScheduleValidationCall", _client.Send<object>("POST", "/processes/{processId}/schedule-validation-call", ScheduleValidationCallRequest(processId, command)));

        /// <inheritdoc/>
        public async Task ScheduleValidationCallAsync(long processId, ScheduleValidationCallCommand command, CancellationToken cancellationToken = default)
        {
            var response = await ScheduleValidationCallWithHttpInfoAsync(processId, command, cancellationToken).ConfigureAwait(false);
                    }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> ScheduleValidationCallWithHttpInfoAsync(long processId, ScheduleValidationCallCommand command, CancellationToken cancellationToken = default) =>
            Checked("ScheduleValidationCall", await _client.SendAsync<object>("POST", "/processes/{processId}/schedule-validation-call", ScheduleValidationCallRequest(processId, command), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of SendSubscriberAgreement, which every variant of it sends.</summary>
        private RequestOptions SendSubscriberAgreementRequest(long processId, SendSubscriberAgreementCommand command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("processId", ClientUtils.ParameterToString(processId));
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public void SendSubscriberAgreement(long processId, SendSubscriberAgreementCommand command)
        {
            var response = SendSubscriberAgreementWithHttpInfo(processId, command);
                    }

        /// <inheritdoc/>
        public ApiResponse<object> SendSubscriberAgreementWithHttpInfo(long processId, SendSubscriberAgreementCommand command) =>
            Checked("SendSubscriberAgreement", _client.Send<object>("POST", "/processes/{processId}/send-subscriber-agreement", SendSubscriberAgreementRequest(processId, command)));

        /// <inheritdoc/>
        public async Task SendSubscriberAgreementAsync(long processId, SendSubscriberAgreementCommand command, CancellationToken cancellationToken = default)
        {
            var response = await SendSubscriberAgreementWithHttpInfoAsync(processId, command, cancellationToken).ConfigureAwait(false);
                    }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> SendSubscriberAgreementWithHttpInfoAsync(long processId, SendSubscriberAgreementCommand command, CancellationToken cancellationToken = default) =>
            Checked("SendSubscriberAgreement", await _client.SendAsync<object>("POST", "/processes/{processId}/send-subscriber-agreement", SendSubscriberAgreementRequest(processId, command), cancellationToken).ConfigureAwait(false));
    }
}
