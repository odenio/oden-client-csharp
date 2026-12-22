/*
 * Oden API
 *
 * The Oden Private Partner API exposes RESTful API endpoints for clients to get, create and update data on the Oden Platform.  The API is based on the OpenAPI 3.0 specification. ### Current Version The URL, and host, for the current version is [https://api.oden.app/v2](https://api.oden.app/v2).  ### Oden's Data Model - **Organization**: This represents the Organization registered as an Oden customer. An organization has an associated collection of users, factories, lines, etc. This is the entity a specific authentication token is associated with. - **Asset** or **Machinegroup**: Assets, or machinegroups, are collections of machines, which may either be a **Factory** or a **Line**:   - **Factory**: Factories are collections of lines, representing a particular manufacturing location.     - **Line**: Lines are collections of machines, often representing a particular production line. Lines may also have **Products** mapped to them, indicating what is currently being manufactured by the specific line.       - **Machine**: Machines are the physical machines that make up a line - **Product**: Products capture what entities a manufacturer produces - **Interval**: An interval is a period of time that takes place on a manufacturing line and expresses some business concern. It's Oden's way of making metrics aggregatable, traceable, and relatable to a manufacturer.   - **Run**: A run is a production interval that labels a period of production as being work on some single product   - **Batch**: A batch is a production interval that represents a portion of a particular run   - **State**: A state is an interval that tracks the availability or utilization of a line     - **State Category**: A state category describes what state a line is in - such as ex. uptime, downtime, scrapping, etc.     - **State Reason**: A state reason describes why a line is in a particular state - such as \"maintenance\" being a reason for the category \"downtime\".   - **Custom**: A custom interval can track any other type of interval-based data a manufacturer might want to analyze. These are created on a per-factory basis. - **Target**: Targets specify values and upper/lower thresholds for metrics when specific products are running on specific lines - **Scrap/Yield**: Scrap/yield output specifies amount of produced product on a line during either a run or batch interval. Oden will categorize all output as either scrap or yield - as specified by the Scrap Yield Schema for a given factory. If you have other categories, like rework/blocked/off-grade, you must choose between categorizing those amounts as either good or bad production by specifying as scrap or yield. Clients may also add scrap codes (i.e., reasons) to a given Scrap Yield Data entry.   - **Scrap Code**: A scrap code is a code that explains the reason for a scrap/yield raw data input - such as \"Rework\" - **Quality Test**: Quality Tests are results of quality assurance tests done on site, and uploaded to Oden. They may be attached to a single Batch or Run. - **Metric**: Known in factories as \"tags\", metrics are the raw data that is collected by Oden from the machines and devices on the factory floor. - **Metric Group**: Metric groups are metrics that represent the same thing across different lines. They provide common display names for tags and allow labeling groups of tags as measuring key types of data like performance or production. - **Maintenance Work Order**: A maintenance work order can be used to track work orders maintained in MaintainX and associate them with an Oden line.   ### Best Practices Under the current implementation, the Oden API does not rate limit requests from clients.  However, rate limiting will be introduced in the near future and it is recommended that users design their API clients to not exceed a request rate of **one per second**.  ### Schema All v2 API access is over HTTPS and accessed from https://api.oden.app/v2 All data is sent and received as JSON.  API requests with duplicate keys will process only the data for the first key detected and ignore the rest, so it's not recommended. Batching multiple messages in this way is currently not possible.   - Example of duplicate key in JSON: {\"raw_data\":{\"scrap\":\"10\",\"scrap\":\"100\"}}  All timestamps are returned in [ISO 8601](https://en.wikipedia.org/wiki/ISO_8601#Times) format:    `YYYY-MM-DDTHH:MM:SSZ`  All durations are returned in [ISO 8601](https://en.wikipedia.org/wiki/ISO_8601#Times) format with the largest unit of time being the hour:     `PT[n]H[n]M[n]S`  All timestamps sent to the API in POST requests should be in ISO 8601 format. ### HTTP Verbs The ONLY HTTP call type (sometimes called *verb* or *method*) used within Oden's API is **POST**. There are three actions supported via a **POST**; call, search, set, and delete, together supporting CRUD operations;   - **search** requests are used to search for and *read* objects in the Oden Platform       - All Oden Objects may be uniquely identified by some combination of, or a single, parameter.         - Ex a `line` my be identified by either:           - `id`           - `name` AND `factory`   - **set** requests are used to *create* or *update* objects   - **delete** requests are used to *delete* objects. If a delete endpoint is not yet implemented for a given object, users may choose to update the values of a specific entity to null or 0 values.  ### URI Components All endpoints may be accessed with the URI pattern: `https://api.oden.app/v2/{object}/{action}`  Where:   - `object` is the name of the object being requested:        - `factory`, `quality_test`, `interval`, `line`, etc...   - `action` is the name of the action being requested     - `search` , `set` , `delete`  e.g. `https://api.oden.app/v2/factory/search`  # Authentication Clients can authenticate through the v2 API using a Token provided by Oden. Tokens are opaque strings similar to [Bearer](https://swagger.io/docs/specification/authentication/bearer-authentication/) tokens that the client must pass in the [HTTP Authorization request header](https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/Authorization) in every request. The syntax is as follows:  `Authorization: <type> <credentials>`  Where \\<type\\> is \"Token\" and \\<credentials\\> is the Token string. For example:  `Authorization: Token tokenStringProvidedByOden`  Authenticating with an invalid Token will return `401 Unauthorized Error`.  Authenticating with a Token that is not authorized to read requested data will return `403 Forbidden Error`.  Some endpoints may require requests to be broken out by machinegroup (i.e., line or factory) and the number of requests would scale accordingly. This multiplicity should be taken into consideration when deciding on the frequency the API client makes requests to the Oden endpoints.  To authenticate in this [UI](https://api.oden.app/v2/ui/), click the Lock icon, and copy/paste the token into the Authorize box. 
 *
 * The version of the OpenAPI document: 2.0.0
 * Contact: support@oden.io
 * Generated by: https://github.com/openapitools/openapi-generator.git
 */


using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using Oden.Client;
using Oden.Model;

namespace Oden.Api
{

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IDashboardsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Archive a dashboard
        /// </summary>
        /// <remarks>
        /// Archives (deletes) a dashboard by &#x60;id&#x60; together with all its modules, and returns the dashboard as it was. Its history is kept. Archiving a dashboard that is already archived is reported as not found.  Requires an organization admin token. You can only archive a private dashboard if you created it. A dashboard of another organization is reported as not found. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>Dashboard</returns>
        Dashboard ArchiveDashboard(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);

