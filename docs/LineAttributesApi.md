# Oden.Api.LineAttributesApi

All URIs are relative to *https://api.oden.app*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**DeleteAttributeType**](LineAttributesApi.md#deleteattributetype) | **POST** /v2/attribute_type/delete | Delete a line attribute type |
| [**DeleteLineAttributes**](LineAttributesApi.md#deletelineattributes) | **POST** /v2/line_attributes/delete | Remove attribute values from a line |
| [**SearchAttributeTypes**](LineAttributesApi.md#searchattributetypes) | **POST** /v2/attribute_type/search | Search line attribute types |
| [**SearchLineAttributes**](LineAttributesApi.md#searchlineattributes) | **POST** /v2/line_attributes/search | Get the attribute values set on lines |
| [**SearchLinesByAttribute**](LineAttributesApi.md#searchlinesbyattribute) | **POST** /v2/line/search_by_attributes | Find lines by attribute value |
| [**SetAttributeType**](LineAttributesApi.md#setattributetype) | **POST** /v2/attribute_type/set | Create or update a line attribute type |
| [**SetLineAttributes**](LineAttributesApi.md#setlineattributes) | **POST** /v2/line_attributes/set | Set attribute values on a line |

<a id="deleteattributetype"></a>
# **DeleteAttributeType**
> AttributeType DeleteAttributeType (AttributeType attributeType)

Delete a line attribute type

Deletes a line attribute type identified by `id` or by `name` (`id` wins when both are sent). Its values are deleted with it, and every line tagged with one of them loses that tag. Returns the type as it was before deletion. Deleting a type that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 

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
    public class DeleteAttributeTypeExample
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
            var apiInstance = new LineAttributesApi(httpClient, config, httpClientHandler);
            var attributeType = new AttributeType(); // AttributeType | 

            try
            {
                // Delete a line attribute type
                AttributeType result = apiInstance.DeleteAttributeType(attributeType);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LineAttributesApi.DeleteAttributeType: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteAttributeTypeWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a line attribute type
    ApiResponse<AttributeType> response = apiInstance.DeleteAttributeTypeWithHttpInfo(attributeType);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LineAttributesApi.DeleteAttributeTypeWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **attributeType** | [**AttributeType**](AttributeType.md) |  |  |

### Return type

[**AttributeType**](AttributeType.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The deleted attribute type. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deletelineattributes"></a>
# **DeleteLineAttributes**
> SearchLineAttributes200ResponseInner DeleteLineAttributes (DeleteLineAttributesRequest deleteLineAttributesRequest)

Remove attribute values from a line

Removes the listed attribute values from one `line` (required; by `id`, or `name` plus `factory`). `attributes` is required and needs at least one entry, each an attribute type (by `id` or `name`) and a `value` that type allows. Removing a value the line does not carry is a no-op, so the call is idempotent. The attribute types and their values are not changed. Returns the line's complete attribute set after the change.  Requires an organization admin token and write permission on the line. 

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
    public class DeleteLineAttributesExample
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
            var apiInstance = new LineAttributesApi(httpClient, config, httpClientHandler);
            var deleteLineAttributesRequest = new DeleteLineAttributesRequest(); // DeleteLineAttributesRequest | 

            try
            {
                // Remove attribute values from a line
                SearchLineAttributes200ResponseInner result = apiInstance.DeleteLineAttributes(deleteLineAttributesRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LineAttributesApi.DeleteLineAttributes: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteLineAttributesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Remove attribute values from a line
    ApiResponse<SearchLineAttributes200ResponseInner> response = apiInstance.DeleteLineAttributesWithHttpInfo(deleteLineAttributesRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LineAttributesApi.DeleteLineAttributesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **deleteLineAttributesRequest** | [**DeleteLineAttributesRequest**](DeleteLineAttributesRequest.md) |  |  |

### Return type

[**SearchLineAttributes200ResponseInner**](SearchLineAttributes200ResponseInner.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The line&#39;s attributes after the change. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchattributetypes"></a>
# **SearchAttributeTypes**
> List&lt;AttributeType&gt; SearchAttributeTypes (SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine)

Search line attribute types

Lists the line attribute types defined for your organization, each with the values it allows. A line attribute type (for example \"Process Type\" with values \"Extrusion\" and \"Molding\") classifies lines; use `set_line_attributes` to tag a line with one of its values and `search_lines_by_attribute` to find lines by value.  Filter by `id` or exact `name`; send `{}` to list every type. The result is always an array, empty when nothing matches. Sorted by name.  Line attribute types are not product attributes: for those use `search_product_attributes`. 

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
    public class SearchAttributeTypesExample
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
            var apiInstance = new LineAttributesApi(httpClient, config, httpClientHandler);
            var setCalculatedMetricRequestMachine = new SetCalculatedMetricRequestMachine(); // SetCalculatedMetricRequestMachine | 

            try
            {
                // Search line attribute types
                List<AttributeType> result = apiInstance.SearchAttributeTypes(setCalculatedMetricRequestMachine);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LineAttributesApi.SearchAttributeTypes: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchAttributeTypesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search line attribute types
    ApiResponse<List<AttributeType>> response = apiInstance.SearchAttributeTypesWithHttpInfo(setCalculatedMetricRequestMachine);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LineAttributesApi.SearchAttributeTypesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setCalculatedMetricRequestMachine** | [**SetCalculatedMetricRequestMachine**](SetCalculatedMetricRequestMachine.md) |  |  |

### Return type

[**List&lt;AttributeType&gt;**](AttributeType.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching attribute types. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchlineattributes"></a>
# **SearchLineAttributes**
> List&lt;SearchLineAttributes200ResponseInner&gt; SearchLineAttributes (SearchLineAttributesRequest searchLineAttributesRequest)

Get the attribute values set on lines

Returns the attribute values currently set on each of the given `lines` (required, at least one). Identify each line by `id`, or by `name` plus `factory`, as in `search_lines`; each entry must resolve to exactly one line. Returns one entry per line, in request order, with an empty `attributes` list for a line that has none. Requires read permission on every line. 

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
    public class SearchLineAttributesExample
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
            var apiInstance = new LineAttributesApi(httpClient, config, httpClientHandler);
            var searchLineAttributesRequest = new SearchLineAttributesRequest(); // SearchLineAttributesRequest | 

            try
            {
                // Get the attribute values set on lines
                List<SearchLineAttributes200ResponseInner> result = apiInstance.SearchLineAttributes(searchLineAttributesRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LineAttributesApi.SearchLineAttributes: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchLineAttributesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get the attribute values set on lines
    ApiResponse<List<SearchLineAttributes200ResponseInner>> response = apiInstance.SearchLineAttributesWithHttpInfo(searchLineAttributesRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LineAttributesApi.SearchLineAttributesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchLineAttributesRequest** | [**SearchLineAttributesRequest**](SearchLineAttributesRequest.md) |  |  |

### Return type

[**List&lt;SearchLineAttributes200ResponseInner&gt;**](SearchLineAttributes200ResponseInner.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The attributes of each requested line. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchlinesbyattribute"></a>
# **SearchLinesByAttribute**
> List&lt;Line&gt; SearchLinesByAttribute (SearchLinesByAttributeRequest searchLinesByAttributeRequest)

Find lines by attribute value

Returns the visible lines of your organization whose attribute values match `conditions` (required, at least one). Each condition names an attribute type (by `id` or `name`), a `value` that type allows, and an `operator`: `equal` (default, the line carries the value) or `not_equal` (it does not). `combiner` joins the conditions: `and` (default, every condition holds) or `or` (at least one holds).  Lines you cannot read are left out. Returns an empty array when nothing matches; an unknown attribute type is 404 and a value the type does not allow is 400. Sorted by line name. 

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
    public class SearchLinesByAttributeExample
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
            var apiInstance = new LineAttributesApi(httpClient, config, httpClientHandler);
            var searchLinesByAttributeRequest = new SearchLinesByAttributeRequest(); // SearchLinesByAttributeRequest | 

            try
            {
                // Find lines by attribute value
                List<Line> result = apiInstance.SearchLinesByAttribute(searchLinesByAttributeRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LineAttributesApi.SearchLinesByAttribute: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchLinesByAttributeWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Find lines by attribute value
    ApiResponse<List<Line>> response = apiInstance.SearchLinesByAttributeWithHttpInfo(searchLinesByAttributeRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LineAttributesApi.SearchLinesByAttributeWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchLinesByAttributeRequest** | [**SearchLinesByAttributeRequest**](SearchLinesByAttributeRequest.md) |  |  |

### Return type

[**List&lt;Line&gt;**](Line.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching lines. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setattributetype"></a>
# **SetAttributeType**
> AttributeType SetAttributeType (AttributeType attributeType)

Create or update a line attribute type

**Create** (no `id`): `name` is required; `values` is the optional list of allowed values. Creating a type whose `name` already exists in your organization returns the existing type unchanged when `values` is omitted or lists exactly the same values (so a retry is safe), and 409 otherwise; update it by `id` instead.  **Update** (with `id`): `name` renames the type (409 if another type already has that name). `values`, when present, is the complete new list of allowed values: values not in it are removed, and every line tagged with a removed value loses that tag. Omit `values` to keep them unchanged. `values: []` is rejected; delete the type instead. Values are case-sensitive and must be unique and non-empty.  Requires an organization admin token. 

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
    public class SetAttributeTypeExample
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
            var apiInstance = new LineAttributesApi(httpClient, config, httpClientHandler);
            var attributeType = new AttributeType(); // AttributeType | 

            try
            {
                // Create or update a line attribute type
                AttributeType result = apiInstance.SetAttributeType(attributeType);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LineAttributesApi.SetAttributeType: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetAttributeTypeWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create or update a line attribute type
    ApiResponse<AttributeType> response = apiInstance.SetAttributeTypeWithHttpInfo(attributeType);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LineAttributesApi.SetAttributeTypeWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **attributeType** | [**AttributeType**](AttributeType.md) |  |  |

### Return type

[**AttributeType**](AttributeType.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The attribute type after set. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setlineattributes"></a>
# **SetLineAttributes**
> SearchLineAttributes200ResponseInner SetLineAttributes (SetLineAttributesRequest setLineAttributesRequest)

Set attribute values on a line

Sets attribute values on one `line` (required; by `id`, or `name` plus `factory`). Each entry of `attributes` names an attribute type (by `id` or `name`) of the line's organization and one of that type's allowed `values`; the type and value must already exist (create them with `set_attribute_type`). A line may carry several values of the same type.  `mode` decides what happens to values already on the line: - `replace_types` (default): for each attribute type mentioned in   `attributes`, the line's values of that type become exactly the ones sent;   values of types not mentioned are kept. Setting \"Process Type\" does not drop   an existing \"Region\". - `replace_all`: `attributes` is the line's complete new set; every current   value not in it is removed. `attributes: []` clears the line. - `add`: the values are added; nothing is removed.  Every mode is idempotent. Unknown or other-organization attribute types are 404, values a type does not allow are 400 (the error lists the allowed values), and nothing is written in either case. Returns the line's complete attribute set after the change.  Requires an organization admin token and write permission on the line. 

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
    public class SetLineAttributesExample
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
            var apiInstance = new LineAttributesApi(httpClient, config, httpClientHandler);
            var setLineAttributesRequest = new SetLineAttributesRequest(); // SetLineAttributesRequest | 

            try
            {
                // Set attribute values on a line
                SearchLineAttributes200ResponseInner result = apiInstance.SetLineAttributes(setLineAttributesRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LineAttributesApi.SetLineAttributes: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetLineAttributesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Set attribute values on a line
    ApiResponse<SearchLineAttributes200ResponseInner> response = apiInstance.SetLineAttributesWithHttpInfo(setLineAttributesRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LineAttributesApi.SetLineAttributesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setLineAttributesRequest** | [**SetLineAttributesRequest**](SetLineAttributesRequest.md) |  |  |

### Return type

[**SearchLineAttributes200ResponseInner**](SearchLineAttributes200ResponseInner.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The line&#39;s attributes after the change. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | A {match: \&quot;unique\&quot;} was requested, but multiple entities matched the search parameters.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

