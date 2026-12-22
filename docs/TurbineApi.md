# Oden.Api.TurbineApi

All URIs are relative to *https://api.oden.app*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**DeleteOqlGeneratedMetric**](TurbineApi.md#deleteoqlgeneratedmetric) | **POST** /v2/oql_generated_metric/delete | Delete an OQL-generated metric |
| [**DeleteScheduledQuery**](TurbineApi.md#deletescheduledquery) | **POST** /v2/scheduled_query/delete | Delete a scheduled OQL query |
| [**SearchOqlGeneratedMetrics**](TurbineApi.md#searchoqlgeneratedmetrics) | **POST** /v2/oql_generated_metric/search | Search OQL-generated metrics |
| [**SearchScheduledQueries**](TurbineApi.md#searchscheduledqueries) | **POST** /v2/scheduled_query/search | Search scheduled OQL queries |
| [**SearchScheduledQueryTasks**](TurbineApi.md#searchscheduledquerytasks) | **POST** /v2/scheduled_query_task/search | Search scheduled query executions |
| [**SetOqlGeneratedMetric**](TurbineApi.md#setoqlgeneratedmetric) | **POST** /v2/oql_generated_metric/set | Create or update an OQL-generated metric |
| [**SetScheduledQuery**](TurbineApi.md#setscheduledquery) | **POST** /v2/scheduled_query/set | Create or update a scheduled OQL query |

<a id="deleteoqlgeneratedmetric"></a>
# **DeleteOqlGeneratedMetric**
> OQLGeneratedMetric DeleteOqlGeneratedMetric (SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)

Delete an OQL-generated metric

Deletes an OQL-generated metric by `id` (required) and returns it as it was. It stops publishing within about a minute; values already published are kept. Deleting an id that does not exist, or was already deleted, is a 404. Requires an organization admin token and write access to the metric's line. 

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
    public class DeleteOqlGeneratedMetricExample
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
            var apiInstance = new TurbineApi(httpClient, config, httpClientHandler);
            var searchUnmappedTagsRequestDevicesInner = new SearchUnmappedTagsRequestDevicesInner(); // SearchUnmappedTagsRequestDevicesInner | 

            try
            {
                // Delete an OQL-generated metric
                OQLGeneratedMetric result = apiInstance.DeleteOqlGeneratedMetric(searchUnmappedTagsRequestDevicesInner);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TurbineApi.DeleteOqlGeneratedMetric: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteOqlGeneratedMetricWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete an OQL-generated metric
    ApiResponse<OQLGeneratedMetric> response = apiInstance.DeleteOqlGeneratedMetricWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TurbineApi.DeleteOqlGeneratedMetricWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchUnmappedTagsRequestDevicesInner** | [**SearchUnmappedTagsRequestDevicesInner**](SearchUnmappedTagsRequestDevicesInner.md) |  |  |

### Return type

[**OQLGeneratedMetric**](OQLGeneratedMetric.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The deleted OQL-generated metric. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deletescheduledquery"></a>
# **DeleteScheduledQuery**
> ScheduledQuery DeleteScheduledQuery (SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)

Delete a scheduled OQL query

Deletes a scheduled query by `id` (required) and returns it as it was. It stops running within about a minute. Intervals it already wrote are kept. Deleting an id that does not exist, or was already deleted, is a 404. Requires an organization admin token. 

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
    public class DeleteScheduledQueryExample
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
            var apiInstance = new TurbineApi(httpClient, config, httpClientHandler);
            var searchUnmappedTagsRequestDevicesInner = new SearchUnmappedTagsRequestDevicesInner(); // SearchUnmappedTagsRequestDevicesInner | 

            try
            {
                // Delete a scheduled OQL query
                ScheduledQuery result = apiInstance.DeleteScheduledQuery(searchUnmappedTagsRequestDevicesInner);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TurbineApi.DeleteScheduledQuery: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteScheduledQueryWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a scheduled OQL query
    ApiResponse<ScheduledQuery> response = apiInstance.DeleteScheduledQueryWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TurbineApi.DeleteScheduledQueryWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchUnmappedTagsRequestDevicesInner** | [**SearchUnmappedTagsRequestDevicesInner**](SearchUnmappedTagsRequestDevicesInner.md) |  |  |

### Return type

[**ScheduledQuery**](ScheduledQuery.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The deleted scheduled query. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchoqlgeneratedmetrics"></a>
# **SearchOqlGeneratedMetrics**
> List&lt;OQLGeneratedMetric&gt; SearchOqlGeneratedMetrics (SearchOqlGeneratedMetricsRequest searchOqlGeneratedMetricsRequest)

Search OQL-generated metrics

Lists your organization's OQL-generated metrics: metrics whose values are computed by an OQL macro on a `schedule` and published as if a machine had reported them.  Every filter is optional and they combine with AND; send `{}` to list all. `line` may be given by `id`, or by `name` and `factory`. Metrics on lines you cannot read are left out. 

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
    public class SearchOqlGeneratedMetricsExample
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
            var apiInstance = new TurbineApi(httpClient, config, httpClientHandler);
            var searchOqlGeneratedMetricsRequest = new SearchOqlGeneratedMetricsRequest(); // SearchOqlGeneratedMetricsRequest | 

            try
            {
                // Search OQL-generated metrics
                List<OQLGeneratedMetric> result = apiInstance.SearchOqlGeneratedMetrics(searchOqlGeneratedMetricsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TurbineApi.SearchOqlGeneratedMetrics: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchOqlGeneratedMetricsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search OQL-generated metrics
    ApiResponse<List<OQLGeneratedMetric>> response = apiInstance.SearchOqlGeneratedMetricsWithHttpInfo(searchOqlGeneratedMetricsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TurbineApi.SearchOqlGeneratedMetricsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchOqlGeneratedMetricsRequest** | [**SearchOqlGeneratedMetricsRequest**](SearchOqlGeneratedMetricsRequest.md) |  |  |

### Return type

[**List&lt;OQLGeneratedMetric&gt;**](OQLGeneratedMetric.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching OQL-generated metrics. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchscheduledqueries"></a>
# **SearchScheduledQueries**
> List&lt;ScheduledQuery&gt; SearchScheduledQueries (SearchScheduledQueriesRequest searchScheduledQueriesRequest)

Search scheduled OQL queries

Lists your organization's scheduled OQL queries (also called Turbine queries or detectors). Each one runs an OQL query, or an OQL macro, on a fixed `schedule` and writes intervals of `interval_type` from the result.  Every filter is optional and they combine with AND; send `{}` to list all. `interval_type` may be given by `id` or `name`.  The response includes the full OQL text. Use `search_scheduled_query_tasks` to see whether recent executions failed and why. 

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
    public class SearchScheduledQueriesExample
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
            var apiInstance = new TurbineApi(httpClient, config, httpClientHandler);
            var searchScheduledQueriesRequest = new SearchScheduledQueriesRequest(); // SearchScheduledQueriesRequest | 

            try
            {
                // Search scheduled OQL queries
                List<ScheduledQuery> result = apiInstance.SearchScheduledQueries(searchScheduledQueriesRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TurbineApi.SearchScheduledQueries: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchScheduledQueriesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search scheduled OQL queries
    ApiResponse<List<ScheduledQuery>> response = apiInstance.SearchScheduledQueriesWithHttpInfo(searchScheduledQueriesRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TurbineApi.SearchScheduledQueriesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchScheduledQueriesRequest** | [**SearchScheduledQueriesRequest**](SearchScheduledQueriesRequest.md) |  |  |

### Return type

[**List&lt;ScheduledQuery&gt;**](ScheduledQuery.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching scheduled queries. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchscheduledquerytasks"></a>
# **SearchScheduledQueryTasks**
> List&lt;ScheduledQueryTask&gt; SearchScheduledQueryTasks (SearchScheduledQueryTasksRequest searchScheduledQueryTasksRequest)

Search scheduled query executions

Lists executions (tasks) of your organization's scheduled queries whose scheduled time falls in [`start`, `end`). Use it to find out whether a detector is failing and why: failed tasks carry the error in `metadata`.  `start` and `end` are required and at most 24 hours apart. `status` defaults to `[failed]`. Asking for `success` requires `scheduled_query`, since a busy organization records a successful task every few seconds. Results are newest first and capped at 1000; narrow the window if you hit the cap. 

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
    public class SearchScheduledQueryTasksExample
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
            var apiInstance = new TurbineApi(httpClient, config, httpClientHandler);
            var searchScheduledQueryTasksRequest = new SearchScheduledQueryTasksRequest(); // SearchScheduledQueryTasksRequest | 

            try
            {
                // Search scheduled query executions
                List<ScheduledQueryTask> result = apiInstance.SearchScheduledQueryTasks(searchScheduledQueryTasksRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TurbineApi.SearchScheduledQueryTasks: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchScheduledQueryTasksWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search scheduled query executions
    ApiResponse<List<ScheduledQueryTask>> response = apiInstance.SearchScheduledQueryTasksWithHttpInfo(searchScheduledQueryTasksRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TurbineApi.SearchScheduledQueryTasksWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchScheduledQueryTasksRequest** | [**SearchScheduledQueryTasksRequest**](SearchScheduledQueryTasksRequest.md) |  |  |

### Return type

[**List&lt;ScheduledQueryTask&gt;**](ScheduledQueryTask.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching tasks, newest first. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setoqlgeneratedmetric"></a>
# **SetOqlGeneratedMetric**
> OQLGeneratedMetric SetOqlGeneratedMetric (OQLGeneratedMetric oQLGeneratedMetric)

Create or update an OQL-generated metric

**Create** (no `id`): `machine_id`, `display_name`, `macro_id` and `column_config` are required. The metric is published on the line of `machine_id`, under `name`, which is `display_name` in snake_case. Defaults: `schedule` `60s`, `enabled` `true`, `display_decimals` 2, `use_deltasum` `false`. Create is not idempotent: search by `display_name` before retrying.  **Update** (with `id`): fields you omit keep their current value. `variables` and `column_config`, when sent, replace the whole map. Changing `display_name` changes `name`.  `column_config` maps metric fields to columns the macro returns: `value` is required; `event_timestamp` is required when the macro returns more than one row per execution (otherwise the end of the query window is used). `variables` are static `$name` substitutions applied to the macro. `schedule` is a duration from `60s` to `10m`.  The machine must be on a line in your organization that you can write to, and the macro must be your organization's own or a global one. Requires an organization admin token. 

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
    public class SetOqlGeneratedMetricExample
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
            var apiInstance = new TurbineApi(httpClient, config, httpClientHandler);
            var oQLGeneratedMetric = new OQLGeneratedMetric(); // OQLGeneratedMetric | 

            try
            {
                // Create or update an OQL-generated metric
                OQLGeneratedMetric result = apiInstance.SetOqlGeneratedMetric(oQLGeneratedMetric);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TurbineApi.SetOqlGeneratedMetric: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetOqlGeneratedMetricWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create or update an OQL-generated metric
    ApiResponse<OQLGeneratedMetric> response = apiInstance.SetOqlGeneratedMetricWithHttpInfo(oQLGeneratedMetric);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TurbineApi.SetOqlGeneratedMetricWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **oQLGeneratedMetric** | [**OQLGeneratedMetric**](OQLGeneratedMetric.md) |  |  |

### Return type

[**OQLGeneratedMetric**](OQLGeneratedMetric.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The OQL-generated metric after set. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setscheduledquery"></a>
# **SetScheduledQuery**
> ScheduledQuery SetScheduledQuery (ScheduledQuery scheduledQuery)

Create or update a scheduled OQL query

**Create** (no `id`): `label`, `task_type`, and exactly one of `query` or `macro_id` are required. `interval_type` is required unless `task_type` is `create_run_interval`, where it defaults to the built-in `RUN` type. `schedule` defaults to `60s`, `enabled` to `true`. Create is not idempotent: sending the same body twice creates two scheduled queries, so search by `label` first when retrying.  **Update** (with `id`): fields you omit keep their current value. Sending `query` switches the scheduled query to that inline OQL and clears its macro; sending `macro_id` does the reverse. `variables`, when sent, replaces the whole map (`{}` clears it).  **Task types and the columns the OQL must return:** - `create_custom_interval`: line id, bucket timestamp, then a boolean \"is   breaching\" (or a `metadata` JSON string) column; an optional   `interval_name` column overrides `default_value` per interval.   `default_value` names the interval otherwise. - `create_run_interval`: line id, bucket timestamp, boolean column; starts and   ends runs. - `create_custom_interval_bulk`: named columns `line_id`, `start`, `end`,   `interval_name`, and optionally `metadata`; writes many intervals per   execution.  `schedule` is a Go duration such as `10s`, `1m` or `1h`. `variables` are static `$name` substitutions applied before execution. The OQL is not validated here; lines it reads are authorized when it runs.  The interval type must belong to your organization (the built-in `RUN` type is allowed, and only with `create_run_interval`). A macro must be your organization's own or a global one. Requires an organization admin token. 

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
    public class SetScheduledQueryExample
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
            var apiInstance = new TurbineApi(httpClient, config, httpClientHandler);
            var scheduledQuery = new ScheduledQuery(); // ScheduledQuery | 

            try
            {
                // Create or update a scheduled OQL query
                ScheduledQuery result = apiInstance.SetScheduledQuery(scheduledQuery);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TurbineApi.SetScheduledQuery: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetScheduledQueryWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create or update a scheduled OQL query
    ApiResponse<ScheduledQuery> response = apiInstance.SetScheduledQueryWithHttpInfo(scheduledQuery);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TurbineApi.SetScheduledQueryWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **scheduledQuery** | [**ScheduledQuery**](ScheduledQuery.md) |  |  |

### Return type

[**ScheduledQuery**](ScheduledQuery.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The scheduled query after set. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

