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
    /// The Contacts operations: <c>client.Contacts</c>.
    /// </summary>
    public interface IContactsApi
    {
        /// <summary>
        /// Add contact registry properties
        /// </summary>
        /// <remarks>
        /// Used to add contact registry properties, available properties can be dynamically listed using the <see href="https://realtimeregister.com/docs/api/providers/infoTld/">tld info</see> call. Also an overview is provided on the <see href="https://dm.realtimeregister.com/docs/api/tlds/metadata#contactProperties">properties overview</see> page.
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="registry">The name of the registry</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/addContactRegistryProperties/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse AddContactRegistryProperties(string handle, string registry, AddContactRegistryPropertiesCommand command);

        /// <summary>
        /// Add contact registry properties
        /// </summary>
        /// <remarks>
        /// Used to add contact registry properties, available properties can be dynamically listed using the <see href="https://realtimeregister.com/docs/api/providers/infoTld/">tld info</see> call. Also an overview is provided on the <see href="https://dm.realtimeregister.com/docs/api/tlds/metadata#contactProperties">properties overview</see> page.
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="registry">The name of the registry</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/addContactRegistryProperties/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> AddContactRegistryPropertiesWithHttpInfo(string handle, string registry, AddContactRegistryPropertiesCommand command);

        /// <summary>
        /// Add contact registry properties
        /// </summary>
        /// <remarks>
        /// Used to add contact registry properties, available properties can be dynamically listed using the <see href="https://realtimeregister.com/docs/api/providers/infoTld/">tld info</see> call. Also an overview is provided on the <see href="https://dm.realtimeregister.com/docs/api/tlds/metadata#contactProperties">properties overview</see> page.
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="registry">The name of the registry</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/addContactRegistryProperties/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> AddContactRegistryPropertiesAsync(string handle, string registry, AddContactRegistryPropertiesCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Add contact registry properties
        /// </summary>
        /// <remarks>
        /// Used to add contact registry properties, available properties can be dynamically listed using the <see href="https://realtimeregister.com/docs/api/providers/infoTld/">tld info</see> call. Also an overview is provided on the <see href="https://dm.realtimeregister.com/docs/api/tlds/metadata#contactProperties">properties overview</see> page.
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="registry">The name of the registry</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/addContactRegistryProperties/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> AddContactRegistryPropertiesWithHttpInfoAsync(string handle, string registry, AddContactRegistryPropertiesCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Contact
        /// </summary>
        /// <remarks>
        /// Used to create a contact
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/createContact/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse CreateContact(string handle, CreateContactCommand command);

        /// <summary>
        /// Create Contact
        /// </summary>
        /// <remarks>
        /// Used to create a contact
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/createContact/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> CreateContactWithHttpInfo(string handle, CreateContactCommand command);

        /// <summary>
        /// Create Contact
        /// </summary>
        /// <remarks>
        /// Used to create a contact
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/createContact/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> CreateContactAsync(string handle, CreateContactCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Contact
        /// </summary>
        /// <remarks>
        /// Used to create a contact
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/createContact/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> CreateContactWithHttpInfoAsync(string handle, CreateContactCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete contact
        /// </summary>
        /// <remarks>
        /// Used to delete a contact
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/deleteContact/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse DeleteContact(string handle);

        /// <summary>
        /// Delete contact
        /// </summary>
        /// <remarks>
        /// Used to delete a contact
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/deleteContact/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> DeleteContactWithHttpInfo(string handle);

        /// <summary>
        /// Delete contact
        /// </summary>
        /// <remarks>
        /// Used to delete a contact
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/deleteContact/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> DeleteContactAsync(string handle, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete contact
        /// </summary>
        /// <remarks>
        /// Used to delete a contact
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/deleteContact/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> DeleteContactWithHttpInfoAsync(string handle, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get contact
        /// </summary>
        /// <remarks>
        /// Used to get a contact
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/getContact/">API reference</seealso>
        /// <returns>The answer.</returns>
        Contact GetContact(string handle);

        /// <summary>
        /// Get contact
        /// </summary>
        /// <remarks>
        /// Used to get a contact
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/getContact/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<Contact> GetContactWithHttpInfo(string handle);

        /// <summary>
        /// Get contact
        /// </summary>
        /// <remarks>
        /// Used to get a contact
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/getContact/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<Contact> GetContactAsync(string handle, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get contact
        /// </summary>
        /// <remarks>
        /// Used to get a contact
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/getContact/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<Contact>> GetContactWithHttpInfoAsync(string handle, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetContact with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseContact"/>,
        /// whose properties are all optional, where GetContact answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.ContactFields"/>; at least one.</param>
        /// <param name="handle">The contact handle</param>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/getContact/">API reference</seealso>
        SparseContact GetContactSparse(string handle, IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields);

        /// <summary>GetContactSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="handle">The contact handle</param>
        ApiResponse<SparseContact> GetContactSparseWithHttpInfo(string handle, IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields);

        /// <summary>GetContactSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="handle">The contact handle</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseContact> GetContactSparseAsync(string handle, IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetContactSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="handle">The contact handle</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseContact>> GetContactSparseWithHttpInfoAsync(string handle, IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get country
        /// </summary>
        /// <remarks>
        /// Used to get a country
        /// </remarks>
        /// <param name="code">The ISO 3166-1 alpha-2 country code</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/getCountry/">API reference</seealso>
        /// <returns>The answer.</returns>
        Country GetCountry(string code);

        /// <summary>
        /// Get country
        /// </summary>
        /// <remarks>
        /// Used to get a country
        /// </remarks>
        /// <param name="code">The ISO 3166-1 alpha-2 country code</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/getCountry/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<Country> GetCountryWithHttpInfo(string code);

        /// <summary>
        /// Get country
        /// </summary>
        /// <remarks>
        /// Used to get a country
        /// </remarks>
        /// <param name="code">The ISO 3166-1 alpha-2 country code</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/getCountry/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<Country> GetCountryAsync(string code, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get country
        /// </summary>
        /// <remarks>
        /// Used to get a country
        /// </remarks>
        /// <param name="code">The ISO 3166-1 alpha-2 country code</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/getCountry/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<Country>> GetCountryWithHttpInfoAsync(string code, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetCountry with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseCountry"/>,
        /// whose properties are all optional, where GetCountry answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.CountryFields"/>; at least one.</param>
        /// <param name="code">The ISO 3166-1 alpha-2 country code</param>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/getCountry/">API reference</seealso>
        SparseCountry GetCountrySparse(string code, IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields);

        /// <summary>GetCountrySparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="code">The ISO 3166-1 alpha-2 country code</param>
        ApiResponse<SparseCountry> GetCountrySparseWithHttpInfo(string code, IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields);

        /// <summary>GetCountrySparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="code">The ISO 3166-1 alpha-2 country code</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseCountry> GetCountrySparseAsync(string code, IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetCountrySparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="code">The ISO 3166-1 alpha-2 country code</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseCountry>> GetCountrySparseWithHttpInfoAsync(string code, IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetCountry, answered from the client's cache for 86400 seconds after the api
        /// answered it. GetCountry itself always asks the api.
        /// </summary>
        /// <param name="code">The ISO 3166-1 alpha-2 country code</param>
        Country GetCountryCached(string code);

        /// <summary>GetCountryCached, asynchronously.</summary>
        /// <param name="code">The ISO 3166-1 alpha-2 country code</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<Country> GetCountryCachedAsync(string code, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get validation category
        /// </summary>
        /// <remarks>
        /// Used to get a validation category
        /// </remarks>
        /// <param name="category">The validation category name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/getValidationCategory/">API reference</seealso>
        /// <returns>The answer.</returns>
        ValidationCategory GetValidationCategory(string category);

        /// <summary>
        /// Get validation category
        /// </summary>
        /// <remarks>
        /// Used to get a validation category
        /// </remarks>
        /// <param name="category">The validation category name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/getValidationCategory/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<ValidationCategory> GetValidationCategoryWithHttpInfo(string category);

        /// <summary>
        /// Get validation category
        /// </summary>
        /// <remarks>
        /// Used to get a validation category
        /// </remarks>
        /// <param name="category">The validation category name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/getValidationCategory/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<ValidationCategory> GetValidationCategoryAsync(string category, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get validation category
        /// </summary>
        /// <remarks>
        /// Used to get a validation category
        /// </remarks>
        /// <param name="category">The validation category name</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/getValidationCategory/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<ValidationCategory>> GetValidationCategoryWithHttpInfoAsync(string category, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetValidationCategory with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseValidationCategory"/>,
        /// whose properties are all optional, where GetValidationCategory answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.ValidationCategoryFields"/>; at least one.</param>
        /// <param name="category">The validation category name</param>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/getValidationCategory/">API reference</seealso>
        SparseValidationCategory GetValidationCategorySparse(string category, IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields);

        /// <summary>GetValidationCategorySparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="category">The validation category name</param>
        ApiResponse<SparseValidationCategory> GetValidationCategorySparseWithHttpInfo(string category, IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields);

        /// <summary>GetValidationCategorySparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="category">The validation category name</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseValidationCategory> GetValidationCategorySparseAsync(string category, IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>GetValidationCategorySparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="category">The validation category name</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseValidationCategory>> GetValidationCategorySparseWithHttpInfoAsync(string category, IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields, CancellationToken cancellationToken = default);

        /// <summary>
        /// GetValidationCategory, answered from the client's cache for 86400 seconds after the api
        /// answered it. GetValidationCategory itself always asks the api.
        /// </summary>
        /// <param name="category">The validation category name</param>
        ValidationCategory GetValidationCategoryCached(string category);

        /// <summary>GetValidationCategoryCached, asynchronously.</summary>
        /// <param name="category">The validation category name</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ValidationCategory> GetValidationCategoryCachedAsync(string category, CancellationToken cancellationToken = default);

        /// <summary>
        /// List contacts
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search contacts.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>addressLine</term><description>List &lt;String&gt;</description></item><item><term>handle</term><description>String, ✓</description></item><item><term>organization</term><description>String, ✓</description></item><item><term>name</term><description>String, ✓</description></item><item><term>postalCode</term><description>String, ✓</description></item><item><term>city</term><description>String, ✓</description></item><item><term>state</term><description>String, ✓</description></item><item><term>country</term><description>String, ✓</description></item><item><term>registries</term><description>String</description></item><item><term>email</term><description>String, ✓</description></item><item><term>voice</term><description>String, ✓</description></item><item><term>fax</term><description>String, ✓</description></item><item><term>brand</term><description>String, ✓</description></item><item><term>validation</term><description>String</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>disclosedFields</term><description>List &lt;Enum&gt;</description></item><item><term>verificationClaims</term><description>List &lt;Enum&gt;</description></item><item><term>verificationSource</term><description>String</description></item><item><term>verificationDate</term><description>Timestamp</description></item><item><term>verificationMethod</term><description>Enum</description></item><item><term>verificationProof</term><description>Enum</description></item><item><term>verificationExternalId</term><description>String</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ContactFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ContactOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/listContacts/">API reference</seealso>
        /// <returns>The answer.</returns>
        ContactsList ListContacts(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List contacts
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search contacts.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>addressLine</term><description>List &lt;String&gt;</description></item><item><term>handle</term><description>String, ✓</description></item><item><term>organization</term><description>String, ✓</description></item><item><term>name</term><description>String, ✓</description></item><item><term>postalCode</term><description>String, ✓</description></item><item><term>city</term><description>String, ✓</description></item><item><term>state</term><description>String, ✓</description></item><item><term>country</term><description>String, ✓</description></item><item><term>registries</term><description>String</description></item><item><term>email</term><description>String, ✓</description></item><item><term>voice</term><description>String, ✓</description></item><item><term>fax</term><description>String, ✓</description></item><item><term>brand</term><description>String, ✓</description></item><item><term>validation</term><description>String</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>disclosedFields</term><description>List &lt;Enum&gt;</description></item><item><term>verificationClaims</term><description>List &lt;Enum&gt;</description></item><item><term>verificationSource</term><description>String</description></item><item><term>verificationDate</term><description>Timestamp</description></item><item><term>verificationMethod</term><description>Enum</description></item><item><term>verificationProof</term><description>Enum</description></item><item><term>verificationExternalId</term><description>String</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ContactFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ContactOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/listContacts/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<ContactsList> ListContactsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List contacts
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search contacts.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>addressLine</term><description>List &lt;String&gt;</description></item><item><term>handle</term><description>String, ✓</description></item><item><term>organization</term><description>String, ✓</description></item><item><term>name</term><description>String, ✓</description></item><item><term>postalCode</term><description>String, ✓</description></item><item><term>city</term><description>String, ✓</description></item><item><term>state</term><description>String, ✓</description></item><item><term>country</term><description>String, ✓</description></item><item><term>registries</term><description>String</description></item><item><term>email</term><description>String, ✓</description></item><item><term>voice</term><description>String, ✓</description></item><item><term>fax</term><description>String, ✓</description></item><item><term>brand</term><description>String, ✓</description></item><item><term>validation</term><description>String</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>disclosedFields</term><description>List &lt;Enum&gt;</description></item><item><term>verificationClaims</term><description>List &lt;Enum&gt;</description></item><item><term>verificationSource</term><description>String</description></item><item><term>verificationDate</term><description>Timestamp</description></item><item><term>verificationMethod</term><description>Enum</description></item><item><term>verificationProof</term><description>Enum</description></item><item><term>verificationExternalId</term><description>String</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ContactFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ContactOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/listContacts/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<ContactsList> ListContactsAsync(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List contacts
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search contacts.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>addressLine</term><description>List &lt;String&gt;</description></item><item><term>handle</term><description>String, ✓</description></item><item><term>organization</term><description>String, ✓</description></item><item><term>name</term><description>String, ✓</description></item><item><term>postalCode</term><description>String, ✓</description></item><item><term>city</term><description>String, ✓</description></item><item><term>state</term><description>String, ✓</description></item><item><term>country</term><description>String, ✓</description></item><item><term>registries</term><description>String</description></item><item><term>email</term><description>String, ✓</description></item><item><term>voice</term><description>String, ✓</description></item><item><term>fax</term><description>String, ✓</description></item><item><term>brand</term><description>String, ✓</description></item><item><term>validation</term><description>String</description></item><item><term>createdDate</term><description>Timestamp, ✓</description></item><item><term>updatedDate</term><description>Timestamp, ✓</description></item><item><term>disclosedFields</term><description>List &lt;Enum&gt;</description></item><item><term>verificationClaims</term><description>List &lt;Enum&gt;</description></item><item><term>verificationSource</term><description>String</description></item><item><term>verificationDate</term><description>Timestamp</description></item><item><term>verificationMethod</term><description>Enum</description></item><item><term>verificationProof</term><description>Enum</description></item><item><term>verificationExternalId</term><description>String</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ContactFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ContactOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/listContacts/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<ContactsList>> ListContactsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListContacts with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseContactsList"/>,
        /// whose properties are all optional, where ListContacts answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.ContactFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ContactFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ContactOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/listContacts/">API reference</seealso>
        SparseContactsList ListContactsSparse(IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListContactsSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ContactFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ContactOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseContactsList> ListContactsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListContactsSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ContactFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ContactOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseContactsList> ListContactsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListContactsSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ContactFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ContactOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseContactsList>> ListContactsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListContacts matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountContacts(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, string? q = default);

        /// <summary>CountContacts, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountContactsAsync(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListContacts, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportContacts, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<ContactsList> ListContactsPages(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListContactsPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<ContactsList> ListContactsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListContacts, read a page at a time as they are needed: the
        /// entities of ListContactsPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<Contact> ListContactsAll(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListContactsAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<Contact> ListContactsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListContacts matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseContact"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseContact> ExportContacts(IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, string? q = default);

        /// <summary>ExportContacts, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseContact> ExportContactsAsync(IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportContacts written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportContacts does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportContactsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.ContactFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, string? q = default);

        /// <summary>ExportContactsTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportContactsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.ContactFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List countries
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search countries.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>code</term><description>String, ✓</description></item><item><term>name</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.CountryFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.CountryOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/listCountries/">API reference</seealso>
        /// <returns>The answer.</returns>
        CountriesList ListCountries(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List countries
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search countries.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>code</term><description>String, ✓</description></item><item><term>name</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.CountryFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.CountryOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/listCountries/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<CountriesList> ListCountriesWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List countries
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search countries.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>code</term><description>String, ✓</description></item><item><term>name</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.CountryFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.CountryOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/listCountries/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<CountriesList> ListCountriesAsync(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List countries
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search countries.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>code</term><description>String, ✓</description></item><item><term>name</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.CountryFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.CountryOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/listCountries/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<CountriesList>> ListCountriesWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListCountries with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseCountriesList"/>,
        /// whose properties are all optional, where ListCountries answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.CountryFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.CountryFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.CountryOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/listCountries/">API reference</seealso>
        SparseCountriesList ListCountriesSparse(IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListCountriesSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.CountryFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.CountryOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseCountriesList> ListCountriesSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListCountriesSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.CountryFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.CountryOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseCountriesList> ListCountriesSparseAsync(IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListCountriesSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.CountryFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.CountryOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseCountriesList>> ListCountriesSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListCountries matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountCountries(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, string? q = default);

        /// <summary>CountCountries, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountCountriesAsync(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListCountries, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportCountries, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<CountriesList> ListCountriesPages(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListCountriesPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<CountriesList> ListCountriesPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListCountries, read a page at a time as they are needed: the
        /// entities of ListCountriesPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<Country> ListCountriesAll(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListCountriesAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<Country> ListCountriesAllAsync(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListCountries matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseCountry"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseCountry> ExportCountries(IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, string? q = default);

        /// <summary>ExportCountries, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseCountry> ExportCountriesAsync(IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportCountries written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportCountries does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportCountriesTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.CountryFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, string? q = default);

        /// <summary>ExportCountriesTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportCountriesToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.CountryFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListCountries, answered from the client's cache for 86400 seconds after the api
        /// answered it. ListCountries itself always asks the api.
        /// </summary>
        /// <param name="filter"><para>Filtering is used to select a subset of entities. The specific fields that support filtering differ per listing. Specifying multiple filters on the same field is supported.</para><para>Filter parameters are structured so that the key contains the field to filter and the operator separated by a colon (":") and the value is the value to apply the operator to. The colon and operator are optional and will default to the equal ("eq") operator, the allowed operator types differ per field type.</para></param>
        /// <param name="order">The field to use for ordering, default differs per listing. When prefixed with a minus sign ("-") ordering will be descending. To order by multiple fields, pass them as a comma separated list ("order=-createdDate,domainName"); they are applied in the order they appear. For backwards compatibility the parameter may also be repeated ("order=-createdDate&amp;order=domainName").</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        CountriesList ListCountriesCached(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListCountriesCached, asynchronously.</summary>
        /// <param name="filter"><para>Filtering is used to select a subset of entities. The specific fields that support filtering differ per listing. Specifying multiple filters on the same field is supported.</para><para>Filter parameters are structured so that the key contains the field to filter and the operator separated by a colon (":") and the value is the value to apply the operator to. The colon and operator are optional and will default to the equal ("eq") operator, the allowed operator types differ per field type.</para></param>
        /// <param name="order">The field to use for ordering, default differs per listing. When prefixed with a minus sign ("-") ordering will be descending. To order by multiple fields, pass them as a comma separated list ("order=-createdDate,domainName"); they are applied in the order they appear. For backwards compatibility the parameter may also be repeated ("order=-createdDate&amp;order=domainName").</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<CountriesList> ListCountriesCachedAsync(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List validation categories
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search validation categories.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>name</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ValidationCategoryFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ValidationCategoryOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/listValidationCategories/">API reference</seealso>
        /// <returns>The answer.</returns>
        ValidationCategoriesList ListValidationCategories(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List validation categories
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search validation categories.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>name</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ValidationCategoryFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ValidationCategoryOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/listValidationCategories/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<ValidationCategoriesList> ListValidationCategoriesWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>
        /// List validation categories
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search validation categories.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>name</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ValidationCategoryFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ValidationCategoryOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/listValidationCategories/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The answer.</returns>
        Task<ValidationCategoriesList> ListValidationCategoriesAsync(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// List validation categories
        /// </summary>
        /// <remarks>
        /// <para>Used to list and search validation categories.</para><para>The request parameters are expected in the generic listing request format, available filter and order fields are listed below.</para><list type="table"><listheader><term>Name</term><description>Type, Sortable</description></listheader><item><term>name</term><description>String, ✓</description></item></list>
        /// </remarks>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ValidationCategoryFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ValidationCategoryOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/listValidationCategories/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<ValidationCategoriesList>> ListValidationCategoriesWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListValidationCategories with a <c>fields</c> selection: the api sends the identifying fields and
        /// the ones named, so the answer is a <see cref="SparseValidationCategoriesList"/>,
        /// whose properties are all optional, where ListValidationCategories answers with every property its model requires.
        /// </summary>
        /// <param name="fields">What to select, each a field of <see cref="RealtimeRegister.Model.ValidationCategoryFields"/>; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ValidationCategoryFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ValidationCategoryOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/listValidationCategories/">API reference</seealso>
        SparseValidationCategoriesList ListValidationCategoriesSparse(IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListValidationCategoriesSparse, with the response's status and headers.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ValidationCategoryFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ValidationCategoryOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ApiResponse<SparseValidationCategoriesList> ListValidationCategoriesSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListValidationCategoriesSparse, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ValidationCategoryFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ValidationCategoryOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<SparseValidationCategoriesList> ListValidationCategoriesSparseAsync(IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>ListValidationCategoriesSparseWithHttpInfo, asynchronously.</summary>
        /// <param name="fields">What to select; at least one.</param>
        /// <param name="filter">The conditions to filter on, each built with a field of <see cref="RealtimeRegister.Model.ValidationCategoryFilter"/>: one query parameter each, in the order given. The same field may repeat; the api matches what meets every condition.</param>
        /// <param name="order">How to order the result, each value from <see cref="RealtimeRegister.Model.ValidationCategoryOrder"/>.</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ApiResponse<SparseValidationCategoriesList>> ListValidationCategoriesSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// How many records ListValidationCategories matches, without reading any: <paramref name="filter"/>
        /// and <paramref name="q"/> select them as they do on the listing.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        long CountValidationCategories(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, string? q = default);

        /// <summary>CountValidationCategories, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<long> CountValidationCategoriesAsync(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every page of ListValidationCategories, one request each, as they are read: from
        /// <paramref name="offset"/> on, <paramref name="limit"/> at a time.
        /// </summary>
        /// <remarks>
        /// Each request is a listing of its own, so a record created or deleted while the pages
        /// are read can be missed or seen twice. For a complete, coherent read take
        /// ExportValidationCategories, one request.
        /// </remarks>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<ValidationCategoriesList> ListValidationCategoriesPages(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListValidationCategoriesPages, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<ValidationCategoriesList> ListValidationCategoriesPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record of ListValidationCategories, read a page at a time as they are needed: the
        /// entities of ListValidationCategoriesPages, one after another.
        /// </summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<ValidationCategory> ListValidationCategoriesAll(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default);

        /// <summary>ListValidationCategoriesAll, asynchronously.</summary>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the result.</param>
        /// <param name="offset">Where to start; the first record by default.</param>
        /// <param name="limit">How many records a page holds; the api's default when not given.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the walk.</param>
        IAsyncEnumerable<ValidationCategory> ListValidationCategoriesAllAsync(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Every record ListValidationCategories matches, in one request, each row read off the answer as
        /// it arrives: the answer is never held whole. It requires a fields selection: a row holds
        /// the identifying fields and the ones named in <paramref name="fields"/>, so it is a
        /// <see cref="SparseValidationCategory"/>.
        /// </summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        IEnumerable<SparseValidationCategory> ExportValidationCategories(IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, string? q = default);

        /// <summary>ExportValidationCategories, asynchronously. It requires a fields selection.</summary>
        /// <param name="fields">What each row holds besides the identifying fields; at least one.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        IAsyncEnumerable<SparseValidationCategory> ExportValidationCategoriesAsync(IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// The export of ExportValidationCategories written to <paramref name="sink"/> as it
        /// arrives, the bytes exactly as the api sent them: nothing is parsed and nothing held
        /// whole. The stream stays open; it is the caller's. A body that ends before the export
        /// does fails as ExportValidationCategories does; the bytes that came stay written.
        /// </summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <returns>How many bytes were written.</returns>
        long ExportValidationCategoriesTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, string? q = default);

        /// <summary>ExportValidationCategoriesTo, asynchronously.</summary>
        /// <param name="sink">Where the answer goes.</param>
        /// <param name="fields">What each row holds besides the identifying fields.</param>
        /// <param name="filter">The conditions to filter on.</param>
        /// <param name="order">How to order the rows.</param>
        /// <param name="q">The text to search for.</param>
        /// <param name="cancellationToken">Cancels the export.</param>
        /// <returns>How many bytes were written.</returns>
        Task<long> ExportValidationCategoriesToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// ListValidationCategories, answered from the client's cache for 86400 seconds after the api
        /// answered it. ListValidationCategories itself always asks the api.
        /// </summary>
        /// <param name="filter"><para>Filtering is used to select a subset of entities. The specific fields that support filtering differ per listing. Specifying multiple filters on the same field is supported.</para><para>Filter parameters are structured so that the key contains the field to filter and the operator separated by a colon (":") and the value is the value to apply the operator to. The colon and operator are optional and will default to the equal ("eq") operator, the allowed operator types differ per field type.</para></param>
        /// <param name="order">The field to use for ordering, default differs per listing. When prefixed with a minus sign ("-") ordering will be descending. To order by multiple fields, pass them as a comma separated list ("order=-createdDate,domainName"); they are applied in the order they appear. For backwards compatibility the parameter may also be repeated ("order=-createdDate&amp;order=domainName").</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        ValidationCategoriesList ListValidationCategoriesCached(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default);

        /// <summary>ListValidationCategoriesCached, asynchronously.</summary>
        /// <param name="filter"><para>Filtering is used to select a subset of entities. The specific fields that support filtering differ per listing. Specifying multiple filters on the same field is supported.</para><para>Filter parameters are structured so that the key contains the field to filter and the operator separated by a colon (":") and the value is the value to apply the operator to. The colon and operator are optional and will default to the equal ("eq") operator, the allowed operator types differ per field type.</para></param>
        /// <param name="order">The field to use for ordering, default differs per listing. When prefixed with a minus sign ("-") ordering will be descending. To order by multiple fields, pass them as a comma separated list ("order=-createdDate,domainName"); they are applied in the order they appear. For backwards compatibility the parameter may also be repeated ("order=-createdDate&amp;order=domainName").</param>
        /// <param name="offset">The offset to start at</param>
        /// <param name="limit">The number of entities to request, defaults to 10. A count only query can be done with a limit of 0.</param>
        /// <param name="q">Generic search over all fields</param>
        /// <param name="total">The default is to return a total count of all matched entities in the result, if this is not necessary it can be omitted with this flag. This will result in a speed improvement</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<ValidationCategoriesList> ListValidationCategoriesCachedAsync(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default);

        /// <summary>
        /// Split Contact
        /// </summary>
        /// <remarks>
        /// <para>Used to split a contact in two separate contacts. Main purpose is to enable updates to a contact when a registry does not allow a specific update without having to update all domains using the contact. In this case the "split" can be used to separate the prohibiting registries to a new contact, enabling the existing contact to be updated.</para><para>The new contact will have the same contact details and validations are copied. Additional properties will be moved to the new contact for the selected registries, others will stay at the old contact.</para><para>All domains from the selected registries, using the old contact, will be updated to use the new contact. No actual change is made at the registry.</para><para>This method can also be used to duplicate a contact while retaining its validations.</para>
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/splitContact/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse SplitContact(string handle, SplitContactCommand command);

        /// <summary>
        /// Split Contact
        /// </summary>
        /// <remarks>
        /// <para>Used to split a contact in two separate contacts. Main purpose is to enable updates to a contact when a registry does not allow a specific update without having to update all domains using the contact. In this case the "split" can be used to separate the prohibiting registries to a new contact, enabling the existing contact to be updated.</para><para>The new contact will have the same contact details and validations are copied. Additional properties will be moved to the new contact for the selected registries, others will stay at the old contact.</para><para>All domains from the selected registries, using the old contact, will be updated to use the new contact. No actual change is made at the registry.</para><para>This method can also be used to duplicate a contact while retaining its validations.</para>
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/splitContact/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> SplitContactWithHttpInfo(string handle, SplitContactCommand command);

        /// <summary>
        /// Split Contact
        /// </summary>
        /// <remarks>
        /// <para>Used to split a contact in two separate contacts. Main purpose is to enable updates to a contact when a registry does not allow a specific update without having to update all domains using the contact. In this case the "split" can be used to separate the prohibiting registries to a new contact, enabling the existing contact to be updated.</para><para>The new contact will have the same contact details and validations are copied. Additional properties will be moved to the new contact for the selected registries, others will stay at the old contact.</para><para>All domains from the selected registries, using the old contact, will be updated to use the new contact. No actual change is made at the registry.</para><para>This method can also be used to duplicate a contact while retaining its validations.</para>
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/splitContact/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> SplitContactAsync(string handle, SplitContactCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Split Contact
        /// </summary>
        /// <remarks>
        /// <para>Used to split a contact in two separate contacts. Main purpose is to enable updates to a contact when a registry does not allow a specific update without having to update all domains using the contact. In this case the "split" can be used to separate the prohibiting registries to a new contact, enabling the existing contact to be updated.</para><para>The new contact will have the same contact details and validations are copied. Additional properties will be moved to the new contact for the selected registries, others will stay at the old contact.</para><para>All domains from the selected registries, using the old contact, will be updated to use the new contact. No actual change is made at the registry.</para><para>This method can also be used to duplicate a contact while retaining its validations.</para>
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/splitContact/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> SplitContactWithHttpInfoAsync(string handle, SplitContactCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Contact
        /// </summary>
        /// <remarks>
        /// Used to update a contact. Only specified fields are updated, to remove an optional field specify it as empty.
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/updateContact/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse UpdateContact(string handle, UpdateContactCommand command);

        /// <summary>
        /// Update Contact
        /// </summary>
        /// <remarks>
        /// Used to update a contact. Only specified fields are updated, to remove an optional field specify it as empty.
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/updateContact/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> UpdateContactWithHttpInfo(string handle, UpdateContactCommand command);

        /// <summary>
        /// Update Contact
        /// </summary>
        /// <remarks>
        /// Used to update a contact. Only specified fields are updated, to remove an optional field specify it as empty.
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/updateContact/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> UpdateContactAsync(string handle, UpdateContactCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Contact
        /// </summary>
        /// <remarks>
        /// Used to update a contact. Only specified fields are updated, to remove an optional field specify it as empty.
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/updateContact/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> UpdateContactWithHttpInfoAsync(string handle, UpdateContactCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update contact registry properties
        /// </summary>
        /// <remarks>
        /// Used to update contact registry properties, available properties can be dynamically listed using the <see href="https://realtimeregister.com/docs/api/providers/infoTld/">tld info</see> call. Also an overview is provided on the <see href="https://dm.realtimeregister.com/app/support/metadata#tab-contactProperties">properties overview</see> page.
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="registry">The name of the registry</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/updateContactRegistryProperties/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse UpdateContactRegistryProperties(string handle, string registry, UpdateContactRegistryPropertiesCommand command);

        /// <summary>
        /// Update contact registry properties
        /// </summary>
        /// <remarks>
        /// Used to update contact registry properties, available properties can be dynamically listed using the <see href="https://realtimeregister.com/docs/api/providers/infoTld/">tld info</see> call. Also an overview is provided on the <see href="https://dm.realtimeregister.com/app/support/metadata#tab-contactProperties">properties overview</see> page.
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="registry">The name of the registry</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/updateContactRegistryProperties/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> UpdateContactRegistryPropertiesWithHttpInfo(string handle, string registry, UpdateContactRegistryPropertiesCommand command);

        /// <summary>
        /// Update contact registry properties
        /// </summary>
        /// <remarks>
        /// Used to update contact registry properties, available properties can be dynamically listed using the <see href="https://realtimeregister.com/docs/api/providers/infoTld/">tld info</see> call. Also an overview is provided on the <see href="https://dm.realtimeregister.com/app/support/metadata#tab-contactProperties">properties overview</see> page.
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="registry">The name of the registry</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/updateContactRegistryProperties/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> UpdateContactRegistryPropertiesAsync(string handle, string registry, UpdateContactRegistryPropertiesCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update contact registry properties
        /// </summary>
        /// <remarks>
        /// Used to update contact registry properties, available properties can be dynamically listed using the <see href="https://realtimeregister.com/docs/api/providers/infoTld/">tld info</see> call. Also an overview is provided on the <see href="https://dm.realtimeregister.com/app/support/metadata#tab-contactProperties">properties overview</see> page.
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="registry">The name of the registry</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/updateContactRegistryProperties/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> UpdateContactRegistryPropertiesWithHttpInfoAsync(string handle, string registry, UpdateContactRegistryPropertiesCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Validate contact
        /// </summary>
        /// <remarks>
        /// Used to start preemptive validation of a contact or send a reminder for an active contact validation.
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/validateContact/">API reference</seealso>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        ProcessResponse ValidateContact(string handle, ValidateContactCommand command);

        /// <summary>
        /// Validate contact
        /// </summary>
        /// <remarks>
        /// Used to start preemptive validation of a contact or send a reminder for an active contact validation.
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/validateContact/">API reference</seealso>
        /// <returns>The response: its status, its headers and the body.</returns>
        ApiResponse<object> ValidateContactWithHttpInfo(string handle, ValidateContactCommand command);

        /// <summary>
        /// Validate contact
        /// </summary>
        /// <remarks>
        /// Used to start preemptive validation of a contact or send a reminder for an active contact validation.
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/validateContact/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The process the command started: <see cref="RealtimeRegister.Client.ProcessResponse.ProcessId"/> ties the notifications and <c>GetProcess</c> to this call, and <see cref="RealtimeRegister.Client.ProcessResponse.IsAsync"/> is true when the api only accepted the command (202) and a notification follows.</returns>
        Task<ProcessResponse> ValidateContactAsync(string handle, ValidateContactCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Validate contact
        /// </summary>
        /// <remarks>
        /// Used to start preemptive validation of a contact or send a reminder for an active contact validation.
        /// </remarks>
        /// <param name="handle">The contact handle</param>
        /// <param name="command">What to send.</param>
        /// <exception cref="RealtimeRegister.Client.ApiException">The api answered with an error - the exception of its type, such as <see cref="RealtimeRegister.Client.ObjectExistsException"/> - or not at all (<see cref="RealtimeRegister.Client.ApiTransportException"/>).</exception>
        /// <seealso href="https://realtimeregister.com/docs/api/contacts/validateContact/">API reference</seealso>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The response: its status, its headers and the body.</returns>
        Task<ApiResponse<object>> ValidateContactWithHttpInfoAsync(string handle, ValidateContactCommand command, CancellationToken cancellationToken = default);

    }

    internal sealed class ContactsApi : IContactsApi
    {
        private readonly ApiClient _client;
        private readonly string? _customer;
        private readonly ICacheProvider _cache;

        internal ContactsApi(ApiClient client, string? customer, ICacheProvider cache)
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

        /// <summary>The request of AddContactRegistryProperties, which every variant of it sends.</summary>
        private RequestOptions AddContactRegistryPropertiesRequest(string handle, string registry, AddContactRegistryPropertiesCommand command)
        {
            if (handle == null) throw new ArgumentNullException(nameof(handle));
            if (registry == null) throw new ArgumentNullException(nameof(registry));
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            options.PathParameters.Add("handle", ClientUtils.ParameterToString(handle));
            options.PathParameters.Add("registry", ClientUtils.ParameterToString(registry));
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse AddContactRegistryProperties(string handle, string registry, AddContactRegistryPropertiesCommand command)
        {
            var response = AddContactRegistryPropertiesWithHttpInfo(handle, registry, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> AddContactRegistryPropertiesWithHttpInfo(string handle, string registry, AddContactRegistryPropertiesCommand command) =>
            Checked("AddContactRegistryProperties", _client.Send<object>("POST", "/customers/{customer}/contacts/{handle}/{registry}", AddContactRegistryPropertiesRequest(handle, registry, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> AddContactRegistryPropertiesAsync(string handle, string registry, AddContactRegistryPropertiesCommand command, CancellationToken cancellationToken = default)
        {
            var response = await AddContactRegistryPropertiesWithHttpInfoAsync(handle, registry, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> AddContactRegistryPropertiesWithHttpInfoAsync(string handle, string registry, AddContactRegistryPropertiesCommand command, CancellationToken cancellationToken = default) =>
            Checked("AddContactRegistryProperties", await _client.SendAsync<object>("POST", "/customers/{customer}/contacts/{handle}/{registry}", AddContactRegistryPropertiesRequest(handle, registry, command), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of CreateContact, which every variant of it sends.</summary>
        private RequestOptions CreateContactRequest(string handle, CreateContactCommand command)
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
        public ProcessResponse CreateContact(string handle, CreateContactCommand command)
        {
            var response = CreateContactWithHttpInfo(handle, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> CreateContactWithHttpInfo(string handle, CreateContactCommand command) =>
            Checked("CreateContact", _client.Send<object>("POST", "/customers/{customer}/contacts/{handle}", CreateContactRequest(handle, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> CreateContactAsync(string handle, CreateContactCommand command, CancellationToken cancellationToken = default)
        {
            var response = await CreateContactWithHttpInfoAsync(handle, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> CreateContactWithHttpInfoAsync(string handle, CreateContactCommand command, CancellationToken cancellationToken = default) =>
            Checked("CreateContact", await _client.SendAsync<object>("POST", "/customers/{customer}/contacts/{handle}", CreateContactRequest(handle, command), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of DeleteContact, which every variant of it sends.</summary>
        private RequestOptions DeleteContactRequest(string handle)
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
        public ProcessResponse DeleteContact(string handle)
        {
            var response = DeleteContactWithHttpInfo(handle);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> DeleteContactWithHttpInfo(string handle) =>
            Checked("DeleteContact", _client.Send<object>("DELETE", "/customers/{customer}/contacts/{handle}", DeleteContactRequest(handle)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> DeleteContactAsync(string handle, CancellationToken cancellationToken = default)
        {
            var response = await DeleteContactWithHttpInfoAsync(handle, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> DeleteContactWithHttpInfoAsync(string handle, CancellationToken cancellationToken = default) =>
            Checked("DeleteContact", await _client.SendAsync<object>("DELETE", "/customers/{customer}/contacts/{handle}", DeleteContactRequest(handle), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetContact, which every variant of it sends.</summary>
        private RequestOptions GetContactRequest(string handle, string? fields = null)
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
        public Contact GetContact(string handle)
        {
            var response = GetContactWithHttpInfo(handle);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<Contact> GetContactWithHttpInfo(string handle) =>
            Checked("GetContact", _client.Send<Contact>("GET", "/customers/{customer}/contacts/{handle}", GetContactRequest(handle)));

        /// <inheritdoc/>
        public async Task<Contact> GetContactAsync(string handle, CancellationToken cancellationToken = default)
        {
            var response = await GetContactWithHttpInfoAsync(handle, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<Contact>> GetContactWithHttpInfoAsync(string handle, CancellationToken cancellationToken = default) =>
            Checked("GetContact", await _client.SendAsync<Contact>("GET", "/customers/{customer}/contacts/{handle}", GetContactRequest(handle), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseContact GetContactSparse(string handle, IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields) =>
            GetContactSparseWithHttpInfo(handle, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseContact> GetContactSparseWithHttpInfo(string handle, IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields) =>
            Checked("GetContactSparse", _client.Send<SparseContact>("GET", "/customers/{customer}/contacts/{handle}", GetContactRequest(handle, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseContact> GetContactSparseAsync(string handle, IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetContactSparseWithHttpInfoAsync(handle, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseContact>> GetContactSparseWithHttpInfoAsync(string handle, IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetContactSparse", await _client.SendAsync<SparseContact>("GET", "/customers/{customer}/contacts/{handle}", GetContactRequest(handle, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of GetCountry, which every variant of it sends.</summary>
        private RequestOptions GetCountryRequest(string code, string? fields = null)
        {
            if (code == null) throw new ArgumentNullException(nameof(code));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("code", ClientUtils.ParameterToString(code));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public Country GetCountry(string code)
        {
            var response = GetCountryWithHttpInfo(code);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<Country> GetCountryWithHttpInfo(string code) =>
            Checked("GetCountry", _client.Send<Country>("GET", "/countries/{code}", GetCountryRequest(code)));

        /// <inheritdoc/>
        public async Task<Country> GetCountryAsync(string code, CancellationToken cancellationToken = default)
        {
            var response = await GetCountryWithHttpInfoAsync(code, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<Country>> GetCountryWithHttpInfoAsync(string code, CancellationToken cancellationToken = default) =>
            Checked("GetCountry", await _client.SendAsync<Country>("GET", "/countries/{code}", GetCountryRequest(code), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseCountry GetCountrySparse(string code, IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields) =>
            GetCountrySparseWithHttpInfo(code, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseCountry> GetCountrySparseWithHttpInfo(string code, IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields) =>
            Checked("GetCountrySparse", _client.Send<SparseCountry>("GET", "/countries/{code}", GetCountryRequest(code, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseCountry> GetCountrySparseAsync(string code, IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetCountrySparseWithHttpInfoAsync(code, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseCountry>> GetCountrySparseWithHttpInfoAsync(string code, IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetCountrySparse", await _client.SendAsync<SparseCountry>("GET", "/countries/{code}", GetCountryRequest(code, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public Country GetCountryCached(string code) =>
            Sync.Run(() => GetCountryCachedAsync(code, CancellationToken.None));

        /// <inheritdoc/>
        public async Task<Country> GetCountryCachedAsync(string code, CancellationToken cancellationToken = default)
        {
            // the base url first: one cache can serve clients of two environments with one customer handle
            var key = Caching.Key(_client.BaseUrl, _customer, "GetCountry", code);
            if (Caching.Read<Country>(await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false)) is { } cached)
            {
                return cached;
            }
            var result = await GetCountryAsync(code, cancellationToken).ConfigureAwait(false);
            // the answer as text, so a caller changing the model it was handed cannot change the cache
            await _cache.SetAsync(key, Json.Serialize(result), TimeSpan.FromSeconds(86400), cancellationToken).ConfigureAwait(false);
            return result;
        }

        /// <summary>The request of GetValidationCategory, which every variant of it sends.</summary>
        private RequestOptions GetValidationCategoryRequest(string category, string? fields = null)
        {
            if (category == null) throw new ArgumentNullException(nameof(category));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            options.PathParameters.Add("category", ClientUtils.ParameterToString(category));
            if (!string.IsNullOrEmpty(fields)) options.QueryParameters.Add("fields", fields);
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ValidationCategory GetValidationCategory(string category)
        {
            var response = GetValidationCategoryWithHttpInfo(category);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<ValidationCategory> GetValidationCategoryWithHttpInfo(string category) =>
            Checked("GetValidationCategory", _client.Send<ValidationCategory>("GET", "/validation/categories/{category}", GetValidationCategoryRequest(category)));

        /// <inheritdoc/>
        public async Task<ValidationCategory> GetValidationCategoryAsync(string category, CancellationToken cancellationToken = default)
        {
            var response = await GetValidationCategoryWithHttpInfoAsync(category, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<ValidationCategory>> GetValidationCategoryWithHttpInfoAsync(string category, CancellationToken cancellationToken = default) =>
            Checked("GetValidationCategory", await _client.SendAsync<ValidationCategory>("GET", "/validation/categories/{category}", GetValidationCategoryRequest(category), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseValidationCategory GetValidationCategorySparse(string category, IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields) =>
            GetValidationCategorySparseWithHttpInfo(category, fields).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseValidationCategory> GetValidationCategorySparseWithHttpInfo(string category, IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields) =>
            Checked("GetValidationCategorySparse", _client.Send<SparseValidationCategory>("GET", "/validation/categories/{category}", GetValidationCategoryRequest(category, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseValidationCategory> GetValidationCategorySparseAsync(string category, IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields, CancellationToken cancellationToken = default) =>
            (await GetValidationCategorySparseWithHttpInfoAsync(category, fields, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseValidationCategory>> GetValidationCategorySparseWithHttpInfoAsync(string category, IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields, CancellationToken cancellationToken = default) =>
            Checked("GetValidationCategorySparse", await _client.SendAsync<SparseValidationCategory>("GET", "/validation/categories/{category}", GetValidationCategoryRequest(category, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public ValidationCategory GetValidationCategoryCached(string category) =>
            Sync.Run(() => GetValidationCategoryCachedAsync(category, CancellationToken.None));

        /// <inheritdoc/>
        public async Task<ValidationCategory> GetValidationCategoryCachedAsync(string category, CancellationToken cancellationToken = default)
        {
            // the base url first: one cache can serve clients of two environments with one customer handle
            var key = Caching.Key(_client.BaseUrl, _customer, "GetValidationCategory", category);
            if (Caching.Read<ValidationCategory>(await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false)) is { } cached)
            {
                return cached;
            }
            var result = await GetValidationCategoryAsync(category, cancellationToken).ConfigureAwait(false);
            // the answer as text, so a caller changing the model it was handed cannot change the cache
            await _cache.SetAsync(key, Json.Serialize(result), TimeSpan.FromSeconds(86400), cancellationToken).ConfigureAwait(false);
            return result;
        }

        /// <summary>The request of ListContacts, which every variant of it sends.</summary>
        private RequestOptions ListContactsRequest(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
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
        public ContactsList ListContacts(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListContactsWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<ContactsList> ListContactsWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListContacts", _client.Send<ContactsList>("GET", "/customers/{customer}/contacts", ListContactsRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<ContactsList> ListContactsAsync(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListContactsWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<ContactsList>> ListContactsWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListContacts", await _client.SendAsync<ContactsList>("GET", "/customers/{customer}/contacts", ListContactsRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseContactsList ListContactsSparse(IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListContactsSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseContactsList> ListContactsSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListContactsSparse", _client.Send<SparseContactsList>("GET", "/customers/{customer}/contacts", ListContactsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseContactsList> ListContactsSparseAsync(IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListContactsSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseContactsList>> ListContactsSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListContactsSparse", await _client.SendAsync<SparseContactsList>("GET", "/customers/{customer}/contacts", ListContactsRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountContacts(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListContacts", ListContacts(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountContactsAsync(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListContacts", (await ListContactsAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<ContactsList> ListContactsPages(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListContacts(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<ContactsList> ListContactsPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListContactsAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<Contact> ListContactsAll(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListContactsPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<Contact> ListContactsAllAsync(IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListContactsPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListContacts: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListContactsExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order, string? q)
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
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/customers/{customer}/contacts", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseContact> ExportContacts(IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, string? q = default)
        {
            var request = ListContactsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseContact>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseContact> ExportContactsAsync(IEnumerable<Field<RealtimeRegister.Model.ContactFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListContactsExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseContact>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportContactsTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.ContactFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListContactsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportContactsToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.ContactFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ContactFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ContactFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListContactsExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>The request of ListCountries, which every variant of it sends.</summary>
        private RequestOptions ListCountriesRequest(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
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
        public CountriesList ListCountries(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListCountriesWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<CountriesList> ListCountriesWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListCountries", _client.Send<CountriesList>("GET", "/countries", ListCountriesRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<CountriesList> ListCountriesAsync(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListCountriesWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<CountriesList>> ListCountriesWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListCountries", await _client.SendAsync<CountriesList>("GET", "/countries", ListCountriesRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseCountriesList ListCountriesSparse(IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListCountriesSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseCountriesList> ListCountriesSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListCountriesSparse", _client.Send<SparseCountriesList>("GET", "/countries", ListCountriesRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseCountriesList> ListCountriesSparseAsync(IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListCountriesSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseCountriesList>> ListCountriesSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListCountriesSparse", await _client.SendAsync<SparseCountriesList>("GET", "/countries", ListCountriesRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountCountries(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListCountries", ListCountries(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountCountriesAsync(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListCountries", (await ListCountriesAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<CountriesList> ListCountriesPages(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListCountries(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<CountriesList> ListCountriesPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListCountriesAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<Country> ListCountriesAll(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListCountriesPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<Country> ListCountriesAllAsync(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListCountriesPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListCountries: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListCountriesExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order, string? q)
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
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/countries", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseCountry> ExportCountries(IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, string? q = default)
        {
            var request = ListCountriesExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseCountry>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseCountry> ExportCountriesAsync(IEnumerable<Field<RealtimeRegister.Model.CountryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListCountriesExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseCountry>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportCountriesTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.CountryFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListCountriesExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportCountriesToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.CountryFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListCountriesExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public CountriesList ListCountriesCached(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Sync.Run(() => ListCountriesCachedAsync(filter, order, offset, limit, q, total, CancellationToken.None));

        /// <inheritdoc/>
        public async Task<CountriesList> ListCountriesCachedAsync(IEnumerable<Filter<RealtimeRegister.Model.CountryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.CountryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            // the base url first: one cache can serve clients of two environments with one customer handle
            var key = Caching.Key(_client.BaseUrl, _customer, "ListCountries", filter, order, offset, limit, q, total);
            if (Caching.Read<CountriesList>(await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false)) is { } cached)
            {
                return cached;
            }
            var result = await ListCountriesAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            // the answer as text, so a caller changing the model it was handed cannot change the cache
            await _cache.SetAsync(key, Json.Serialize(result), TimeSpan.FromSeconds(86400), cancellationToken).ConfigureAwait(false);
            return result;
        }

        /// <summary>The request of ListValidationCategories, which every variant of it sends.</summary>
        private RequestOptions ListValidationCategoriesRequest(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order, int? offset, int? limit, string? q, bool? total, string? fields = null)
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
        public ValidationCategoriesList ListValidationCategories(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default)
        {
            var response = ListValidationCategoriesWithHttpInfo(filter, order, offset, limit, q, total);
            return response.Data;        }

        /// <inheritdoc/>
        public ApiResponse<ValidationCategoriesList> ListValidationCategoriesWithHttpInfo(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListValidationCategories", _client.Send<ValidationCategoriesList>("GET", "/validation/categories", ListValidationCategoriesRequest(filter, order, offset, limit, q, total)));

        /// <inheritdoc/>
        public async Task<ValidationCategoriesList> ListValidationCategoriesAsync(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            var response = await ListValidationCategoriesWithHttpInfoAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            return response.Data;        }

        /// <inheritdoc/>
        public async Task<ApiResponse<ValidationCategoriesList>> ListValidationCategoriesWithHttpInfoAsync(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListValidationCategories", await _client.SendAsync<ValidationCategoriesList>("GET", "/validation/categories", ListValidationCategoriesRequest(filter, order, offset, limit, q, total), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public SparseValidationCategoriesList ListValidationCategoriesSparse(IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            ListValidationCategoriesSparseWithHttpInfo(fields, filter, order, offset, limit, q, total).Data;

        /// <inheritdoc/>
        public ApiResponse<SparseValidationCategoriesList> ListValidationCategoriesSparseWithHttpInfo(IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Checked("ListValidationCategoriesSparse", _client.Send<SparseValidationCategoriesList>("GET", "/validation/categories", ListValidationCategoriesRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields))));

        /// <inheritdoc/>
        public async Task<SparseValidationCategoriesList> ListValidationCategoriesSparseAsync(IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            (await ListValidationCategoriesSparseWithHttpInfoAsync(fields, filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false)).Data;

        /// <inheritdoc/>
        public async Task<ApiResponse<SparseValidationCategoriesList>> ListValidationCategoriesSparseWithHttpInfoAsync(IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default) =>
            Checked("ListValidationCategoriesSparse", await _client.SendAsync<SparseValidationCategoriesList>("GET", "/validation/categories", ListValidationCategoriesRequest(filter, order, offset, limit, q, total, fields: Filter.RequiredFieldsText(fields)), cancellationToken).ConfigureAwait(false));

        /// <inheritdoc/>
        public long CountValidationCategories(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, string? q = default) =>
            Listing.Total("ListValidationCategories", ListValidationCategories(filter: filter, limit: 0, q: q).Pagination.Total);

        /// <inheritdoc/>
        public async Task<long> CountValidationCategoriesAsync(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, string? q = default, CancellationToken cancellationToken = default) =>
            Listing.Total("ListValidationCategories", (await ListValidationCategoriesAsync(filter: filter, limit: 0, q: q, cancellationToken: cancellationToken).ConfigureAwait(false)).Pagination.Total);

        /// <inheritdoc/>
        public IEnumerable<ValidationCategoriesList> ListValidationCategoriesPages(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = ListValidationCategories(filter: filter, order: order, offset: position, limit: limit, q: q, total: total);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<ValidationCategoriesList> ListValidationCategoriesPagesAsync(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var walk = new Listing.Walk(offset);
            while (walk.Next(out var position, out var total))
            {
                var page = await ListValidationCategoriesAsync(filter: filter, order: order, offset: position, limit: limit, q: q, total: total, cancellationToken: cancellationToken).ConfigureAwait(false);
                walk.Read(page.Pagination.Total, page.Pagination.Limit, page.Entities.Count);
                yield return page;
            }
        }

        /// <inheritdoc/>
        public IEnumerable<ValidationCategory> ListValidationCategoriesAll(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default) =>
            ListValidationCategoriesPages(filter, order, offset, limit, q).SelectMany(page => page.Entities);

        /// <inheritdoc/>
        public async IAsyncEnumerable<ValidationCategory> ListValidationCategoriesAllAsync(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await foreach (var page in ListValidationCategoriesPagesAsync(filter, order, offset, limit, q, cancellationToken).ConfigureAwait(false))
            {
                foreach (var entity in page.Entities) yield return entity;
            }
        }

        /// <summary>
        /// The export request of ListValidationCategories: the listing's, with export=true. Checked here,
        /// when the export is asked for; each read of it sends a request of its own.
        /// </summary>
        private Func<HttpRequestMessage> ListValidationCategoriesExportRequest(string? fields, IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order, string? q)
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
            return () => Export.Mark(_client.NewRequest(HttpMethod.Get, "/validation/categories", options));
        }

        /// <inheritdoc/>
        public IEnumerable<SparseValidationCategory> ExportValidationCategories(IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, string? q = default)
        {
            var request = ListValidationCategoriesExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.Rows<SparseValidationCategory>(_client.Http, request);
        }

        /// <inheritdoc/>
        public IAsyncEnumerable<SparseValidationCategory> ExportValidationCategoriesAsync(IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>> fields, IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            var request = ListValidationCategoriesExportRequest(Filter.RequiredFieldsText(fields), filter, order, q);
            return Export.RowsAsync<SparseValidationCategory>(_client.Http, request, cancellationToken);
        }

        /// <inheritdoc/>
        public long ExportValidationCategoriesTo(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, string? q = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListValidationCategoriesExportRequest(Filter.FieldsText(fields), filter, order, q);
            return Export.CopyTo(_client.Http, request, sink);
        }

        /// <inheritdoc/>
        public async Task<long> ExportValidationCategoriesToAsync(System.IO.Stream sink, IEnumerable<Field<RealtimeRegister.Model.ValidationCategoryFields>>? fields = default, IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, string? q = default, CancellationToken cancellationToken = default)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            var request = ListValidationCategoriesExportRequest(Filter.FieldsText(fields), filter, order, q);
            return await Export.CopyToAsync(_client.Http, request, sink, cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public ValidationCategoriesList ListValidationCategoriesCached(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default) =>
            Sync.Run(() => ListValidationCategoriesCachedAsync(filter, order, offset, limit, q, total, CancellationToken.None));

        /// <inheritdoc/>
        public async Task<ValidationCategoriesList> ListValidationCategoriesCachedAsync(IEnumerable<Filter<RealtimeRegister.Model.ValidationCategoryFilter>>? filter = default, IEnumerable<Order<RealtimeRegister.Model.ValidationCategoryFilter>>? order = default, int? offset = default, int? limit = default, string? q = default, bool? total = default, CancellationToken cancellationToken = default)
        {
            // the base url first: one cache can serve clients of two environments with one customer handle
            var key = Caching.Key(_client.BaseUrl, _customer, "ListValidationCategories", filter, order, offset, limit, q, total);
            if (Caching.Read<ValidationCategoriesList>(await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false)) is { } cached)
            {
                return cached;
            }
            var result = await ListValidationCategoriesAsync(filter, order, offset, limit, q, total, cancellationToken).ConfigureAwait(false);
            // the answer as text, so a caller changing the model it was handed cannot change the cache
            await _cache.SetAsync(key, Json.Serialize(result), TimeSpan.FromSeconds(86400), cancellationToken).ConfigureAwait(false);
            return result;
        }

        /// <summary>The request of SplitContact, which every variant of it sends.</summary>
        private RequestOptions SplitContactRequest(string handle, SplitContactCommand command)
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
        public ProcessResponse SplitContact(string handle, SplitContactCommand command)
        {
            var response = SplitContactWithHttpInfo(handle, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> SplitContactWithHttpInfo(string handle, SplitContactCommand command) =>
            Checked("SplitContact", _client.Send<object>("POST", "/customers/{customer}/contacts/{handle}/split", SplitContactRequest(handle, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> SplitContactAsync(string handle, SplitContactCommand command, CancellationToken cancellationToken = default)
        {
            var response = await SplitContactWithHttpInfoAsync(handle, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> SplitContactWithHttpInfoAsync(string handle, SplitContactCommand command, CancellationToken cancellationToken = default) =>
            Checked("SplitContact", await _client.SendAsync<object>("POST", "/customers/{customer}/contacts/{handle}/split", SplitContactRequest(handle, command), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of UpdateContact, which every variant of it sends.</summary>
        private RequestOptions UpdateContactRequest(string handle, UpdateContactCommand command)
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
        public ProcessResponse UpdateContact(string handle, UpdateContactCommand command)
        {
            var response = UpdateContactWithHttpInfo(handle, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> UpdateContactWithHttpInfo(string handle, UpdateContactCommand command) =>
            Checked("UpdateContact", _client.Send<object>("POST", "/customers/{customer}/contacts/{handle}/update", UpdateContactRequest(handle, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> UpdateContactAsync(string handle, UpdateContactCommand command, CancellationToken cancellationToken = default)
        {
            var response = await UpdateContactWithHttpInfoAsync(handle, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> UpdateContactWithHttpInfoAsync(string handle, UpdateContactCommand command, CancellationToken cancellationToken = default) =>
            Checked("UpdateContact", await _client.SendAsync<object>("POST", "/customers/{customer}/contacts/{handle}/update", UpdateContactRequest(handle, command), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of UpdateContactRegistryProperties, which every variant of it sends.</summary>
        private RequestOptions UpdateContactRegistryPropertiesRequest(string handle, string registry, UpdateContactRegistryPropertiesCommand command)
        {
            if (handle == null) throw new ArgumentNullException(nameof(handle));
            if (registry == null) throw new ArgumentNullException(nameof(registry));
            if (command == null) throw new ArgumentNullException(nameof(command));
            var options = new RequestOptions();
            options.HeaderParameters.Add("Accept", "application/json");
            // the customer is the client's, not an argument
            options.PathParameters.Add("customer", ClientUtils.ParameterToString(RequireCustomer()));
            options.PathParameters.Add("handle", ClientUtils.ParameterToString(handle));
            options.PathParameters.Add("registry", ClientUtils.ParameterToString(registry));
            options.Data = command;
            PlaceholderGuard.Refuse(options);
            return options;
        }

        /// <inheritdoc/>
        public ProcessResponse UpdateContactRegistryProperties(string handle, string registry, UpdateContactRegistryPropertiesCommand command)
        {
            var response = UpdateContactRegistryPropertiesWithHttpInfo(handle, registry, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> UpdateContactRegistryPropertiesWithHttpInfo(string handle, string registry, UpdateContactRegistryPropertiesCommand command) =>
            Checked("UpdateContactRegistryProperties", _client.Send<object>("POST", "/customers/{customer}/contacts/{handle}/{registry}/update", UpdateContactRegistryPropertiesRequest(handle, registry, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> UpdateContactRegistryPropertiesAsync(string handle, string registry, UpdateContactRegistryPropertiesCommand command, CancellationToken cancellationToken = default)
        {
            var response = await UpdateContactRegistryPropertiesWithHttpInfoAsync(handle, registry, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> UpdateContactRegistryPropertiesWithHttpInfoAsync(string handle, string registry, UpdateContactRegistryPropertiesCommand command, CancellationToken cancellationToken = default) =>
            Checked("UpdateContactRegistryProperties", await _client.SendAsync<object>("POST", "/customers/{customer}/contacts/{handle}/{registry}/update", UpdateContactRegistryPropertiesRequest(handle, registry, command), cancellationToken).ConfigureAwait(false));

        /// <summary>The request of ValidateContact, which every variant of it sends.</summary>
        private RequestOptions ValidateContactRequest(string handle, ValidateContactCommand command)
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
        public ProcessResponse ValidateContact(string handle, ValidateContactCommand command)
        {
            var response = ValidateContactWithHttpInfo(handle, command);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public ApiResponse<object> ValidateContactWithHttpInfo(string handle, ValidateContactCommand command) =>
            Checked("ValidateContact", _client.Send<object>("POST", "/customers/{customer}/contacts/{handle}/validate", ValidateContactRequest(handle, command)));

        /// <inheritdoc/>
        public async Task<ProcessResponse> ValidateContactAsync(string handle, ValidateContactCommand command, CancellationToken cancellationToken = default)
        {
            var response = await ValidateContactWithHttpInfoAsync(handle, command, cancellationToken).ConfigureAwait(false);
            return ProcessResponse.Of(response);        }

        /// <inheritdoc/>
        public async Task<ApiResponse<object>> ValidateContactWithHttpInfoAsync(string handle, ValidateContactCommand command, CancellationToken cancellationToken = default) =>
            Checked("ValidateContact", await _client.SendAsync<object>("POST", "/customers/{customer}/contacts/{handle}/validate", ValidateContactRequest(handle, command), cancellationToken).ConfigureAwait(false));
    }
}
