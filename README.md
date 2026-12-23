# Oden - the C# library for the Oden API

The Oden Private Partner API exposes RESTful API endpoints for clients to get, create and update data on the Oden Platform.

The API is based on the OpenAPI 3.0 specification.
### Current Version
The URL, and host, for the current version is [https://api.oden.app/v2](https://api.oden.app/v2).

### Oden's Data Model
- **Organization**: This represents the Organization registered as an Oden customer. An organization has an associated collection of users, factories, lines, etc. This is the entity a specific authentication token is associated with.
- **Asset** or **Machinegroup**: Assets, or machinegroups, are collections of machines, which may either be a **Factory** or a **Line**:
  - **Factory**: Factories are collections of lines, representing a particular manufacturing location.
    - **Line**: Lines are collections of machines, often representing a particular production line. Lines may also have **Products** mapped to them, indicating what is currently being manufactured by the specific line.
      - **Machine**: Machines are the physical machines that make up a line
- **Product**: Products capture what entities a manufacturer produces
- **Interval**: An interval is a period of time that takes place on a manufacturing line and expresses some business concern. It's Oden's way of making metrics aggregatable, traceable, and relatable to a manufacturer.
  - **Run**: A run is a production interval that labels a period of production as being work on some single product
  - **Batch**: A batch is a production interval that represents a portion of a particular run
  - **State**: A state is an interval that tracks the availability or utilization of a line
    - **State Category**: A state category describes what state a line is in - such as ex. uptime, downtime, scrapping, etc.
    - **State Reason**: A state reason describes why a line is in a particular state - such as \"maintenance\" being a reason for the category \"downtime\".
  - **Custom**: A custom interval can track any other type of interval-based data a manufacturer might want to analyze. These are created on a per-factory basis.
- **Target**: Targets specify values and upper/lower thresholds for metrics when specific products are running on specific lines
- **Scrap/Yield**: Scrap/yield output specifies amount of produced product on a line during either a run or batch interval. Oden will categorize all output as either scrap or yield - as specified by the Scrap Yield Schema for a given factory. If you have other categories, like rework/blocked/off-grade, you must choose between categorizing those amounts as either good or bad production by specifying as scrap or yield. Clients may also add scrap codes (i.e., reasons) to a given Scrap Yield Data entry.
  - **Scrap Code**: A scrap code is a code that explains the reason for a scrap/yield raw data input - such as \"Rework\"
- **Quality Test**: Quality Tests are results of quality assurance tests done on site, and uploaded to Oden. They may be attached to a single Batch or Run.
- **Metric**: Known in factories as \"tags\", metrics are the raw data that is collected by Oden from the machines and devices on the factory floor.
- **Metric Group**: Metric groups are metrics that represent the same thing across different lines. They provide common display names for tags and allow labeling groups of tags as measuring key types of data like performance or production.
- **Maintenance Work Order**: A maintenance work order can be used to track work orders maintained in MaintainX and associate them with an Oden line. 

### Best Practices
Under the current implementation, the Oden API does not rate limit requests from clients.

However, rate limiting will be introduced in the near future and it is recommended that users design their API
clients to not exceed a request rate of **one per second**.

### Schema
All v2 API access is over HTTPS and accessed from https://api.oden.app/v2
All data is sent and received as JSON.

API requests with duplicate keys will process only the data for the first key detected and ignore the rest, so it's not recommended. Batching multiple messages in this way is currently not possible.
  - Example of duplicate key in JSON: {\"raw_data\":{\"scrap\":\"10\",\"scrap\":\"100\"}}

All timestamps are returned in [ISO 8601](https://en.wikipedia.org/wiki/ISO_8601#Times) format:

  `YYYY-MM-DDTHH:MM:SSZ`

All durations are returned in [ISO 8601](https://en.wikipedia.org/wiki/ISO_8601#Times) format with the largest unit of time being the hour:

   `PT[n]H[n]M[n]S`

All timestamps sent to the API in POST requests should be in ISO 8601 format.
### HTTP Verbs
The ONLY HTTP call type (sometimes called *verb* or *method*) used within Oden's API is **POST**.
There are three actions supported via a **POST**; call, search, set, and delete, together supporting CRUD operations;
  - **search** requests are used to search for and *read* objects in the Oden Platform
      - All Oden Objects may be uniquely identified by some combination of, or a single, parameter.
        - Ex a `line` my be identified by either:
          - `id`
          - `name` AND `factory`
  - **set** requests are used to *create* or *update* objects
  - **delete** requests are used to *delete* objects. If a delete endpoint is not yet implemented for a given object, users may choose to update the values of a specific entity to null or 0 values.

### URI Components
All endpoints may be accessed with the URI pattern:
`https://api.oden.app/v2/{object}/{action}`

Where:
  - `object` is the name of the object being requested:
       - `factory`, `quality_test`, `interval`, `line`, etc...
  - `action` is the name of the action being requested
    - `search` , `set` , `delete`

e.g. `https://api.oden.app/v2/factory/search`

# Authentication
Clients can authenticate through the v2 API using a Token provided by Oden. Tokens are opaque strings similar to
[Bearer](https://swagger.io/docs/specification/authentication/bearer-authentication/) tokens that the client must
pass in the [HTTP Authorization request header](https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/Authorization) in every request.
The syntax is as follows:

`Authorization: <type> <credentials>`

Where \\<type\\> is \"Token\" and \\<credentials\\> is the Token string. For example:

`Authorization: Token tokenStringProvidedByOden`

Authenticating with an invalid Token will return `401 Unauthorized Error`.

Authenticating with a Token that is not authorized to read requested data will return `403 Forbidden Error`.

Some endpoints may require requests to be broken out by machinegroup (i.e., line or factory) and the number of
requests would scale accordingly. This multiplicity should be taken into consideration when deciding on the
frequency the API client makes requests to the Oden endpoints.

To authenticate in this [UI](https://api.oden.app/v2/ui/), click the Lock icon, and copy/paste the token into the Authorize box.


This C# SDK is automatically generated by the [OpenAPI Generator](https://openapi-generator.tech) project:

- API version: 2.0.0
- SDK version: 1.0.0
- Generator version: 7.23.0
- Build package: org.openapitools.codegen.languages.CSharpClientCodegen
    For more information, please visit [https://oden.io/contact/](https://oden.io/contact/)

<a id="frameworks-supported"></a>
## Frameworks supported
- .NET Core >=1.0
- .NET Framework >=4.6
- Mono/Xamarin >=vNext

<a id="dependencies"></a>
## Dependencies

- [Json.NET](https://www.nuget.org/packages/Newtonsoft.Json/) - 13.0.2 or later
- [JsonSubTypes](https://www.nuget.org/packages/JsonSubTypes/) - 1.8.0 or later
- [System.ComponentModel.Annotations](https://www.nuget.org/packages/System.ComponentModel.Annotations) - 5.0.0 or later

The DLLs included in the package may not be the latest version. We recommend using [NuGet](https://docs.nuget.org/consume/installing-nuget) to obtain the latest version of the packages:
```
Install-Package Newtonsoft.Json
Install-Package JsonSubTypes
Install-Package System.ComponentModel.Annotations
```
<a id="installation"></a>
## Installation
Generate the DLL using your preferred tool (e.g. `dotnet build`)

Then include the DLL (under the `bin` folder) in the C# project, and use the namespaces:
```csharp
using Oden.Api;
using Oden.Client;
using Oden.Model;
```
<a id="usage"></a>
## Usage

To use the API client with a HTTP proxy, setup a `System.Net.WebProxy`
```csharp
Configuration c = new Configuration();
System.Net.WebProxy webProxy = new System.Net.WebProxy("http://myProxyUrl:80/");
webProxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
c.Proxy = webProxy;
```

### Connections
Each ApiClass (properly the ApiClient inside it) will create an instance of HttpClient. It will use that for the entire lifecycle and dispose it when called the Dispose method.

To better manager the connections it's a common practice to reuse the HttpClient and HttpClientHandler (see [here](https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net) for details). To use your own HttpClient instance just pass it to the ApiClass constructor.

```csharp
HttpClientHandler yourHandler = new HttpClientHandler();
HttpClient yourHttpClient = new HttpClient(yourHandler);
var api = new YourApiClass(yourHttpClient, yourHandler);
```

If you want to use an HttpClient and don't have access to the handler, for example in a DI context in Asp.net Core when using IHttpClientFactory.

```csharp
HttpClient yourHttpClient = new HttpClient();
var api = new YourApiClass(yourHttpClient);
```
You'll loose some configuration settings, the features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings. You need to either manually handle those in your setup of the HttpClient or they won't be available.

Here an example of DI setup in a sample web project:

```csharp
services.AddHttpClient<YourApiClass>(httpClient =>
   new PetApi(httpClient));
```


<a id="getting-started"></a>
## Getting Started

```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using Oden.Api;
using Oden.Client;
using Oden.Model;

namespace Example
{
    public class Example
    {
        public static void Main()
        {

            Configuration config = new Configuration();
            config.BasePath = "https://api.oden.app";
            // Configure API key authorization: APIKeyAuth
            config.ApiKey.Add("Authorization", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.ApiKeyPrefix.Add("Authorization", "Bearer");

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
            catch (ApiException e)
            {
                Debug.Print("Exception when calling ActionSchemasApi.DeleteActionSchema: " + e.Message );
                Debug.Print("Status Code: "+ e.ErrorCode);
                Debug.Print(e.StackTrace);
            }

        }
    }
}
```

<a id="documentation-for-api-endpoints"></a>
## Documentation for API Endpoints

All URIs are relative to *https://api.oden.app*

Class | Method | HTTP request | Description
------------ | ------------- | ------------- | -------------
*ActionSchemasApi* | [**DeleteActionSchema**](docs/ActionSchemasApi.md#deleteactionschema) | **POST** /v2/action_schema/delete | Delete an action schema
*ActionSchemasApi* | [**RestoreActionSchemaRevision**](docs/ActionSchemasApi.md#restoreactionschemarevision) | **POST** /v2/action_schema_revision/restore | Restore an action schema to an earlier revision
*ActionSchemasApi* | [**SearchActionSchemaRevisions**](docs/ActionSchemasApi.md#searchactionschemarevisions) | **POST** /v2/action_schema_revision/search | List an action schema's revisions
*ActionSchemasApi* | [**SearchActionSchemas**](docs/ActionSchemasApi.md#searchactionschemas) | **POST** /v2/action_schema/search | Search action schemas
*ActionSchemasApi* | [**SetActionSchema**](docs/ActionSchemasApi.md#setactionschema) | **POST** /v2/action_schema/set | Create or update an action schema
*AlertsApi* | [**DisableAlert**](docs/AlertsApi.md#disablealert) | **POST** /v2/alert/disable | Disable a threshold alert
*AlertsApi* | [**SearchAlerts**](docs/AlertsApi.md#searchalerts) | **POST** /v2/alert/search | Search threshold alerts
*AlertsApi* | [**SetAlert**](docs/AlertsApi.md#setalert) | **POST** /v2/alert/set | Create or update a threshold alert
*CalculatedMetricsApi* | [**DeleteCalculatedMetric**](docs/CalculatedMetricsApi.md#deletecalculatedmetric) | **POST** /v2/calculated_metric/delete | Delete a calculated metric
*CalculatedMetricsApi* | [**SearchCalculatedMetrics**](docs/CalculatedMetricsApi.md#searchcalculatedmetrics) | **POST** /v2/calculated_metric/search | Search calculated metrics on a line
*CalculatedMetricsApi* | [**SetCalculatedMetric**](docs/CalculatedMetricsApi.md#setcalculatedmetric) | **POST** /v2/calculated_metric/set | Create or update a calculated metric
*DashboardsApi* | [**ArchiveDashboard**](docs/DashboardsApi.md#archivedashboard) | **POST** /v2/dashboard/archive | Archive a dashboard
*DashboardsApi* | [**CloneDashboard**](docs/DashboardsApi.md#clonedashboard) | **POST** /v2/dashboard/clone | Clone a dashboard into your organization
*DashboardsApi* | [**CreateDashboard**](docs/DashboardsApi.md#createdashboard) | **POST** /v2/dashboard/create | Create an empty dashboard
*DashboardsApi* | [**CreateDashboardModule**](docs/DashboardsApi.md#createdashboardmodule) | **POST** /v2/dashboard_module/create | Add an OQL module to a dashboard
*DashboardsApi* | [**DeleteDashboardModule**](docs/DashboardsApi.md#deletedashboardmodule) | **POST** /v2/dashboard_module/delete | Delete an OQL dashboard module
*DashboardsApi* | [**ExecuteDashboard**](docs/DashboardsApi.md#executedashboard) | **POST** /v2/dashboard/execute | Execute a dashboard
*DashboardsApi* | [**GetDashboard**](docs/DashboardsApi.md#getdashboard) | **POST** /v2/dashboard/get | Get a dashboard and its modules
*DashboardsApi* | [**SearchDashboards**](docs/DashboardsApi.md#searchdashboards) | **POST** /v2/dashboard/search | List the dashboards you can see
*DashboardsApi* | [**UpdateDashboard**](docs/DashboardsApi.md#updatedashboard) | **POST** /v2/dashboard/update | Update a dashboard's settings
*DashboardsApi* | [**UpdateDashboardModule**](docs/DashboardsApi.md#updatedashboardmodule) | **POST** /v2/dashboard_module/update | Update an OQL dashboard module
*IntervalsApi* | [**BulkDeleteIntervals**](docs/IntervalsApi.md#bulkdeleteintervals) | **POST** /v2/intervals/delete | Delete intervals in a time range
*IntervalsApi* | [**BulkSetIntervals**](docs/IntervalsApi.md#bulksetintervals) | **POST** /v2/intervals/set | Create a set of intervals
*IntervalsApi* | [**BulkUpdateIntervals**](docs/IntervalsApi.md#bulkupdateintervals) | **POST** /v2/intervals/update | Update a set of intervals
*IntervalsApi* | [**DeleteInterval**](docs/IntervalsApi.md#deleteinterval) | **POST** /v2/interval/delete | Delete an interval
*IntervalsApi* | [**DeleteIntervalType**](docs/IntervalsApi.md#deleteintervaltype) | **POST** /v2/interval_type/delete | Delete a custom interval type
*IntervalsApi* | [**DeleteMetricIntervalTypeMapping**](docs/IntervalsApi.md#deletemetricintervaltypemapping) | **POST** /v2/metric_interval_type_mapping/delete | Unmap a metric from its custom interval type
*IntervalsApi* | [**SearchIntervalTypeLineWorkflows**](docs/IntervalsApi.md#searchintervaltypelineworkflows) | **POST** /v2/interval_type_line_workflows/search | Search per-line workflows of custom interval types
*IntervalsApi* | [**SearchIntervalTypes**](docs/IntervalsApi.md#searchintervaltypes) | **POST** /v2/interval_type/search | Search interval types
*IntervalsApi* | [**SearchIntervals**](docs/IntervalsApi.md#searchintervals) | **POST** /v2/interval/search | Search intervals on a line
*IntervalsApi* | [**SearchMetricIntervalTypeMappings**](docs/IntervalsApi.md#searchmetricintervaltypemappings) | **POST** /v2/metric_interval_type_mapping/search | Search metric to custom interval type mappings
*IntervalsApi* | [**SetInterval**](docs/IntervalsApi.md#setinterval) | **POST** /v2/interval/set | Create or update an interval
*IntervalsApi* | [**SetIntervalType**](docs/IntervalsApi.md#setintervaltype) | **POST** /v2/interval_type/set | Create or update a custom interval type
*IntervalsApi* | [**SetIntervalTypeLineWorkflows**](docs/IntervalsApi.md#setintervaltypelineworkflows) | **POST** /v2/interval_type_line_workflows/set | Set per-line workflows of a custom interval type
*IntervalsApi* | [**SetMetricIntervalTypeMapping**](docs/IntervalsApi.md#setmetricintervaltypemapping) | **POST** /v2/metric_interval_type_mapping/set | Map a metric to a custom interval type
*IntervalsApi* | [**UpdateInterval**](docs/IntervalsApi.md#updateinterval) | **POST** /v2/interval/update | Update an interval
*LineAttributesApi* | [**DeleteAttributeType**](docs/LineAttributesApi.md#deleteattributetype) | **POST** /v2/attribute_type/delete | Delete a line attribute type
*LineAttributesApi* | [**DeleteLineAttributes**](docs/LineAttributesApi.md#deletelineattributes) | **POST** /v2/line_attributes/delete | Remove attribute values from a line
*LineAttributesApi* | [**SearchAttributeTypes**](docs/LineAttributesApi.md#searchattributetypes) | **POST** /v2/attribute_type/search | Search line attribute types
*LineAttributesApi* | [**SearchLineAttributes**](docs/LineAttributesApi.md#searchlineattributes) | **POST** /v2/line_attributes/search | Get the attribute values set on lines
*LineAttributesApi* | [**SearchLinesByAttribute**](docs/LineAttributesApi.md#searchlinesbyattribute) | **POST** /v2/line/search_by_attributes | Find lines by attribute value
*LineAttributesApi* | [**SetAttributeType**](docs/LineAttributesApi.md#setattributetype) | **POST** /v2/attribute_type/set | Create or update a line attribute type
*LineAttributesApi* | [**SetLineAttributes**](docs/LineAttributesApi.md#setlineattributes) | **POST** /v2/line_attributes/set | Set attribute values on a line
*MachineGroupsApi* | [**SearchDevices**](docs/MachineGroupsApi.md#searchdevices) | **POST** /v2/device/search | Search devices
*MachineGroupsApi* | [**SearchFactories**](docs/MachineGroupsApi.md#searchfactories) | **POST** /v2/factory/search | Search factories
*MachineGroupsApi* | [**SearchLines**](docs/MachineGroupsApi.md#searchlines) | **POST** /v2/line/search | Search production lines
*MachineGroupsApi* | [**SearchMachines**](docs/MachineGroupsApi.md#searchmachines) | **POST** /v2/machine/search | List the machines on a line
*MachineGroupsApi* | [**SetDevice**](docs/MachineGroupsApi.md#setdevice) | **POST** /v2/device/set | Create or update a device
*MachineGroupsApi* | [**SetFactory**](docs/MachineGroupsApi.md#setfactory) | **POST** /v2/factory/set | Create or update a factory
*MachineGroupsApi* | [**SetLine**](docs/MachineGroupsApi.md#setline) | **POST** /v2/line/set | Create or update a production line
*MachineGroupsApi* | [**SetMachine**](docs/MachineGroupsApi.md#setmachine) | **POST** /v2/machine/set | Create or update a machine on a line
*MaintenanceWorkOrdersApi* | [**DeleteMaintenanceWorkOrder**](docs/MaintenanceWorkOrdersApi.md#deletemaintenanceworkorder) | **POST** /v2/maintenance_work_order/delete | Delete a maintenance work order
*MaintenanceWorkOrdersApi* | [**SearchMaintenanceWorkOrders**](docs/MaintenanceWorkOrdersApi.md#searchmaintenanceworkorders) | **POST** /v2/maintenance_work_order/search | Search maintenance work orders
*MaintenanceWorkOrdersApi* | [**SetMaintenanceWorkOrder**](docs/MaintenanceWorkOrdersApi.md#setmaintenanceworkorder) | **POST** /v2/maintenance_work_order/set | Create or update a maintenance work order
*MetricGroupsApi* | [**DeleteMetricGroup**](docs/MetricGroupsApi.md#deletemetricgroup) | **POST** /v2/metric_group/delete | Delete a metric group
*MetricGroupsApi* | [**DeleteMetricGroupMappings**](docs/MetricGroupsApi.md#deletemetricgroupmappings) | **POST** /v2/metric_group_mappings/delete | Unmap metrics from metric groups
*MetricGroupsApi* | [**SearchMetricGroups**](docs/MetricGroupsApi.md#searchmetricgroups) | **POST** /v2/metric_group/search | Search metric groups
*MetricGroupsApi* | [**SetMetricGroup**](docs/MetricGroupsApi.md#setmetricgroup) | **POST** /v2/metric_group/set | Create or update a metric group
*MetricGroupsApi* | [**SetMetricGroupLabels**](docs/MetricGroupsApi.md#setmetricgrouplabels) | **POST** /v2/metric_group_labels/set | Replace a metric group's labels
*MetricGroupsApi* | [**SetMetricGroupMappings**](docs/MetricGroupsApi.md#setmetricgroupmappings) | **POST** /v2/metric_group_mappings/set | Map metrics into metric groups
*MetricsApi* | [**DeleteMetrics**](docs/MetricsApi.md#deletemetrics) | **POST** /v2/metrics/delete | Delete raw metrics from a line
*MetricsApi* | [**SearchMetrics**](docs/MetricsApi.md#searchmetrics) | **POST** /v2/metrics/search | Search metrics on a line
*MetricsApi* | [**SearchUnmappedTags**](docs/MetricsApi.md#searchunmappedtags) | **POST** /v2/unmapped_tag/search | Search the unmapped tags devices are streaming
*MetricsApi* | [**SetMetrics**](docs/MetricsApi.md#setmetrics) | **POST** /v2/metrics/set | Create or update raw metrics on a line
*OQLApi* | [**DeleteOqlMacro**](docs/OQLApi.md#deleteoqlmacro) | **POST** /v2/oql_macro/delete | Delete an OQL macro
*OQLApi* | [**RestoreOqlMacroRevision**](docs/OQLApi.md#restoreoqlmacrorevision) | **POST** /v2/oql_macro_revision/restore | Restore an OQL macro to an earlier revision
*OQLApi* | [**RunOqlQuery**](docs/OQLApi.md#runoqlquery) | **POST** /v2/oql/query | Run an OQL query
*OQLApi* | [**SearchOqlMacroRevisions**](docs/OQLApi.md#searchoqlmacrorevisions) | **POST** /v2/oql_macro_revision/search | List an OQL macro's revisions
*OQLApi* | [**SearchOqlMacros**](docs/OQLApi.md#searchoqlmacros) | **POST** /v2/oql_macro/search | Search OQL macros
*OQLApi* | [**SetOqlMacro**](docs/OQLApi.md#setoqlmacro) | **POST** /v2/oql_macro/set | Create or update an OQL macro
*PagesApi* | [**DeletePage**](docs/PagesApi.md#deletepage) | **POST** /v2/page/delete | Delete a page
*PagesApi* | [**DeletePageComponentTemplate**](docs/PagesApi.md#deletepagecomponenttemplate) | **POST** /v2/page_component_template/delete | Delete a page component template
*PagesApi* | [**GetPage**](docs/PagesApi.md#getpage) | **POST** /v2/page/get | Get a page's full configuration
*PagesApi* | [**PublishPage**](docs/PagesApi.md#publishpage) | **POST** /v2/page/publish | Publish a page revision
*PagesApi* | [**RestorePageRevision**](docs/PagesApi.md#restorepagerevision) | **POST** /v2/page_revision/restore | Restore an earlier page revision
*PagesApi* | [**SearchPageComponentTemplates**](docs/PagesApi.md#searchpagecomponenttemplates) | **POST** /v2/page_component_template/search | Search page component templates
*PagesApi* | [**SearchPageRevisions**](docs/PagesApi.md#searchpagerevisions) | **POST** /v2/page_revision/search | List a page's revisions
*PagesApi* | [**SearchPageTemplates**](docs/PagesApi.md#searchpagetemplates) | **POST** /v2/page_template/search | Search page templates
*PagesApi* | [**SearchPages**](docs/PagesApi.md#searchpages) | **POST** /v2/page/search | Search Page Builder pages
*PagesApi* | [**SetPage**](docs/PagesApi.md#setpage) | **POST** /v2/page/set | Create a page, or save a new revision of one
*PagesApi* | [**SetPageComponentTemplate**](docs/PagesApi.md#setpagecomponenttemplate) | **POST** /v2/page_component_template/set | Create or update a page component template
*ProcessAIApi* | [**GetProcessAiConfig**](docs/ProcessAIApi.md#getprocessaiconfig) | **POST** /v2/process_ai_config/search | Get the Process AI config for a line
*ProcessAIApi* | [**SearchProcessAiConfigRevisions**](docs/ProcessAIApi.md#searchprocessaiconfigrevisions) | **POST** /v2/process_ai_config_revisions/search | List revisions of a line's Process AI config
*ProcessAIApi* | [**SetProcessAiConfig**](docs/ProcessAIApi.md#setprocessaiconfig) | **POST** /v2/process_ai_config/set | Save and publish a line's Process AI config
*ProductAttributesApi* | [**SearchProductAttributes**](docs/ProductAttributesApi.md#searchproductattributes) | **POST** /v2/product_attribute/search | Search product attributes
*ProductAttributesApi* | [**SetProductAttribute**](docs/ProductAttributesApi.md#setproductattribute) | **POST** /v2/product_attribute/set | Create or update a product attribute
*ProductMappingsApi* | [**DeleteProductMapping**](docs/ProductMappingsApi.md#deleteproductmapping) | **POST** /v2/product_mapping/delete | Unmap a product from a line
*ProductMappingsApi* | [**SearchProductMappings**](docs/ProductMappingsApi.md#searchproductmappings) | **POST** /v2/product_mapping/search | Search product-to-line mappings
*ProductMappingsApi* | [**SetProductMapping**](docs/ProductMappingsApi.md#setproductmapping) | **POST** /v2/product_mapping/set | Map a product to a line
*ProductsApi* | [**DeleteProduct**](docs/ProductsApi.md#deleteproduct) | **POST** /v2/product/delete | Delete a product
*ProductsApi* | [**SearchProducts**](docs/ProductsApi.md#searchproducts) | **POST** /v2/product/search | Search products
*ProductsApi* | [**SetProduct**](docs/ProductsApi.md#setproduct) | **POST** /v2/product/set | Create or update a product
*QualityTestApi* | [**BulkDeleteQualityTests**](docs/QualityTestApi.md#bulkdeletequalitytests) | **POST** /v2/quality_tests/delete | Delete multiple quality tests
*QualityTestApi* | [**DeleteQualityTest**](docs/QualityTestApi.md#deletequalitytest) | **POST** /v2/quality_test/delete | Delete a quality test
*QualityTestApi* | [**SearchQualitySchemas**](docs/QualityTestApi.md#searchqualityschemas) | **POST** /v2/quality_schema/search | Search quality schemas for a factory
*QualityTestApi* | [**SearchQualityTests**](docs/QualityTestApi.md#searchqualitytests) | **POST** /v2/quality_test/search | Search quality tests
*QualityTestApi* | [**SetQualitySchema**](docs/QualityTestApi.md#setqualityschema) | **POST** /v2/quality_schema/set | Create or update an offline quality schema
*QualityTestApi* | [**SetQualityTest**](docs/QualityTestApi.md#setqualitytest) | **POST** /v2/quality_test/set | Create or update a quality test result
*ScrapYieldDataApi* | [**DeleteScrapYield**](docs/ScrapYieldDataApi.md#deletescrapyield) | **POST** /v2/scrap_yield/delete | Delete a scrap/yield record
*ScrapYieldDataApi* | [**DeleteScrapYieldSchema**](docs/ScrapYieldDataApi.md#deletescrapyieldschema) | **POST** /v2/scrap_yield_schema/delete | Delete a factory's scrap/yield schema
*ScrapYieldDataApi* | [**SearchScrapCodes**](docs/ScrapYieldDataApi.md#searchscrapcodes) | **POST** /v2/scrap_code/search | Search a factory's scrap codes
*ScrapYieldDataApi* | [**SearchScrapYield**](docs/ScrapYieldDataApi.md#searchscrapyield) | **POST** /v2/scrap_yield/search | Search scrap/yield records
*ScrapYieldDataApi* | [**SearchScrapYieldSchemas**](docs/ScrapYieldDataApi.md#searchscrapyieldschemas) | **POST** /v2/scrap_yield_schema/search | Get a factory's scrap/yield schema
*ScrapYieldDataApi* | [**SetScrapCodes**](docs/ScrapYieldDataApi.md#setscrapcodes) | **POST** /v2/scrap_codes/set | Create scrap codes for a factory
*ScrapYieldDataApi* | [**SetScrapYield**](docs/ScrapYieldDataApi.md#setscrapyield) | **POST** /v2/scrap_yield/set | Create or update a scrap/yield record
*ScrapYieldDataApi* | [**SetScrapYieldSchema**](docs/ScrapYieldDataApi.md#setscrapyieldschema) | **POST** /v2/scrap_yield_schema/set | Create or update a factory's scrap/yield schema
*ShiftsApi* | [**DeleteShiftGroup**](docs/ShiftsApi.md#deleteshiftgroup) | **POST** /v2/shift_group/delete | Delete a shift group and its shifts
*ShiftsApi* | [**SearchShiftGroups**](docs/ShiftsApi.md#searchshiftgroups) | **POST** /v2/shift_group/search | Search shift groups by id, line, or factory
*ShiftsApi* | [**SetShiftGroup**](docs/ShiftsApi.md#setshiftgroup) | **POST** /v2/shift_group/set | Create or update a shift group, its lines, and its shifts
*StatesApi* | [**DeleteStateCategory**](docs/StatesApi.md#deletestatecategory) | **POST** /v2/state_category/delete | Delete a state category
*StatesApi* | [**DeleteStateReasons**](docs/StatesApi.md#deletestatereasons) | **POST** /v2/state_reason/delete | Remove a state reason from one or more lines
*StatesApi* | [**SearchStateCategories**](docs/StatesApi.md#searchstatecategories) | **POST** /v2/state_category/search | Search state categories
*StatesApi* | [**SearchStateReasons**](docs/StatesApi.md#searchstatereasons) | **POST** /v2/state_reason/search | Search state reasons on one or more lines
*StatesApi* | [**SetStateCategory**](docs/StatesApi.md#setstatecategory) | **POST** /v2/state_category/set | Create or update a state category
*StatesApi* | [**SetStateReasons**](docs/StatesApi.md#setstatereasons) | **POST** /v2/state_reason/set | Create a state reason on one or more lines
*StatesApi* | [**UpdateStateReasons**](docs/StatesApi.md#updatestatereasons) | **POST** /v2/state_reason/update | Rename, activate or deactivate a state reason on one or more lines
*TargetsApi* | [**BulkSetTargets**](docs/TargetsApi.md#bulksettargets) | **POST** /v2/targets/set | Create or update many metric targets at once
*TargetsApi* | [**DeleteTarget**](docs/TargetsApi.md#deletetarget) | **POST** /v2/target/delete | Delete a metric target
*TargetsApi* | [**SearchTargets**](docs/TargetsApi.md#searchtargets) | **POST** /v2/target/search | Search metric targets
*TargetsApi* | [**SetPerformanceTarget**](docs/TargetsApi.md#setperformancetarget) | **POST** /v2/performance_target/set | Create or update a line's performance (rate) target for a product
*TargetsApi* | [**SetTarget**](docs/TargetsApi.md#settarget) | **POST** /v2/target/set | Create or update a metric target
*TurbineApi* | [**DeleteOqlGeneratedMetric**](docs/TurbineApi.md#deleteoqlgeneratedmetric) | **POST** /v2/oql_generated_metric/delete | Delete an OQL-generated metric
*TurbineApi* | [**DeleteScheduledQuery**](docs/TurbineApi.md#deletescheduledquery) | **POST** /v2/scheduled_query/delete | Delete a scheduled OQL query
*TurbineApi* | [**SearchOqlGeneratedMetrics**](docs/TurbineApi.md#searchoqlgeneratedmetrics) | **POST** /v2/oql_generated_metric/search | Search OQL-generated metrics
*TurbineApi* | [**SearchScheduledQueries**](docs/TurbineApi.md#searchscheduledqueries) | **POST** /v2/scheduled_query/search | Search scheduled OQL queries
*TurbineApi* | [**SearchScheduledQueryTasks**](docs/TurbineApi.md#searchscheduledquerytasks) | **POST** /v2/scheduled_query_task/search | Search scheduled query executions
*TurbineApi* | [**SetOqlGeneratedMetric**](docs/TurbineApi.md#setoqlgeneratedmetric) | **POST** /v2/oql_generated_metric/set | Create or update an OQL-generated metric
*TurbineApi* | [**SetScheduledQuery**](docs/TurbineApi.md#setscheduledquery) | **POST** /v2/scheduled_query/set | Create or update a scheduled OQL query
*UsersApi* | [**CreateFactoryUser**](docs/UsersApi.md#createfactoryuser) | **POST** /v2/factory_user/create | Create an operator or monitor login for a factory
*UsersApi* | [**CreateUser**](docs/UsersApi.md#createuser) | **POST** /v2/user/create | Create a user and email them an invite
*UsersApi* | [**DeleteUser**](docs/UsersApi.md#deleteuser) | **POST** /v2/user/delete | Delete a user
*UsersApi* | [**ResendUserInvite**](docs/UsersApi.md#resenduserinvite) | **POST** /v2/user_invite/resend | Email a user a new invite
*UsersApi* | [**SearchUsers**](docs/UsersApi.md#searchusers) | **POST** /v2/user/search | Search the users of your organization
*UsersApi* | [**UpdateFactoryUser**](docs/UsersApi.md#updatefactoryuser) | **POST** /v2/factory_user/update | Change the username, password or factory of an operator or monitor login
*UsersApi* | [**UpdateUser**](docs/UsersApi.md#updateuser) | **POST** /v2/user/update | Grant or remove a user's organization admin status
*WindowedMetricsApi* | [**DeleteWindowedMetric**](docs/WindowedMetricsApi.md#deletewindowedmetric) | **POST** /v2/windowed_metric/delete | Delete a windowed metric
*WindowedMetricsApi* | [**SearchWindowedMetricTemplateFunctions**](docs/WindowedMetricsApi.md#searchwindowedmetrictemplatefunctions) | **POST** /v2/windowed_metric_template_function/search | List windowed metric template functions
*WindowedMetricsApi* | [**SearchWindowedMetrics**](docs/WindowedMetricsApi.md#searchwindowedmetrics) | **POST** /v2/windowed_metric/search | Search windowed metrics on a line


<a id="documentation-for-models"></a>
## Documentation for Models

 - [Model.ActionSchema](docs/ActionSchema.md)
 - [Model.ActionSchemaRevision](docs/ActionSchemaRevision.md)
 - [Model.Alert](docs/Alert.md)
 - [Model.AlertBound](docs/AlertBound.md)
 - [Model.AlertKind](docs/AlertKind.md)
 - [Model.AlertSubscription](docs/AlertSubscription.md)
 - [Model.AttributeType](docs/AttributeType.md)
 - [Model.BatchMetadata](docs/BatchMetadata.md)
 - [Model.BulkDeleteIntervals200Response](docs/BulkDeleteIntervals200Response.md)
 - [Model.BulkDeleteQualityTestsRequest](docs/BulkDeleteQualityTestsRequest.md)
 - [Model.BulkSetTargetsRequest](docs/BulkSetTargetsRequest.md)
 - [Model.BulkUpdateIntervals200Response](docs/BulkUpdateIntervals200Response.md)
 - [Model.BulkUpdateIntervals200ResponseFailedIntervalsInner](docs/BulkUpdateIntervals200ResponseFailedIntervalsInner.md)
 - [Model.CalculatedMetric](docs/CalculatedMetric.md)
 - [Model.CloneDashboardRequest](docs/CloneDashboardRequest.md)
 - [Model.CreateDashboardModuleRequest](docs/CreateDashboardModuleRequest.md)
 - [Model.CreateDashboardRequest](docs/CreateDashboardRequest.md)
 - [Model.CreateFactoryUserRequest](docs/CreateFactoryUserRequest.md)
 - [Model.CreateUserRequest](docs/CreateUserRequest.md)
 - [Model.CustomMetadata](docs/CustomMetadata.md)
 - [Model.Dashboard](docs/Dashboard.md)
 - [Model.DashboardColumnSpec](docs/DashboardColumnSpec.md)
 - [Model.DashboardExecuteFilters](docs/DashboardExecuteFilters.md)
 - [Model.DashboardExecuteFiltersCustomIntervalsInner](docs/DashboardExecuteFiltersCustomIntervalsInner.md)
 - [Model.DashboardExecuteFiltersLinesInner](docs/DashboardExecuteFiltersLinesInner.md)
 - [Model.DashboardExecuteFiltersStates](docs/DashboardExecuteFiltersStates.md)
 - [Model.DashboardExecuteFiltersStatesStateCategoryAndReasonsInner](docs/DashboardExecuteFiltersStatesStateCategoryAndReasonsInner.md)
 - [Model.DashboardExecuteRange](docs/DashboardExecuteRange.md)
 - [Model.DashboardExecuteRequest](docs/DashboardExecuteRequest.md)
 - [Model.DashboardExecuteResult](docs/DashboardExecuteResult.md)
 - [Model.DashboardExecuteResultRange](docs/DashboardExecuteResultRange.md)
 - [Model.DashboardModule](docs/DashboardModule.md)
 - [Model.DashboardUsergroupsInner](docs/DashboardUsergroupsInner.md)
 - [Model.DashboardVariable](docs/DashboardVariable.md)
 - [Model.DeleteCalculatedMetricRequest](docs/DeleteCalculatedMetricRequest.md)
 - [Model.DeleteLineAttributesRequest](docs/DeleteLineAttributesRequest.md)
 - [Model.DeleteMetricGroupRequest](docs/DeleteMetricGroupRequest.md)
 - [Model.DeleteMetricIntervalTypeMappingRequest](docs/DeleteMetricIntervalTypeMappingRequest.md)
 - [Model.DeleteMetricsRequest](docs/DeleteMetricsRequest.md)
 - [Model.DeleteShiftGroup200Response](docs/DeleteShiftGroup200Response.md)
 - [Model.DeleteShiftGroupRequest](docs/DeleteShiftGroupRequest.md)
 - [Model.DeleteStateReasonsRequest](docs/DeleteStateReasonsRequest.md)
 - [Model.DeleteUser200Response](docs/DeleteUser200Response.md)
 - [Model.Device](docs/Device.md)
 - [Model.DeviceTags](docs/DeviceTags.md)
 - [Model.DeviceTagsDevice](docs/DeviceTagsDevice.md)
 - [Model.Factory](docs/Factory.md)
 - [Model.GenericError](docs/GenericError.md)
 - [Model.GetDashboardRequest](docs/GetDashboardRequest.md)
 - [Model.GetPageRequest](docs/GetPageRequest.md)
 - [Model.GetProcessAiConfigRequest](docs/GetProcessAiConfigRequest.md)
 - [Model.Interval](docs/Interval.md)
 - [Model.IntervalBulkCreate](docs/IntervalBulkCreate.md)
 - [Model.IntervalBulkDelete](docs/IntervalBulkDelete.md)
 - [Model.IntervalBulkUpdate](docs/IntervalBulkUpdate.md)
 - [Model.IntervalMetadata](docs/IntervalMetadata.md)
 - [Model.IntervalType](docs/IntervalType.md)
 - [Model.IntervalTypeLineWorkflow](docs/IntervalTypeLineWorkflow.md)
 - [Model.IntervalTypeSet](docs/IntervalTypeSet.md)
 - [Model.IntervalTypeWorkflowType](docs/IntervalTypeWorkflowType.md)
 - [Model.Line](docs/Line.md)
 - [Model.LineAttribute](docs/LineAttribute.md)
 - [Model.Machine](docs/Machine.md)
 - [Model.MaintenanceWorkOrder](docs/MaintenanceWorkOrder.md)
 - [Model.Match](docs/Match.md)
 - [Model.Metric](docs/Metric.md)
 - [Model.MetricGroup](docs/MetricGroup.md)
 - [Model.MetricGroupLabel](docs/MetricGroupLabel.md)
 - [Model.MetricGroupMapping](docs/MetricGroupMapping.md)
 - [Model.MetricIntervalTypeMapping](docs/MetricIntervalTypeMapping.md)
 - [Model.MetricType](docs/MetricType.md)
 - [Model.OQLGeneratedMetric](docs/OQLGeneratedMetric.md)
 - [Model.OQLMacro](docs/OQLMacro.md)
 - [Model.OQLMacroRevision](docs/OQLMacroRevision.md)
 - [Model.OQLQuery](docs/OQLQuery.md)
 - [Model.Page](docs/Page.md)
 - [Model.PageComponent](docs/PageComponent.md)
 - [Model.PageComponentTemplate](docs/PageComponentTemplate.md)
 - [Model.PageRevision](docs/PageRevision.md)
 - [Model.PageRevisionStatus](docs/PageRevisionStatus.md)
 - [Model.PageTemplate](docs/PageTemplate.md)
 - [Model.ParameterError](docs/ParameterError.md)
 - [Model.ProcessAIConfig](docs/ProcessAIConfig.md)
 - [Model.Product](docs/Product.md)
 - [Model.ProductAttribute](docs/ProductAttribute.md)
 - [Model.ProductMapping](docs/ProductMapping.md)
 - [Model.PublishPageRequest](docs/PublishPageRequest.md)
 - [Model.QualitySchema](docs/QualitySchema.md)
 - [Model.QualityTest](docs/QualityTest.md)
 - [Model.RestoreActionSchemaRevisionRequest](docs/RestoreActionSchemaRevisionRequest.md)
 - [Model.RestoreOqlMacroRevisionRequest](docs/RestoreOqlMacroRevisionRequest.md)
 - [Model.RestorePageRevisionRequest](docs/RestorePageRevisionRequest.md)
 - [Model.RunMetadata](docs/RunMetadata.md)
 - [Model.ScheduledQuery](docs/ScheduledQuery.md)
 - [Model.ScheduledQueryTask](docs/ScheduledQueryTask.md)
 - [Model.ScheduledQueryTaskStatus](docs/ScheduledQueryTaskStatus.md)
 - [Model.ScrapCode](docs/ScrapCode.md)
 - [Model.ScrapYieldData](docs/ScrapYieldData.md)
 - [Model.ScrapYieldSchema](docs/ScrapYieldSchema.md)
 - [Model.SearchAlertsRequest](docs/SearchAlertsRequest.md)
 - [Model.SearchCalculatedMetricsRequest](docs/SearchCalculatedMetricsRequest.md)
 - [Model.SearchDashboardsRequest](docs/SearchDashboardsRequest.md)
 - [Model.SearchDevicesRequest](docs/SearchDevicesRequest.md)
 - [Model.SearchIntervalTypeLineWorkflowsRequest](docs/SearchIntervalTypeLineWorkflowsRequest.md)
 - [Model.SearchLineAttributes200ResponseInner](docs/SearchLineAttributes200ResponseInner.md)
 - [Model.SearchLineAttributesRequest](docs/SearchLineAttributesRequest.md)
 - [Model.SearchLines400Response](docs/SearchLines400Response.md)
 - [Model.SearchLines409Response](docs/SearchLines409Response.md)
 - [Model.SearchLines500Response](docs/SearchLines500Response.md)
 - [Model.SearchLinesByAttributeRequest](docs/SearchLinesByAttributeRequest.md)
 - [Model.SearchLinesByAttributeRequestConditionsInner](docs/SearchLinesByAttributeRequestConditionsInner.md)
 - [Model.SearchMachinesRequest](docs/SearchMachinesRequest.md)
 - [Model.SearchMaintenanceWorkOrdersRequest](docs/SearchMaintenanceWorkOrdersRequest.md)
 - [Model.SearchMetricIntervalTypeMappingsRequest](docs/SearchMetricIntervalTypeMappingsRequest.md)
 - [Model.SearchMetricsRequest](docs/SearchMetricsRequest.md)
 - [Model.SearchOqlGeneratedMetricsRequest](docs/SearchOqlGeneratedMetricsRequest.md)
 - [Model.SearchOqlMacroRevisionsRequest](docs/SearchOqlMacroRevisionsRequest.md)
 - [Model.SearchOqlMacrosRequest](docs/SearchOqlMacrosRequest.md)
 - [Model.SearchPageRevisionsRequest](docs/SearchPageRevisionsRequest.md)
 - [Model.SearchPagesRequest](docs/SearchPagesRequest.md)
 - [Model.SearchProcessAiConfigRevisionsRequest](docs/SearchProcessAiConfigRevisionsRequest.md)
 - [Model.SearchScheduledQueriesRequest](docs/SearchScheduledQueriesRequest.md)
 - [Model.SearchScheduledQueryTasksRequest](docs/SearchScheduledQueryTasksRequest.md)
 - [Model.SearchScrapCodesRequest](docs/SearchScrapCodesRequest.md)
 - [Model.SearchScrapYieldRequest](docs/SearchScrapYieldRequest.md)
 - [Model.SearchShiftGroupsRequest](docs/SearchShiftGroupsRequest.md)
 - [Model.SearchUnmappedTagsRequest](docs/SearchUnmappedTagsRequest.md)
 - [Model.SearchUnmappedTagsRequestDevicesInner](docs/SearchUnmappedTagsRequestDevicesInner.md)
 - [Model.SearchUsersRequest](docs/SearchUsersRequest.md)
 - [Model.SearchWindowedMetricTemplateFunctionsRequest](docs/SearchWindowedMetricTemplateFunctionsRequest.md)
 - [Model.SetActionSchemaRequest](docs/SetActionSchemaRequest.md)
 - [Model.SetAlertRequest](docs/SetAlertRequest.md)
 - [Model.SetAlertRequestSubscriptions](docs/SetAlertRequestSubscriptions.md)
 - [Model.SetCalculatedMetricRequest](docs/SetCalculatedMetricRequest.md)
 - [Model.SetCalculatedMetricRequestComponentsInner](docs/SetCalculatedMetricRequestComponentsInner.md)
 - [Model.SetCalculatedMetricRequestMachine](docs/SetCalculatedMetricRequestMachine.md)
 - [Model.SetDeviceRequest](docs/SetDeviceRequest.md)
 - [Model.SetFactoryRequest](docs/SetFactoryRequest.md)
 - [Model.SetIntervalTypeLineWorkflowsRequest](docs/SetIntervalTypeLineWorkflowsRequest.md)
 - [Model.SetIntervalTypeLineWorkflowsRequestWorkflowsInner](docs/SetIntervalTypeLineWorkflowsRequestWorkflowsInner.md)
 - [Model.SetLineAttributesRequest](docs/SetLineAttributesRequest.md)
 - [Model.SetLineRequest](docs/SetLineRequest.md)
 - [Model.SetMachineRequest](docs/SetMachineRequest.md)
 - [Model.SetMetricGroupLabelsRequest](docs/SetMetricGroupLabelsRequest.md)
 - [Model.SetMetricGroupMappingsRequest](docs/SetMetricGroupMappingsRequest.md)
 - [Model.SetMetricGroupRequest](docs/SetMetricGroupRequest.md)
 - [Model.SetMetricIntervalTypeMappingRequest](docs/SetMetricIntervalTypeMappingRequest.md)
 - [Model.SetMetricsRequest](docs/SetMetricsRequest.md)
 - [Model.SetMetricsRequestMetricsInner](docs/SetMetricsRequestMetricsInner.md)
 - [Model.SetOqlMacroRequest](docs/SetOqlMacroRequest.md)
 - [Model.SetPageRequest](docs/SetPageRequest.md)
 - [Model.SetPageRequestComponentsInner](docs/SetPageRequestComponentsInner.md)
 - [Model.SetPageRequestLabelsInner](docs/SetPageRequestLabelsInner.md)
 - [Model.SetPerformanceTargetRequest](docs/SetPerformanceTargetRequest.md)
 - [Model.SetProcessAiConfigRequest](docs/SetProcessAiConfigRequest.md)
 - [Model.SetScrapCodesRequest](docs/SetScrapCodesRequest.md)
 - [Model.SetScrapCodesRequestScrapCodesInner](docs/SetScrapCodesRequestScrapCodesInner.md)
 - [Model.SetScrapYieldRequest](docs/SetScrapYieldRequest.md)
 - [Model.Shift](docs/Shift.md)
 - [Model.ShiftGroup](docs/ShiftGroup.md)
 - [Model.StateCategory](docs/StateCategory.md)
 - [Model.StateCategoryDetail](docs/StateCategoryDetail.md)
 - [Model.StateCategorySearch](docs/StateCategorySearch.md)
 - [Model.StateCategorySet](docs/StateCategorySet.md)
 - [Model.StateCategoryType](docs/StateCategoryType.md)
 - [Model.StateMetadata](docs/StateMetadata.md)
 - [Model.StateReason](docs/StateReason.md)
 - [Model.StateReasonDetail](docs/StateReasonDetail.md)
 - [Model.StateReasonSearch](docs/StateReasonSearch.md)
 - [Model.StateReasonSet](docs/StateReasonSet.md)
 - [Model.Target](docs/Target.md)
 - [Model.Unit](docs/Unit.md)
 - [Model.UpdateDashboardModuleRequest](docs/UpdateDashboardModuleRequest.md)
 - [Model.UpdateDashboardRequest](docs/UpdateDashboardRequest.md)
 - [Model.UpdateFactoryUserRequest](docs/UpdateFactoryUserRequest.md)
 - [Model.UpdateStateReasonsRequest](docs/UpdateStateReasonsRequest.md)
 - [Model.UpdateUserRequest](docs/UpdateUserRequest.md)
 - [Model.User](docs/User.md)
 - [Model.UserTeam](docs/UserTeam.md)
 - [Model.UserType](docs/UserType.md)
 - [Model.WindowedMetric](docs/WindowedMetric.md)
 - [Model.WindowedMetricSourceMetricsInner](docs/WindowedMetricSourceMetricsInner.md)
 - [Model.WindowedMetricTemplateFunction](docs/WindowedMetricTemplateFunction.md)
 - [Model.WorkflowMode](docs/WorkflowMode.md)


<a id="documentation-for-authorization"></a>
## Documentation for Authorization


Authentication schemes defined for the API:
<a id="APIKeyAuth"></a>
### APIKeyAuth

- **Type**: API key
- **API key parameter name**: Authorization
- **Location**: HTTP header

