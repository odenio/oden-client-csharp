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
    public interface ITurbineApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Delete an OQL-generated metric
        /// </summary>
        /// <remarks>
        /// Deletes an OQL-generated metric by &#x60;id&#x60; (required) and returns it as it was. It stops publishing within about a minute; values already published are kept. Deleting an id that does not exist, or was already deleted, is a 404. Requires an organization admin token and write access to the metric&#39;s line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>OQLGeneratedMetric</returns>
        OQLGeneratedMetric DeleteOqlGeneratedMetric(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);

        /// <summary>
        /// Delete an OQL-generated metric
        /// </summary>
        /// <remarks>
        /// Deletes an OQL-generated metric by &#x60;id&#x60; (required) and returns it as it was. It stops publishing within about a minute; values already published are kept. Deleting an id that does not exist, or was already deleted, is a 404. Requires an organization admin token and write access to the metric&#39;s line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of OQLGeneratedMetric</returns>
        ApiResponse<OQLGeneratedMetric> DeleteOqlGeneratedMetricWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);
        /// <summary>
        /// Delete a scheduled OQL query
        /// </summary>
        /// <remarks>
        /// Deletes a scheduled query by &#x60;id&#x60; (required) and returns it as it was. It stops running within about a minute. Intervals it already wrote are kept. Deleting an id that does not exist, or was already deleted, is a 404. Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ScheduledQuery</returns>
        ScheduledQuery DeleteScheduledQuery(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);

        /// <summary>
        /// Delete a scheduled OQL query
        /// </summary>
        /// <remarks>
        /// Deletes a scheduled query by &#x60;id&#x60; (required) and returns it as it was. It stops running within about a minute. Intervals it already wrote are kept. Deleting an id that does not exist, or was already deleted, is a 404. Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of ScheduledQuery</returns>
        ApiResponse<ScheduledQuery> DeleteScheduledQueryWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);
        /// <summary>
        /// Search OQL-generated metrics
        /// </summary>
        /// <remarks>
        /// Lists your organization&#39;s OQL-generated metrics: metrics whose values are computed by an OQL macro on a &#x60;schedule&#x60; and published as if a machine had reported them.  Every filter is optional and they combine with AND; send &#x60;{}&#x60; to list all. &#x60;line&#x60; may be given by &#x60;id&#x60;, or by &#x60;name&#x60; and &#x60;factory&#x60;. Metrics on lines you cannot read are left out. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlGeneratedMetricsRequest"></param>
        /// <returns>List&lt;OQLGeneratedMetric&gt;</returns>
        List<OQLGeneratedMetric> SearchOqlGeneratedMetrics(SearchOqlGeneratedMetricsRequest searchOqlGeneratedMetricsRequest);

        /// <summary>
        /// Search OQL-generated metrics
        /// </summary>
        /// <remarks>
        /// Lists your organization&#39;s OQL-generated metrics: metrics whose values are computed by an OQL macro on a &#x60;schedule&#x60; and published as if a machine had reported them.  Every filter is optional and they combine with AND; send &#x60;{}&#x60; to list all. &#x60;line&#x60; may be given by &#x60;id&#x60;, or by &#x60;name&#x60; and &#x60;factory&#x60;. Metrics on lines you cannot read are left out. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlGeneratedMetricsRequest"></param>
        /// <returns>ApiResponse of List&lt;OQLGeneratedMetric&gt;</returns>
        ApiResponse<List<OQLGeneratedMetric>> SearchOqlGeneratedMetricsWithHttpInfo(SearchOqlGeneratedMetricsRequest searchOqlGeneratedMetricsRequest);
        /// <summary>
        /// Search scheduled OQL queries
        /// </summary>
        /// <remarks>
        /// Lists your organization&#39;s scheduled OQL queries (also called Turbine queries or detectors). Each one runs an OQL query, or an OQL macro, on a fixed &#x60;schedule&#x60; and writes intervals of &#x60;interval_type&#x60; from the result.  Every filter is optional and they combine with AND; send &#x60;{}&#x60; to list all. &#x60;interval_type&#x60; may be given by &#x60;id&#x60; or &#x60;name&#x60;.  The response includes the full OQL text. Use &#x60;search_scheduled_query_tasks&#x60; to see whether recent executions failed and why. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScheduledQueriesRequest"></param>
        /// <returns>List&lt;ScheduledQuery&gt;</returns>
        List<ScheduledQuery> SearchScheduledQueries(SearchScheduledQueriesRequest searchScheduledQueriesRequest);

        /// <summary>
        /// Search scheduled OQL queries
        /// </summary>
        /// <remarks>
        /// Lists your organization&#39;s scheduled OQL queries (also called Turbine queries or detectors). Each one runs an OQL query, or an OQL macro, on a fixed &#x60;schedule&#x60; and writes intervals of &#x60;interval_type&#x60; from the result.  Every filter is optional and they combine with AND; send &#x60;{}&#x60; to list all. &#x60;interval_type&#x60; may be given by &#x60;id&#x60; or &#x60;name&#x60;.  The response includes the full OQL text. Use &#x60;search_scheduled_query_tasks&#x60; to see whether recent executions failed and why. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScheduledQueriesRequest"></param>
        /// <returns>ApiResponse of List&lt;ScheduledQuery&gt;</returns>
        ApiResponse<List<ScheduledQuery>> SearchScheduledQueriesWithHttpInfo(SearchScheduledQueriesRequest searchScheduledQueriesRequest);
        /// <summary>
        /// Search scheduled query executions
        /// </summary>
        /// <remarks>
        /// Lists executions (tasks) of your organization&#39;s scheduled queries whose scheduled time falls in [&#x60;start&#x60;, &#x60;end&#x60;). Use it to find out whether a detector is failing and why: failed tasks carry the error in &#x60;metadata&#x60;.  &#x60;start&#x60; and &#x60;end&#x60; are required and at most 24 hours apart. &#x60;status&#x60; defaults to &#x60;[failed]&#x60;. Asking for &#x60;success&#x60; requires &#x60;scheduled_query&#x60;, since a busy organization records a successful task every few seconds. Results are newest first and capped at 1000; narrow the window if you hit the cap. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScheduledQueryTasksRequest"></param>
        /// <returns>List&lt;ScheduledQueryTask&gt;</returns>
        List<ScheduledQueryTask> SearchScheduledQueryTasks(SearchScheduledQueryTasksRequest searchScheduledQueryTasksRequest);

        /// <summary>
        /// Search scheduled query executions
        /// </summary>
        /// <remarks>
        /// Lists executions (tasks) of your organization&#39;s scheduled queries whose scheduled time falls in [&#x60;start&#x60;, &#x60;end&#x60;). Use it to find out whether a detector is failing and why: failed tasks carry the error in &#x60;metadata&#x60;.  &#x60;start&#x60; and &#x60;end&#x60; are required and at most 24 hours apart. &#x60;status&#x60; defaults to &#x60;[failed]&#x60;. Asking for &#x60;success&#x60; requires &#x60;scheduled_query&#x60;, since a busy organization records a successful task every few seconds. Results are newest first and capped at 1000; narrow the window if you hit the cap. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScheduledQueryTasksRequest"></param>
        /// <returns>ApiResponse of List&lt;ScheduledQueryTask&gt;</returns>
        ApiResponse<List<ScheduledQueryTask>> SearchScheduledQueryTasksWithHttpInfo(SearchScheduledQueryTasksRequest searchScheduledQueryTasksRequest);
        /// <summary>
        /// Create or update an OQL-generated metric
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;machine_id&#x60;, &#x60;display_name&#x60;, &#x60;macro_id&#x60; and &#x60;column_config&#x60; are required. The metric is published on the line of &#x60;machine_id&#x60;, under &#x60;name&#x60;, which is &#x60;display_name&#x60; in snake_case. Defaults: &#x60;schedule&#x60; &#x60;60s&#x60;, &#x60;enabled&#x60; &#x60;true&#x60;, &#x60;display_decimals&#x60; 2, &#x60;use_deltasum&#x60; &#x60;false&#x60;. Create is not idempotent: search by &#x60;display_name&#x60; before retrying.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. &#x60;variables&#x60; and &#x60;column_config&#x60;, when sent, replace the whole map. Changing &#x60;display_name&#x60; changes &#x60;name&#x60;.  &#x60;column_config&#x60; maps metric fields to columns the macro returns: &#x60;value&#x60; is required; &#x60;event_timestamp&#x60; is required when the macro returns more than one row per execution (otherwise the end of the query window is used). &#x60;variables&#x60; are static &#x60;$name&#x60; substitutions applied to the macro. &#x60;schedule&#x60; is a duration from &#x60;60s&#x60; to &#x60;10m&#x60;.  The machine must be on a line in your organization that you can write to, and the macro must be your organization&#39;s own or a global one. Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="oQLGeneratedMetric"></param>
        /// <returns>OQLGeneratedMetric</returns>
        OQLGeneratedMetric SetOqlGeneratedMetric(OQLGeneratedMetric oQLGeneratedMetric);

        /// <summary>
        /// Create or update an OQL-generated metric
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;machine_id&#x60;, &#x60;display_name&#x60;, &#x60;macro_id&#x60; and &#x60;column_config&#x60; are required. The metric is published on the line of &#x60;machine_id&#x60;, under &#x60;name&#x60;, which is &#x60;display_name&#x60; in snake_case. Defaults: &#x60;schedule&#x60; &#x60;60s&#x60;, &#x60;enabled&#x60; &#x60;true&#x60;, &#x60;display_decimals&#x60; 2, &#x60;use_deltasum&#x60; &#x60;false&#x60;. Create is not idempotent: search by &#x60;display_name&#x60; before retrying.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. &#x60;variables&#x60; and &#x60;column_config&#x60;, when sent, replace the whole map. Changing &#x60;display_name&#x60; changes &#x60;name&#x60;.  &#x60;column_config&#x60; maps metric fields to columns the macro returns: &#x60;value&#x60; is required; &#x60;event_timestamp&#x60; is required when the macro returns more than one row per execution (otherwise the end of the query window is used). &#x60;variables&#x60; are static &#x60;$name&#x60; substitutions applied to the macro. &#x60;schedule&#x60; is a duration from &#x60;60s&#x60; to &#x60;10m&#x60;.  The machine must be on a line in your organization that you can write to, and the macro must be your organization&#39;s own or a global one. Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="oQLGeneratedMetric"></param>
        /// <returns>ApiResponse of OQLGeneratedMetric</returns>
        ApiResponse<OQLGeneratedMetric> SetOqlGeneratedMetricWithHttpInfo(OQLGeneratedMetric oQLGeneratedMetric);
        /// <summary>
        /// Create or update a scheduled OQL query
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;label&#x60;, &#x60;task_type&#x60;, and exactly one of &#x60;query&#x60; or &#x60;macro_id&#x60; are required. &#x60;interval_type&#x60; is required unless &#x60;task_type&#x60; is &#x60;create_run_interval&#x60;, where it defaults to the built-in &#x60;RUN&#x60; type. &#x60;schedule&#x60; defaults to &#x60;60s&#x60;, &#x60;enabled&#x60; to &#x60;true&#x60;. Create is not idempotent: sending the same body twice creates two scheduled queries, so search by &#x60;label&#x60; first when retrying.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. Sending &#x60;query&#x60; switches the scheduled query to that inline OQL and clears its macro; sending &#x60;macro_id&#x60; does the reverse. &#x60;variables&#x60;, when sent, replaces the whole map (&#x60;{}&#x60; clears it).  **Task types and the columns the OQL must return:** - &#x60;create_custom_interval&#x60;: line id, bucket timestamp, then a boolean \&quot;is   breaching\&quot; (or a &#x60;metadata&#x60; JSON string) column; an optional   &#x60;interval_name&#x60; column overrides &#x60;default_value&#x60; per interval.   &#x60;default_value&#x60; names the interval otherwise. - &#x60;create_run_interval&#x60;: line id, bucket timestamp, boolean column; starts and   ends runs. - &#x60;create_custom_interval_bulk&#x60;: named columns &#x60;line_id&#x60;, &#x60;start&#x60;, &#x60;end&#x60;,   &#x60;interval_name&#x60;, and optionally &#x60;metadata&#x60;; writes many intervals per   execution.  &#x60;schedule&#x60; is a Go duration such as &#x60;10s&#x60;, &#x60;1m&#x60; or &#x60;1h&#x60;. &#x60;variables&#x60; are static &#x60;$name&#x60; substitutions applied before execution. The OQL is not validated here; lines it reads are authorized when it runs.  The interval type must belong to your organization (the built-in &#x60;RUN&#x60; type is allowed, and only with &#x60;create_run_interval&#x60;). A macro must be your organization&#39;s own or a global one. Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scheduledQuery"></param>
        /// <returns>ScheduledQuery</returns>
        ScheduledQuery SetScheduledQuery(ScheduledQuery scheduledQuery);

        /// <summary>
        /// Create or update a scheduled OQL query
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;label&#x60;, &#x60;task_type&#x60;, and exactly one of &#x60;query&#x60; or &#x60;macro_id&#x60; are required. &#x60;interval_type&#x60; is required unless &#x60;task_type&#x60; is &#x60;create_run_interval&#x60;, where it defaults to the built-in &#x60;RUN&#x60; type. &#x60;schedule&#x60; defaults to &#x60;60s&#x60;, &#x60;enabled&#x60; to &#x60;true&#x60;. Create is not idempotent: sending the same body twice creates two scheduled queries, so search by &#x60;label&#x60; first when retrying.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. Sending &#x60;query&#x60; switches the scheduled query to that inline OQL and clears its macro; sending &#x60;macro_id&#x60; does the reverse. &#x60;variables&#x60;, when sent, replaces the whole map (&#x60;{}&#x60; clears it).  **Task types and the columns the OQL must return:** - &#x60;create_custom_interval&#x60;: line id, bucket timestamp, then a boolean \&quot;is   breaching\&quot; (or a &#x60;metadata&#x60; JSON string) column; an optional   &#x60;interval_name&#x60; column overrides &#x60;default_value&#x60; per interval.   &#x60;default_value&#x60; names the interval otherwise. - &#x60;create_run_interval&#x60;: line id, bucket timestamp, boolean column; starts and   ends runs. - &#x60;create_custom_interval_bulk&#x60;: named columns &#x60;line_id&#x60;, &#x60;start&#x60;, &#x60;end&#x60;,   &#x60;interval_name&#x60;, and optionally &#x60;metadata&#x60;; writes many intervals per   execution.  &#x60;schedule&#x60; is a Go duration such as &#x60;10s&#x60;, &#x60;1m&#x60; or &#x60;1h&#x60;. &#x60;variables&#x60; are static &#x60;$name&#x60; substitutions applied before execution. The OQL is not validated here; lines it reads are authorized when it runs.  The interval type must belong to your organization (the built-in &#x60;RUN&#x60; type is allowed, and only with &#x60;create_run_interval&#x60;). A macro must be your organization&#39;s own or a global one. Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scheduledQuery"></param>
        /// <returns>ApiResponse of ScheduledQuery</returns>
        ApiResponse<ScheduledQuery> SetScheduledQueryWithHttpInfo(ScheduledQuery scheduledQuery);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface ITurbineApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Delete an OQL-generated metric
        /// </summary>
        /// <remarks>
        /// Deletes an OQL-generated metric by &#x60;id&#x60; (required) and returns it as it was. It stops publishing within about a minute; values already published are kept. Deleting an id that does not exist, or was already deleted, is a 404. Requires an organization admin token and write access to the metric&#39;s line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of OQLGeneratedMetric</returns>
        System.Threading.Tasks.Task<OQLGeneratedMetric> DeleteOqlGeneratedMetricAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete an OQL-generated metric
        /// </summary>
        /// <remarks>
        /// Deletes an OQL-generated metric by &#x60;id&#x60; (required) and returns it as it was. It stops publishing within about a minute; values already published are kept. Deleting an id that does not exist, or was already deleted, is a 404. Requires an organization admin token and write access to the metric&#39;s line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (OQLGeneratedMetric)</returns>
        System.Threading.Tasks.Task<ApiResponse<OQLGeneratedMetric>> DeleteOqlGeneratedMetricWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a scheduled OQL query
        /// </summary>
        /// <remarks>
        /// Deletes a scheduled query by &#x60;id&#x60; (required) and returns it as it was. It stops running within about a minute. Intervals it already wrote are kept. Deleting an id that does not exist, or was already deleted, is a 404. Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ScheduledQuery</returns>
        System.Threading.Tasks.Task<ScheduledQuery> DeleteScheduledQueryAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a scheduled OQL query
        /// </summary>
        /// <remarks>
        /// Deletes a scheduled query by &#x60;id&#x60; (required) and returns it as it was. It stops running within about a minute. Intervals it already wrote are kept. Deleting an id that does not exist, or was already deleted, is a 404. Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ScheduledQuery)</returns>
        System.Threading.Tasks.Task<ApiResponse<ScheduledQuery>> DeleteScheduledQueryWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search OQL-generated metrics
        /// </summary>
        /// <remarks>
        /// Lists your organization&#39;s OQL-generated metrics: metrics whose values are computed by an OQL macro on a &#x60;schedule&#x60; and published as if a machine had reported them.  Every filter is optional and they combine with AND; send &#x60;{}&#x60; to list all. &#x60;line&#x60; may be given by &#x60;id&#x60;, or by &#x60;name&#x60; and &#x60;factory&#x60;. Metrics on lines you cannot read are left out. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlGeneratedMetricsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;OQLGeneratedMetric&gt;</returns>
        System.Threading.Tasks.Task<List<OQLGeneratedMetric>> SearchOqlGeneratedMetricsAsync(SearchOqlGeneratedMetricsRequest searchOqlGeneratedMetricsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search OQL-generated metrics
        /// </summary>
        /// <remarks>
        /// Lists your organization&#39;s OQL-generated metrics: metrics whose values are computed by an OQL macro on a &#x60;schedule&#x60; and published as if a machine had reported them.  Every filter is optional and they combine with AND; send &#x60;{}&#x60; to list all. &#x60;line&#x60; may be given by &#x60;id&#x60;, or by &#x60;name&#x60; and &#x60;factory&#x60;. Metrics on lines you cannot read are left out. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlGeneratedMetricsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;OQLGeneratedMetric&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<OQLGeneratedMetric>>> SearchOqlGeneratedMetricsWithHttpInfoAsync(SearchOqlGeneratedMetricsRequest searchOqlGeneratedMetricsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search scheduled OQL queries
        /// </summary>
        /// <remarks>
        /// Lists your organization&#39;s scheduled OQL queries (also called Turbine queries or detectors). Each one runs an OQL query, or an OQL macro, on a fixed &#x60;schedule&#x60; and writes intervals of &#x60;interval_type&#x60; from the result.  Every filter is optional and they combine with AND; send &#x60;{}&#x60; to list all. &#x60;interval_type&#x60; may be given by &#x60;id&#x60; or &#x60;name&#x60;.  The response includes the full OQL text. Use &#x60;search_scheduled_query_tasks&#x60; to see whether recent executions failed and why. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScheduledQueriesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ScheduledQuery&gt;</returns>
        System.Threading.Tasks.Task<List<ScheduledQuery>> SearchScheduledQueriesAsync(SearchScheduledQueriesRequest searchScheduledQueriesRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search scheduled OQL queries
        /// </summary>
        /// <remarks>
        /// Lists your organization&#39;s scheduled OQL queries (also called Turbine queries or detectors). Each one runs an OQL query, or an OQL macro, on a fixed &#x60;schedule&#x60; and writes intervals of &#x60;interval_type&#x60; from the result.  Every filter is optional and they combine with AND; send &#x60;{}&#x60; to list all. &#x60;interval_type&#x60; may be given by &#x60;id&#x60; or &#x60;name&#x60;.  The response includes the full OQL text. Use &#x60;search_scheduled_query_tasks&#x60; to see whether recent executions failed and why. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScheduledQueriesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ScheduledQuery&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<ScheduledQuery>>> SearchScheduledQueriesWithHttpInfoAsync(SearchScheduledQueriesRequest searchScheduledQueriesRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search scheduled query executions
        /// </summary>
        /// <remarks>
        /// Lists executions (tasks) of your organization&#39;s scheduled queries whose scheduled time falls in [&#x60;start&#x60;, &#x60;end&#x60;). Use it to find out whether a detector is failing and why: failed tasks carry the error in &#x60;metadata&#x60;.  &#x60;start&#x60; and &#x60;end&#x60; are required and at most 24 hours apart. &#x60;status&#x60; defaults to &#x60;[failed]&#x60;. Asking for &#x60;success&#x60; requires &#x60;scheduled_query&#x60;, since a busy organization records a successful task every few seconds. Results are newest first and capped at 1000; narrow the window if you hit the cap. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScheduledQueryTasksRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ScheduledQueryTask&gt;</returns>
        System.Threading.Tasks.Task<List<ScheduledQueryTask>> SearchScheduledQueryTasksAsync(SearchScheduledQueryTasksRequest searchScheduledQueryTasksRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search scheduled query executions
        /// </summary>
        /// <remarks>
        /// Lists executions (tasks) of your organization&#39;s scheduled queries whose scheduled time falls in [&#x60;start&#x60;, &#x60;end&#x60;). Use it to find out whether a detector is failing and why: failed tasks carry the error in &#x60;metadata&#x60;.  &#x60;start&#x60; and &#x60;end&#x60; are required and at most 24 hours apart. &#x60;status&#x60; defaults to &#x60;[failed]&#x60;. Asking for &#x60;success&#x60; requires &#x60;scheduled_query&#x60;, since a busy organization records a successful task every few seconds. Results are newest first and capped at 1000; narrow the window if you hit the cap. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScheduledQueryTasksRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ScheduledQueryTask&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<ScheduledQueryTask>>> SearchScheduledQueryTasksWithHttpInfoAsync(SearchScheduledQueryTasksRequest searchScheduledQueryTasksRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update an OQL-generated metric
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;machine_id&#x60;, &#x60;display_name&#x60;, &#x60;macro_id&#x60; and &#x60;column_config&#x60; are required. The metric is published on the line of &#x60;machine_id&#x60;, under &#x60;name&#x60;, which is &#x60;display_name&#x60; in snake_case. Defaults: &#x60;schedule&#x60; &#x60;60s&#x60;, &#x60;enabled&#x60; &#x60;true&#x60;, &#x60;display_decimals&#x60; 2, &#x60;use_deltasum&#x60; &#x60;false&#x60;. Create is not idempotent: search by &#x60;display_name&#x60; before retrying.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. &#x60;variables&#x60; and &#x60;column_config&#x60;, when sent, replace the whole map. Changing &#x60;display_name&#x60; changes &#x60;name&#x60;.  &#x60;column_config&#x60; maps metric fields to columns the macro returns: &#x60;value&#x60; is required; &#x60;event_timestamp&#x60; is required when the macro returns more than one row per execution (otherwise the end of the query window is used). &#x60;variables&#x60; are static &#x60;$name&#x60; substitutions applied to the macro. &#x60;schedule&#x60; is a duration from &#x60;60s&#x60; to &#x60;10m&#x60;.  The machine must be on a line in your organization that you can write to, and the macro must be your organization&#39;s own or a global one. Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="oQLGeneratedMetric"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of OQLGeneratedMetric</returns>
        System.Threading.Tasks.Task<OQLGeneratedMetric> SetOqlGeneratedMetricAsync(OQLGeneratedMetric oQLGeneratedMetric, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update an OQL-generated metric
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;machine_id&#x60;, &#x60;display_name&#x60;, &#x60;macro_id&#x60; and &#x60;column_config&#x60; are required. The metric is published on the line of &#x60;machine_id&#x60;, under &#x60;name&#x60;, which is &#x60;display_name&#x60; in snake_case. Defaults: &#x60;schedule&#x60; &#x60;60s&#x60;, &#x60;enabled&#x60; &#x60;true&#x60;, &#x60;display_decimals&#x60; 2, &#x60;use_deltasum&#x60; &#x60;false&#x60;. Create is not idempotent: search by &#x60;display_name&#x60; before retrying.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. &#x60;variables&#x60; and &#x60;column_config&#x60;, when sent, replace the whole map. Changing &#x60;display_name&#x60; changes &#x60;name&#x60;.  &#x60;column_config&#x60; maps metric fields to columns the macro returns: &#x60;value&#x60; is required; &#x60;event_timestamp&#x60; is required when the macro returns more than one row per execution (otherwise the end of the query window is used). &#x60;variables&#x60; are static &#x60;$name&#x60; substitutions applied to the macro. &#x60;schedule&#x60; is a duration from &#x60;60s&#x60; to &#x60;10m&#x60;.  The machine must be on a line in your organization that you can write to, and the macro must be your organization&#39;s own or a global one. Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="oQLGeneratedMetric"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (OQLGeneratedMetric)</returns>
        System.Threading.Tasks.Task<ApiResponse<OQLGeneratedMetric>> SetOqlGeneratedMetricWithHttpInfoAsync(OQLGeneratedMetric oQLGeneratedMetric, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update a scheduled OQL query
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;label&#x60;, &#x60;task_type&#x60;, and exactly one of &#x60;query&#x60; or &#x60;macro_id&#x60; are required. &#x60;interval_type&#x60; is required unless &#x60;task_type&#x60; is &#x60;create_run_interval&#x60;, where it defaults to the built-in &#x60;RUN&#x60; type. &#x60;schedule&#x60; defaults to &#x60;60s&#x60;, &#x60;enabled&#x60; to &#x60;true&#x60;. Create is not idempotent: sending the same body twice creates two scheduled queries, so search by &#x60;label&#x60; first when retrying.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. Sending &#x60;query&#x60; switches the scheduled query to that inline OQL and clears its macro; sending &#x60;macro_id&#x60; does the reverse. &#x60;variables&#x60;, when sent, replaces the whole map (&#x60;{}&#x60; clears it).  **Task types and the columns the OQL must return:** - &#x60;create_custom_interval&#x60;: line id, bucket timestamp, then a boolean \&quot;is   breaching\&quot; (or a &#x60;metadata&#x60; JSON string) column; an optional   &#x60;interval_name&#x60; column overrides &#x60;default_value&#x60; per interval.   &#x60;default_value&#x60; names the interval otherwise. - &#x60;create_run_interval&#x60;: line id, bucket timestamp, boolean column; starts and   ends runs. - &#x60;create_custom_interval_bulk&#x60;: named columns &#x60;line_id&#x60;, &#x60;start&#x60;, &#x60;end&#x60;,   &#x60;interval_name&#x60;, and optionally &#x60;metadata&#x60;; writes many intervals per   execution.  &#x60;schedule&#x60; is a Go duration such as &#x60;10s&#x60;, &#x60;1m&#x60; or &#x60;1h&#x60;. &#x60;variables&#x60; are static &#x60;$name&#x60; substitutions applied before execution. The OQL is not validated here; lines it reads are authorized when it runs.  The interval type must belong to your organization (the built-in &#x60;RUN&#x60; type is allowed, and only with &#x60;create_run_interval&#x60;). A macro must be your organization&#39;s own or a global one. Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scheduledQuery"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ScheduledQuery</returns>
        System.Threading.Tasks.Task<ScheduledQuery> SetScheduledQueryAsync(ScheduledQuery scheduledQuery, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update a scheduled OQL query
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;label&#x60;, &#x60;task_type&#x60;, and exactly one of &#x60;query&#x60; or &#x60;macro_id&#x60; are required. &#x60;interval_type&#x60; is required unless &#x60;task_type&#x60; is &#x60;create_run_interval&#x60;, where it defaults to the built-in &#x60;RUN&#x60; type. &#x60;schedule&#x60; defaults to &#x60;60s&#x60;, &#x60;enabled&#x60; to &#x60;true&#x60;. Create is not idempotent: sending the same body twice creates two scheduled queries, so search by &#x60;label&#x60; first when retrying.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. Sending &#x60;query&#x60; switches the scheduled query to that inline OQL and clears its macro; sending &#x60;macro_id&#x60; does the reverse. &#x60;variables&#x60;, when sent, replaces the whole map (&#x60;{}&#x60; clears it).  **Task types and the columns the OQL must return:** - &#x60;create_custom_interval&#x60;: line id, bucket timestamp, then a boolean \&quot;is   breaching\&quot; (or a &#x60;metadata&#x60; JSON string) column; an optional   &#x60;interval_name&#x60; column overrides &#x60;default_value&#x60; per interval.   &#x60;default_value&#x60; names the interval otherwise. - &#x60;create_run_interval&#x60;: line id, bucket timestamp, boolean column; starts and   ends runs. - &#x60;create_custom_interval_bulk&#x60;: named columns &#x60;line_id&#x60;, &#x60;start&#x60;, &#x60;end&#x60;,   &#x60;interval_name&#x60;, and optionally &#x60;metadata&#x60;; writes many intervals per   execution.  &#x60;schedule&#x60; is a Go duration such as &#x60;10s&#x60;, &#x60;1m&#x60; or &#x60;1h&#x60;. &#x60;variables&#x60; are static &#x60;$name&#x60; substitutions applied before execution. The OQL is not validated here; lines it reads are authorized when it runs.  The interval type must belong to your organization (the built-in &#x60;RUN&#x60; type is allowed, and only with &#x60;create_run_interval&#x60;). A macro must be your organization&#39;s own or a global one. Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scheduledQuery"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ScheduledQuery)</returns>
        System.Threading.Tasks.Task<ApiResponse<ScheduledQuery>> SetScheduledQueryWithHttpInfoAsync(ScheduledQuery scheduledQuery, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface ITurbineApi : ITurbineApiSync, ITurbineApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class TurbineApi : IDisposable, ITurbineApi
    {
        private Oden.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="TurbineApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public TurbineApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TurbineApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public TurbineApi(string basePath)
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
        /// Initializes a new instance of the <see cref="TurbineApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public TurbineApi(Oden.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="TurbineApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public TurbineApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TurbineApi"/> class.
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
        public TurbineApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="TurbineApi"/> class using Configuration object.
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
        public TurbineApi(HttpClient client, Oden.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="TurbineApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public TurbineApi(Oden.Client.ISynchronousClient client, Oden.Client.IAsynchronousClient asyncClient, Oden.Client.IReadableConfiguration configuration)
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
        /// Delete an OQL-generated metric Deletes an OQL-generated metric by &#x60;id&#x60; (required) and returns it as it was. It stops publishing within about a minute; values already published are kept. Deleting an id that does not exist, or was already deleted, is a 404. Requires an organization admin token and write access to the metric&#39;s line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>OQLGeneratedMetric</returns>
        public OQLGeneratedMetric DeleteOqlGeneratedMetric(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            Oden.Client.ApiResponse<OQLGeneratedMetric> localVarResponse = DeleteOqlGeneratedMetricWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete an OQL-generated metric Deletes an OQL-generated metric by &#x60;id&#x60; (required) and returns it as it was. It stops publishing within about a minute; values already published are kept. Deleting an id that does not exist, or was already deleted, is a 404. Requires an organization admin token and write access to the metric&#39;s line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of OQLGeneratedMetric</returns>
        public Oden.Client.ApiResponse<OQLGeneratedMetric> DeleteOqlGeneratedMetricWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling TurbineApi->DeleteOqlGeneratedMetric");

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
            var localVarResponse = this.Client.Post<OQLGeneratedMetric>("/v2/oql_generated_metric/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteOqlGeneratedMetric", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete an OQL-generated metric Deletes an OQL-generated metric by &#x60;id&#x60; (required) and returns it as it was. It stops publishing within about a minute; values already published are kept. Deleting an id that does not exist, or was already deleted, is a 404. Requires an organization admin token and write access to the metric&#39;s line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of OQLGeneratedMetric</returns>
        public async System.Threading.Tasks.Task<OQLGeneratedMetric> DeleteOqlGeneratedMetricAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<OQLGeneratedMetric> localVarResponse = await DeleteOqlGeneratedMetricWithHttpInfoAsync(searchUnmappedTagsRequestDevicesInner, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete an OQL-generated metric Deletes an OQL-generated metric by &#x60;id&#x60; (required) and returns it as it was. It stops publishing within about a minute; values already published are kept. Deleting an id that does not exist, or was already deleted, is a 404. Requires an organization admin token and write access to the metric&#39;s line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (OQLGeneratedMetric)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<OQLGeneratedMetric>> DeleteOqlGeneratedMetricWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling TurbineApi->DeleteOqlGeneratedMetric");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<OQLGeneratedMetric>("/v2/oql_generated_metric/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteOqlGeneratedMetric", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a scheduled OQL query Deletes a scheduled query by &#x60;id&#x60; (required) and returns it as it was. It stops running within about a minute. Intervals it already wrote are kept. Deleting an id that does not exist, or was already deleted, is a 404. Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ScheduledQuery</returns>
        public ScheduledQuery DeleteScheduledQuery(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            Oden.Client.ApiResponse<ScheduledQuery> localVarResponse = DeleteScheduledQueryWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a scheduled OQL query Deletes a scheduled query by &#x60;id&#x60; (required) and returns it as it was. It stops running within about a minute. Intervals it already wrote are kept. Deleting an id that does not exist, or was already deleted, is a 404. Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of ScheduledQuery</returns>
        public Oden.Client.ApiResponse<ScheduledQuery> DeleteScheduledQueryWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling TurbineApi->DeleteScheduledQuery");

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
            var localVarResponse = this.Client.Post<ScheduledQuery>("/v2/scheduled_query/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteScheduledQuery", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a scheduled OQL query Deletes a scheduled query by &#x60;id&#x60; (required) and returns it as it was. It stops running within about a minute. Intervals it already wrote are kept. Deleting an id that does not exist, or was already deleted, is a 404. Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ScheduledQuery</returns>
        public async System.Threading.Tasks.Task<ScheduledQuery> DeleteScheduledQueryAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<ScheduledQuery> localVarResponse = await DeleteScheduledQueryWithHttpInfoAsync(searchUnmappedTagsRequestDevicesInner, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a scheduled OQL query Deletes a scheduled query by &#x60;id&#x60; (required) and returns it as it was. It stops running within about a minute. Intervals it already wrote are kept. Deleting an id that does not exist, or was already deleted, is a 404. Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ScheduledQuery)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<ScheduledQuery>> DeleteScheduledQueryWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling TurbineApi->DeleteScheduledQuery");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<ScheduledQuery>("/v2/scheduled_query/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteScheduledQuery", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search OQL-generated metrics Lists your organization&#39;s OQL-generated metrics: metrics whose values are computed by an OQL macro on a &#x60;schedule&#x60; and published as if a machine had reported them.  Every filter is optional and they combine with AND; send &#x60;{}&#x60; to list all. &#x60;line&#x60; may be given by &#x60;id&#x60;, or by &#x60;name&#x60; and &#x60;factory&#x60;. Metrics on lines you cannot read are left out. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlGeneratedMetricsRequest"></param>
        /// <returns>List&lt;OQLGeneratedMetric&gt;</returns>
        public List<OQLGeneratedMetric> SearchOqlGeneratedMetrics(SearchOqlGeneratedMetricsRequest searchOqlGeneratedMetricsRequest)
        {
            Oden.Client.ApiResponse<List<OQLGeneratedMetric>> localVarResponse = SearchOqlGeneratedMetricsWithHttpInfo(searchOqlGeneratedMetricsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search OQL-generated metrics Lists your organization&#39;s OQL-generated metrics: metrics whose values are computed by an OQL macro on a &#x60;schedule&#x60; and published as if a machine had reported them.  Every filter is optional and they combine with AND; send &#x60;{}&#x60; to list all. &#x60;line&#x60; may be given by &#x60;id&#x60;, or by &#x60;name&#x60; and &#x60;factory&#x60;. Metrics on lines you cannot read are left out. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlGeneratedMetricsRequest"></param>
        /// <returns>ApiResponse of List&lt;OQLGeneratedMetric&gt;</returns>
        public Oden.Client.ApiResponse<List<OQLGeneratedMetric>> SearchOqlGeneratedMetricsWithHttpInfo(SearchOqlGeneratedMetricsRequest searchOqlGeneratedMetricsRequest)
        {
            // verify the required parameter 'searchOqlGeneratedMetricsRequest' is set
            if (searchOqlGeneratedMetricsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchOqlGeneratedMetricsRequest' when calling TurbineApi->SearchOqlGeneratedMetrics");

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

            localVarRequestOptions.Data = searchOqlGeneratedMetricsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<OQLGeneratedMetric>>("/v2/oql_generated_metric/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchOqlGeneratedMetrics", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search OQL-generated metrics Lists your organization&#39;s OQL-generated metrics: metrics whose values are computed by an OQL macro on a &#x60;schedule&#x60; and published as if a machine had reported them.  Every filter is optional and they combine with AND; send &#x60;{}&#x60; to list all. &#x60;line&#x60; may be given by &#x60;id&#x60;, or by &#x60;name&#x60; and &#x60;factory&#x60;. Metrics on lines you cannot read are left out. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlGeneratedMetricsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;OQLGeneratedMetric&gt;</returns>
        public async System.Threading.Tasks.Task<List<OQLGeneratedMetric>> SearchOqlGeneratedMetricsAsync(SearchOqlGeneratedMetricsRequest searchOqlGeneratedMetricsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<OQLGeneratedMetric>> localVarResponse = await SearchOqlGeneratedMetricsWithHttpInfoAsync(searchOqlGeneratedMetricsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search OQL-generated metrics Lists your organization&#39;s OQL-generated metrics: metrics whose values are computed by an OQL macro on a &#x60;schedule&#x60; and published as if a machine had reported them.  Every filter is optional and they combine with AND; send &#x60;{}&#x60; to list all. &#x60;line&#x60; may be given by &#x60;id&#x60;, or by &#x60;name&#x60; and &#x60;factory&#x60;. Metrics on lines you cannot read are left out. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlGeneratedMetricsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;OQLGeneratedMetric&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<OQLGeneratedMetric>>> SearchOqlGeneratedMetricsWithHttpInfoAsync(SearchOqlGeneratedMetricsRequest searchOqlGeneratedMetricsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchOqlGeneratedMetricsRequest' is set
            if (searchOqlGeneratedMetricsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchOqlGeneratedMetricsRequest' when calling TurbineApi->SearchOqlGeneratedMetrics");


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

            localVarRequestOptions.Data = searchOqlGeneratedMetricsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<OQLGeneratedMetric>>("/v2/oql_generated_metric/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchOqlGeneratedMetrics", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search scheduled OQL queries Lists your organization&#39;s scheduled OQL queries (also called Turbine queries or detectors). Each one runs an OQL query, or an OQL macro, on a fixed &#x60;schedule&#x60; and writes intervals of &#x60;interval_type&#x60; from the result.  Every filter is optional and they combine with AND; send &#x60;{}&#x60; to list all. &#x60;interval_type&#x60; may be given by &#x60;id&#x60; or &#x60;name&#x60;.  The response includes the full OQL text. Use &#x60;search_scheduled_query_tasks&#x60; to see whether recent executions failed and why. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScheduledQueriesRequest"></param>
        /// <returns>List&lt;ScheduledQuery&gt;</returns>
        public List<ScheduledQuery> SearchScheduledQueries(SearchScheduledQueriesRequest searchScheduledQueriesRequest)
        {
            Oden.Client.ApiResponse<List<ScheduledQuery>> localVarResponse = SearchScheduledQueriesWithHttpInfo(searchScheduledQueriesRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search scheduled OQL queries Lists your organization&#39;s scheduled OQL queries (also called Turbine queries or detectors). Each one runs an OQL query, or an OQL macro, on a fixed &#x60;schedule&#x60; and writes intervals of &#x60;interval_type&#x60; from the result.  Every filter is optional and they combine with AND; send &#x60;{}&#x60; to list all. &#x60;interval_type&#x60; may be given by &#x60;id&#x60; or &#x60;name&#x60;.  The response includes the full OQL text. Use &#x60;search_scheduled_query_tasks&#x60; to see whether recent executions failed and why. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScheduledQueriesRequest"></param>
        /// <returns>ApiResponse of List&lt;ScheduledQuery&gt;</returns>
        public Oden.Client.ApiResponse<List<ScheduledQuery>> SearchScheduledQueriesWithHttpInfo(SearchScheduledQueriesRequest searchScheduledQueriesRequest)
        {
            // verify the required parameter 'searchScheduledQueriesRequest' is set
            if (searchScheduledQueriesRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchScheduledQueriesRequest' when calling TurbineApi->SearchScheduledQueries");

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

            localVarRequestOptions.Data = searchScheduledQueriesRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<ScheduledQuery>>("/v2/scheduled_query/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchScheduledQueries", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search scheduled OQL queries Lists your organization&#39;s scheduled OQL queries (also called Turbine queries or detectors). Each one runs an OQL query, or an OQL macro, on a fixed &#x60;schedule&#x60; and writes intervals of &#x60;interval_type&#x60; from the result.  Every filter is optional and they combine with AND; send &#x60;{}&#x60; to list all. &#x60;interval_type&#x60; may be given by &#x60;id&#x60; or &#x60;name&#x60;.  The response includes the full OQL text. Use &#x60;search_scheduled_query_tasks&#x60; to see whether recent executions failed and why. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScheduledQueriesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ScheduledQuery&gt;</returns>
        public async System.Threading.Tasks.Task<List<ScheduledQuery>> SearchScheduledQueriesAsync(SearchScheduledQueriesRequest searchScheduledQueriesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<ScheduledQuery>> localVarResponse = await SearchScheduledQueriesWithHttpInfoAsync(searchScheduledQueriesRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search scheduled OQL queries Lists your organization&#39;s scheduled OQL queries (also called Turbine queries or detectors). Each one runs an OQL query, or an OQL macro, on a fixed &#x60;schedule&#x60; and writes intervals of &#x60;interval_type&#x60; from the result.  Every filter is optional and they combine with AND; send &#x60;{}&#x60; to list all. &#x60;interval_type&#x60; may be given by &#x60;id&#x60; or &#x60;name&#x60;.  The response includes the full OQL text. Use &#x60;search_scheduled_query_tasks&#x60; to see whether recent executions failed and why. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScheduledQueriesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ScheduledQuery&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<ScheduledQuery>>> SearchScheduledQueriesWithHttpInfoAsync(SearchScheduledQueriesRequest searchScheduledQueriesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchScheduledQueriesRequest' is set
            if (searchScheduledQueriesRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchScheduledQueriesRequest' when calling TurbineApi->SearchScheduledQueries");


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

            localVarRequestOptions.Data = searchScheduledQueriesRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<ScheduledQuery>>("/v2/scheduled_query/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchScheduledQueries", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search scheduled query executions Lists executions (tasks) of your organization&#39;s scheduled queries whose scheduled time falls in [&#x60;start&#x60;, &#x60;end&#x60;). Use it to find out whether a detector is failing and why: failed tasks carry the error in &#x60;metadata&#x60;.  &#x60;start&#x60; and &#x60;end&#x60; are required and at most 24 hours apart. &#x60;status&#x60; defaults to &#x60;[failed]&#x60;. Asking for &#x60;success&#x60; requires &#x60;scheduled_query&#x60;, since a busy organization records a successful task every few seconds. Results are newest first and capped at 1000; narrow the window if you hit the cap. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScheduledQueryTasksRequest"></param>
        /// <returns>List&lt;ScheduledQueryTask&gt;</returns>
        public List<ScheduledQueryTask> SearchScheduledQueryTasks(SearchScheduledQueryTasksRequest searchScheduledQueryTasksRequest)
        {
            Oden.Client.ApiResponse<List<ScheduledQueryTask>> localVarResponse = SearchScheduledQueryTasksWithHttpInfo(searchScheduledQueryTasksRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search scheduled query executions Lists executions (tasks) of your organization&#39;s scheduled queries whose scheduled time falls in [&#x60;start&#x60;, &#x60;end&#x60;). Use it to find out whether a detector is failing and why: failed tasks carry the error in &#x60;metadata&#x60;.  &#x60;start&#x60; and &#x60;end&#x60; are required and at most 24 hours apart. &#x60;status&#x60; defaults to &#x60;[failed]&#x60;. Asking for &#x60;success&#x60; requires &#x60;scheduled_query&#x60;, since a busy organization records a successful task every few seconds. Results are newest first and capped at 1000; narrow the window if you hit the cap. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScheduledQueryTasksRequest"></param>
        /// <returns>ApiResponse of List&lt;ScheduledQueryTask&gt;</returns>
        public Oden.Client.ApiResponse<List<ScheduledQueryTask>> SearchScheduledQueryTasksWithHttpInfo(SearchScheduledQueryTasksRequest searchScheduledQueryTasksRequest)
        {
            // verify the required parameter 'searchScheduledQueryTasksRequest' is set
            if (searchScheduledQueryTasksRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchScheduledQueryTasksRequest' when calling TurbineApi->SearchScheduledQueryTasks");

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

            localVarRequestOptions.Data = searchScheduledQueryTasksRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<ScheduledQueryTask>>("/v2/scheduled_query_task/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchScheduledQueryTasks", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search scheduled query executions Lists executions (tasks) of your organization&#39;s scheduled queries whose scheduled time falls in [&#x60;start&#x60;, &#x60;end&#x60;). Use it to find out whether a detector is failing and why: failed tasks carry the error in &#x60;metadata&#x60;.  &#x60;start&#x60; and &#x60;end&#x60; are required and at most 24 hours apart. &#x60;status&#x60; defaults to &#x60;[failed]&#x60;. Asking for &#x60;success&#x60; requires &#x60;scheduled_query&#x60;, since a busy organization records a successful task every few seconds. Results are newest first and capped at 1000; narrow the window if you hit the cap. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScheduledQueryTasksRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ScheduledQueryTask&gt;</returns>
        public async System.Threading.Tasks.Task<List<ScheduledQueryTask>> SearchScheduledQueryTasksAsync(SearchScheduledQueryTasksRequest searchScheduledQueryTasksRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<ScheduledQueryTask>> localVarResponse = await SearchScheduledQueryTasksWithHttpInfoAsync(searchScheduledQueryTasksRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search scheduled query executions Lists executions (tasks) of your organization&#39;s scheduled queries whose scheduled time falls in [&#x60;start&#x60;, &#x60;end&#x60;). Use it to find out whether a detector is failing and why: failed tasks carry the error in &#x60;metadata&#x60;.  &#x60;start&#x60; and &#x60;end&#x60; are required and at most 24 hours apart. &#x60;status&#x60; defaults to &#x60;[failed]&#x60;. Asking for &#x60;success&#x60; requires &#x60;scheduled_query&#x60;, since a busy organization records a successful task every few seconds. Results are newest first and capped at 1000; narrow the window if you hit the cap. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScheduledQueryTasksRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ScheduledQueryTask&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<ScheduledQueryTask>>> SearchScheduledQueryTasksWithHttpInfoAsync(SearchScheduledQueryTasksRequest searchScheduledQueryTasksRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchScheduledQueryTasksRequest' is set
            if (searchScheduledQueryTasksRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchScheduledQueryTasksRequest' when calling TurbineApi->SearchScheduledQueryTasks");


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

            localVarRequestOptions.Data = searchScheduledQueryTasksRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<ScheduledQueryTask>>("/v2/scheduled_query_task/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchScheduledQueryTasks", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update an OQL-generated metric **Create** (no &#x60;id&#x60;): &#x60;machine_id&#x60;, &#x60;display_name&#x60;, &#x60;macro_id&#x60; and &#x60;column_config&#x60; are required. The metric is published on the line of &#x60;machine_id&#x60;, under &#x60;name&#x60;, which is &#x60;display_name&#x60; in snake_case. Defaults: &#x60;schedule&#x60; &#x60;60s&#x60;, &#x60;enabled&#x60; &#x60;true&#x60;, &#x60;display_decimals&#x60; 2, &#x60;use_deltasum&#x60; &#x60;false&#x60;. Create is not idempotent: search by &#x60;display_name&#x60; before retrying.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. &#x60;variables&#x60; and &#x60;column_config&#x60;, when sent, replace the whole map. Changing &#x60;display_name&#x60; changes &#x60;name&#x60;.  &#x60;column_config&#x60; maps metric fields to columns the macro returns: &#x60;value&#x60; is required; &#x60;event_timestamp&#x60; is required when the macro returns more than one row per execution (otherwise the end of the query window is used). &#x60;variables&#x60; are static &#x60;$name&#x60; substitutions applied to the macro. &#x60;schedule&#x60; is a duration from &#x60;60s&#x60; to &#x60;10m&#x60;.  The machine must be on a line in your organization that you can write to, and the macro must be your organization&#39;s own or a global one. Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="oQLGeneratedMetric"></param>
        /// <returns>OQLGeneratedMetric</returns>
        public OQLGeneratedMetric SetOqlGeneratedMetric(OQLGeneratedMetric oQLGeneratedMetric)
        {
            Oden.Client.ApiResponse<OQLGeneratedMetric> localVarResponse = SetOqlGeneratedMetricWithHttpInfo(oQLGeneratedMetric);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update an OQL-generated metric **Create** (no &#x60;id&#x60;): &#x60;machine_id&#x60;, &#x60;display_name&#x60;, &#x60;macro_id&#x60; and &#x60;column_config&#x60; are required. The metric is published on the line of &#x60;machine_id&#x60;, under &#x60;name&#x60;, which is &#x60;display_name&#x60; in snake_case. Defaults: &#x60;schedule&#x60; &#x60;60s&#x60;, &#x60;enabled&#x60; &#x60;true&#x60;, &#x60;display_decimals&#x60; 2, &#x60;use_deltasum&#x60; &#x60;false&#x60;. Create is not idempotent: search by &#x60;display_name&#x60; before retrying.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. &#x60;variables&#x60; and &#x60;column_config&#x60;, when sent, replace the whole map. Changing &#x60;display_name&#x60; changes &#x60;name&#x60;.  &#x60;column_config&#x60; maps metric fields to columns the macro returns: &#x60;value&#x60; is required; &#x60;event_timestamp&#x60; is required when the macro returns more than one row per execution (otherwise the end of the query window is used). &#x60;variables&#x60; are static &#x60;$name&#x60; substitutions applied to the macro. &#x60;schedule&#x60; is a duration from &#x60;60s&#x60; to &#x60;10m&#x60;.  The machine must be on a line in your organization that you can write to, and the macro must be your organization&#39;s own or a global one. Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="oQLGeneratedMetric"></param>
        /// <returns>ApiResponse of OQLGeneratedMetric</returns>
        public Oden.Client.ApiResponse<OQLGeneratedMetric> SetOqlGeneratedMetricWithHttpInfo(OQLGeneratedMetric oQLGeneratedMetric)
        {
            // verify the required parameter 'oQLGeneratedMetric' is set
            if (oQLGeneratedMetric == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'oQLGeneratedMetric' when calling TurbineApi->SetOqlGeneratedMetric");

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

            localVarRequestOptions.Data = oQLGeneratedMetric;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<OQLGeneratedMetric>("/v2/oql_generated_metric/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetOqlGeneratedMetric", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update an OQL-generated metric **Create** (no &#x60;id&#x60;): &#x60;machine_id&#x60;, &#x60;display_name&#x60;, &#x60;macro_id&#x60; and &#x60;column_config&#x60; are required. The metric is published on the line of &#x60;machine_id&#x60;, under &#x60;name&#x60;, which is &#x60;display_name&#x60; in snake_case. Defaults: &#x60;schedule&#x60; &#x60;60s&#x60;, &#x60;enabled&#x60; &#x60;true&#x60;, &#x60;display_decimals&#x60; 2, &#x60;use_deltasum&#x60; &#x60;false&#x60;. Create is not idempotent: search by &#x60;display_name&#x60; before retrying.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. &#x60;variables&#x60; and &#x60;column_config&#x60;, when sent, replace the whole map. Changing &#x60;display_name&#x60; changes &#x60;name&#x60;.  &#x60;column_config&#x60; maps metric fields to columns the macro returns: &#x60;value&#x60; is required; &#x60;event_timestamp&#x60; is required when the macro returns more than one row per execution (otherwise the end of the query window is used). &#x60;variables&#x60; are static &#x60;$name&#x60; substitutions applied to the macro. &#x60;schedule&#x60; is a duration from &#x60;60s&#x60; to &#x60;10m&#x60;.  The machine must be on a line in your organization that you can write to, and the macro must be your organization&#39;s own or a global one. Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="oQLGeneratedMetric"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of OQLGeneratedMetric</returns>
        public async System.Threading.Tasks.Task<OQLGeneratedMetric> SetOqlGeneratedMetricAsync(OQLGeneratedMetric oQLGeneratedMetric, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<OQLGeneratedMetric> localVarResponse = await SetOqlGeneratedMetricWithHttpInfoAsync(oQLGeneratedMetric, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update an OQL-generated metric **Create** (no &#x60;id&#x60;): &#x60;machine_id&#x60;, &#x60;display_name&#x60;, &#x60;macro_id&#x60; and &#x60;column_config&#x60; are required. The metric is published on the line of &#x60;machine_id&#x60;, under &#x60;name&#x60;, which is &#x60;display_name&#x60; in snake_case. Defaults: &#x60;schedule&#x60; &#x60;60s&#x60;, &#x60;enabled&#x60; &#x60;true&#x60;, &#x60;display_decimals&#x60; 2, &#x60;use_deltasum&#x60; &#x60;false&#x60;. Create is not idempotent: search by &#x60;display_name&#x60; before retrying.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. &#x60;variables&#x60; and &#x60;column_config&#x60;, when sent, replace the whole map. Changing &#x60;display_name&#x60; changes &#x60;name&#x60;.  &#x60;column_config&#x60; maps metric fields to columns the macro returns: &#x60;value&#x60; is required; &#x60;event_timestamp&#x60; is required when the macro returns more than one row per execution (otherwise the end of the query window is used). &#x60;variables&#x60; are static &#x60;$name&#x60; substitutions applied to the macro. &#x60;schedule&#x60; is a duration from &#x60;60s&#x60; to &#x60;10m&#x60;.  The machine must be on a line in your organization that you can write to, and the macro must be your organization&#39;s own or a global one. Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="oQLGeneratedMetric"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (OQLGeneratedMetric)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<OQLGeneratedMetric>> SetOqlGeneratedMetricWithHttpInfoAsync(OQLGeneratedMetric oQLGeneratedMetric, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'oQLGeneratedMetric' is set
            if (oQLGeneratedMetric == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'oQLGeneratedMetric' when calling TurbineApi->SetOqlGeneratedMetric");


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

            localVarRequestOptions.Data = oQLGeneratedMetric;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<OQLGeneratedMetric>("/v2/oql_generated_metric/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetOqlGeneratedMetric", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a scheduled OQL query **Create** (no &#x60;id&#x60;): &#x60;label&#x60;, &#x60;task_type&#x60;, and exactly one of &#x60;query&#x60; or &#x60;macro_id&#x60; are required. &#x60;interval_type&#x60; is required unless &#x60;task_type&#x60; is &#x60;create_run_interval&#x60;, where it defaults to the built-in &#x60;RUN&#x60; type. &#x60;schedule&#x60; defaults to &#x60;60s&#x60;, &#x60;enabled&#x60; to &#x60;true&#x60;. Create is not idempotent: sending the same body twice creates two scheduled queries, so search by &#x60;label&#x60; first when retrying.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. Sending &#x60;query&#x60; switches the scheduled query to that inline OQL and clears its macro; sending &#x60;macro_id&#x60; does the reverse. &#x60;variables&#x60;, when sent, replaces the whole map (&#x60;{}&#x60; clears it).  **Task types and the columns the OQL must return:** - &#x60;create_custom_interval&#x60;: line id, bucket timestamp, then a boolean \&quot;is   breaching\&quot; (or a &#x60;metadata&#x60; JSON string) column; an optional   &#x60;interval_name&#x60; column overrides &#x60;default_value&#x60; per interval.   &#x60;default_value&#x60; names the interval otherwise. - &#x60;create_run_interval&#x60;: line id, bucket timestamp, boolean column; starts and   ends runs. - &#x60;create_custom_interval_bulk&#x60;: named columns &#x60;line_id&#x60;, &#x60;start&#x60;, &#x60;end&#x60;,   &#x60;interval_name&#x60;, and optionally &#x60;metadata&#x60;; writes many intervals per   execution.  &#x60;schedule&#x60; is a Go duration such as &#x60;10s&#x60;, &#x60;1m&#x60; or &#x60;1h&#x60;. &#x60;variables&#x60; are static &#x60;$name&#x60; substitutions applied before execution. The OQL is not validated here; lines it reads are authorized when it runs.  The interval type must belong to your organization (the built-in &#x60;RUN&#x60; type is allowed, and only with &#x60;create_run_interval&#x60;). A macro must be your organization&#39;s own or a global one. Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scheduledQuery"></param>
        /// <returns>ScheduledQuery</returns>
        public ScheduledQuery SetScheduledQuery(ScheduledQuery scheduledQuery)
        {
            Oden.Client.ApiResponse<ScheduledQuery> localVarResponse = SetScheduledQueryWithHttpInfo(scheduledQuery);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a scheduled OQL query **Create** (no &#x60;id&#x60;): &#x60;label&#x60;, &#x60;task_type&#x60;, and exactly one of &#x60;query&#x60; or &#x60;macro_id&#x60; are required. &#x60;interval_type&#x60; is required unless &#x60;task_type&#x60; is &#x60;create_run_interval&#x60;, where it defaults to the built-in &#x60;RUN&#x60; type. &#x60;schedule&#x60; defaults to &#x60;60s&#x60;, &#x60;enabled&#x60; to &#x60;true&#x60;. Create is not idempotent: sending the same body twice creates two scheduled queries, so search by &#x60;label&#x60; first when retrying.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. Sending &#x60;query&#x60; switches the scheduled query to that inline OQL and clears its macro; sending &#x60;macro_id&#x60; does the reverse. &#x60;variables&#x60;, when sent, replaces the whole map (&#x60;{}&#x60; clears it).  **Task types and the columns the OQL must return:** - &#x60;create_custom_interval&#x60;: line id, bucket timestamp, then a boolean \&quot;is   breaching\&quot; (or a &#x60;metadata&#x60; JSON string) column; an optional   &#x60;interval_name&#x60; column overrides &#x60;default_value&#x60; per interval.   &#x60;default_value&#x60; names the interval otherwise. - &#x60;create_run_interval&#x60;: line id, bucket timestamp, boolean column; starts and   ends runs. - &#x60;create_custom_interval_bulk&#x60;: named columns &#x60;line_id&#x60;, &#x60;start&#x60;, &#x60;end&#x60;,   &#x60;interval_name&#x60;, and optionally &#x60;metadata&#x60;; writes many intervals per   execution.  &#x60;schedule&#x60; is a Go duration such as &#x60;10s&#x60;, &#x60;1m&#x60; or &#x60;1h&#x60;. &#x60;variables&#x60; are static &#x60;$name&#x60; substitutions applied before execution. The OQL is not validated here; lines it reads are authorized when it runs.  The interval type must belong to your organization (the built-in &#x60;RUN&#x60; type is allowed, and only with &#x60;create_run_interval&#x60;). A macro must be your organization&#39;s own or a global one. Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scheduledQuery"></param>
        /// <returns>ApiResponse of ScheduledQuery</returns>
        public Oden.Client.ApiResponse<ScheduledQuery> SetScheduledQueryWithHttpInfo(ScheduledQuery scheduledQuery)
        {
            // verify the required parameter 'scheduledQuery' is set
            if (scheduledQuery == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'scheduledQuery' when calling TurbineApi->SetScheduledQuery");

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

            localVarRequestOptions.Data = scheduledQuery;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<ScheduledQuery>("/v2/scheduled_query/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetScheduledQuery", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a scheduled OQL query **Create** (no &#x60;id&#x60;): &#x60;label&#x60;, &#x60;task_type&#x60;, and exactly one of &#x60;query&#x60; or &#x60;macro_id&#x60; are required. &#x60;interval_type&#x60; is required unless &#x60;task_type&#x60; is &#x60;create_run_interval&#x60;, where it defaults to the built-in &#x60;RUN&#x60; type. &#x60;schedule&#x60; defaults to &#x60;60s&#x60;, &#x60;enabled&#x60; to &#x60;true&#x60;. Create is not idempotent: sending the same body twice creates two scheduled queries, so search by &#x60;label&#x60; first when retrying.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. Sending &#x60;query&#x60; switches the scheduled query to that inline OQL and clears its macro; sending &#x60;macro_id&#x60; does the reverse. &#x60;variables&#x60;, when sent, replaces the whole map (&#x60;{}&#x60; clears it).  **Task types and the columns the OQL must return:** - &#x60;create_custom_interval&#x60;: line id, bucket timestamp, then a boolean \&quot;is   breaching\&quot; (or a &#x60;metadata&#x60; JSON string) column; an optional   &#x60;interval_name&#x60; column overrides &#x60;default_value&#x60; per interval.   &#x60;default_value&#x60; names the interval otherwise. - &#x60;create_run_interval&#x60;: line id, bucket timestamp, boolean column; starts and   ends runs. - &#x60;create_custom_interval_bulk&#x60;: named columns &#x60;line_id&#x60;, &#x60;start&#x60;, &#x60;end&#x60;,   &#x60;interval_name&#x60;, and optionally &#x60;metadata&#x60;; writes many intervals per   execution.  &#x60;schedule&#x60; is a Go duration such as &#x60;10s&#x60;, &#x60;1m&#x60; or &#x60;1h&#x60;. &#x60;variables&#x60; are static &#x60;$name&#x60; substitutions applied before execution. The OQL is not validated here; lines it reads are authorized when it runs.  The interval type must belong to your organization (the built-in &#x60;RUN&#x60; type is allowed, and only with &#x60;create_run_interval&#x60;). A macro must be your organization&#39;s own or a global one. Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scheduledQuery"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ScheduledQuery</returns>
        public async System.Threading.Tasks.Task<ScheduledQuery> SetScheduledQueryAsync(ScheduledQuery scheduledQuery, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<ScheduledQuery> localVarResponse = await SetScheduledQueryWithHttpInfoAsync(scheduledQuery, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a scheduled OQL query **Create** (no &#x60;id&#x60;): &#x60;label&#x60;, &#x60;task_type&#x60;, and exactly one of &#x60;query&#x60; or &#x60;macro_id&#x60; are required. &#x60;interval_type&#x60; is required unless &#x60;task_type&#x60; is &#x60;create_run_interval&#x60;, where it defaults to the built-in &#x60;RUN&#x60; type. &#x60;schedule&#x60; defaults to &#x60;60s&#x60;, &#x60;enabled&#x60; to &#x60;true&#x60;. Create is not idempotent: sending the same body twice creates two scheduled queries, so search by &#x60;label&#x60; first when retrying.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. Sending &#x60;query&#x60; switches the scheduled query to that inline OQL and clears its macro; sending &#x60;macro_id&#x60; does the reverse. &#x60;variables&#x60;, when sent, replaces the whole map (&#x60;{}&#x60; clears it).  **Task types and the columns the OQL must return:** - &#x60;create_custom_interval&#x60;: line id, bucket timestamp, then a boolean \&quot;is   breaching\&quot; (or a &#x60;metadata&#x60; JSON string) column; an optional   &#x60;interval_name&#x60; column overrides &#x60;default_value&#x60; per interval.   &#x60;default_value&#x60; names the interval otherwise. - &#x60;create_run_interval&#x60;: line id, bucket timestamp, boolean column; starts and   ends runs. - &#x60;create_custom_interval_bulk&#x60;: named columns &#x60;line_id&#x60;, &#x60;start&#x60;, &#x60;end&#x60;,   &#x60;interval_name&#x60;, and optionally &#x60;metadata&#x60;; writes many intervals per   execution.  &#x60;schedule&#x60; is a Go duration such as &#x60;10s&#x60;, &#x60;1m&#x60; or &#x60;1h&#x60;. &#x60;variables&#x60; are static &#x60;$name&#x60; substitutions applied before execution. The OQL is not validated here; lines it reads are authorized when it runs.  The interval type must belong to your organization (the built-in &#x60;RUN&#x60; type is allowed, and only with &#x60;create_run_interval&#x60;). A macro must be your organization&#39;s own or a global one. Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scheduledQuery"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ScheduledQuery)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<ScheduledQuery>> SetScheduledQueryWithHttpInfoAsync(ScheduledQuery scheduledQuery, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'scheduledQuery' is set
            if (scheduledQuery == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'scheduledQuery' when calling TurbineApi->SetScheduledQuery");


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

            localVarRequestOptions.Data = scheduledQuery;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<ScheduledQuery>("/v2/scheduled_query/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetScheduledQuery", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
