# Oden.Api.OQLApi

All URIs are relative to *https://api.oden.app*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**DeleteOqlMacro**](OQLApi.md#deleteoqlmacro) | **POST** /v2/oql_macro/delete | Delete an OQL macro |
| [**RestoreOqlMacroRevision**](OQLApi.md#restoreoqlmacrorevision) | **POST** /v2/oql_macro_revision/restore | Restore an OQL macro to an earlier revision |
| [**RunOqlQuery**](OQLApi.md#runoqlquery) | **POST** /v2/oql/query | Run an OQL query |
| [**SearchOqlMacroRevisions**](OQLApi.md#searchoqlmacrorevisions) | **POST** /v2/oql_macro_revision/search | List an OQL macro&#39;s revisions |
| [**SearchOqlMacros**](OQLApi.md#searchoqlmacros) | **POST** /v2/oql_macro/search | Search OQL macros |
| [**SetOqlMacro**](OQLApi.md#setoqlmacro) | **POST** /v2/oql_macro/set | Create or update an OQL macro |

<a id="deleteoqlmacro"></a>
# **DeleteOqlMacro**
> OQLMacro DeleteOqlMacro (SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)

Delete an OQL macro

Deletes a macro by `id` (required) and returns it as it was before deletion. A macro that is still in use, for example by a page, an app, a scheduled query or an OQL-generated metric, is not deleted: the call returns a 412 that says what uses it. Remove those uses first. The revision history is kept, and `search_oql_macro_revisions` still lists it. Deleting an already deleted macro, or another organization's macro, is a 404.  Requires an organization admin token; global macros can be deleted only by Oden admins. 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using Oden.Api;
using Oden.Client;
using Oden.Model;

namespace Example
{
    public class DeleteOqlMacroExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.oden.app";
            // Configure API key authorization: APIKeyAuth
            config.AddApiKey("Authorization", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("Authorization", "Bearer");

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new OQLApi(httpClient, config, httpClientHandler);
            var searchUnmappedTagsRequestDevicesInner = new SearchUnmappedTagsRequestDevicesInner(); // SearchUnmappedTagsRequestDevicesInner | 

            try
            {
                // Delete an OQL macro
                OQLMacro result = apiInstance.DeleteOqlMacro(searchUnmappedTagsRequestDevicesInner);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OQLApi.DeleteOqlMacro: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteOqlMacroWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete an OQL macro
    ApiResponse<OQLMacro> response = apiInstance.DeleteOqlMacroWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OQLApi.DeleteOqlMacroWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchUnmappedTagsRequestDevicesInner** | [**SearchUnmappedTagsRequestDevicesInner**](SearchUnmappedTagsRequestDevicesInner.md) |  |  |

### Return type

[**OQLMacro**](OQLMacro.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The macro as it was before deletion. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **404** | Entity not found |  -  |
| **412** | The request is valid, but cannot be carried out in the current state: the data it needs is not available yet, or the entity is still in use.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="restoreoqlmacrorevision"></a>
# **RestoreOqlMacroRevision**
> OQLMacro RestoreOqlMacroRevision (RestoreOqlMacroRevisionRequest restoreOqlMacroRevisionRequest)

Restore an OQL macro to an earlier revision

Writes the `name`, `expansion`, `description`, `variables`, `returns` and `update_frequency` of revision `revision` of macro `id` as a new revision, and returns the macro after the restore. Earlier revisions are untouched, so a restore can itself be undone. `forge_enabled` keeps its current value. Both `id` and `revision` are required.  A deleted macro cannot be restored (400); create a new one with `set_oql_macro` from the revision's content instead. If the restored `name` is now used by another macro of your organization, the restore is a 409.  Requires an organization admin token; global macros can be restored only by Oden admins. Another organization's macro, or a revision that does not exist, is a 404. 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using Oden.Api;
using Oden.Client;
using Oden.Model;

namespace Example
{
    public class RestoreOqlMacroRevisionExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.oden.app";
            // Configure API key authorization: APIKeyAuth
            config.AddApiKey("Authorization", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("Authorization", "Bearer");

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new OQLApi(httpClient, config, httpClientHandler);
            var restoreOqlMacroRevisionRequest = new RestoreOqlMacroRevisionRequest(); // RestoreOqlMacroRevisionRequest | 

            try
            {
                // Restore an OQL macro to an earlier revision
                OQLMacro result = apiInstance.RestoreOqlMacroRevision(restoreOqlMacroRevisionRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OQLApi.RestoreOqlMacroRevision: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the RestoreOqlMacroRevisionWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Restore an OQL macro to an earlier revision
    ApiResponse<OQLMacro> response = apiInstance.RestoreOqlMacroRevisionWithHttpInfo(restoreOqlMacroRevisionRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OQLApi.RestoreOqlMacroRevisionWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **restoreOqlMacroRevisionRequest** | [**RestoreOqlMacroRevisionRequest**](RestoreOqlMacroRevisionRequest.md) |  |  |

### Return type

[**OQLMacro**](OQLMacro.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The macro after the restore. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="runoqlquery"></a>
# **RunOqlQuery**
> void RunOqlQuery (OQLQuery oQLQuery, string format = null)

Run an OQL query

Run an OQL (Oden Query Language) query.  For reference on writing OQL queries, see:  [https://platform.oden.app/knowledge/how-do-i-write-queries-in-oden-query-language-oql](https://platform.oden.app/knowledge/how-do-i-write-queries-in-oden-query-language-oql) 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using Oden.Api;
using Oden.Client;
using Oden.Model;

namespace Example
{
    public class RunOqlQueryExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.oden.app";
            // Configure API key authorization: APIKeyAuth
            config.AddApiKey("Authorization", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("Authorization", "Bearer");

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new OQLApi(httpClient, config, httpClientHandler);
            var oQLQuery = new OQLQuery(); // OQLQuery | 
            var format = "json";  // string | Format of the response. Can be `json`, `jsonextended` or `csv`. If unspecified, defaults to `jsonextended`.  (optional)  (default to json)

            try
            {
                // Run an OQL query
                apiInstance.RunOqlQuery(oQLQuery, format);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OQLApi.RunOqlQuery: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the RunOqlQueryWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Run an OQL query
    apiInstance.RunOqlQueryWithHttpInfo(oQLQuery, format);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OQLApi.RunOqlQueryWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **oQLQuery** | [**OQLQuery**](OQLQuery.md) |  |  |
| **format** | **string** | Format of the response. Can be &#x60;json&#x60;, &#x60;jsonextended&#x60; or &#x60;csv&#x60;. If unspecified, defaults to &#x60;jsonextended&#x60;.  | [optional] [default to json] |

### Return type

void (empty response body)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **412** | The request is valid, but cannot be carried out in the current state: the data it needs is not available yet, or the entity is still in use.  |  -  |
| **429** | Too many requests |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchoqlmacrorevisions"></a>
# **SearchOqlMacroRevisions**
> List&lt;OQLMacroRevision&gt; SearchOqlMacroRevisions (SearchOqlMacroRevisionsRequest searchOqlMacroRevisionsRequest)

List an OQL macro's revisions

Returns the revision history of one macro (`id` required), newest first, including deleted macros. Each revision carries the full macro content at that point, when it was in effect (`valid_from`/`valid_to`; `valid_to` is absent on the current revision) and who wrote it. The final revision of a deleted macro has `deleted: true`. `limit` caps how many are returned (default 20, maximum 200).  Use a `revision` number with `restore_oql_macro_revision` to roll back.  Any user of the organization may list revisions of its own and global macros; another organization's macro is a 404. 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using Oden.Api;
using Oden.Client;
using Oden.Model;

namespace Example
{
    public class SearchOqlMacroRevisionsExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.oden.app";
            // Configure API key authorization: APIKeyAuth
            config.AddApiKey("Authorization", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("Authorization", "Bearer");

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new OQLApi(httpClient, config, httpClientHandler);
            var searchOqlMacroRevisionsRequest = new SearchOqlMacroRevisionsRequest(); // SearchOqlMacroRevisionsRequest | 

            try
            {
                // List an OQL macro's revisions
                List<OQLMacroRevision> result = apiInstance.SearchOqlMacroRevisions(searchOqlMacroRevisionsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OQLApi.SearchOqlMacroRevisions: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchOqlMacroRevisionsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List an OQL macro's revisions
    ApiResponse<List<OQLMacroRevision>> response = apiInstance.SearchOqlMacroRevisionsWithHttpInfo(searchOqlMacroRevisionsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OQLApi.SearchOqlMacroRevisionsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchOqlMacroRevisionsRequest** | [**SearchOqlMacroRevisionsRequest**](SearchOqlMacroRevisionsRequest.md) |  |  |

### Return type

[**List&lt;OQLMacroRevision&gt;**](OQLMacroRevision.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The macro&#39;s revisions, newest first. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchoqlmacros"></a>
# **SearchOqlMacros**
> List&lt;OQLMacro&gt; SearchOqlMacros (SearchOqlMacrosRequest searchOqlMacrosRequest)

Search OQL macros

Lists the OQL macros your organization can use: its own macros plus Oden's global macros (`global: true`). Filter by exact `id`, exact `name`, or a case-insensitive `name_contains` substring; omit all filters to list every macro. Filters combine with AND. No match returns an empty list.  A macro's `id` is the `datasetId` Page Builder components reference, and the `macro_id` of turbine scheduled queries. Macros with a `returns` schema (`is_dataset: true`) are usable as Page Builder datasets.  Any user of the organization may search. 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using Oden.Api;
using Oden.Client;
using Oden.Model;

namespace Example
{
    public class SearchOqlMacrosExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.oden.app";
            // Configure API key authorization: APIKeyAuth
            config.AddApiKey("Authorization", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("Authorization", "Bearer");

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new OQLApi(httpClient, config, httpClientHandler);
            var searchOqlMacrosRequest = new SearchOqlMacrosRequest(); // SearchOqlMacrosRequest | 

            try
            {
                // Search OQL macros
                List<OQLMacro> result = apiInstance.SearchOqlMacros(searchOqlMacrosRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OQLApi.SearchOqlMacros: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchOqlMacrosWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search OQL macros
    ApiResponse<List<OQLMacro>> response = apiInstance.SearchOqlMacrosWithHttpInfo(searchOqlMacrosRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OQLApi.SearchOqlMacrosWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchOqlMacrosRequest** | [**SearchOqlMacrosRequest**](SearchOqlMacrosRequest.md) |  |  |

### Return type

[**List&lt;OQLMacro&gt;**](OQLMacro.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching macros. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setoqlmacro"></a>
# **SetOqlMacro**
> OQLMacro SetOqlMacro (SetOqlMacroRequest setOqlMacroRequest)

Create or update an OQL macro

**Create** (no `id`): `name` and `expansion` are required. The macro is created in your organization. A name already used by another active macro of your organization is a 409; update that macro by `id` instead. Create is not idempotent: repeating it after a success returns 409.  **Update** (with `id`): fields you omit keep their current value; send `description: \"\"` to clear the description, and `null` for `variables`, `returns` or `update_frequency` to clear them. Every update writes a new revision (see `search_oql_macro_revisions`). Another organization's macro is reported as not found. Updating a deleted macro is a 404.  `name` is the macro's call signature, e.g. `line_oee($line_id, $start, $end)`, and `expansion` is the OQL body, with `$variable` placeholders for the parameters. The body is not executed or validated here; run it with `run_oql_query` first. When a dashboard, page or scheduled query uses the macro, it runs with the permissions of the user viewing or running it.  Requires an organization admin token. Global macros (`global: true`) can be created, updated or deleted only by Oden admins, and only Oden admins can set `forge_enabled`. 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using Oden.Api;
using Oden.Client;
using Oden.Model;

namespace Example
{
    public class SetOqlMacroExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.oden.app";
            // Configure API key authorization: APIKeyAuth
            config.AddApiKey("Authorization", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("Authorization", "Bearer");

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new OQLApi(httpClient, config, httpClientHandler);
            var setOqlMacroRequest = new SetOqlMacroRequest(); // SetOqlMacroRequest | 

            try
            {
                // Create or update an OQL macro
                OQLMacro result = apiInstance.SetOqlMacro(setOqlMacroRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OQLApi.SetOqlMacro: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetOqlMacroWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create or update an OQL macro
    ApiResponse<OQLMacro> response = apiInstance.SetOqlMacroWithHttpInfo(setOqlMacroRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OQLApi.SetOqlMacroWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setOqlMacroRequest** | [**SetOqlMacroRequest**](SetOqlMacroRequest.md) |  |  |

### Return type

[**OQLMacro**](OQLMacro.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The macro after set. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