        /// <summary>
        /// Archive a dashboard
        /// </summary>
        /// <remarks>
        /// Archives (deletes) a dashboard by &#x60;id&#x60; together with all its modules, and returns the dashboard as it was. Its history is kept. Archiving a dashboard that is already archived is reported as not found.  Requires an organization admin token. You can only archive a private dashboard if you created it. A dashboard of another organization is reported as not found. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of Dashboard</returns>
        ApiResponse<Dashboard> ArchiveDashboardWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);
        /// <summary>
        /// Clone a dashboard into your organization
        /// </summary>
        /// <remarks>
        /// Creates a new dashboard in your organization that copies every module (OQL and legacy) of &#x60;source_dashboard_id&#x60;. The source must be a dashboard you can read with &#x60;get_dashboard&#x60;. The copy always belongs to your organization and you are its creator. Each call creates a new dashboard; it is not idempotent.  Required: &#x60;source_dashboard_id&#x60;, &#x60;name&#x60;. Optional: - &#x60;num_columns&#x60; (1-3), &#x60;description&#x60;, &#x60;variables&#x60;: copied from the   source when omitted. - &#x60;private&#x60; (default false). - &#x60;usergroup_ids&#x60;: teams that can see the copy; each must be a user   group of your organization. - &#x60;module_name_replacements&#x60;: renames copied modules, keyed by the   exact source module name. Module OQL is copied unchanged.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cloneDashboardRequest"></param>
        /// <returns>Dashboard</returns>
        Dashboard CloneDashboard(CloneDashboardRequest cloneDashboardRequest);

        /// <summary>
        /// Clone a dashboard into your organization
        /// </summary>
        /// <remarks>
        /// Creates a new dashboard in your organization that copies every module (OQL and legacy) of &#x60;source_dashboard_id&#x60;. The source must be a dashboard you can read with &#x60;get_dashboard&#x60;. The copy always belongs to your organization and you are its creator. Each call creates a new dashboard; it is not idempotent.  Required: &#x60;source_dashboard_id&#x60;, &#x60;name&#x60;. Optional: - &#x60;num_columns&#x60; (1-3), &#x60;description&#x60;, &#x60;variables&#x60;: copied from the   source when omitted. - &#x60;private&#x60; (default false). - &#x60;usergroup_ids&#x60;: teams that can see the copy; each must be a user   group of your organization. - &#x60;module_name_replacements&#x60;: renames copied modules, keyed by the   exact source module name. Module OQL is copied unchanged.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cloneDashboardRequest"></param>
        /// <returns>ApiResponse of Dashboard</returns>
        ApiResponse<Dashboard> CloneDashboardWithHttpInfo(CloneDashboardRequest cloneDashboardRequest);
        /// <summary>
        /// Create an empty dashboard
        /// </summary>
        /// <remarks>
        /// Creates a new dashboard with no modules in your organization, with you as its creator. Add modules with &#x60;create_dashboard_module&#x60;; to copy an existing dashboard use &#x60;clone_dashboard&#x60;. Each call creates a new dashboard; it is not idempotent.  Required: &#x60;name&#x60;. Optional: &#x60;description&#x60;, &#x60;private&#x60; (default false), &#x60;num_columns&#x60; (1-3, default 2), &#x60;variables&#x60;, and &#x60;usergroup_ids&#x60; (teams that can see it; each must be a user group of your organization).  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createDashboardRequest"></param>
        /// <returns>Dashboard</returns>
        Dashboard CreateDashboard(CreateDashboardRequest createDashboardRequest);

        /// <summary>
        /// Create an empty dashboard
        /// </summary>
        /// <remarks>
        /// Creates a new dashboard with no modules in your organization, with you as its creator. Add modules with &#x60;create_dashboard_module&#x60;; to copy an existing dashboard use &#x60;clone_dashboard&#x60;. Each call creates a new dashboard; it is not idempotent.  Required: &#x60;name&#x60;. Optional: &#x60;description&#x60;, &#x60;private&#x60; (default false), &#x60;num_columns&#x60; (1-3, default 2), &#x60;variables&#x60;, and &#x60;usergroup_ids&#x60; (teams that can see it; each must be a user group of your organization).  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createDashboardRequest"></param>
        /// <returns>ApiResponse of Dashboard</returns>
        ApiResponse<Dashboard> CreateDashboardWithHttpInfo(CreateDashboardRequest createDashboardRequest);
        /// <summary>
        /// Add an OQL module to a dashboard
        /// </summary>
        /// <remarks>
        /// Adds a new OQL (v2) module to an existing dashboard. Each call creates a new module; it is not idempotent. Validate the OQL with &#x60;run_oql_query&#x60; first.  Required: &#x60;dashboard_id&#x60;, &#x60;name&#x60;, &#x60;statement&#x60;, &#x60;visualization&#x60;. Layout: &#x60;row&#x60; (default 0), &#x60;col&#x60; (0-based, default 0) and &#x60;num_columns&#x60; (default 1) must fit the dashboard&#39;s column count: &#x60;col &lt; dashboard.num_columns&#x60; and &#x60;col + num_columns &lt;&#x3D; dashboard.num_columns&#x60;. &#x60;options&#x60; is the visualization&#39;s options, as a JSON object or a JSON-encoded string.  Requires an organization admin token. You can only change a private dashboard if you created it. &#x60;question&#x60; and &#x60;interpretation&#x60; can only be set by Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createDashboardModuleRequest"></param>
        /// <returns>DashboardModule</returns>
        DashboardModule CreateDashboardModule(CreateDashboardModuleRequest createDashboardModuleRequest);

        /// <summary>
        /// Add an OQL module to a dashboard
        /// </summary>
        /// <remarks>
        /// Adds a new OQL (v2) module to an existing dashboard. Each call creates a new module; it is not idempotent. Validate the OQL with &#x60;run_oql_query&#x60; first.  Required: &#x60;dashboard_id&#x60;, &#x60;name&#x60;, &#x60;statement&#x60;, &#x60;visualization&#x60;. Layout: &#x60;row&#x60; (default 0), &#x60;col&#x60; (0-based, default 0) and &#x60;num_columns&#x60; (default 1) must fit the dashboard&#39;s column count: &#x60;col &lt; dashboard.num_columns&#x60; and &#x60;col + num_columns &lt;&#x3D; dashboard.num_columns&#x60;. &#x60;options&#x60; is the visualization&#39;s options, as a JSON object or a JSON-encoded string.  Requires an organization admin token. You can only change a private dashboard if you created it. &#x60;question&#x60; and &#x60;interpretation&#x60; can only be set by Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createDashboardModuleRequest"></param>
        /// <returns>ApiResponse of DashboardModule</returns>
        ApiResponse<DashboardModule> CreateDashboardModuleWithHttpInfo(CreateDashboardModuleRequest createDashboardModuleRequest);
        /// <summary>
        /// Delete an OQL dashboard module
        /// </summary>
        /// <remarks>
        /// Removes an OQL (v2) module from its dashboard by &#x60;id&#x60; and returns the module as it was. The module&#39;s history is kept. Deleting a module that is already deleted, or a legacy (v1) module, is reported as not found.  Requires an organization admin token. You can only change a private dashboard if you created it. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>DashboardModule</returns>
        DashboardModule DeleteDashboardModule(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);

        /// <summary>
        /// Delete an OQL dashboard module
        /// </summary>
        /// <remarks>
        /// Removes an OQL (v2) module from its dashboard by &#x60;id&#x60; and returns the module as it was. The module&#39;s history is kept. Deleting a module that is already deleted, or a legacy (v1) module, is reported as not found.  Requires an organization admin token. You can only change a private dashboard if you created it. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of DashboardModule</returns>
        ApiResponse<DashboardModule> DeleteDashboardModuleWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);
        /// <summary>
        /// Execute a dashboard
        /// </summary>
        /// <remarks>
        /// Execute every module in a dashboard with shared time-range and filter overrides, returning the columns and rows produced by each module.  Modules execute in parallel and are reported in the dashboard&#39;s stored module order. Per-module failures (parse, dispatch) land in the &#x60;error&#x60; field of that module&#39;s result; siblings continue to run.  Known v1 limitations: - Template variables (&#x60;{var_name}&#x60; in stored OQL) are not substituted   server-side. Modules containing unsubstituted placeholders will   fail at parse time. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dashboardExecuteRequest"></param>
        /// <returns>List&lt;DashboardExecuteResult&gt;</returns>
        List<DashboardExecuteResult> ExecuteDashboard(DashboardExecuteRequest dashboardExecuteRequest);

        /// <summary>
        /// Execute a dashboard
        /// </summary>
        /// <remarks>
        /// Execute every module in a dashboard with shared time-range and filter overrides, returning the columns and rows produced by each module.  Modules execute in parallel and are reported in the dashboard&#39;s stored module order. Per-module failures (parse, dispatch) land in the &#x60;error&#x60; field of that module&#39;s result; siblings continue to run.  Known v1 limitations: - Template variables (&#x60;{var_name}&#x60; in stored OQL) are not substituted   server-side. Modules containing unsubstituted placeholders will   fail at parse time. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dashboardExecuteRequest"></param>
        /// <returns>ApiResponse of List&lt;DashboardExecuteResult&gt;</returns>
        ApiResponse<List<DashboardExecuteResult>> ExecuteDashboardWithHttpInfo(DashboardExecuteRequest dashboardExecuteRequest);
        /// <summary>
        /// Get a dashboard and its modules
        /// </summary>
        /// <remarks>
        /// Returns one dashboard&#39;s metadata (name, description, column count, privacy, variables, creator) and its OQL (v2) modules with their full statement, visualization, options and grid layout. Modules are ordered top-to-bottom, left-to-right. Legacy (v1, non-OQL) modules are not included.  &#x60;dashboard.id&#x60; is required. Find it with &#x60;search_dashboards&#x60;, or in the dashboard&#39;s URL in the Oden app.  Requires an organization admin token. A dashboard of another organization is reported as not found. &#x60;question&#x60; and &#x60;interpretation&#x60; on modules are only returned to Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getDashboardRequest"></param>
        /// <returns>Dashboard</returns>
        Dashboard GetDashboard(GetDashboardRequest getDashboardRequest);

        /// <summary>
        /// Get a dashboard and its modules
        /// </summary>
        /// <remarks>
        /// Returns one dashboard&#39;s metadata (name, description, column count, privacy, variables, creator) and its OQL (v2) modules with their full statement, visualization, options and grid layout. Modules are ordered top-to-bottom, left-to-right. Legacy (v1, non-OQL) modules are not included.  &#x60;dashboard.id&#x60; is required. Find it with &#x60;search_dashboards&#x60;, or in the dashboard&#39;s URL in the Oden app.  Requires an organization admin token. A dashboard of another organization is reported as not found. &#x60;question&#x60; and &#x60;interpretation&#x60; on modules are only returned to Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getDashboardRequest"></param>
        /// <returns>ApiResponse of Dashboard</returns>
        ApiResponse<Dashboard> GetDashboardWithHttpInfo(GetDashboardRequest getDashboardRequest);
        /// <summary>
        /// List the dashboards you can see
        /// </summary>
        /// <remarks>
        /// Lists the active dashboards of your organization that you can see, without their modules (use &#x60;get_dashboard&#x60; for those). Filter with &#x60;name_contains&#x60; (case-insensitive); omit it to list all. Results are ordered by creation time.  Visibility follows the Oden app&#39;s dashboard list: - Private dashboards are only listed for their creator. - Organization admins and Oden admins see every other dashboard. - Other users see a non-private dashboard only when it has no teams   (&#x60;usergroups&#x60;) or they belong to one of its teams.  Any user of the organization can search; reading a dashboard&#39;s modules with &#x60;get_dashboard&#x60; still requires an organization admin. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchDashboardsRequest"></param>
        /// <returns>List&lt;Dashboard&gt;</returns>
        List<Dashboard> SearchDashboards(SearchDashboardsRequest searchDashboardsRequest);

        /// <summary>
        /// List the dashboards you can see
        /// </summary>
        /// <remarks>
        /// Lists the active dashboards of your organization that you can see, without their modules (use &#x60;get_dashboard&#x60; for those). Filter with &#x60;name_contains&#x60; (case-insensitive); omit it to list all. Results are ordered by creation time.  Visibility follows the Oden app&#39;s dashboard list: - Private dashboards are only listed for their creator. - Organization admins and Oden admins see every other dashboard. - Other users see a non-private dashboard only when it has no teams   (&#x60;usergroups&#x60;) or they belong to one of its teams.  Any user of the organization can search; reading a dashboard&#39;s modules with &#x60;get_dashboard&#x60; still requires an organization admin. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchDashboardsRequest"></param>
        /// <returns>ApiResponse of List&lt;Dashboard&gt;</returns>
        ApiResponse<List<Dashboard>> SearchDashboardsWithHttpInfo(SearchDashboardsRequest searchDashboardsRequest);
        /// <summary>
        /// Update a dashboard&#39;s settings
        /// </summary>
        /// <remarks>
        /// Updates a dashboard&#39;s &#x60;name&#x60;, &#x60;description&#x60;, &#x60;private&#x60;, &#x60;num_columns&#x60;, &#x60;variables&#x60; and teams (&#x60;usergroup_ids&#x60;) by &#x60;id&#x60;. Fields you omit keep their current value; &#x60;description: \&quot;\&quot;&#x60; clears the description, &#x60;usergroup_ids: []&#x60; detaches every team. Modules are not changed; use the &#x60;*_dashboard_module&#x60; endpoints for those.  &#x60;num_columns&#x60; (1-3) cannot be smaller than the columns the dashboard&#39;s modules already use (400). &#x60;usergroup_ids&#x60; must be user groups of the dashboard&#39;s organization.  Requires an organization admin token. You can only change a private dashboard if you created it. A dashboard of another organization is reported as not found. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateDashboardRequest"></param>
        /// <returns>Dashboard</returns>
        Dashboard UpdateDashboard(UpdateDashboardRequest updateDashboardRequest);

        /// <summary>
        /// Update a dashboard&#39;s settings
        /// </summary>
        /// <remarks>
        /// Updates a dashboard&#39;s &#x60;name&#x60;, &#x60;description&#x60;, &#x60;private&#x60;, &#x60;num_columns&#x60;, &#x60;variables&#x60; and teams (&#x60;usergroup_ids&#x60;) by &#x60;id&#x60;. Fields you omit keep their current value; &#x60;description: \&quot;\&quot;&#x60; clears the description, &#x60;usergroup_ids: []&#x60; detaches every team. Modules are not changed; use the &#x60;*_dashboard_module&#x60; endpoints for those.  &#x60;num_columns&#x60; (1-3) cannot be smaller than the columns the dashboard&#39;s modules already use (400). &#x60;usergroup_ids&#x60; must be user groups of the dashboard&#39;s organization.  Requires an organization admin token. You can only change a private dashboard if you created it. A dashboard of another organization is reported as not found. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateDashboardRequest"></param>
        /// <returns>ApiResponse of Dashboard</returns>
        ApiResponse<Dashboard> UpdateDashboardWithHttpInfo(UpdateDashboardRequest updateDashboardRequest);
        /// <summary>
        /// Update an OQL dashboard module
        /// </summary>
        /// <remarks>
        /// Updates an OQL (v2) module by &#x60;id&#x60;. Fields you omit keep their current value; send &#x60;description: \&quot;\&quot;&#x60; to clear the description. Legacy (v1) modules cannot be updated here and are reported as not found.  The resulting &#x60;col&#x60; / &#x60;num_columns&#x60; must fit the dashboard&#39;s column count (see &#x60;create_dashboard_module&#x60;).  Requires an organization admin token. You can only change a private dashboard if you created it. &#x60;question&#x60; and &#x60;interpretation&#x60; can only be set by Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateDashboardModuleRequest"></param>
        /// <returns>DashboardModule</returns>
        DashboardModule UpdateDashboardModule(UpdateDashboardModuleRequest updateDashboardModuleRequest);

        /// <summary>
        /// Update an OQL dashboard module
        /// </summary>
        /// <remarks>
        /// Updates an OQL (v2) module by &#x60;id&#x60;. Fields you omit keep their current value; send &#x60;description: \&quot;\&quot;&#x60; to clear the description. Legacy (v1) modules cannot be updated here and are reported as not found.  The resulting &#x60;col&#x60; / &#x60;num_columns&#x60; must fit the dashboard&#39;s column count (see &#x60;create_dashboard_module&#x60;).  Requires an organization admin token. You can only change a private dashboard if you created it. &#x60;question&#x60; and &#x60;interpretation&#x60; can only be set by Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateDashboardModuleRequest"></param>
        /// <returns>ApiResponse of DashboardModule</returns>
        ApiResponse<DashboardModule> UpdateDashboardModuleWithHttpInfo(UpdateDashboardModuleRequest updateDashboardModuleRequest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IDashboardsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Archive a dashboard
        /// </summary>
        /// <remarks>
        /// Archives (deletes) a dashboard by &#x60;id&#x60; together with all its modules, and returns the dashboard as it was. Its history is kept. Archiving a dashboard that is already archived is reported as not found.  Requires an organization admin token. You can only archive a private dashboard if you created it. A dashboard of another organization is reported as not found. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Dashboard</returns>
        System.Threading.Tasks.Task<Dashboard> ArchiveDashboardAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Archive a dashboard
        /// </summary>
        /// <remarks>
        /// Archives (deletes) a dashboard by &#x60;id&#x60; together with all its modules, and returns the dashboard as it was. Its history is kept. Archiving a dashboard that is already archived is reported as not found.  Requires an organization admin token. You can only archive a private dashboard if you created it. A dashboard of another organization is reported as not found. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Dashboard)</returns>
        System.Threading.Tasks.Task<ApiResponse<Dashboard>> ArchiveDashboardWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Clone a dashboard into your organization
        /// </summary>
        /// <remarks>
        /// Creates a new dashboard in your organization that copies every module (OQL and legacy) of &#x60;source_dashboard_id&#x60;. The source must be a dashboard you can read with &#x60;get_dashboard&#x60;. The copy always belongs to your organization and you are its creator. Each call creates a new dashboard; it is not idempotent.  Required: &#x60;source_dashboard_id&#x60;, &#x60;name&#x60;. Optional: - &#x60;num_columns&#x60; (1-3), &#x60;description&#x60;, &#x60;variables&#x60;: copied from the   source when omitted. - &#x60;private&#x60; (default false). - &#x60;usergroup_ids&#x60;: teams that can see the copy; each must be a user   group of your organization. - &#x60;module_name_replacements&#x60;: renames copied modules, keyed by the   exact source module name. Module OQL is copied unchanged.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cloneDashboardRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Dashboard</returns>
        System.Threading.Tasks.Task<Dashboard> CloneDashboardAsync(CloneDashboardRequest cloneDashboardRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Clone a dashboard into your organization
        /// </summary>
        /// <remarks>
        /// Creates a new dashboard in your organization that copies every module (OQL and legacy) of &#x60;source_dashboard_id&#x60;. The source must be a dashboard you can read with &#x60;get_dashboard&#x60;. The copy always belongs to your organization and you are its creator. Each call creates a new dashboard; it is not idempotent.  Required: &#x60;source_dashboard_id&#x60;, &#x60;name&#x60;. Optional: - &#x60;num_columns&#x60; (1-3), &#x60;description&#x60;, &#x60;variables&#x60;: copied from the   source when omitted. - &#x60;private&#x60; (default false). - &#x60;usergroup_ids&#x60;: teams that can see the copy; each must be a user   group of your organization. - &#x60;module_name_replacements&#x60;: renames copied modules, keyed by the   exact source module name. Module OQL is copied unchanged.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cloneDashboardRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Dashboard)</returns>
        System.Threading.Tasks.Task<ApiResponse<Dashboard>> CloneDashboardWithHttpInfoAsync(CloneDashboardRequest cloneDashboardRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create an empty dashboard
        /// </summary>
        /// <remarks>
        /// Creates a new dashboard with no modules in your organization, with you as its creator. Add modules with &#x60;create_dashboard_module&#x60;; to copy an existing dashboard use &#x60;clone_dashboard&#x60;. Each call creates a new dashboard; it is not idempotent.  Required: &#x60;name&#x60;. Optional: &#x60;description&#x60;, &#x60;private&#x60; (default false), &#x60;num_columns&#x60; (1-3, default 2), &#x60;variables&#x60;, and &#x60;usergroup_ids&#x60; (teams that can see it; each must be a user group of your organization).  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createDashboardRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Dashboard</returns>
        System.Threading.Tasks.Task<Dashboard> CreateDashboardAsync(CreateDashboardRequest createDashboardRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create an empty dashboard
        /// </summary>
        /// <remarks>
        /// Creates a new dashboard with no modules in your organization, with you as its creator. Add modules with &#x60;create_dashboard_module&#x60;; to copy an existing dashboard use &#x60;clone_dashboard&#x60;. Each call creates a new dashboard; it is not idempotent.  Required: &#x60;name&#x60;. Optional: &#x60;description&#x60;, &#x60;private&#x60; (default false), &#x60;num_columns&#x60; (1-3, default 2), &#x60;variables&#x60;, and &#x60;usergroup_ids&#x60; (teams that can see it; each must be a user group of your organization).  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createDashboardRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Dashboard)</returns>
        System.Threading.Tasks.Task<ApiResponse<Dashboard>> CreateDashboardWithHttpInfoAsync(CreateDashboardRequest createDashboardRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add an OQL module to a dashboard
        /// </summary>
        /// <remarks>
        /// Adds a new OQL (v2) module to an existing dashboard. Each call creates a new module; it is not idempotent. Validate the OQL with &#x60;run_oql_query&#x60; first.  Required: &#x60;dashboard_id&#x60;, &#x60;name&#x60;, &#x60;statement&#x60;, &#x60;visualization&#x60;. Layout: &#x60;row&#x60; (default 0), &#x60;col&#x60; (0-based, default 0) and &#x60;num_columns&#x60; (default 1) must fit the dashboard&#39;s column count: &#x60;col &lt; dashboard.num_columns&#x60; and &#x60;col + num_columns &lt;&#x3D; dashboard.num_columns&#x60;. &#x60;options&#x60; is the visualization&#39;s options, as a JSON object or a JSON-encoded string.  Requires an organization admin token. You can only change a private dashboard if you created it. &#x60;question&#x60; and &#x60;interpretation&#x60; can only be set by Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createDashboardModuleRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DashboardModule</returns>
        System.Threading.Tasks.Task<DashboardModule> CreateDashboardModuleAsync(CreateDashboardModuleRequest createDashboardModuleRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Add an OQL module to a dashboard
        /// </summary>
        /// <remarks>
        /// Adds a new OQL (v2) module to an existing dashboard. Each call creates a new module; it is not idempotent. Validate the OQL with &#x60;run_oql_query&#x60; first.  Required: &#x60;dashboard_id&#x60;, &#x60;name&#x60;, &#x60;statement&#x60;, &#x60;visualization&#x60;. Layout: &#x60;row&#x60; (default 0), &#x60;col&#x60; (0-based, default 0) and &#x60;num_columns&#x60; (default 1) must fit the dashboard&#39;s column count: &#x60;col &lt; dashboard.num_columns&#x60; and &#x60;col + num_columns &lt;&#x3D; dashboard.num_columns&#x60;. &#x60;options&#x60; is the visualization&#39;s options, as a JSON object or a JSON-encoded string.  Requires an organization admin token. You can only change a private dashboard if you created it. &#x60;question&#x60; and &#x60;interpretation&#x60; can only be set by Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createDashboardModuleRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DashboardModule)</returns>
        System.Threading.Tasks.Task<ApiResponse<DashboardModule>> CreateDashboardModuleWithHttpInfoAsync(CreateDashboardModuleRequest createDashboardModuleRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete an OQL dashboard module
        /// </summary>
        /// <remarks>
        /// Removes an OQL (v2) module from its dashboard by &#x60;id&#x60; and returns the module as it was. The module&#39;s history is kept. Deleting a module that is already deleted, or a legacy (v1) module, is reported as not found.  Requires an organization admin token. You can only change a private dashboard if you created it. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DashboardModule</returns>
        System.Threading.Tasks.Task<DashboardModule> DeleteDashboardModuleAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete an OQL dashboard module
        /// </summary>
        /// <remarks>
        /// Removes an OQL (v2) module from its dashboard by &#x60;id&#x60; and returns the module as it was. The module&#39;s history is kept. Deleting a module that is already deleted, or a legacy (v1) module, is reported as not found.  Requires an organization admin token. You can only change a private dashboard if you created it. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DashboardModule)</returns>
        System.Threading.Tasks.Task<ApiResponse<DashboardModule>> DeleteDashboardModuleWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Execute a dashboard
        /// </summary>
        /// <remarks>
        /// Execute every module in a dashboard with shared time-range and filter overrides, returning the columns and rows produced by each module.  Modules execute in parallel and are reported in the dashboard&#39;s stored module order. Per-module failures (parse, dispatch) land in the &#x60;error&#x60; field of that module&#39;s result; siblings continue to run.  Known v1 limitations: - Template variables (&#x60;{var_name}&#x60; in stored OQL) are not substituted   server-side. Modules containing unsubstituted placeholders will   fail at parse time. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dashboardExecuteRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;DashboardExecuteResult&gt;</returns>
        System.Threading.Tasks.Task<List<DashboardExecuteResult>> ExecuteDashboardAsync(DashboardExecuteRequest dashboardExecuteRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Execute a dashboard
        /// </summary>
        /// <remarks>
        /// Execute every module in a dashboard with shared time-range and filter overrides, returning the columns and rows produced by each module.  Modules execute in parallel and are reported in the dashboard&#39;s stored module order. Per-module failures (parse, dispatch) land in the &#x60;error&#x60; field of that module&#39;s result; siblings continue to run.  Known v1 limitations: - Template variables (&#x60;{var_name}&#x60; in stored OQL) are not substituted   server-side. Modules containing unsubstituted placeholders will   fail at parse time. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dashboardExecuteRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;DashboardExecuteResult&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<DashboardExecuteResult>>> ExecuteDashboardWithHttpInfoAsync(DashboardExecuteRequest dashboardExecuteRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a dashboard and its modules
        /// </summary>
        /// <remarks>
        /// Returns one dashboard&#39;s metadata (name, description, column count, privacy, variables, creator) and its OQL (v2) modules with their full statement, visualization, options and grid layout. Modules are ordered top-to-bottom, left-to-right. Legacy (v1, non-OQL) modules are not included.  &#x60;dashboard.id&#x60; is required. Find it with &#x60;search_dashboards&#x60;, or in the dashboard&#39;s URL in the Oden app.  Requires an organization admin token. A dashboard of another organization is reported as not found. &#x60;question&#x60; and &#x60;interpretation&#x60; on modules are only returned to Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getDashboardRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Dashboard</returns>
        System.Threading.Tasks.Task<Dashboard> GetDashboardAsync(GetDashboardRequest getDashboardRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a dashboard and its modules
        /// </summary>
        /// <remarks>
        /// Returns one dashboard&#39;s metadata (name, description, column count, privacy, variables, creator) and its OQL (v2) modules with their full statement, visualization, options and grid layout. Modules are ordered top-to-bottom, left-to-right. Legacy (v1, non-OQL) modules are not included.  &#x60;dashboard.id&#x60; is required. Find it with &#x60;search_dashboards&#x60;, or in the dashboard&#39;s URL in the Oden app.  Requires an organization admin token. A dashboard of another organization is reported as not found. &#x60;question&#x60; and &#x60;interpretation&#x60; on modules are only returned to Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getDashboardRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Dashboard)</returns>
        System.Threading.Tasks.Task<ApiResponse<Dashboard>> GetDashboardWithHttpInfoAsync(GetDashboardRequest getDashboardRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List the dashboards you can see
        /// </summary>
        /// <remarks>
        /// Lists the active dashboards of your organization that you can see, without their modules (use &#x60;get_dashboard&#x60; for those). Filter with &#x60;name_contains&#x60; (case-insensitive); omit it to list all. Results are ordered by creation time.  Visibility follows the Oden app&#39;s dashboard list: - Private dashboards are only listed for their creator. - Organization admins and Oden admins see every other dashboard. - Other users see a non-private dashboard only when it has no teams   (&#x60;usergroups&#x60;) or they belong to one of its teams.  Any user of the organization can search; reading a dashboard&#39;s modules with &#x60;get_dashboard&#x60; still requires an organization admin. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchDashboardsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Dashboard&gt;</returns>
        System.Threading.Tasks.Task<List<Dashboard>> SearchDashboardsAsync(SearchDashboardsRequest searchDashboardsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List the dashboards you can see
        /// </summary>
        /// <remarks>
        /// Lists the active dashboards of your organization that you can see, without their modules (use &#x60;get_dashboard&#x60; for those). Filter with &#x60;name_contains&#x60; (case-insensitive); omit it to list all. Results are ordered by creation time.  Visibility follows the Oden app&#39;s dashboard list: - Private dashboards are only listed for their creator. - Organization admins and Oden admins see every other dashboard. - Other users see a non-private dashboard only when it has no teams   (&#x60;usergroups&#x60;) or they belong to one of its teams.  Any user of the organization can search; reading a dashboard&#39;s modules with &#x60;get_dashboard&#x60; still requires an organization admin. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchDashboardsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Dashboard&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Dashboard>>> SearchDashboardsWithHttpInfoAsync(SearchDashboardsRequest searchDashboardsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a dashboard&#39;s settings
        /// </summary>
        /// <remarks>
        /// Updates a dashboard&#39;s &#x60;name&#x60;, &#x60;description&#x60;, &#x60;private&#x60;, &#x60;num_columns&#x60;, &#x60;variables&#x60; and teams (&#x60;usergroup_ids&#x60;) by &#x60;id&#x60;. Fields you omit keep their current value; &#x60;description: \&quot;\&quot;&#x60; clears the description, &#x60;usergroup_ids: []&#x60; detaches every team. Modules are not changed; use the &#x60;*_dashboard_module&#x60; endpoints for those.  &#x60;num_columns&#x60; (1-3) cannot be smaller than the columns the dashboard&#39;s modules already use (400). &#x60;usergroup_ids&#x60; must be user groups of the dashboard&#39;s organization.  Requires an organization admin token. You can only change a private dashboard if you created it. A dashboard of another organization is reported as not found. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateDashboardRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Dashboard</returns>
        System.Threading.Tasks.Task<Dashboard> UpdateDashboardAsync(UpdateDashboardRequest updateDashboardRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update a dashboard&#39;s settings
        /// </summary>
        /// <remarks>
        /// Updates a dashboard&#39;s &#x60;name&#x60;, &#x60;description&#x60;, &#x60;private&#x60;, &#x60;num_columns&#x60;, &#x60;variables&#x60; and teams (&#x60;usergroup_ids&#x60;) by &#x60;id&#x60;. Fields you omit keep their current value; &#x60;description: \&quot;\&quot;&#x60; clears the description, &#x60;usergroup_ids: []&#x60; detaches every team. Modules are not changed; use the &#x60;*_dashboard_module&#x60; endpoints for those.  &#x60;num_columns&#x60; (1-3) cannot be smaller than the columns the dashboard&#39;s modules already use (400). &#x60;usergroup_ids&#x60; must be user groups of the dashboard&#39;s organization.  Requires an organization admin token. You can only change a private dashboard if you created it. A dashboard of another organization is reported as not found. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateDashboardRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Dashboard)</returns>
        System.Threading.Tasks.Task<ApiResponse<Dashboard>> UpdateDashboardWithHttpInfoAsync(UpdateDashboardRequest updateDashboardRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an OQL dashboard module
        /// </summary>
        /// <remarks>
        /// Updates an OQL (v2) module by &#x60;id&#x60;. Fields you omit keep their current value; send &#x60;description: \&quot;\&quot;&#x60; to clear the description. Legacy (v1) modules cannot be updated here and are reported as not found.  The resulting &#x60;col&#x60; / &#x60;num_columns&#x60; must fit the dashboard&#39;s column count (see &#x60;create_dashboard_module&#x60;).  Requires an organization admin token. You can only change a private dashboard if you created it. &#x60;question&#x60; and &#x60;interpretation&#x60; can only be set by Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateDashboardModuleRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DashboardModule</returns>
        System.Threading.Tasks.Task<DashboardModule> UpdateDashboardModuleAsync(UpdateDashboardModuleRequest updateDashboardModuleRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update an OQL dashboard module
        /// </summary>
        /// <remarks>
        /// Updates an OQL (v2) module by &#x60;id&#x60;. Fields you omit keep their current value; send &#x60;description: \&quot;\&quot;&#x60; to clear the description. Legacy (v1) modules cannot be updated here and are reported as not found.  The resulting &#x60;col&#x60; / &#x60;num_columns&#x60; must fit the dashboard&#39;s column count (see &#x60;create_dashboard_module&#x60;).  Requires an organization admin token. You can only change a private dashboard if you created it. &#x60;question&#x60; and &#x60;interpretation&#x60; can only be set by Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateDashboardModuleRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DashboardModule)</returns>
        System.Threading.Tasks.Task<ApiResponse<DashboardModule>> UpdateDashboardModuleWithHttpInfoAsync(UpdateDashboardModuleRequest updateDashboardModuleRequest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IDashboardsApi : IDashboardsApiSync, IDashboardsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class DashboardsApi : IDisposable, IDashboardsApi
    {
        private Oden.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public DashboardsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public DashboardsApi(string basePath)
        {
            this.Configuration = Oden.Client.Configuration.MergeConfigurations(
                Oden.Client.GlobalConfiguration.Instance,
                new Oden.Client.Configuration { BasePath = basePath }
            );
            this.ApiClient = new Oden.Client.ApiClient(this.Configuration.BasePath);
            this.Client =  this.ApiClient;
            this.AsynchronousClient = this.ApiClient;
            this.ExceptionFactory = Oden.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public DashboardsApi(Oden.Client.Configuration configuration)
        {
            if (configuration == null) throw new ArgumentNullException("configuration");

            this.Configuration = Oden.Client.Configuration.MergeConfigurations(
                Oden.Client.GlobalConfiguration.Instance,
                configuration
            );
            this.ApiClient = new Oden.Client.ApiClient(this.Configuration.BasePath);
            this.Client = this.ApiClient;
            this.AsynchronousClient = this.ApiClient;
            ExceptionFactory = Oden.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public DashboardsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public DashboardsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
        {
            if (client == null) throw new ArgumentNullException("client");

            this.Configuration = Oden.Client.Configuration.MergeConfigurations(
                Oden.Client.GlobalConfiguration.Instance,
                new Oden.Client.Configuration { BasePath = basePath }
            );
            this.ApiClient = new Oden.Client.ApiClient(client, this.Configuration.BasePath, handler);
            this.Client =  this.ApiClient;
            this.AsynchronousClient = this.ApiClient;
            this.ExceptionFactory = Oden.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardsApi"/> class using Configuration object.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public DashboardsApi(HttpClient client, Oden.Client.Configuration configuration, HttpClientHandler handler = null)
        {
            if (configuration == null) throw new ArgumentNullException("configuration");
            if (client == null) throw new ArgumentNullException("client");

            this.Configuration = Oden.Client.Configuration.MergeConfigurations(
                Oden.Client.GlobalConfiguration.Instance,
                configuration
            );
            this.ApiClient = new Oden.Client.ApiClient(client, this.Configuration.BasePath, handler);
            this.Client = this.ApiClient;
            this.AsynchronousClient = this.ApiClient;
            ExceptionFactory = Oden.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public DashboardsApi(Oden.Client.ISynchronousClient client, Oden.Client.IAsynchronousClient asyncClient, Oden.Client.IReadableConfiguration configuration)
        {
            if (client == null) throw new ArgumentNullException("client");
            if (asyncClient == null) throw new ArgumentNullException("asyncClient");
            if (configuration == null) throw new ArgumentNullException("configuration");

            this.Client = client;
            this.AsynchronousClient = asyncClient;
            this.Configuration = configuration;
            this.ExceptionFactory = Oden.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// Disposes resources if they were created by us
        /// </summary>
        public void Dispose()
        {
            this.ApiClient?.Dispose();
        }

        /// <summary>
        /// Holds the ApiClient if created
        /// </summary>
        public Oden.Client.ApiClient ApiClient { get; set; } = null;

        /// <summary>
        /// The client for accessing this underlying API asynchronously.
        /// </summary>
        public Oden.Client.IAsynchronousClient AsynchronousClient { get; set; }

        /// <summary>
        /// The client for accessing this underlying API synchronously.
        /// </summary>
        public Oden.Client.ISynchronousClient Client { get; set; }

        /// <summary>
        /// Gets the base path of the API client.
        /// </summary>
        /// <value>The base path</value>
        public string GetBasePath()
        {
            return this.Configuration.BasePath;
        }

        /// <summary>
        /// Gets or sets the configuration object
        /// </summary>
        /// <value>An instance of the Configuration</value>
        public Oden.Client.IReadableConfiguration Configuration { get; set; }

        /// <summary>
        /// Provides a factory method hook for the creation of exceptions.
        /// </summary>
        public Oden.Client.ExceptionFactory ExceptionFactory
        {
            get
            {
                if (_exceptionFactory != null && _exceptionFactory.GetInvocationList().Length > 1)
                {
                    throw new InvalidOperationException("Multicast delegate for ExceptionFactory is unsupported.");
                }
                return _exceptionFactory;
            }
            set { _exceptionFactory = value; }
        }

        /// <summary>
        /// Archive a dashboard Archives (deletes) a dashboard by &#x60;id&#x60; together with all its modules, and returns the dashboard as it was. Its history is kept. Archiving a dashboard that is already archived is reported as not found.  Requires an organization admin token. You can only archive a private dashboard if you created it. A dashboard of another organization is reported as not found. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>Dashboard</returns>
        public Dashboard ArchiveDashboard(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            Oden.Client.ApiResponse<Dashboard> localVarResponse = ArchiveDashboardWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Archive a dashboard Archives (deletes) a dashboard by &#x60;id&#x60; together with all its modules, and returns the dashboard as it was. Its history is kept. Archiving a dashboard that is already archived is reported as not found.  Requires an organization admin token. You can only archive a private dashboard if you created it. A dashboard of another organization is reported as not found. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of Dashboard</returns>
        public Oden.Client.ApiResponse<Dashboard> ArchiveDashboardWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling DashboardsApi->ArchiveDashboard");

            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = searchUnmappedTagsRequestDevicesInner;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Dashboard>("/v2/dashboard/archive", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ArchiveDashboard", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Archive a dashboard Archives (deletes) a dashboard by &#x60;id&#x60; together with all its modules, and returns the dashboard as it was. Its history is kept. Archiving a dashboard that is already archived is reported as not found.  Requires an organization admin token. You can only archive a private dashboard if you created it. A dashboard of another organization is reported as not found. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Dashboard</returns>
        public async System.Threading.Tasks.Task<Dashboard> ArchiveDashboardAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<Dashboard> localVarResponse = await ArchiveDashboardWithHttpInfoAsync(searchUnmappedTagsRequestDevicesInner, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Archive a dashboard Archives (deletes) a dashboard by &#x60;id&#x60; together with all its modules, and returns the dashboard as it was. Its history is kept. Archiving a dashboard that is already archived is reported as not found.  Requires an organization admin token. You can only archive a private dashboard if you created it. A dashboard of another organization is reported as not found. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Dashboard)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Dashboard>> ArchiveDashboardWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling DashboardsApi->ArchiveDashboard");


            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = searchUnmappedTagsRequestDevicesInner;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Dashboard>("/v2/dashboard/archive", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ArchiveDashboard", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Clone a dashboard into your organization Creates a new dashboard in your organization that copies every module (OQL and legacy) of &#x60;source_dashboard_id&#x60;. The source must be a dashboard you can read with &#x60;get_dashboard&#x60;. The copy always belongs to your organization and you are its creator. Each call creates a new dashboard; it is not idempotent.  Required: &#x60;source_dashboard_id&#x60;, &#x60;name&#x60;. Optional: - &#x60;num_columns&#x60; (1-3), &#x60;description&#x60;, &#x60;variables&#x60;: copied from the   source when omitted. - &#x60;private&#x60; (default false). - &#x60;usergroup_ids&#x60;: teams that can see the copy; each must be a user   group of your organization. - &#x60;module_name_replacements&#x60;: renames copied modules, keyed by the   exact source module name. Module OQL is copied unchanged.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cloneDashboardRequest"></param>
        /// <returns>Dashboard</returns>
        public Dashboard CloneDashboard(CloneDashboardRequest cloneDashboardRequest)
        {
            Oden.Client.ApiResponse<Dashboard> localVarResponse = CloneDashboardWithHttpInfo(cloneDashboardRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Clone a dashboard into your organization Creates a new dashboard in your organization that copies every module (OQL and legacy) of &#x60;source_dashboard_id&#x60;. The source must be a dashboard you can read with &#x60;get_dashboard&#x60;. The copy always belongs to your organization and you are its creator. Each call creates a new dashboard; it is not idempotent.  Required: &#x60;source_dashboard_id&#x60;, &#x60;name&#x60;. Optional: - &#x60;num_columns&#x60; (1-3), &#x60;description&#x60;, &#x60;variables&#x60;: copied from the   source when omitted. - &#x60;private&#x60; (default false). - &#x60;usergroup_ids&#x60;: teams that can see the copy; each must be a user   group of your organization. - &#x60;module_name_replacements&#x60;: renames copied modules, keyed by the   exact source module name. Module OQL is copied unchanged.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cloneDashboardRequest"></param>
        /// <returns>ApiResponse of Dashboard</returns>
        public Oden.Client.ApiResponse<Dashboard> CloneDashboardWithHttpInfo(CloneDashboardRequest cloneDashboardRequest)
        {
            // verify the required parameter 'cloneDashboardRequest' is set
            if (cloneDashboardRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'cloneDashboardRequest' when calling DashboardsApi->CloneDashboard");

            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = cloneDashboardRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Dashboard>("/v2/dashboard/clone", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CloneDashboard", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Clone a dashboard into your organization Creates a new dashboard in your organization that copies every module (OQL and legacy) of &#x60;source_dashboard_id&#x60;. The source must be a dashboard you can read with &#x60;get_dashboard&#x60;. The copy always belongs to your organization and you are its creator. Each call creates a new dashboard; it is not idempotent.  Required: &#x60;source_dashboard_id&#x60;, &#x60;name&#x60;. Optional: - &#x60;num_columns&#x60; (1-3), &#x60;description&#x60;, &#x60;variables&#x60;: copied from the   source when omitted. - &#x60;private&#x60; (default false). - &#x60;usergroup_ids&#x60;: teams that can see the copy; each must be a user   group of your organization. - &#x60;module_name_replacements&#x60;: renames copied modules, keyed by the   exact source module name. Module OQL is copied unchanged.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cloneDashboardRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Dashboard</returns>
        public async System.Threading.Tasks.Task<Dashboard> CloneDashboardAsync(CloneDashboardRequest cloneDashboardRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<Dashboard> localVarResponse = await CloneDashboardWithHttpInfoAsync(cloneDashboardRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Clone a dashboard into your organization Creates a new dashboard in your organization that copies every module (OQL and legacy) of &#x60;source_dashboard_id&#x60;. The source must be a dashboard you can read with &#x60;get_dashboard&#x60;. The copy always belongs to your organization and you are its creator. Each call creates a new dashboard; it is not idempotent.  Required: &#x60;source_dashboard_id&#x60;, &#x60;name&#x60;. Optional: - &#x60;num_columns&#x60; (1-3), &#x60;description&#x60;, &#x60;variables&#x60;: copied from the   source when omitted. - &#x60;private&#x60; (default false). - &#x60;usergroup_ids&#x60;: teams that can see the copy; each must be a user   group of your organization. - &#x60;module_name_replacements&#x60;: renames copied modules, keyed by the   exact source module name. Module OQL is copied unchanged.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="cloneDashboardRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Dashboard)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Dashboard>> CloneDashboardWithHttpInfoAsync(CloneDashboardRequest cloneDashboardRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'cloneDashboardRequest' is set
            if (cloneDashboardRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'cloneDashboardRequest' when calling DashboardsApi->CloneDashboard");


            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = cloneDashboardRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Dashboard>("/v2/dashboard/clone", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CloneDashboard", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create an empty dashboard Creates a new dashboard with no modules in your organization, with you as its creator. Add modules with &#x60;create_dashboard_module&#x60;; to copy an existing dashboard use &#x60;clone_dashboard&#x60;. Each call creates a new dashboard; it is not idempotent.  Required: &#x60;name&#x60;. Optional: &#x60;description&#x60;, &#x60;private&#x60; (default false), &#x60;num_columns&#x60; (1-3, default 2), &#x60;variables&#x60;, and &#x60;usergroup_ids&#x60; (teams that can see it; each must be a user group of your organization).  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createDashboardRequest"></param>
        /// <returns>Dashboard</returns>
        public Dashboard CreateDashboard(CreateDashboardRequest createDashboardRequest)
        {
            Oden.Client.ApiResponse<Dashboard> localVarResponse = CreateDashboardWithHttpInfo(createDashboardRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create an empty dashboard Creates a new dashboard with no modules in your organization, with you as its creator. Add modules with &#x60;create_dashboard_module&#x60;; to copy an existing dashboard use &#x60;clone_dashboard&#x60;. Each call creates a new dashboard; it is not idempotent.  Required: &#x60;name&#x60;. Optional: &#x60;description&#x60;, &#x60;private&#x60; (default false), &#x60;num_columns&#x60; (1-3, default 2), &#x60;variables&#x60;, and &#x60;usergroup_ids&#x60; (teams that can see it; each must be a user group of your organization).  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createDashboardRequest"></param>
        /// <returns>ApiResponse of Dashboard</returns>
        public Oden.Client.ApiResponse<Dashboard> CreateDashboardWithHttpInfo(CreateDashboardRequest createDashboardRequest)
        {
            // verify the required parameter 'createDashboardRequest' is set
            if (createDashboardRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'createDashboardRequest' when calling DashboardsApi->CreateDashboard");

            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = createDashboardRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Dashboard>("/v2/dashboard/create", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateDashboard", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create an empty dashboard Creates a new dashboard with no modules in your organization, with you as its creator. Add modules with &#x60;create_dashboard_module&#x60;; to copy an existing dashboard use &#x60;clone_dashboard&#x60;. Each call creates a new dashboard; it is not idempotent.  Required: &#x60;name&#x60;. Optional: &#x60;description&#x60;, &#x60;private&#x60; (default false), &#x60;num_columns&#x60; (1-3, default 2), &#x60;variables&#x60;, and &#x60;usergroup_ids&#x60; (teams that can see it; each must be a user group of your organization).  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createDashboardRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Dashboard</returns>
        public async System.Threading.Tasks.Task<Dashboard> CreateDashboardAsync(CreateDashboardRequest createDashboardRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<Dashboard> localVarResponse = await CreateDashboardWithHttpInfoAsync(createDashboardRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create an empty dashboard Creates a new dashboard with no modules in your organization, with you as its creator. Add modules with &#x60;create_dashboard_module&#x60;; to copy an existing dashboard use &#x60;clone_dashboard&#x60;. Each call creates a new dashboard; it is not idempotent.  Required: &#x60;name&#x60;. Optional: &#x60;description&#x60;, &#x60;private&#x60; (default false), &#x60;num_columns&#x60; (1-3, default 2), &#x60;variables&#x60;, and &#x60;usergroup_ids&#x60; (teams that can see it; each must be a user group of your organization).  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createDashboardRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Dashboard)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Dashboard>> CreateDashboardWithHttpInfoAsync(CreateDashboardRequest createDashboardRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'createDashboardRequest' is set
            if (createDashboardRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'createDashboardRequest' when calling DashboardsApi->CreateDashboard");


            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = createDashboardRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Dashboard>("/v2/dashboard/create", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateDashboard", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Add an OQL module to a dashboard Adds a new OQL (v2) module to an existing dashboard. Each call creates a new module; it is not idempotent. Validate the OQL with &#x60;run_oql_query&#x60; first.  Required: &#x60;dashboard_id&#x60;, &#x60;name&#x60;, &#x60;statement&#x60;, &#x60;visualization&#x60;. Layout: &#x60;row&#x60; (default 0), &#x60;col&#x60; (0-based, default 0) and &#x60;num_columns&#x60; (default 1) must fit the dashboard&#39;s column count: &#x60;col &lt; dashboard.num_columns&#x60; and &#x60;col + num_columns &lt;&#x3D; dashboard.num_columns&#x60;. &#x60;options&#x60; is the visualization&#39;s options, as a JSON object or a JSON-encoded string.  Requires an organization admin token. You can only change a private dashboard if you created it. &#x60;question&#x60; and &#x60;interpretation&#x60; can only be set by Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createDashboardModuleRequest"></param>
        /// <returns>DashboardModule</returns>
        public DashboardModule CreateDashboardModule(CreateDashboardModuleRequest createDashboardModuleRequest)
        {
            Oden.Client.ApiResponse<DashboardModule> localVarResponse = CreateDashboardModuleWithHttpInfo(createDashboardModuleRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add an OQL module to a dashboard Adds a new OQL (v2) module to an existing dashboard. Each call creates a new module; it is not idempotent. Validate the OQL with &#x60;run_oql_query&#x60; first.  Required: &#x60;dashboard_id&#x60;, &#x60;name&#x60;, &#x60;statement&#x60;, &#x60;visualization&#x60;. Layout: &#x60;row&#x60; (default 0), &#x60;col&#x60; (0-based, default 0) and &#x60;num_columns&#x60; (default 1) must fit the dashboard&#39;s column count: &#x60;col &lt; dashboard.num_columns&#x60; and &#x60;col + num_columns &lt;&#x3D; dashboard.num_columns&#x60;. &#x60;options&#x60; is the visualization&#39;s options, as a JSON object or a JSON-encoded string.  Requires an organization admin token. You can only change a private dashboard if you created it. &#x60;question&#x60; and &#x60;interpretation&#x60; can only be set by Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createDashboardModuleRequest"></param>
        /// <returns>ApiResponse of DashboardModule</returns>
        public Oden.Client.ApiResponse<DashboardModule> CreateDashboardModuleWithHttpInfo(CreateDashboardModuleRequest createDashboardModuleRequest)
        {
            // verify the required parameter 'createDashboardModuleRequest' is set
            if (createDashboardModuleRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'createDashboardModuleRequest' when calling DashboardsApi->CreateDashboardModule");

            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = createDashboardModuleRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<DashboardModule>("/v2/dashboard_module/create", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateDashboardModule", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Add an OQL module to a dashboard Adds a new OQL (v2) module to an existing dashboard. Each call creates a new module; it is not idempotent. Validate the OQL with &#x60;run_oql_query&#x60; first.  Required: &#x60;dashboard_id&#x60;, &#x60;name&#x60;, &#x60;statement&#x60;, &#x60;visualization&#x60;. Layout: &#x60;row&#x60; (default 0), &#x60;col&#x60; (0-based, default 0) and &#x60;num_columns&#x60; (default 1) must fit the dashboard&#39;s column count: &#x60;col &lt; dashboard.num_columns&#x60; and &#x60;col + num_columns &lt;&#x3D; dashboard.num_columns&#x60;. &#x60;options&#x60; is the visualization&#39;s options, as a JSON object or a JSON-encoded string.  Requires an organization admin token. You can only change a private dashboard if you created it. &#x60;question&#x60; and &#x60;interpretation&#x60; can only be set by Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createDashboardModuleRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DashboardModule</returns>
        public async System.Threading.Tasks.Task<DashboardModule> CreateDashboardModuleAsync(CreateDashboardModuleRequest createDashboardModuleRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<DashboardModule> localVarResponse = await CreateDashboardModuleWithHttpInfoAsync(createDashboardModuleRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add an OQL module to a dashboard Adds a new OQL (v2) module to an existing dashboard. Each call creates a new module; it is not idempotent. Validate the OQL with &#x60;run_oql_query&#x60; first.  Required: &#x60;dashboard_id&#x60;, &#x60;name&#x60;, &#x60;statement&#x60;, &#x60;visualization&#x60;. Layout: &#x60;row&#x60; (default 0), &#x60;col&#x60; (0-based, default 0) and &#x60;num_columns&#x60; (default 1) must fit the dashboard&#39;s column count: &#x60;col &lt; dashboard.num_columns&#x60; and &#x60;col + num_columns &lt;&#x3D; dashboard.num_columns&#x60;. &#x60;options&#x60; is the visualization&#39;s options, as a JSON object or a JSON-encoded string.  Requires an organization admin token. You can only change a private dashboard if you created it. &#x60;question&#x60; and &#x60;interpretation&#x60; can only be set by Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createDashboardModuleRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DashboardModule)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<DashboardModule>> CreateDashboardModuleWithHttpInfoAsync(CreateDashboardModuleRequest createDashboardModuleRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'createDashboardModuleRequest' is set
            if (createDashboardModuleRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'createDashboardModuleRequest' when calling DashboardsApi->CreateDashboardModule");


            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = createDashboardModuleRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<DashboardModule>("/v2/dashboard_module/create", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateDashboardModule", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete an OQL dashboard module Removes an OQL (v2) module from its dashboard by &#x60;id&#x60; and returns the module as it was. The module&#39;s history is kept. Deleting a module that is already deleted, or a legacy (v1) module, is reported as not found.  Requires an organization admin token. You can only change a private dashboard if you created it. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>DashboardModule</returns>
        public DashboardModule DeleteDashboardModule(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            Oden.Client.ApiResponse<DashboardModule> localVarResponse = DeleteDashboardModuleWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete an OQL dashboard module Removes an OQL (v2) module from its dashboard by &#x60;id&#x60; and returns the module as it was. The module&#39;s history is kept. Deleting a module that is already deleted, or a legacy (v1) module, is reported as not found.  Requires an organization admin token. You can only change a private dashboard if you created it. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of DashboardModule</returns>
        public Oden.Client.ApiResponse<DashboardModule> DeleteDashboardModuleWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling DashboardsApi->DeleteDashboardModule");

            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = searchUnmappedTagsRequestDevicesInner;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<DashboardModule>("/v2/dashboard_module/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteDashboardModule", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete an OQL dashboard module Removes an OQL (v2) module from its dashboard by &#x60;id&#x60; and returns the module as it was. The module&#39;s history is kept. Deleting a module that is already deleted, or a legacy (v1) module, is reported as not found.  Requires an organization admin token. You can only change a private dashboard if you created it. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DashboardModule</returns>
        public async System.Threading.Tasks.Task<DashboardModule> DeleteDashboardModuleAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<DashboardModule> localVarResponse = await DeleteDashboardModuleWithHttpInfoAsync(searchUnmappedTagsRequestDevicesInner, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete an OQL dashboard module Removes an OQL (v2) module from its dashboard by &#x60;id&#x60; and returns the module as it was. The module&#39;s history is kept. Deleting a module that is already deleted, or a legacy (v1) module, is reported as not found.  Requires an organization admin token. You can only change a private dashboard if you created it. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DashboardModule)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<DashboardModule>> DeleteDashboardModuleWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling DashboardsApi->DeleteDashboardModule");


            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = searchUnmappedTagsRequestDevicesInner;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<DashboardModule>("/v2/dashboard_module/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteDashboardModule", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Execute a dashboard Execute every module in a dashboard with shared time-range and filter overrides, returning the columns and rows produced by each module.  Modules execute in parallel and are reported in the dashboard&#39;s stored module order. Per-module failures (parse, dispatch) land in the &#x60;error&#x60; field of that module&#39;s result; siblings continue to run.  Known v1 limitations: - Template variables (&#x60;{var_name}&#x60; in stored OQL) are not substituted   server-side. Modules containing unsubstituted placeholders will   fail at parse time. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dashboardExecuteRequest"></param>
        /// <returns>List&lt;DashboardExecuteResult&gt;</returns>
        public List<DashboardExecuteResult> ExecuteDashboard(DashboardExecuteRequest dashboardExecuteRequest)
        {
            Oden.Client.ApiResponse<List<DashboardExecuteResult>> localVarResponse = ExecuteDashboardWithHttpInfo(dashboardExecuteRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Execute a dashboard Execute every module in a dashboard with shared time-range and filter overrides, returning the columns and rows produced by each module.  Modules execute in parallel and are reported in the dashboard&#39;s stored module order. Per-module failures (parse, dispatch) land in the &#x60;error&#x60; field of that module&#39;s result; siblings continue to run.  Known v1 limitations: - Template variables (&#x60;{var_name}&#x60; in stored OQL) are not substituted   server-side. Modules containing unsubstituted placeholders will   fail at parse time. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dashboardExecuteRequest"></param>
        /// <returns>ApiResponse of List&lt;DashboardExecuteResult&gt;</returns>
        public Oden.Client.ApiResponse<List<DashboardExecuteResult>> ExecuteDashboardWithHttpInfo(DashboardExecuteRequest dashboardExecuteRequest)
        {
            // verify the required parameter 'dashboardExecuteRequest' is set
            if (dashboardExecuteRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'dashboardExecuteRequest' when calling DashboardsApi->ExecuteDashboard");

            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = dashboardExecuteRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<DashboardExecuteResult>>("/v2/dashboard/execute", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ExecuteDashboard", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Execute a dashboard Execute every module in a dashboard with shared time-range and filter overrides, returning the columns and rows produced by each module.  Modules execute in parallel and are reported in the dashboard&#39;s stored module order. Per-module failures (parse, dispatch) land in the &#x60;error&#x60; field of that module&#39;s result; siblings continue to run.  Known v1 limitations: - Template variables (&#x60;{var_name}&#x60; in stored OQL) are not substituted   server-side. Modules containing unsubstituted placeholders will   fail at parse time. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dashboardExecuteRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;DashboardExecuteResult&gt;</returns>
        public async System.Threading.Tasks.Task<List<DashboardExecuteResult>> ExecuteDashboardAsync(DashboardExecuteRequest dashboardExecuteRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<DashboardExecuteResult>> localVarResponse = await ExecuteDashboardWithHttpInfoAsync(dashboardExecuteRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Execute a dashboard Execute every module in a dashboard with shared time-range and filter overrides, returning the columns and rows produced by each module.  Modules execute in parallel and are reported in the dashboard&#39;s stored module order. Per-module failures (parse, dispatch) land in the &#x60;error&#x60; field of that module&#39;s result; siblings continue to run.  Known v1 limitations: - Template variables (&#x60;{var_name}&#x60; in stored OQL) are not substituted   server-side. Modules containing unsubstituted placeholders will   fail at parse time. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="dashboardExecuteRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;DashboardExecuteResult&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<DashboardExecuteResult>>> ExecuteDashboardWithHttpInfoAsync(DashboardExecuteRequest dashboardExecuteRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'dashboardExecuteRequest' is set
            if (dashboardExecuteRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'dashboardExecuteRequest' when calling DashboardsApi->ExecuteDashboard");


            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = dashboardExecuteRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<DashboardExecuteResult>>("/v2/dashboard/execute", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ExecuteDashboard", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a dashboard and its modules Returns one dashboard&#39;s metadata (name, description, column count, privacy, variables, creator) and its OQL (v2) modules with their full statement, visualization, options and grid layout. Modules are ordered top-to-bottom, left-to-right. Legacy (v1, non-OQL) modules are not included.  &#x60;dashboard.id&#x60; is required. Find it with &#x60;search_dashboards&#x60;, or in the dashboard&#39;s URL in the Oden app.  Requires an organization admin token. A dashboard of another organization is reported as not found. &#x60;question&#x60; and &#x60;interpretation&#x60; on modules are only returned to Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getDashboardRequest"></param>
        /// <returns>Dashboard</returns>
        public Dashboard GetDashboard(GetDashboardRequest getDashboardRequest)
        {
            Oden.Client.ApiResponse<Dashboard> localVarResponse = GetDashboardWithHttpInfo(getDashboardRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a dashboard and its modules Returns one dashboard&#39;s metadata (name, description, column count, privacy, variables, creator) and its OQL (v2) modules with their full statement, visualization, options and grid layout. Modules are ordered top-to-bottom, left-to-right. Legacy (v1, non-OQL) modules are not included.  &#x60;dashboard.id&#x60; is required. Find it with &#x60;search_dashboards&#x60;, or in the dashboard&#39;s URL in the Oden app.  Requires an organization admin token. A dashboard of another organization is reported as not found. &#x60;question&#x60; and &#x60;interpretation&#x60; on modules are only returned to Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getDashboardRequest"></param>
        /// <returns>ApiResponse of Dashboard</returns>
        public Oden.Client.ApiResponse<Dashboard> GetDashboardWithHttpInfo(GetDashboardRequest getDashboardRequest)
        {
            // verify the required parameter 'getDashboardRequest' is set
            if (getDashboardRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'getDashboardRequest' when calling DashboardsApi->GetDashboard");

            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = getDashboardRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Dashboard>("/v2/dashboard/get", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetDashboard", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a dashboard and its modules Returns one dashboard&#39;s metadata (name, description, column count, privacy, variables, creator) and its OQL (v2) modules with their full statement, visualization, options and grid layout. Modules are ordered top-to-bottom, left-to-right. Legacy (v1, non-OQL) modules are not included.  &#x60;dashboard.id&#x60; is required. Find it with &#x60;search_dashboards&#x60;, or in the dashboard&#39;s URL in the Oden app.  Requires an organization admin token. A dashboard of another organization is reported as not found. &#x60;question&#x60; and &#x60;interpretation&#x60; on modules are only returned to Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getDashboardRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Dashboard</returns>
        public async System.Threading.Tasks.Task<Dashboard> GetDashboardAsync(GetDashboardRequest getDashboardRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<Dashboard> localVarResponse = await GetDashboardWithHttpInfoAsync(getDashboardRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a dashboard and its modules Returns one dashboard&#39;s metadata (name, description, column count, privacy, variables, creator) and its OQL (v2) modules with their full statement, visualization, options and grid layout. Modules are ordered top-to-bottom, left-to-right. Legacy (v1, non-OQL) modules are not included.  &#x60;dashboard.id&#x60; is required. Find it with &#x60;search_dashboards&#x60;, or in the dashboard&#39;s URL in the Oden app.  Requires an organization admin token. A dashboard of another organization is reported as not found. &#x60;question&#x60; and &#x60;interpretation&#x60; on modules are only returned to Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getDashboardRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Dashboard)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Dashboard>> GetDashboardWithHttpInfoAsync(GetDashboardRequest getDashboardRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'getDashboardRequest' is set
            if (getDashboardRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'getDashboardRequest' when calling DashboardsApi->GetDashboard");


            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = getDashboardRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Dashboard>("/v2/dashboard/get", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetDashboard", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List the dashboards you can see Lists the active dashboards of your organization that you can see, without their modules (use &#x60;get_dashboard&#x60; for those). Filter with &#x60;name_contains&#x60; (case-insensitive); omit it to list all. Results are ordered by creation time.  Visibility follows the Oden app&#39;s dashboard list: - Private dashboards are only listed for their creator. - Organization admins and Oden admins see every other dashboard. - Other users see a non-private dashboard only when it has no teams   (&#x60;usergroups&#x60;) or they belong to one of its teams.  Any user of the organization can search; reading a dashboard&#39;s modules with &#x60;get_dashboard&#x60; still requires an organization admin. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchDashboardsRequest"></param>
        /// <returns>List&lt;Dashboard&gt;</returns>
        public List<Dashboard> SearchDashboards(SearchDashboardsRequest searchDashboardsRequest)
        {
            Oden.Client.ApiResponse<List<Dashboard>> localVarResponse = SearchDashboardsWithHttpInfo(searchDashboardsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List the dashboards you can see Lists the active dashboards of your organization that you can see, without their modules (use &#x60;get_dashboard&#x60; for those). Filter with &#x60;name_contains&#x60; (case-insensitive); omit it to list all. Results are ordered by creation time.  Visibility follows the Oden app&#39;s dashboard list: - Private dashboards are only listed for their creator. - Organization admins and Oden admins see every other dashboard. - Other users see a non-private dashboard only when it has no teams   (&#x60;usergroups&#x60;) or they belong to one of its teams.  Any user of the organization can search; reading a dashboard&#39;s modules with &#x60;get_dashboard&#x60; still requires an organization admin. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchDashboardsRequest"></param>
        /// <returns>ApiResponse of List&lt;Dashboard&gt;</returns>
        public Oden.Client.ApiResponse<List<Dashboard>> SearchDashboardsWithHttpInfo(SearchDashboardsRequest searchDashboardsRequest)
        {
            // verify the required parameter 'searchDashboardsRequest' is set
            if (searchDashboardsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchDashboardsRequest' when calling DashboardsApi->SearchDashboards");

            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = searchDashboardsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<Dashboard>>("/v2/dashboard/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchDashboards", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List the dashboards you can see Lists the active dashboards of your organization that you can see, without their modules (use &#x60;get_dashboard&#x60; for those). Filter with &#x60;name_contains&#x60; (case-insensitive); omit it to list all. Results are ordered by creation time.  Visibility follows the Oden app&#39;s dashboard list: - Private dashboards are only listed for their creator. - Organization admins and Oden admins see every other dashboard. - Other users see a non-private dashboard only when it has no teams   (&#x60;usergroups&#x60;) or they belong to one of its teams.  Any user of the organization can search; reading a dashboard&#39;s modules with &#x60;get_dashboard&#x60; still requires an organization admin. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchDashboardsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Dashboard&gt;</returns>
        public async System.Threading.Tasks.Task<List<Dashboard>> SearchDashboardsAsync(SearchDashboardsRequest searchDashboardsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<Dashboard>> localVarResponse = await SearchDashboardsWithHttpInfoAsync(searchDashboardsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List the dashboards you can see Lists the active dashboards of your organization that you can see, without their modules (use &#x60;get_dashboard&#x60; for those). Filter with &#x60;name_contains&#x60; (case-insensitive); omit it to list all. Results are ordered by creation time.  Visibility follows the Oden app&#39;s dashboard list: - Private dashboards are only listed for their creator. - Organization admins and Oden admins see every other dashboard. - Other users see a non-private dashboard only when it has no teams   (&#x60;usergroups&#x60;) or they belong to one of its teams.  Any user of the organization can search; reading a dashboard&#39;s modules with &#x60;get_dashboard&#x60; still requires an organization admin. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchDashboardsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Dashboard&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<Dashboard>>> SearchDashboardsWithHttpInfoAsync(SearchDashboardsRequest searchDashboardsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchDashboardsRequest' is set
            if (searchDashboardsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchDashboardsRequest' when calling DashboardsApi->SearchDashboards");


            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = searchDashboardsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Dashboard>>("/v2/dashboard/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchDashboards", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update a dashboard&#39;s settings Updates a dashboard&#39;s &#x60;name&#x60;, &#x60;description&#x60;, &#x60;private&#x60;, &#x60;num_columns&#x60;, &#x60;variables&#x60; and teams (&#x60;usergroup_ids&#x60;) by &#x60;id&#x60;. Fields you omit keep their current value; &#x60;description: \&quot;\&quot;&#x60; clears the description, &#x60;usergroup_ids: []&#x60; detaches every team. Modules are not changed; use the &#x60;*_dashboard_module&#x60; endpoints for those.  &#x60;num_columns&#x60; (1-3) cannot be smaller than the columns the dashboard&#39;s modules already use (400). &#x60;usergroup_ids&#x60; must be user groups of the dashboard&#39;s organization.  Requires an organization admin token. You can only change a private dashboard if you created it. A dashboard of another organization is reported as not found. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateDashboardRequest"></param>
        /// <returns>Dashboard</returns>
        public Dashboard UpdateDashboard(UpdateDashboardRequest updateDashboardRequest)
        {
            Oden.Client.ApiResponse<Dashboard> localVarResponse = UpdateDashboardWithHttpInfo(updateDashboardRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update a dashboard&#39;s settings Updates a dashboard&#39;s &#x60;name&#x60;, &#x60;description&#x60;, &#x60;private&#x60;, &#x60;num_columns&#x60;, &#x60;variables&#x60; and teams (&#x60;usergroup_ids&#x60;) by &#x60;id&#x60;. Fields you omit keep their current value; &#x60;description: \&quot;\&quot;&#x60; clears the description, &#x60;usergroup_ids: []&#x60; detaches every team. Modules are not changed; use the &#x60;*_dashboard_module&#x60; endpoints for those.  &#x60;num_columns&#x60; (1-3) cannot be smaller than the columns the dashboard&#39;s modules already use (400). &#x60;usergroup_ids&#x60; must be user groups of the dashboard&#39;s organization.  Requires an organization admin token. You can only change a private dashboard if you created it. A dashboard of another organization is reported as not found. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateDashboardRequest"></param>
        /// <returns>ApiResponse of Dashboard</returns>
        public Oden.Client.ApiResponse<Dashboard> UpdateDashboardWithHttpInfo(UpdateDashboardRequest updateDashboardRequest)
        {
            // verify the required parameter 'updateDashboardRequest' is set
            if (updateDashboardRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'updateDashboardRequest' when calling DashboardsApi->UpdateDashboard");

            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = updateDashboardRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Dashboard>("/v2/dashboard/update", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateDashboard", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update a dashboard&#39;s settings Updates a dashboard&#39;s &#x60;name&#x60;, &#x60;description&#x60;, &#x60;private&#x60;, &#x60;num_columns&#x60;, &#x60;variables&#x60; and teams (&#x60;usergroup_ids&#x60;) by &#x60;id&#x60;. Fields you omit keep their current value; &#x60;description: \&quot;\&quot;&#x60; clears the description, &#x60;usergroup_ids: []&#x60; detaches every team. Modules are not changed; use the &#x60;*_dashboard_module&#x60; endpoints for those.  &#x60;num_columns&#x60; (1-3) cannot be smaller than the columns the dashboard&#39;s modules already use (400). &#x60;usergroup_ids&#x60; must be user groups of the dashboard&#39;s organization.  Requires an organization admin token. You can only change a private dashboard if you created it. A dashboard of another organization is reported as not found. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateDashboardRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Dashboard</returns>
        public async System.Threading.Tasks.Task<Dashboard> UpdateDashboardAsync(UpdateDashboardRequest updateDashboardRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<Dashboard> localVarResponse = await UpdateDashboardWithHttpInfoAsync(updateDashboardRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update a dashboard&#39;s settings Updates a dashboard&#39;s &#x60;name&#x60;, &#x60;description&#x60;, &#x60;private&#x60;, &#x60;num_columns&#x60;, &#x60;variables&#x60; and teams (&#x60;usergroup_ids&#x60;) by &#x60;id&#x60;. Fields you omit keep their current value; &#x60;description: \&quot;\&quot;&#x60; clears the description, &#x60;usergroup_ids: []&#x60; detaches every team. Modules are not changed; use the &#x60;*_dashboard_module&#x60; endpoints for those.  &#x60;num_columns&#x60; (1-3) cannot be smaller than the columns the dashboard&#39;s modules already use (400). &#x60;usergroup_ids&#x60; must be user groups of the dashboard&#39;s organization.  Requires an organization admin token. You can only change a private dashboard if you created it. A dashboard of another organization is reported as not found. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateDashboardRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Dashboard)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Dashboard>> UpdateDashboardWithHttpInfoAsync(UpdateDashboardRequest updateDashboardRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'updateDashboardRequest' is set
            if (updateDashboardRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'updateDashboardRequest' when calling DashboardsApi->UpdateDashboard");


            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = updateDashboardRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Dashboard>("/v2/dashboard/update", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateDashboard", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update an OQL dashboard module Updates an OQL (v2) module by &#x60;id&#x60;. Fields you omit keep their current value; send &#x60;description: \&quot;\&quot;&#x60; to clear the description. Legacy (v1) modules cannot be updated here and are reported as not found.  The resulting &#x60;col&#x60; / &#x60;num_columns&#x60; must fit the dashboard&#39;s column count (see &#x60;create_dashboard_module&#x60;).  Requires an organization admin token. You can only change a private dashboard if you created it. &#x60;question&#x60; and &#x60;interpretation&#x60; can only be set by Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateDashboardModuleRequest"></param>
        /// <returns>DashboardModule</returns>
        public DashboardModule UpdateDashboardModule(UpdateDashboardModuleRequest updateDashboardModuleRequest)
        {
            Oden.Client.ApiResponse<DashboardModule> localVarResponse = UpdateDashboardModuleWithHttpInfo(updateDashboardModuleRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update an OQL dashboard module Updates an OQL (v2) module by &#x60;id&#x60;. Fields you omit keep their current value; send &#x60;description: \&quot;\&quot;&#x60; to clear the description. Legacy (v1) modules cannot be updated here and are reported as not found.  The resulting &#x60;col&#x60; / &#x60;num_columns&#x60; must fit the dashboard&#39;s column count (see &#x60;create_dashboard_module&#x60;).  Requires an organization admin token. You can only change a private dashboard if you created it. &#x60;question&#x60; and &#x60;interpretation&#x60; can only be set by Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateDashboardModuleRequest"></param>
        /// <returns>ApiResponse of DashboardModule</returns>
        public Oden.Client.ApiResponse<DashboardModule> UpdateDashboardModuleWithHttpInfo(UpdateDashboardModuleRequest updateDashboardModuleRequest)
        {
            // verify the required parameter 'updateDashboardModuleRequest' is set
            if (updateDashboardModuleRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'updateDashboardModuleRequest' when calling DashboardsApi->UpdateDashboardModule");

            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = updateDashboardModuleRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<DashboardModule>("/v2/dashboard_module/update", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateDashboardModule", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update an OQL dashboard module Updates an OQL (v2) module by &#x60;id&#x60;. Fields you omit keep their current value; send &#x60;description: \&quot;\&quot;&#x60; to clear the description. Legacy (v1) modules cannot be updated here and are reported as not found.  The resulting &#x60;col&#x60; / &#x60;num_columns&#x60; must fit the dashboard&#39;s column count (see &#x60;create_dashboard_module&#x60;).  Requires an organization admin token. You can only change a private dashboard if you created it. &#x60;question&#x60; and &#x60;interpretation&#x60; can only be set by Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateDashboardModuleRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DashboardModule</returns>
        public async System.Threading.Tasks.Task<DashboardModule> UpdateDashboardModuleAsync(UpdateDashboardModuleRequest updateDashboardModuleRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<DashboardModule> localVarResponse = await UpdateDashboardModuleWithHttpInfoAsync(updateDashboardModuleRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update an OQL dashboard module Updates an OQL (v2) module by &#x60;id&#x60;. Fields you omit keep their current value; send &#x60;description: \&quot;\&quot;&#x60; to clear the description. Legacy (v1) modules cannot be updated here and are reported as not found.  The resulting &#x60;col&#x60; / &#x60;num_columns&#x60; must fit the dashboard&#39;s column count (see &#x60;create_dashboard_module&#x60;).  Requires an organization admin token. You can only change a private dashboard if you created it. &#x60;question&#x60; and &#x60;interpretation&#x60; can only be set by Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateDashboardModuleRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DashboardModule)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<DashboardModule>> UpdateDashboardModuleWithHttpInfoAsync(UpdateDashboardModuleRequest updateDashboardModuleRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'updateDashboardModuleRequest' is set
            if (updateDashboardModuleRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'updateDashboardModuleRequest' when calling DashboardsApi->UpdateDashboardModule");


            Oden.Client.RequestOptions localVarRequestOptions = new Oden.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = Oden.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Oden.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = updateDashboardModuleRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<DashboardModule>("/v2/dashboard_module/update", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateDashboardModule", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
