# Oden.Api.PagesApi

All URIs are relative to *https://api.oden.app*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**DeletePage**](PagesApi.md#deletepage) | **POST** /v2/page/delete | Delete a page |
| [**DeletePageComponentTemplate**](PagesApi.md#deletepagecomponenttemplate) | **POST** /v2/page_component_template/delete | Delete a page component template |
| [**GetPage**](PagesApi.md#getpage) | **POST** /v2/page/get | Get a page&#39;s full configuration |
| [**PublishPage**](PagesApi.md#publishpage) | **POST** /v2/page/publish | Publish a page revision |
| [**RestorePageRevision**](PagesApi.md#restorepagerevision) | **POST** /v2/page_revision/restore | Restore an earlier page revision |
| [**SearchPageComponentTemplates**](PagesApi.md#searchpagecomponenttemplates) | **POST** /v2/page_component_template/search | Search page component templates |
| [**SearchPageRevisions**](PagesApi.md#searchpagerevisions) | **POST** /v2/page_revision/search | List a page&#39;s revisions |
| [**SearchPageTemplates**](PagesApi.md#searchpagetemplates) | **POST** /v2/page_template/search | Search page templates |
| [**SearchPages**](PagesApi.md#searchpages) | **POST** /v2/page/search | Search Page Builder pages |
| [**SetPage**](PagesApi.md#setpage) | **POST** /v2/page/set | Create a page, or save a new revision of one |
| [**SetPageComponentTemplate**](PagesApi.md#setpagecomponenttemplate) | **POST** /v2/page_component_template/set | Create or update a page component template |

<a id="deletepage"></a>
# **DeletePage**
> SearchUnmappedTagsRequestDevicesInner DeletePage (SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)

Delete a page

Deletes a page and its components. The history is kept but the page no longer appears in searches and cannot be read or restored through the API. Deleting a page that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 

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
    public class DeletePageExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);
            var searchUnmappedTagsRequestDevicesInner = new SearchUnmappedTagsRequestDevicesInner(); // SearchUnmappedTagsRequestDevicesInner | 

            try
            {
                // Delete a page
                SearchUnmappedTagsRequestDevicesInner result = apiInstance.DeletePage(searchUnmappedTagsRequestDevicesInner);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.DeletePage: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeletePageWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a page
    ApiResponse<SearchUnmappedTagsRequestDevicesInner> response = apiInstance.DeletePageWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.DeletePageWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchUnmappedTagsRequestDevicesInner** | [**SearchUnmappedTagsRequestDevicesInner**](SearchUnmappedTagsRequestDevicesInner.md) |  |  |

### Return type

[**SearchUnmappedTagsRequestDevicesInner**](SearchUnmappedTagsRequestDevicesInner.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The page was deleted. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deletepagecomponenttemplate"></a>
# **DeletePageComponentTemplate**
> SearchUnmappedTagsRequestDevicesInner DeletePageComponentTemplate (SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)

Delete a page component template

Deletes one of your organization's component templates. Pages that copied its components keep them; a `templateLink` to it no longer resolves. Global templates can only be deleted by Oden admins.  Requires an organization admin token. 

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
    public class DeletePageComponentTemplateExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);
            var searchUnmappedTagsRequestDevicesInner = new SearchUnmappedTagsRequestDevicesInner(); // SearchUnmappedTagsRequestDevicesInner | 

            try
            {
                // Delete a page component template
                SearchUnmappedTagsRequestDevicesInner result = apiInstance.DeletePageComponentTemplate(searchUnmappedTagsRequestDevicesInner);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.DeletePageComponentTemplate: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeletePageComponentTemplateWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a page component template
    ApiResponse<SearchUnmappedTagsRequestDevicesInner> response = apiInstance.DeletePageComponentTemplateWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.DeletePageComponentTemplateWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchUnmappedTagsRequestDevicesInner** | [**SearchUnmappedTagsRequestDevicesInner**](SearchUnmappedTagsRequestDevicesInner.md) |  |  |

### Return type

[**SearchUnmappedTagsRequestDevicesInner**](SearchUnmappedTagsRequestDevicesInner.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The template was deleted. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getpage"></a>
# **GetPage**
> Page GetPage (GetPageRequest getPageRequest)

Get a page's full configuration

Returns one page with its component tree, variables and config. Identify the page by `id` or by `url_slug`.  Which revision is returned: - default: the active (published) revision, which is what users see. - `draft: true`: the most recently written revision. This is an   unpublished draft when one has been saved since the last publish,   otherwise it is the active revision. Check `status`. - `revision: N`: that revision from the page's history (see   `search_page_revisions`).  `revision` and `draft` cannot be combined. 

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
    public class GetPageExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);
            var getPageRequest = new GetPageRequest(); // GetPageRequest | 

            try
            {
                // Get a page's full configuration
                Page result = apiInstance.GetPage(getPageRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.GetPage: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetPageWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a page's full configuration
    ApiResponse<Page> response = apiInstance.GetPageWithHttpInfo(getPageRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.GetPageWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **getPageRequest** | [**GetPageRequest**](GetPageRequest.md) |  |  |

### Return type

[**Page**](Page.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The page. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="publishpage"></a>
# **PublishPage**
> Page PublishPage (PublishPageRequest publishPageRequest)

Publish a page revision

Makes a revision the active one users see. Omit `revision` to publish the latest revision (normally the draft saved with `set_page` `as_draft: true`). Publishing the revision that is already active is a no-op that returns the page.  To bring back an older, superseded revision use `restore_page_revision` instead, which copies it into a new revision.  Requires an organization admin token. 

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
    public class PublishPageExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);
            var publishPageRequest = new PublishPageRequest(); // PublishPageRequest | 

            try
            {
                // Publish a page revision
                Page result = apiInstance.PublishPage(publishPageRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.PublishPage: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the PublishPageWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Publish a page revision
    ApiResponse<Page> response = apiInstance.PublishPageWithHttpInfo(publishPageRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.PublishPageWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **publishPageRequest** | [**PublishPageRequest**](PublishPageRequest.md) |  |  |

### Return type

[**Page**](Page.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The active revision after publishing. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="restorepagerevision"></a>
# **RestorePageRevision**
> Page RestorePageRevision (RestorePageRevisionRequest restorePageRevisionRequest)

Restore an earlier page revision

Copies revision `revision` (metadata and component tree) into a new revision of the page. History is kept: the restored content gets the next revision number. Published immediately unless `as_draft: true`. The same dataset and template checks as `set_page` apply.  `expected_revision` works as in `set_page`.  Requires an organization admin token. 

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
    public class RestorePageRevisionExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);
            var restorePageRevisionRequest = new RestorePageRevisionRequest(); // RestorePageRevisionRequest | 

            try
            {
                // Restore an earlier page revision
                Page result = apiInstance.RestorePageRevision(restorePageRevisionRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.RestorePageRevision: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the RestorePageRevisionWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Restore an earlier page revision
    ApiResponse<Page> response = apiInstance.RestorePageRevisionWithHttpInfo(restorePageRevisionRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.RestorePageRevisionWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **restorePageRevisionRequest** | [**RestorePageRevisionRequest**](RestorePageRevisionRequest.md) |  |  |

### Return type

[**Page**](Page.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The new revision holding the restored content. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchpagecomponenttemplates"></a>
# **SearchPageComponentTemplates**
> List&lt;PageComponentTemplate&gt; SearchPageComponentTemplates (SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine)

Search page component templates

Lists the reusable component subtrees available to your organization: its own and Oden's global ones (`global: true`). Filter by `id` or by `name` (case-insensitive substring).  A template's `config` is normally `{\"root_id\": \"...\", \"components\": [{\"id\", \"parent_id\", \"type\", \"parameters\"}]}`. To use one, copy its components into a page with `set_page` (new ids are fine) and optionally set `templateLink: {\"templateId\": \"<id>\"}` in the root component's `parameters`. 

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
    public class SearchPageComponentTemplatesExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);
            var setCalculatedMetricRequestMachine = new SetCalculatedMetricRequestMachine(); // SetCalculatedMetricRequestMachine | 

            try
            {
                // Search page component templates
                List<PageComponentTemplate> result = apiInstance.SearchPageComponentTemplates(setCalculatedMetricRequestMachine);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.SearchPageComponentTemplates: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchPageComponentTemplatesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search page component templates
    ApiResponse<List<PageComponentTemplate>> response = apiInstance.SearchPageComponentTemplatesWithHttpInfo(setCalculatedMetricRequestMachine);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.SearchPageComponentTemplatesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setCalculatedMetricRequestMachine** | [**SetCalculatedMetricRequestMachine**](SetCalculatedMetricRequestMachine.md) |  |  |

### Return type

[**List&lt;PageComponentTemplate&gt;**](PageComponentTemplate.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching component templates. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchpagerevisions"></a>
# **SearchPageRevisions**
> List&lt;PageRevision&gt; SearchPageRevisions (SearchPageRevisionsRequest searchPageRevisionsRequest)

List a page's revisions

Lists a page's revisions, newest first, without their components. Use `get_page` with `revision` to read one in full.  `status` is `active` for the published revision, `draft` for a revision saved as a draft and never published, and `inactive` for a revision that was active earlier and has been superseded. 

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
    public class SearchPageRevisionsExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);
            var searchPageRevisionsRequest = new SearchPageRevisionsRequest(); // SearchPageRevisionsRequest | 

            try
            {
                // List a page's revisions
                List<PageRevision> result = apiInstance.SearchPageRevisions(searchPageRevisionsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.SearchPageRevisions: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchPageRevisionsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List a page's revisions
    ApiResponse<List<PageRevision>> response = apiInstance.SearchPageRevisionsWithHttpInfo(searchPageRevisionsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.SearchPageRevisionsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchPageRevisionsRequest** | [**SearchPageRevisionsRequest**](SearchPageRevisionsRequest.md) |  |  |

### Return type

[**List&lt;PageRevision&gt;**](PageRevision.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The revisions, newest first. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchpagetemplates"></a>
# **SearchPageTemplates**
> List&lt;PageTemplate&gt; SearchPageTemplates (SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine)

Search page templates

Lists the whole-page templates available to your organization: its own and Oden's global ones (`global: true`). Filter by `id` or by `name` (case-insensitive substring). Read-only. 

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
    public class SearchPageTemplatesExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);
            var setCalculatedMetricRequestMachine = new SetCalculatedMetricRequestMachine(); // SetCalculatedMetricRequestMachine | 

            try
            {
                // Search page templates
                List<PageTemplate> result = apiInstance.SearchPageTemplates(setCalculatedMetricRequestMachine);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.SearchPageTemplates: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchPageTemplatesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search page templates
    ApiResponse<List<PageTemplate>> response = apiInstance.SearchPageTemplatesWithHttpInfo(setCalculatedMetricRequestMachine);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.SearchPageTemplatesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setCalculatedMetricRequestMachine** | [**SetCalculatedMetricRequestMachine**](SetCalculatedMetricRequestMachine.md) |  |  |

### Return type

[**List&lt;PageTemplate&gt;**](PageTemplate.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching templates. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchpages"></a>
# **SearchPages**
> List&lt;Page&gt; SearchPages (SearchPagesRequest searchPagesRequest)

Search Page Builder pages

Lists your organization's Page Builder pages (the successor to dashboards). Returns metadata only; use `get_page` for a page's components, variables and config.  Every filter is optional and they combine with AND: `id` and `url_slug` match exactly, `name` is a case-insensitive substring match, `label` matches any label value. Results are sorted by name.  Any user of the organization can read its pages. 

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
    public class SearchPagesExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);
            var searchPagesRequest = new SearchPagesRequest(); // SearchPagesRequest | 

            try
            {
                // Search Page Builder pages
                List<Page> result = apiInstance.SearchPages(searchPagesRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.SearchPages: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchPagesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search Page Builder pages
    ApiResponse<List<Page>> response = apiInstance.SearchPagesWithHttpInfo(searchPagesRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.SearchPagesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchPagesRequest** | [**SearchPagesRequest**](SearchPagesRequest.md) |  |  |

### Return type

[**List&lt;Page&gt;**](Page.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The matching pages. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setpage"></a>
# **SetPage**
> Page SetPage (SetPageRequest setPageRequest)

Create a page, or save a new revision of one

**Create** (no `id`): `name` and `url_slug` are required. The page is created in your organization and published immediately; `as_draft` and `expected_revision` are not accepted on create.  **Update** (with `id`): writes a new revision. Fields you omit keep their current value. With `as_draft: true` the revision is saved as a draft that users do not see until `publish_page`; drafts are based on the latest revision. Without it the revision is published immediately and is based on the active revision (an unpublished draft is left in history, not merged).  `components`, when sent, is the **whole** component tree and replaces the previous one; omit it to keep the current tree. To change one component, read the page with `get_page`, edit the tree, and send it back. An empty list is rejected.  Component ids: keep the `id` of components already on the page. For new components use a placeholder such as `\"new:tile-1\"` and refer to it from `parent_id` or from inside other components' `parameters` (e.g. `childOrder`, layout entries); the server replaces it with a new UUID everywhere it appears as a whole string or object key, so pick a placeholder that is not otherwise used in `parameters`. Any id that is not already on this page is treated as a placeholder. The response carries the final ids. Every `parent_id` must name another component in the request.  Datasets: every `datasetId` inside component `parameters` must be the id of an OQL macro of the page's organization or a global macro, and every `templateLink.templateId` must be a component template of the page's organization or a global one.  `expected_revision` enables optimistic concurrency: the write is refused with 409 when the page's latest revision is not that number. The check runs just before the write and is not atomic with it.  Requires an organization admin token. 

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
    public class SetPageExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);
            var setPageRequest = new SetPageRequest(); // SetPageRequest | 

            try
            {
                // Create a page, or save a new revision of one
                Page result = apiInstance.SetPage(setPageRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.SetPage: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetPageWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a page, or save a new revision of one
    ApiResponse<Page> response = apiInstance.SetPageWithHttpInfo(setPageRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.SetPageWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **setPageRequest** | [**SetPageRequest**](SetPageRequest.md) |  |  |

### Return type

[**Page**](Page.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The revision that was written. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **409** | The entity already exists in a shape that conflicts with the request, or a concurrent request created it and the conflict did not resolve on retry. The message says which.  |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setpagecomponenttemplate"></a>
# **SetPageComponentTemplate**
> PageComponentTemplate SetPageComponentTemplate (PageComponentTemplate pageComponentTemplate)

Create or update a page component template

**Create** (no `id`): `name` and `config` are required. The template belongs to your organization, or is global when `global: true`.  **Update** (with `id`): fields you omit keep their current value. A template cannot move between your organization and global.  Every `datasetId` inside `config` must be an OQL macro of the template's organization or a global macro (global templates may only reference global macros).  Requires an organization admin token; global templates can only be written by Oden admins. 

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
    public class SetPageComponentTemplateExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);
            var pageComponentTemplate = new PageComponentTemplate(); // PageComponentTemplate | 

            try
            {
                // Create or update a page component template
                PageComponentTemplate result = apiInstance.SetPageComponentTemplate(pageComponentTemplate);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.SetPageComponentTemplate: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetPageComponentTemplateWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create or update a page component template
    ApiResponse<PageComponentTemplate> response = apiInstance.SetPageComponentTemplateWithHttpInfo(pageComponentTemplate);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.SetPageComponentTemplateWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **pageComponentTemplate** | [**PageComponentTemplate**](PageComponentTemplate.md) |  |  |

### Return type

[**PageComponentTemplate**](PageComponentTemplate.md)

### Authorization

[APIKeyAuth](../README.md#APIKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The template after the write. |  -  |
| **400** | The request is malformed. Either one of the input parameters is invalid (ParameterError body), or this endpoint does not support the combination of inputs supplied (GenericError body, error message prefixed \&quot;Unimplemented:\&quot;).  |  -  |
| **401** | User has provided either no credentials or invalid credentials |  -  |
| **403** | User has provided valid credentials but is not authorized to access the entity  |  -  |
| **404** | Entity not found |  -  |
| **500** | An internal server error has occurred. If reporting the error to Oden, include the ID returned in this response to aid in debugging.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

