# Oden.Api.ScrapYieldDataApi

All URIs are relative to *https://api.oden.app*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**DeleteScrapYield**](ScrapYieldDataApi.md#deletescrapyield) | **POST** /v2/scrap_yield/delete | Delete a scrap/yield record |
| [**DeleteScrapYieldSchema**](ScrapYieldDataApi.md#deletescrapyieldschema) | **POST** /v2/scrap_yield_schema/delete | Delete a factory&#39;s scrap/yield schema |
| [**SearchScrapCodes**](ScrapYieldDataApi.md#searchscrapcodes) | **POST** /v2/scrap_code/search | Search a factory&#39;s scrap codes |
| [**SearchScrapYield**](ScrapYieldDataApi.md#searchscrapyield) | **POST** /v2/scrap_yield/search | Search scrap/yield records |
| [**SearchScrapYieldSchemas**](ScrapYieldDataApi.md#searchscrapyieldschemas) | **POST** /v2/scrap_yield_schema/search | Get a factory&#39;s scrap/yield schema |
| [**SetScrapCodes**](ScrapYieldDataApi.md#setscrapcodes) | **POST** /v2/scrap_codes/set | Create scrap codes for a factory |
| [**SetScrapYield**](ScrapYieldDataApi.md#setscrapyield) | **POST** /v2/scrap_yield/set | Create or update a scrap/yield record |
| [**SetScrapYieldSchema**](ScrapYieldDataApi.md#setscrapyieldschema) | **POST** /v2/scrap_yield_schema/set | Create or update a factory&#39;s scrap/yield schema |

<a id="deletescrapyield"></a>
# **DeleteScrapYield**
> void DeleteScrapYield (SearchScrapYieldRequest searchScrapYieldRequest)

Delete a scrap/yield record

Deletes Scrap Yield record by ID and line 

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
    public class DeleteScrapYieldExample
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
            var apiInstance = new ScrapYieldDataApi(httpClient, config, httpClientHandler);
            var searchScrapYieldRequest = new SearchScrapYieldRequest(); // SearchScrapYieldRequest | 

            try
            {
                // Delete a scrap/yield record
                apiInstance.DeleteScrapYield(searchScrapYieldRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ScrapYieldDataApi.DeleteScrapYield: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteScrapYieldWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a scrap/yield record
    apiInstance.DeleteScrapYieldWithHttpInfo(searchScrapYieldRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ScrapYieldDataApi.DeleteScrapYieldWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchScrapYieldRequest** | [**SearchScrapYieldRequest**](SearchScrapYieldRequest.md) |  |  |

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
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **404** | Entity not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deletescrapyieldschema"></a>
# **DeleteScrapYieldSchema**
> ScrapYieldSchema DeleteScrapYieldSchema (ScrapYieldSchema scrapYieldSchema)

Delete a factory's scrap/yield schema

Deletes the factory's scrap/yield schema, identified by `factory` or by schema `id`. Scrap/yield records already sent are kept, but the factory has no schema to read new ones until another is set. Returns the deleted schema; deleting a factory with no schema is a 404.  Requires an organization admin token and write access to the factory. 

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
    public class DeleteScrapYieldSchemaExample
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
            var apiInstance = new ScrapYieldDataApi(httpClient, config, httpClientHandler);
            var scrapYieldSchema = new ScrapYieldSchema(); // ScrapYieldSchema | 

            try
            {
                // Delete a factory's scrap/yield schema
                ScrapYieldSchema result = apiInstance.DeleteScrapYieldSchema(scrapYieldSchema);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ScrapYieldDataApi.DeleteScrapYieldSchema: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteScrapYieldSchemaWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a factory's scrap/yield schema
    ApiResponse<ScrapYieldSchema> response = apiInstance.DeleteScrapYieldSchemaWithHttpInfo(scrapYieldSchema);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ScrapYieldDataApi.DeleteScrapYieldSchemaWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **scrapYieldSchema** | [**ScrapYieldSchema**](ScrapYieldSchema.md) |  |  |

### Return type

[**ScrapYieldSchema**](ScrapYieldSchema.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The deleted schema. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchscrapcodes"></a>
# **SearchScrapCodes**
> List&lt;ScrapCode&gt; SearchScrapCodes (SearchScrapCodesRequest searchScrapCodesRequest)

Search a factory's scrap codes

Lists the scrap codes (scrap reasons) defined for a factory, sorted by `code`. `factory` is required; optionally filter by exact `code` or `display_name`. Returns an empty list when nothing matches.  Requires read access to the factory. 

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
    public class SearchScrapCodesExample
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
            var apiInstance = new ScrapYieldDataApi(httpClient, config, httpClientHandler);
            var searchScrapCodesRequest = new SearchScrapCodesRequest(); // SearchScrapCodesRequest | 

            try
            {
                // Search a factory's scrap codes
                List<ScrapCode> result = apiInstance.SearchScrapCodes(searchScrapCodesRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ScrapYieldDataApi.SearchScrapCodes: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchScrapCodesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search a factory's scrap codes
    ApiResponse<List<ScrapCode>> response = apiInstance.SearchScrapCodesWithHttpInfo(searchScrapCodesRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ScrapYieldDataApi.SearchScrapCodesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchScrapCodesRequest** | [**SearchScrapCodesRequest**](SearchScrapCodesRequest.md) |  |  |

### Return type

[**List&lt;ScrapCode&gt;**](ScrapCode.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching scrap codes. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchscrapyield"></a>
# **SearchScrapYield**
> void SearchScrapYield (SearchScrapYieldRequest searchScrapYieldRequest)

Search scrap/yield records

Searches for scrap/yield records for a given Interval 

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
    public class SearchScrapYieldExample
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
            var apiInstance = new ScrapYieldDataApi(httpClient, config, httpClientHandler);
            var searchScrapYieldRequest = new SearchScrapYieldRequest(); // SearchScrapYieldRequest | 

            try
            {
                // Search scrap/yield records
                apiInstance.SearchScrapYield(searchScrapYieldRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ScrapYieldDataApi.SearchScrapYield: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchScrapYieldWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search scrap/yield records
    apiInstance.SearchScrapYieldWithHttpInfo(searchScrapYieldRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ScrapYieldDataApi.SearchScrapYieldWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchScrapYieldRequest** | [**SearchScrapYieldRequest**](SearchScrapYieldRequest.md) |  |  |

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
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **404** | Entity not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchscrapyieldschemas"></a>
# **SearchScrapYieldSchemas**
> List&lt;ScrapYieldSchema&gt; SearchScrapYieldSchemas (ScrapYieldSchema scrapYieldSchema)

Get a factory's scrap/yield schema

Returns the scrap/yield schema that tells Oden how to read the `raw_data` of scrap/yield records sent to `set_scrap_yield`. A factory has at most one active schema.  Identify it by `factory` (by `id` or `name`) or by the schema `id`. Searching by factory returns an empty list when the factory has no schema; an unknown schema `id` is a 404.  Requires read access to the factory. 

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
    public class SearchScrapYieldSchemasExample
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
            var apiInstance = new ScrapYieldDataApi(httpClient, config, httpClientHandler);
            var scrapYieldSchema = new ScrapYieldSchema(); // ScrapYieldSchema | 

            try
            {
                // Get a factory's scrap/yield schema
                List<ScrapYieldSchema> result = apiInstance.SearchScrapYieldSchemas(scrapYieldSchema);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ScrapYieldDataApi.SearchScrapYieldSchemas: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchScrapYieldSchemasWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a factory's scrap/yield schema
    ApiResponse<List<ScrapYieldSchema>> response = apiInstance.SearchScrapYieldSchemasWithHttpInfo(scrapYieldSchema);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ScrapYieldDataApi.SearchScrapYieldSchemasWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **scrapYieldSchema** | [**ScrapYieldSchema**](ScrapYieldSchema.md) |  |  |

### Return type

[**List&lt;ScrapYieldSchema&gt;**](ScrapYieldSchema.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The factory&#39;s schema, or an empty list if it has none. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setscrapcodes"></a>
# **SetScrapCodes**
> List&lt;ScrapCode&gt; SetScrapCodes (SetScrapCodesRequest setScrapCodesRequest)

Create scrap codes for a factory

Ensures each listed scrap code exists in the factory, creating the missing ones. Idempotent: a code that already exists is returned as it is, and its `display_name` is NOT changed (renaming existing codes is not supported). Codes not in the list are left alone.  `factory` and at least one entry in `scrap_codes` are required; each entry needs a non-empty `code`, unique within the request (at most 500 per call). The scrap code values in scrap/yield `raw_data` (see `scrap_code_json_path` on the factory's scrap/yield schema) refer to `code`.  Requires an organization admin token and write access to the factory. 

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
    public class SetScrapCodesExample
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
            var apiInstance = new ScrapYieldDataApi(httpClient, config, httpClientHandler);
            var setScrapCodesRequest = new SetScrapCodesRequest(); // SetScrapCodesRequest | 

            try
            {
                // Create scrap codes for a factory
                List<ScrapCode> result = apiInstance.SetScrapCodes(setScrapCodesRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ScrapYieldDataApi.SetScrapCodes: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetScrapCodesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create scrap codes for a factory
    ApiResponse<List<ScrapCode>> response = apiInstance.SetScrapCodesWithHttpInfo(setScrapCodesRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ScrapYieldDataApi.SetScrapCodesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setScrapCodesRequest** | [**SetScrapCodesRequest**](SetScrapCodesRequest.md) |  |  |

### Return type

[**List&lt;ScrapCode&gt;**](ScrapCode.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Every requested code as stored, in request order. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setscrapyield"></a>
# **SetScrapYield**
> void SetScrapYield (SetScrapYieldRequest setScrapYieldRequest, string pattern = null)

Create or update a scrap/yield record

Uploads scrap or yield raw data.  Notes:  - If `id` is provided the existing Scrap/Yield record will be updated.  - If `id` is omitted a new Scrap/Yield record will be created.  - The scrap yield for an interval is an aggregate of all scrap yield raw data records associated with that interval     - Therefore, multiple scrap yield records can exist for a single interval, each contributing to the \"aggregate\" (i.e. sum total) scrap/yield of that interval  - Changing an aggregate can be done by either adding another record with an offset, or updating an existing record.     - Example: If you have 3 scrap records in an interval: 50 50 50 = 150 and want to make the aggregate 100 for a given interval, either update one of the existing scrap records from 50 -> 0, or add a new one with value -50  - Duplicate keys should be avoided, see Schema docs above for details. 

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
    public class SetScrapYieldExample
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
            var apiInstance = new ScrapYieldDataApi(httpClient, config, httpClientHandler);
            var setScrapYieldRequest = new SetScrapYieldRequest(); // SetScrapYieldRequest | 
            var pattern = "exact";  // string | Optional pattern type to use for matching: - `exact` for exact match - `contains` for the string to be contained in the query - `regex` to match based on a regular expression  (optional)  (default to exact)

            try
            {
                // Create or update a scrap/yield record
                apiInstance.SetScrapYield(setScrapYieldRequest, pattern);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ScrapYieldDataApi.SetScrapYield: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetScrapYieldWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create or update a scrap/yield record
    apiInstance.SetScrapYieldWithHttpInfo(setScrapYieldRequest, pattern);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ScrapYieldDataApi.SetScrapYieldWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setScrapYieldRequest** | [**SetScrapYieldRequest**](SetScrapYieldRequest.md) |  |  |
| **pattern** | **string** | Optional pattern type to use for matching: - &#x60;exact&#x60; for exact match - &#x60;contains&#x60; for the string to be contained in the query - &#x60;regex&#x60; to match based on a regular expression  | [optional] [default to exact] |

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
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **404** | Entity not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setscrapyieldschema"></a>
# **SetScrapYieldSchema**
> ScrapYieldSchema SetScrapYieldSchema (ScrapYieldSchema scrapYieldSchema)

Create or update a factory's scrap/yield schema

Configures how scrap/yield `raw_data` is read for a factory. A factory has at most one schema, so this is an upsert keyed on the factory.  - `scrap_json_path` / `yield_json_path`: the top-level key in   `raw_data` holding the scrap / yield amount, e.g. `scrap` for   `{\"scrap\": 12.5, \"yield\": 300}`. This is a plain key name, not a   JSONPath expression (no `$.`), and nested keys are not supported. - `scrap_code_json_path`: optional top-level key holding the scrap code   (reason); send an empty string to clear it. - `scrap_conversion_factor` / `yield_conversion_factor`: multipliers   (greater than 0) applied to the raw amounts. - `scrap_unit` / `yield_unit`: the unit of the converted amounts, by   `id`. Unit ids are not validated against the unit catalog.  **Create** (the factory has no schema yet): `factory` and every field above except `scrap_code_json_path` are required.  **Update** (the factory already has a schema, or `id` is given): fields you omit keep their current value. A schema cannot be moved to another factory. Sending the current values again is a no-op.  Requires an organization admin token and write access to the factory. 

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
    public class SetScrapYieldSchemaExample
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
            var apiInstance = new ScrapYieldDataApi(httpClient, config, httpClientHandler);
            var scrapYieldSchema = new ScrapYieldSchema(); // ScrapYieldSchema | 

            try
            {
                // Create or update a factory's scrap/yield schema
                ScrapYieldSchema result = apiInstance.SetScrapYieldSchema(scrapYieldSchema);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ScrapYieldDataApi.SetScrapYieldSchema: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetScrapYieldSchemaWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create or update a factory's scrap/yield schema
    ApiResponse<ScrapYieldSchema> response = apiInstance.SetScrapYieldSchemaWithHttpInfo(scrapYieldSchema);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ScrapYieldDataApi.SetScrapYieldSchemaWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **scrapYieldSchema** | [**ScrapYieldSchema**](ScrapYieldSchema.md) |  |  |

### Return type

[**ScrapYieldSchema**](ScrapYieldSchema.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The schema after set. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

