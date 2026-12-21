# Oden.Api.ProcessAIApi

All URIs are relative to *https://api.oden.app*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**GetProcessAiConfig**](ProcessAIApi.md#getprocessaiconfig) | **POST** /v2/process_ai_config/search | Get the Process AI config for a line |
| [**SearchProcessAiConfigRevisions**](ProcessAIApi.md#searchprocessaiconfigrevisions) | **POST** /v2/process_ai_config_revisions/search | List revisions of a line&#39;s Process AI config |
| [**SetProcessAiConfig**](ProcessAIApi.md#setprocessaiconfig) | **POST** /v2/process_ai_config/set | Save and publish a line&#39;s Process AI config |

<a id="getprocessaiconfig"></a>
# **GetProcessAiConfig**
> ProcessAIConfig GetProcessAiConfig (GetProcessAiConfigRequest getProcessAiConfigRequest)

Get the Process AI config for a line

Returns the current (latest revision) Process AI configuration for one line. Identify the line by `id`, or by `name` plus `factory`.  `config` is the full configuration document the Platform UI edits: `stages[]` (each with `stageId`, `stageName`, `stageStatusOQL`, `processMetrics[]`, `recommendation`, `stablePeriods`, `currentConditions`), `monitorValues[]`, `footerValues[]`, `variables[]`, `valueCapture`, `version` and `description`.  `revision` is the number to pass back to `set_process_ai_config` for optimistic concurrency. A line that only has a legacy (v1) config is returned converted to the stage-based format, with no `revision` or `frontend_config_id`; saving it creates the first stage-based revision.  Returns 404 when the line does not exist, belongs to another organization, or has no Process AI config. Requires read permission on the line. 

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
    public class GetProcessAiConfigExample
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
            var apiInstance = new ProcessAIApi(httpClient, config, httpClientHandler);
            var getProcessAiConfigRequest = new GetProcessAiConfigRequest(); // GetProcessAiConfigRequest | 

            try
            {
                // Get the Process AI config for a line
                ProcessAIConfig result = apiInstance.GetProcessAiConfig(getProcessAiConfigRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProcessAIApi.GetProcessAiConfig: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetProcessAiConfigWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get the Process AI config for a line
    ApiResponse<ProcessAIConfig> response = apiInstance.GetProcessAiConfigWithHttpInfo(getProcessAiConfigRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProcessAIApi.GetProcessAiConfigWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **getProcessAiConfigRequest** | [**GetProcessAiConfigRequest**](GetProcessAiConfigRequest.md) |  |  |

### Return type

[**ProcessAIConfig**](ProcessAIConfig.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The current Process AI config for the line. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchprocessaiconfigrevisions"></a>
# **SearchProcessAiConfigRevisions**
> List&lt;ProcessAIConfig&gt; SearchProcessAiConfigRevisions (SearchProcessAiConfigRevisionsRequest searchProcessAiConfigRevisionsRequest)

List revisions of a line's Process AI config

Returns the revision history of a line's stage-based Process AI config, newest first, including the full `config` of each revision, when it became active (`valid_from`), when it was superseded (`valid_to`, absent for the current revision) and who saved it.  `limit` caps how many revisions are returned (default 10, maximum 50). To roll back, pass an older revision's `config` to `set_process_ai_config` with the current `revision`.  Returns 404 when the line does not exist or belongs to another organization, and an empty list when the line has no stage-based config. Requires read permission on the line. 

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
    public class SearchProcessAiConfigRevisionsExample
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
            var apiInstance = new ProcessAIApi(httpClient, config, httpClientHandler);
            var searchProcessAiConfigRevisionsRequest = new SearchProcessAiConfigRevisionsRequest(); // SearchProcessAiConfigRevisionsRequest | 

            try
            {
                // List revisions of a line's Process AI config
                List<ProcessAIConfig> result = apiInstance.SearchProcessAiConfigRevisions(searchProcessAiConfigRevisionsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProcessAIApi.SearchProcessAiConfigRevisions: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchProcessAiConfigRevisionsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List revisions of a line's Process AI config
    ApiResponse<List<ProcessAIConfig>> response = apiInstance.SearchProcessAiConfigRevisionsWithHttpInfo(searchProcessAiConfigRevisionsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProcessAIApi.SearchProcessAiConfigRevisionsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchProcessAiConfigRevisionsRequest** | [**SearchProcessAiConfigRevisionsRequest**](SearchProcessAiConfigRevisionsRequest.md) |  |  |

### Return type

[**List&lt;ProcessAIConfig&gt;**](ProcessAIConfig.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Revisions of the line&#39;s Process AI config, newest first. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setprocessaiconfig"></a>
# **SetProcessAiConfig**
> ProcessAIConfig SetProcessAiConfig (SetProcessAiConfigRequest setProcessAiConfigRequest)

Save and publish a line's Process AI config

Replaces the whole Process AI config of a line with `config` and publishes it, exactly as Save + Publish in the Platform UI does. Read the current config with `get_process_ai_config`, edit it, and send the full document back; fields you leave out of `config` are not kept. `config` must be a JSON object; only the parts the save acts on (`stages`, `processMetrics[].metricGroupId`, `stageStatusOQL`, `variables`) are validated.  Creates the line's config if it has none, otherwise writes a new revision. Pass the `revision` you read to fail with 409 instead of overwriting a newer save; omit it to write unconditionally (and when the line has no config yet).  Saving also, in one transaction: - ensures the `process_ai_active_recommendation` and `Operator Session`   custom interval types exist with an AUTO workflow on the line; - for every distinct `processMetrics[].metricGroupId`, upserts a   recommendation metric (`<metric name>-rec`) on the line, a   recommendation metric group and the mapping between them; - when stage status intervals are enabled for the organization,   creates or updates the scheduled query behind each stage's   `stageStatusOQL` (writing `intervalTypeId`, `customIntervalTypeId`,   `intervalTypeName` and `scheduledQueryId` back into the stage) and   disables managed stage status queries for the line that no stage   references any more.  Every `metricGroupId` and `scheduledQueryId` must belong to the line's organization (404 otherwise). Requires write permission on the line; creating, updating or disabling stage status scheduled queries also requires an organization admin token. 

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
    public class SetProcessAiConfigExample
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
            var apiInstance = new ProcessAIApi(httpClient, config, httpClientHandler);
            var setProcessAiConfigRequest = new SetProcessAiConfigRequest(); // SetProcessAiConfigRequest | 

            try
            {
                // Save and publish a line's Process AI config
                ProcessAIConfig result = apiInstance.SetProcessAiConfig(setProcessAiConfigRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProcessAIApi.SetProcessAiConfig: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetProcessAiConfigWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Save and publish a line's Process AI config
    ApiResponse<ProcessAIConfig> response = apiInstance.SetProcessAiConfigWithHttpInfo(setProcessAiConfigRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProcessAIApi.SetProcessAiConfigWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setProcessAiConfigRequest** | [**SetProcessAiConfigRequest**](SetProcessAiConfigRequest.md) |  |  |

### Return type

[**ProcessAIConfig**](ProcessAIConfig.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The saved Process AI config. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

