# Oden.Api.MetricsApi

All URIs are relative to *https://api.oden.app*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**DeleteMetrics**](MetricsApi.md#deletemetrics) | **POST** /v2/metrics/delete | Delete raw metrics from a line |
| [**SearchMetrics**](MetricsApi.md#searchmetrics) | **POST** /v2/metrics/search | Search metrics on a line |
| [**SearchUnmappedTags**](MetricsApi.md#searchunmappedtags) | **POST** /v2/unmapped_tag/search | Search the unmapped tags devices are streaming |
| [**SetMetrics**](MetricsApi.md#setmetrics) | **POST** /v2/metrics/set | Create or update raw metrics on a line |

<a id="deletemetrics"></a>
# **DeleteMetrics**
> List&lt;Metric&gt; DeleteMetrics (DeleteMetricsRequest deleteMetricsRequest)

Delete raw metrics from a line

Deletes up to 200 raw metrics, given by `ids`, that are on `line` (required; by `id`, or by `name` plus `factory`), in one transaction. Deleting also removes the metrics' metric group and interval type mappings and their replay-line copies. Deleted metrics stop appearing in `search_metrics`; their history is kept. To stop reading a tag but keep it, use `set_metrics` with `disabled: true` instead.  Every id must be a raw metric currently on `line` (disabled metrics included), otherwise nothing is deleted and the response is 404 (unknown id, or a metric on another line) or 400 (a calculated, windowed or other non-raw metric). Requires an organization admin token and write access to `line`. Returns the metrics as they were before deletion. 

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
    public class DeleteMetricsExample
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
            var apiInstance = new MetricsApi(httpClient, config, httpClientHandler);
            var deleteMetricsRequest = new DeleteMetricsRequest(); // DeleteMetricsRequest | 

            try
            {
                // Delete raw metrics from a line
                List<Metric> result = apiInstance.DeleteMetrics(deleteMetricsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling MetricsApi.DeleteMetrics: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteMetricsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete raw metrics from a line
    ApiResponse<List<Metric>> response = apiInstance.DeleteMetricsWithHttpInfo(deleteMetricsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling MetricsApi.DeleteMetricsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **deleteMetricsRequest** | [**DeleteMetricsRequest**](DeleteMetricsRequest.md) |  |  |

### Return type

[**List&lt;Metric&gt;**](Metric.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The deleted metrics, in request order. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchmetrics"></a>
# **SearchMetrics**
> List&lt;Metric&gt; SearchMetrics (SearchMetricsRequest searchMetricsRequest)

Search metrics on a line

Returns the metrics (tags) on one `line` (required; by `id`, or by `name` plus `factory`). Every kind of metric on the line is listed (raw tags, calculated, windowed, predictive, recommendation and OQL-generated), each with its `kind`; only `raw` metrics can be written with `set_metrics`. Disabled metrics are included with `disabled: true`; deleted metrics are not. Metrics on a machine with no device are not listed.  Optional filters, combined with AND: - `id`: one metric - `name`: exact tag name (the key the device sends) - `display_name`: exact display name - `machine`: a machine on the line, by `id` or `name` - `metric_group`: metrics mapped to this metric group (by `id` or `name`)  Requires read access to the line. 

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
    public class SearchMetricsExample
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
            var apiInstance = new MetricsApi(httpClient, config, httpClientHandler);
            var searchMetricsRequest = new SearchMetricsRequest(); // SearchMetricsRequest | 

            try
            {
                // Search metrics on a line
                List<Metric> result = apiInstance.SearchMetrics(searchMetricsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling MetricsApi.SearchMetrics: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchMetricsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search metrics on a line
    ApiResponse<List<Metric>> response = apiInstance.SearchMetricsWithHttpInfo(searchMetricsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling MetricsApi.SearchMetricsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchMetricsRequest** | [**SearchMetricsRequest**](SearchMetricsRequest.md) |  |  |

### Return type

[**List&lt;Metric&gt;**](Metric.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching metrics. An empty list when nothing matches. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchunmappedtags"></a>
# **SearchUnmappedTags**
> List&lt;DeviceTags&gt; SearchUnmappedTags (SearchUnmappedTagsRequest searchUnmappedTagsRequest)

Search the unmapped tags devices are streaming

Lists, per device, the tags the device is currently streaming that are not mapped to any metric, so you can see which data is arriving but not yet usable. Read-only.  Scope the search with `factory` (by `id`, `name` or `secondary_name`; every device in that factory), `devices` (by `id`), or both (only the listed devices, each of which must be in `factory`). At least one is required; there is no organization-wide search. At most 100 devices can be searched per request, so a factory with more devices must be searched `devices` at a time (device ids are in each result and in the platform's device settings).  Tags are read from one telemetry message each device sent during the current clock hour (UTC); every message carries the device's full tag set. A device that has sent nothing this hour has `has_recent_message: false` and no `unmapped_tags`, which does not mean all of its tags are mapped. Tags that stopped streaming are not reported. A tag counts as mapped when an active metric on the device names it in its protocol config.  Any member of the organization with read access to the device's factory may call this. Every device and the factory must belong to your organization. This endpoint is rate limited separately from the rest of the API; on 429, wait and retry. 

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
    public class SearchUnmappedTagsExample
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
            var apiInstance = new MetricsApi(httpClient, config, httpClientHandler);
            var searchUnmappedTagsRequest = new SearchUnmappedTagsRequest(); // SearchUnmappedTagsRequest | 

            try
            {
                // Search the unmapped tags devices are streaming
                List<DeviceTags> result = apiInstance.SearchUnmappedTags(searchUnmappedTagsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling MetricsApi.SearchUnmappedTags: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchUnmappedTagsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search the unmapped tags devices are streaming
    ApiResponse<List<DeviceTags>> response = apiInstance.SearchUnmappedTagsWithHttpInfo(searchUnmappedTagsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling MetricsApi.SearchUnmappedTagsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchUnmappedTagsRequest** | [**SearchUnmappedTagsRequest**](SearchUnmappedTagsRequest.md) |  |  |

### Return type

[**List&lt;DeviceTags&gt;**](DeviceTags.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | One entry per device searched, ordered by device display name then id. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **429** | Too many requests |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setmetrics"></a>
# **SetMetrics**
> List&lt;Metric&gt; SetMetrics (SetMetricsRequest setMetricsRequest)

Create or update raw metrics on a line

Creates or updates up to 200 raw metrics (tags) that end up on `line` (required; by `id`, or by `name` plus `factory`). Each entry in `metrics` is resolved like this:  - With `id`: updates that metric. Fields left out keep their current   value. `name` (the tag key) cannot be changed; if given it must match.   Without `machine` the metric stays on its machine, which must already be   on `line`. With `machine` the metric moves to that machine, which must be   on `line`; a metric can only move between lines of the same organization. - Without `id`: `machine` and `name` are required. If a raw metric with   that `name` already exists on that machine it is updated as above;   otherwise a new metric is created. Defaults on create: `display_name` =   `name`, `visible` true, `use_deltasum` false, `disabled` false, no unit.  Field notes: - `machine` (by `id` or `name`) must be a machine on `line` that has a device. - `unit` is a unit name such as `kilogram`, `meter`, `Celsius` or   `parts per minute` (as shown in `unit.name` by `search_metrics`); `\"\"`   clears it. The unit of a metric that is mapped to a metric group cannot be   changed here, because it must match the group's kind of quantity. - `protocol_config` is the device-specific tag configuration (for example   `{\"tag\": \"ns=2;s=Zone4\"}`); when given it replaces the whole config. - `type` says what the tag stream carries: `metric` (a numeric   timeseries), `product` (the running product's name), `batch` (the   running batch id) or `interval` (interval boundaries). It is stored as   `protocol_config.type` and overrides a `type` given inside   `protocol_config`. A line can have only one enabled `product` metric and   one enabled `batch` metric. - `disabled: true` stops the metric from being read without deleting it.  Entries are written one at a time after all of them have been validated, so a failure part way leaves earlier entries written. Sending the same request again is safe: entries without `id` find the metric created the first time by machine and name. This endpoint does not push the new configuration to the edge device; that happens on the device's next configuration refresh.  Requires an organization admin token and write access to `line` and to the current line of every updated metric. The response has one entry per request entry, in request order. 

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
    public class SetMetricsExample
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
            var apiInstance = new MetricsApi(httpClient, config, httpClientHandler);
            var setMetricsRequest = new SetMetricsRequest(); // SetMetricsRequest | 

            try
            {
                // Create or update raw metrics on a line
                List<Metric> result = apiInstance.SetMetrics(setMetricsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling MetricsApi.SetMetrics: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetMetricsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create or update raw metrics on a line
    ApiResponse<List<Metric>> response = apiInstance.SetMetricsWithHttpInfo(setMetricsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling MetricsApi.SetMetricsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setMetricsRequest** | [**SetMetricsRequest**](SetMetricsRequest.md) |  |  |

### Return type

[**List&lt;Metric&gt;**](Metric.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The written metrics, one per request entry, in request order. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

