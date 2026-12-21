# Oden.Api.CalculatedMetricsApi

All URIs are relative to *https://api.oden.app*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**DeleteCalculatedMetric**](CalculatedMetricsApi.md#deletecalculatedmetric) | **POST** /v2/calculated_metric/delete | Delete a calculated metric |
| [**SearchCalculatedMetrics**](CalculatedMetricsApi.md#searchcalculatedmetrics) | **POST** /v2/calculated_metric/search | Search calculated metrics on a line |
| [**SetCalculatedMetric**](CalculatedMetricsApi.md#setcalculatedmetric) | **POST** /v2/calculated_metric/set | Create or update a calculated metric |

<a id="deletecalculatedmetric"></a>
# **DeleteCalculatedMetric**
> CalculatedMetric DeleteCalculatedMetric (DeleteCalculatedMetricRequest deleteCalculatedMetricRequest)

Delete a calculated metric

Deletes the calculated metric `id` from `line` (both required) and returns it as it was. A metric that is not on that line is reported as not found.  Requires an Oden admin token and write access to the line. 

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
    public class DeleteCalculatedMetricExample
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
            var apiInstance = new CalculatedMetricsApi(httpClient, config, httpClientHandler);
            var deleteCalculatedMetricRequest = new DeleteCalculatedMetricRequest(); // DeleteCalculatedMetricRequest | 

            try
            {
                // Delete a calculated metric
                CalculatedMetric result = apiInstance.DeleteCalculatedMetric(deleteCalculatedMetricRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling CalculatedMetricsApi.DeleteCalculatedMetric: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteCalculatedMetricWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a calculated metric
    ApiResponse<CalculatedMetric> response = apiInstance.DeleteCalculatedMetricWithHttpInfo(deleteCalculatedMetricRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling CalculatedMetricsApi.DeleteCalculatedMetricWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **deleteCalculatedMetricRequest** | [**DeleteCalculatedMetricRequest**](DeleteCalculatedMetricRequest.md) |  |  |

### Return type

[**CalculatedMetric**](CalculatedMetric.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The deleted calculated metric. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchcalculatedmetrics"></a>
# **SearchCalculatedMetrics**
> List&lt;CalculatedMetric&gt; SearchCalculatedMetrics (SearchCalculatedMetricsRequest searchCalculatedMetricsRequest)

Search calculated metrics on a line

Returns the calculated metrics defined on the machines of one `line` (required; by `id`, or by `name` plus `factory`). Pass `name` to return only the calculated metric with that exact name.  A calculated metric evaluates `formula` over its `components`; each component binds a formula variable (`variable_name`) to a metric (`metric_name`) on a machine of the same line.  Requires read access to the line. 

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
    public class SearchCalculatedMetricsExample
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
            var apiInstance = new CalculatedMetricsApi(httpClient, config, httpClientHandler);
            var searchCalculatedMetricsRequest = new SearchCalculatedMetricsRequest(); // SearchCalculatedMetricsRequest | 

            try
            {
                // Search calculated metrics on a line
                List<CalculatedMetric> result = apiInstance.SearchCalculatedMetrics(searchCalculatedMetricsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling CalculatedMetricsApi.SearchCalculatedMetrics: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchCalculatedMetricsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search calculated metrics on a line
    ApiResponse<List<CalculatedMetric>> response = apiInstance.SearchCalculatedMetricsWithHttpInfo(searchCalculatedMetricsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling CalculatedMetricsApi.SearchCalculatedMetricsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchCalculatedMetricsRequest** | [**SearchCalculatedMetricsRequest**](SearchCalculatedMetricsRequest.md) |  |  |

### Return type

[**List&lt;CalculatedMetric&gt;**](CalculatedMetric.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching calculated metrics. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setcalculatedmetric"></a>
# **SetCalculatedMetric**
> CalculatedMetric SetCalculatedMetric (SetCalculatedMetricRequest setCalculatedMetricRequest)

Create or update a calculated metric

`line` is always required, and every machine and metric the request names must be on that line.  **Create** (no `id`): `machine`, `name`, `formula` and `components` are required. `name` must not already be used by a metric on that machine (409 otherwise; pass the existing metric's `id` to update it instead).  **Update** (with `id`): the calculated metric must be on `line`. Fields you omit keep their current value; `components`, when given, replaces the whole list. `machine` may be omitted, and if given must be the metric's current machine (calculated metrics cannot be moved).  Each component binds `variable_name` (as used in `formula`) to the metric `metric_name` on `machine`, which defaults to the calculated metric's own machine. Variable names must be unique, there may be at most 30 components, and `formula` may be at most 512 bytes. Historical values are not backfilled.  Requires an Oden admin token and write access to the line. 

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
    public class SetCalculatedMetricExample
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
            var apiInstance = new CalculatedMetricsApi(httpClient, config, httpClientHandler);
            var setCalculatedMetricRequest = new SetCalculatedMetricRequest(); // SetCalculatedMetricRequest | 

            try
            {
                // Create or update a calculated metric
                CalculatedMetric result = apiInstance.SetCalculatedMetric(setCalculatedMetricRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling CalculatedMetricsApi.SetCalculatedMetric: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetCalculatedMetricWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create or update a calculated metric
    ApiResponse<CalculatedMetric> response = apiInstance.SetCalculatedMetricWithHttpInfo(setCalculatedMetricRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling CalculatedMetricsApi.SetCalculatedMetricWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setCalculatedMetricRequest** | [**SetCalculatedMetricRequest**](SetCalculatedMetricRequest.md) |  |  |

### Return type

[**CalculatedMetric**](CalculatedMetric.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The calculated metric after set. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

