# Oden.Api.ShiftsApi

All URIs are relative to *https://api.oden.app*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**DeleteShiftGroup**](ShiftsApi.md#deleteshiftgroup) | **POST** /v2/shift_group/delete | Delete a shift group and its shifts |
| [**SearchShiftGroups**](ShiftsApi.md#searchshiftgroups) | **POST** /v2/shift_group/search | Search shift groups by id, line, or factory |
| [**SetShiftGroup**](ShiftsApi.md#setshiftgroup) | **POST** /v2/shift_group/set | Create or update a shift group, its lines, and its shifts |

<a id="deleteshiftgroup"></a>
# **DeleteShiftGroup**
> DeleteShiftGroup200Response DeleteShiftGroup (DeleteShiftGroupRequest deleteShiftGroupRequest)

Delete a shift group and its shifts

Permanently deletes the shift group with `id`, together with its shifts. Its lines no longer have those shifts. Not reversible; find the id with `search_shift_groups`.  Requires an organization admin token and write access to the group's factory and lines. 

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
    public class DeleteShiftGroupExample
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
            var apiInstance = new ShiftsApi(httpClient, config, httpClientHandler);
            var deleteShiftGroupRequest = new DeleteShiftGroupRequest(); // DeleteShiftGroupRequest | 

            try
            {
                // Delete a shift group and its shifts
                DeleteShiftGroup200Response result = apiInstance.DeleteShiftGroup(deleteShiftGroupRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ShiftsApi.DeleteShiftGroup: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteShiftGroupWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a shift group and its shifts
    ApiResponse<DeleteShiftGroup200Response> response = apiInstance.DeleteShiftGroupWithHttpInfo(deleteShiftGroupRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ShiftsApi.DeleteShiftGroupWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **deleteShiftGroupRequest** | [**DeleteShiftGroupRequest**](DeleteShiftGroupRequest.md) |  |  |

### Return type

[**DeleteShiftGroup200Response**](DeleteShiftGroup200Response.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The shift group was deleted. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchshiftgroups"></a>
# **SearchShiftGroups**
> List&lt;ShiftGroup&gt; SearchShiftGroups (SearchShiftGroupsRequest searchShiftGroupsRequest)

Search shift groups by id, line, or factory

Returns shift groups with their lines and shifts. A shift group belongs to a factory, lists the lines it applies to and the ISO weekdays it covers (1 = Monday through 7 = Sunday), and contains shifts: named blocks of time with a start hour and minute and a length in minutes, in the factory's `timezone`.  Supply one of: - `id`: one shift group. - `line` (by `id`, or by `name` plus `factory`): the groups assigned   to that line. - `factory` (by `id` or `name`): every group in the factory, including   groups assigned to no lines.  `name` narrows the result to an exact group name. Returns an empty list when nothing matches (an unknown `id` is a 404).  Requires read access to the line, or to the factory. 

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
    public class SearchShiftGroupsExample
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
            var apiInstance = new ShiftsApi(httpClient, config, httpClientHandler);
            var searchShiftGroupsRequest = new SearchShiftGroupsRequest(); // SearchShiftGroupsRequest | 

            try
            {
                // Search shift groups by id, line, or factory
                List<ShiftGroup> result = apiInstance.SearchShiftGroups(searchShiftGroupsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ShiftsApi.SearchShiftGroups: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchShiftGroupsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search shift groups by id, line, or factory
    ApiResponse<List<ShiftGroup>> response = apiInstance.SearchShiftGroupsWithHttpInfo(searchShiftGroupsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ShiftsApi.SearchShiftGroupsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchShiftGroupsRequest** | [**SearchShiftGroupsRequest**](SearchShiftGroupsRequest.md) |  |  |

### Return type

[**List&lt;ShiftGroup&gt;**](ShiftGroup.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching shift groups, ordered by id. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setshiftgroup"></a>
# **SetShiftGroup**
> ShiftGroup SetShiftGroup (ShiftGroup shiftGroup)

Create or update a shift group, its lines, and its shifts

Creates or updates a shift group in a factory, including the lines it applies to and the shifts it contains. Omitted fields keep their current value.  **Which group**: with `id`, that group is updated; `factory` may be omitted, and if given must be the group's factory (a group cannot be moved). Without `id`, `factory` is required and the group is found by `name` in that factory: if one exists it is updated, otherwise a new group is created, which needs `name` and `days`. Repeating a create is therefore safe.  **lines**: when given, replaces the group's lines (an empty list removes them all). Each entry is a line of the group's factory, by `id` or `name`; other line fields are ignored.  **shifts**: when given, is the group's complete list of shifts. An entry with `id`, or with the `name` of an existing shift of the group, updates that shift (its omitted fields are kept); any other entry creates a shift and needs `name`, `start_hour` and `length_minutes`. Existing shifts not in the list are deleted, so `[]` removes them all. Shift names must be unique within the group and at most one shift may be `first_shift`.  `days` are ISO weekdays, 1 = Monday through 7 = Sunday. A line can belong to at most one `primary` group, so a primary group cannot take a line that is already in another primary group (400).  Renaming a group onto the name of another group in the same factory is a 409.  Requires an organization admin token and write access to the factory and to every line the group applies to before or after the change. 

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
    public class SetShiftGroupExample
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
            var apiInstance = new ShiftsApi(httpClient, config, httpClientHandler);
            var shiftGroup = new ShiftGroup(); // ShiftGroup | 

            try
            {
                // Create or update a shift group, its lines, and its shifts
                ShiftGroup result = apiInstance.SetShiftGroup(shiftGroup);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ShiftsApi.SetShiftGroup: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetShiftGroupWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create or update a shift group, its lines, and its shifts
    ApiResponse<ShiftGroup> response = apiInstance.SetShiftGroupWithHttpInfo(shiftGroup);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ShiftsApi.SetShiftGroupWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **shiftGroup** | [**ShiftGroup**](ShiftGroup.md) |  |  |

### Return type

[**ShiftGroup**](ShiftGroup.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The shift group after set. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

