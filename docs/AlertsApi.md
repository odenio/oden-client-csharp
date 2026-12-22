# Oden.Api.AlertsApi

All URIs are relative to *https://api.oden.app*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**DisableAlert**](AlertsApi.md#disablealert) | **POST** /v2/alert/disable | Disable a threshold alert |
| [**SearchAlerts**](AlertsApi.md#searchalerts) | **POST** /v2/alert/search | Search threshold alerts |
| [**SetAlert**](AlertsApi.md#setalert) | **POST** /v2/alert/set | Create or update a threshold alert |

<a id="disablealert"></a>
# **DisableAlert**
> Alert DisableAlert (SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)

Disable a threshold alert

Stops an alert from firing by setting `active: false`. Alerts cannot be deleted: a disabled alert keeps its definition, lines and subscribers, still appears in `search_alerts`, and comes back with `set_alert` and `active: true`. Disabling an alert that is already disabled returns it unchanged.  Requires an organization admin token, plus write permission on a target alert's lines. A state-duration alert's lines cannot be read yet, so disabling one checks only the organization admin role. 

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
    public class DisableAlertExample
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
            var apiInstance = new AlertsApi(httpClient, config, httpClientHandler);
            var searchUnmappedTagsRequestDevicesInner = new SearchUnmappedTagsRequestDevicesInner(); // SearchUnmappedTagsRequestDevicesInner | 

            try
            {
                // Disable a threshold alert
                Alert result = apiInstance.DisableAlert(searchUnmappedTagsRequestDevicesInner);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AlertsApi.DisableAlert: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DisableAlertWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Disable a threshold alert
    ApiResponse<Alert> response = apiInstance.DisableAlertWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AlertsApi.DisableAlertWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchUnmappedTagsRequestDevicesInner** | [**SearchUnmappedTagsRequestDevicesInner**](SearchUnmappedTagsRequestDevicesInner.md) |  |  |

### Return type

[**Alert**](Alert.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The alert after it was disabled. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchalerts"></a>
# **SearchAlerts**
> List&lt;Alert&gt; SearchAlerts (SearchAlertsRequest searchAlertsRequest)

Search threshold alerts

Returns your organization's threshold alerts (the platform's \"Manage Organization - Alerts\"), optionally filtered by `id`, exact `name`, `kind`, or `active`. Omit every filter to list all alerts, enabled and disabled.  There are two kinds: - `target`: fires when a metric group's value on a line stays past a   limit derived from the running product's target for at least   `duration_seconds`, while the line is in `category`. The limit is   `usl * scale + offset` for `bound: upper` and `lsl * scale + offset`   for `bound: lower`. - `state_duration`: fires when a line stays in `category` (and, if set,   the state reason `reason_name`) for at least `duration_seconds`.  Each alert lists its email `subscriptions`. `lines` is listed for target alerts. It is omitted for state-duration alerts because the platform cannot list their lines yet.  Any user in the organization may search. Target alerts on lines you cannot read are left out. 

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
    public class SearchAlertsExample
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
            var apiInstance = new AlertsApi(httpClient, config, httpClientHandler);
            var searchAlertsRequest = new SearchAlertsRequest(); // SearchAlertsRequest | 

            try
            {
                // Search threshold alerts
                List<Alert> result = apiInstance.SearchAlerts(searchAlertsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AlertsApi.SearchAlerts: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchAlertsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search threshold alerts
    ApiResponse<List<Alert>> response = apiInstance.SearchAlertsWithHttpInfo(searchAlertsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AlertsApi.SearchAlertsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchAlertsRequest** | [**SearchAlertsRequest**](SearchAlertsRequest.md) |  |  |

### Return type

[**List&lt;Alert&gt;**](Alert.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching alerts. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setalert"></a>
# **SetAlert**
> Alert SetAlert (SetAlertRequest setAlertRequest)

Create or update a threshold alert

**Create** (no `id`): `kind`, `name`, `category`, `duration_seconds` and at least one entry in `lines` are required. Target alerts also need `metric_group` and `bound`. `scale` defaults to 1, `offset` to 0, and `active` to true. A name that another alert of your organization already uses is a 409, so a retried create does not make a duplicate.  **Update** (with `id`): fields you omit keep their current value. `kind` cannot change. Send `reason_name: \"\"` to clear a state-duration alert's reason.  `lines` and `subscriptions.emails` **add to** what the alert already has. Lines and subscribers cannot be removed through this API. To stop an alert, call `disable_alert` (or send `active: false`). Re-sending a line or email that is already attached is a no-op. `auto_snooze_seconds` and `once_per_violation` apply to every email in this request's `subscriptions.emails`. A new subscriber without them gets 1800 seconds and true.  References: - `lines`: each by `id`, by `name` plus `factory`, or by `secondary_name`. - `metric_group`: by `id` or `name`. - `category`: by `id` or `name`. It can be one of your organization's   categories or a built-in one. - `reason_name` (state-duration only): must be a state reason under   `category` on at least one line in this request's `lines`. It is   checked whenever `reason_name` or `category` is sent, so include a   line that defines the reason in those updates.  Everything referenced must belong to your organization. You also need write permission on every line in `lines` and, for a target alert being updated, on the lines it already has. A state-duration alert's existing lines cannot be read yet, so an update to one checks only the lines in the request.  Requires an organization admin token. A token not associated with an organization gets a 403. 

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
    public class SetAlertExample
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
            var apiInstance = new AlertsApi(httpClient, config, httpClientHandler);
            var setAlertRequest = new SetAlertRequest(); // SetAlertRequest | 

            try
            {
                // Create or update a threshold alert
                Alert result = apiInstance.SetAlert(setAlertRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AlertsApi.SetAlert: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetAlertWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create or update a threshold alert
    ApiResponse<Alert> response = apiInstance.SetAlertWithHttpInfo(setAlertRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AlertsApi.SetAlertWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setAlertRequest** | [**SetAlertRequest**](SetAlertRequest.md) |  |  |

### Return type

[**Alert**](Alert.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The alert after set. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

