# Oden.Api.StatesApi

All URIs are relative to *https://api.oden.app*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**DeleteStateCategory**](StatesApi.md#deletestatecategory) | **POST** /v2/state_category/delete | Delete a state category |
| [**DeleteStateReasons**](StatesApi.md#deletestatereasons) | **POST** /v2/state_reason/delete | Remove a state reason from one or more lines |
| [**SearchStateCategories**](StatesApi.md#searchstatecategories) | **POST** /v2/state_category/search | Search state categories |
| [**SearchStateReasons**](StatesApi.md#searchstatereasons) | **POST** /v2/state_reason/search | Search state reasons on one or more lines |
| [**SetStateCategory**](StatesApi.md#setstatecategory) | **POST** /v2/state_category/set | Create or update a state category |
| [**SetStateReasons**](StatesApi.md#setstatereasons) | **POST** /v2/state_reason/set | Create a state reason on one or more lines |
| [**UpdateStateReasons**](StatesApi.md#updatestatereasons) | **POST** /v2/state_reason/update | Rename, activate or deactivate a state reason on one or more lines |

<a id="deletestatecategory"></a>
# **DeleteStateCategory**
> StateCategoryDetail DeleteStateCategory (StateCategory stateCategory)

Delete a state category

Permanently deletes one of your organization's own state categories, named by `id` or by `name`. Oden's built-in categories cannot be deleted (400), and a category of another organization is reported as not found.  Only a category that nothing refers to can be deleted. A category that has ever had state reasons (including ones since removed with `delete_state_reasons`), labeled states, or state duration thresholds is kept, and the call returns 409; deactivate it instead with `set_state_category` and `active: false`, which hides it from operators without losing history. Reasons are never deleted as a side effect.  Deleting is not repeatable: once the category is gone, a second call returns 404. Returns the deleted category.  Requires an organization admin token. 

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
    public class DeleteStateCategoryExample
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
            var apiInstance = new StatesApi(httpClient, config, httpClientHandler);
            var stateCategory = new StateCategory(); // StateCategory | 

            try
            {
                // Delete a state category
                StateCategoryDetail result = apiInstance.DeleteStateCategory(stateCategory);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling StatesApi.DeleteStateCategory: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteStateCategoryWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a state category
    ApiResponse<StateCategoryDetail> response = apiInstance.DeleteStateCategoryWithHttpInfo(stateCategory);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling StatesApi.DeleteStateCategoryWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **stateCategory** | [**StateCategory**](StateCategory.md) |  |  |

### Return type

[**StateCategoryDetail**](StateCategoryDetail.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The deleted state category. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deletestatereasons"></a>
# **DeleteStateReasons**
> List&lt;StateReasonDetail&gt; DeleteStateReasons (DeleteStateReasonsRequest deleteStateReasonsRequest)

Remove a state reason from one or more lines

Removes the reason `name` under `category` from every line in `lines`. States already labeled with it keep their label; the reason is just no longer defined on the line. To hide a reason while keeping it, use `update_state_reasons` with `active: false` instead.  Lines that do not have the reason are skipped, so calling this again is a no-op. Returns the reasons that were removed, in request order (empty when there was nothing to remove).  `category` may be given by `id` or `name`, and may be one of Oden's built-in categories; only reasons on your own lines are removed.  Requires an organization admin token and write access to every line. 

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
    public class DeleteStateReasonsExample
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
            var apiInstance = new StatesApi(httpClient, config, httpClientHandler);
            var deleteStateReasonsRequest = new DeleteStateReasonsRequest(); // DeleteStateReasonsRequest | 

            try
            {
                // Remove a state reason from one or more lines
                List<StateReasonDetail> result = apiInstance.DeleteStateReasons(deleteStateReasonsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling StatesApi.DeleteStateReasons: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteStateReasonsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Remove a state reason from one or more lines
    ApiResponse<List<StateReasonDetail>> response = apiInstance.DeleteStateReasonsWithHttpInfo(deleteStateReasonsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling StatesApi.DeleteStateReasonsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **deleteStateReasonsRequest** | [**DeleteStateReasonsRequest**](DeleteStateReasonsRequest.md) |  |  |

### Return type

[**List&lt;StateReasonDetail&gt;**](StateReasonDetail.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The state reasons that were removed. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchstatecategories"></a>
# **SearchStateCategories**
> List&lt;StateCategoryDetail&gt; SearchStateCategories (StateCategorySearch stateCategorySearch)

Search state categories

Returns the state categories available to your organization, including Oden's built-in ones. Filter by `id` or `name`; omit both to list all. Built-in categories have no `organization` and cannot be modified.  `type` summarises how the platform treats time in the category: - `uptime`: producing good product - `scrapping`: running but not producing good product - `planned_downtime`, `unplanned_downtime`: not running 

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
    public class SearchStateCategoriesExample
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
            var apiInstance = new StatesApi(httpClient, config, httpClientHandler);
            var stateCategorySearch = new StateCategorySearch(); // StateCategorySearch | 

            try
            {
                // Search state categories
                List<StateCategoryDetail> result = apiInstance.SearchStateCategories(stateCategorySearch);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling StatesApi.SearchStateCategories: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchStateCategoriesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search state categories
    ApiResponse<List<StateCategoryDetail>> response = apiInstance.SearchStateCategoriesWithHttpInfo(stateCategorySearch);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling StatesApi.SearchStateCategoriesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **stateCategorySearch** | [**StateCategorySearch**](StateCategorySearch.md) |  |  |

### Return type

[**List&lt;StateCategoryDetail&gt;**](StateCategoryDetail.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching state categories. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchstatereasons"></a>
# **SearchStateReasons**
> List&lt;StateReasonDetail&gt; SearchStateReasons (StateReasonSearch stateReasonSearch)

Search state reasons on one or more lines

Returns the state reasons defined on every line in `lines` (required; each by `id`, or by `name` plus `factory`), optionally restricted to one `category` (by `id` or `name`). Each result names its line, so one request can audit a whole fleet. Inactive reasons are included, with `active: false`. 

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
    public class SearchStateReasonsExample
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
            var apiInstance = new StatesApi(httpClient, config, httpClientHandler);
            var stateReasonSearch = new StateReasonSearch(); // StateReasonSearch | 

            try
            {
                // Search state reasons on one or more lines
                List<StateReasonDetail> result = apiInstance.SearchStateReasons(stateReasonSearch);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling StatesApi.SearchStateReasons: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchStateReasonsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search state reasons on one or more lines
    ApiResponse<List<StateReasonDetail>> response = apiInstance.SearchStateReasonsWithHttpInfo(stateReasonSearch);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling StatesApi.SearchStateReasonsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **stateReasonSearch** | [**StateReasonSearch**](StateReasonSearch.md) |  |  |

### Return type

[**List&lt;StateReasonDetail&gt;**](StateReasonDetail.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching state reasons. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setstatecategory"></a>
# **SetStateCategory**
> StateCategoryDetail SetStateCategory (StateCategorySet stateCategorySet)

Create or update a state category

**Create** (no `id`): `name` and `type` are required. If a category with that `name` already exists for your organization and has the same `type`, it is returned unchanged; a different `type` is a 409.  **Update** (with `id`): fields you omit keep their current value. Built-in categories (no organization) cannot be updated.  Requires an organization admin token. 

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
    public class SetStateCategoryExample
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
            var apiInstance = new StatesApi(httpClient, config, httpClientHandler);
            var stateCategorySet = new StateCategorySet(); // StateCategorySet | 

            try
            {
                // Create or update a state category
                StateCategoryDetail result = apiInstance.SetStateCategory(stateCategorySet);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling StatesApi.SetStateCategory: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetStateCategoryWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create or update a state category
    ApiResponse<StateCategoryDetail> response = apiInstance.SetStateCategoryWithHttpInfo(stateCategorySet);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling StatesApi.SetStateCategoryWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **stateCategorySet** | [**StateCategorySet**](StateCategorySet.md) |  |  |

### Return type

[**StateCategoryDetail**](StateCategoryDetail.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The state category after set. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setstatereasons"></a>
# **SetStateReasons**
> List&lt;StateReasonDetail&gt; SetStateReasons (StateReasonSet stateReasonSet)

Create a state reason on one or more lines

Ensures the reason `name` exists under `category` on every line in `lines`. Lines that already have it are returned as they are; the rest are created in one transaction. The response has one entry per line, in request order, so calling this again is a no-op.  `category` may be given by `id` or `name` and must be one of your organization's own categories; Oden's built-in categories are read-only. `active` defaults to true and also re-activates an existing inactive reason (or deactivates with `false`).  Requires an organization admin token and write access to every line. 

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
    public class SetStateReasonsExample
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
            var apiInstance = new StatesApi(httpClient, config, httpClientHandler);
            var stateReasonSet = new StateReasonSet(); // StateReasonSet | 

            try
            {
                // Create a state reason on one or more lines
                List<StateReasonDetail> result = apiInstance.SetStateReasons(stateReasonSet);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling StatesApi.SetStateReasons: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetStateReasonsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a state reason on one or more lines
    ApiResponse<List<StateReasonDetail>> response = apiInstance.SetStateReasonsWithHttpInfo(stateReasonSet);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling StatesApi.SetStateReasonsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **stateReasonSet** | [**StateReasonSet**](StateReasonSet.md) |  |  |

### Return type

[**List&lt;StateReasonDetail&gt;**](StateReasonDetail.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The state reason on each requested line. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updatestatereasons"></a>
# **UpdateStateReasons**
> List&lt;StateReasonDetail&gt; UpdateStateReasons (UpdateStateReasonsRequest updateStateReasonsRequest)

Rename, activate or deactivate a state reason on one or more lines

Changes the existing reason `name` under `category` on every line in `lines`: `new_name` renames it, and `active` activates (`true`) or deactivates (`false`) it. Give at least one of the two; fields you omit keep each line's current value. Deactivated reasons stay on the line and in history but are no longer offered to operators.  Every line must already have the reason (create it with `set_state_reasons`); a line without it is a 404 and nothing is changed. A line that already has a reason called `new_name` under the category, besides the one being renamed, is a 409.  Calling this again is a no-op: a line whose reason already carries `new_name` (and no longer `name`) counts as renamed, and lines already in the requested state are returned unchanged. The response has one entry per line, in request order. Lines are updated one at a time, so if the call fails part way, call it again to finish.  `category` may be given by `id` or `name`, and may be one of Oden's built-in categories; only reasons on your own lines are changed.  Requires an organization admin token and write access to every line. 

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
    public class UpdateStateReasonsExample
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
            var apiInstance = new StatesApi(httpClient, config, httpClientHandler);
            var updateStateReasonsRequest = new UpdateStateReasonsRequest(); // UpdateStateReasonsRequest | 

            try
            {
                // Rename, activate or deactivate a state reason on one or more lines
                List<StateReasonDetail> result = apiInstance.UpdateStateReasons(updateStateReasonsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling StatesApi.UpdateStateReasons: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateStateReasonsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Rename, activate or deactivate a state reason on one or more lines
    ApiResponse<List<StateReasonDetail>> response = apiInstance.UpdateStateReasonsWithHttpInfo(updateStateReasonsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling StatesApi.UpdateStateReasonsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **updateStateReasonsRequest** | [**UpdateStateReasonsRequest**](UpdateStateReasonsRequest.md) |  |  |

### Return type

[**List&lt;StateReasonDetail&gt;**](StateReasonDetail.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The state reason on each requested line after the update. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

