# Oden.Api.IntervalsApi

All URIs are relative to *https://api.oden.app*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**BulkDeleteIntervals**](IntervalsApi.md#bulkdeleteintervals) | **POST** /v2/intervals/delete | Delete intervals in a time range |
| [**BulkSetIntervals**](IntervalsApi.md#bulksetintervals) | **POST** /v2/intervals/set | Create a set of intervals |
| [**BulkUpdateIntervals**](IntervalsApi.md#bulkupdateintervals) | **POST** /v2/intervals/update | Update a set of intervals |
| [**DeleteInterval**](IntervalsApi.md#deleteinterval) | **POST** /v2/interval/delete | Delete an interval |
| [**DeleteIntervalType**](IntervalsApi.md#deleteintervaltype) | **POST** /v2/interval_type/delete | Delete a custom interval type |
| [**DeleteMetricIntervalTypeMapping**](IntervalsApi.md#deletemetricintervaltypemapping) | **POST** /v2/metric_interval_type_mapping/delete | Unmap a metric from its custom interval type |
| [**SearchIntervalTypeLineWorkflows**](IntervalsApi.md#searchintervaltypelineworkflows) | **POST** /v2/interval_type_line_workflows/search | Search per-line workflows of custom interval types |
| [**SearchIntervalTypes**](IntervalsApi.md#searchintervaltypes) | **POST** /v2/interval_type/search | Search interval types |
| [**SearchIntervals**](IntervalsApi.md#searchintervals) | **POST** /v2/interval/search | Search intervals on a line |
| [**SearchMetricIntervalTypeMappings**](IntervalsApi.md#searchmetricintervaltypemappings) | **POST** /v2/metric_interval_type_mapping/search | Search metric to custom interval type mappings |
| [**SetInterval**](IntervalsApi.md#setinterval) | **POST** /v2/interval/set | Create or update an interval |
| [**SetIntervalType**](IntervalsApi.md#setintervaltype) | **POST** /v2/interval_type/set | Create or update a custom interval type |
| [**SetIntervalTypeLineWorkflows**](IntervalsApi.md#setintervaltypelineworkflows) | **POST** /v2/interval_type_line_workflows/set | Set per-line workflows of a custom interval type |
| [**SetMetricIntervalTypeMapping**](IntervalsApi.md#setmetricintervaltypemapping) | **POST** /v2/metric_interval_type_mapping/set | Map a metric to a custom interval type |
| [**UpdateInterval**](IntervalsApi.md#updateinterval) | **POST** /v2/interval/update | Update an interval |

<a id="bulkdeleteintervals"></a>
# **BulkDeleteIntervals**
> BulkDeleteIntervals200Response BulkDeleteIntervals (IntervalBulkDelete intervalBulkDelete)

Delete intervals in a time range

Delete a group of intervals by a single `type` and a single `line`, between `start_time` and `end_time`. Returns a list of intervals that were not deleted, and the number of intervals deleted.  Limitations: - Cannot exceed 15,000 intervals per request, or 30 days worth of data. - Currently does not support \"batch\" or \"run\" interval types. 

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
    public class BulkDeleteIntervalsExample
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
            var apiInstance = new IntervalsApi(httpClient, config, httpClientHandler);
            var intervalBulkDelete = new IntervalBulkDelete(); // IntervalBulkDelete | 

            try
            {
                // Delete intervals in a time range
                BulkDeleteIntervals200Response result = apiInstance.BulkDeleteIntervals(intervalBulkDelete);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling IntervalsApi.BulkDeleteIntervals: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the BulkDeleteIntervalsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete intervals in a time range
    ApiResponse<BulkDeleteIntervals200Response> response = apiInstance.BulkDeleteIntervalsWithHttpInfo(intervalBulkDelete);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling IntervalsApi.BulkDeleteIntervalsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **intervalBulkDelete** | [**IntervalBulkDelete**](IntervalBulkDelete.md) |  |  |

### Return type

[**BulkDeleteIntervals200Response**](BulkDeleteIntervals200Response.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | A list containing any intervals found but not deleted. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="bulksetintervals"></a>
# **BulkSetIntervals**
> List&lt;string&gt; BulkSetIntervals (IntervalBulkCreate intervalBulkCreate)

Create a set of intervals

Create (does not update) a group of intervals of one `type` on one `line`, for example to backfill history. Line and type are given once at the top level, not in each interval. Requires an organization admin and write access to the line. Returns the ids of the created intervals.  Works for custom interval types and for the built-in `RUN`, `STATE` and `BATCH` types. Built-in intervals get the same metadata handling as `set_interval`: - `RUN`: `metadata.product` (id or name) is required. The product is mapped to the line if it is not   already (a product given by name that does not exist yet is created). An optional   `metadata.target` (`metric_group`, `lsl`, `target_value`, `usl`) is upserted as the product's   target on the line, applied in start time order. `name` is the run (work order) name. - `STATE`: `metadata.category` (id or name) is required; `metadata.reason` (id or name, on this line   and in that category) and `metadata.comment` are optional. - `BATCH`: `name` is the batch value. Product, mapping and target changes are only kept if the intervals are created.  Rules: - At most 2500 intervals per request. - Custom intervals never write over existing intervals. - Built-in intervals may land inside one existing interval of the same type, which is cut short   (and resumed after the batch) to make room. A batch that overlaps more than one existing interval,   or one that starts inside the batch, is rejected as a whole. - Custom intervals need both `start_time` and `end_time`. - Built-in intervals are contiguous: each needs `start_time`, and `end_time` may be omitted (it is   the next interval's `start_time`). An `end_time` that is given must equal the next interval's   `start_time`, with no gaps or overlaps. Omitting `end_time` on the last interval leaves it open-ended.   The last `STATE` must be open-ended unless an existing state continues after it. - Not idempotent: before re-sending a batch that may already have been written, search for it with   `search_intervals`. 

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
    public class BulkSetIntervalsExample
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
            var apiInstance = new IntervalsApi(httpClient, config, httpClientHandler);
            var intervalBulkCreate = new IntervalBulkCreate(); // IntervalBulkCreate | 

            try
            {
                // Create a set of intervals
                List<string> result = apiInstance.BulkSetIntervals(intervalBulkCreate);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling IntervalsApi.BulkSetIntervals: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the BulkSetIntervalsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a set of intervals
    ApiResponse<List<string>> response = apiInstance.BulkSetIntervalsWithHttpInfo(intervalBulkCreate);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling IntervalsApi.BulkSetIntervalsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **intervalBulkCreate** | [**IntervalBulkCreate**](IntervalBulkCreate.md) |  |  |

### Return type

**List<string>**

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | A list of created interval IDs. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="bulkupdateintervals"></a>
# **BulkUpdateIntervals**
> BulkUpdateIntervals200Response BulkUpdateIntervals (IntervalBulkUpdate intervalBulkUpdate)

Update a set of intervals

Update multiple existing intervals. This endpoint only updates intervals and will not create new ones.  Each interval in the `intervals` array must include an `id` that references an existing interval.  Updatable fields for each interval: - `name`: Update the interval name - `start_time`: Modify the start time - `end_time`: Modify the end time - `metadata`: Update metadata (product, target, category, reason, etc.)  The endpoint will attempt to update all intervals and return information about successes and failures: - Successfully updated intervals are returned in the response - Failed intervals are listed with their IDs and error reasons  Limitations: - Cannot exceed 2500 intervals per request - All intervals must be of the same `type` and on the same `line`  **Note:** Interval IDs must be obtained from either: - The response when creating intervals via `/v2/interval/set` or `/v2/intervals/set` - Searching for intervals via `/v2/interval/search` 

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
    public class BulkUpdateIntervalsExample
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
            var apiInstance = new IntervalsApi(httpClient, config, httpClientHandler);
            var intervalBulkUpdate = new IntervalBulkUpdate(); // IntervalBulkUpdate | 

            try
            {
                // Update a set of intervals
                BulkUpdateIntervals200Response result = apiInstance.BulkUpdateIntervals(intervalBulkUpdate);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling IntervalsApi.BulkUpdateIntervals: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the BulkUpdateIntervalsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update a set of intervals
    ApiResponse<BulkUpdateIntervals200Response> response = apiInstance.BulkUpdateIntervalsWithHttpInfo(intervalBulkUpdate);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling IntervalsApi.BulkUpdateIntervalsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **intervalBulkUpdate** | [**IntervalBulkUpdate**](IntervalBulkUpdate.md) |  |  |

### Return type

[**BulkUpdateIntervals200Response**](BulkUpdateIntervals200Response.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Response containing successfully updated intervals and any failures that occurred. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deleteinterval"></a>
# **DeleteInterval**
> List&lt;Interval&gt; DeleteInterval (Interval interval)

Delete an interval

Delete an interval by `type`, `line`, and `id`  **Note:** The `id` must be obtained from either: - The response when creating an interval via `/v2/interval/set` - Searching for intervals via `/v2/interval/search`  The examples below use placeholder IDs - replace with actual IDs from your system. 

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
    public class DeleteIntervalExample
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
            var apiInstance = new IntervalsApi(httpClient, config, httpClientHandler);
            var interval = new Interval(); // Interval | 

            try
            {
                // Delete an interval
                List<Interval> result = apiInstance.DeleteInterval(interval);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling IntervalsApi.DeleteInterval: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteIntervalWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete an interval
    ApiResponse<List<Interval>> response = apiInstance.DeleteIntervalWithHttpInfo(interval);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling IntervalsApi.DeleteIntervalWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **interval** | [**Interval**](Interval.md) |  |  |

### Return type

[**List&lt;Interval&gt;**](Interval.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | A list containing the deleted interval. |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **404** | Entity not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deleteintervaltype"></a>
# **DeleteIntervalType**
> IntervalType DeleteIntervalType (IntervalType intervalType)

Delete a custom interval type

Delete an existing custom Interval Type. `id` is required. Built-in types (RUN, BATCH, STATE) cannot be deleted. 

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
    public class DeleteIntervalTypeExample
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
            var apiInstance = new IntervalsApi(httpClient, config, httpClientHandler);
            var intervalType = new IntervalType(); // IntervalType | 

            try
            {
                // Delete a custom interval type
                IntervalType result = apiInstance.DeleteIntervalType(intervalType);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling IntervalsApi.DeleteIntervalType: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteIntervalTypeWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a custom interval type
    ApiResponse<IntervalType> response = apiInstance.DeleteIntervalTypeWithHttpInfo(intervalType);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling IntervalsApi.DeleteIntervalTypeWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **intervalType** | [**IntervalType**](IntervalType.md) |  |  |

### Return type

[**IntervalType**](IntervalType.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The deleted interval type. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deletemetricintervaltypemapping"></a>
# **DeleteMetricIntervalTypeMapping**
> MetricIntervalTypeMapping DeleteMetricIntervalTypeMapping (DeleteMetricIntervalTypeMappingRequest deleteMetricIntervalTypeMappingRequest)

Unmap a metric from its custom interval type

Stop a metric from feeding its custom interval type. `metric_id` is required; returns 404 if the metric has no mapping.  If no other metric on the same line still feeds that type, the type's workflow on the line is removed too (it would no longer produce intervals); otherwise it is kept. The response's `workflow_type` is the workflow left on the line (`NONE` when removed). Requires an organization admin and write permission on the metric's line. 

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
    public class DeleteMetricIntervalTypeMappingExample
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
            var apiInstance = new IntervalsApi(httpClient, config, httpClientHandler);
            var deleteMetricIntervalTypeMappingRequest = new DeleteMetricIntervalTypeMappingRequest(); // DeleteMetricIntervalTypeMappingRequest | 

            try
            {
                // Unmap a metric from its custom interval type
                MetricIntervalTypeMapping result = apiInstance.DeleteMetricIntervalTypeMapping(deleteMetricIntervalTypeMappingRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling IntervalsApi.DeleteMetricIntervalTypeMapping: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteMetricIntervalTypeMappingWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Unmap a metric from its custom interval type
    ApiResponse<MetricIntervalTypeMapping> response = apiInstance.DeleteMetricIntervalTypeMappingWithHttpInfo(deleteMetricIntervalTypeMappingRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling IntervalsApi.DeleteMetricIntervalTypeMappingWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **deleteMetricIntervalTypeMappingRequest** | [**DeleteMetricIntervalTypeMappingRequest**](DeleteMetricIntervalTypeMappingRequest.md) |  |  |

### Return type

[**MetricIntervalTypeMapping**](MetricIntervalTypeMapping.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The removed mapping. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchintervaltypelineworkflows"></a>
# **SearchIntervalTypeLineWorkflows**
> List&lt;IntervalTypeLineWorkflow&gt; SearchIntervalTypeLineWorkflows (SearchIntervalTypeLineWorkflowsRequest searchIntervalTypeLineWorkflowsRequest)

Search per-line workflows of custom interval types

List the per-line workflow (`AUTO`, `MANUAL`, or `OFF`) configured for custom interval types.  Scope the search with either `lines` (one or more lines, by id or by name plus factory) or `factory` (every line in that factory). One of the two is required. Add `interval_type` (id or name, as returned by `search_interval_types`) to only return workflows of that type.  Only lines that have a workflow configured are returned; a line with no entry has no workflow for that type. Built-in interval types (RUN, BATCH, STATE) do not use these workflows and are rejected as a filter.  Requires read permission on every requested line (or on the factory). 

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
    public class SearchIntervalTypeLineWorkflowsExample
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
            var apiInstance = new IntervalsApi(httpClient, config, httpClientHandler);
            var searchIntervalTypeLineWorkflowsRequest = new SearchIntervalTypeLineWorkflowsRequest(); // SearchIntervalTypeLineWorkflowsRequest | 

            try
            {
                // Search per-line workflows of custom interval types
                List<IntervalTypeLineWorkflow> result = apiInstance.SearchIntervalTypeLineWorkflows(searchIntervalTypeLineWorkflowsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling IntervalsApi.SearchIntervalTypeLineWorkflows: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchIntervalTypeLineWorkflowsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search per-line workflows of custom interval types
    ApiResponse<List<IntervalTypeLineWorkflow>> response = apiInstance.SearchIntervalTypeLineWorkflowsWithHttpInfo(searchIntervalTypeLineWorkflowsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling IntervalsApi.SearchIntervalTypeLineWorkflowsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchIntervalTypeLineWorkflowsRequest** | [**SearchIntervalTypeLineWorkflowsRequest**](SearchIntervalTypeLineWorkflowsRequest.md) |  |  |

### Return type

[**List&lt;IntervalTypeLineWorkflow&gt;**](IntervalTypeLineWorkflow.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The configured workflows. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchintervaltypes"></a>
# **SearchIntervalTypes**
> List&lt;IntervalType&gt; SearchIntervalTypes (IntervalType intervalType)

Search interval types

Search for Interval Types by `name`, `id`, or just `match: all` to return all Interval Types associated with the your organization. Basic Interval Types - - `RUN`, `BATCH`, and `STATE` - - are dedicated interval types that come out-of-the-box with Oden. Custom Interval Types may be created by users. 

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
    public class SearchIntervalTypesExample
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
            var apiInstance = new IntervalsApi(httpClient, config, httpClientHandler);
            var intervalType = new IntervalType(); // IntervalType | 

            try
            {
                // Search interval types
                List<IntervalType> result = apiInstance.SearchIntervalTypes(intervalType);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling IntervalsApi.SearchIntervalTypes: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchIntervalTypesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search interval types
    ApiResponse<List<IntervalType>> response = apiInstance.SearchIntervalTypesWithHttpInfo(intervalType);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling IntervalsApi.SearchIntervalTypesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **intervalType** | [**IntervalType**](IntervalType.md) |  |  |

### Return type

[**List&lt;IntervalType&gt;**](IntervalType.md)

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
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **404** | Entity not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchintervals"></a>
# **SearchIntervals**
> List&lt;Interval&gt; SearchIntervals (Interval interval)

Search intervals on a line

Searches for intervals by `type`, `line` and other optional parameters:  - `id` (for a specific Interval) - `match: unique` or omit  OR  - `match : last` for the most recent Interval of the given type on the given line  OR  - `start_time` and `end_time` (for a range of Intervals over a period of time) - `match: all` for more than one result  OR  - match all intervals for all lines in a given factory  AND/OR  - `name` (only for Intervals with a matching name) 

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
    public class SearchIntervalsExample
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
            var apiInstance = new IntervalsApi(httpClient, config, httpClientHandler);
            var interval = new Interval(); // Interval | 

            try
            {
                // Search intervals on a line
                List<Interval> result = apiInstance.SearchIntervals(interval);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling IntervalsApi.SearchIntervals: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchIntervalsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search intervals on a line
    ApiResponse<List<Interval>> response = apiInstance.SearchIntervalsWithHttpInfo(interval);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling IntervalsApi.SearchIntervalsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **interval** | [**Interval**](Interval.md) |  |  |

### Return type

[**List&lt;Interval&gt;**](Interval.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | A list of intervals. |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **404** | Entity not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchmetricintervaltypemappings"></a>
# **SearchMetricIntervalTypeMappings**
> List&lt;MetricIntervalTypeMapping&gt; SearchMetricIntervalTypeMappings (SearchMetricIntervalTypeMappingsRequest searchMetricIntervalTypeMappingsRequest)

Search metric to custom interval type mappings

List the metrics that feed custom interval types. A mapped metric's values become intervals of the mapped type on the metric's line (when the type's workflow on that line is `AUTO`).  Scope the search with `metric_id`, `lines`, or `factory`; at least one is required. Add `interval_type` (id or name) to only return mappings to that type. Each result includes the type's current workflow on the metric's line (`NONE` if there is none, in which case the mapping produces no intervals).  Requires read permission on the lines (or factory) searched. 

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
    public class SearchMetricIntervalTypeMappingsExample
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
            var apiInstance = new IntervalsApi(httpClient, config, httpClientHandler);
            var searchMetricIntervalTypeMappingsRequest = new SearchMetricIntervalTypeMappingsRequest(); // SearchMetricIntervalTypeMappingsRequest | 

            try
            {
                // Search metric to custom interval type mappings
                List<MetricIntervalTypeMapping> result = apiInstance.SearchMetricIntervalTypeMappings(searchMetricIntervalTypeMappingsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling IntervalsApi.SearchMetricIntervalTypeMappings: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchMetricIntervalTypeMappingsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search metric to custom interval type mappings
    ApiResponse<List<MetricIntervalTypeMapping>> response = apiInstance.SearchMetricIntervalTypeMappingsWithHttpInfo(searchMetricIntervalTypeMappingsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling IntervalsApi.SearchMetricIntervalTypeMappingsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchMetricIntervalTypeMappingsRequest** | [**SearchMetricIntervalTypeMappingsRequest**](SearchMetricIntervalTypeMappingsRequest.md) |  |  |

### Return type

[**List&lt;MetricIntervalTypeMapping&gt;**](MetricIntervalTypeMapping.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching mappings. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setinterval"></a>
# **SetInterval**
> List&lt;Interval&gt; SetInterval (Interval interval)

Create or update an interval

Create or update an Interval.  Must include `line` and `type`. `match` must be omitted, `unique` or `last`   - If `id` is not supplied, a new Interval will be created.   - If `id` is supplied, existing Interval will be updated. This interval's start time can be modified using `start_time` field.  To update a specific interval supply the `id` of that interval.  If the interval exists with all the same parameters nothing is done.  To update the most recent Interval of a given `type` on a `line` one may use `match: last` and omit `id`  For `RUN` type: if `product` and/or `product_mapping` does not exist a new one will be created. Further a `target` may be set by adding a `target` to the metadata field. The `line` and `product` for this target will be the same as the interval.  Please see examples for more specific information. 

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
    public class SetIntervalExample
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
            var apiInstance = new IntervalsApi(httpClient, config, httpClientHandler);
            var interval = new Interval(); // Interval | 

            try
            {
                // Create or update an interval
                List<Interval> result = apiInstance.SetInterval(interval);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling IntervalsApi.SetInterval: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetIntervalWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create or update an interval
    ApiResponse<List<Interval>> response = apiInstance.SetIntervalWithHttpInfo(interval);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling IntervalsApi.SetIntervalWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **interval** | [**Interval**](Interval.md) |  |  |

### Return type

[**List&lt;Interval&gt;**](Interval.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Updated interval. |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setintervaltype"></a>
# **SetIntervalType**
> IntervalType SetIntervalType (IntervalTypeSet intervalTypeSet)

Create or update a custom interval type

**Create** (no `id` in the body): send `name` (required) and optional `metadata_schema` / `tags`.  **Update** (with `id`): send the interval type’s `id` and optional `metadata_schema` / `tags` only. Do not send `name` for updates; including `name` returns 400. Renames are not supported.  **Patch (update only)**: `metadata_schema` — if the key is missing, the existing value is kept; if present, it replaces. `tags` — if the key is missing, tags are unchanged; `null` leaves tags unchanged; `[]` clears tags; a non-empty array replaces.  **Built-in types (RUN, BATCH, STATE) cannot be created, set, or deleted.** 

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
    public class SetIntervalTypeExample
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
            var apiInstance = new IntervalsApi(httpClient, config, httpClientHandler);
            var intervalTypeSet = new IntervalTypeSet(); // IntervalTypeSet | 

            try
            {
                // Create or update a custom interval type
                IntervalType result = apiInstance.SetIntervalType(intervalTypeSet);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling IntervalsApi.SetIntervalType: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetIntervalTypeWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create or update a custom interval type
    ApiResponse<IntervalType> response = apiInstance.SetIntervalTypeWithHttpInfo(intervalTypeSet);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling IntervalsApi.SetIntervalTypeWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **intervalTypeSet** | [**IntervalTypeSet**](IntervalTypeSet.md) |  |  |

### Return type

[**IntervalType**](IntervalType.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The interval type after set. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setintervaltypelineworkflows"></a>
# **SetIntervalTypeLineWorkflows**
> List&lt;IntervalTypeLineWorkflow&gt; SetIntervalTypeLineWorkflows (SetIntervalTypeLineWorkflowsRequest setIntervalTypeLineWorkflowsRequest)

Set per-line workflows of a custom interval type

Set the workflow of one custom interval type on one or more lines. `interval_type` (id or name) and `workflows` (at least one `{line, workflow_type}` entry) are required.  `workflow_type` is the desired state on that line: - `AUTO`: intervals of this type are generated automatically (from a mapped metric; see   `set_metric_interval_type_mapping`). - `MANUAL`: intervals are entered by operators. - `OFF`: the type is disabled on the line but its workflow row is kept. - `NONE`: remove the workflow from the line entirely.  Idempotent: a line already in the requested state is left untouched. Lines not listed are not changed. A line may appear only once. If the interval type has never been used on a line's factory, it is registered on that factory first (that requires the type to already be registered on another factory of the organization; types that exist only through `set_interval_type` cannot be configured per line yet and return 400). All changes are applied in one transaction.  Built-in interval types (RUN, BATCH, STATE) are rejected. Requires an organization admin and write permission on every listed line. Returns one entry per requested line, in request order, with the resulting workflow (`NONE` for removed). 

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
    public class SetIntervalTypeLineWorkflowsExample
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
            var apiInstance = new IntervalsApi(httpClient, config, httpClientHandler);
            var setIntervalTypeLineWorkflowsRequest = new SetIntervalTypeLineWorkflowsRequest(); // SetIntervalTypeLineWorkflowsRequest | 

            try
            {
                // Set per-line workflows of a custom interval type
                List<IntervalTypeLineWorkflow> result = apiInstance.SetIntervalTypeLineWorkflows(setIntervalTypeLineWorkflowsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling IntervalsApi.SetIntervalTypeLineWorkflows: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetIntervalTypeLineWorkflowsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Set per-line workflows of a custom interval type
    ApiResponse<List<IntervalTypeLineWorkflow>> response = apiInstance.SetIntervalTypeLineWorkflowsWithHttpInfo(setIntervalTypeLineWorkflowsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling IntervalsApi.SetIntervalTypeLineWorkflowsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setIntervalTypeLineWorkflowsRequest** | [**SetIntervalTypeLineWorkflowsRequest**](SetIntervalTypeLineWorkflowsRequest.md) |  |  |

### Return type

[**List&lt;IntervalTypeLineWorkflow&gt;**](IntervalTypeLineWorkflow.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The resulting workflow on every requested line. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setmetricintervaltypemapping"></a>
# **SetMetricIntervalTypeMapping**
> MetricIntervalTypeMapping SetMetricIntervalTypeMapping (SetMetricIntervalTypeMappingRequest setMetricIntervalTypeMappingRequest)

Map a metric to a custom interval type

Make a metric feed a custom interval type on the metric's line. `metric_id` and `interval_type` (id or name) are required. A metric feeds at most one type: mapping it again to a different type replaces the previous mapping, and mapping it to the type it already feeds changes nothing.  Because a mapping only produces intervals when the type's workflow on the line is `AUTO`, this also sets that workflow to `AUTO` on the metric's line (creating it, or switching it from `MANUAL`/`OFF`). The workflow of a previously mapped type is left as it was. If the type has never been used on the line's factory it is registered there first (same rule as `set_interval_type_line_workflows`). All changes are applied in one transaction.  Built-in interval types (RUN, BATCH, STATE) are rejected. The metric and the interval type must belong to the caller's organization. Requires an organization admin and write permission on the metric's line. 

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
    public class SetMetricIntervalTypeMappingExample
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
            var apiInstance = new IntervalsApi(httpClient, config, httpClientHandler);
            var setMetricIntervalTypeMappingRequest = new SetMetricIntervalTypeMappingRequest(); // SetMetricIntervalTypeMappingRequest | 

            try
            {
                // Map a metric to a custom interval type
                MetricIntervalTypeMapping result = apiInstance.SetMetricIntervalTypeMapping(setMetricIntervalTypeMappingRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling IntervalsApi.SetMetricIntervalTypeMapping: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetMetricIntervalTypeMappingWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Map a metric to a custom interval type
    ApiResponse<MetricIntervalTypeMapping> response = apiInstance.SetMetricIntervalTypeMappingWithHttpInfo(setMetricIntervalTypeMappingRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling IntervalsApi.SetMetricIntervalTypeMappingWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setMetricIntervalTypeMappingRequest** | [**SetMetricIntervalTypeMappingRequest**](SetMetricIntervalTypeMappingRequest.md) |  |  |

### Return type

[**MetricIntervalTypeMapping**](MetricIntervalTypeMapping.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The mapping after set. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updateinterval"></a>
# **UpdateInterval**
> List&lt;Interval&gt; UpdateInterval (Interval interval)

Update an interval

Update an existing Interval. This endpoint only updates intervals and will not create new ones.  Must include `line`, `type`, and `id`. The `id` must reference an existing interval.  This interval's properties can be modified using the following fields: - `name`: Update the interval name - `start_time`: Modify the start time - `end_time`: Modify the end time - `metadata`: Update metadata (product, target, category, reason, etc.)  If the interval does not exist, a 404 error will be returned.  **Note:** The `id` must be obtained from either: - The response when creating an interval via `/v2/interval/set` - Searching for intervals via `/v2/interval/search` 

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
    public class UpdateIntervalExample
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
            var apiInstance = new IntervalsApi(httpClient, config, httpClientHandler);
            var interval = new Interval(); // Interval | 

            try
            {
                // Update an interval
                List<Interval> result = apiInstance.UpdateInterval(interval);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling IntervalsApi.UpdateInterval: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateIntervalWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update an interval
    ApiResponse<List<Interval>> response = apiInstance.UpdateIntervalWithHttpInfo(interval);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling IntervalsApi.UpdateIntervalWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **interval** | [**Interval**](Interval.md) |  |  |

### Return type

[**List&lt;Interval&gt;**](Interval.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Updated interval. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

