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
    /// The Financial operations: <c>client.Financial</c>.
    /// </summary>
    public interface IFinancialApi
    {
        /// <summary>
        /// Get credits
        /// </summary>
        /// <remarks>
        /// Used to retrieve the available credits of the customer account
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getCredit/">API reference</seealso>
        /// <returns>The answer.</returns>
        CreditInfo GetCredit();

        /// <summary>
        /// Get credits
        /// </summary>
        /// <remarks>
        /// Used to retrieve the available credits of the customer account
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getCredit/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<CreditInfo> GetCreditWithHttpInfo();

        /// <summary>
        /// Get credits
        /// </summary>
        /// <remarks>
        /// Used to retrieve the available credits of the customer account
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getCredit/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<CreditInfo> GetCreditAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Get credits
        /// </summary>
        /// <remarks>
        /// Used to retrieve the available credits of the customer account
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getCredit/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<CreditInfo>> GetCreditWithHttpInfoAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Get customer
        /// </summary>
        /// <remarks>
        /// Used to get the customer account
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getCustomer/">API reference</seealso>
        /// <returns>The answer.</returns>
        Customer GetCustomer();

        /// <summary>
        /// Get customer
        /// </summary>
        /// <remarks>
        /// Used to get the customer account
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getCustomer/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<Customer> GetCustomerWithHttpInfo();

        /// <summary>
        /// Get customer
        /// </summary>
        /// <remarks>
        /// Used to get the customer account
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getCustomer/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<Customer> GetCustomerAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Get customer
        /// </summary>
        /// <remarks>
        /// Used to get the customer account
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getCustomer/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<Customer>> GetCustomerWithHttpInfoAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// GetCustomer with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseCustomer"/>,
        /// whose properties are all optional, where GetCustomer answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.CustomerFields"/>; at least one.</param>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getCustomer/">API reference</seealso>
        SparseCustomer GetCustomerSparse(IEnumerable<Field<RealtimeRegister.Model.CustomerFields>> fields);

        /// <summary>GetCustomerSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        ApiResponse<SparseCustomer> GetCustomerSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.CustomerFields>> fields);

        /// <summary>GetCustomerSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseCustomer> GetCustomerSparseAsync(IEnumerable<Field<RealtimeRegister.Model.CustomerFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetCustomerSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseCustomer>> GetCustomerSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.CustomerFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get exchange rates
        /// </summary>
        /// <remarks>
        /// Used to get current exchange rates used when converting to the requested currency, only USD and EUR supported
        /// </remarks>
        /// <param name="currency">The currency to convert to</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getExchangeRates/">API reference</seealso>
        /// <returns>The answer.</returns>
        ExchangeRate GetExchangeRates(ConversionCurrency currency);

        /// <summary>
        /// Get exchange rates
        /// </summary>
        /// <remarks>
        /// Used to get current exchange rates used when converting to the requested currency, only USD and EUR supported
        /// </remarks>
        /// <param name="currency">The currency to convert to</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getExchangeRates/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<ExchangeRate> GetExchangeRatesWithHttpInfo(ConversionCurrency currency);

        /// <summary>
        /// Get exchange rates
        /// </summary>
        /// <remarks>
        /// Used to get current exchange rates used when converting to the requested currency, only USD and EUR supported
        /// </remarks>
        /// <param name="currency">The currency to convert to</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getExchangeRates/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<ExchangeRate> GetExchangeRatesAsync(ConversionCurrency currency, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get exchange rates
        /// </summary>
        /// <remarks>
        /// Used to get current exchange rates used when converting to the requested currency, only USD and EUR supported
        /// </remarks>
        /// <param name="currency">The currency to convert to</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getExchangeRates/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<ExchangeRate>> GetExchangeRatesWithHttpInfoAsync(ConversionCurrency currency, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get financial transaction
        /// </summary>
        /// <remarks>
        /// Used to get a financial transaction
        /// </remarks>
        /// <param name="id">The transaction ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getFinancialTransaction/">API reference</seealso>
        /// <returns>The answer.</returns>
        FinancialTransaction GetFinancialTransaction(long id);

        /// <summary>
        /// Get financial transaction
        /// </summary>
        /// <remarks>
        /// Used to get a financial transaction
        /// </remarks>
        /// <param name="id">The transaction ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getFinancialTransaction/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<FinancialTransaction> GetFinancialTransactionWithHttpInfo(long id);

        /// <summary>
        /// Get financial transaction
        /// </summary>
        /// <remarks>
        /// Used to get a financial transaction
        /// </remarks>
        /// <param name="id">The transaction ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getFinancialTransaction/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<FinancialTransaction> GetFinancialTransactionAsync(long id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get financial transaction
        /// </summary>
        /// <remarks>
        /// Used to get a financial transaction
        /// </remarks>
        /// <param name="id">The transaction ID</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getFinancialTransaction/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<FinancialTransaction>> GetFinancialTransactionWithHttpInfoAsync(long id, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetFinancialTransaction with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseFinancialTransaction"/>,
        /// whose properties are all optional, where GetFinancialTransaction answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.FinancialTransactionFields"/>; at least one.</param>
        /// <param name="id">The transaction ID</param>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getFinancialTransaction/">API reference</seealso>
        SparseFinancialTransaction GetFinancialTransactionSparse(long id, IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields);

        /// <summary>GetFinancialTransactionSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="id">The transaction ID</param>
        ApiResponse<SparseFinancialTransaction> GetFinancialTransactionSparseWithHttpInfo(long id, IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields);

        /// <summary>GetFinancialTransactionSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="id">The transaction ID</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseFinancialTransaction> GetFinancialTransactionSparseAsync(long id, IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetFinancialTransactionSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="id">The transaction ID</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseFinancialTransaction>> GetFinancialTransactionSparseWithHttpInfoAsync(long id, IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get pricelist
        /// </summary>
        /// <remarks>
        /// Used to get a topical list of prices for all products that are applicable for the specified customer
        /// </remarks>
        /// <param name="currency">The currency to convert to. The conversion is done using exchange rates that are updated daily</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getPriceList/">API reference</seealso>
        /// <returns>The answer.</returns>
        PriceList GetPriceList(ConversionCurrency? currency = default);

        /// <summary>
        /// Get pricelist
        /// </summary>
        /// <remarks>
        /// Used to get a topical list of prices for all products that are applicable for the specified customer
        /// </remarks>
        /// <param name="currency">The currency to convert to. The conversion is done using exchange rates that are updated daily</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getPriceList/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<PriceList> GetPriceListWithHttpInfo(ConversionCurrency? currency = default);

        /// <summary>
        /// Get pricelist
        /// </summary>
        /// <remarks>
        /// Used to get a topical list of prices for all products that are applicable for the specified customer
        /// </remarks>
        /// <param name="currency">The currency to convert to. The conversion is done using exchange rates that are updated daily</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getPriceList/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<PriceList> GetPriceListAsync(ConversionCurrency? currency = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get pricelist
        /// </summary>
        /// <remarks>
        /// Used to get a topical list of prices for all products that are applicable for the specified customer
        /// </remarks>
        /// <param name="currency">The currency to convert to. The conversion is done using exchange rates that are updated daily</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/getPriceList/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<PriceList>> GetPriceListWithHttpInfoAsync(ConversionCurrency? currency = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetPriceList, answered from the client's cache for 86400 seconds after the api
        /// answered it. GetPriceList itself always asks the api.
        /// </summary>
        /// <param name="currency">The currency to convert to. The conversion is done using exchange rates that are updated daily</param>
        PriceList GetPriceListCached(ConversionCurrency? currency = default);

        /// <summary>GetPriceListCached, asynchronously.</summary>
        /// <param name="currency">The currency to convert to. The conversion is done using exchange rates that are updated daily</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<PriceList> GetPriceListCachedAsync(ConversionCurrency? currency = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List exchange rates
        /// </summary>
        /// <remarks>
        /// Used to list all available exchangerates
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/listExchangeRates/">API reference</seealso>
        /// <returns>The answer.</returns>
        List<ExchangeRate> ListExchangeRates();

        /// <summary>
        /// List exchange rates
        /// </summary>
        /// <remarks>
        /// Used to list all available exchangerates
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/listExchangeRates/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<List<ExchangeRate>> ListExchangeRatesWithHttpInfo();

        /// <summary>
        /// List exchange rates
        /// </summary>
        /// <remarks>
        /// Used to list all available exchangerates
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/listExchangeRates/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<List<ExchangeRate>> ListExchangeRatesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// List exchange rates
        /// </summary>
        /// <remarks>
        /// Used to list all available exchangerates
        /// </remarks>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/listExchangeRates/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<List<ExchangeRate>>> ListExchangeRatesWithHttpInfoAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// List financial transactions
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search financial transactions.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>date</term><description>Timestamp, ✓</description></item><item><term>amount</term><description>Integer, ✓</description></item><item><term>processId</term><description>Integer, ✓</description></item><item><term>processType</term><description>String, ✓</description></item><item><term>processAction</term><description>String, ✓</description></item><item><term>processIdentifier</term><description>String, ✓</description></item><item><term>billableAmount</term><description>List &lt;Integer&gt;</description></item><item><term>billableProduct</term><description>String</description></item><item><term>billableAction</term><description>String</description></item><item><term>billableProviderName</term><description>String</description></item><item><term>currency</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.FinancialTransactionFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.FinancialTransactionOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/listFinancialTransactions/">API reference</seealso>
        /// <returns>The answer.</returns>
        FinancialTransactionsList ListFinancialTransactions(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List financial transactions
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search financial transactions.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>date</term><description>Timestamp, ✓</description></item><item><term>amount</term><description>Integer, ✓</description></item><item><term>processId</term><description>Integer, ✓</description></item><item><term>processType</term><description>String, ✓</description></item><item><term>processAction</term><description>String, ✓</description></item><item><term>processIdentifier</term><description>String, ✓</description></item><item><term>billableAmount</term><description>List &lt;Integer&gt;</description></item><item><term>billableProduct</term><description>String</description></item><item><term>billableAction</term><description>String</description></item><item><term>billableProviderName</term><description>String</description></item><item><term>currency</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.FinancialTransactionFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.FinancialTransactionOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/listFinancialTransactions/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<FinancialTransactionsList> ListFinancialTransactionsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List financial transactions
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search financial transactions.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>date</term><description>Timestamp, ✓</description></item><item><term>amount</term><description>Integer, ✓</description></item><item><term>processId</term><description>Integer, ✓</description></item><item><term>processType</term><description>String, ✓</description></item><item><term>processAction</term><description>String, ✓</description></item><item><term>processIdentifier</term><description>String, ✓</description></item><item><term>billableAmount</term><description>List &lt;Integer&gt;</description></item><item><term>billableProduct</term><description>String</description></item><item><term>billableAction</term><description>String</description></item><item><term>billableProviderName</term><description>String</description></item><item><term>currency</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.FinancialTransactionFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.FinancialTransactionOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/listFinancialTransactions/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<FinancialTransactionsList> ListFinancialTransactionsAsync(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List financial transactions
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search financial transactions.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>id</term><description>Integer, ✓</description></item><item><term>date</term><description>Timestamp, ✓</description></item><item><term>amount</term><description>Integer, ✓</description></item><item><term>processId</term><description>Integer, ✓</description></item><item><term>processType</term><description>String, ✓</description></item><item><term>processAction</term><description>String, ✓</description></item><item><term>processIdentifier</term><description>String, ✓</description></item><item><term>billableAmount</term><description>List &lt;Integer&gt;</description></item><item><term>billableProduct</term><description>String</description></item><item><term>billableAction</term><description>String</description></item><item><term>billableProviderName</term><description>String</description></item><item><term>currency</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.FinancialTransactionFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.FinancialTransactionOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/listFinancialTransactions/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<FinancialTransactionsList>> ListFinancialTransactionsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListFinancialTransactions with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseFinancialTransactionsList"/>,
        /// whose properties are all optional, where ListFinancialTransactions answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.FinancialTransactionFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.FinancialTransactionFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.FinancialTransactionOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/financial/listFinancialTransactions/">API reference</seealso>
        SparseFinancialTransactionsList ListFinancialTransactionsSparse(IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListFinancialTransactionsSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.FinancialTransactionFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.FinancialTransactionOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseFinancialTransactionsList> ListFinancialTransactionsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListFinancialTransactionsSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.FinancialTransactionFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.FinancialTransactionOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseFinancialTransactionsList> ListFinancialTransactionsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListFinancialTransactionsSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.FinancialTransactionFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.FinancialTransactionOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseFinancialTransactionsList>> ListFinancialTransactionsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListFinancialTransactions matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountFinancialTransactions(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, string? q = default);

        /// <summary>CountFinancialTransactions, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountFinancialTransactionsAsync(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListFinancialTransactions, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportFinancialTransactions, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<FinancialTransactionsList> ListFinancialTransactionsPages(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListFinancialTransactionsPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<FinancialTransactionsList> ListFinancialTransactionsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListFinancialTransactions, read a page at a time as they are needed: the
        /// entities of ListFinancialTransactionsPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<FinancialTransaction> ListFinancialTransactionsAll(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListFinancialTransactionsAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<FinancialTransaction> ListFinancialTransactionsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListFinancialTransactions matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseFinancialTransaction"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseFinancialTransaction> ExportFinancialTransactions(IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, string? q = default);

        /// <summary>ExportFinancialTransactions, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseFinancialTransaction> ExportFinancialTransactionsAsync(IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportFinancialTransactions written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportFinancialTransactions does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportFinancialTransactionsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, string? q = default);

        /// <summary>ExportFinancialTransactionsTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportFinancialTransactionsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

    }

    internal sealed class FinancialApi : IFinancialApi
    {
        private readonly ApiClient _client;
        private readonly string? _customer;
        private readonly ICacheProvider _cache;

        internal FinancialApi(ApiClient client, string? customer, ICacheProvider cache)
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

        /// <summary>The request of GetCredit, which every variant of it sends.</summary>
        private RequestOptions GetCreditRequest()
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public CreditInfo GetCredit()
        {
            var response = GetCreditWithHttpInfo();
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<CreditInfo> GetCreditWithHttpInfo() =>
            Checked("GetCredit", _client.Send<CreditInfo>("GET", "/customers/{customer}/credit", GetCreditRequest()));

        /// <inheritdoc/>
        public async Task<CreditInfo> GetCreditAsync(CancellationToken cancellationToken = default)
        {
            var response = await GetCreditWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<CreditInfo>> GetCreditWithHttpInfoAsync(CancellationToken cancellationToken = default) =>
            Checked("GetCredit", await _client.SendAsync<CreditInfo>("GET", "/customers/{customer}/credit", GetCreditRequest(), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetCustomer, which every variant of it sends.</summary>
        private RequestOptions GetCustomerRequest(string? fields = null)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public Customer GetCustomer()
        {
            var response = GetCustomerWithHttpInfo();
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<Customer> GetCustomerWithHttpInfo() =>
            Checked("GetCustomer", _client.Send<Customer>("GET", "/customers/{customer}", GetCustomerRequest()));

        /// <inheritdoc/>
        public async Task<Customer> GetCustomerAsync(CancellationToken cancellationToken = default)
        {
            var response = await GetCustomerWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<Customer>> GetCustomerWithHttpInfoAsync(CancellationToken cancellationToken = default) =>
            Checked("GetCustomer", await _client.SendAsync<Customer>("GET", "/customers/{customer}", GetCustomerRequest(), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseCustomer GetCustomerSparse(IEnumerable<Field<RealtimeRegister.Model.CustomerFields>> fields) =>
            GetCustomerSparseWithHttpInfo(fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseCustomer> GetCustomerSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.CustomerFields>> fields) =>
            Checked("GetCustomerSparse", _client.Send<SparseCustomer>("GET", "/customers/{customer}", GetCustomerRequest(fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseCustomer> GetCustomerSparseAsync(IEnumerable<Field<RealtimeRegister.Model.CustomerFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetCustomerSparseWithHttpInfoAsync(fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseCustomer>> GetCustomerSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.CustomerFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetCustomerSparse", await _client.SendAsync<SparseCustomer>("GET", "/customers/{customer}", GetCustomerRequest(fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetExchangeRates, which every variant of it sends.</summary>
        private RequestOptions GetExchangeRatesRequest(ConversionCurrency currency)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("currency", ClientUtils.ParameterToString(currency));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ExchangeRate GetExchangeRates(ConversionCurrency currency)
        {
            var response = GetExchangeRatesWithHttpInfo(currency);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<ExchangeRate> GetExchangeRatesWithHttpInfo(ConversionCurrency currency) =>
            Checked("GetExchangeRates", _client.Send<ExchangeRate>("GET", "/exchangerates/{currency}", GetExchangeRatesRequest(currency)));

        /// <inheritdoc/>
        public async Task<ExchangeRate> GetExchangeRatesAsync(ConversionCurrency currency, CancellationToken cancellationToken = default)
        {
            var response = await GetExchangeRatesWithHttpInfoAsync(currency, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<ExchangeRate>> GetExchangeRatesWithHttpInfoAsync(ConversionCurrency currency, CancellationToken cancellationToken = default) =>
            Checked("GetExchangeRates", await _client.SendAsync<ExchangeRate>("GET", "/exchangerates/{currency}", GetExchangeRatesRequest(currency), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetFinancialTransaction, which every variant of it sends.</summary>
        private RequestOptions GetFinancialTransactionRequest(long id, string? fields = null)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("id", ClientUtils.ParameterToString(id));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public FinancialTransaction GetFinancialTransaction(long id)
        {
            var response = GetFinancialTransactionWithHttpInfo(id);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<FinancialTransaction> GetFinancialTransactionWithHttpInfo(long id) =>
            Checked("GetFinancialTransaction", _client.Send<FinancialTransaction>("GET", "/billing/financialtransactions/{id}", GetFinancialTransactionRequest(id)));

        /// <inheritdoc/>
        public async Task<FinancialTransaction> GetFinancialTransactionAsync(long id, CancellationToken cancellationToken = default)
        {
            var response = await GetFinancialTransactionWithHttpInfoAsync(id, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<FinancialTransaction>> GetFinancialTransactionWithHttpInfoAsync(long id, CancellationToken cancellationToken = default) =>
            Checked("GetFinancialTransaction", await _client.SendAsync<FinancialTransaction>("GET", "/billing/financialtransactions/{id}", GetFinancialTransactionRequest(id), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseFinancialTransaction GetFinancialTransactionSparse(long id, IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields) =>
            GetFinancialTransactionSparseWithHttpInfo(id, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseFinancialTransaction> GetFinancialTransactionSparseWithHttpInfo(long id, IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields) =>
            Checked("GetFinancialTransactionSparse", _client.Send<SparseFinancialTransaction>("GET", "/billing/financialtransactions/{id}", GetFinancialTransactionRequest(id, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseFinancialTransaction> GetFinancialTransactionSparseAsync(long id, IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetFinancialTransactionSparseWithHttpInfoAsync(id, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseFinancialTransaction>> GetFinancialTransactionSparseWithHttpInfoAsync(long id, IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetFinancialTransactionSparse", await _client.SendAsync<SparseFinancialTransaction>("GET", "/billing/financialtransactions/{id}", GetFinancialTransactionRequest(id, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetPriceList, which every variant of it sends.</summary>
        private RequestOptions GetPriceListRequest(ConversionCurrency? currency)
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            if (currency != null)
            options.QueryParameters.Add("currency", ClientUtils.ParameterToString(currency));
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public PriceList GetPriceList(ConversionCurrency? currency = default)
        {
            var response = GetPriceListWithHttpInfo(currency);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<PriceList> GetPriceListWithHttpInfo(ConversionCurrency? currency = default) =>
            Checked("GetPriceList", _client.Send<PriceList>("GET", "/customers/{customer}/pricelist", GetPriceListRequest(currency)));

        /// <inheritdoc/>
        public async Task<PriceList> GetPriceListAsync(ConversionCurrency? currency = default, CancellationToken cancellationToken = default)
        {
            var response = await GetPriceListWithHttpInfoAsync(currency, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<PriceList>> GetPriceListWithHttpInfoAsync(ConversionCurrency? currency = default, CancellationToken cancellationToken = default) =>
            Checked("GetPriceList", await _client.SendAsync<PriceList>("GET", "/customers/{customer}/pricelist", GetPriceListRequest(currency), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public PriceList GetPriceListCached(ConversionCurrency? currency = default) =>
            Sync.Run(() => GetPriceListCachedAsync(currency, CancellationToken.None));

        /// <inheritdoc/>
        public async Task<PriceList> GetPriceListCachedAsync(ConversionCurrency? currency = default, CancellationToken cancellationToken = default)
        {
            // the base url first: one cache can serve clients of two environments with one customer handle
            var key = Caching.Key(_client.BaseUrl, _customer, "GetPriceList", currency);
            if (Caching.Read<PriceList>(await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false)) is { } cached)
            {
                return cached;
            }
            var result = await GetPriceListAsync(currency, cancellationToken).ConfigureAwait(false);
            // the answer as text, so a caller changing the model it was handed cannot change the cache
            await _cache.SetAsync(key, Json.Serialize(result), TimeSpan.FromSeconds(86400), cancellationToken).ConfigureAwait(false);
            return result;
        }

        /// <summary>The request of ListExchangeRates, which every variant of it sends.</summary>
        private RequestOptions ListExchangeRatesRequest()
        {
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public List<ExchangeRate> ListExchangeRates()
        {
            var response = ListExchangeRatesWithHttpInfo();
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<List<ExchangeRate>> ListExchangeRatesWithHttpInfo() =>
            Checked("ListExchangeRates", _client.Send<List<ExchangeRate>>("GET", "/exchangerates", ListExchangeRatesRequest()));

        /// <inheritdoc/>
        public async Task<List<ExchangeRate>> ListExchangeRatesAsync(CancellationToken cancellationToken = default)
        {
            var response = await ListExchangeRatesWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<List<ExchangeRate>>> ListExchangeRatesWithHttpInfoAsync(CancellationToken cancellationToken = default) =>
            Checked("ListExchangeRates", await _client.SendAsync<List<ExchangeRate>>("GET", "/exchangerates", ListExchangeRatesRequest(), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of ListFinancialTransactions, which every variant of it sends.</summary>
        private RequestOptions ListFinancialTransactionsRequest(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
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
        public FinancialTransactionsList ListFinancialTransactions(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListFinancialTransactionsWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<FinancialTransactionsList> ListFinancialTransactionsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListFinancialTransactions", _client.Send<FinancialTransactionsList>("GET", "/billing/financialtransactions", ListFinancialTransactionsRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<FinancialTransactionsList> ListFinancialTransactionsAsync(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListFinancialTransactionsWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<FinancialTransactionsList>> ListFinancialTransactionsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListFinancialTransactions", await _client.SendAsync<FinancialTransactionsList>("GET", "/billing/financialtransactions", ListFinancialTransactionsRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseFinancialTransactionsList ListFinancialTransactionsSparse(IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListFinancialTransactionsSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseFinancialTransactionsList> ListFinancialTransactionsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListFinancialTransactionsSparse", _client.Send<SparseFinancialTransactionsList>("GET", "/billing/financialtransactions", ListFinancialTransactionsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseFinancialTransactionsList> ListFinancialTransactionsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListFinancialTransactionsSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseFinancialTransactionsList>> ListFinancialTransactionsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListFinancialTransactionsSparse", await _client.SendAsync<SparseFinancialTransactionsList>("GET", "/billing/financialtransactions", ListFinancialTransactionsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountFinancialTransactions(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListFinancialTransactions", ListFinancialTransactions(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountFinancialTransactionsAsync(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListFinancialTransactions", (await ListFinancialTransactionsAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<FinancialTransactionsList> ListFinancialTransactionsPages(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListFinancialTransactions(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<FinancialTransactionsList> ListFinancialTransactionsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListFinancialTransactionsAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<FinancialTransaction> ListFinancialTransactionsAll(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListFinancialTransactionsPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<FinancialTransaction> ListFinancialTransactionsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListFinancialTransactionsPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListFinancialTransactions: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListFinancialTransactionsExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order, string? q)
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
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/billing/financialtransactions", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseFinancialTransaction> ExportFinancialTransactions(IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, string? q = default)
        {
            var request = ListFinancialTransactionsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseFinancialTransaction>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseFinancialTransaction> ExportFinancialTransactionsAsync(IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListFinancialTransactionsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseFinancialTransaction>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportFinancialTransactionsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListFinancialTransactionsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportFinancialTransactionsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.FinancialTransactionFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.FinancialTransactionFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.FinancialTransactionFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListFinancialTransactionsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }
    }
}
