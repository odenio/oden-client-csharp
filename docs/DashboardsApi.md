# Oden.Api.DashboardsApi

All URIs are relative to *https://api.oden.app*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**ArchiveDashboard**](DashboardsApi.md#archivedashboard) | **POST** /v2/dashboard/archive | Archive a dashboard |
| [**CloneDashboard**](DashboardsApi.md#clonedashboard) | **POST** /v2/dashboard/clone | Clone a dashboard into your organization |
| [**CreateDashboard**](DashboardsApi.md#createdashboard) | **POST** /v2/dashboard/create | Create an empty dashboard |
| [**CreateDashboardModule**](DashboardsApi.md#createdashboardmodule) | **POST** /v2/dashboard_module/create | Add an OQL module to a dashboard |
| [**DeleteDashboardModule**](DashboardsApi.md#deletedashboardmodule) | **POST** /v2/dashboard_module/delete | Delete an OQL dashboard module |
| [**ExecuteDashboard**](DashboardsApi.md#executedashboard) | **POST** /v2/dashboard/execute | Execute a dashboard |
| [**GetDashboard**](DashboardsApi.md#getdashboard) | **POST** /v2/dashboard/get | Get a dashboard and its modules |
| [**SearchDashboards**](DashboardsApi.md#searchdashboards) | **POST** /v2/dashboard/search | List the dashboards you can see |
| [**UpdateDashboard**](DashboardsApi.md#updatedashboard) | **POST** /v2/dashboard/update | Update a dashboard&#39;s settings |
| [**UpdateDashboardModule**](DashboardsApi.md#updatedashboardmodule) | **POST** /v2/dashboard_module/update | Update an OQL dashboard module |

<a id="archivedashboard"></a>
# **ArchiveDashboard**
> Dashboard ArchiveDashboard (SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)

Archive a dashboard

Archives (deletes) a dashboard by `id` together with all its modules, and returns the dashboard as it was. Its history is kept. Archiving a dashboard that is already archived is reported as not found.  Requires an organization admin token. You can only archive a private dashboard if you created it. A dashboard of another organization is reported as not found. 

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
    public class ArchiveDashboardExample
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
            var apiInstance = new DashboardsApi(httpClient, config, httpClientHandler);
            var searchUnmappedTagsRequestDevicesInner = new SearchUnmappedTagsRequestDevicesInner(); // SearchUnmappedTagsRequestDevicesInner | 

            try
            {
                // Archive a dashboard
                Dashboard result = apiInstance.ArchiveDashboard(searchUnmappedTagsRequestDevicesInner);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DashboardsApi.ArchiveDashboard: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ArchiveDashboardWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Archive a dashboard
    ApiResponse<Dashboard> response = apiInstance.ArchiveDashboardWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DashboardsApi.ArchiveDashboardWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchUnmappedTagsRequestDevicesInner** | [**SearchUnmappedTagsRequestDevicesInner**](SearchUnmappedTagsRequestDevicesInner.md) |  |  |

### Return type

[**Dashboard**](Dashboard.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The archived dashboard, without modules. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="clonedashboard"></a>
# **CloneDashboard**
> Dashboard CloneDashboard (CloneDashboardRequest cloneDashboardRequest)

Clone a dashboard into your organization

Creates a new dashboard in your organization that copies every module (OQL and legacy) of `source_dashboard_id`. The source must be a dashboard you can read with `get_dashboard`. The copy always belongs to your organization and you are its creator. Each call creates a new dashboard; it is not idempotent.  Required: `source_dashboard_id`, `name`. Optional: - `num_columns` (1-3), `description`, `variables`: copied from the   source when omitted. - `private` (default false). - `usergroup_ids`: teams that can see the copy; each must be a user   group of your organization. - `module_name_replacements`: renames copied modules, keyed by the   exact source module name. Module OQL is copied unchanged.  Requires an organization admin token. 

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
    public class CloneDashboardExample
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
            var apiInstance = new DashboardsApi(httpClient, config, httpClientHandler);
            var cloneDashboardRequest = new CloneDashboardRequest(); // CloneDashboardRequest | 

            try
            {
                // Clone a dashboard into your organization
                Dashboard result = apiInstance.CloneDashboard(cloneDashboardRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DashboardsApi.CloneDashboard: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CloneDashboardWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Clone a dashboard into your organization
    ApiResponse<Dashboard> response = apiInstance.CloneDashboardWithHttpInfo(cloneDashboardRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DashboardsApi.CloneDashboardWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **cloneDashboardRequest** | [**CloneDashboardRequest**](CloneDashboardRequest.md) |  |  |

### Return type

[**Dashboard**](Dashboard.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The new dashboard. Use &#x60;get_dashboard&#x60; to read its modules. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createdashboard"></a>
# **CreateDashboard**
> Dashboard CreateDashboard (CreateDashboardRequest createDashboardRequest)

Create an empty dashboard

Creates a new dashboard with no modules in your organization, with you as its creator. Add modules with `create_dashboard_module`; to copy an existing dashboard use `clone_dashboard`. Each call creates a new dashboard; it is not idempotent.  Required: `name`. Optional: `description`, `private` (default false), `num_columns` (1-3, default 2), `variables`, and `usergroup_ids` (teams that can see it; each must be a user group of your organization).  Requires an organization admin token. 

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
    public class CreateDashboardExample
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
            var apiInstance = new DashboardsApi(httpClient, config, httpClientHandler);
            var createDashboardRequest = new CreateDashboardRequest(); // CreateDashboardRequest | 

            try
            {
                // Create an empty dashboard
                Dashboard result = apiInstance.CreateDashboard(createDashboardRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DashboardsApi.CreateDashboard: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateDashboardWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create an empty dashboard
    ApiResponse<Dashboard> response = apiInstance.CreateDashboardWithHttpInfo(createDashboardRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DashboardsApi.CreateDashboardWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **createDashboardRequest** | [**CreateDashboardRequest**](CreateDashboardRequest.md) |  |  |

### Return type

[**Dashboard**](Dashboard.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The created dashboard. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createdashboardmodule"></a>
# **CreateDashboardModule**
> DashboardModule CreateDashboardModule (CreateDashboardModuleRequest createDashboardModuleRequest)

Add an OQL module to a dashboard

Adds a new OQL (v2) module to an existing dashboard. Each call creates a new module; it is not idempotent. Validate the OQL with `run_oql_query` first.  Required: `dashboard_id`, `name`, `statement`, `visualization`. Layout: `row` (default 0), `col` (0-based, default 0) and `num_columns` (default 1) must fit the dashboard's column count: `col < dashboard.num_columns` and `col + num_columns <= dashboard.num_columns`. `options` is the visualization's options, as a JSON object or a JSON-encoded string.  Requires an organization admin token. You can only change a private dashboard if you created it. `question` and `interpretation` can only be set by Oden admins. 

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
    public class CreateDashboardModuleExample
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
            var apiInstance = new DashboardsApi(httpClient, config, httpClientHandler);
            var createDashboardModuleRequest = new CreateDashboardModuleRequest(); // CreateDashboardModuleRequest | 

            try
            {
                // Add an OQL module to a dashboard
                DashboardModule result = apiInstance.CreateDashboardModule(createDashboardModuleRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DashboardsApi.CreateDashboardModule: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateDashboardModuleWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Add an OQL module to a dashboard
    ApiResponse<DashboardModule> response = apiInstance.CreateDashboardModuleWithHttpInfo(createDashboardModuleRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DashboardsApi.CreateDashboardModuleWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **createDashboardModuleRequest** | [**CreateDashboardModuleRequest**](CreateDashboardModuleRequest.md) |  |  |

### Return type

[**DashboardModule**](DashboardModule.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The created module. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deletedashboardmodule"></a>
# **DeleteDashboardModule**
> DashboardModule DeleteDashboardModule (SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)

Delete an OQL dashboard module

Removes an OQL (v2) module from its dashboard by `id` and returns the module as it was. The module's history is kept. Deleting a module that is already deleted, or a legacy (v1) module, is reported as not found.  Requires an organization admin token. You can only change a private dashboard if you created it. 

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
    public class DeleteDashboardModuleExample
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
            var apiInstance = new DashboardsApi(httpClient, config, httpClientHandler);
            var searchUnmappedTagsRequestDevicesInner = new SearchUnmappedTagsRequestDevicesInner(); // SearchUnmappedTagsRequestDevicesInner | 

            try
            {
                // Delete an OQL dashboard module
                DashboardModule result = apiInstance.DeleteDashboardModule(searchUnmappedTagsRequestDevicesInner);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DashboardsApi.DeleteDashboardModule: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteDashboardModuleWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete an OQL dashboard module
    ApiResponse<DashboardModule> response = apiInstance.DeleteDashboardModuleWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DashboardsApi.DeleteDashboardModuleWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchUnmappedTagsRequestDevicesInner** | [**SearchUnmappedTagsRequestDevicesInner**](SearchUnmappedTagsRequestDevicesInner.md) |  |  |

### Return type

[**DashboardModule**](DashboardModule.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The deleted module. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="executedashboard"></a>
# **ExecuteDashboard**
> List&lt;DashboardExecuteResult&gt; ExecuteDashboard (DashboardExecuteRequest dashboardExecuteRequest)

Execute a dashboard

Execute every module in a dashboard with shared time-range and filter overrides, returning the columns and rows produced by each module.  Modules execute in parallel and are reported in the dashboard's stored module order. Per-module failures (parse, dispatch) land in the `error` field of that module's result; siblings continue to run.  Known v1 limitations: - Template variables (`{var_name}` in stored OQL) are not substituted   server-side. Modules containing unsubstituted placeholders will   fail at parse time. 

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
    public class ExecuteDashboardExample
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
            var apiInstance = new DashboardsApi(httpClient, config, httpClientHandler);
            var dashboardExecuteRequest = new DashboardExecuteRequest(); // DashboardExecuteRequest | 

            try
            {
                // Execute a dashboard
                List<DashboardExecuteResult> result = apiInstance.ExecuteDashboard(dashboardExecuteRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DashboardsApi.ExecuteDashboard: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ExecuteDashboardWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Execute a dashboard
    ApiResponse<List<DashboardExecuteResult>> response = apiInstance.ExecuteDashboardWithHttpInfo(dashboardExecuteRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DashboardsApi.ExecuteDashboardWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **dashboardExecuteRequest** | [**DashboardExecuteRequest**](DashboardExecuteRequest.md) |  |  |

### Return type

[**List&lt;DashboardExecuteResult&gt;**](DashboardExecuteResult.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Dashboard loaded and each module executed. Individual modules may still report &#x60;error&#x60; in their result; this is not a 200/non-200 distinction.  |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **429** | Too many requests |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getdashboard"></a>
# **GetDashboard**
> Dashboard GetDashboard (GetDashboardRequest getDashboardRequest)

Get a dashboard and its modules

Returns one dashboard's metadata (name, description, column count, privacy, variables, creator) and its OQL (v2) modules with their full statement, visualization, options and grid layout. Modules are ordered top-to-bottom, left-to-right. Legacy (v1, non-OQL) modules are not included.  `dashboard.id` is required. Find it with `search_dashboards`, or in the dashboard's URL in the Oden app.  Requires an organization admin token. A dashboard of another organization is reported as not found. `question` and `interpretation` on modules are only returned to Oden admins. 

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
    public class GetDashboardExample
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
            var apiInstance = new DashboardsApi(httpClient, config, httpClientHandler);
            var getDashboardRequest = new GetDashboardRequest(); // GetDashboardRequest | 

            try
            {
                // Get a dashboard and its modules
                Dashboard result = apiInstance.GetDashboard(getDashboardRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DashboardsApi.GetDashboard: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetDashboardWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a dashboard and its modules
    ApiResponse<Dashboard> response = apiInstance.GetDashboardWithHttpInfo(getDashboardRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DashboardsApi.GetDashboardWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **getDashboardRequest** | [**GetDashboardRequest**](GetDashboardRequest.md) |  |  |

### Return type

[**Dashboard**](Dashboard.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The dashboard with its modules. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchdashboards"></a>
# **SearchDashboards**
> List&lt;Dashboard&gt; SearchDashboards (SearchDashboardsRequest searchDashboardsRequest)

List the dashboards you can see

Lists the active dashboards of your organization that you can see, without their modules (use `get_dashboard` for those). Filter with `name_contains` (case-insensitive); omit it to list all. Results are ordered by creation time.  Visibility follows the Oden app's dashboard list: - Private dashboards are only listed for their creator. - Organization admins and Oden admins see every other dashboard. - Other users see a non-private dashboard only when it has no teams   (`usergroups`) or they belong to one of its teams.  Any user of the organization can search; reading a dashboard's modules with `get_dashboard` still requires an organization admin. 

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
    public class SearchDashboardsExample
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
            var apiInstance = new DashboardsApi(httpClient, config, httpClientHandler);
            var searchDashboardsRequest = new SearchDashboardsRequest(); // SearchDashboardsRequest | 

            try
            {
                // List the dashboards you can see
                List<Dashboard> result = apiInstance.SearchDashboards(searchDashboardsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DashboardsApi.SearchDashboards: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchDashboardsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List the dashboards you can see
    ApiResponse<List<Dashboard>> response = apiInstance.SearchDashboardsWithHttpInfo(searchDashboardsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DashboardsApi.SearchDashboardsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchDashboardsRequest** | [**SearchDashboardsRequest**](SearchDashboardsRequest.md) |  |  |

### Return type

[**List&lt;Dashboard&gt;**](Dashboard.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching dashboards, without modules. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updatedashboard"></a>
# **UpdateDashboard**
> Dashboard UpdateDashboard (UpdateDashboardRequest updateDashboardRequest)

Update a dashboard's settings

Updates a dashboard's `name`, `description`, `private`, `num_columns`, `variables` and teams (`usergroup_ids`) by `id`. Fields you omit keep their current value; `description: \"\"` clears the description, `usergroup_ids: []` detaches every team. Modules are not changed; use the `*_dashboard_module` endpoints for those.  `num_columns` (1-3) cannot be smaller than the columns the dashboard's modules already use (400). `usergroup_ids` must be user groups of the dashboard's organization.  Requires an organization admin token. You can only change a private dashboard if you created it. A dashboard of another organization is reported as not found. 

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
    public class UpdateDashboardExample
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
            var apiInstance = new DashboardsApi(httpClient, config, httpClientHandler);
            var updateDashboardRequest = new UpdateDashboardRequest(); // UpdateDashboardRequest | 

            try
            {
                // Update a dashboard's settings
                Dashboard result = apiInstance.UpdateDashboard(updateDashboardRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DashboardsApi.UpdateDashboard: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateDashboardWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update a dashboard's settings
    ApiResponse<Dashboard> response = apiInstance.UpdateDashboardWithHttpInfo(updateDashboardRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DashboardsApi.UpdateDashboardWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **updateDashboardRequest** | [**UpdateDashboardRequest**](UpdateDashboardRequest.md) |  |  |

### Return type

[**Dashboard**](Dashboard.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The dashboard after the update, without modules. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updatedashboardmodule"></a>
# **UpdateDashboardModule**
> DashboardModule UpdateDashboardModule (UpdateDashboardModuleRequest updateDashboardModuleRequest)

Update an OQL dashboard module

Updates an OQL (v2) module by `id`. Fields you omit keep their current value; send `description: \"\"` to clear the description. Legacy (v1) modules cannot be updated here and are reported as not found.  The resulting `col` / `num_columns` must fit the dashboard's column count (see `create_dashboard_module`).  Requires an organization admin token. You can only change a private dashboard if you created it. `question` and `interpretation` can only be set by Oden admins. 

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
    public class UpdateDashboardModuleExample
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
            var apiInstance = new DashboardsApi(httpClient, config, httpClientHandler);
            var updateDashboardModuleRequest = new UpdateDashboardModuleRequest(); // UpdateDashboardModuleRequest | 

            try
            {
                // Update an OQL dashboard module
                DashboardModule result = apiInstance.UpdateDashboardModule(updateDashboardModuleRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DashboardsApi.UpdateDashboardModule: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateDashboardModuleWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update an OQL dashboard module
    ApiResponse<DashboardModule> response = apiInstance.UpdateDashboardModuleWithHttpInfo(updateDashboardModuleRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DashboardsApi.UpdateDashboardModuleWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **updateDashboardModuleRequest** | [**UpdateDashboardModuleRequest**](UpdateDashboardModuleRequest.md) |  |  |

### Return type

[**DashboardModule**](DashboardModule.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The module after the update. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

