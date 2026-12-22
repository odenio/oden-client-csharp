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
    public interface IMetricsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Delete raw metrics from a line
        /// </summary>
        /// <remarks>
        /// Deletes up to 200 raw metrics, given by &#x60;ids&#x60;, that are on &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;), in one transaction. Deleting also removes the metrics&#39; metric group and interval type mappings and their replay-line copies. Deleted metrics stop appearing in &#x60;search_metrics&#x60;; their history is kept. To stop reading a tag but keep it, use &#x60;set_metrics&#x60; with &#x60;disabled: true&#x60; instead.  Every id must be a raw metric currently on &#x60;line&#x60; (disabled metrics included), otherwise nothing is deleted and the response is 404 (unknown id, or a metric on another line) or 400 (a calculated, windowed or other non-raw metric). Requires an organization admin token and write access to &#x60;line&#x60;. Returns the metrics as they were before deletion. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricsRequest"></param>
        /// <returns>List&lt;Metric&gt;</returns>
        List<Metric> DeleteMetrics(DeleteMetricsRequest deleteMetricsRequest);

        /// <summary>
        /// Delete raw metrics from a line
        /// </summary>
        /// <remarks>
        /// Deletes up to 200 raw metrics, given by &#x60;ids&#x60;, that are on &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;), in one transaction. Deleting also removes the metrics&#39; metric group and interval type mappings and their replay-line copies. Deleted metrics stop appearing in &#x60;search_metrics&#x60;; their history is kept. To stop reading a tag but keep it, use &#x60;set_metrics&#x60; with &#x60;disabled: true&#x60; instead.  Every id must be a raw metric currently on &#x60;line&#x60; (disabled metrics included), otherwise nothing is deleted and the response is 404 (unknown id, or a metric on another line) or 400 (a calculated, windowed or other non-raw metric). Requires an organization admin token and write access to &#x60;line&#x60;. Returns the metrics as they were before deletion. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricsRequest"></param>
        /// <returns>ApiResponse of List&lt;Metric&gt;</returns>
        ApiResponse<List<Metric>> DeleteMetricsWithHttpInfo(DeleteMetricsRequest deleteMetricsRequest);
        /// <summary>
        /// Search metrics on a line
        /// </summary>
        /// <remarks>
        /// Returns the metrics (tags) on one &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;). Every kind of metric on the line is listed (raw tags, calculated, windowed, predictive, recommendation and OQL-generated), each with its &#x60;kind&#x60;; only &#x60;raw&#x60; metrics can be written with &#x60;set_metrics&#x60;. Disabled metrics are included with &#x60;disabled: true&#x60;; deleted metrics are not. Metrics on a machine with no device are not listed.  Optional filters, combined with AND: - &#x60;id&#x60;: one metric - &#x60;name&#x60;: exact tag name (the key the device sends) - &#x60;display_name&#x60;: exact display name - &#x60;machine&#x60;: a machine on the line, by &#x60;id&#x60; or &#x60;name&#x60; - &#x60;metric_group&#x60;: metrics mapped to this metric group (by &#x60;id&#x60; or &#x60;name&#x60;)  Requires read access to the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchMetricsRequest"></param>
        /// <returns>List&lt;Metric&gt;</returns>
        List<Metric> SearchMetrics(SearchMetricsRequest searchMetricsRequest);

        /// <summary>
        /// Search metrics on a line
        /// </summary>
        /// <remarks>
        /// Returns the metrics (tags) on one &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;). Every kind of metric on the line is listed (raw tags, calculated, windowed, predictive, recommendation and OQL-generated), each with its &#x60;kind&#x60;; only &#x60;raw&#x60; metrics can be written with &#x60;set_metrics&#x60;. Disabled metrics are included with &#x60;disabled: true&#x60;; deleted metrics are not. Metrics on a machine with no device are not listed.  Optional filters, combined with AND: - &#x60;id&#x60;: one metric - &#x60;name&#x60;: exact tag name (the key the device sends) - &#x60;display_name&#x60;: exact display name - &#x60;machine&#x60;: a machine on the line, by &#x60;id&#x60; or &#x60;name&#x60; - &#x60;metric_group&#x60;: metrics mapped to this metric group (by &#x60;id&#x60; or &#x60;name&#x60;)  Requires read access to the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchMetricsRequest"></param>
        /// <returns>ApiResponse of List&lt;Metric&gt;</returns>
        ApiResponse<List<Metric>> SearchMetricsWithHttpInfo(SearchMetricsRequest searchMetricsRequest);
        /// <summary>
        /// Search the unmapped tags devices are streaming
        /// </summary>
        /// <remarks>
        /// Lists, per device, the tags the device is currently streaming that are not mapped to any metric, so you can see which data is arriving but not yet usable. Read-only.  Scope the search with &#x60;factory&#x60; (by &#x60;id&#x60;, &#x60;name&#x60; or &#x60;secondary_name&#x60;; every device in that factory), &#x60;devices&#x60; (by &#x60;id&#x60;), or both (only the listed devices, each of which must be in &#x60;factory&#x60;). At least one is required; there is no organization-wide search. At most 100 devices can be searched per request, so a factory with more devices must be searched &#x60;devices&#x60; at a time (device ids are in each result and in the platform&#39;s device settings).  Tags are read from one telemetry message each device sent during the current clock hour (UTC); every message carries the device&#39;s full tag set. A device that has sent nothing this hour has &#x60;has_recent_message: false&#x60; and no &#x60;unmapped_tags&#x60;, which does not mean all of its tags are mapped. Tags that stopped streaming are not reported. A tag counts as mapped when an active metric on the device names it in its protocol config.  Any member of the organization with read access to the device&#39;s factory may call this. Every device and the factory must belong to your organization. This endpoint is rate limited separately from the rest of the API; on 429, wait and retry. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequest"></param>
        /// <returns>List&lt;DeviceTags&gt;</returns>
        List<DeviceTags> SearchUnmappedTags(SearchUnmappedTagsRequest searchUnmappedTagsRequest);

        /// <summary>
        /// Search the unmapped tags devices are streaming
        /// </summary>
        /// <remarks>
        /// Lists, per device, the tags the device is currently streaming that are not mapped to any metric, so you can see which data is arriving but not yet usable. Read-only.  Scope the search with &#x60;factory&#x60; (by &#x60;id&#x60;, &#x60;name&#x60; or &#x60;secondary_name&#x60;; every device in that factory), &#x60;devices&#x60; (by &#x60;id&#x60;), or both (only the listed devices, each of which must be in &#x60;factory&#x60;). At least one is required; there is no organization-wide search. At most 100 devices can be searched per request, so a factory with more devices must be searched &#x60;devices&#x60; at a time (device ids are in each result and in the platform&#39;s device settings).  Tags are read from one telemetry message each device sent during the current clock hour (UTC); every message carries the device&#39;s full tag set. A device that has sent nothing this hour has &#x60;has_recent_message: false&#x60; and no &#x60;unmapped_tags&#x60;, which does not mean all of its tags are mapped. Tags that stopped streaming are not reported. A tag counts as mapped when an active metric on the device names it in its protocol config.  Any member of the organization with read access to the device&#39;s factory may call this. Every device and the factory must belong to your organization. This endpoint is rate limited separately from the rest of the API; on 429, wait and retry. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequest"></param>
        /// <returns>ApiResponse of List&lt;DeviceTags&gt;</returns>
        ApiResponse<List<DeviceTags>> SearchUnmappedTagsWithHttpInfo(SearchUnmappedTagsRequest searchUnmappedTagsRequest);
        /// <summary>
        /// Create or update raw metrics on a line
        /// </summary>
        /// <remarks>
        /// Creates or updates up to 200 raw metrics (tags) that end up on &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;). Each entry in &#x60;metrics&#x60; is resolved like this:  - With &#x60;id&#x60;: updates that metric. Fields left out keep their current   value. &#x60;name&#x60; (the tag key) cannot be changed; if given it must match.   Without &#x60;machine&#x60; the metric stays on its machine, which must already be   on &#x60;line&#x60;. With &#x60;machine&#x60; the metric moves to that machine, which must be   on &#x60;line&#x60;; a metric can only move between lines of the same organization. - Without &#x60;id&#x60;: &#x60;machine&#x60; and &#x60;name&#x60; are required. If a raw metric with   that &#x60;name&#x60; already exists on that machine it is updated as above;   otherwise a new metric is created. Defaults on create: &#x60;display_name&#x60; &#x3D;   &#x60;name&#x60;, &#x60;visible&#x60; true, &#x60;use_deltasum&#x60; false, &#x60;disabled&#x60; false, no unit.  Field notes: - &#x60;machine&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;) must be a machine on &#x60;line&#x60; that has a device. - &#x60;unit&#x60; is a unit name such as &#x60;kilogram&#x60;, &#x60;meter&#x60;, &#x60;Celsius&#x60; or   &#x60;parts per minute&#x60; (as shown in &#x60;unit.name&#x60; by &#x60;search_metrics&#x60;); &#x60;\&quot;\&quot;&#x60;   clears it. The unit of a metric that is mapped to a metric group cannot be   changed here, because it must match the group&#39;s kind of quantity. - &#x60;protocol_config&#x60; is the device-specific tag configuration (for example   &#x60;{\&quot;tag\&quot;: \&quot;ns&#x3D;2;s&#x3D;Zone4\&quot;}&#x60;); when given it replaces the whole config. - &#x60;type&#x60; says what the tag stream carries: &#x60;metric&#x60; (a numeric   timeseries), &#x60;product&#x60; (the running product&#39;s name), &#x60;batch&#x60; (the   running batch id) or &#x60;interval&#x60; (interval boundaries). It is stored as   &#x60;protocol_config.type&#x60; and overrides a &#x60;type&#x60; given inside   &#x60;protocol_config&#x60;. A line can have only one enabled &#x60;product&#x60; metric and   one enabled &#x60;batch&#x60; metric. - &#x60;disabled: true&#x60; stops the metric from being read without deleting it.  Entries are written one at a time after all of them have been validated, so a failure part way leaves earlier entries written. Sending the same request again is safe: entries without &#x60;id&#x60; find the metric created the first time by machine and name. This endpoint does not push the new configuration to the edge device; that happens on the device&#39;s next configuration refresh.  Requires an organization admin token and write access to &#x60;line&#x60; and to the current line of every updated metric. The response has one entry per request entry, in request order. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricsRequest"></param>
        /// <returns>List&lt;Metric&gt;</returns>
        List<Metric> SetMetrics(SetMetricsRequest setMetricsRequest);

        /// <summary>
        /// Create or update raw metrics on a line
        /// </summary>
        /// <remarks>
        /// Creates or updates up to 200 raw metrics (tags) that end up on &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;). Each entry in &#x60;metrics&#x60; is resolved like this:  - With &#x60;id&#x60;: updates that metric. Fields left out keep their current   value. &#x60;name&#x60; (the tag key) cannot be changed; if given it must match.   Without &#x60;machine&#x60; the metric stays on its machine, which must already be   on &#x60;line&#x60;. With &#x60;machine&#x60; the metric moves to that machine, which must be   on &#x60;line&#x60;; a metric can only move between lines of the same organization. - Without &#x60;id&#x60;: &#x60;machine&#x60; and &#x60;name&#x60; are required. If a raw metric with   that &#x60;name&#x60; already exists on that machine it is updated as above;   otherwise a new metric is created. Defaults on create: &#x60;display_name&#x60; &#x3D;   &#x60;name&#x60;, &#x60;visible&#x60; true, &#x60;use_deltasum&#x60; false, &#x60;disabled&#x60; false, no unit.  Field notes: - &#x60;machine&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;) must be a machine on &#x60;line&#x60; that has a device. - &#x60;unit&#x60; is a unit name such as &#x60;kilogram&#x60;, &#x60;meter&#x60;, &#x60;Celsius&#x60; or   &#x60;parts per minute&#x60; (as shown in &#x60;unit.name&#x60; by &#x60;search_metrics&#x60;); &#x60;\&quot;\&quot;&#x60;   clears it. The unit of a metric that is mapped to a metric group cannot be   changed here, because it must match the group&#39;s kind of quantity. - &#x60;protocol_config&#x60; is the device-specific tag configuration (for example   &#x60;{\&quot;tag\&quot;: \&quot;ns&#x3D;2;s&#x3D;Zone4\&quot;}&#x60;); when given it replaces the whole config. - &#x60;type&#x60; says what the tag stream carries: &#x60;metric&#x60; (a numeric   timeseries), &#x60;product&#x60; (the running product&#39;s name), &#x60;batch&#x60; (the   running batch id) or &#x60;interval&#x60; (interval boundaries). It is stored as   &#x60;protocol_config.type&#x60; and overrides a &#x60;type&#x60; given inside   &#x60;protocol_config&#x60;. A line can have only one enabled &#x60;product&#x60; metric and   one enabled &#x60;batch&#x60; metric. - &#x60;disabled: true&#x60; stops the metric from being read without deleting it.  Entries are written one at a time after all of them have been validated, so a failure part way leaves earlier entries written. Sending the same request again is safe: entries without &#x60;id&#x60; find the metric created the first time by machine and name. This endpoint does not push the new configuration to the edge device; that happens on the device&#39;s next configuration refresh.  Requires an organization admin token and write access to &#x60;line&#x60; and to the current line of every updated metric. The response has one entry per request entry, in request order. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricsRequest"></param>
        /// <returns>ApiResponse of List&lt;Metric&gt;</returns>
        ApiResponse<List<Metric>> SetMetricsWithHttpInfo(SetMetricsRequest setMetricsRequest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IMetricsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Delete raw metrics from a line
        /// </summary>
        /// <remarks>
        /// Deletes up to 200 raw metrics, given by &#x60;ids&#x60;, that are on &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;), in one transaction. Deleting also removes the metrics&#39; metric group and interval type mappings and their replay-line copies. Deleted metrics stop appearing in &#x60;search_metrics&#x60;; their history is kept. To stop reading a tag but keep it, use &#x60;set_metrics&#x60; with &#x60;disabled: true&#x60; instead.  Every id must be a raw metric currently on &#x60;line&#x60; (disabled metrics included), otherwise nothing is deleted and the response is 404 (unknown id, or a metric on another line) or 400 (a calculated, windowed or other non-raw metric). Requires an organization admin token and write access to &#x60;line&#x60;. Returns the metrics as they were before deletion. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Metric&gt;</returns>
        System.Threading.Tasks.Task<List<Metric>> DeleteMetricsAsync(DeleteMetricsRequest deleteMetricsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete raw metrics from a line
        /// </summary>
        /// <remarks>
        /// Deletes up to 200 raw metrics, given by &#x60;ids&#x60;, that are on &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;), in one transaction. Deleting also removes the metrics&#39; metric group and interval type mappings and their replay-line copies. Deleted metrics stop appearing in &#x60;search_metrics&#x60;; their history is kept. To stop reading a tag but keep it, use &#x60;set_metrics&#x60; with &#x60;disabled: true&#x60; instead.  Every id must be a raw metric currently on &#x60;line&#x60; (disabled metrics included), otherwise nothing is deleted and the response is 404 (unknown id, or a metric on another line) or 400 (a calculated, windowed or other non-raw metric). Requires an organization admin token and write access to &#x60;line&#x60;. Returns the metrics as they were before deletion. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Metric&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Metric>>> DeleteMetricsWithHttpInfoAsync(DeleteMetricsRequest deleteMetricsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search metrics on a line
        /// </summary>
        /// <remarks>
        /// Returns the metrics (tags) on one &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;). Every kind of metric on the line is listed (raw tags, calculated, windowed, predictive, recommendation and OQL-generated), each with its &#x60;kind&#x60;; only &#x60;raw&#x60; metrics can be written with &#x60;set_metrics&#x60;. Disabled metrics are included with &#x60;disabled: true&#x60;; deleted metrics are not. Metrics on a machine with no device are not listed.  Optional filters, combined with AND: - &#x60;id&#x60;: one metric - &#x60;name&#x60;: exact tag name (the key the device sends) - &#x60;display_name&#x60;: exact display name - &#x60;machine&#x60;: a machine on the line, by &#x60;id&#x60; or &#x60;name&#x60; - &#x60;metric_group&#x60;: metrics mapped to this metric group (by &#x60;id&#x60; or &#x60;name&#x60;)  Requires read access to the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchMetricsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Metric&gt;</returns>
        System.Threading.Tasks.Task<List<Metric>> SearchMetricsAsync(SearchMetricsRequest searchMetricsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search metrics on a line
        /// </summary>
        /// <remarks>
        /// Returns the metrics (tags) on one &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;). Every kind of metric on the line is listed (raw tags, calculated, windowed, predictive, recommendation and OQL-generated), each with its &#x60;kind&#x60;; only &#x60;raw&#x60; metrics can be written with &#x60;set_metrics&#x60;. Disabled metrics are included with &#x60;disabled: true&#x60;; deleted metrics are not. Metrics on a machine with no device are not listed.  Optional filters, combined with AND: - &#x60;id&#x60;: one metric - &#x60;name&#x60;: exact tag name (the key the device sends) - &#x60;display_name&#x60;: exact display name - &#x60;machine&#x60;: a machine on the line, by &#x60;id&#x60; or &#x60;name&#x60; - &#x60;metric_group&#x60;: metrics mapped to this metric group (by &#x60;id&#x60; or &#x60;name&#x60;)  Requires read access to the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchMetricsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Metric&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Metric>>> SearchMetricsWithHttpInfoAsync(SearchMetricsRequest searchMetricsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search the unmapped tags devices are streaming
        /// </summary>
        /// <remarks>
        /// Lists, per device, the tags the device is currently streaming that are not mapped to any metric, so you can see which data is arriving but not yet usable. Read-only.  Scope the search with &#x60;factory&#x60; (by &#x60;id&#x60;, &#x60;name&#x60; or &#x60;secondary_name&#x60;; every device in that factory), &#x60;devices&#x60; (by &#x60;id&#x60;), or both (only the listed devices, each of which must be in &#x60;factory&#x60;). At least one is required; there is no organization-wide search. At most 100 devices can be searched per request, so a factory with more devices must be searched &#x60;devices&#x60; at a time (device ids are in each result and in the platform&#39;s device settings).  Tags are read from one telemetry message each device sent during the current clock hour (UTC); every message carries the device&#39;s full tag set. A device that has sent nothing this hour has &#x60;has_recent_message: false&#x60; and no &#x60;unmapped_tags&#x60;, which does not mean all of its tags are mapped. Tags that stopped streaming are not reported. A tag counts as mapped when an active metric on the device names it in its protocol config.  Any member of the organization with read access to the device&#39;s factory may call this. Every device and the factory must belong to your organization. This endpoint is rate limited separately from the rest of the API; on 429, wait and retry. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;DeviceTags&gt;</returns>
        System.Threading.Tasks.Task<List<DeviceTags>> SearchUnmappedTagsAsync(SearchUnmappedTagsRequest searchUnmappedTagsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search the unmapped tags devices are streaming
        /// </summary>
        /// <remarks>
        /// Lists, per device, the tags the device is currently streaming that are not mapped to any metric, so you can see which data is arriving but not yet usable. Read-only.  Scope the search with &#x60;factory&#x60; (by &#x60;id&#x60;, &#x60;name&#x60; or &#x60;secondary_name&#x60;; every device in that factory), &#x60;devices&#x60; (by &#x60;id&#x60;), or both (only the listed devices, each of which must be in &#x60;factory&#x60;). At least one is required; there is no organization-wide search. At most 100 devices can be searched per request, so a factory with more devices must be searched &#x60;devices&#x60; at a time (device ids are in each result and in the platform&#39;s device settings).  Tags are read from one telemetry message each device sent during the current clock hour (UTC); every message carries the device&#39;s full tag set. A device that has sent nothing this hour has &#x60;has_recent_message: false&#x60; and no &#x60;unmapped_tags&#x60;, which does not mean all of its tags are mapped. Tags that stopped streaming are not reported. A tag counts as mapped when an active metric on the device names it in its protocol config.  Any member of the organization with read access to the device&#39;s factory may call this. Every device and the factory must belong to your organization. This endpoint is rate limited separately from the rest of the API; on 429, wait and retry. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;DeviceTags&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<DeviceTags>>> SearchUnmappedTagsWithHttpInfoAsync(SearchUnmappedTagsRequest searchUnmappedTagsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update raw metrics on a line
        /// </summary>
        /// <remarks>
        /// Creates or updates up to 200 raw metrics (tags) that end up on &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;). Each entry in &#x60;metrics&#x60; is resolved like this:  - With &#x60;id&#x60;: updates that metric. Fields left out keep their current   value. &#x60;name&#x60; (the tag key) cannot be changed; if given it must match.   Without &#x60;machine&#x60; the metric stays on its machine, which must already be   on &#x60;line&#x60;. With &#x60;machine&#x60; the metric moves to that machine, which must be   on &#x60;line&#x60;; a metric can only move between lines of the same organization. - Without &#x60;id&#x60;: &#x60;machine&#x60; and &#x60;name&#x60; are required. If a raw metric with   that &#x60;name&#x60; already exists on that machine it is updated as above;   otherwise a new metric is created. Defaults on create: &#x60;display_name&#x60; &#x3D;   &#x60;name&#x60;, &#x60;visible&#x60; true, &#x60;use_deltasum&#x60; false, &#x60;disabled&#x60; false, no unit.  Field notes: - &#x60;machine&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;) must be a machine on &#x60;line&#x60; that has a device. - &#x60;unit&#x60; is a unit name such as &#x60;kilogram&#x60;, &#x60;meter&#x60;, &#x60;Celsius&#x60; or   &#x60;parts per minute&#x60; (as shown in &#x60;unit.name&#x60; by &#x60;search_metrics&#x60;); &#x60;\&quot;\&quot;&#x60;   clears it. The unit of a metric that is mapped to a metric group cannot be   changed here, because it must match the group&#39;s kind of quantity. - &#x60;protocol_config&#x60; is the device-specific tag configuration (for example   &#x60;{\&quot;tag\&quot;: \&quot;ns&#x3D;2;s&#x3D;Zone4\&quot;}&#x60;); when given it replaces the whole config. - &#x60;type&#x60; says what the tag stream carries: &#x60;metric&#x60; (a numeric   timeseries), &#x60;product&#x60; (the running product&#39;s name), &#x60;batch&#x60; (the   running batch id) or &#x60;interval&#x60; (interval boundaries). It is stored as   &#x60;protocol_config.type&#x60; and overrides a &#x60;type&#x60; given inside   &#x60;protocol_config&#x60;. A line can have only one enabled &#x60;product&#x60; metric and   one enabled &#x60;batch&#x60; metric. - &#x60;disabled: true&#x60; stops the metric from being read without deleting it.  Entries are written one at a time after all of them have been validated, so a failure part way leaves earlier entries written. Sending the same request again is safe: entries without &#x60;id&#x60; find the metric created the first time by machine and name. This endpoint does not push the new configuration to the edge device; that happens on the device&#39;s next configuration refresh.  Requires an organization admin token and write access to &#x60;line&#x60; and to the current line of every updated metric. The response has one entry per request entry, in request order. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Metric&gt;</returns>
        System.Threading.Tasks.Task<List<Metric>> SetMetricsAsync(SetMetricsRequest setMetricsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update raw metrics on a line
        /// </summary>
        /// <remarks>
        /// Creates or updates up to 200 raw metrics (tags) that end up on &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;). Each entry in &#x60;metrics&#x60; is resolved like this:  - With &#x60;id&#x60;: updates that metric. Fields left out keep their current   value. &#x60;name&#x60; (the tag key) cannot be changed; if given it must match.   Without &#x60;machine&#x60; the metric stays on its machine, which must already be   on &#x60;line&#x60;. With &#x60;machine&#x60; the metric moves to that machine, which must be   on &#x60;line&#x60;; a metric can only move between lines of the same organization. - Without &#x60;id&#x60;: &#x60;machine&#x60; and &#x60;name&#x60; are required. If a raw metric with   that &#x60;name&#x60; already exists on that machine it is updated as above;   otherwise a new metric is created. Defaults on create: &#x60;display_name&#x60; &#x3D;   &#x60;name&#x60;, &#x60;visible&#x60; true, &#x60;use_deltasum&#x60; false, &#x60;disabled&#x60; false, no unit.  Field notes: - &#x60;machine&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;) must be a machine on &#x60;line&#x60; that has a device. - &#x60;unit&#x60; is a unit name such as &#x60;kilogram&#x60;, &#x60;meter&#x60;, &#x60;Celsius&#x60; or   &#x60;parts per minute&#x60; (as shown in &#x60;unit.name&#x60; by &#x60;search_metrics&#x60;); &#x60;\&quot;\&quot;&#x60;   clears it. The unit of a metric that is mapped to a metric group cannot be   changed here, because it must match the group&#39;s kind of quantity. - &#x60;protocol_config&#x60; is the device-specific tag configuration (for example   &#x60;{\&quot;tag\&quot;: \&quot;ns&#x3D;2;s&#x3D;Zone4\&quot;}&#x60;); when given it replaces the whole config. - &#x60;type&#x60; says what the tag stream carries: &#x60;metric&#x60; (a numeric   timeseries), &#x60;product&#x60; (the running product&#39;s name), &#x60;batch&#x60; (the   running batch id) or &#x60;interval&#x60; (interval boundaries). It is stored as   &#x60;protocol_config.type&#x60; and overrides a &#x60;type&#x60; given inside   &#x60;protocol_config&#x60;. A line can have only one enabled &#x60;product&#x60; metric and   one enabled &#x60;batch&#x60; metric. - &#x60;disabled: true&#x60; stops the metric from being read without deleting it.  Entries are written one at a time after all of them have been validated, so a failure part way leaves earlier entries written. Sending the same request again is safe: entries without &#x60;id&#x60; find the metric created the first time by machine and name. This endpoint does not push the new configuration to the edge device; that happens on the device&#39;s next configuration refresh.  Requires an organization admin token and write access to &#x60;line&#x60; and to the current line of every updated metric. The response has one entry per request entry, in request order. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Metric&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Metric>>> SetMetricsWithHttpInfoAsync(SetMetricsRequest setMetricsRequest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IMetricsApi : IMetricsApiSync, IMetricsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class MetricsApi : IDisposable, IMetricsApi
    {
        private Oden.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="MetricsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public MetricsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MetricsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public MetricsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="MetricsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public MetricsApi(Oden.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="MetricsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public MetricsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MetricsApi"/> class.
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
        public MetricsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="MetricsApi"/> class using Configuration object.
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
        public MetricsApi(HttpClient client, Oden.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="MetricsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public MetricsApi(Oden.Client.ISynchronousClient client, Oden.Client.IAsynchronousClient asyncClient, Oden.Client.IReadableConfiguration configuration)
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
        /// Delete raw metrics from a line Deletes up to 200 raw metrics, given by &#x60;ids&#x60;, that are on &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;), in one transaction. Deleting also removes the metrics&#39; metric group and interval type mappings and their replay-line copies. Deleted metrics stop appearing in &#x60;search_metrics&#x60;; their history is kept. To stop reading a tag but keep it, use &#x60;set_metrics&#x60; with &#x60;disabled: true&#x60; instead.  Every id must be a raw metric currently on &#x60;line&#x60; (disabled metrics included), otherwise nothing is deleted and the response is 404 (unknown id, or a metric on another line) or 400 (a calculated, windowed or other non-raw metric). Requires an organization admin token and write access to &#x60;line&#x60;. Returns the metrics as they were before deletion. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricsRequest"></param>
        /// <returns>List&lt;Metric&gt;</returns>
        public List<Metric> DeleteMetrics(DeleteMetricsRequest deleteMetricsRequest)
        {
            Oden.Client.ApiResponse<List<Metric>> localVarResponse = DeleteMetricsWithHttpInfo(deleteMetricsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete raw metrics from a line Deletes up to 200 raw metrics, given by &#x60;ids&#x60;, that are on &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;), in one transaction. Deleting also removes the metrics&#39; metric group and interval type mappings and their replay-line copies. Deleted metrics stop appearing in &#x60;search_metrics&#x60;; their history is kept. To stop reading a tag but keep it, use &#x60;set_metrics&#x60; with &#x60;disabled: true&#x60; instead.  Every id must be a raw metric currently on &#x60;line&#x60; (disabled metrics included), otherwise nothing is deleted and the response is 404 (unknown id, or a metric on another line) or 400 (a calculated, windowed or other non-raw metric). Requires an organization admin token and write access to &#x60;line&#x60;. Returns the metrics as they were before deletion. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricsRequest"></param>
        /// <returns>ApiResponse of List&lt;Metric&gt;</returns>
        public Oden.Client.ApiResponse<List<Metric>> DeleteMetricsWithHttpInfo(DeleteMetricsRequest deleteMetricsRequest)
        {
            // verify the required parameter 'deleteMetricsRequest' is set
            if (deleteMetricsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'deleteMetricsRequest' when calling MetricsApi->DeleteMetrics");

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

            localVarRequestOptions.Data = deleteMetricsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<Metric>>("/v2/metrics/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteMetrics", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete raw metrics from a line Deletes up to 200 raw metrics, given by &#x60;ids&#x60;, that are on &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;), in one transaction. Deleting also removes the metrics&#39; metric group and interval type mappings and their replay-line copies. Deleted metrics stop appearing in &#x60;search_metrics&#x60;; their history is kept. To stop reading a tag but keep it, use &#x60;set_metrics&#x60; with &#x60;disabled: true&#x60; instead.  Every id must be a raw metric currently on &#x60;line&#x60; (disabled metrics included), otherwise nothing is deleted and the response is 404 (unknown id, or a metric on another line) or 400 (a calculated, windowed or other non-raw metric). Requires an organization admin token and write access to &#x60;line&#x60;. Returns the metrics as they were before deletion. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Metric&gt;</returns>
        public async System.Threading.Tasks.Task<List<Metric>> DeleteMetricsAsync(DeleteMetricsRequest deleteMetricsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<Metric>> localVarResponse = await DeleteMetricsWithHttpInfoAsync(deleteMetricsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete raw metrics from a line Deletes up to 200 raw metrics, given by &#x60;ids&#x60;, that are on &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;), in one transaction. Deleting also removes the metrics&#39; metric group and interval type mappings and their replay-line copies. Deleted metrics stop appearing in &#x60;search_metrics&#x60;; their history is kept. To stop reading a tag but keep it, use &#x60;set_metrics&#x60; with &#x60;disabled: true&#x60; instead.  Every id must be a raw metric currently on &#x60;line&#x60; (disabled metrics included), otherwise nothing is deleted and the response is 404 (unknown id, or a metric on another line) or 400 (a calculated, windowed or other non-raw metric). Requires an organization admin token and write access to &#x60;line&#x60;. Returns the metrics as they were before deletion. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Metric&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<Metric>>> DeleteMetricsWithHttpInfoAsync(DeleteMetricsRequest deleteMetricsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'deleteMetricsRequest' is set
            if (deleteMetricsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'deleteMetricsRequest' when calling MetricsApi->DeleteMetrics");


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

            localVarRequestOptions.Data = deleteMetricsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Metric>>("/v2/metrics/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteMetrics", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search metrics on a line Returns the metrics (tags) on one &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;). Every kind of metric on the line is listed (raw tags, calculated, windowed, predictive, recommendation and OQL-generated), each with its &#x60;kind&#x60;; only &#x60;raw&#x60; metrics can be written with &#x60;set_metrics&#x60;. Disabled metrics are included with &#x60;disabled: true&#x60;; deleted metrics are not. Metrics on a machine with no device are not listed.  Optional filters, combined with AND: - &#x60;id&#x60;: one metric - &#x60;name&#x60;: exact tag name (the key the device sends) - &#x60;display_name&#x60;: exact display name - &#x60;machine&#x60;: a machine on the line, by &#x60;id&#x60; or &#x60;name&#x60; - &#x60;metric_group&#x60;: metrics mapped to this metric group (by &#x60;id&#x60; or &#x60;name&#x60;)  Requires read access to the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchMetricsRequest"></param>
        /// <returns>List&lt;Metric&gt;</returns>
        public List<Metric> SearchMetrics(SearchMetricsRequest searchMetricsRequest)
        {
            Oden.Client.ApiResponse<List<Metric>> localVarResponse = SearchMetricsWithHttpInfo(searchMetricsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search metrics on a line Returns the metrics (tags) on one &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;). Every kind of metric on the line is listed (raw tags, calculated, windowed, predictive, recommendation and OQL-generated), each with its &#x60;kind&#x60;; only &#x60;raw&#x60; metrics can be written with &#x60;set_metrics&#x60;. Disabled metrics are included with &#x60;disabled: true&#x60;; deleted metrics are not. Metrics on a machine with no device are not listed.  Optional filters, combined with AND: - &#x60;id&#x60;: one metric - &#x60;name&#x60;: exact tag name (the key the device sends) - &#x60;display_name&#x60;: exact display name - &#x60;machine&#x60;: a machine on the line, by &#x60;id&#x60; or &#x60;name&#x60; - &#x60;metric_group&#x60;: metrics mapped to this metric group (by &#x60;id&#x60; or &#x60;name&#x60;)  Requires read access to the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchMetricsRequest"></param>
        /// <returns>ApiResponse of List&lt;Metric&gt;</returns>
        public Oden.Client.ApiResponse<List<Metric>> SearchMetricsWithHttpInfo(SearchMetricsRequest searchMetricsRequest)
        {
            // verify the required parameter 'searchMetricsRequest' is set
            if (searchMetricsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchMetricsRequest' when calling MetricsApi->SearchMetrics");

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

            localVarRequestOptions.Data = searchMetricsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<Metric>>("/v2/metrics/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchMetrics", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search metrics on a line Returns the metrics (tags) on one &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;). Every kind of metric on the line is listed (raw tags, calculated, windowed, predictive, recommendation and OQL-generated), each with its &#x60;kind&#x60;; only &#x60;raw&#x60; metrics can be written with &#x60;set_metrics&#x60;. Disabled metrics are included with &#x60;disabled: true&#x60;; deleted metrics are not. Metrics on a machine with no device are not listed.  Optional filters, combined with AND: - &#x60;id&#x60;: one metric - &#x60;name&#x60;: exact tag name (the key the device sends) - &#x60;display_name&#x60;: exact display name - &#x60;machine&#x60;: a machine on the line, by &#x60;id&#x60; or &#x60;name&#x60; - &#x60;metric_group&#x60;: metrics mapped to this metric group (by &#x60;id&#x60; or &#x60;name&#x60;)  Requires read access to the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchMetricsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Metric&gt;</returns>
        public async System.Threading.Tasks.Task<List<Metric>> SearchMetricsAsync(SearchMetricsRequest searchMetricsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<Metric>> localVarResponse = await SearchMetricsWithHttpInfoAsync(searchMetricsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search metrics on a line Returns the metrics (tags) on one &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;). Every kind of metric on the line is listed (raw tags, calculated, windowed, predictive, recommendation and OQL-generated), each with its &#x60;kind&#x60;; only &#x60;raw&#x60; metrics can be written with &#x60;set_metrics&#x60;. Disabled metrics are included with &#x60;disabled: true&#x60;; deleted metrics are not. Metrics on a machine with no device are not listed.  Optional filters, combined with AND: - &#x60;id&#x60;: one metric - &#x60;name&#x60;: exact tag name (the key the device sends) - &#x60;display_name&#x60;: exact display name - &#x60;machine&#x60;: a machine on the line, by &#x60;id&#x60; or &#x60;name&#x60; - &#x60;metric_group&#x60;: metrics mapped to this metric group (by &#x60;id&#x60; or &#x60;name&#x60;)  Requires read access to the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchMetricsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Metric&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<Metric>>> SearchMetricsWithHttpInfoAsync(SearchMetricsRequest searchMetricsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchMetricsRequest' is set
            if (searchMetricsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchMetricsRequest' when calling MetricsApi->SearchMetrics");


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

            localVarRequestOptions.Data = searchMetricsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Metric>>("/v2/metrics/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchMetrics", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search the unmapped tags devices are streaming Lists, per device, the tags the device is currently streaming that are not mapped to any metric, so you can see which data is arriving but not yet usable. Read-only.  Scope the search with &#x60;factory&#x60; (by &#x60;id&#x60;, &#x60;name&#x60; or &#x60;secondary_name&#x60;; every device in that factory), &#x60;devices&#x60; (by &#x60;id&#x60;), or both (only the listed devices, each of which must be in &#x60;factory&#x60;). At least one is required; there is no organization-wide search. At most 100 devices can be searched per request, so a factory with more devices must be searched &#x60;devices&#x60; at a time (device ids are in each result and in the platform&#39;s device settings).  Tags are read from one telemetry message each device sent during the current clock hour (UTC); every message carries the device&#39;s full tag set. A device that has sent nothing this hour has &#x60;has_recent_message: false&#x60; and no &#x60;unmapped_tags&#x60;, which does not mean all of its tags are mapped. Tags that stopped streaming are not reported. A tag counts as mapped when an active metric on the device names it in its protocol config.  Any member of the organization with read access to the device&#39;s factory may call this. Every device and the factory must belong to your organization. This endpoint is rate limited separately from the rest of the API; on 429, wait and retry. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequest"></param>
        /// <returns>List&lt;DeviceTags&gt;</returns>
        public List<DeviceTags> SearchUnmappedTags(SearchUnmappedTagsRequest searchUnmappedTagsRequest)
        {
            Oden.Client.ApiResponse<List<DeviceTags>> localVarResponse = SearchUnmappedTagsWithHttpInfo(searchUnmappedTagsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search the unmapped tags devices are streaming Lists, per device, the tags the device is currently streaming that are not mapped to any metric, so you can see which data is arriving but not yet usable. Read-only.  Scope the search with &#x60;factory&#x60; (by &#x60;id&#x60;, &#x60;name&#x60; or &#x60;secondary_name&#x60;; every device in that factory), &#x60;devices&#x60; (by &#x60;id&#x60;), or both (only the listed devices, each of which must be in &#x60;factory&#x60;). At least one is required; there is no organization-wide search. At most 100 devices can be searched per request, so a factory with more devices must be searched &#x60;devices&#x60; at a time (device ids are in each result and in the platform&#39;s device settings).  Tags are read from one telemetry message each device sent during the current clock hour (UTC); every message carries the device&#39;s full tag set. A device that has sent nothing this hour has &#x60;has_recent_message: false&#x60; and no &#x60;unmapped_tags&#x60;, which does not mean all of its tags are mapped. Tags that stopped streaming are not reported. A tag counts as mapped when an active metric on the device names it in its protocol config.  Any member of the organization with read access to the device&#39;s factory may call this. Every device and the factory must belong to your organization. This endpoint is rate limited separately from the rest of the API; on 429, wait and retry. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequest"></param>
        /// <returns>ApiResponse of List&lt;DeviceTags&gt;</returns>
        public Oden.Client.ApiResponse<List<DeviceTags>> SearchUnmappedTagsWithHttpInfo(SearchUnmappedTagsRequest searchUnmappedTagsRequest)
        {
            // verify the required parameter 'searchUnmappedTagsRequest' is set
            if (searchUnmappedTagsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequest' when calling MetricsApi->SearchUnmappedTags");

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

            localVarRequestOptions.Data = searchUnmappedTagsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<DeviceTags>>("/v2/unmapped_tag/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchUnmappedTags", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search the unmapped tags devices are streaming Lists, per device, the tags the device is currently streaming that are not mapped to any metric, so you can see which data is arriving but not yet usable. Read-only.  Scope the search with &#x60;factory&#x60; (by &#x60;id&#x60;, &#x60;name&#x60; or &#x60;secondary_name&#x60;; every device in that factory), &#x60;devices&#x60; (by &#x60;id&#x60;), or both (only the listed devices, each of which must be in &#x60;factory&#x60;). At least one is required; there is no organization-wide search. At most 100 devices can be searched per request, so a factory with more devices must be searched &#x60;devices&#x60; at a time (device ids are in each result and in the platform&#39;s device settings).  Tags are read from one telemetry message each device sent during the current clock hour (UTC); every message carries the device&#39;s full tag set. A device that has sent nothing this hour has &#x60;has_recent_message: false&#x60; and no &#x60;unmapped_tags&#x60;, which does not mean all of its tags are mapped. Tags that stopped streaming are not reported. A tag counts as mapped when an active metric on the device names it in its protocol config.  Any member of the organization with read access to the device&#39;s factory may call this. Every device and the factory must belong to your organization. This endpoint is rate limited separately from the rest of the API; on 429, wait and retry. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;DeviceTags&gt;</returns>
        public async System.Threading.Tasks.Task<List<DeviceTags>> SearchUnmappedTagsAsync(SearchUnmappedTagsRequest searchUnmappedTagsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<DeviceTags>> localVarResponse = await SearchUnmappedTagsWithHttpInfoAsync(searchUnmappedTagsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search the unmapped tags devices are streaming Lists, per device, the tags the device is currently streaming that are not mapped to any metric, so you can see which data is arriving but not yet usable. Read-only.  Scope the search with &#x60;factory&#x60; (by &#x60;id&#x60;, &#x60;name&#x60; or &#x60;secondary_name&#x60;; every device in that factory), &#x60;devices&#x60; (by &#x60;id&#x60;), or both (only the listed devices, each of which must be in &#x60;factory&#x60;). At least one is required; there is no organization-wide search. At most 100 devices can be searched per request, so a factory with more devices must be searched &#x60;devices&#x60; at a time (device ids are in each result and in the platform&#39;s device settings).  Tags are read from one telemetry message each device sent during the current clock hour (UTC); every message carries the device&#39;s full tag set. A device that has sent nothing this hour has &#x60;has_recent_message: false&#x60; and no &#x60;unmapped_tags&#x60;, which does not mean all of its tags are mapped. Tags that stopped streaming are not reported. A tag counts as mapped when an active metric on the device names it in its protocol config.  Any member of the organization with read access to the device&#39;s factory may call this. Every device and the factory must belong to your organization. This endpoint is rate limited separately from the rest of the API; on 429, wait and retry. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;DeviceTags&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<DeviceTags>>> SearchUnmappedTagsWithHttpInfoAsync(SearchUnmappedTagsRequest searchUnmappedTagsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchUnmappedTagsRequest' is set
            if (searchUnmappedTagsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequest' when calling MetricsApi->SearchUnmappedTags");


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

            localVarRequestOptions.Data = searchUnmappedTagsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<DeviceTags>>("/v2/unmapped_tag/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchUnmappedTags", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update raw metrics on a line Creates or updates up to 200 raw metrics (tags) that end up on &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;). Each entry in &#x60;metrics&#x60; is resolved like this:  - With &#x60;id&#x60;: updates that metric. Fields left out keep their current   value. &#x60;name&#x60; (the tag key) cannot be changed; if given it must match.   Without &#x60;machine&#x60; the metric stays on its machine, which must already be   on &#x60;line&#x60;. With &#x60;machine&#x60; the metric moves to that machine, which must be   on &#x60;line&#x60;; a metric can only move between lines of the same organization. - Without &#x60;id&#x60;: &#x60;machine&#x60; and &#x60;name&#x60; are required. If a raw metric with   that &#x60;name&#x60; already exists on that machine it is updated as above;   otherwise a new metric is created. Defaults on create: &#x60;display_name&#x60; &#x3D;   &#x60;name&#x60;, &#x60;visible&#x60; true, &#x60;use_deltasum&#x60; false, &#x60;disabled&#x60; false, no unit.  Field notes: - &#x60;machine&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;) must be a machine on &#x60;line&#x60; that has a device. - &#x60;unit&#x60; is a unit name such as &#x60;kilogram&#x60;, &#x60;meter&#x60;, &#x60;Celsius&#x60; or   &#x60;parts per minute&#x60; (as shown in &#x60;unit.name&#x60; by &#x60;search_metrics&#x60;); &#x60;\&quot;\&quot;&#x60;   clears it. The unit of a metric that is mapped to a metric group cannot be   changed here, because it must match the group&#39;s kind of quantity. - &#x60;protocol_config&#x60; is the device-specific tag configuration (for example   &#x60;{\&quot;tag\&quot;: \&quot;ns&#x3D;2;s&#x3D;Zone4\&quot;}&#x60;); when given it replaces the whole config. - &#x60;type&#x60; says what the tag stream carries: &#x60;metric&#x60; (a numeric   timeseries), &#x60;product&#x60; (the running product&#39;s name), &#x60;batch&#x60; (the   running batch id) or &#x60;interval&#x60; (interval boundaries). It is stored as   &#x60;protocol_config.type&#x60; and overrides a &#x60;type&#x60; given inside   &#x60;protocol_config&#x60;. A line can have only one enabled &#x60;product&#x60; metric and   one enabled &#x60;batch&#x60; metric. - &#x60;disabled: true&#x60; stops the metric from being read without deleting it.  Entries are written one at a time after all of them have been validated, so a failure part way leaves earlier entries written. Sending the same request again is safe: entries without &#x60;id&#x60; find the metric created the first time by machine and name. This endpoint does not push the new configuration to the edge device; that happens on the device&#39;s next configuration refresh.  Requires an organization admin token and write access to &#x60;line&#x60; and to the current line of every updated metric. The response has one entry per request entry, in request order. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricsRequest"></param>
        /// <returns>List&lt;Metric&gt;</returns>
        public List<Metric> SetMetrics(SetMetricsRequest setMetricsRequest)
        {
            Oden.Client.ApiResponse<List<Metric>> localVarResponse = SetMetricsWithHttpInfo(setMetricsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update raw metrics on a line Creates or updates up to 200 raw metrics (tags) that end up on &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;). Each entry in &#x60;metrics&#x60; is resolved like this:  - With &#x60;id&#x60;: updates that metric. Fields left out keep their current   value. &#x60;name&#x60; (the tag key) cannot be changed; if given it must match.   Without &#x60;machine&#x60; the metric stays on its machine, which must already be   on &#x60;line&#x60;. With &#x60;machine&#x60; the metric moves to that machine, which must be   on &#x60;line&#x60;; a metric can only move between lines of the same organization. - Without &#x60;id&#x60;: &#x60;machine&#x60; and &#x60;name&#x60; are required. If a raw metric with   that &#x60;name&#x60; already exists on that machine it is updated as above;   otherwise a new metric is created. Defaults on create: &#x60;display_name&#x60; &#x3D;   &#x60;name&#x60;, &#x60;visible&#x60; true, &#x60;use_deltasum&#x60; false, &#x60;disabled&#x60; false, no unit.  Field notes: - &#x60;machine&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;) must be a machine on &#x60;line&#x60; that has a device. - &#x60;unit&#x60; is a unit name such as &#x60;kilogram&#x60;, &#x60;meter&#x60;, &#x60;Celsius&#x60; or   &#x60;parts per minute&#x60; (as shown in &#x60;unit.name&#x60; by &#x60;search_metrics&#x60;); &#x60;\&quot;\&quot;&#x60;   clears it. The unit of a metric that is mapped to a metric group cannot be   changed here, because it must match the group&#39;s kind of quantity. - &#x60;protocol_config&#x60; is the device-specific tag configuration (for example   &#x60;{\&quot;tag\&quot;: \&quot;ns&#x3D;2;s&#x3D;Zone4\&quot;}&#x60;); when given it replaces the whole config. - &#x60;type&#x60; says what the tag stream carries: &#x60;metric&#x60; (a numeric   timeseries), &#x60;product&#x60; (the running product&#39;s name), &#x60;batch&#x60; (the   running batch id) or &#x60;interval&#x60; (interval boundaries). It is stored as   &#x60;protocol_config.type&#x60; and overrides a &#x60;type&#x60; given inside   &#x60;protocol_config&#x60;. A line can have only one enabled &#x60;product&#x60; metric and   one enabled &#x60;batch&#x60; metric. - &#x60;disabled: true&#x60; stops the metric from being read without deleting it.  Entries are written one at a time after all of them have been validated, so a failure part way leaves earlier entries written. Sending the same request again is safe: entries without &#x60;id&#x60; find the metric created the first time by machine and name. This endpoint does not push the new configuration to the edge device; that happens on the device&#39;s next configuration refresh.  Requires an organization admin token and write access to &#x60;line&#x60; and to the current line of every updated metric. The response has one entry per request entry, in request order. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricsRequest"></param>
        /// <returns>ApiResponse of List&lt;Metric&gt;</returns>
        public Oden.Client.ApiResponse<List<Metric>> SetMetricsWithHttpInfo(SetMetricsRequest setMetricsRequest)
        {
            // verify the required parameter 'setMetricsRequest' is set
            if (setMetricsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setMetricsRequest' when calling MetricsApi->SetMetrics");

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

            localVarRequestOptions.Data = setMetricsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<Metric>>("/v2/metrics/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetMetrics", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update raw metrics on a line Creates or updates up to 200 raw metrics (tags) that end up on &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;). Each entry in &#x60;metrics&#x60; is resolved like this:  - With &#x60;id&#x60;: updates that metric. Fields left out keep their current   value. &#x60;name&#x60; (the tag key) cannot be changed; if given it must match.   Without &#x60;machine&#x60; the metric stays on its machine, which must already be   on &#x60;line&#x60;. With &#x60;machine&#x60; the metric moves to that machine, which must be   on &#x60;line&#x60;; a metric can only move between lines of the same organization. - Without &#x60;id&#x60;: &#x60;machine&#x60; and &#x60;name&#x60; are required. If a raw metric with   that &#x60;name&#x60; already exists on that machine it is updated as above;   otherwise a new metric is created. Defaults on create: &#x60;display_name&#x60; &#x3D;   &#x60;name&#x60;, &#x60;visible&#x60; true, &#x60;use_deltasum&#x60; false, &#x60;disabled&#x60; false, no unit.  Field notes: - &#x60;machine&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;) must be a machine on &#x60;line&#x60; that has a device. - &#x60;unit&#x60; is a unit name such as &#x60;kilogram&#x60;, &#x60;meter&#x60;, &#x60;Celsius&#x60; or   &#x60;parts per minute&#x60; (as shown in &#x60;unit.name&#x60; by &#x60;search_metrics&#x60;); &#x60;\&quot;\&quot;&#x60;   clears it. The unit of a metric that is mapped to a metric group cannot be   changed here, because it must match the group&#39;s kind of quantity. - &#x60;protocol_config&#x60; is the device-specific tag configuration (for example   &#x60;{\&quot;tag\&quot;: \&quot;ns&#x3D;2;s&#x3D;Zone4\&quot;}&#x60;); when given it replaces the whole config. - &#x60;type&#x60; says what the tag stream carries: &#x60;metric&#x60; (a numeric   timeseries), &#x60;product&#x60; (the running product&#39;s name), &#x60;batch&#x60; (the   running batch id) or &#x60;interval&#x60; (interval boundaries). It is stored as   &#x60;protocol_config.type&#x60; and overrides a &#x60;type&#x60; given inside   &#x60;protocol_config&#x60;. A line can have only one enabled &#x60;product&#x60; metric and   one enabled &#x60;batch&#x60; metric. - &#x60;disabled: true&#x60; stops the metric from being read without deleting it.  Entries are written one at a time after all of them have been validated, so a failure part way leaves earlier entries written. Sending the same request again is safe: entries without &#x60;id&#x60; find the metric created the first time by machine and name. This endpoint does not push the new configuration to the edge device; that happens on the device&#39;s next configuration refresh.  Requires an organization admin token and write access to &#x60;line&#x60; and to the current line of every updated metric. The response has one entry per request entry, in request order. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Metric&gt;</returns>
        public async System.Threading.Tasks.Task<List<Metric>> SetMetricsAsync(SetMetricsRequest setMetricsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<Metric>> localVarResponse = await SetMetricsWithHttpInfoAsync(setMetricsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update raw metrics on a line Creates or updates up to 200 raw metrics (tags) that end up on &#x60;line&#x60; (required; by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;). Each entry in &#x60;metrics&#x60; is resolved like this:  - With &#x60;id&#x60;: updates that metric. Fields left out keep their current   value. &#x60;name&#x60; (the tag key) cannot be changed; if given it must match.   Without &#x60;machine&#x60; the metric stays on its machine, which must already be   on &#x60;line&#x60;. With &#x60;machine&#x60; the metric moves to that machine, which must be   on &#x60;line&#x60;; a metric can only move between lines of the same organization. - Without &#x60;id&#x60;: &#x60;machine&#x60; and &#x60;name&#x60; are required. If a raw metric with   that &#x60;name&#x60; already exists on that machine it is updated as above;   otherwise a new metric is created. Defaults on create: &#x60;display_name&#x60; &#x3D;   &#x60;name&#x60;, &#x60;visible&#x60; true, &#x60;use_deltasum&#x60; false, &#x60;disabled&#x60; false, no unit.  Field notes: - &#x60;machine&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;) must be a machine on &#x60;line&#x60; that has a device. - &#x60;unit&#x60; is a unit name such as &#x60;kilogram&#x60;, &#x60;meter&#x60;, &#x60;Celsius&#x60; or   &#x60;parts per minute&#x60; (as shown in &#x60;unit.name&#x60; by &#x60;search_metrics&#x60;); &#x60;\&quot;\&quot;&#x60;   clears it. The unit of a metric that is mapped to a metric group cannot be   changed here, because it must match the group&#39;s kind of quantity. - &#x60;protocol_config&#x60; is the device-specific tag configuration (for example   &#x60;{\&quot;tag\&quot;: \&quot;ns&#x3D;2;s&#x3D;Zone4\&quot;}&#x60;); when given it replaces the whole config. - &#x60;type&#x60; says what the tag stream carries: &#x60;metric&#x60; (a numeric   timeseries), &#x60;product&#x60; (the running product&#39;s name), &#x60;batch&#x60; (the   running batch id) or &#x60;interval&#x60; (interval boundaries). It is stored as   &#x60;protocol_config.type&#x60; and overrides a &#x60;type&#x60; given inside   &#x60;protocol_config&#x60;. A line can have only one enabled &#x60;product&#x60; metric and   one enabled &#x60;batch&#x60; metric. - &#x60;disabled: true&#x60; stops the metric from being read without deleting it.  Entries are written one at a time after all of them have been validated, so a failure part way leaves earlier entries written. Sending the same request again is safe: entries without &#x60;id&#x60; find the metric created the first time by machine and name. This endpoint does not push the new configuration to the edge device; that happens on the device&#39;s next configuration refresh.  Requires an organization admin token and write access to &#x60;line&#x60; and to the current line of every updated metric. The response has one entry per request entry, in request order. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Metric&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<Metric>>> SetMetricsWithHttpInfoAsync(SetMetricsRequest setMetricsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setMetricsRequest' is set
            if (setMetricsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setMetricsRequest' when calling MetricsApi->SetMetrics");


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

            localVarRequestOptions.Data = setMetricsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Metric>>("/v2/metrics/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetMetrics", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
