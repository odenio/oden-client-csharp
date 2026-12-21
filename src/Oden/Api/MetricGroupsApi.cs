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
    public interface IMetricGroupsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Delete a metric group
        /// </summary>
        /// <remarks>
        /// Deletes one of your organization&#39;s metric groups, identified by &#x60;id&#x60; or by &#x60;name&#x60;. Deleting also removes every metric&#39;s mapping into the group, the group&#39;s labels, and the targets defined on it. History is kept, but there is no undelete endpoint.  Returns the group as it was before deletion. A group that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricGroupRequest"></param>
        /// <returns>MetricGroup</returns>
        MetricGroup DeleteMetricGroup(DeleteMetricGroupRequest deleteMetricGroupRequest);

        /// <summary>
        /// Delete a metric group
        /// </summary>
        /// <remarks>
        /// Deletes one of your organization&#39;s metric groups, identified by &#x60;id&#x60; or by &#x60;name&#x60;. Deleting also removes every metric&#39;s mapping into the group, the group&#39;s labels, and the targets defined on it. History is kept, but there is no undelete endpoint.  Returns the group as it was before deletion. A group that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricGroupRequest"></param>
        /// <returns>ApiResponse of MetricGroup</returns>
        ApiResponse<MetricGroup> DeleteMetricGroupWithHttpInfo(DeleteMetricGroupRequest deleteMetricGroupRequest);
        /// <summary>
        /// Unmap metrics from metric groups
        /// </summary>
        /// <remarks>
        /// Removes each &#x60;metric_id&#x60; from its &#x60;metric_group&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;). The metric and the group themselves are not deleted. A metric that is not in the group is reported with &#x60;changed: false&#x60;, so calling this again is a no-op.  The same checks as &#x60;set_metric_group_mappings&#x60; apply (metric on a writable line of the group&#39;s organization), and the request is applied in one transaction. At most 500 mappings per request.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupMappingsRequest"></param>
        /// <returns>List&lt;MetricGroupMapping&gt;</returns>
        List<MetricGroupMapping> DeleteMetricGroupMappings(SetMetricGroupMappingsRequest setMetricGroupMappingsRequest);

        /// <summary>
        /// Unmap metrics from metric groups
        /// </summary>
        /// <remarks>
        /// Removes each &#x60;metric_id&#x60; from its &#x60;metric_group&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;). The metric and the group themselves are not deleted. A metric that is not in the group is reported with &#x60;changed: false&#x60;, so calling this again is a no-op.  The same checks as &#x60;set_metric_group_mappings&#x60; apply (metric on a writable line of the group&#39;s organization), and the request is applied in one transaction. At most 500 mappings per request.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupMappingsRequest"></param>
        /// <returns>ApiResponse of List&lt;MetricGroupMapping&gt;</returns>
        ApiResponse<List<MetricGroupMapping>> DeleteMetricGroupMappingsWithHttpInfo(SetMetricGroupMappingsRequest setMetricGroupMappingsRequest);
        /// <summary>
        /// Search metric groups
        /// </summary>
        /// <remarks>
        /// Search for a specific Metric Group:  - &#x60;name&#x60; - &#x60;match: unique&#x60; or omit  OR  - &#x60;id&#x60; - &#x60;match: unique&#x60; or omit  Search for all Metric Groups: - &#x60;match: all&#x60;  Each result includes the group&#39;s current &#x60;labels&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="metricGroup"></param>
        /// <returns>List&lt;MetricGroup&gt;</returns>
        List<MetricGroup> SearchMetricGroups(MetricGroup metricGroup);

        /// <summary>
        /// Search metric groups
        /// </summary>
        /// <remarks>
        /// Search for a specific Metric Group:  - &#x60;name&#x60; - &#x60;match: unique&#x60; or omit  OR  - &#x60;id&#x60; - &#x60;match: unique&#x60; or omit  Search for all Metric Groups: - &#x60;match: all&#x60;  Each result includes the group&#39;s current &#x60;labels&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="metricGroup"></param>
        /// <returns>ApiResponse of List&lt;MetricGroup&gt;</returns>
        ApiResponse<List<MetricGroup>> SearchMetricGroupsWithHttpInfo(MetricGroup metricGroup);
        /// <summary>
        /// Create or update a metric group
        /// </summary>
        /// <remarks>
        /// A metric group is your organization&#39;s name for one kind of measurement (for example \&quot;Line Speed\&quot; or \&quot;Melt Temperature\&quot;) that metrics on many lines are mapped into. Its &#x60;unit_kind_of_quantity&#x60; says what the measurement is (&#x60;VELOCITY&#x60;, &#x60;TEMPERATURE&#x60;, ...); a metric can only be mapped into a group whose kind matches the metric&#39;s unit.  **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;unit_kind_of_quantity&#x60; are required. The group is created in your organization. If your organization already has a group with exactly this &#x60;name&#x60;, it is not duplicated: with the same &#x60;unit_kind_of_quantity&#x60; it is returned (with &#x60;description&#x60; applied when you sent one), and with a different &#x60;unit_kind_of_quantity&#x60; the request is a 409. Calling create again is therefore safe.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. A group cannot be moved to another organization. Renaming onto the name of another of the organization&#39;s groups is a 409. Changing &#x60;unit_kind_of_quantity&#x60; clears the unit of every metric mapped into the group, because those units no longer match.  Labels are not changed here; use &#x60;set_metric_group_labels&#x60;. The response includes the group&#39;s current labels.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupRequest"></param>
        /// <returns>MetricGroup</returns>
        MetricGroup SetMetricGroup(SetMetricGroupRequest setMetricGroupRequest);

        /// <summary>
        /// Create or update a metric group
        /// </summary>
        /// <remarks>
        /// A metric group is your organization&#39;s name for one kind of measurement (for example \&quot;Line Speed\&quot; or \&quot;Melt Temperature\&quot;) that metrics on many lines are mapped into. Its &#x60;unit_kind_of_quantity&#x60; says what the measurement is (&#x60;VELOCITY&#x60;, &#x60;TEMPERATURE&#x60;, ...); a metric can only be mapped into a group whose kind matches the metric&#39;s unit.  **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;unit_kind_of_quantity&#x60; are required. The group is created in your organization. If your organization already has a group with exactly this &#x60;name&#x60;, it is not duplicated: with the same &#x60;unit_kind_of_quantity&#x60; it is returned (with &#x60;description&#x60; applied when you sent one), and with a different &#x60;unit_kind_of_quantity&#x60; the request is a 409. Calling create again is therefore safe.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. A group cannot be moved to another organization. Renaming onto the name of another of the organization&#39;s groups is a 409. Changing &#x60;unit_kind_of_quantity&#x60; clears the unit of every metric mapped into the group, because those units no longer match.  Labels are not changed here; use &#x60;set_metric_group_labels&#x60;. The response includes the group&#39;s current labels.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupRequest"></param>
        /// <returns>ApiResponse of MetricGroup</returns>
        ApiResponse<MetricGroup> SetMetricGroupWithHttpInfo(SetMetricGroupRequest setMetricGroupRequest);
        /// <summary>
        /// Replace a metric group&#39;s labels
        /// </summary>
        /// <remarks>
        /// Labels tell the platform what a metric group means for a line, for example which group is a line&#39;s &#x60;PERFORMANCE&#x60; (speed), &#x60;PRODUCTION&#x60; (output count) or &#x60;QUALITY&#x60; measure.  **This replaces the group&#39;s whole label set.** Labels you leave out are removed, and &#x60;labels: []&#x60; clears them all. To add one label, read the current labels with &#x60;search_metric_groups&#x60; and send them back together with the new one.  &#x60;priority&#x60; is required (an integer of 1 or more) for &#x60;COST&#x60;, &#x60;COST_TARGET&#x60;, &#x60;CYCLE_TIME&#x60;, &#x60;MATERIAL&#x60;, &#x60;PERFORMANCE&#x60;, &#x60;PRODUCTION&#x60; and &#x60;QUALITY&#x60;, and optional for the others. When a line has metrics in several groups with the same label, the group with the lowest priority number wins. Within an organization each (label, priority) pair can be held by only one group; taking a pair another group holds is a 409 that names that group.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupLabelsRequest"></param>
        /// <returns>MetricGroup</returns>
        MetricGroup SetMetricGroupLabels(SetMetricGroupLabelsRequest setMetricGroupLabelsRequest);

        /// <summary>
        /// Replace a metric group&#39;s labels
        /// </summary>
        /// <remarks>
        /// Labels tell the platform what a metric group means for a line, for example which group is a line&#39;s &#x60;PERFORMANCE&#x60; (speed), &#x60;PRODUCTION&#x60; (output count) or &#x60;QUALITY&#x60; measure.  **This replaces the group&#39;s whole label set.** Labels you leave out are removed, and &#x60;labels: []&#x60; clears them all. To add one label, read the current labels with &#x60;search_metric_groups&#x60; and send them back together with the new one.  &#x60;priority&#x60; is required (an integer of 1 or more) for &#x60;COST&#x60;, &#x60;COST_TARGET&#x60;, &#x60;CYCLE_TIME&#x60;, &#x60;MATERIAL&#x60;, &#x60;PERFORMANCE&#x60;, &#x60;PRODUCTION&#x60; and &#x60;QUALITY&#x60;, and optional for the others. When a line has metrics in several groups with the same label, the group with the lowest priority number wins. Within an organization each (label, priority) pair can be held by only one group; taking a pair another group holds is a 409 that names that group.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupLabelsRequest"></param>
        /// <returns>ApiResponse of MetricGroup</returns>
        ApiResponse<MetricGroup> SetMetricGroupLabelsWithHttpInfo(SetMetricGroupLabelsRequest setMetricGroupLabelsRequest);
        /// <summary>
        /// Map metrics into metric groups
        /// </summary>
        /// <remarks>
        /// Maps each &#x60;metric_id&#x60; into its &#x60;metric_group&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;). A metric may belong to several groups; existing mappings are kept and reported with &#x60;changed: false&#x60;, so calling this again is a no-op.  Every metric must be an active metric on a line of the group&#39;s organization that you can write to, and a metric that has a unit must have one whose kind matches the group&#39;s &#x60;unit_kind_of_quantity&#x60;. The whole request is checked before anything is written, then applied in one transaction: either every mapping is made or none is. At most 500 mappings per request.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupMappingsRequest"></param>
        /// <returns>List&lt;MetricGroupMapping&gt;</returns>
        List<MetricGroupMapping> SetMetricGroupMappings(SetMetricGroupMappingsRequest setMetricGroupMappingsRequest);

        /// <summary>
        /// Map metrics into metric groups
        /// </summary>
        /// <remarks>
        /// Maps each &#x60;metric_id&#x60; into its &#x60;metric_group&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;). A metric may belong to several groups; existing mappings are kept and reported with &#x60;changed: false&#x60;, so calling this again is a no-op.  Every metric must be an active metric on a line of the group&#39;s organization that you can write to, and a metric that has a unit must have one whose kind matches the group&#39;s &#x60;unit_kind_of_quantity&#x60;. The whole request is checked before anything is written, then applied in one transaction: either every mapping is made or none is. At most 500 mappings per request.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupMappingsRequest"></param>
        /// <returns>ApiResponse of List&lt;MetricGroupMapping&gt;</returns>
        ApiResponse<List<MetricGroupMapping>> SetMetricGroupMappingsWithHttpInfo(SetMetricGroupMappingsRequest setMetricGroupMappingsRequest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IMetricGroupsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Delete a metric group
        /// </summary>
        /// <remarks>
        /// Deletes one of your organization&#39;s metric groups, identified by &#x60;id&#x60; or by &#x60;name&#x60;. Deleting also removes every metric&#39;s mapping into the group, the group&#39;s labels, and the targets defined on it. History is kept, but there is no undelete endpoint.  Returns the group as it was before deletion. A group that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricGroupRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of MetricGroup</returns>
        System.Threading.Tasks.Task<MetricGroup> DeleteMetricGroupAsync(DeleteMetricGroupRequest deleteMetricGroupRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a metric group
        /// </summary>
        /// <remarks>
        /// Deletes one of your organization&#39;s metric groups, identified by &#x60;id&#x60; or by &#x60;name&#x60;. Deleting also removes every metric&#39;s mapping into the group, the group&#39;s labels, and the targets defined on it. History is kept, but there is no undelete endpoint.  Returns the group as it was before deletion. A group that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricGroupRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (MetricGroup)</returns>
        System.Threading.Tasks.Task<ApiResponse<MetricGroup>> DeleteMetricGroupWithHttpInfoAsync(DeleteMetricGroupRequest deleteMetricGroupRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Unmap metrics from metric groups
        /// </summary>
        /// <remarks>
        /// Removes each &#x60;metric_id&#x60; from its &#x60;metric_group&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;). The metric and the group themselves are not deleted. A metric that is not in the group is reported with &#x60;changed: false&#x60;, so calling this again is a no-op.  The same checks as &#x60;set_metric_group_mappings&#x60; apply (metric on a writable line of the group&#39;s organization), and the request is applied in one transaction. At most 500 mappings per request.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupMappingsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;MetricGroupMapping&gt;</returns>
        System.Threading.Tasks.Task<List<MetricGroupMapping>> DeleteMetricGroupMappingsAsync(SetMetricGroupMappingsRequest setMetricGroupMappingsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Unmap metrics from metric groups
        /// </summary>
        /// <remarks>
        /// Removes each &#x60;metric_id&#x60; from its &#x60;metric_group&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;). The metric and the group themselves are not deleted. A metric that is not in the group is reported with &#x60;changed: false&#x60;, so calling this again is a no-op.  The same checks as &#x60;set_metric_group_mappings&#x60; apply (metric on a writable line of the group&#39;s organization), and the request is applied in one transaction. At most 500 mappings per request.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupMappingsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;MetricGroupMapping&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<MetricGroupMapping>>> DeleteMetricGroupMappingsWithHttpInfoAsync(SetMetricGroupMappingsRequest setMetricGroupMappingsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search metric groups
        /// </summary>
        /// <remarks>
        /// Search for a specific Metric Group:  - &#x60;name&#x60; - &#x60;match: unique&#x60; or omit  OR  - &#x60;id&#x60; - &#x60;match: unique&#x60; or omit  Search for all Metric Groups: - &#x60;match: all&#x60;  Each result includes the group&#39;s current &#x60;labels&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="metricGroup"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;MetricGroup&gt;</returns>
        System.Threading.Tasks.Task<List<MetricGroup>> SearchMetricGroupsAsync(MetricGroup metricGroup, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search metric groups
        /// </summary>
        /// <remarks>
        /// Search for a specific Metric Group:  - &#x60;name&#x60; - &#x60;match: unique&#x60; or omit  OR  - &#x60;id&#x60; - &#x60;match: unique&#x60; or omit  Search for all Metric Groups: - &#x60;match: all&#x60;  Each result includes the group&#39;s current &#x60;labels&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="metricGroup"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;MetricGroup&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<MetricGroup>>> SearchMetricGroupsWithHttpInfoAsync(MetricGroup metricGroup, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update a metric group
        /// </summary>
        /// <remarks>
        /// A metric group is your organization&#39;s name for one kind of measurement (for example \&quot;Line Speed\&quot; or \&quot;Melt Temperature\&quot;) that metrics on many lines are mapped into. Its &#x60;unit_kind_of_quantity&#x60; says what the measurement is (&#x60;VELOCITY&#x60;, &#x60;TEMPERATURE&#x60;, ...); a metric can only be mapped into a group whose kind matches the metric&#39;s unit.  **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;unit_kind_of_quantity&#x60; are required. The group is created in your organization. If your organization already has a group with exactly this &#x60;name&#x60;, it is not duplicated: with the same &#x60;unit_kind_of_quantity&#x60; it is returned (with &#x60;description&#x60; applied when you sent one), and with a different &#x60;unit_kind_of_quantity&#x60; the request is a 409. Calling create again is therefore safe.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. A group cannot be moved to another organization. Renaming onto the name of another of the organization&#39;s groups is a 409. Changing &#x60;unit_kind_of_quantity&#x60; clears the unit of every metric mapped into the group, because those units no longer match.  Labels are not changed here; use &#x60;set_metric_group_labels&#x60;. The response includes the group&#39;s current labels.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of MetricGroup</returns>
        System.Threading.Tasks.Task<MetricGroup> SetMetricGroupAsync(SetMetricGroupRequest setMetricGroupRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update a metric group
        /// </summary>
        /// <remarks>
        /// A metric group is your organization&#39;s name for one kind of measurement (for example \&quot;Line Speed\&quot; or \&quot;Melt Temperature\&quot;) that metrics on many lines are mapped into. Its &#x60;unit_kind_of_quantity&#x60; says what the measurement is (&#x60;VELOCITY&#x60;, &#x60;TEMPERATURE&#x60;, ...); a metric can only be mapped into a group whose kind matches the metric&#39;s unit.  **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;unit_kind_of_quantity&#x60; are required. The group is created in your organization. If your organization already has a group with exactly this &#x60;name&#x60;, it is not duplicated: with the same &#x60;unit_kind_of_quantity&#x60; it is returned (with &#x60;description&#x60; applied when you sent one), and with a different &#x60;unit_kind_of_quantity&#x60; the request is a 409. Calling create again is therefore safe.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. A group cannot be moved to another organization. Renaming onto the name of another of the organization&#39;s groups is a 409. Changing &#x60;unit_kind_of_quantity&#x60; clears the unit of every metric mapped into the group, because those units no longer match.  Labels are not changed here; use &#x60;set_metric_group_labels&#x60;. The response includes the group&#39;s current labels.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (MetricGroup)</returns>
        System.Threading.Tasks.Task<ApiResponse<MetricGroup>> SetMetricGroupWithHttpInfoAsync(SetMetricGroupRequest setMetricGroupRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace a metric group&#39;s labels
        /// </summary>
        /// <remarks>
        /// Labels tell the platform what a metric group means for a line, for example which group is a line&#39;s &#x60;PERFORMANCE&#x60; (speed), &#x60;PRODUCTION&#x60; (output count) or &#x60;QUALITY&#x60; measure.  **This replaces the group&#39;s whole label set.** Labels you leave out are removed, and &#x60;labels: []&#x60; clears them all. To add one label, read the current labels with &#x60;search_metric_groups&#x60; and send them back together with the new one.  &#x60;priority&#x60; is required (an integer of 1 or more) for &#x60;COST&#x60;, &#x60;COST_TARGET&#x60;, &#x60;CYCLE_TIME&#x60;, &#x60;MATERIAL&#x60;, &#x60;PERFORMANCE&#x60;, &#x60;PRODUCTION&#x60; and &#x60;QUALITY&#x60;, and optional for the others. When a line has metrics in several groups with the same label, the group with the lowest priority number wins. Within an organization each (label, priority) pair can be held by only one group; taking a pair another group holds is a 409 that names that group.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupLabelsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of MetricGroup</returns>
        System.Threading.Tasks.Task<MetricGroup> SetMetricGroupLabelsAsync(SetMetricGroupLabelsRequest setMetricGroupLabelsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Replace a metric group&#39;s labels
        /// </summary>
        /// <remarks>
        /// Labels tell the platform what a metric group means for a line, for example which group is a line&#39;s &#x60;PERFORMANCE&#x60; (speed), &#x60;PRODUCTION&#x60; (output count) or &#x60;QUALITY&#x60; measure.  **This replaces the group&#39;s whole label set.** Labels you leave out are removed, and &#x60;labels: []&#x60; clears them all. To add one label, read the current labels with &#x60;search_metric_groups&#x60; and send them back together with the new one.  &#x60;priority&#x60; is required (an integer of 1 or more) for &#x60;COST&#x60;, &#x60;COST_TARGET&#x60;, &#x60;CYCLE_TIME&#x60;, &#x60;MATERIAL&#x60;, &#x60;PERFORMANCE&#x60;, &#x60;PRODUCTION&#x60; and &#x60;QUALITY&#x60;, and optional for the others. When a line has metrics in several groups with the same label, the group with the lowest priority number wins. Within an organization each (label, priority) pair can be held by only one group; taking a pair another group holds is a 409 that names that group.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupLabelsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (MetricGroup)</returns>
        System.Threading.Tasks.Task<ApiResponse<MetricGroup>> SetMetricGroupLabelsWithHttpInfoAsync(SetMetricGroupLabelsRequest setMetricGroupLabelsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Map metrics into metric groups
        /// </summary>
        /// <remarks>
        /// Maps each &#x60;metric_id&#x60; into its &#x60;metric_group&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;). A metric may belong to several groups; existing mappings are kept and reported with &#x60;changed: false&#x60;, so calling this again is a no-op.  Every metric must be an active metric on a line of the group&#39;s organization that you can write to, and a metric that has a unit must have one whose kind matches the group&#39;s &#x60;unit_kind_of_quantity&#x60;. The whole request is checked before anything is written, then applied in one transaction: either every mapping is made or none is. At most 500 mappings per request.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupMappingsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;MetricGroupMapping&gt;</returns>
        System.Threading.Tasks.Task<List<MetricGroupMapping>> SetMetricGroupMappingsAsync(SetMetricGroupMappingsRequest setMetricGroupMappingsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Map metrics into metric groups
        /// </summary>
        /// <remarks>
        /// Maps each &#x60;metric_id&#x60; into its &#x60;metric_group&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;). A metric may belong to several groups; existing mappings are kept and reported with &#x60;changed: false&#x60;, so calling this again is a no-op.  Every metric must be an active metric on a line of the group&#39;s organization that you can write to, and a metric that has a unit must have one whose kind matches the group&#39;s &#x60;unit_kind_of_quantity&#x60;. The whole request is checked before anything is written, then applied in one transaction: either every mapping is made or none is. At most 500 mappings per request.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupMappingsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;MetricGroupMapping&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<MetricGroupMapping>>> SetMetricGroupMappingsWithHttpInfoAsync(SetMetricGroupMappingsRequest setMetricGroupMappingsRequest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IMetricGroupsApi : IMetricGroupsApiSync, IMetricGroupsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class MetricGroupsApi : IDisposable, IMetricGroupsApi
    {
        private Oden.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="MetricGroupsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public MetricGroupsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MetricGroupsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public MetricGroupsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="MetricGroupsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public MetricGroupsApi(Oden.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="MetricGroupsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public MetricGroupsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MetricGroupsApi"/> class.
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
        public MetricGroupsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="MetricGroupsApi"/> class using Configuration object.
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
        public MetricGroupsApi(HttpClient client, Oden.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="MetricGroupsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public MetricGroupsApi(Oden.Client.ISynchronousClient client, Oden.Client.IAsynchronousClient asyncClient, Oden.Client.IReadableConfiguration configuration)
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
        /// Delete a metric group Deletes one of your organization&#39;s metric groups, identified by &#x60;id&#x60; or by &#x60;name&#x60;. Deleting also removes every metric&#39;s mapping into the group, the group&#39;s labels, and the targets defined on it. History is kept, but there is no undelete endpoint.  Returns the group as it was before deletion. A group that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricGroupRequest"></param>
        /// <returns>MetricGroup</returns>
        public MetricGroup DeleteMetricGroup(DeleteMetricGroupRequest deleteMetricGroupRequest)
        {
            Oden.Client.ApiResponse<MetricGroup> localVarResponse = DeleteMetricGroupWithHttpInfo(deleteMetricGroupRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a metric group Deletes one of your organization&#39;s metric groups, identified by &#x60;id&#x60; or by &#x60;name&#x60;. Deleting also removes every metric&#39;s mapping into the group, the group&#39;s labels, and the targets defined on it. History is kept, but there is no undelete endpoint.  Returns the group as it was before deletion. A group that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricGroupRequest"></param>
        /// <returns>ApiResponse of MetricGroup</returns>
        public Oden.Client.ApiResponse<MetricGroup> DeleteMetricGroupWithHttpInfo(DeleteMetricGroupRequest deleteMetricGroupRequest)
        {
            // verify the required parameter 'deleteMetricGroupRequest' is set
            if (deleteMetricGroupRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'deleteMetricGroupRequest' when calling MetricGroupsApi->DeleteMetricGroup");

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

            localVarRequestOptions.Data = deleteMetricGroupRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<MetricGroup>("/v2/metric_group/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteMetricGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a metric group Deletes one of your organization&#39;s metric groups, identified by &#x60;id&#x60; or by &#x60;name&#x60;. Deleting also removes every metric&#39;s mapping into the group, the group&#39;s labels, and the targets defined on it. History is kept, but there is no undelete endpoint.  Returns the group as it was before deletion. A group that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricGroupRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of MetricGroup</returns>
        public async System.Threading.Tasks.Task<MetricGroup> DeleteMetricGroupAsync(DeleteMetricGroupRequest deleteMetricGroupRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<MetricGroup> localVarResponse = await DeleteMetricGroupWithHttpInfoAsync(deleteMetricGroupRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a metric group Deletes one of your organization&#39;s metric groups, identified by &#x60;id&#x60; or by &#x60;name&#x60;. Deleting also removes every metric&#39;s mapping into the group, the group&#39;s labels, and the targets defined on it. History is kept, but there is no undelete endpoint.  Returns the group as it was before deletion. A group that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricGroupRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (MetricGroup)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<MetricGroup>> DeleteMetricGroupWithHttpInfoAsync(DeleteMetricGroupRequest deleteMetricGroupRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'deleteMetricGroupRequest' is set
            if (deleteMetricGroupRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'deleteMetricGroupRequest' when calling MetricGroupsApi->DeleteMetricGroup");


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

            localVarRequestOptions.Data = deleteMetricGroupRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<MetricGroup>("/v2/metric_group/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteMetricGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Unmap metrics from metric groups Removes each &#x60;metric_id&#x60; from its &#x60;metric_group&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;). The metric and the group themselves are not deleted. A metric that is not in the group is reported with &#x60;changed: false&#x60;, so calling this again is a no-op.  The same checks as &#x60;set_metric_group_mappings&#x60; apply (metric on a writable line of the group&#39;s organization), and the request is applied in one transaction. At most 500 mappings per request.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupMappingsRequest"></param>
        /// <returns>List&lt;MetricGroupMapping&gt;</returns>
        public List<MetricGroupMapping> DeleteMetricGroupMappings(SetMetricGroupMappingsRequest setMetricGroupMappingsRequest)
        {
            Oden.Client.ApiResponse<List<MetricGroupMapping>> localVarResponse = DeleteMetricGroupMappingsWithHttpInfo(setMetricGroupMappingsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Unmap metrics from metric groups Removes each &#x60;metric_id&#x60; from its &#x60;metric_group&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;). The metric and the group themselves are not deleted. A metric that is not in the group is reported with &#x60;changed: false&#x60;, so calling this again is a no-op.  The same checks as &#x60;set_metric_group_mappings&#x60; apply (metric on a writable line of the group&#39;s organization), and the request is applied in one transaction. At most 500 mappings per request.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupMappingsRequest"></param>
        /// <returns>ApiResponse of List&lt;MetricGroupMapping&gt;</returns>
        public Oden.Client.ApiResponse<List<MetricGroupMapping>> DeleteMetricGroupMappingsWithHttpInfo(SetMetricGroupMappingsRequest setMetricGroupMappingsRequest)
        {
            // verify the required parameter 'setMetricGroupMappingsRequest' is set
            if (setMetricGroupMappingsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setMetricGroupMappingsRequest' when calling MetricGroupsApi->DeleteMetricGroupMappings");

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

            localVarRequestOptions.Data = setMetricGroupMappingsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<MetricGroupMapping>>("/v2/metric_group_mappings/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteMetricGroupMappings", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Unmap metrics from metric groups Removes each &#x60;metric_id&#x60; from its &#x60;metric_group&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;). The metric and the group themselves are not deleted. A metric that is not in the group is reported with &#x60;changed: false&#x60;, so calling this again is a no-op.  The same checks as &#x60;set_metric_group_mappings&#x60; apply (metric on a writable line of the group&#39;s organization), and the request is applied in one transaction. At most 500 mappings per request.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupMappingsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;MetricGroupMapping&gt;</returns>
        public async System.Threading.Tasks.Task<List<MetricGroupMapping>> DeleteMetricGroupMappingsAsync(SetMetricGroupMappingsRequest setMetricGroupMappingsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<MetricGroupMapping>> localVarResponse = await DeleteMetricGroupMappingsWithHttpInfoAsync(setMetricGroupMappingsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Unmap metrics from metric groups Removes each &#x60;metric_id&#x60; from its &#x60;metric_group&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;). The metric and the group themselves are not deleted. A metric that is not in the group is reported with &#x60;changed: false&#x60;, so calling this again is a no-op.  The same checks as &#x60;set_metric_group_mappings&#x60; apply (metric on a writable line of the group&#39;s organization), and the request is applied in one transaction. At most 500 mappings per request.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupMappingsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;MetricGroupMapping&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<MetricGroupMapping>>> DeleteMetricGroupMappingsWithHttpInfoAsync(SetMetricGroupMappingsRequest setMetricGroupMappingsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setMetricGroupMappingsRequest' is set
            if (setMetricGroupMappingsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setMetricGroupMappingsRequest' when calling MetricGroupsApi->DeleteMetricGroupMappings");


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

            localVarRequestOptions.Data = setMetricGroupMappingsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<MetricGroupMapping>>("/v2/metric_group_mappings/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteMetricGroupMappings", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search metric groups Search for a specific Metric Group:  - &#x60;name&#x60; - &#x60;match: unique&#x60; or omit  OR  - &#x60;id&#x60; - &#x60;match: unique&#x60; or omit  Search for all Metric Groups: - &#x60;match: all&#x60;  Each result includes the group&#39;s current &#x60;labels&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="metricGroup"></param>
        /// <returns>List&lt;MetricGroup&gt;</returns>
        public List<MetricGroup> SearchMetricGroups(MetricGroup metricGroup)
        {
            Oden.Client.ApiResponse<List<MetricGroup>> localVarResponse = SearchMetricGroupsWithHttpInfo(metricGroup);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search metric groups Search for a specific Metric Group:  - &#x60;name&#x60; - &#x60;match: unique&#x60; or omit  OR  - &#x60;id&#x60; - &#x60;match: unique&#x60; or omit  Search for all Metric Groups: - &#x60;match: all&#x60;  Each result includes the group&#39;s current &#x60;labels&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="metricGroup"></param>
        /// <returns>ApiResponse of List&lt;MetricGroup&gt;</returns>
        public Oden.Client.ApiResponse<List<MetricGroup>> SearchMetricGroupsWithHttpInfo(MetricGroup metricGroup)
        {
            // verify the required parameter 'metricGroup' is set
            if (metricGroup == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'metricGroup' when calling MetricGroupsApi->SearchMetricGroups");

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

            localVarRequestOptions.Data = metricGroup;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<MetricGroup>>("/v2/metric_group/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchMetricGroups", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search metric groups Search for a specific Metric Group:  - &#x60;name&#x60; - &#x60;match: unique&#x60; or omit  OR  - &#x60;id&#x60; - &#x60;match: unique&#x60; or omit  Search for all Metric Groups: - &#x60;match: all&#x60;  Each result includes the group&#39;s current &#x60;labels&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="metricGroup"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;MetricGroup&gt;</returns>
        public async System.Threading.Tasks.Task<List<MetricGroup>> SearchMetricGroupsAsync(MetricGroup metricGroup, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<MetricGroup>> localVarResponse = await SearchMetricGroupsWithHttpInfoAsync(metricGroup, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search metric groups Search for a specific Metric Group:  - &#x60;name&#x60; - &#x60;match: unique&#x60; or omit  OR  - &#x60;id&#x60; - &#x60;match: unique&#x60; or omit  Search for all Metric Groups: - &#x60;match: all&#x60;  Each result includes the group&#39;s current &#x60;labels&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="metricGroup"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;MetricGroup&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<MetricGroup>>> SearchMetricGroupsWithHttpInfoAsync(MetricGroup metricGroup, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'metricGroup' is set
            if (metricGroup == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'metricGroup' when calling MetricGroupsApi->SearchMetricGroups");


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

            localVarRequestOptions.Data = metricGroup;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<MetricGroup>>("/v2/metric_group/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchMetricGroups", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a metric group A metric group is your organization&#39;s name for one kind of measurement (for example \&quot;Line Speed\&quot; or \&quot;Melt Temperature\&quot;) that metrics on many lines are mapped into. Its &#x60;unit_kind_of_quantity&#x60; says what the measurement is (&#x60;VELOCITY&#x60;, &#x60;TEMPERATURE&#x60;, ...); a metric can only be mapped into a group whose kind matches the metric&#39;s unit.  **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;unit_kind_of_quantity&#x60; are required. The group is created in your organization. If your organization already has a group with exactly this &#x60;name&#x60;, it is not duplicated: with the same &#x60;unit_kind_of_quantity&#x60; it is returned (with &#x60;description&#x60; applied when you sent one), and with a different &#x60;unit_kind_of_quantity&#x60; the request is a 409. Calling create again is therefore safe.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. A group cannot be moved to another organization. Renaming onto the name of another of the organization&#39;s groups is a 409. Changing &#x60;unit_kind_of_quantity&#x60; clears the unit of every metric mapped into the group, because those units no longer match.  Labels are not changed here; use &#x60;set_metric_group_labels&#x60;. The response includes the group&#39;s current labels.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupRequest"></param>
        /// <returns>MetricGroup</returns>
        public MetricGroup SetMetricGroup(SetMetricGroupRequest setMetricGroupRequest)
        {
            Oden.Client.ApiResponse<MetricGroup> localVarResponse = SetMetricGroupWithHttpInfo(setMetricGroupRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a metric group A metric group is your organization&#39;s name for one kind of measurement (for example \&quot;Line Speed\&quot; or \&quot;Melt Temperature\&quot;) that metrics on many lines are mapped into. Its &#x60;unit_kind_of_quantity&#x60; says what the measurement is (&#x60;VELOCITY&#x60;, &#x60;TEMPERATURE&#x60;, ...); a metric can only be mapped into a group whose kind matches the metric&#39;s unit.  **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;unit_kind_of_quantity&#x60; are required. The group is created in your organization. If your organization already has a group with exactly this &#x60;name&#x60;, it is not duplicated: with the same &#x60;unit_kind_of_quantity&#x60; it is returned (with &#x60;description&#x60; applied when you sent one), and with a different &#x60;unit_kind_of_quantity&#x60; the request is a 409. Calling create again is therefore safe.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. A group cannot be moved to another organization. Renaming onto the name of another of the organization&#39;s groups is a 409. Changing &#x60;unit_kind_of_quantity&#x60; clears the unit of every metric mapped into the group, because those units no longer match.  Labels are not changed here; use &#x60;set_metric_group_labels&#x60;. The response includes the group&#39;s current labels.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupRequest"></param>
        /// <returns>ApiResponse of MetricGroup</returns>
        public Oden.Client.ApiResponse<MetricGroup> SetMetricGroupWithHttpInfo(SetMetricGroupRequest setMetricGroupRequest)
        {
            // verify the required parameter 'setMetricGroupRequest' is set
            if (setMetricGroupRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setMetricGroupRequest' when calling MetricGroupsApi->SetMetricGroup");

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

            localVarRequestOptions.Data = setMetricGroupRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<MetricGroup>("/v2/metric_group/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetMetricGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a metric group A metric group is your organization&#39;s name for one kind of measurement (for example \&quot;Line Speed\&quot; or \&quot;Melt Temperature\&quot;) that metrics on many lines are mapped into. Its &#x60;unit_kind_of_quantity&#x60; says what the measurement is (&#x60;VELOCITY&#x60;, &#x60;TEMPERATURE&#x60;, ...); a metric can only be mapped into a group whose kind matches the metric&#39;s unit.  **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;unit_kind_of_quantity&#x60; are required. The group is created in your organization. If your organization already has a group with exactly this &#x60;name&#x60;, it is not duplicated: with the same &#x60;unit_kind_of_quantity&#x60; it is returned (with &#x60;description&#x60; applied when you sent one), and with a different &#x60;unit_kind_of_quantity&#x60; the request is a 409. Calling create again is therefore safe.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. A group cannot be moved to another organization. Renaming onto the name of another of the organization&#39;s groups is a 409. Changing &#x60;unit_kind_of_quantity&#x60; clears the unit of every metric mapped into the group, because those units no longer match.  Labels are not changed here; use &#x60;set_metric_group_labels&#x60;. The response includes the group&#39;s current labels.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of MetricGroup</returns>
        public async System.Threading.Tasks.Task<MetricGroup> SetMetricGroupAsync(SetMetricGroupRequest setMetricGroupRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<MetricGroup> localVarResponse = await SetMetricGroupWithHttpInfoAsync(setMetricGroupRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a metric group A metric group is your organization&#39;s name for one kind of measurement (for example \&quot;Line Speed\&quot; or \&quot;Melt Temperature\&quot;) that metrics on many lines are mapped into. Its &#x60;unit_kind_of_quantity&#x60; says what the measurement is (&#x60;VELOCITY&#x60;, &#x60;TEMPERATURE&#x60;, ...); a metric can only be mapped into a group whose kind matches the metric&#39;s unit.  **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;unit_kind_of_quantity&#x60; are required. The group is created in your organization. If your organization already has a group with exactly this &#x60;name&#x60;, it is not duplicated: with the same &#x60;unit_kind_of_quantity&#x60; it is returned (with &#x60;description&#x60; applied when you sent one), and with a different &#x60;unit_kind_of_quantity&#x60; the request is a 409. Calling create again is therefore safe.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. A group cannot be moved to another organization. Renaming onto the name of another of the organization&#39;s groups is a 409. Changing &#x60;unit_kind_of_quantity&#x60; clears the unit of every metric mapped into the group, because those units no longer match.  Labels are not changed here; use &#x60;set_metric_group_labels&#x60;. The response includes the group&#39;s current labels.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (MetricGroup)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<MetricGroup>> SetMetricGroupWithHttpInfoAsync(SetMetricGroupRequest setMetricGroupRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setMetricGroupRequest' is set
            if (setMetricGroupRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setMetricGroupRequest' when calling MetricGroupsApi->SetMetricGroup");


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

            localVarRequestOptions.Data = setMetricGroupRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<MetricGroup>("/v2/metric_group/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetMetricGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Replace a metric group&#39;s labels Labels tell the platform what a metric group means for a line, for example which group is a line&#39;s &#x60;PERFORMANCE&#x60; (speed), &#x60;PRODUCTION&#x60; (output count) or &#x60;QUALITY&#x60; measure.  **This replaces the group&#39;s whole label set.** Labels you leave out are removed, and &#x60;labels: []&#x60; clears them all. To add one label, read the current labels with &#x60;search_metric_groups&#x60; and send them back together with the new one.  &#x60;priority&#x60; is required (an integer of 1 or more) for &#x60;COST&#x60;, &#x60;COST_TARGET&#x60;, &#x60;CYCLE_TIME&#x60;, &#x60;MATERIAL&#x60;, &#x60;PERFORMANCE&#x60;, &#x60;PRODUCTION&#x60; and &#x60;QUALITY&#x60;, and optional for the others. When a line has metrics in several groups with the same label, the group with the lowest priority number wins. Within an organization each (label, priority) pair can be held by only one group; taking a pair another group holds is a 409 that names that group.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupLabelsRequest"></param>
        /// <returns>MetricGroup</returns>
        public MetricGroup SetMetricGroupLabels(SetMetricGroupLabelsRequest setMetricGroupLabelsRequest)
        {
            Oden.Client.ApiResponse<MetricGroup> localVarResponse = SetMetricGroupLabelsWithHttpInfo(setMetricGroupLabelsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Replace a metric group&#39;s labels Labels tell the platform what a metric group means for a line, for example which group is a line&#39;s &#x60;PERFORMANCE&#x60; (speed), &#x60;PRODUCTION&#x60; (output count) or &#x60;QUALITY&#x60; measure.  **This replaces the group&#39;s whole label set.** Labels you leave out are removed, and &#x60;labels: []&#x60; clears them all. To add one label, read the current labels with &#x60;search_metric_groups&#x60; and send them back together with the new one.  &#x60;priority&#x60; is required (an integer of 1 or more) for &#x60;COST&#x60;, &#x60;COST_TARGET&#x60;, &#x60;CYCLE_TIME&#x60;, &#x60;MATERIAL&#x60;, &#x60;PERFORMANCE&#x60;, &#x60;PRODUCTION&#x60; and &#x60;QUALITY&#x60;, and optional for the others. When a line has metrics in several groups with the same label, the group with the lowest priority number wins. Within an organization each (label, priority) pair can be held by only one group; taking a pair another group holds is a 409 that names that group.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupLabelsRequest"></param>
        /// <returns>ApiResponse of MetricGroup</returns>
        public Oden.Client.ApiResponse<MetricGroup> SetMetricGroupLabelsWithHttpInfo(SetMetricGroupLabelsRequest setMetricGroupLabelsRequest)
        {
            // verify the required parameter 'setMetricGroupLabelsRequest' is set
            if (setMetricGroupLabelsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setMetricGroupLabelsRequest' when calling MetricGroupsApi->SetMetricGroupLabels");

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

            localVarRequestOptions.Data = setMetricGroupLabelsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<MetricGroup>("/v2/metric_group_labels/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetMetricGroupLabels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Replace a metric group&#39;s labels Labels tell the platform what a metric group means for a line, for example which group is a line&#39;s &#x60;PERFORMANCE&#x60; (speed), &#x60;PRODUCTION&#x60; (output count) or &#x60;QUALITY&#x60; measure.  **This replaces the group&#39;s whole label set.** Labels you leave out are removed, and &#x60;labels: []&#x60; clears them all. To add one label, read the current labels with &#x60;search_metric_groups&#x60; and send them back together with the new one.  &#x60;priority&#x60; is required (an integer of 1 or more) for &#x60;COST&#x60;, &#x60;COST_TARGET&#x60;, &#x60;CYCLE_TIME&#x60;, &#x60;MATERIAL&#x60;, &#x60;PERFORMANCE&#x60;, &#x60;PRODUCTION&#x60; and &#x60;QUALITY&#x60;, and optional for the others. When a line has metrics in several groups with the same label, the group with the lowest priority number wins. Within an organization each (label, priority) pair can be held by only one group; taking a pair another group holds is a 409 that names that group.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupLabelsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of MetricGroup</returns>
        public async System.Threading.Tasks.Task<MetricGroup> SetMetricGroupLabelsAsync(SetMetricGroupLabelsRequest setMetricGroupLabelsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<MetricGroup> localVarResponse = await SetMetricGroupLabelsWithHttpInfoAsync(setMetricGroupLabelsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Replace a metric group&#39;s labels Labels tell the platform what a metric group means for a line, for example which group is a line&#39;s &#x60;PERFORMANCE&#x60; (speed), &#x60;PRODUCTION&#x60; (output count) or &#x60;QUALITY&#x60; measure.  **This replaces the group&#39;s whole label set.** Labels you leave out are removed, and &#x60;labels: []&#x60; clears them all. To add one label, read the current labels with &#x60;search_metric_groups&#x60; and send them back together with the new one.  &#x60;priority&#x60; is required (an integer of 1 or more) for &#x60;COST&#x60;, &#x60;COST_TARGET&#x60;, &#x60;CYCLE_TIME&#x60;, &#x60;MATERIAL&#x60;, &#x60;PERFORMANCE&#x60;, &#x60;PRODUCTION&#x60; and &#x60;QUALITY&#x60;, and optional for the others. When a line has metrics in several groups with the same label, the group with the lowest priority number wins. Within an organization each (label, priority) pair can be held by only one group; taking a pair another group holds is a 409 that names that group.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupLabelsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (MetricGroup)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<MetricGroup>> SetMetricGroupLabelsWithHttpInfoAsync(SetMetricGroupLabelsRequest setMetricGroupLabelsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setMetricGroupLabelsRequest' is set
            if (setMetricGroupLabelsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setMetricGroupLabelsRequest' when calling MetricGroupsApi->SetMetricGroupLabels");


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

            localVarRequestOptions.Data = setMetricGroupLabelsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<MetricGroup>("/v2/metric_group_labels/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetMetricGroupLabels", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Map metrics into metric groups Maps each &#x60;metric_id&#x60; into its &#x60;metric_group&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;). A metric may belong to several groups; existing mappings are kept and reported with &#x60;changed: false&#x60;, so calling this again is a no-op.  Every metric must be an active metric on a line of the group&#39;s organization that you can write to, and a metric that has a unit must have one whose kind matches the group&#39;s &#x60;unit_kind_of_quantity&#x60;. The whole request is checked before anything is written, then applied in one transaction: either every mapping is made or none is. At most 500 mappings per request.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupMappingsRequest"></param>
        /// <returns>List&lt;MetricGroupMapping&gt;</returns>
        public List<MetricGroupMapping> SetMetricGroupMappings(SetMetricGroupMappingsRequest setMetricGroupMappingsRequest)
        {
            Oden.Client.ApiResponse<List<MetricGroupMapping>> localVarResponse = SetMetricGroupMappingsWithHttpInfo(setMetricGroupMappingsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Map metrics into metric groups Maps each &#x60;metric_id&#x60; into its &#x60;metric_group&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;). A metric may belong to several groups; existing mappings are kept and reported with &#x60;changed: false&#x60;, so calling this again is a no-op.  Every metric must be an active metric on a line of the group&#39;s organization that you can write to, and a metric that has a unit must have one whose kind matches the group&#39;s &#x60;unit_kind_of_quantity&#x60;. The whole request is checked before anything is written, then applied in one transaction: either every mapping is made or none is. At most 500 mappings per request.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupMappingsRequest"></param>
        /// <returns>ApiResponse of List&lt;MetricGroupMapping&gt;</returns>
        public Oden.Client.ApiResponse<List<MetricGroupMapping>> SetMetricGroupMappingsWithHttpInfo(SetMetricGroupMappingsRequest setMetricGroupMappingsRequest)
        {
            // verify the required parameter 'setMetricGroupMappingsRequest' is set
            if (setMetricGroupMappingsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setMetricGroupMappingsRequest' when calling MetricGroupsApi->SetMetricGroupMappings");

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

            localVarRequestOptions.Data = setMetricGroupMappingsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<MetricGroupMapping>>("/v2/metric_group_mappings/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetMetricGroupMappings", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Map metrics into metric groups Maps each &#x60;metric_id&#x60; into its &#x60;metric_group&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;). A metric may belong to several groups; existing mappings are kept and reported with &#x60;changed: false&#x60;, so calling this again is a no-op.  Every metric must be an active metric on a line of the group&#39;s organization that you can write to, and a metric that has a unit must have one whose kind matches the group&#39;s &#x60;unit_kind_of_quantity&#x60;. The whole request is checked before anything is written, then applied in one transaction: either every mapping is made or none is. At most 500 mappings per request.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupMappingsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;MetricGroupMapping&gt;</returns>
        public async System.Threading.Tasks.Task<List<MetricGroupMapping>> SetMetricGroupMappingsAsync(SetMetricGroupMappingsRequest setMetricGroupMappingsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<MetricGroupMapping>> localVarResponse = await SetMetricGroupMappingsWithHttpInfoAsync(setMetricGroupMappingsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Map metrics into metric groups Maps each &#x60;metric_id&#x60; into its &#x60;metric_group&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;). A metric may belong to several groups; existing mappings are kept and reported with &#x60;changed: false&#x60;, so calling this again is a no-op.  Every metric must be an active metric on a line of the group&#39;s organization that you can write to, and a metric that has a unit must have one whose kind matches the group&#39;s &#x60;unit_kind_of_quantity&#x60;. The whole request is checked before anything is written, then applied in one transaction: either every mapping is made or none is. At most 500 mappings per request.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricGroupMappingsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;MetricGroupMapping&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<MetricGroupMapping>>> SetMetricGroupMappingsWithHttpInfoAsync(SetMetricGroupMappingsRequest setMetricGroupMappingsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setMetricGroupMappingsRequest' is set
            if (setMetricGroupMappingsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setMetricGroupMappingsRequest' when calling MetricGroupsApi->SetMetricGroupMappings");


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

            localVarRequestOptions.Data = setMetricGroupMappingsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<MetricGroupMapping>>("/v2/metric_group_mappings/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetMetricGroupMappings", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
