# Oden.Api.MetricGroupsApi

All URIs are relative to *https://api.oden.app*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**DeleteMetricGroup**](MetricGroupsApi.md#deletemetricgroup) | **POST** /v2/metric_group/delete | Delete a metric group |
| [**DeleteMetricGroupMappings**](MetricGroupsApi.md#deletemetricgroupmappings) | **POST** /v2/metric_group_mappings/delete | Unmap metrics from metric groups |
| [**SearchMetricGroups**](MetricGroupsApi.md#searchmetricgroups) | **POST** /v2/metric_group/search | Search metric groups |
| [**SetMetricGroup**](MetricGroupsApi.md#setmetricgroup) | **POST** /v2/metric_group/set | Create or update a metric group |
| [**SetMetricGroupLabels**](MetricGroupsApi.md#setmetricgrouplabels) | **POST** /v2/metric_group_labels/set | Replace a metric group&#39;s labels |
| [**SetMetricGroupMappings**](MetricGroupsApi.md#setmetricgroupmappings) | **POST** /v2/metric_group_mappings/set | Map metrics into metric groups |

<a id="deletemetricgroup"></a>
# **DeleteMetricGroup**
> MetricGroup DeleteMetricGroup (DeleteMetricGroupRequest deleteMetricGroupRequest)

Delete a metric group

Deletes one of your organization's metric groups, identified by `id` or by `name`. Deleting also removes every metric's mapping into the group, the group's labels, and the targets defined on it. History is kept, but there is no undelete endpoint.  Returns the group as it was before deletion. A group that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 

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
    public class DeleteMetricGroupExample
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
            var apiInstance = new MetricGroupsApi(httpClient, config, httpClientHandler);
            var deleteMetricGroupRequest = new DeleteMetricGroupRequest(); // DeleteMetricGroupRequest | 

            try
            {
                // Delete a metric group
                MetricGroup result = apiInstance.DeleteMetricGroup(deleteMetricGroupRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling MetricGroupsApi.DeleteMetricGroup: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteMetricGroupWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a metric group
    ApiResponse<MetricGroup> response = apiInstance.DeleteMetricGroupWithHttpInfo(deleteMetricGroupRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling MetricGroupsApi.DeleteMetricGroupWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **deleteMetricGroupRequest** | [**DeleteMetricGroupRequest**](DeleteMetricGroupRequest.md) |  |  |

### Return type

[**MetricGroup**](MetricGroup.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The deleted metric group. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deletemetricgroupmappings"></a>
# **DeleteMetricGroupMappings**
> List&lt;MetricGroupMapping&gt; DeleteMetricGroupMappings (SetMetricGroupMappingsRequest setMetricGroupMappingsRequest)

Unmap metrics from metric groups

Removes each `metric_id` from its `metric_group` (by `id` or `name`). The metric and the group themselves are not deleted. A metric that is not in the group is reported with `changed: false`, so calling this again is a no-op.  The same checks as `set_metric_group_mappings` apply (metric on a writable line of the group's organization), and the request is applied in one transaction. At most 500 mappings per request.  Requires an organization admin token. 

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
    public class DeleteMetricGroupMappingsExample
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
            var apiInstance = new MetricGroupsApi(httpClient, config, httpClientHandler);
            var setMetricGroupMappingsRequest = new SetMetricGroupMappingsRequest(); // SetMetricGroupMappingsRequest | 

            try
            {
                // Unmap metrics from metric groups
                List<MetricGroupMapping> result = apiInstance.DeleteMetricGroupMappings(setMetricGroupMappingsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling MetricGroupsApi.DeleteMetricGroupMappings: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteMetricGroupMappingsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Unmap metrics from metric groups
    ApiResponse<List<MetricGroupMapping>> response = apiInstance.DeleteMetricGroupMappingsWithHttpInfo(setMetricGroupMappingsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling MetricGroupsApi.DeleteMetricGroupMappingsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setMetricGroupMappingsRequest** | [**SetMetricGroupMappingsRequest**](SetMetricGroupMappingsRequest.md) |  |  |

### Return type

[**List&lt;MetricGroupMapping&gt;**](MetricGroupMapping.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | One result per requested mapping, in request order. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchmetricgroups"></a>
# **SearchMetricGroups**
> List&lt;MetricGroup&gt; SearchMetricGroups (MetricGroup metricGroup)

Search metric groups

Search for a specific Metric Group:  - `name` - `match: unique` or omit  OR  - `id` - `match: unique` or omit  Search for all Metric Groups: - `match: all`  Each result includes the group's current `labels`. 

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
    public class SearchMetricGroupsExample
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
            var apiInstance = new MetricGroupsApi(httpClient, config, httpClientHandler);
            var metricGroup = new MetricGroup(); // MetricGroup | 

            try
            {
                // Search metric groups
                List<MetricGroup> result = apiInstance.SearchMetricGroups(metricGroup);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling MetricGroupsApi.SearchMetricGroups: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchMetricGroupsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search metric groups
    ApiResponse<List<MetricGroup>> response = apiInstance.SearchMetricGroupsWithHttpInfo(metricGroup);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling MetricGroupsApi.SearchMetricGroupsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **metricGroup** | [**MetricGroup**](MetricGroup.md) |  |  |

### Return type

[**List&lt;MetricGroup&gt;**](MetricGroup.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | A list of metric groups. |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **404** | Entity not found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setmetricgroup"></a>
# **SetMetricGroup**
> MetricGroup SetMetricGroup (SetMetricGroupRequest setMetricGroupRequest)

Create or update a metric group

A metric group is your organization's name for one kind of measurement (for example \"Line Speed\" or \"Melt Temperature\") that metrics on many lines are mapped into. Its `unit_kind_of_quantity` says what the measurement is (`VELOCITY`, `TEMPERATURE`, ...); a metric can only be mapped into a group whose kind matches the metric's unit.  **Create** (no `id`): `name` and `unit_kind_of_quantity` are required. The group is created in your organization. If your organization already has a group with exactly this `name`, it is not duplicated: with the same `unit_kind_of_quantity` it is returned (with `description` applied when you sent one), and with a different `unit_kind_of_quantity` the request is a 409. Calling create again is therefore safe.  **Update** (with `id`): fields you omit keep their current value. A group cannot be moved to another organization. Renaming onto the name of another of the organization's groups is a 409. Changing `unit_kind_of_quantity` clears the unit of every metric mapped into the group, because those units no longer match.  Labels are not changed here; use `set_metric_group_labels`. The response includes the group's current labels.  Requires an organization admin token. 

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
    public class SetMetricGroupExample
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
            var apiInstance = new MetricGroupsApi(httpClient, config, httpClientHandler);
            var setMetricGroupRequest = new SetMetricGroupRequest(); // SetMetricGroupRequest | 

            try
            {
                // Create or update a metric group
                MetricGroup result = apiInstance.SetMetricGroup(setMetricGroupRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling MetricGroupsApi.SetMetricGroup: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetMetricGroupWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create or update a metric group
    ApiResponse<MetricGroup> response = apiInstance.SetMetricGroupWithHttpInfo(setMetricGroupRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling MetricGroupsApi.SetMetricGroupWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setMetricGroupRequest** | [**SetMetricGroupRequest**](SetMetricGroupRequest.md) |  |  |

### Return type

[**MetricGroup**](MetricGroup.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The metric group after set. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setmetricgrouplabels"></a>
# **SetMetricGroupLabels**
> MetricGroup SetMetricGroupLabels (SetMetricGroupLabelsRequest setMetricGroupLabelsRequest)

Replace a metric group's labels

Labels tell the platform what a metric group means for a line, for example which group is a line's `PERFORMANCE` (speed), `PRODUCTION` (output count) or `QUALITY` measure.  **This replaces the group's whole label set.** Labels you leave out are removed, and `labels: []` clears them all. To add one label, read the current labels with `search_metric_groups` and send them back together with the new one.  `priority` is required (an integer of 1 or more) for `COST`, `COST_TARGET`, `CYCLE_TIME`, `MATERIAL`, `PERFORMANCE`, `PRODUCTION` and `QUALITY`, and optional for the others. When a line has metrics in several groups with the same label, the group with the lowest priority number wins. Within an organization each (label, priority) pair can be held by only one group; taking a pair another group holds is a 409 that names that group.  Requires an organization admin token. 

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
    public class SetMetricGroupLabelsExample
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
            var apiInstance = new MetricGroupsApi(httpClient, config, httpClientHandler);
            var setMetricGroupLabelsRequest = new SetMetricGroupLabelsRequest(); // SetMetricGroupLabelsRequest | 

            try
            {
                // Replace a metric group's labels
                MetricGroup result = apiInstance.SetMetricGroupLabels(setMetricGroupLabelsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling MetricGroupsApi.SetMetricGroupLabels: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetMetricGroupLabelsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Replace a metric group's labels
    ApiResponse<MetricGroup> response = apiInstance.SetMetricGroupLabelsWithHttpInfo(setMetricGroupLabelsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling MetricGroupsApi.SetMetricGroupLabelsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setMetricGroupLabelsRequest** | [**SetMetricGroupLabelsRequest**](SetMetricGroupLabelsRequest.md) |  |  |

### Return type

[**MetricGroup**](MetricGroup.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The metric group with its new labels. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setmetricgroupmappings"></a>
# **SetMetricGroupMappings**
> List&lt;MetricGroupMapping&gt; SetMetricGroupMappings (SetMetricGroupMappingsRequest setMetricGroupMappingsRequest)

Map metrics into metric groups

Maps each `metric_id` into its `metric_group` (by `id` or `name`). A metric may belong to several groups; existing mappings are kept and reported with `changed: false`, so calling this again is a no-op.  Every metric must be an active metric on a line of the group's organization that you can write to, and a metric that has a unit must have one whose kind matches the group's `unit_kind_of_quantity`. The whole request is checked before anything is written, then applied in one transaction: either every mapping is made or none is. At most 500 mappings per request.  Requires an organization admin token. 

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
    public class SetMetricGroupMappingsExample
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
            var apiInstance = new MetricGroupsApi(httpClient, config, httpClientHandler);
            var setMetricGroupMappingsRequest = new SetMetricGroupMappingsRequest(); // SetMetricGroupMappingsRequest | 

            try
            {
                // Map metrics into metric groups
                List<MetricGroupMapping> result = apiInstance.SetMetricGroupMappings(setMetricGroupMappingsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling MetricGroupsApi.SetMetricGroupMappings: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetMetricGroupMappingsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Map metrics into metric groups
    ApiResponse<List<MetricGroupMapping>> response = apiInstance.SetMetricGroupMappingsWithHttpInfo(setMetricGroupMappingsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling MetricGroupsApi.SetMetricGroupMappingsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setMetricGroupMappingsRequest** | [**SetMetricGroupMappingsRequest**](SetMetricGroupMappingsRequest.md) |  |  |

### Return type

[**List&lt;MetricGroupMapping&gt;**](MetricGroupMapping.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | One result per requested mapping, in request order. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

