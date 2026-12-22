# Oden.Api.ActionSchemasApi

All URIs are relative to *https://api.oden.app*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**DeleteActionSchema**](ActionSchemasApi.md#deleteactionschema) | **POST** /v2/action_schema/delete | Delete an action schema |
| [**RestoreActionSchemaRevision**](ActionSchemasApi.md#restoreactionschemarevision) | **POST** /v2/action_schema_revision/restore | Restore an action schema to an earlier revision |
| [**SearchActionSchemaRevisions**](ActionSchemasApi.md#searchactionschemarevisions) | **POST** /v2/action_schema_revision/search | List an action schema&#39;s revisions |
| [**SearchActionSchemas**](ActionSchemasApi.md#searchactionschemas) | **POST** /v2/action_schema/search | Search action schemas |
| [**SetActionSchema**](ActionSchemasApi.md#setactionschema) | **POST** /v2/action_schema/set | Create or update an action schema |

<a id="deleteactionschema"></a>
# **DeleteActionSchema**
> ActionSchema DeleteActionSchema (SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)

Delete an action schema

Deletes an action schema by `id` (required) and returns it as it was before deletion. Page Builder buttons that reference it stop working; nothing checks for them first. The revision history is kept and `search_action_schema_revisions` still lists it. Deleting an already deleted schema, or another organization's schema, is a 404.  Requires an organization admin token. 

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
    public class DeleteActionSchemaExample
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
            var apiInstance = new ActionSchemasApi(httpClient, config, httpClientHandler);
            var searchUnmappedTagsRequestDevicesInner = new SearchUnmappedTagsRequestDevicesInner(); // SearchUnmappedTagsRequestDevicesInner | 

            try
            {
                // Delete an action schema
                ActionSchema result = apiInstance.DeleteActionSchema(searchUnmappedTagsRequestDevicesInner);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ActionSchemasApi.DeleteActionSchema: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteActionSchemaWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete an action schema
    ApiResponse<ActionSchema> response = apiInstance.DeleteActionSchemaWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ActionSchemasApi.DeleteActionSchemaWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchUnmappedTagsRequestDevicesInner** | [**SearchUnmappedTagsRequestDevicesInner**](SearchUnmappedTagsRequestDevicesInner.md) |  |  |

### Return type

[**ActionSchema**](ActionSchema.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The action schema as it was before deletion. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="restoreactionschemarevision"></a>
# **RestoreActionSchemaRevision**
> ActionSchema RestoreActionSchemaRevision (RestoreActionSchemaRevisionRequest restoreActionSchemaRevisionRequest)

Restore an action schema to an earlier revision

Writes the `name`, `inputs`, `form_schema`, `ui_schema` and `write_template` of revision `revision` of schema `id` as a new revision, and returns the schema after the restore. Earlier revisions are untouched, so a restore can itself be undone. Both `id` and `revision` are required.  A deleted schema cannot be restored (400); create a new one with `set_action_schema` from the revision's content instead. If the restored `name` is now used by another schema of your organization, the restore is a 409.  Requires an organization admin token. Another organization's schema, or a revision that does not exist, is a 404. 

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
    public class RestoreActionSchemaRevisionExample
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
            var apiInstance = new ActionSchemasApi(httpClient, config, httpClientHandler);
            var restoreActionSchemaRevisionRequest = new RestoreActionSchemaRevisionRequest(); // RestoreActionSchemaRevisionRequest | 

            try
            {
                // Restore an action schema to an earlier revision
                ActionSchema result = apiInstance.RestoreActionSchemaRevision(restoreActionSchemaRevisionRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ActionSchemasApi.RestoreActionSchemaRevision: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the RestoreActionSchemaRevisionWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Restore an action schema to an earlier revision
    ApiResponse<ActionSchema> response = apiInstance.RestoreActionSchemaRevisionWithHttpInfo(restoreActionSchemaRevisionRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ActionSchemasApi.RestoreActionSchemaRevisionWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **restoreActionSchemaRevisionRequest** | [**RestoreActionSchemaRevisionRequest**](RestoreActionSchemaRevisionRequest.md) |  |  |

### Return type

[**ActionSchema**](ActionSchema.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The action schema after the restore. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchactionschemarevisions"></a>
# **SearchActionSchemaRevisions**
> List&lt;ActionSchemaRevision&gt; SearchActionSchemaRevisions (SearchOqlMacroRevisionsRequest searchOqlMacroRevisionsRequest)

List an action schema's revisions

Returns the revision history of one action schema (`id` required), newest first, including deleted schemas. Each revision carries the schema's full content at that point, when it was in effect (`valid_from`/`valid_to`; `valid_to` is absent on the current revision) and who wrote it. When the newest revision has a `valid_to`, the schema has been deleted. Revisions are numbered from 0. `limit` caps how many are returned (default 20, maximum 200).  Use a `revision` number with `restore_action_schema_revision` to roll back.  Any user of the organization may list revisions; another organization's schema is a 404. 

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
    public class SearchActionSchemaRevisionsExample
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
            var apiInstance = new ActionSchemasApi(httpClient, config, httpClientHandler);
            var searchOqlMacroRevisionsRequest = new SearchOqlMacroRevisionsRequest(); // SearchOqlMacroRevisionsRequest | 

            try
            {
                // List an action schema's revisions
                List<ActionSchemaRevision> result = apiInstance.SearchActionSchemaRevisions(searchOqlMacroRevisionsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ActionSchemasApi.SearchActionSchemaRevisions: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchActionSchemaRevisionsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List an action schema's revisions
    ApiResponse<List<ActionSchemaRevision>> response = apiInstance.SearchActionSchemaRevisionsWithHttpInfo(searchOqlMacroRevisionsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ActionSchemasApi.SearchActionSchemaRevisionsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchOqlMacroRevisionsRequest** | [**SearchOqlMacroRevisionsRequest**](SearchOqlMacroRevisionsRequest.md) |  |  |

### Return type

[**List&lt;ActionSchemaRevision&gt;**](ActionSchemaRevision.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The schema&#39;s revisions, newest first. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchactionschemas"></a>
# **SearchActionSchemas**
> List&lt;ActionSchema&gt; SearchActionSchemas (SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine)

Search action schemas

Lists your organization's action schemas. Filter by exact `id` or exact `name`; omit both to list every schema. Filters combine with AND. No match returns an empty list. Results are sorted by name.  An action schema defines the form an operator fills in from a Page Builder `button` component (which references it as `actionSchemaId`) and what the submission writes: - `inputs`: runtime context the schema needs, an object mapping a key to   `{\"type\": \"string\" | \"number\" | \"options\", \"required\": <bool>}`. - `form_schema`: a JSON Schema (draft-07) for the form fields. A field can   take its choices from an input with `\"x-options\": \"{{inputs.<key>}}\"`. - `ui_schema`: a react-jsonschema-form UI schema for those fields. - `write_template`: what a submission writes, with `{{formData.<field>}}`   and `{{now}}` expressions. `{}` is \"spread mode\": all form data is   written under the schema's `name` with a `Responded At` timestamp.  Any user of the organization may search. 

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
    public class SearchActionSchemasExample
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
            var apiInstance = new ActionSchemasApi(httpClient, config, httpClientHandler);
            var setCalculatedMetricRequestMachine = new SetCalculatedMetricRequestMachine(); // SetCalculatedMetricRequestMachine | 

            try
            {
                // Search action schemas
                List<ActionSchema> result = apiInstance.SearchActionSchemas(setCalculatedMetricRequestMachine);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ActionSchemasApi.SearchActionSchemas: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchActionSchemasWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search action schemas
    ApiResponse<List<ActionSchema>> response = apiInstance.SearchActionSchemasWithHttpInfo(setCalculatedMetricRequestMachine);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ActionSchemasApi.SearchActionSchemasWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setCalculatedMetricRequestMachine** | [**SetCalculatedMetricRequestMachine**](SetCalculatedMetricRequestMachine.md) |  |  |

### Return type

[**List&lt;ActionSchema&gt;**](ActionSchema.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching action schemas. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setactionschema"></a>
# **SetActionSchema**
> ActionSchema SetActionSchema (SetActionSchemaRequest setActionSchemaRequest)

Create or update an action schema

**Create** (no `id`): `name` is required; `inputs`, `form_schema`, `ui_schema` and `write_template` default to `{}`. The schema is created in your organization. A name already used by another of your organization's schemas is a 409; update that schema by `id` instead. Create is not idempotent: repeating it after a success returns 409.  **Update** (with `id`): fields you omit (or send as `null`) keep their current value; send `{}` to clear one. Every update writes a new revision (see `search_action_schema_revisions`). Pass `expected_revision` (the `revision` from `search_action_schemas`) to fail with a 409 instead of overwriting a change someone else made since you read it. Another organization's schema, and a deleted one, is a 404.  `inputs`, `form_schema`, `ui_schema` and `write_template` must each be a JSON object (a string holding a JSON object is also accepted). Each value of `inputs` must be `{\"type\": \"string\" | \"number\" | \"options\", \"required\": true | false}`. Template expressions are not checked. See `search_action_schemas` for what each field means.  Requires an organization admin token. 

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
    public class SetActionSchemaExample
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
            var apiInstance = new ActionSchemasApi(httpClient, config, httpClientHandler);
            var setActionSchemaRequest = new SetActionSchemaRequest(); // SetActionSchemaRequest | 

            try
            {
                // Create or update an action schema
                ActionSchema result = apiInstance.SetActionSchema(setActionSchemaRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ActionSchemasApi.SetActionSchema: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetActionSchemaWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create or update an action schema
    ApiResponse<ActionSchema> response = apiInstance.SetActionSchemaWithHttpInfo(setActionSchemaRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ActionSchemasApi.SetActionSchemaWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setActionSchemaRequest** | [**SetActionSchemaRequest**](SetActionSchemaRequest.md) |  |  |

### Return type

[**ActionSchema**](ActionSchema.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The action schema after set. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

