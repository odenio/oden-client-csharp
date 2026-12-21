# Oden.Api.WindowedMetricsApi

All URIs are relative to *https://api.oden.app*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**DeleteWindowedMetric**](WindowedMetricsApi.md#deletewindowedmetric) | **POST** /v2/windowed_metric/delete | Delete a windowed metric |
| [**SearchWindowedMetricTemplateFunctions**](WindowedMetricsApi.md#searchwindowedmetrictemplatefunctions) | **POST** /v2/windowed_metric_template_function/search | List windowed metric template functions |
| [**SearchWindowedMetrics**](WindowedMetricsApi.md#searchwindowedmetrics) | **POST** /v2/windowed_metric/search | Search windowed metrics on a line |

<a id="deletewindowedmetric"></a>
# **DeleteWindowedMetric**
> WindowedMetric DeleteWindowedMetric (DeleteCalculatedMetricRequest deleteCalculatedMetricRequest)

Delete a windowed metric

Deletes the windowed metric `id` from `line` (both required) and returns it as it was. A metric that is not on that line is reported as not found. If it changed between being read and being deleted the request fails with 409; retry it.  Requires an Oden admin token and write access to the line. 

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
    public class DeleteWindowedMetricExample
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
            var apiInstance = new WindowedMetricsApi(httpClient, config, httpClientHandler);
            var deleteCalculatedMetricRequest = new DeleteCalculatedMetricRequest(); // DeleteCalculatedMetricRequest | 

            try
            {
                // Delete a windowed metric
                WindowedMetric result = apiInstance.DeleteWindowedMetric(deleteCalculatedMetricRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WindowedMetricsApi.DeleteWindowedMetric: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteWindowedMetricWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a windowed metric
    ApiResponse<WindowedMetric> response = apiInstance.DeleteWindowedMetricWithHttpInfo(deleteCalculatedMetricRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WindowedMetricsApi.DeleteWindowedMetricWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **deleteCalculatedMetricRequest** | [**DeleteCalculatedMetricRequest**](DeleteCalculatedMetricRequest.md) |  |  |

### Return type

[**WindowedMetric**](WindowedMetric.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The deleted windowed metric. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchwindowedmetrictemplatefunctions"></a>
# **SearchWindowedMetricTemplateFunctions**
> List&lt;WindowedMetricTemplateFunction&gt; SearchWindowedMetricTemplateFunctions (SearchWindowedMetricTemplateFunctionsRequest searchWindowedMetricTemplateFunctionsRequest)

List windowed metric template functions

Returns the template functions a windowed metric's `template_name` can refer to, with the variables each one takes. These are global, not per organization. Pass `name` to return only that function; omit it to list all. 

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
    public class SearchWindowedMetricTemplateFunctionsExample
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
            var apiInstance = new WindowedMetricsApi(httpClient, config, httpClientHandler);
            var searchWindowedMetricTemplateFunctionsRequest = new SearchWindowedMetricTemplateFunctionsRequest(); // SearchWindowedMetricTemplateFunctionsRequest | 

            try
            {
                // List windowed metric template functions
                List<WindowedMetricTemplateFunction> result = apiInstance.SearchWindowedMetricTemplateFunctions(searchWindowedMetricTemplateFunctionsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WindowedMetricsApi.SearchWindowedMetricTemplateFunctions: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchWindowedMetricTemplateFunctionsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List windowed metric template functions
    ApiResponse<List<WindowedMetricTemplateFunction>> response = apiInstance.SearchWindowedMetricTemplateFunctionsWithHttpInfo(searchWindowedMetricTemplateFunctionsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WindowedMetricsApi.SearchWindowedMetricTemplateFunctionsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchWindowedMetricTemplateFunctionsRequest** | [**SearchWindowedMetricTemplateFunctionsRequest**](SearchWindowedMetricTemplateFunctionsRequest.md) |  |  |

### Return type

[**List&lt;WindowedMetricTemplateFunction&gt;**](WindowedMetricTemplateFunction.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching template functions. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchwindowedmetrics"></a>
# **SearchWindowedMetrics**
> List&lt;WindowedMetric&gt; SearchWindowedMetrics (SearchCalculatedMetricsRequest searchCalculatedMetricsRequest)

Search windowed metrics on a line

Returns the windowed metrics defined on the machines of one `line` (required; by `id`, or by `name` plus `factory`). Pass `name` to return only the windowed metric with that exact name.  A windowed metric evaluates either a template function (`template_name`, see `search_windowed_metric_template_functions`) or a JavaScript `formula` over a sliding window of its `source_metrics`. Windowed metrics are deprecated: existing ones can be read and deleted, but new ones cannot be created or changed. Use OQL instead.  Requires read access to the line. 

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
    public class SearchWindowedMetricsExample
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
            var apiInstance = new WindowedMetricsApi(httpClient, config, httpClientHandler);
            var searchCalculatedMetricsRequest = new SearchCalculatedMetricsRequest(); // SearchCalculatedMetricsRequest | 

            try
            {
                // Search windowed metrics on a line
                List<WindowedMetric> result = apiInstance.SearchWindowedMetrics(searchCalculatedMetricsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WindowedMetricsApi.SearchWindowedMetrics: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchWindowedMetricsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search windowed metrics on a line
    ApiResponse<List<WindowedMetric>> response = apiInstance.SearchWindowedMetricsWithHttpInfo(searchCalculatedMetricsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WindowedMetricsApi.SearchWindowedMetricsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchCalculatedMetricsRequest** | [**SearchCalculatedMetricsRequest**](SearchCalculatedMetricsRequest.md) |  |  |

### Return type

[**List&lt;WindowedMetric&gt;**](WindowedMetric.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching windowed metrics. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

