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
    public interface IIntervalsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Delete intervals in a time range
        /// </summary>
        /// <remarks>
        /// Delete a group of intervals by a single &#x60;type&#x60; and a single &#x60;line&#x60;, between &#x60;start_time&#x60; and &#x60;end_time&#x60;. Returns a list of intervals that were not deleted, and the number of intervals deleted.  Limitations: - Cannot exceed 15,000 intervals per request, or 30 days worth of data. - Currently does not support \&quot;batch\&quot; or \&quot;run\&quot; interval types. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkDelete"></param>
        /// <returns>BulkDeleteIntervals200Response</returns>
        BulkDeleteIntervals200Response BulkDeleteIntervals(IntervalBulkDelete intervalBulkDelete);

        /// <summary>
        /// Delete intervals in a time range
        /// </summary>
        /// <remarks>
        /// Delete a group of intervals by a single &#x60;type&#x60; and a single &#x60;line&#x60;, between &#x60;start_time&#x60; and &#x60;end_time&#x60;. Returns a list of intervals that were not deleted, and the number of intervals deleted.  Limitations: - Cannot exceed 15,000 intervals per request, or 30 days worth of data. - Currently does not support \&quot;batch\&quot; or \&quot;run\&quot; interval types. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkDelete"></param>
        /// <returns>ApiResponse of BulkDeleteIntervals200Response</returns>
        ApiResponse<BulkDeleteIntervals200Response> BulkDeleteIntervalsWithHttpInfo(IntervalBulkDelete intervalBulkDelete);
        /// <summary>
        /// Create a set of intervals
        /// </summary>
        /// <remarks>
        /// Create (does not update) a group of intervals of one &#x60;type&#x60; on one &#x60;line&#x60;, for example to backfill history. Line and type are given once at the top level, not in each interval. Requires an organization admin and write access to the line. Returns the ids of the created intervals.  Works for custom interval types and for the built-in &#x60;RUN&#x60;, &#x60;STATE&#x60; and &#x60;BATCH&#x60; types. Built-in intervals get the same metadata handling as &#x60;set_interval&#x60;: - &#x60;RUN&#x60;: &#x60;metadata.product&#x60; (id or name) is required. The product is mapped to the line if it is not   already (a product given by name that does not exist yet is created). An optional   &#x60;metadata.target&#x60; (&#x60;metric_group&#x60;, &#x60;lsl&#x60;, &#x60;target_value&#x60;, &#x60;usl&#x60;) is upserted as the product&#39;s   target on the line, applied in start time order. &#x60;name&#x60; is the run (work order) name. - &#x60;STATE&#x60;: &#x60;metadata.category&#x60; (id or name) is required; &#x60;metadata.reason&#x60; (id or name, on this line   and in that category) and &#x60;metadata.comment&#x60; are optional. - &#x60;BATCH&#x60;: &#x60;name&#x60; is the batch value. Product, mapping and target changes are only kept if the intervals are created.  Rules: - At most 2500 intervals per request. - Custom intervals never write over existing intervals. - Built-in intervals may land inside one existing interval of the same type, which is cut short   (and resumed after the batch) to make room. A batch that overlaps more than one existing interval,   or one that starts inside the batch, is rejected as a whole. - Custom intervals need both &#x60;start_time&#x60; and &#x60;end_time&#x60;. - Built-in intervals are contiguous: each needs &#x60;start_time&#x60;, and &#x60;end_time&#x60; may be omitted (it is   the next interval&#39;s &#x60;start_time&#x60;). An &#x60;end_time&#x60; that is given must equal the next interval&#39;s   &#x60;start_time&#x60;, with no gaps or overlaps. Omitting &#x60;end_time&#x60; on the last interval leaves it open-ended.   The last &#x60;STATE&#x60; must be open-ended unless an existing state continues after it. - Not idempotent: before re-sending a batch that may already have been written, search for it with   &#x60;search_intervals&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkCreate"></param>
        /// <returns>List&lt;string&gt;</returns>
        List<string> BulkSetIntervals(IntervalBulkCreate intervalBulkCreate);

        /// <summary>
        /// Create a set of intervals
        /// </summary>
        /// <remarks>
        /// Create (does not update) a group of intervals of one &#x60;type&#x60; on one &#x60;line&#x60;, for example to backfill history. Line and type are given once at the top level, not in each interval. Requires an organization admin and write access to the line. Returns the ids of the created intervals.  Works for custom interval types and for the built-in &#x60;RUN&#x60;, &#x60;STATE&#x60; and &#x60;BATCH&#x60; types. Built-in intervals get the same metadata handling as &#x60;set_interval&#x60;: - &#x60;RUN&#x60;: &#x60;metadata.product&#x60; (id or name) is required. The product is mapped to the line if it is not   already (a product given by name that does not exist yet is created). An optional   &#x60;metadata.target&#x60; (&#x60;metric_group&#x60;, &#x60;lsl&#x60;, &#x60;target_value&#x60;, &#x60;usl&#x60;) is upserted as the product&#39;s   target on the line, applied in start time order. &#x60;name&#x60; is the run (work order) name. - &#x60;STATE&#x60;: &#x60;metadata.category&#x60; (id or name) is required; &#x60;metadata.reason&#x60; (id or name, on this line   and in that category) and &#x60;metadata.comment&#x60; are optional. - &#x60;BATCH&#x60;: &#x60;name&#x60; is the batch value. Product, mapping and target changes are only kept if the intervals are created.  Rules: - At most 2500 intervals per request. - Custom intervals never write over existing intervals. - Built-in intervals may land inside one existing interval of the same type, which is cut short   (and resumed after the batch) to make room. A batch that overlaps more than one existing interval,   or one that starts inside the batch, is rejected as a whole. - Custom intervals need both &#x60;start_time&#x60; and &#x60;end_time&#x60;. - Built-in intervals are contiguous: each needs &#x60;start_time&#x60;, and &#x60;end_time&#x60; may be omitted (it is   the next interval&#39;s &#x60;start_time&#x60;). An &#x60;end_time&#x60; that is given must equal the next interval&#39;s   &#x60;start_time&#x60;, with no gaps or overlaps. Omitting &#x60;end_time&#x60; on the last interval leaves it open-ended.   The last &#x60;STATE&#x60; must be open-ended unless an existing state continues after it. - Not idempotent: before re-sending a batch that may already have been written, search for it with   &#x60;search_intervals&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkCreate"></param>
        /// <returns>ApiResponse of List&lt;string&gt;</returns>
        ApiResponse<List<string>> BulkSetIntervalsWithHttpInfo(IntervalBulkCreate intervalBulkCreate);
        /// <summary>
        /// Update a set of intervals
        /// </summary>
        /// <remarks>
        /// Update multiple existing intervals. This endpoint only updates intervals and will not create new ones.  Each interval in the &#x60;intervals&#x60; array must include an &#x60;id&#x60; that references an existing interval.  Updatable fields for each interval: - &#x60;name&#x60;: Update the interval name - &#x60;start_time&#x60;: Modify the start time - &#x60;end_time&#x60;: Modify the end time - &#x60;metadata&#x60;: Update metadata (product, target, category, reason, etc.)  The endpoint will attempt to update all intervals and return information about successes and failures: - Successfully updated intervals are returned in the response - Failed intervals are listed with their IDs and error reasons  Limitations: - Cannot exceed 2500 intervals per request - All intervals must be of the same &#x60;type&#x60; and on the same &#x60;line&#x60;  **Note:** Interval IDs must be obtained from either: - The response when creating intervals via &#x60;/v2/interval/set&#x60; or &#x60;/v2/intervals/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60; 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkUpdate"></param>
        /// <returns>BulkUpdateIntervals200Response</returns>
        BulkUpdateIntervals200Response BulkUpdateIntervals(IntervalBulkUpdate intervalBulkUpdate);

        /// <summary>
        /// Update a set of intervals
        /// </summary>
        /// <remarks>
        /// Update multiple existing intervals. This endpoint only updates intervals and will not create new ones.  Each interval in the &#x60;intervals&#x60; array must include an &#x60;id&#x60; that references an existing interval.  Updatable fields for each interval: - &#x60;name&#x60;: Update the interval name - &#x60;start_time&#x60;: Modify the start time - &#x60;end_time&#x60;: Modify the end time - &#x60;metadata&#x60;: Update metadata (product, target, category, reason, etc.)  The endpoint will attempt to update all intervals and return information about successes and failures: - Successfully updated intervals are returned in the response - Failed intervals are listed with their IDs and error reasons  Limitations: - Cannot exceed 2500 intervals per request - All intervals must be of the same &#x60;type&#x60; and on the same &#x60;line&#x60;  **Note:** Interval IDs must be obtained from either: - The response when creating intervals via &#x60;/v2/interval/set&#x60; or &#x60;/v2/intervals/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60; 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkUpdate"></param>
        /// <returns>ApiResponse of BulkUpdateIntervals200Response</returns>
        ApiResponse<BulkUpdateIntervals200Response> BulkUpdateIntervalsWithHttpInfo(IntervalBulkUpdate intervalBulkUpdate);
        /// <summary>
        /// Delete an interval
        /// </summary>
        /// <remarks>
        /// Delete an interval by &#x60;type&#x60;, &#x60;line&#x60;, and &#x60;id&#x60;  **Note:** The &#x60;id&#x60; must be obtained from either: - The response when creating an interval via &#x60;/v2/interval/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60;  The examples below use placeholder IDs - replace with actual IDs from your system. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <returns>List&lt;Interval&gt;</returns>
        List<Interval> DeleteInterval(Interval interval);

        /// <summary>
        /// Delete an interval
        /// </summary>
        /// <remarks>
        /// Delete an interval by &#x60;type&#x60;, &#x60;line&#x60;, and &#x60;id&#x60;  **Note:** The &#x60;id&#x60; must be obtained from either: - The response when creating an interval via &#x60;/v2/interval/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60;  The examples below use placeholder IDs - replace with actual IDs from your system. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <returns>ApiResponse of List&lt;Interval&gt;</returns>
        ApiResponse<List<Interval>> DeleteIntervalWithHttpInfo(Interval interval);
        /// <summary>
        /// Delete a custom interval type
        /// </summary>
        /// <remarks>
        /// Delete an existing custom Interval Type. &#x60;id&#x60; is required. Built-in types (RUN, BATCH, STATE) cannot be deleted. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalType"></param>
        /// <returns>IntervalType</returns>
        IntervalType DeleteIntervalType(IntervalType intervalType);

        /// <summary>
        /// Delete a custom interval type
        /// </summary>
        /// <remarks>
        /// Delete an existing custom Interval Type. &#x60;id&#x60; is required. Built-in types (RUN, BATCH, STATE) cannot be deleted. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalType"></param>
        /// <returns>ApiResponse of IntervalType</returns>
        ApiResponse<IntervalType> DeleteIntervalTypeWithHttpInfo(IntervalType intervalType);
        /// <summary>
        /// Unmap a metric from its custom interval type
        /// </summary>
        /// <remarks>
        /// Stop a metric from feeding its custom interval type. &#x60;metric_id&#x60; is required; returns 404 if the metric has no mapping.  If no other metric on the same line still feeds that type, the type&#39;s workflow on the line is removed too (it would no longer produce intervals); otherwise it is kept. The response&#39;s &#x60;workflow_type&#x60; is the workflow left on the line (&#x60;NONE&#x60; when removed). Requires an organization admin and write permission on the metric&#39;s line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricIntervalTypeMappingRequest"></param>
        /// <returns>MetricIntervalTypeMapping</returns>
        MetricIntervalTypeMapping DeleteMetricIntervalTypeMapping(DeleteMetricIntervalTypeMappingRequest deleteMetricIntervalTypeMappingRequest);

        /// <summary>
        /// Unmap a metric from its custom interval type
        /// </summary>
        /// <remarks>
        /// Stop a metric from feeding its custom interval type. &#x60;metric_id&#x60; is required; returns 404 if the metric has no mapping.  If no other metric on the same line still feeds that type, the type&#39;s workflow on the line is removed too (it would no longer produce intervals); otherwise it is kept. The response&#39;s &#x60;workflow_type&#x60; is the workflow left on the line (&#x60;NONE&#x60; when removed). Requires an organization admin and write permission on the metric&#39;s line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricIntervalTypeMappingRequest"></param>
        /// <returns>ApiResponse of MetricIntervalTypeMapping</returns>
        ApiResponse<MetricIntervalTypeMapping> DeleteMetricIntervalTypeMappingWithHttpInfo(DeleteMetricIntervalTypeMappingRequest deleteMetricIntervalTypeMappingRequest);
        /// <summary>
        /// Search per-line workflows of custom interval types
        /// </summary>
        /// <remarks>
        /// List the per-line workflow (&#x60;AUTO&#x60;, &#x60;MANUAL&#x60;, or &#x60;OFF&#x60;) configured for custom interval types.  Scope the search with either &#x60;lines&#x60; (one or more lines, by id or by name plus factory) or &#x60;factory&#x60; (every line in that factory). One of the two is required. Add &#x60;interval_type&#x60; (id or name, as returned by &#x60;search_interval_types&#x60;) to only return workflows of that type.  Only lines that have a workflow configured are returned; a line with no entry has no workflow for that type. Built-in interval types (RUN, BATCH, STATE) do not use these workflows and are rejected as a filter.  Requires read permission on every requested line (or on the factory). 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchIntervalTypeLineWorkflowsRequest"></param>
        /// <returns>List&lt;IntervalTypeLineWorkflow&gt;</returns>
        List<IntervalTypeLineWorkflow> SearchIntervalTypeLineWorkflows(SearchIntervalTypeLineWorkflowsRequest searchIntervalTypeLineWorkflowsRequest);

        /// <summary>
        /// Search per-line workflows of custom interval types
        /// </summary>
        /// <remarks>
        /// List the per-line workflow (&#x60;AUTO&#x60;, &#x60;MANUAL&#x60;, or &#x60;OFF&#x60;) configured for custom interval types.  Scope the search with either &#x60;lines&#x60; (one or more lines, by id or by name plus factory) or &#x60;factory&#x60; (every line in that factory). One of the two is required. Add &#x60;interval_type&#x60; (id or name, as returned by &#x60;search_interval_types&#x60;) to only return workflows of that type.  Only lines that have a workflow configured are returned; a line with no entry has no workflow for that type. Built-in interval types (RUN, BATCH, STATE) do not use these workflows and are rejected as a filter.  Requires read permission on every requested line (or on the factory). 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchIntervalTypeLineWorkflowsRequest"></param>
        /// <returns>ApiResponse of List&lt;IntervalTypeLineWorkflow&gt;</returns>
        ApiResponse<List<IntervalTypeLineWorkflow>> SearchIntervalTypeLineWorkflowsWithHttpInfo(SearchIntervalTypeLineWorkflowsRequest searchIntervalTypeLineWorkflowsRequest);
        /// <summary>
        /// Search interval types
        /// </summary>
        /// <remarks>
        /// Search for Interval Types by &#x60;name&#x60;, &#x60;id&#x60;, or just &#x60;match: all&#x60; to return all Interval Types associated with the your organization. Basic Interval Types - - &#x60;RUN&#x60;, &#x60;BATCH&#x60;, and &#x60;STATE&#x60; - - are dedicated interval types that come out-of-the-box with Oden. Custom Interval Types may be created by users. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalType"></param>
        /// <returns>List&lt;IntervalType&gt;</returns>
        List<IntervalType> SearchIntervalTypes(IntervalType intervalType);

        /// <summary>
        /// Search interval types
        /// </summary>
        /// <remarks>
        /// Search for Interval Types by &#x60;name&#x60;, &#x60;id&#x60;, or just &#x60;match: all&#x60; to return all Interval Types associated with the your organization. Basic Interval Types - - &#x60;RUN&#x60;, &#x60;BATCH&#x60;, and &#x60;STATE&#x60; - - are dedicated interval types that come out-of-the-box with Oden. Custom Interval Types may be created by users. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalType"></param>
        /// <returns>ApiResponse of List&lt;IntervalType&gt;</returns>
        ApiResponse<List<IntervalType>> SearchIntervalTypesWithHttpInfo(IntervalType intervalType);
        /// <summary>
        /// Search intervals on a line
        /// </summary>
        /// <remarks>
        /// Searches for intervals by &#x60;type&#x60;, &#x60;line&#x60; and other optional parameters:  - &#x60;id&#x60; (for a specific Interval) - &#x60;match: unique&#x60; or omit  OR  - &#x60;match : last&#x60; for the most recent Interval of the given type on the given line  OR  - &#x60;start_time&#x60; and &#x60;end_time&#x60; (for a range of Intervals over a period of time) - &#x60;match: all&#x60; for more than one result  OR  - match all intervals for all lines in a given factory  AND/OR  - &#x60;name&#x60; (only for Intervals with a matching name) 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <returns>List&lt;Interval&gt;</returns>
        List<Interval> SearchIntervals(Interval interval);

        /// <summary>
        /// Search intervals on a line
        /// </summary>
        /// <remarks>
        /// Searches for intervals by &#x60;type&#x60;, &#x60;line&#x60; and other optional parameters:  - &#x60;id&#x60; (for a specific Interval) - &#x60;match: unique&#x60; or omit  OR  - &#x60;match : last&#x60; for the most recent Interval of the given type on the given line  OR  - &#x60;start_time&#x60; and &#x60;end_time&#x60; (for a range of Intervals over a period of time) - &#x60;match: all&#x60; for more than one result  OR  - match all intervals for all lines in a given factory  AND/OR  - &#x60;name&#x60; (only for Intervals with a matching name) 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <returns>ApiResponse of List&lt;Interval&gt;</returns>
        ApiResponse<List<Interval>> SearchIntervalsWithHttpInfo(Interval interval);
        /// <summary>
        /// Search metric to custom interval type mappings
        /// </summary>
        /// <remarks>
        /// List the metrics that feed custom interval types. A mapped metric&#39;s values become intervals of the mapped type on the metric&#39;s line (when the type&#39;s workflow on that line is &#x60;AUTO&#x60;).  Scope the search with &#x60;metric_id&#x60;, &#x60;lines&#x60;, or &#x60;factory&#x60;; at least one is required. Add &#x60;interval_type&#x60; (id or name) to only return mappings to that type. Each result includes the type&#39;s current workflow on the metric&#39;s line (&#x60;NONE&#x60; if there is none, in which case the mapping produces no intervals).  Requires read permission on the lines (or factory) searched. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchMetricIntervalTypeMappingsRequest"></param>
        /// <returns>List&lt;MetricIntervalTypeMapping&gt;</returns>
        List<MetricIntervalTypeMapping> SearchMetricIntervalTypeMappings(SearchMetricIntervalTypeMappingsRequest searchMetricIntervalTypeMappingsRequest);

        /// <summary>
        /// Search metric to custom interval type mappings
        /// </summary>
        /// <remarks>
        /// List the metrics that feed custom interval types. A mapped metric&#39;s values become intervals of the mapped type on the metric&#39;s line (when the type&#39;s workflow on that line is &#x60;AUTO&#x60;).  Scope the search with &#x60;metric_id&#x60;, &#x60;lines&#x60;, or &#x60;factory&#x60;; at least one is required. Add &#x60;interval_type&#x60; (id or name) to only return mappings to that type. Each result includes the type&#39;s current workflow on the metric&#39;s line (&#x60;NONE&#x60; if there is none, in which case the mapping produces no intervals).  Requires read permission on the lines (or factory) searched. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchMetricIntervalTypeMappingsRequest"></param>
        /// <returns>ApiResponse of List&lt;MetricIntervalTypeMapping&gt;</returns>
        ApiResponse<List<MetricIntervalTypeMapping>> SearchMetricIntervalTypeMappingsWithHttpInfo(SearchMetricIntervalTypeMappingsRequest searchMetricIntervalTypeMappingsRequest);
        /// <summary>
        /// Create or update an interval
        /// </summary>
        /// <remarks>
        /// Create or update an Interval.  Must include &#x60;line&#x60; and &#x60;type&#x60;. &#x60;match&#x60; must be omitted, &#x60;unique&#x60; or &#x60;last&#x60;   - If &#x60;id&#x60; is not supplied, a new Interval will be created.   - If &#x60;id&#x60; is supplied, existing Interval will be updated. This interval&#39;s start time can be modified using &#x60;start_time&#x60; field.  To update a specific interval supply the &#x60;id&#x60; of that interval.  If the interval exists with all the same parameters nothing is done.  To update the most recent Interval of a given &#x60;type&#x60; on a &#x60;line&#x60; one may use &#x60;match: last&#x60; and omit &#x60;id&#x60;  For &#x60;RUN&#x60; type: if &#x60;product&#x60; and/or &#x60;product_mapping&#x60; does not exist a new one will be created. Further a &#x60;target&#x60; may be set by adding a &#x60;target&#x60; to the metadata field. The &#x60;line&#x60; and &#x60;product&#x60; for this target will be the same as the interval.  Please see examples for more specific information. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <returns>List&lt;Interval&gt;</returns>
        List<Interval> SetInterval(Interval interval);

        /// <summary>
        /// Create or update an interval
        /// </summary>
        /// <remarks>
        /// Create or update an Interval.  Must include &#x60;line&#x60; and &#x60;type&#x60;. &#x60;match&#x60; must be omitted, &#x60;unique&#x60; or &#x60;last&#x60;   - If &#x60;id&#x60; is not supplied, a new Interval will be created.   - If &#x60;id&#x60; is supplied, existing Interval will be updated. This interval&#39;s start time can be modified using &#x60;start_time&#x60; field.  To update a specific interval supply the &#x60;id&#x60; of that interval.  If the interval exists with all the same parameters nothing is done.  To update the most recent Interval of a given &#x60;type&#x60; on a &#x60;line&#x60; one may use &#x60;match: last&#x60; and omit &#x60;id&#x60;  For &#x60;RUN&#x60; type: if &#x60;product&#x60; and/or &#x60;product_mapping&#x60; does not exist a new one will be created. Further a &#x60;target&#x60; may be set by adding a &#x60;target&#x60; to the metadata field. The &#x60;line&#x60; and &#x60;product&#x60; for this target will be the same as the interval.  Please see examples for more specific information. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <returns>ApiResponse of List&lt;Interval&gt;</returns>
        ApiResponse<List<Interval>> SetIntervalWithHttpInfo(Interval interval);
        /// <summary>
        /// Create or update a custom interval type
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60; in the body): send &#x60;name&#x60; (required) and optional &#x60;metadata_schema&#x60; / &#x60;tags&#x60;.  **Update** (with &#x60;id&#x60;): send the interval type’s &#x60;id&#x60; and optional &#x60;metadata_schema&#x60; / &#x60;tags&#x60; only. Do not send &#x60;name&#x60; for updates; including &#x60;name&#x60; returns 400. Renames are not supported.  **Patch (update only)**: &#x60;metadata_schema&#x60; — if the key is missing, the existing value is kept; if present, it replaces. &#x60;tags&#x60; — if the key is missing, tags are unchanged; &#x60;null&#x60; leaves tags unchanged; &#x60;[]&#x60; clears tags; a non-empty array replaces.  **Built-in types (RUN, BATCH, STATE) cannot be created, set, or deleted.** 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalTypeSet"></param>
        /// <returns>IntervalType</returns>
        IntervalType SetIntervalType(IntervalTypeSet intervalTypeSet);

        /// <summary>
        /// Create or update a custom interval type
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60; in the body): send &#x60;name&#x60; (required) and optional &#x60;metadata_schema&#x60; / &#x60;tags&#x60;.  **Update** (with &#x60;id&#x60;): send the interval type’s &#x60;id&#x60; and optional &#x60;metadata_schema&#x60; / &#x60;tags&#x60; only. Do not send &#x60;name&#x60; for updates; including &#x60;name&#x60; returns 400. Renames are not supported.  **Patch (update only)**: &#x60;metadata_schema&#x60; — if the key is missing, the existing value is kept; if present, it replaces. &#x60;tags&#x60; — if the key is missing, tags are unchanged; &#x60;null&#x60; leaves tags unchanged; &#x60;[]&#x60; clears tags; a non-empty array replaces.  **Built-in types (RUN, BATCH, STATE) cannot be created, set, or deleted.** 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalTypeSet"></param>
        /// <returns>ApiResponse of IntervalType</returns>
        ApiResponse<IntervalType> SetIntervalTypeWithHttpInfo(IntervalTypeSet intervalTypeSet);
        /// <summary>
        /// Set per-line workflows of a custom interval type
        /// </summary>
        /// <remarks>
        /// Set the workflow of one custom interval type on one or more lines. &#x60;interval_type&#x60; (id or name) and &#x60;workflows&#x60; (at least one &#x60;{line, workflow_type}&#x60; entry) are required.  &#x60;workflow_type&#x60; is the desired state on that line: - &#x60;AUTO&#x60;: intervals of this type are generated automatically (from a mapped metric; see   &#x60;set_metric_interval_type_mapping&#x60;). - &#x60;MANUAL&#x60;: intervals are entered by operators. - &#x60;OFF&#x60;: the type is disabled on the line but its workflow row is kept. - &#x60;NONE&#x60;: remove the workflow from the line entirely.  Idempotent: a line already in the requested state is left untouched. Lines not listed are not changed. A line may appear only once. If the interval type has never been used on a line&#39;s factory, it is registered on that factory first (that requires the type to already be registered on another factory of the organization; types that exist only through &#x60;set_interval_type&#x60; cannot be configured per line yet and return 400). All changes are applied in one transaction.  Built-in interval types (RUN, BATCH, STATE) are rejected. Requires an organization admin and write permission on every listed line. Returns one entry per requested line, in request order, with the resulting workflow (&#x60;NONE&#x60; for removed). 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setIntervalTypeLineWorkflowsRequest"></param>
        /// <returns>List&lt;IntervalTypeLineWorkflow&gt;</returns>
        List<IntervalTypeLineWorkflow> SetIntervalTypeLineWorkflows(SetIntervalTypeLineWorkflowsRequest setIntervalTypeLineWorkflowsRequest);

        /// <summary>
        /// Set per-line workflows of a custom interval type
        /// </summary>
        /// <remarks>
        /// Set the workflow of one custom interval type on one or more lines. &#x60;interval_type&#x60; (id or name) and &#x60;workflows&#x60; (at least one &#x60;{line, workflow_type}&#x60; entry) are required.  &#x60;workflow_type&#x60; is the desired state on that line: - &#x60;AUTO&#x60;: intervals of this type are generated automatically (from a mapped metric; see   &#x60;set_metric_interval_type_mapping&#x60;). - &#x60;MANUAL&#x60;: intervals are entered by operators. - &#x60;OFF&#x60;: the type is disabled on the line but its workflow row is kept. - &#x60;NONE&#x60;: remove the workflow from the line entirely.  Idempotent: a line already in the requested state is left untouched. Lines not listed are not changed. A line may appear only once. If the interval type has never been used on a line&#39;s factory, it is registered on that factory first (that requires the type to already be registered on another factory of the organization; types that exist only through &#x60;set_interval_type&#x60; cannot be configured per line yet and return 400). All changes are applied in one transaction.  Built-in interval types (RUN, BATCH, STATE) are rejected. Requires an organization admin and write permission on every listed line. Returns one entry per requested line, in request order, with the resulting workflow (&#x60;NONE&#x60; for removed). 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setIntervalTypeLineWorkflowsRequest"></param>
        /// <returns>ApiResponse of List&lt;IntervalTypeLineWorkflow&gt;</returns>
        ApiResponse<List<IntervalTypeLineWorkflow>> SetIntervalTypeLineWorkflowsWithHttpInfo(SetIntervalTypeLineWorkflowsRequest setIntervalTypeLineWorkflowsRequest);
        /// <summary>
        /// Map a metric to a custom interval type
        /// </summary>
        /// <remarks>
        /// Make a metric feed a custom interval type on the metric&#39;s line. &#x60;metric_id&#x60; and &#x60;interval_type&#x60; (id or name) are required. A metric feeds at most one type: mapping it again to a different type replaces the previous mapping, and mapping it to the type it already feeds changes nothing.  Because a mapping only produces intervals when the type&#39;s workflow on the line is &#x60;AUTO&#x60;, this also sets that workflow to &#x60;AUTO&#x60; on the metric&#39;s line (creating it, or switching it from &#x60;MANUAL&#x60;/&#x60;OFF&#x60;). The workflow of a previously mapped type is left as it was. If the type has never been used on the line&#39;s factory it is registered there first (same rule as &#x60;set_interval_type_line_workflows&#x60;). All changes are applied in one transaction.  Built-in interval types (RUN, BATCH, STATE) are rejected. The metric and the interval type must belong to the caller&#39;s organization. Requires an organization admin and write permission on the metric&#39;s line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricIntervalTypeMappingRequest"></param>
        /// <returns>MetricIntervalTypeMapping</returns>
        MetricIntervalTypeMapping SetMetricIntervalTypeMapping(SetMetricIntervalTypeMappingRequest setMetricIntervalTypeMappingRequest);

        /// <summary>
        /// Map a metric to a custom interval type
        /// </summary>
        /// <remarks>
        /// Make a metric feed a custom interval type on the metric&#39;s line. &#x60;metric_id&#x60; and &#x60;interval_type&#x60; (id or name) are required. A metric feeds at most one type: mapping it again to a different type replaces the previous mapping, and mapping it to the type it already feeds changes nothing.  Because a mapping only produces intervals when the type&#39;s workflow on the line is &#x60;AUTO&#x60;, this also sets that workflow to &#x60;AUTO&#x60; on the metric&#39;s line (creating it, or switching it from &#x60;MANUAL&#x60;/&#x60;OFF&#x60;). The workflow of a previously mapped type is left as it was. If the type has never been used on the line&#39;s factory it is registered there first (same rule as &#x60;set_interval_type_line_workflows&#x60;). All changes are applied in one transaction.  Built-in interval types (RUN, BATCH, STATE) are rejected. The metric and the interval type must belong to the caller&#39;s organization. Requires an organization admin and write permission on the metric&#39;s line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricIntervalTypeMappingRequest"></param>
        /// <returns>ApiResponse of MetricIntervalTypeMapping</returns>
        ApiResponse<MetricIntervalTypeMapping> SetMetricIntervalTypeMappingWithHttpInfo(SetMetricIntervalTypeMappingRequest setMetricIntervalTypeMappingRequest);
        /// <summary>
        /// Update an interval
        /// </summary>
        /// <remarks>
        /// Update an existing Interval. This endpoint only updates intervals and will not create new ones.  Must include &#x60;line&#x60;, &#x60;type&#x60;, and &#x60;id&#x60;. The &#x60;id&#x60; must reference an existing interval.  This interval&#39;s properties can be modified using the following fields: - &#x60;name&#x60;: Update the interval name - &#x60;start_time&#x60;: Modify the start time - &#x60;end_time&#x60;: Modify the end time - &#x60;metadata&#x60;: Update metadata (product, target, category, reason, etc.)  If the interval does not exist, a 404 error will be returned.  **Note:** The &#x60;id&#x60; must be obtained from either: - The response when creating an interval via &#x60;/v2/interval/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60; 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <returns>List&lt;Interval&gt;</returns>
        List<Interval> UpdateInterval(Interval interval);

        /// <summary>
        /// Update an interval
        /// </summary>
        /// <remarks>
        /// Update an existing Interval. This endpoint only updates intervals and will not create new ones.  Must include &#x60;line&#x60;, &#x60;type&#x60;, and &#x60;id&#x60;. The &#x60;id&#x60; must reference an existing interval.  This interval&#39;s properties can be modified using the following fields: - &#x60;name&#x60;: Update the interval name - &#x60;start_time&#x60;: Modify the start time - &#x60;end_time&#x60;: Modify the end time - &#x60;metadata&#x60;: Update metadata (product, target, category, reason, etc.)  If the interval does not exist, a 404 error will be returned.  **Note:** The &#x60;id&#x60; must be obtained from either: - The response when creating an interval via &#x60;/v2/interval/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60; 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <returns>ApiResponse of List&lt;Interval&gt;</returns>
        ApiResponse<List<Interval>> UpdateIntervalWithHttpInfo(Interval interval);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IIntervalsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Delete intervals in a time range
        /// </summary>
        /// <remarks>
        /// Delete a group of intervals by a single &#x60;type&#x60; and a single &#x60;line&#x60;, between &#x60;start_time&#x60; and &#x60;end_time&#x60;. Returns a list of intervals that were not deleted, and the number of intervals deleted.  Limitations: - Cannot exceed 15,000 intervals per request, or 30 days worth of data. - Currently does not support \&quot;batch\&quot; or \&quot;run\&quot; interval types. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkDelete"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of BulkDeleteIntervals200Response</returns>
        System.Threading.Tasks.Task<BulkDeleteIntervals200Response> BulkDeleteIntervalsAsync(IntervalBulkDelete intervalBulkDelete, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete intervals in a time range
        /// </summary>
        /// <remarks>
        /// Delete a group of intervals by a single &#x60;type&#x60; and a single &#x60;line&#x60;, between &#x60;start_time&#x60; and &#x60;end_time&#x60;. Returns a list of intervals that were not deleted, and the number of intervals deleted.  Limitations: - Cannot exceed 15,000 intervals per request, or 30 days worth of data. - Currently does not support \&quot;batch\&quot; or \&quot;run\&quot; interval types. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkDelete"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (BulkDeleteIntervals200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<BulkDeleteIntervals200Response>> BulkDeleteIntervalsWithHttpInfoAsync(IntervalBulkDelete intervalBulkDelete, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a set of intervals
        /// </summary>
        /// <remarks>
        /// Create (does not update) a group of intervals of one &#x60;type&#x60; on one &#x60;line&#x60;, for example to backfill history. Line and type are given once at the top level, not in each interval. Requires an organization admin and write access to the line. Returns the ids of the created intervals.  Works for custom interval types and for the built-in &#x60;RUN&#x60;, &#x60;STATE&#x60; and &#x60;BATCH&#x60; types. Built-in intervals get the same metadata handling as &#x60;set_interval&#x60;: - &#x60;RUN&#x60;: &#x60;metadata.product&#x60; (id or name) is required. The product is mapped to the line if it is not   already (a product given by name that does not exist yet is created). An optional   &#x60;metadata.target&#x60; (&#x60;metric_group&#x60;, &#x60;lsl&#x60;, &#x60;target_value&#x60;, &#x60;usl&#x60;) is upserted as the product&#39;s   target on the line, applied in start time order. &#x60;name&#x60; is the run (work order) name. - &#x60;STATE&#x60;: &#x60;metadata.category&#x60; (id or name) is required; &#x60;metadata.reason&#x60; (id or name, on this line   and in that category) and &#x60;metadata.comment&#x60; are optional. - &#x60;BATCH&#x60;: &#x60;name&#x60; is the batch value. Product, mapping and target changes are only kept if the intervals are created.  Rules: - At most 2500 intervals per request. - Custom intervals never write over existing intervals. - Built-in intervals may land inside one existing interval of the same type, which is cut short   (and resumed after the batch) to make room. A batch that overlaps more than one existing interval,   or one that starts inside the batch, is rejected as a whole. - Custom intervals need both &#x60;start_time&#x60; and &#x60;end_time&#x60;. - Built-in intervals are contiguous: each needs &#x60;start_time&#x60;, and &#x60;end_time&#x60; may be omitted (it is   the next interval&#39;s &#x60;start_time&#x60;). An &#x60;end_time&#x60; that is given must equal the next interval&#39;s   &#x60;start_time&#x60;, with no gaps or overlaps. Omitting &#x60;end_time&#x60; on the last interval leaves it open-ended.   The last &#x60;STATE&#x60; must be open-ended unless an existing state continues after it. - Not idempotent: before re-sending a batch that may already have been written, search for it with   &#x60;search_intervals&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkCreate"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;string&gt;</returns>
        System.Threading.Tasks.Task<List<string>> BulkSetIntervalsAsync(IntervalBulkCreate intervalBulkCreate, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a set of intervals
        /// </summary>
        /// <remarks>
        /// Create (does not update) a group of intervals of one &#x60;type&#x60; on one &#x60;line&#x60;, for example to backfill history. Line and type are given once at the top level, not in each interval. Requires an organization admin and write access to the line. Returns the ids of the created intervals.  Works for custom interval types and for the built-in &#x60;RUN&#x60;, &#x60;STATE&#x60; and &#x60;BATCH&#x60; types. Built-in intervals get the same metadata handling as &#x60;set_interval&#x60;: - &#x60;RUN&#x60;: &#x60;metadata.product&#x60; (id or name) is required. The product is mapped to the line if it is not   already (a product given by name that does not exist yet is created). An optional   &#x60;metadata.target&#x60; (&#x60;metric_group&#x60;, &#x60;lsl&#x60;, &#x60;target_value&#x60;, &#x60;usl&#x60;) is upserted as the product&#39;s   target on the line, applied in start time order. &#x60;name&#x60; is the run (work order) name. - &#x60;STATE&#x60;: &#x60;metadata.category&#x60; (id or name) is required; &#x60;metadata.reason&#x60; (id or name, on this line   and in that category) and &#x60;metadata.comment&#x60; are optional. - &#x60;BATCH&#x60;: &#x60;name&#x60; is the batch value. Product, mapping and target changes are only kept if the intervals are created.  Rules: - At most 2500 intervals per request. - Custom intervals never write over existing intervals. - Built-in intervals may land inside one existing interval of the same type, which is cut short   (and resumed after the batch) to make room. A batch that overlaps more than one existing interval,   or one that starts inside the batch, is rejected as a whole. - Custom intervals need both &#x60;start_time&#x60; and &#x60;end_time&#x60;. - Built-in intervals are contiguous: each needs &#x60;start_time&#x60;, and &#x60;end_time&#x60; may be omitted (it is   the next interval&#39;s &#x60;start_time&#x60;). An &#x60;end_time&#x60; that is given must equal the next interval&#39;s   &#x60;start_time&#x60;, with no gaps or overlaps. Omitting &#x60;end_time&#x60; on the last interval leaves it open-ended.   The last &#x60;STATE&#x60; must be open-ended unless an existing state continues after it. - Not idempotent: before re-sending a batch that may already have been written, search for it with   &#x60;search_intervals&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkCreate"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;string&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<string>>> BulkSetIntervalsWithHttpInfoAsync(IntervalBulkCreate intervalBulkCreate, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a set of intervals
        /// </summary>
        /// <remarks>
        /// Update multiple existing intervals. This endpoint only updates intervals and will not create new ones.  Each interval in the &#x60;intervals&#x60; array must include an &#x60;id&#x60; that references an existing interval.  Updatable fields for each interval: - &#x60;name&#x60;: Update the interval name - &#x60;start_time&#x60;: Modify the start time - &#x60;end_time&#x60;: Modify the end time - &#x60;metadata&#x60;: Update metadata (product, target, category, reason, etc.)  The endpoint will attempt to update all intervals and return information about successes and failures: - Successfully updated intervals are returned in the response - Failed intervals are listed with their IDs and error reasons  Limitations: - Cannot exceed 2500 intervals per request - All intervals must be of the same &#x60;type&#x60; and on the same &#x60;line&#x60;  **Note:** Interval IDs must be obtained from either: - The response when creating intervals via &#x60;/v2/interval/set&#x60; or &#x60;/v2/intervals/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60; 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkUpdate"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of BulkUpdateIntervals200Response</returns>
        System.Threading.Tasks.Task<BulkUpdateIntervals200Response> BulkUpdateIntervalsAsync(IntervalBulkUpdate intervalBulkUpdate, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update a set of intervals
        /// </summary>
        /// <remarks>
        /// Update multiple existing intervals. This endpoint only updates intervals and will not create new ones.  Each interval in the &#x60;intervals&#x60; array must include an &#x60;id&#x60; that references an existing interval.  Updatable fields for each interval: - &#x60;name&#x60;: Update the interval name - &#x60;start_time&#x60;: Modify the start time - &#x60;end_time&#x60;: Modify the end time - &#x60;metadata&#x60;: Update metadata (product, target, category, reason, etc.)  The endpoint will attempt to update all intervals and return information about successes and failures: - Successfully updated intervals are returned in the response - Failed intervals are listed with their IDs and error reasons  Limitations: - Cannot exceed 2500 intervals per request - All intervals must be of the same &#x60;type&#x60; and on the same &#x60;line&#x60;  **Note:** Interval IDs must be obtained from either: - The response when creating intervals via &#x60;/v2/interval/set&#x60; or &#x60;/v2/intervals/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60; 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkUpdate"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (BulkUpdateIntervals200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<BulkUpdateIntervals200Response>> BulkUpdateIntervalsWithHttpInfoAsync(IntervalBulkUpdate intervalBulkUpdate, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete an interval
        /// </summary>
        /// <remarks>
        /// Delete an interval by &#x60;type&#x60;, &#x60;line&#x60;, and &#x60;id&#x60;  **Note:** The &#x60;id&#x60; must be obtained from either: - The response when creating an interval via &#x60;/v2/interval/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60;  The examples below use placeholder IDs - replace with actual IDs from your system. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Interval&gt;</returns>
        System.Threading.Tasks.Task<List<Interval>> DeleteIntervalAsync(Interval interval, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete an interval
        /// </summary>
        /// <remarks>
        /// Delete an interval by &#x60;type&#x60;, &#x60;line&#x60;, and &#x60;id&#x60;  **Note:** The &#x60;id&#x60; must be obtained from either: - The response when creating an interval via &#x60;/v2/interval/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60;  The examples below use placeholder IDs - replace with actual IDs from your system. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Interval&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Interval>>> DeleteIntervalWithHttpInfoAsync(Interval interval, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a custom interval type
        /// </summary>
        /// <remarks>
        /// Delete an existing custom Interval Type. &#x60;id&#x60; is required. Built-in types (RUN, BATCH, STATE) cannot be deleted. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalType"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of IntervalType</returns>
        System.Threading.Tasks.Task<IntervalType> DeleteIntervalTypeAsync(IntervalType intervalType, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a custom interval type
        /// </summary>
        /// <remarks>
        /// Delete an existing custom Interval Type. &#x60;id&#x60; is required. Built-in types (RUN, BATCH, STATE) cannot be deleted. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalType"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (IntervalType)</returns>
        System.Threading.Tasks.Task<ApiResponse<IntervalType>> DeleteIntervalTypeWithHttpInfoAsync(IntervalType intervalType, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Unmap a metric from its custom interval type
        /// </summary>
        /// <remarks>
        /// Stop a metric from feeding its custom interval type. &#x60;metric_id&#x60; is required; returns 404 if the metric has no mapping.  If no other metric on the same line still feeds that type, the type&#39;s workflow on the line is removed too (it would no longer produce intervals); otherwise it is kept. The response&#39;s &#x60;workflow_type&#x60; is the workflow left on the line (&#x60;NONE&#x60; when removed). Requires an organization admin and write permission on the metric&#39;s line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricIntervalTypeMappingRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of MetricIntervalTypeMapping</returns>
        System.Threading.Tasks.Task<MetricIntervalTypeMapping> DeleteMetricIntervalTypeMappingAsync(DeleteMetricIntervalTypeMappingRequest deleteMetricIntervalTypeMappingRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Unmap a metric from its custom interval type
        /// </summary>
        /// <remarks>
        /// Stop a metric from feeding its custom interval type. &#x60;metric_id&#x60; is required; returns 404 if the metric has no mapping.  If no other metric on the same line still feeds that type, the type&#39;s workflow on the line is removed too (it would no longer produce intervals); otherwise it is kept. The response&#39;s &#x60;workflow_type&#x60; is the workflow left on the line (&#x60;NONE&#x60; when removed). Requires an organization admin and write permission on the metric&#39;s line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricIntervalTypeMappingRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (MetricIntervalTypeMapping)</returns>
        System.Threading.Tasks.Task<ApiResponse<MetricIntervalTypeMapping>> DeleteMetricIntervalTypeMappingWithHttpInfoAsync(DeleteMetricIntervalTypeMappingRequest deleteMetricIntervalTypeMappingRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search per-line workflows of custom interval types
        /// </summary>
        /// <remarks>
        /// List the per-line workflow (&#x60;AUTO&#x60;, &#x60;MANUAL&#x60;, or &#x60;OFF&#x60;) configured for custom interval types.  Scope the search with either &#x60;lines&#x60; (one or more lines, by id or by name plus factory) or &#x60;factory&#x60; (every line in that factory). One of the two is required. Add &#x60;interval_type&#x60; (id or name, as returned by &#x60;search_interval_types&#x60;) to only return workflows of that type.  Only lines that have a workflow configured are returned; a line with no entry has no workflow for that type. Built-in interval types (RUN, BATCH, STATE) do not use these workflows and are rejected as a filter.  Requires read permission on every requested line (or on the factory). 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchIntervalTypeLineWorkflowsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;IntervalTypeLineWorkflow&gt;</returns>
        System.Threading.Tasks.Task<List<IntervalTypeLineWorkflow>> SearchIntervalTypeLineWorkflowsAsync(SearchIntervalTypeLineWorkflowsRequest searchIntervalTypeLineWorkflowsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search per-line workflows of custom interval types
        /// </summary>
        /// <remarks>
        /// List the per-line workflow (&#x60;AUTO&#x60;, &#x60;MANUAL&#x60;, or &#x60;OFF&#x60;) configured for custom interval types.  Scope the search with either &#x60;lines&#x60; (one or more lines, by id or by name plus factory) or &#x60;factory&#x60; (every line in that factory). One of the two is required. Add &#x60;interval_type&#x60; (id or name, as returned by &#x60;search_interval_types&#x60;) to only return workflows of that type.  Only lines that have a workflow configured are returned; a line with no entry has no workflow for that type. Built-in interval types (RUN, BATCH, STATE) do not use these workflows and are rejected as a filter.  Requires read permission on every requested line (or on the factory). 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchIntervalTypeLineWorkflowsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;IntervalTypeLineWorkflow&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<IntervalTypeLineWorkflow>>> SearchIntervalTypeLineWorkflowsWithHttpInfoAsync(SearchIntervalTypeLineWorkflowsRequest searchIntervalTypeLineWorkflowsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search interval types
        /// </summary>
        /// <remarks>
        /// Search for Interval Types by &#x60;name&#x60;, &#x60;id&#x60;, or just &#x60;match: all&#x60; to return all Interval Types associated with the your organization. Basic Interval Types - - &#x60;RUN&#x60;, &#x60;BATCH&#x60;, and &#x60;STATE&#x60; - - are dedicated interval types that come out-of-the-box with Oden. Custom Interval Types may be created by users. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalType"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;IntervalType&gt;</returns>
        System.Threading.Tasks.Task<List<IntervalType>> SearchIntervalTypesAsync(IntervalType intervalType, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search interval types
        /// </summary>
        /// <remarks>
        /// Search for Interval Types by &#x60;name&#x60;, &#x60;id&#x60;, or just &#x60;match: all&#x60; to return all Interval Types associated with the your organization. Basic Interval Types - - &#x60;RUN&#x60;, &#x60;BATCH&#x60;, and &#x60;STATE&#x60; - - are dedicated interval types that come out-of-the-box with Oden. Custom Interval Types may be created by users. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalType"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;IntervalType&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<IntervalType>>> SearchIntervalTypesWithHttpInfoAsync(IntervalType intervalType, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search intervals on a line
        /// </summary>
        /// <remarks>
        /// Searches for intervals by &#x60;type&#x60;, &#x60;line&#x60; and other optional parameters:  - &#x60;id&#x60; (for a specific Interval) - &#x60;match: unique&#x60; or omit  OR  - &#x60;match : last&#x60; for the most recent Interval of the given type on the given line  OR  - &#x60;start_time&#x60; and &#x60;end_time&#x60; (for a range of Intervals over a period of time) - &#x60;match: all&#x60; for more than one result  OR  - match all intervals for all lines in a given factory  AND/OR  - &#x60;name&#x60; (only for Intervals with a matching name) 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Interval&gt;</returns>
        System.Threading.Tasks.Task<List<Interval>> SearchIntervalsAsync(Interval interval, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search intervals on a line
        /// </summary>
        /// <remarks>
        /// Searches for intervals by &#x60;type&#x60;, &#x60;line&#x60; and other optional parameters:  - &#x60;id&#x60; (for a specific Interval) - &#x60;match: unique&#x60; or omit  OR  - &#x60;match : last&#x60; for the most recent Interval of the given type on the given line  OR  - &#x60;start_time&#x60; and &#x60;end_time&#x60; (for a range of Intervals over a period of time) - &#x60;match: all&#x60; for more than one result  OR  - match all intervals for all lines in a given factory  AND/OR  - &#x60;name&#x60; (only for Intervals with a matching name) 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Interval&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Interval>>> SearchIntervalsWithHttpInfoAsync(Interval interval, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search metric to custom interval type mappings
        /// </summary>
        /// <remarks>
        /// List the metrics that feed custom interval types. A mapped metric&#39;s values become intervals of the mapped type on the metric&#39;s line (when the type&#39;s workflow on that line is &#x60;AUTO&#x60;).  Scope the search with &#x60;metric_id&#x60;, &#x60;lines&#x60;, or &#x60;factory&#x60;; at least one is required. Add &#x60;interval_type&#x60; (id or name) to only return mappings to that type. Each result includes the type&#39;s current workflow on the metric&#39;s line (&#x60;NONE&#x60; if there is none, in which case the mapping produces no intervals).  Requires read permission on the lines (or factory) searched. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchMetricIntervalTypeMappingsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;MetricIntervalTypeMapping&gt;</returns>
        System.Threading.Tasks.Task<List<MetricIntervalTypeMapping>> SearchMetricIntervalTypeMappingsAsync(SearchMetricIntervalTypeMappingsRequest searchMetricIntervalTypeMappingsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search metric to custom interval type mappings
        /// </summary>
        /// <remarks>
        /// List the metrics that feed custom interval types. A mapped metric&#39;s values become intervals of the mapped type on the metric&#39;s line (when the type&#39;s workflow on that line is &#x60;AUTO&#x60;).  Scope the search with &#x60;metric_id&#x60;, &#x60;lines&#x60;, or &#x60;factory&#x60;; at least one is required. Add &#x60;interval_type&#x60; (id or name) to only return mappings to that type. Each result includes the type&#39;s current workflow on the metric&#39;s line (&#x60;NONE&#x60; if there is none, in which case the mapping produces no intervals).  Requires read permission on the lines (or factory) searched. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchMetricIntervalTypeMappingsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;MetricIntervalTypeMapping&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<MetricIntervalTypeMapping>>> SearchMetricIntervalTypeMappingsWithHttpInfoAsync(SearchMetricIntervalTypeMappingsRequest searchMetricIntervalTypeMappingsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update an interval
        /// </summary>
        /// <remarks>
        /// Create or update an Interval.  Must include &#x60;line&#x60; and &#x60;type&#x60;. &#x60;match&#x60; must be omitted, &#x60;unique&#x60; or &#x60;last&#x60;   - If &#x60;id&#x60; is not supplied, a new Interval will be created.   - If &#x60;id&#x60; is supplied, existing Interval will be updated. This interval&#39;s start time can be modified using &#x60;start_time&#x60; field.  To update a specific interval supply the &#x60;id&#x60; of that interval.  If the interval exists with all the same parameters nothing is done.  To update the most recent Interval of a given &#x60;type&#x60; on a &#x60;line&#x60; one may use &#x60;match: last&#x60; and omit &#x60;id&#x60;  For &#x60;RUN&#x60; type: if &#x60;product&#x60; and/or &#x60;product_mapping&#x60; does not exist a new one will be created. Further a &#x60;target&#x60; may be set by adding a &#x60;target&#x60; to the metadata field. The &#x60;line&#x60; and &#x60;product&#x60; for this target will be the same as the interval.  Please see examples for more specific information. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Interval&gt;</returns>
        System.Threading.Tasks.Task<List<Interval>> SetIntervalAsync(Interval interval, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update an interval
        /// </summary>
        /// <remarks>
        /// Create or update an Interval.  Must include &#x60;line&#x60; and &#x60;type&#x60;. &#x60;match&#x60; must be omitted, &#x60;unique&#x60; or &#x60;last&#x60;   - If &#x60;id&#x60; is not supplied, a new Interval will be created.   - If &#x60;id&#x60; is supplied, existing Interval will be updated. This interval&#39;s start time can be modified using &#x60;start_time&#x60; field.  To update a specific interval supply the &#x60;id&#x60; of that interval.  If the interval exists with all the same parameters nothing is done.  To update the most recent Interval of a given &#x60;type&#x60; on a &#x60;line&#x60; one may use &#x60;match: last&#x60; and omit &#x60;id&#x60;  For &#x60;RUN&#x60; type: if &#x60;product&#x60; and/or &#x60;product_mapping&#x60; does not exist a new one will be created. Further a &#x60;target&#x60; may be set by adding a &#x60;target&#x60; to the metadata field. The &#x60;line&#x60; and &#x60;product&#x60; for this target will be the same as the interval.  Please see examples for more specific information. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Interval&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Interval>>> SetIntervalWithHttpInfoAsync(Interval interval, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update a custom interval type
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60; in the body): send &#x60;name&#x60; (required) and optional &#x60;metadata_schema&#x60; / &#x60;tags&#x60;.  **Update** (with &#x60;id&#x60;): send the interval type’s &#x60;id&#x60; and optional &#x60;metadata_schema&#x60; / &#x60;tags&#x60; only. Do not send &#x60;name&#x60; for updates; including &#x60;name&#x60; returns 400. Renames are not supported.  **Patch (update only)**: &#x60;metadata_schema&#x60; — if the key is missing, the existing value is kept; if present, it replaces. &#x60;tags&#x60; — if the key is missing, tags are unchanged; &#x60;null&#x60; leaves tags unchanged; &#x60;[]&#x60; clears tags; a non-empty array replaces.  **Built-in types (RUN, BATCH, STATE) cannot be created, set, or deleted.** 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalTypeSet"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of IntervalType</returns>
        System.Threading.Tasks.Task<IntervalType> SetIntervalTypeAsync(IntervalTypeSet intervalTypeSet, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update a custom interval type
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60; in the body): send &#x60;name&#x60; (required) and optional &#x60;metadata_schema&#x60; / &#x60;tags&#x60;.  **Update** (with &#x60;id&#x60;): send the interval type’s &#x60;id&#x60; and optional &#x60;metadata_schema&#x60; / &#x60;tags&#x60; only. Do not send &#x60;name&#x60; for updates; including &#x60;name&#x60; returns 400. Renames are not supported.  **Patch (update only)**: &#x60;metadata_schema&#x60; — if the key is missing, the existing value is kept; if present, it replaces. &#x60;tags&#x60; — if the key is missing, tags are unchanged; &#x60;null&#x60; leaves tags unchanged; &#x60;[]&#x60; clears tags; a non-empty array replaces.  **Built-in types (RUN, BATCH, STATE) cannot be created, set, or deleted.** 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalTypeSet"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (IntervalType)</returns>
        System.Threading.Tasks.Task<ApiResponse<IntervalType>> SetIntervalTypeWithHttpInfoAsync(IntervalTypeSet intervalTypeSet, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set per-line workflows of a custom interval type
        /// </summary>
        /// <remarks>
        /// Set the workflow of one custom interval type on one or more lines. &#x60;interval_type&#x60; (id or name) and &#x60;workflows&#x60; (at least one &#x60;{line, workflow_type}&#x60; entry) are required.  &#x60;workflow_type&#x60; is the desired state on that line: - &#x60;AUTO&#x60;: intervals of this type are generated automatically (from a mapped metric; see   &#x60;set_metric_interval_type_mapping&#x60;). - &#x60;MANUAL&#x60;: intervals are entered by operators. - &#x60;OFF&#x60;: the type is disabled on the line but its workflow row is kept. - &#x60;NONE&#x60;: remove the workflow from the line entirely.  Idempotent: a line already in the requested state is left untouched. Lines not listed are not changed. A line may appear only once. If the interval type has never been used on a line&#39;s factory, it is registered on that factory first (that requires the type to already be registered on another factory of the organization; types that exist only through &#x60;set_interval_type&#x60; cannot be configured per line yet and return 400). All changes are applied in one transaction.  Built-in interval types (RUN, BATCH, STATE) are rejected. Requires an organization admin and write permission on every listed line. Returns one entry per requested line, in request order, with the resulting workflow (&#x60;NONE&#x60; for removed). 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setIntervalTypeLineWorkflowsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;IntervalTypeLineWorkflow&gt;</returns>
        System.Threading.Tasks.Task<List<IntervalTypeLineWorkflow>> SetIntervalTypeLineWorkflowsAsync(SetIntervalTypeLineWorkflowsRequest setIntervalTypeLineWorkflowsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Set per-line workflows of a custom interval type
        /// </summary>
        /// <remarks>
        /// Set the workflow of one custom interval type on one or more lines. &#x60;interval_type&#x60; (id or name) and &#x60;workflows&#x60; (at least one &#x60;{line, workflow_type}&#x60; entry) are required.  &#x60;workflow_type&#x60; is the desired state on that line: - &#x60;AUTO&#x60;: intervals of this type are generated automatically (from a mapped metric; see   &#x60;set_metric_interval_type_mapping&#x60;). - &#x60;MANUAL&#x60;: intervals are entered by operators. - &#x60;OFF&#x60;: the type is disabled on the line but its workflow row is kept. - &#x60;NONE&#x60;: remove the workflow from the line entirely.  Idempotent: a line already in the requested state is left untouched. Lines not listed are not changed. A line may appear only once. If the interval type has never been used on a line&#39;s factory, it is registered on that factory first (that requires the type to already be registered on another factory of the organization; types that exist only through &#x60;set_interval_type&#x60; cannot be configured per line yet and return 400). All changes are applied in one transaction.  Built-in interval types (RUN, BATCH, STATE) are rejected. Requires an organization admin and write permission on every listed line. Returns one entry per requested line, in request order, with the resulting workflow (&#x60;NONE&#x60; for removed). 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setIntervalTypeLineWorkflowsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;IntervalTypeLineWorkflow&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<IntervalTypeLineWorkflow>>> SetIntervalTypeLineWorkflowsWithHttpInfoAsync(SetIntervalTypeLineWorkflowsRequest setIntervalTypeLineWorkflowsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Map a metric to a custom interval type
        /// </summary>
        /// <remarks>
        /// Make a metric feed a custom interval type on the metric&#39;s line. &#x60;metric_id&#x60; and &#x60;interval_type&#x60; (id or name) are required. A metric feeds at most one type: mapping it again to a different type replaces the previous mapping, and mapping it to the type it already feeds changes nothing.  Because a mapping only produces intervals when the type&#39;s workflow on the line is &#x60;AUTO&#x60;, this also sets that workflow to &#x60;AUTO&#x60; on the metric&#39;s line (creating it, or switching it from &#x60;MANUAL&#x60;/&#x60;OFF&#x60;). The workflow of a previously mapped type is left as it was. If the type has never been used on the line&#39;s factory it is registered there first (same rule as &#x60;set_interval_type_line_workflows&#x60;). All changes are applied in one transaction.  Built-in interval types (RUN, BATCH, STATE) are rejected. The metric and the interval type must belong to the caller&#39;s organization. Requires an organization admin and write permission on the metric&#39;s line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricIntervalTypeMappingRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of MetricIntervalTypeMapping</returns>
        System.Threading.Tasks.Task<MetricIntervalTypeMapping> SetMetricIntervalTypeMappingAsync(SetMetricIntervalTypeMappingRequest setMetricIntervalTypeMappingRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Map a metric to a custom interval type
        /// </summary>
        /// <remarks>
        /// Make a metric feed a custom interval type on the metric&#39;s line. &#x60;metric_id&#x60; and &#x60;interval_type&#x60; (id or name) are required. A metric feeds at most one type: mapping it again to a different type replaces the previous mapping, and mapping it to the type it already feeds changes nothing.  Because a mapping only produces intervals when the type&#39;s workflow on the line is &#x60;AUTO&#x60;, this also sets that workflow to &#x60;AUTO&#x60; on the metric&#39;s line (creating it, or switching it from &#x60;MANUAL&#x60;/&#x60;OFF&#x60;). The workflow of a previously mapped type is left as it was. If the type has never been used on the line&#39;s factory it is registered there first (same rule as &#x60;set_interval_type_line_workflows&#x60;). All changes are applied in one transaction.  Built-in interval types (RUN, BATCH, STATE) are rejected. The metric and the interval type must belong to the caller&#39;s organization. Requires an organization admin and write permission on the metric&#39;s line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricIntervalTypeMappingRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (MetricIntervalTypeMapping)</returns>
        System.Threading.Tasks.Task<ApiResponse<MetricIntervalTypeMapping>> SetMetricIntervalTypeMappingWithHttpInfoAsync(SetMetricIntervalTypeMappingRequest setMetricIntervalTypeMappingRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an interval
        /// </summary>
        /// <remarks>
        /// Update an existing Interval. This endpoint only updates intervals and will not create new ones.  Must include &#x60;line&#x60;, &#x60;type&#x60;, and &#x60;id&#x60;. The &#x60;id&#x60; must reference an existing interval.  This interval&#39;s properties can be modified using the following fields: - &#x60;name&#x60;: Update the interval name - &#x60;start_time&#x60;: Modify the start time - &#x60;end_time&#x60;: Modify the end time - &#x60;metadata&#x60;: Update metadata (product, target, category, reason, etc.)  If the interval does not exist, a 404 error will be returned.  **Note:** The &#x60;id&#x60; must be obtained from either: - The response when creating an interval via &#x60;/v2/interval/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60; 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Interval&gt;</returns>
        System.Threading.Tasks.Task<List<Interval>> UpdateIntervalAsync(Interval interval, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Update an interval
        /// </summary>
        /// <remarks>
        /// Update an existing Interval. This endpoint only updates intervals and will not create new ones.  Must include &#x60;line&#x60;, &#x60;type&#x60;, and &#x60;id&#x60;. The &#x60;id&#x60; must reference an existing interval.  This interval&#39;s properties can be modified using the following fields: - &#x60;name&#x60;: Update the interval name - &#x60;start_time&#x60;: Modify the start time - &#x60;end_time&#x60;: Modify the end time - &#x60;metadata&#x60;: Update metadata (product, target, category, reason, etc.)  If the interval does not exist, a 404 error will be returned.  **Note:** The &#x60;id&#x60; must be obtained from either: - The response when creating an interval via &#x60;/v2/interval/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60; 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Interval&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Interval>>> UpdateIntervalWithHttpInfoAsync(Interval interval, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IIntervalsApi : IIntervalsApiSync, IIntervalsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class IntervalsApi : IDisposable, IIntervalsApi
    {
        private Oden.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="IntervalsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public IntervalsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IntervalsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public IntervalsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="IntervalsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public IntervalsApi(Oden.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="IntervalsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public IntervalsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IntervalsApi"/> class.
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
        public IntervalsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="IntervalsApi"/> class using Configuration object.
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
        public IntervalsApi(HttpClient client, Oden.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="IntervalsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public IntervalsApi(Oden.Client.ISynchronousClient client, Oden.Client.IAsynchronousClient asyncClient, Oden.Client.IReadableConfiguration configuration)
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
        /// Delete intervals in a time range Delete a group of intervals by a single &#x60;type&#x60; and a single &#x60;line&#x60;, between &#x60;start_time&#x60; and &#x60;end_time&#x60;. Returns a list of intervals that were not deleted, and the number of intervals deleted.  Limitations: - Cannot exceed 15,000 intervals per request, or 30 days worth of data. - Currently does not support \&quot;batch\&quot; or \&quot;run\&quot; interval types. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkDelete"></param>
        /// <returns>BulkDeleteIntervals200Response</returns>
        public BulkDeleteIntervals200Response BulkDeleteIntervals(IntervalBulkDelete intervalBulkDelete)
        {
            Oden.Client.ApiResponse<BulkDeleteIntervals200Response> localVarResponse = BulkDeleteIntervalsWithHttpInfo(intervalBulkDelete);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete intervals in a time range Delete a group of intervals by a single &#x60;type&#x60; and a single &#x60;line&#x60;, between &#x60;start_time&#x60; and &#x60;end_time&#x60;. Returns a list of intervals that were not deleted, and the number of intervals deleted.  Limitations: - Cannot exceed 15,000 intervals per request, or 30 days worth of data. - Currently does not support \&quot;batch\&quot; or \&quot;run\&quot; interval types. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkDelete"></param>
        /// <returns>ApiResponse of BulkDeleteIntervals200Response</returns>
        public Oden.Client.ApiResponse<BulkDeleteIntervals200Response> BulkDeleteIntervalsWithHttpInfo(IntervalBulkDelete intervalBulkDelete)
        {
            // verify the required parameter 'intervalBulkDelete' is set
            if (intervalBulkDelete == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'intervalBulkDelete' when calling IntervalsApi->BulkDeleteIntervals");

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

            localVarRequestOptions.Data = intervalBulkDelete;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<BulkDeleteIntervals200Response>("/v2/intervals/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("BulkDeleteIntervals", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete intervals in a time range Delete a group of intervals by a single &#x60;type&#x60; and a single &#x60;line&#x60;, between &#x60;start_time&#x60; and &#x60;end_time&#x60;. Returns a list of intervals that were not deleted, and the number of intervals deleted.  Limitations: - Cannot exceed 15,000 intervals per request, or 30 days worth of data. - Currently does not support \&quot;batch\&quot; or \&quot;run\&quot; interval types. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkDelete"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of BulkDeleteIntervals200Response</returns>
        public async System.Threading.Tasks.Task<BulkDeleteIntervals200Response> BulkDeleteIntervalsAsync(IntervalBulkDelete intervalBulkDelete, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<BulkDeleteIntervals200Response> localVarResponse = await BulkDeleteIntervalsWithHttpInfoAsync(intervalBulkDelete, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete intervals in a time range Delete a group of intervals by a single &#x60;type&#x60; and a single &#x60;line&#x60;, between &#x60;start_time&#x60; and &#x60;end_time&#x60;. Returns a list of intervals that were not deleted, and the number of intervals deleted.  Limitations: - Cannot exceed 15,000 intervals per request, or 30 days worth of data. - Currently does not support \&quot;batch\&quot; or \&quot;run\&quot; interval types. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkDelete"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (BulkDeleteIntervals200Response)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<BulkDeleteIntervals200Response>> BulkDeleteIntervalsWithHttpInfoAsync(IntervalBulkDelete intervalBulkDelete, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'intervalBulkDelete' is set
            if (intervalBulkDelete == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'intervalBulkDelete' when calling IntervalsApi->BulkDeleteIntervals");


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

            localVarRequestOptions.Data = intervalBulkDelete;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<BulkDeleteIntervals200Response>("/v2/intervals/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("BulkDeleteIntervals", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a set of intervals Create (does not update) a group of intervals of one &#x60;type&#x60; on one &#x60;line&#x60;, for example to backfill history. Line and type are given once at the top level, not in each interval. Requires an organization admin and write access to the line. Returns the ids of the created intervals.  Works for custom interval types and for the built-in &#x60;RUN&#x60;, &#x60;STATE&#x60; and &#x60;BATCH&#x60; types. Built-in intervals get the same metadata handling as &#x60;set_interval&#x60;: - &#x60;RUN&#x60;: &#x60;metadata.product&#x60; (id or name) is required. The product is mapped to the line if it is not   already (a product given by name that does not exist yet is created). An optional   &#x60;metadata.target&#x60; (&#x60;metric_group&#x60;, &#x60;lsl&#x60;, &#x60;target_value&#x60;, &#x60;usl&#x60;) is upserted as the product&#39;s   target on the line, applied in start time order. &#x60;name&#x60; is the run (work order) name. - &#x60;STATE&#x60;: &#x60;metadata.category&#x60; (id or name) is required; &#x60;metadata.reason&#x60; (id or name, on this line   and in that category) and &#x60;metadata.comment&#x60; are optional. - &#x60;BATCH&#x60;: &#x60;name&#x60; is the batch value. Product, mapping and target changes are only kept if the intervals are created.  Rules: - At most 2500 intervals per request. - Custom intervals never write over existing intervals. - Built-in intervals may land inside one existing interval of the same type, which is cut short   (and resumed after the batch) to make room. A batch that overlaps more than one existing interval,   or one that starts inside the batch, is rejected as a whole. - Custom intervals need both &#x60;start_time&#x60; and &#x60;end_time&#x60;. - Built-in intervals are contiguous: each needs &#x60;start_time&#x60;, and &#x60;end_time&#x60; may be omitted (it is   the next interval&#39;s &#x60;start_time&#x60;). An &#x60;end_time&#x60; that is given must equal the next interval&#39;s   &#x60;start_time&#x60;, with no gaps or overlaps. Omitting &#x60;end_time&#x60; on the last interval leaves it open-ended.   The last &#x60;STATE&#x60; must be open-ended unless an existing state continues after it. - Not idempotent: before re-sending a batch that may already have been written, search for it with   &#x60;search_intervals&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkCreate"></param>
        /// <returns>List&lt;string&gt;</returns>
        public List<string> BulkSetIntervals(IntervalBulkCreate intervalBulkCreate)
        {
            Oden.Client.ApiResponse<List<string>> localVarResponse = BulkSetIntervalsWithHttpInfo(intervalBulkCreate);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a set of intervals Create (does not update) a group of intervals of one &#x60;type&#x60; on one &#x60;line&#x60;, for example to backfill history. Line and type are given once at the top level, not in each interval. Requires an organization admin and write access to the line. Returns the ids of the created intervals.  Works for custom interval types and for the built-in &#x60;RUN&#x60;, &#x60;STATE&#x60; and &#x60;BATCH&#x60; types. Built-in intervals get the same metadata handling as &#x60;set_interval&#x60;: - &#x60;RUN&#x60;: &#x60;metadata.product&#x60; (id or name) is required. The product is mapped to the line if it is not   already (a product given by name that does not exist yet is created). An optional   &#x60;metadata.target&#x60; (&#x60;metric_group&#x60;, &#x60;lsl&#x60;, &#x60;target_value&#x60;, &#x60;usl&#x60;) is upserted as the product&#39;s   target on the line, applied in start time order. &#x60;name&#x60; is the run (work order) name. - &#x60;STATE&#x60;: &#x60;metadata.category&#x60; (id or name) is required; &#x60;metadata.reason&#x60; (id or name, on this line   and in that category) and &#x60;metadata.comment&#x60; are optional. - &#x60;BATCH&#x60;: &#x60;name&#x60; is the batch value. Product, mapping and target changes are only kept if the intervals are created.  Rules: - At most 2500 intervals per request. - Custom intervals never write over existing intervals. - Built-in intervals may land inside one existing interval of the same type, which is cut short   (and resumed after the batch) to make room. A batch that overlaps more than one existing interval,   or one that starts inside the batch, is rejected as a whole. - Custom intervals need both &#x60;start_time&#x60; and &#x60;end_time&#x60;. - Built-in intervals are contiguous: each needs &#x60;start_time&#x60;, and &#x60;end_time&#x60; may be omitted (it is   the next interval&#39;s &#x60;start_time&#x60;). An &#x60;end_time&#x60; that is given must equal the next interval&#39;s   &#x60;start_time&#x60;, with no gaps or overlaps. Omitting &#x60;end_time&#x60; on the last interval leaves it open-ended.   The last &#x60;STATE&#x60; must be open-ended unless an existing state continues after it. - Not idempotent: before re-sending a batch that may already have been written, search for it with   &#x60;search_intervals&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkCreate"></param>
        /// <returns>ApiResponse of List&lt;string&gt;</returns>
        public Oden.Client.ApiResponse<List<string>> BulkSetIntervalsWithHttpInfo(IntervalBulkCreate intervalBulkCreate)
        {
            // verify the required parameter 'intervalBulkCreate' is set
            if (intervalBulkCreate == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'intervalBulkCreate' when calling IntervalsApi->BulkSetIntervals");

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

            localVarRequestOptions.Data = intervalBulkCreate;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<string>>("/v2/intervals/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("BulkSetIntervals", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a set of intervals Create (does not update) a group of intervals of one &#x60;type&#x60; on one &#x60;line&#x60;, for example to backfill history. Line and type are given once at the top level, not in each interval. Requires an organization admin and write access to the line. Returns the ids of the created intervals.  Works for custom interval types and for the built-in &#x60;RUN&#x60;, &#x60;STATE&#x60; and &#x60;BATCH&#x60; types. Built-in intervals get the same metadata handling as &#x60;set_interval&#x60;: - &#x60;RUN&#x60;: &#x60;metadata.product&#x60; (id or name) is required. The product is mapped to the line if it is not   already (a product given by name that does not exist yet is created). An optional   &#x60;metadata.target&#x60; (&#x60;metric_group&#x60;, &#x60;lsl&#x60;, &#x60;target_value&#x60;, &#x60;usl&#x60;) is upserted as the product&#39;s   target on the line, applied in start time order. &#x60;name&#x60; is the run (work order) name. - &#x60;STATE&#x60;: &#x60;metadata.category&#x60; (id or name) is required; &#x60;metadata.reason&#x60; (id or name, on this line   and in that category) and &#x60;metadata.comment&#x60; are optional. - &#x60;BATCH&#x60;: &#x60;name&#x60; is the batch value. Product, mapping and target changes are only kept if the intervals are created.  Rules: - At most 2500 intervals per request. - Custom intervals never write over existing intervals. - Built-in intervals may land inside one existing interval of the same type, which is cut short   (and resumed after the batch) to make room. A batch that overlaps more than one existing interval,   or one that starts inside the batch, is rejected as a whole. - Custom intervals need both &#x60;start_time&#x60; and &#x60;end_time&#x60;. - Built-in intervals are contiguous: each needs &#x60;start_time&#x60;, and &#x60;end_time&#x60; may be omitted (it is   the next interval&#39;s &#x60;start_time&#x60;). An &#x60;end_time&#x60; that is given must equal the next interval&#39;s   &#x60;start_time&#x60;, with no gaps or overlaps. Omitting &#x60;end_time&#x60; on the last interval leaves it open-ended.   The last &#x60;STATE&#x60; must be open-ended unless an existing state continues after it. - Not idempotent: before re-sending a batch that may already have been written, search for it with   &#x60;search_intervals&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkCreate"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;string&gt;</returns>
        public async System.Threading.Tasks.Task<List<string>> BulkSetIntervalsAsync(IntervalBulkCreate intervalBulkCreate, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<string>> localVarResponse = await BulkSetIntervalsWithHttpInfoAsync(intervalBulkCreate, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a set of intervals Create (does not update) a group of intervals of one &#x60;type&#x60; on one &#x60;line&#x60;, for example to backfill history. Line and type are given once at the top level, not in each interval. Requires an organization admin and write access to the line. Returns the ids of the created intervals.  Works for custom interval types and for the built-in &#x60;RUN&#x60;, &#x60;STATE&#x60; and &#x60;BATCH&#x60; types. Built-in intervals get the same metadata handling as &#x60;set_interval&#x60;: - &#x60;RUN&#x60;: &#x60;metadata.product&#x60; (id or name) is required. The product is mapped to the line if it is not   already (a product given by name that does not exist yet is created). An optional   &#x60;metadata.target&#x60; (&#x60;metric_group&#x60;, &#x60;lsl&#x60;, &#x60;target_value&#x60;, &#x60;usl&#x60;) is upserted as the product&#39;s   target on the line, applied in start time order. &#x60;name&#x60; is the run (work order) name. - &#x60;STATE&#x60;: &#x60;metadata.category&#x60; (id or name) is required; &#x60;metadata.reason&#x60; (id or name, on this line   and in that category) and &#x60;metadata.comment&#x60; are optional. - &#x60;BATCH&#x60;: &#x60;name&#x60; is the batch value. Product, mapping and target changes are only kept if the intervals are created.  Rules: - At most 2500 intervals per request. - Custom intervals never write over existing intervals. - Built-in intervals may land inside one existing interval of the same type, which is cut short   (and resumed after the batch) to make room. A batch that overlaps more than one existing interval,   or one that starts inside the batch, is rejected as a whole. - Custom intervals need both &#x60;start_time&#x60; and &#x60;end_time&#x60;. - Built-in intervals are contiguous: each needs &#x60;start_time&#x60;, and &#x60;end_time&#x60; may be omitted (it is   the next interval&#39;s &#x60;start_time&#x60;). An &#x60;end_time&#x60; that is given must equal the next interval&#39;s   &#x60;start_time&#x60;, with no gaps or overlaps. Omitting &#x60;end_time&#x60; on the last interval leaves it open-ended.   The last &#x60;STATE&#x60; must be open-ended unless an existing state continues after it. - Not idempotent: before re-sending a batch that may already have been written, search for it with   &#x60;search_intervals&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkCreate"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;string&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<string>>> BulkSetIntervalsWithHttpInfoAsync(IntervalBulkCreate intervalBulkCreate, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'intervalBulkCreate' is set
            if (intervalBulkCreate == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'intervalBulkCreate' when calling IntervalsApi->BulkSetIntervals");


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

            localVarRequestOptions.Data = intervalBulkCreate;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<string>>("/v2/intervals/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("BulkSetIntervals", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update a set of intervals Update multiple existing intervals. This endpoint only updates intervals and will not create new ones.  Each interval in the &#x60;intervals&#x60; array must include an &#x60;id&#x60; that references an existing interval.  Updatable fields for each interval: - &#x60;name&#x60;: Update the interval name - &#x60;start_time&#x60;: Modify the start time - &#x60;end_time&#x60;: Modify the end time - &#x60;metadata&#x60;: Update metadata (product, target, category, reason, etc.)  The endpoint will attempt to update all intervals and return information about successes and failures: - Successfully updated intervals are returned in the response - Failed intervals are listed with their IDs and error reasons  Limitations: - Cannot exceed 2500 intervals per request - All intervals must be of the same &#x60;type&#x60; and on the same &#x60;line&#x60;  **Note:** Interval IDs must be obtained from either: - The response when creating intervals via &#x60;/v2/interval/set&#x60; or &#x60;/v2/intervals/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60; 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkUpdate"></param>
        /// <returns>BulkUpdateIntervals200Response</returns>
        public BulkUpdateIntervals200Response BulkUpdateIntervals(IntervalBulkUpdate intervalBulkUpdate)
        {
            Oden.Client.ApiResponse<BulkUpdateIntervals200Response> localVarResponse = BulkUpdateIntervalsWithHttpInfo(intervalBulkUpdate);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update a set of intervals Update multiple existing intervals. This endpoint only updates intervals and will not create new ones.  Each interval in the &#x60;intervals&#x60; array must include an &#x60;id&#x60; that references an existing interval.  Updatable fields for each interval: - &#x60;name&#x60;: Update the interval name - &#x60;start_time&#x60;: Modify the start time - &#x60;end_time&#x60;: Modify the end time - &#x60;metadata&#x60;: Update metadata (product, target, category, reason, etc.)  The endpoint will attempt to update all intervals and return information about successes and failures: - Successfully updated intervals are returned in the response - Failed intervals are listed with their IDs and error reasons  Limitations: - Cannot exceed 2500 intervals per request - All intervals must be of the same &#x60;type&#x60; and on the same &#x60;line&#x60;  **Note:** Interval IDs must be obtained from either: - The response when creating intervals via &#x60;/v2/interval/set&#x60; or &#x60;/v2/intervals/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60; 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkUpdate"></param>
        /// <returns>ApiResponse of BulkUpdateIntervals200Response</returns>
        public Oden.Client.ApiResponse<BulkUpdateIntervals200Response> BulkUpdateIntervalsWithHttpInfo(IntervalBulkUpdate intervalBulkUpdate)
        {
            // verify the required parameter 'intervalBulkUpdate' is set
            if (intervalBulkUpdate == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'intervalBulkUpdate' when calling IntervalsApi->BulkUpdateIntervals");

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

            localVarRequestOptions.Data = intervalBulkUpdate;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<BulkUpdateIntervals200Response>("/v2/intervals/update", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("BulkUpdateIntervals", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update a set of intervals Update multiple existing intervals. This endpoint only updates intervals and will not create new ones.  Each interval in the &#x60;intervals&#x60; array must include an &#x60;id&#x60; that references an existing interval.  Updatable fields for each interval: - &#x60;name&#x60;: Update the interval name - &#x60;start_time&#x60;: Modify the start time - &#x60;end_time&#x60;: Modify the end time - &#x60;metadata&#x60;: Update metadata (product, target, category, reason, etc.)  The endpoint will attempt to update all intervals and return information about successes and failures: - Successfully updated intervals are returned in the response - Failed intervals are listed with their IDs and error reasons  Limitations: - Cannot exceed 2500 intervals per request - All intervals must be of the same &#x60;type&#x60; and on the same &#x60;line&#x60;  **Note:** Interval IDs must be obtained from either: - The response when creating intervals via &#x60;/v2/interval/set&#x60; or &#x60;/v2/intervals/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60; 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkUpdate"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of BulkUpdateIntervals200Response</returns>
        public async System.Threading.Tasks.Task<BulkUpdateIntervals200Response> BulkUpdateIntervalsAsync(IntervalBulkUpdate intervalBulkUpdate, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<BulkUpdateIntervals200Response> localVarResponse = await BulkUpdateIntervalsWithHttpInfoAsync(intervalBulkUpdate, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update a set of intervals Update multiple existing intervals. This endpoint only updates intervals and will not create new ones.  Each interval in the &#x60;intervals&#x60; array must include an &#x60;id&#x60; that references an existing interval.  Updatable fields for each interval: - &#x60;name&#x60;: Update the interval name - &#x60;start_time&#x60;: Modify the start time - &#x60;end_time&#x60;: Modify the end time - &#x60;metadata&#x60;: Update metadata (product, target, category, reason, etc.)  The endpoint will attempt to update all intervals and return information about successes and failures: - Successfully updated intervals are returned in the response - Failed intervals are listed with their IDs and error reasons  Limitations: - Cannot exceed 2500 intervals per request - All intervals must be of the same &#x60;type&#x60; and on the same &#x60;line&#x60;  **Note:** Interval IDs must be obtained from either: - The response when creating intervals via &#x60;/v2/interval/set&#x60; or &#x60;/v2/intervals/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60; 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalBulkUpdate"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (BulkUpdateIntervals200Response)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<BulkUpdateIntervals200Response>> BulkUpdateIntervalsWithHttpInfoAsync(IntervalBulkUpdate intervalBulkUpdate, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'intervalBulkUpdate' is set
            if (intervalBulkUpdate == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'intervalBulkUpdate' when calling IntervalsApi->BulkUpdateIntervals");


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

            localVarRequestOptions.Data = intervalBulkUpdate;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<BulkUpdateIntervals200Response>("/v2/intervals/update", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("BulkUpdateIntervals", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete an interval Delete an interval by &#x60;type&#x60;, &#x60;line&#x60;, and &#x60;id&#x60;  **Note:** The &#x60;id&#x60; must be obtained from either: - The response when creating an interval via &#x60;/v2/interval/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60;  The examples below use placeholder IDs - replace with actual IDs from your system. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <returns>List&lt;Interval&gt;</returns>
        public List<Interval> DeleteInterval(Interval interval)
        {
            Oden.Client.ApiResponse<List<Interval>> localVarResponse = DeleteIntervalWithHttpInfo(interval);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete an interval Delete an interval by &#x60;type&#x60;, &#x60;line&#x60;, and &#x60;id&#x60;  **Note:** The &#x60;id&#x60; must be obtained from either: - The response when creating an interval via &#x60;/v2/interval/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60;  The examples below use placeholder IDs - replace with actual IDs from your system. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <returns>ApiResponse of List&lt;Interval&gt;</returns>
        public Oden.Client.ApiResponse<List<Interval>> DeleteIntervalWithHttpInfo(Interval interval)
        {
            // verify the required parameter 'interval' is set
            if (interval == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'interval' when calling IntervalsApi->DeleteInterval");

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

            localVarRequestOptions.Data = interval;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<Interval>>("/v2/interval/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteInterval", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete an interval Delete an interval by &#x60;type&#x60;, &#x60;line&#x60;, and &#x60;id&#x60;  **Note:** The &#x60;id&#x60; must be obtained from either: - The response when creating an interval via &#x60;/v2/interval/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60;  The examples below use placeholder IDs - replace with actual IDs from your system. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Interval&gt;</returns>
        public async System.Threading.Tasks.Task<List<Interval>> DeleteIntervalAsync(Interval interval, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<Interval>> localVarResponse = await DeleteIntervalWithHttpInfoAsync(interval, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete an interval Delete an interval by &#x60;type&#x60;, &#x60;line&#x60;, and &#x60;id&#x60;  **Note:** The &#x60;id&#x60; must be obtained from either: - The response when creating an interval via &#x60;/v2/interval/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60;  The examples below use placeholder IDs - replace with actual IDs from your system. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Interval&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<Interval>>> DeleteIntervalWithHttpInfoAsync(Interval interval, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'interval' is set
            if (interval == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'interval' when calling IntervalsApi->DeleteInterval");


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

            localVarRequestOptions.Data = interval;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Interval>>("/v2/interval/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteInterval", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a custom interval type Delete an existing custom Interval Type. &#x60;id&#x60; is required. Built-in types (RUN, BATCH, STATE) cannot be deleted. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalType"></param>
        /// <returns>IntervalType</returns>
        public IntervalType DeleteIntervalType(IntervalType intervalType)
        {
            Oden.Client.ApiResponse<IntervalType> localVarResponse = DeleteIntervalTypeWithHttpInfo(intervalType);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a custom interval type Delete an existing custom Interval Type. &#x60;id&#x60; is required. Built-in types (RUN, BATCH, STATE) cannot be deleted. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalType"></param>
        /// <returns>ApiResponse of IntervalType</returns>
        public Oden.Client.ApiResponse<IntervalType> DeleteIntervalTypeWithHttpInfo(IntervalType intervalType)
        {
            // verify the required parameter 'intervalType' is set
            if (intervalType == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'intervalType' when calling IntervalsApi->DeleteIntervalType");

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

            localVarRequestOptions.Data = intervalType;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<IntervalType>("/v2/interval_type/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteIntervalType", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a custom interval type Delete an existing custom Interval Type. &#x60;id&#x60; is required. Built-in types (RUN, BATCH, STATE) cannot be deleted. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalType"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of IntervalType</returns>
        public async System.Threading.Tasks.Task<IntervalType> DeleteIntervalTypeAsync(IntervalType intervalType, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<IntervalType> localVarResponse = await DeleteIntervalTypeWithHttpInfoAsync(intervalType, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a custom interval type Delete an existing custom Interval Type. &#x60;id&#x60; is required. Built-in types (RUN, BATCH, STATE) cannot be deleted. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalType"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (IntervalType)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<IntervalType>> DeleteIntervalTypeWithHttpInfoAsync(IntervalType intervalType, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'intervalType' is set
            if (intervalType == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'intervalType' when calling IntervalsApi->DeleteIntervalType");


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

            localVarRequestOptions.Data = intervalType;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<IntervalType>("/v2/interval_type/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteIntervalType", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Unmap a metric from its custom interval type Stop a metric from feeding its custom interval type. &#x60;metric_id&#x60; is required; returns 404 if the metric has no mapping.  If no other metric on the same line still feeds that type, the type&#39;s workflow on the line is removed too (it would no longer produce intervals); otherwise it is kept. The response&#39;s &#x60;workflow_type&#x60; is the workflow left on the line (&#x60;NONE&#x60; when removed). Requires an organization admin and write permission on the metric&#39;s line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricIntervalTypeMappingRequest"></param>
        /// <returns>MetricIntervalTypeMapping</returns>
        public MetricIntervalTypeMapping DeleteMetricIntervalTypeMapping(DeleteMetricIntervalTypeMappingRequest deleteMetricIntervalTypeMappingRequest)
        {
            Oden.Client.ApiResponse<MetricIntervalTypeMapping> localVarResponse = DeleteMetricIntervalTypeMappingWithHttpInfo(deleteMetricIntervalTypeMappingRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Unmap a metric from its custom interval type Stop a metric from feeding its custom interval type. &#x60;metric_id&#x60; is required; returns 404 if the metric has no mapping.  If no other metric on the same line still feeds that type, the type&#39;s workflow on the line is removed too (it would no longer produce intervals); otherwise it is kept. The response&#39;s &#x60;workflow_type&#x60; is the workflow left on the line (&#x60;NONE&#x60; when removed). Requires an organization admin and write permission on the metric&#39;s line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricIntervalTypeMappingRequest"></param>
        /// <returns>ApiResponse of MetricIntervalTypeMapping</returns>
        public Oden.Client.ApiResponse<MetricIntervalTypeMapping> DeleteMetricIntervalTypeMappingWithHttpInfo(DeleteMetricIntervalTypeMappingRequest deleteMetricIntervalTypeMappingRequest)
        {
            // verify the required parameter 'deleteMetricIntervalTypeMappingRequest' is set
            if (deleteMetricIntervalTypeMappingRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'deleteMetricIntervalTypeMappingRequest' when calling IntervalsApi->DeleteMetricIntervalTypeMapping");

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

            localVarRequestOptions.Data = deleteMetricIntervalTypeMappingRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<MetricIntervalTypeMapping>("/v2/metric_interval_type_mapping/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteMetricIntervalTypeMapping", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Unmap a metric from its custom interval type Stop a metric from feeding its custom interval type. &#x60;metric_id&#x60; is required; returns 404 if the metric has no mapping.  If no other metric on the same line still feeds that type, the type&#39;s workflow on the line is removed too (it would no longer produce intervals); otherwise it is kept. The response&#39;s &#x60;workflow_type&#x60; is the workflow left on the line (&#x60;NONE&#x60; when removed). Requires an organization admin and write permission on the metric&#39;s line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricIntervalTypeMappingRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of MetricIntervalTypeMapping</returns>
        public async System.Threading.Tasks.Task<MetricIntervalTypeMapping> DeleteMetricIntervalTypeMappingAsync(DeleteMetricIntervalTypeMappingRequest deleteMetricIntervalTypeMappingRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<MetricIntervalTypeMapping> localVarResponse = await DeleteMetricIntervalTypeMappingWithHttpInfoAsync(deleteMetricIntervalTypeMappingRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Unmap a metric from its custom interval type Stop a metric from feeding its custom interval type. &#x60;metric_id&#x60; is required; returns 404 if the metric has no mapping.  If no other metric on the same line still feeds that type, the type&#39;s workflow on the line is removed too (it would no longer produce intervals); otherwise it is kept. The response&#39;s &#x60;workflow_type&#x60; is the workflow left on the line (&#x60;NONE&#x60; when removed). Requires an organization admin and write permission on the metric&#39;s line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteMetricIntervalTypeMappingRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (MetricIntervalTypeMapping)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<MetricIntervalTypeMapping>> DeleteMetricIntervalTypeMappingWithHttpInfoAsync(DeleteMetricIntervalTypeMappingRequest deleteMetricIntervalTypeMappingRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'deleteMetricIntervalTypeMappingRequest' is set
            if (deleteMetricIntervalTypeMappingRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'deleteMetricIntervalTypeMappingRequest' when calling IntervalsApi->DeleteMetricIntervalTypeMapping");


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

            localVarRequestOptions.Data = deleteMetricIntervalTypeMappingRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<MetricIntervalTypeMapping>("/v2/metric_interval_type_mapping/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteMetricIntervalTypeMapping", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search per-line workflows of custom interval types List the per-line workflow (&#x60;AUTO&#x60;, &#x60;MANUAL&#x60;, or &#x60;OFF&#x60;) configured for custom interval types.  Scope the search with either &#x60;lines&#x60; (one or more lines, by id or by name plus factory) or &#x60;factory&#x60; (every line in that factory). One of the two is required. Add &#x60;interval_type&#x60; (id or name, as returned by &#x60;search_interval_types&#x60;) to only return workflows of that type.  Only lines that have a workflow configured are returned; a line with no entry has no workflow for that type. Built-in interval types (RUN, BATCH, STATE) do not use these workflows and are rejected as a filter.  Requires read permission on every requested line (or on the factory). 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchIntervalTypeLineWorkflowsRequest"></param>
        /// <returns>List&lt;IntervalTypeLineWorkflow&gt;</returns>
        public List<IntervalTypeLineWorkflow> SearchIntervalTypeLineWorkflows(SearchIntervalTypeLineWorkflowsRequest searchIntervalTypeLineWorkflowsRequest)
        {
            Oden.Client.ApiResponse<List<IntervalTypeLineWorkflow>> localVarResponse = SearchIntervalTypeLineWorkflowsWithHttpInfo(searchIntervalTypeLineWorkflowsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search per-line workflows of custom interval types List the per-line workflow (&#x60;AUTO&#x60;, &#x60;MANUAL&#x60;, or &#x60;OFF&#x60;) configured for custom interval types.  Scope the search with either &#x60;lines&#x60; (one or more lines, by id or by name plus factory) or &#x60;factory&#x60; (every line in that factory). One of the two is required. Add &#x60;interval_type&#x60; (id or name, as returned by &#x60;search_interval_types&#x60;) to only return workflows of that type.  Only lines that have a workflow configured are returned; a line with no entry has no workflow for that type. Built-in interval types (RUN, BATCH, STATE) do not use these workflows and are rejected as a filter.  Requires read permission on every requested line (or on the factory). 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchIntervalTypeLineWorkflowsRequest"></param>
        /// <returns>ApiResponse of List&lt;IntervalTypeLineWorkflow&gt;</returns>
        public Oden.Client.ApiResponse<List<IntervalTypeLineWorkflow>> SearchIntervalTypeLineWorkflowsWithHttpInfo(SearchIntervalTypeLineWorkflowsRequest searchIntervalTypeLineWorkflowsRequest)
        {
            // verify the required parameter 'searchIntervalTypeLineWorkflowsRequest' is set
            if (searchIntervalTypeLineWorkflowsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchIntervalTypeLineWorkflowsRequest' when calling IntervalsApi->SearchIntervalTypeLineWorkflows");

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

            localVarRequestOptions.Data = searchIntervalTypeLineWorkflowsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<IntervalTypeLineWorkflow>>("/v2/interval_type_line_workflows/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchIntervalTypeLineWorkflows", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search per-line workflows of custom interval types List the per-line workflow (&#x60;AUTO&#x60;, &#x60;MANUAL&#x60;, or &#x60;OFF&#x60;) configured for custom interval types.  Scope the search with either &#x60;lines&#x60; (one or more lines, by id or by name plus factory) or &#x60;factory&#x60; (every line in that factory). One of the two is required. Add &#x60;interval_type&#x60; (id or name, as returned by &#x60;search_interval_types&#x60;) to only return workflows of that type.  Only lines that have a workflow configured are returned; a line with no entry has no workflow for that type. Built-in interval types (RUN, BATCH, STATE) do not use these workflows and are rejected as a filter.  Requires read permission on every requested line (or on the factory). 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchIntervalTypeLineWorkflowsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;IntervalTypeLineWorkflow&gt;</returns>
        public async System.Threading.Tasks.Task<List<IntervalTypeLineWorkflow>> SearchIntervalTypeLineWorkflowsAsync(SearchIntervalTypeLineWorkflowsRequest searchIntervalTypeLineWorkflowsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<IntervalTypeLineWorkflow>> localVarResponse = await SearchIntervalTypeLineWorkflowsWithHttpInfoAsync(searchIntervalTypeLineWorkflowsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search per-line workflows of custom interval types List the per-line workflow (&#x60;AUTO&#x60;, &#x60;MANUAL&#x60;, or &#x60;OFF&#x60;) configured for custom interval types.  Scope the search with either &#x60;lines&#x60; (one or more lines, by id or by name plus factory) or &#x60;factory&#x60; (every line in that factory). One of the two is required. Add &#x60;interval_type&#x60; (id or name, as returned by &#x60;search_interval_types&#x60;) to only return workflows of that type.  Only lines that have a workflow configured are returned; a line with no entry has no workflow for that type. Built-in interval types (RUN, BATCH, STATE) do not use these workflows and are rejected as a filter.  Requires read permission on every requested line (or on the factory). 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchIntervalTypeLineWorkflowsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;IntervalTypeLineWorkflow&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<IntervalTypeLineWorkflow>>> SearchIntervalTypeLineWorkflowsWithHttpInfoAsync(SearchIntervalTypeLineWorkflowsRequest searchIntervalTypeLineWorkflowsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchIntervalTypeLineWorkflowsRequest' is set
            if (searchIntervalTypeLineWorkflowsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchIntervalTypeLineWorkflowsRequest' when calling IntervalsApi->SearchIntervalTypeLineWorkflows");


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

            localVarRequestOptions.Data = searchIntervalTypeLineWorkflowsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<IntervalTypeLineWorkflow>>("/v2/interval_type_line_workflows/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchIntervalTypeLineWorkflows", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search interval types Search for Interval Types by &#x60;name&#x60;, &#x60;id&#x60;, or just &#x60;match: all&#x60; to return all Interval Types associated with the your organization. Basic Interval Types - - &#x60;RUN&#x60;, &#x60;BATCH&#x60;, and &#x60;STATE&#x60; - - are dedicated interval types that come out-of-the-box with Oden. Custom Interval Types may be created by users. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalType"></param>
        /// <returns>List&lt;IntervalType&gt;</returns>
        public List<IntervalType> SearchIntervalTypes(IntervalType intervalType)
        {
            Oden.Client.ApiResponse<List<IntervalType>> localVarResponse = SearchIntervalTypesWithHttpInfo(intervalType);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search interval types Search for Interval Types by &#x60;name&#x60;, &#x60;id&#x60;, or just &#x60;match: all&#x60; to return all Interval Types associated with the your organization. Basic Interval Types - - &#x60;RUN&#x60;, &#x60;BATCH&#x60;, and &#x60;STATE&#x60; - - are dedicated interval types that come out-of-the-box with Oden. Custom Interval Types may be created by users. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalType"></param>
        /// <returns>ApiResponse of List&lt;IntervalType&gt;</returns>
        public Oden.Client.ApiResponse<List<IntervalType>> SearchIntervalTypesWithHttpInfo(IntervalType intervalType)
        {
            // verify the required parameter 'intervalType' is set
            if (intervalType == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'intervalType' when calling IntervalsApi->SearchIntervalTypes");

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

            localVarRequestOptions.Data = intervalType;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<IntervalType>>("/v2/interval_type/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchIntervalTypes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search interval types Search for Interval Types by &#x60;name&#x60;, &#x60;id&#x60;, or just &#x60;match: all&#x60; to return all Interval Types associated with the your organization. Basic Interval Types - - &#x60;RUN&#x60;, &#x60;BATCH&#x60;, and &#x60;STATE&#x60; - - are dedicated interval types that come out-of-the-box with Oden. Custom Interval Types may be created by users. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalType"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;IntervalType&gt;</returns>
        public async System.Threading.Tasks.Task<List<IntervalType>> SearchIntervalTypesAsync(IntervalType intervalType, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<IntervalType>> localVarResponse = await SearchIntervalTypesWithHttpInfoAsync(intervalType, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search interval types Search for Interval Types by &#x60;name&#x60;, &#x60;id&#x60;, or just &#x60;match: all&#x60; to return all Interval Types associated with the your organization. Basic Interval Types - - &#x60;RUN&#x60;, &#x60;BATCH&#x60;, and &#x60;STATE&#x60; - - are dedicated interval types that come out-of-the-box with Oden. Custom Interval Types may be created by users. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalType"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;IntervalType&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<IntervalType>>> SearchIntervalTypesWithHttpInfoAsync(IntervalType intervalType, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'intervalType' is set
            if (intervalType == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'intervalType' when calling IntervalsApi->SearchIntervalTypes");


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

            localVarRequestOptions.Data = intervalType;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<IntervalType>>("/v2/interval_type/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchIntervalTypes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search intervals on a line Searches for intervals by &#x60;type&#x60;, &#x60;line&#x60; and other optional parameters:  - &#x60;id&#x60; (for a specific Interval) - &#x60;match: unique&#x60; or omit  OR  - &#x60;match : last&#x60; for the most recent Interval of the given type on the given line  OR  - &#x60;start_time&#x60; and &#x60;end_time&#x60; (for a range of Intervals over a period of time) - &#x60;match: all&#x60; for more than one result  OR  - match all intervals for all lines in a given factory  AND/OR  - &#x60;name&#x60; (only for Intervals with a matching name) 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <returns>List&lt;Interval&gt;</returns>
        public List<Interval> SearchIntervals(Interval interval)
        {
            Oden.Client.ApiResponse<List<Interval>> localVarResponse = SearchIntervalsWithHttpInfo(interval);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search intervals on a line Searches for intervals by &#x60;type&#x60;, &#x60;line&#x60; and other optional parameters:  - &#x60;id&#x60; (for a specific Interval) - &#x60;match: unique&#x60; or omit  OR  - &#x60;match : last&#x60; for the most recent Interval of the given type on the given line  OR  - &#x60;start_time&#x60; and &#x60;end_time&#x60; (for a range of Intervals over a period of time) - &#x60;match: all&#x60; for more than one result  OR  - match all intervals for all lines in a given factory  AND/OR  - &#x60;name&#x60; (only for Intervals with a matching name) 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <returns>ApiResponse of List&lt;Interval&gt;</returns>
        public Oden.Client.ApiResponse<List<Interval>> SearchIntervalsWithHttpInfo(Interval interval)
        {
            // verify the required parameter 'interval' is set
            if (interval == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'interval' when calling IntervalsApi->SearchIntervals");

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

            localVarRequestOptions.Data = interval;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<Interval>>("/v2/interval/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchIntervals", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search intervals on a line Searches for intervals by &#x60;type&#x60;, &#x60;line&#x60; and other optional parameters:  - &#x60;id&#x60; (for a specific Interval) - &#x60;match: unique&#x60; or omit  OR  - &#x60;match : last&#x60; for the most recent Interval of the given type on the given line  OR  - &#x60;start_time&#x60; and &#x60;end_time&#x60; (for a range of Intervals over a period of time) - &#x60;match: all&#x60; for more than one result  OR  - match all intervals for all lines in a given factory  AND/OR  - &#x60;name&#x60; (only for Intervals with a matching name) 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Interval&gt;</returns>
        public async System.Threading.Tasks.Task<List<Interval>> SearchIntervalsAsync(Interval interval, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<Interval>> localVarResponse = await SearchIntervalsWithHttpInfoAsync(interval, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search intervals on a line Searches for intervals by &#x60;type&#x60;, &#x60;line&#x60; and other optional parameters:  - &#x60;id&#x60; (for a specific Interval) - &#x60;match: unique&#x60; or omit  OR  - &#x60;match : last&#x60; for the most recent Interval of the given type on the given line  OR  - &#x60;start_time&#x60; and &#x60;end_time&#x60; (for a range of Intervals over a period of time) - &#x60;match: all&#x60; for more than one result  OR  - match all intervals for all lines in a given factory  AND/OR  - &#x60;name&#x60; (only for Intervals with a matching name) 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Interval&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<Interval>>> SearchIntervalsWithHttpInfoAsync(Interval interval, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'interval' is set
            if (interval == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'interval' when calling IntervalsApi->SearchIntervals");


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

            localVarRequestOptions.Data = interval;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Interval>>("/v2/interval/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchIntervals", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search metric to custom interval type mappings List the metrics that feed custom interval types. A mapped metric&#39;s values become intervals of the mapped type on the metric&#39;s line (when the type&#39;s workflow on that line is &#x60;AUTO&#x60;).  Scope the search with &#x60;metric_id&#x60;, &#x60;lines&#x60;, or &#x60;factory&#x60;; at least one is required. Add &#x60;interval_type&#x60; (id or name) to only return mappings to that type. Each result includes the type&#39;s current workflow on the metric&#39;s line (&#x60;NONE&#x60; if there is none, in which case the mapping produces no intervals).  Requires read permission on the lines (or factory) searched. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchMetricIntervalTypeMappingsRequest"></param>
        /// <returns>List&lt;MetricIntervalTypeMapping&gt;</returns>
        public List<MetricIntervalTypeMapping> SearchMetricIntervalTypeMappings(SearchMetricIntervalTypeMappingsRequest searchMetricIntervalTypeMappingsRequest)
        {
            Oden.Client.ApiResponse<List<MetricIntervalTypeMapping>> localVarResponse = SearchMetricIntervalTypeMappingsWithHttpInfo(searchMetricIntervalTypeMappingsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search metric to custom interval type mappings List the metrics that feed custom interval types. A mapped metric&#39;s values become intervals of the mapped type on the metric&#39;s line (when the type&#39;s workflow on that line is &#x60;AUTO&#x60;).  Scope the search with &#x60;metric_id&#x60;, &#x60;lines&#x60;, or &#x60;factory&#x60;; at least one is required. Add &#x60;interval_type&#x60; (id or name) to only return mappings to that type. Each result includes the type&#39;s current workflow on the metric&#39;s line (&#x60;NONE&#x60; if there is none, in which case the mapping produces no intervals).  Requires read permission on the lines (or factory) searched. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchMetricIntervalTypeMappingsRequest"></param>
        /// <returns>ApiResponse of List&lt;MetricIntervalTypeMapping&gt;</returns>
        public Oden.Client.ApiResponse<List<MetricIntervalTypeMapping>> SearchMetricIntervalTypeMappingsWithHttpInfo(SearchMetricIntervalTypeMappingsRequest searchMetricIntervalTypeMappingsRequest)
        {
            // verify the required parameter 'searchMetricIntervalTypeMappingsRequest' is set
            if (searchMetricIntervalTypeMappingsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchMetricIntervalTypeMappingsRequest' when calling IntervalsApi->SearchMetricIntervalTypeMappings");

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

            localVarRequestOptions.Data = searchMetricIntervalTypeMappingsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<MetricIntervalTypeMapping>>("/v2/metric_interval_type_mapping/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchMetricIntervalTypeMappings", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search metric to custom interval type mappings List the metrics that feed custom interval types. A mapped metric&#39;s values become intervals of the mapped type on the metric&#39;s line (when the type&#39;s workflow on that line is &#x60;AUTO&#x60;).  Scope the search with &#x60;metric_id&#x60;, &#x60;lines&#x60;, or &#x60;factory&#x60;; at least one is required. Add &#x60;interval_type&#x60; (id or name) to only return mappings to that type. Each result includes the type&#39;s current workflow on the metric&#39;s line (&#x60;NONE&#x60; if there is none, in which case the mapping produces no intervals).  Requires read permission on the lines (or factory) searched. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchMetricIntervalTypeMappingsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;MetricIntervalTypeMapping&gt;</returns>
        public async System.Threading.Tasks.Task<List<MetricIntervalTypeMapping>> SearchMetricIntervalTypeMappingsAsync(SearchMetricIntervalTypeMappingsRequest searchMetricIntervalTypeMappingsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<MetricIntervalTypeMapping>> localVarResponse = await SearchMetricIntervalTypeMappingsWithHttpInfoAsync(searchMetricIntervalTypeMappingsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search metric to custom interval type mappings List the metrics that feed custom interval types. A mapped metric&#39;s values become intervals of the mapped type on the metric&#39;s line (when the type&#39;s workflow on that line is &#x60;AUTO&#x60;).  Scope the search with &#x60;metric_id&#x60;, &#x60;lines&#x60;, or &#x60;factory&#x60;; at least one is required. Add &#x60;interval_type&#x60; (id or name) to only return mappings to that type. Each result includes the type&#39;s current workflow on the metric&#39;s line (&#x60;NONE&#x60; if there is none, in which case the mapping produces no intervals).  Requires read permission on the lines (or factory) searched. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchMetricIntervalTypeMappingsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;MetricIntervalTypeMapping&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<MetricIntervalTypeMapping>>> SearchMetricIntervalTypeMappingsWithHttpInfoAsync(SearchMetricIntervalTypeMappingsRequest searchMetricIntervalTypeMappingsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchMetricIntervalTypeMappingsRequest' is set
            if (searchMetricIntervalTypeMappingsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchMetricIntervalTypeMappingsRequest' when calling IntervalsApi->SearchMetricIntervalTypeMappings");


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

            localVarRequestOptions.Data = searchMetricIntervalTypeMappingsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<MetricIntervalTypeMapping>>("/v2/metric_interval_type_mapping/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchMetricIntervalTypeMappings", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update an interval Create or update an Interval.  Must include &#x60;line&#x60; and &#x60;type&#x60;. &#x60;match&#x60; must be omitted, &#x60;unique&#x60; or &#x60;last&#x60;   - If &#x60;id&#x60; is not supplied, a new Interval will be created.   - If &#x60;id&#x60; is supplied, existing Interval will be updated. This interval&#39;s start time can be modified using &#x60;start_time&#x60; field.  To update a specific interval supply the &#x60;id&#x60; of that interval.  If the interval exists with all the same parameters nothing is done.  To update the most recent Interval of a given &#x60;type&#x60; on a &#x60;line&#x60; one may use &#x60;match: last&#x60; and omit &#x60;id&#x60;  For &#x60;RUN&#x60; type: if &#x60;product&#x60; and/or &#x60;product_mapping&#x60; does not exist a new one will be created. Further a &#x60;target&#x60; may be set by adding a &#x60;target&#x60; to the metadata field. The &#x60;line&#x60; and &#x60;product&#x60; for this target will be the same as the interval.  Please see examples for more specific information. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <returns>List&lt;Interval&gt;</returns>
        public List<Interval> SetInterval(Interval interval)
        {
            Oden.Client.ApiResponse<List<Interval>> localVarResponse = SetIntervalWithHttpInfo(interval);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update an interval Create or update an Interval.  Must include &#x60;line&#x60; and &#x60;type&#x60;. &#x60;match&#x60; must be omitted, &#x60;unique&#x60; or &#x60;last&#x60;   - If &#x60;id&#x60; is not supplied, a new Interval will be created.   - If &#x60;id&#x60; is supplied, existing Interval will be updated. This interval&#39;s start time can be modified using &#x60;start_time&#x60; field.  To update a specific interval supply the &#x60;id&#x60; of that interval.  If the interval exists with all the same parameters nothing is done.  To update the most recent Interval of a given &#x60;type&#x60; on a &#x60;line&#x60; one may use &#x60;match: last&#x60; and omit &#x60;id&#x60;  For &#x60;RUN&#x60; type: if &#x60;product&#x60; and/or &#x60;product_mapping&#x60; does not exist a new one will be created. Further a &#x60;target&#x60; may be set by adding a &#x60;target&#x60; to the metadata field. The &#x60;line&#x60; and &#x60;product&#x60; for this target will be the same as the interval.  Please see examples for more specific information. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <returns>ApiResponse of List&lt;Interval&gt;</returns>
        public Oden.Client.ApiResponse<List<Interval>> SetIntervalWithHttpInfo(Interval interval)
        {
            // verify the required parameter 'interval' is set
            if (interval == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'interval' when calling IntervalsApi->SetInterval");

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

            localVarRequestOptions.Data = interval;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<Interval>>("/v2/interval/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetInterval", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update an interval Create or update an Interval.  Must include &#x60;line&#x60; and &#x60;type&#x60;. &#x60;match&#x60; must be omitted, &#x60;unique&#x60; or &#x60;last&#x60;   - If &#x60;id&#x60; is not supplied, a new Interval will be created.   - If &#x60;id&#x60; is supplied, existing Interval will be updated. This interval&#39;s start time can be modified using &#x60;start_time&#x60; field.  To update a specific interval supply the &#x60;id&#x60; of that interval.  If the interval exists with all the same parameters nothing is done.  To update the most recent Interval of a given &#x60;type&#x60; on a &#x60;line&#x60; one may use &#x60;match: last&#x60; and omit &#x60;id&#x60;  For &#x60;RUN&#x60; type: if &#x60;product&#x60; and/or &#x60;product_mapping&#x60; does not exist a new one will be created. Further a &#x60;target&#x60; may be set by adding a &#x60;target&#x60; to the metadata field. The &#x60;line&#x60; and &#x60;product&#x60; for this target will be the same as the interval.  Please see examples for more specific information. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Interval&gt;</returns>
        public async System.Threading.Tasks.Task<List<Interval>> SetIntervalAsync(Interval interval, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<Interval>> localVarResponse = await SetIntervalWithHttpInfoAsync(interval, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update an interval Create or update an Interval.  Must include &#x60;line&#x60; and &#x60;type&#x60;. &#x60;match&#x60; must be omitted, &#x60;unique&#x60; or &#x60;last&#x60;   - If &#x60;id&#x60; is not supplied, a new Interval will be created.   - If &#x60;id&#x60; is supplied, existing Interval will be updated. This interval&#39;s start time can be modified using &#x60;start_time&#x60; field.  To update a specific interval supply the &#x60;id&#x60; of that interval.  If the interval exists with all the same parameters nothing is done.  To update the most recent Interval of a given &#x60;type&#x60; on a &#x60;line&#x60; one may use &#x60;match: last&#x60; and omit &#x60;id&#x60;  For &#x60;RUN&#x60; type: if &#x60;product&#x60; and/or &#x60;product_mapping&#x60; does not exist a new one will be created. Further a &#x60;target&#x60; may be set by adding a &#x60;target&#x60; to the metadata field. The &#x60;line&#x60; and &#x60;product&#x60; for this target will be the same as the interval.  Please see examples for more specific information. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Interval&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<Interval>>> SetIntervalWithHttpInfoAsync(Interval interval, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'interval' is set
            if (interval == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'interval' when calling IntervalsApi->SetInterval");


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

            localVarRequestOptions.Data = interval;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Interval>>("/v2/interval/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetInterval", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a custom interval type **Create** (no &#x60;id&#x60; in the body): send &#x60;name&#x60; (required) and optional &#x60;metadata_schema&#x60; / &#x60;tags&#x60;.  **Update** (with &#x60;id&#x60;): send the interval type’s &#x60;id&#x60; and optional &#x60;metadata_schema&#x60; / &#x60;tags&#x60; only. Do not send &#x60;name&#x60; for updates; including &#x60;name&#x60; returns 400. Renames are not supported.  **Patch (update only)**: &#x60;metadata_schema&#x60; — if the key is missing, the existing value is kept; if present, it replaces. &#x60;tags&#x60; — if the key is missing, tags are unchanged; &#x60;null&#x60; leaves tags unchanged; &#x60;[]&#x60; clears tags; a non-empty array replaces.  **Built-in types (RUN, BATCH, STATE) cannot be created, set, or deleted.** 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalTypeSet"></param>
        /// <returns>IntervalType</returns>
        public IntervalType SetIntervalType(IntervalTypeSet intervalTypeSet)
        {
            Oden.Client.ApiResponse<IntervalType> localVarResponse = SetIntervalTypeWithHttpInfo(intervalTypeSet);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a custom interval type **Create** (no &#x60;id&#x60; in the body): send &#x60;name&#x60; (required) and optional &#x60;metadata_schema&#x60; / &#x60;tags&#x60;.  **Update** (with &#x60;id&#x60;): send the interval type’s &#x60;id&#x60; and optional &#x60;metadata_schema&#x60; / &#x60;tags&#x60; only. Do not send &#x60;name&#x60; for updates; including &#x60;name&#x60; returns 400. Renames are not supported.  **Patch (update only)**: &#x60;metadata_schema&#x60; — if the key is missing, the existing value is kept; if present, it replaces. &#x60;tags&#x60; — if the key is missing, tags are unchanged; &#x60;null&#x60; leaves tags unchanged; &#x60;[]&#x60; clears tags; a non-empty array replaces.  **Built-in types (RUN, BATCH, STATE) cannot be created, set, or deleted.** 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalTypeSet"></param>
        /// <returns>ApiResponse of IntervalType</returns>
        public Oden.Client.ApiResponse<IntervalType> SetIntervalTypeWithHttpInfo(IntervalTypeSet intervalTypeSet)
        {
            // verify the required parameter 'intervalTypeSet' is set
            if (intervalTypeSet == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'intervalTypeSet' when calling IntervalsApi->SetIntervalType");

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

            localVarRequestOptions.Data = intervalTypeSet;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<IntervalType>("/v2/interval_type/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetIntervalType", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a custom interval type **Create** (no &#x60;id&#x60; in the body): send &#x60;name&#x60; (required) and optional &#x60;metadata_schema&#x60; / &#x60;tags&#x60;.  **Update** (with &#x60;id&#x60;): send the interval type’s &#x60;id&#x60; and optional &#x60;metadata_schema&#x60; / &#x60;tags&#x60; only. Do not send &#x60;name&#x60; for updates; including &#x60;name&#x60; returns 400. Renames are not supported.  **Patch (update only)**: &#x60;metadata_schema&#x60; — if the key is missing, the existing value is kept; if present, it replaces. &#x60;tags&#x60; — if the key is missing, tags are unchanged; &#x60;null&#x60; leaves tags unchanged; &#x60;[]&#x60; clears tags; a non-empty array replaces.  **Built-in types (RUN, BATCH, STATE) cannot be created, set, or deleted.** 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalTypeSet"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of IntervalType</returns>
        public async System.Threading.Tasks.Task<IntervalType> SetIntervalTypeAsync(IntervalTypeSet intervalTypeSet, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<IntervalType> localVarResponse = await SetIntervalTypeWithHttpInfoAsync(intervalTypeSet, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a custom interval type **Create** (no &#x60;id&#x60; in the body): send &#x60;name&#x60; (required) and optional &#x60;metadata_schema&#x60; / &#x60;tags&#x60;.  **Update** (with &#x60;id&#x60;): send the interval type’s &#x60;id&#x60; and optional &#x60;metadata_schema&#x60; / &#x60;tags&#x60; only. Do not send &#x60;name&#x60; for updates; including &#x60;name&#x60; returns 400. Renames are not supported.  **Patch (update only)**: &#x60;metadata_schema&#x60; — if the key is missing, the existing value is kept; if present, it replaces. &#x60;tags&#x60; — if the key is missing, tags are unchanged; &#x60;null&#x60; leaves tags unchanged; &#x60;[]&#x60; clears tags; a non-empty array replaces.  **Built-in types (RUN, BATCH, STATE) cannot be created, set, or deleted.** 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="intervalTypeSet"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (IntervalType)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<IntervalType>> SetIntervalTypeWithHttpInfoAsync(IntervalTypeSet intervalTypeSet, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'intervalTypeSet' is set
            if (intervalTypeSet == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'intervalTypeSet' when calling IntervalsApi->SetIntervalType");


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

            localVarRequestOptions.Data = intervalTypeSet;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<IntervalType>("/v2/interval_type/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetIntervalType", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Set per-line workflows of a custom interval type Set the workflow of one custom interval type on one or more lines. &#x60;interval_type&#x60; (id or name) and &#x60;workflows&#x60; (at least one &#x60;{line, workflow_type}&#x60; entry) are required.  &#x60;workflow_type&#x60; is the desired state on that line: - &#x60;AUTO&#x60;: intervals of this type are generated automatically (from a mapped metric; see   &#x60;set_metric_interval_type_mapping&#x60;). - &#x60;MANUAL&#x60;: intervals are entered by operators. - &#x60;OFF&#x60;: the type is disabled on the line but its workflow row is kept. - &#x60;NONE&#x60;: remove the workflow from the line entirely.  Idempotent: a line already in the requested state is left untouched. Lines not listed are not changed. A line may appear only once. If the interval type has never been used on a line&#39;s factory, it is registered on that factory first (that requires the type to already be registered on another factory of the organization; types that exist only through &#x60;set_interval_type&#x60; cannot be configured per line yet and return 400). All changes are applied in one transaction.  Built-in interval types (RUN, BATCH, STATE) are rejected. Requires an organization admin and write permission on every listed line. Returns one entry per requested line, in request order, with the resulting workflow (&#x60;NONE&#x60; for removed). 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setIntervalTypeLineWorkflowsRequest"></param>
        /// <returns>List&lt;IntervalTypeLineWorkflow&gt;</returns>
        public List<IntervalTypeLineWorkflow> SetIntervalTypeLineWorkflows(SetIntervalTypeLineWorkflowsRequest setIntervalTypeLineWorkflowsRequest)
        {
            Oden.Client.ApiResponse<List<IntervalTypeLineWorkflow>> localVarResponse = SetIntervalTypeLineWorkflowsWithHttpInfo(setIntervalTypeLineWorkflowsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Set per-line workflows of a custom interval type Set the workflow of one custom interval type on one or more lines. &#x60;interval_type&#x60; (id or name) and &#x60;workflows&#x60; (at least one &#x60;{line, workflow_type}&#x60; entry) are required.  &#x60;workflow_type&#x60; is the desired state on that line: - &#x60;AUTO&#x60;: intervals of this type are generated automatically (from a mapped metric; see   &#x60;set_metric_interval_type_mapping&#x60;). - &#x60;MANUAL&#x60;: intervals are entered by operators. - &#x60;OFF&#x60;: the type is disabled on the line but its workflow row is kept. - &#x60;NONE&#x60;: remove the workflow from the line entirely.  Idempotent: a line already in the requested state is left untouched. Lines not listed are not changed. A line may appear only once. If the interval type has never been used on a line&#39;s factory, it is registered on that factory first (that requires the type to already be registered on another factory of the organization; types that exist only through &#x60;set_interval_type&#x60; cannot be configured per line yet and return 400). All changes are applied in one transaction.  Built-in interval types (RUN, BATCH, STATE) are rejected. Requires an organization admin and write permission on every listed line. Returns one entry per requested line, in request order, with the resulting workflow (&#x60;NONE&#x60; for removed). 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setIntervalTypeLineWorkflowsRequest"></param>
        /// <returns>ApiResponse of List&lt;IntervalTypeLineWorkflow&gt;</returns>
        public Oden.Client.ApiResponse<List<IntervalTypeLineWorkflow>> SetIntervalTypeLineWorkflowsWithHttpInfo(SetIntervalTypeLineWorkflowsRequest setIntervalTypeLineWorkflowsRequest)
        {
            // verify the required parameter 'setIntervalTypeLineWorkflowsRequest' is set
            if (setIntervalTypeLineWorkflowsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setIntervalTypeLineWorkflowsRequest' when calling IntervalsApi->SetIntervalTypeLineWorkflows");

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

            localVarRequestOptions.Data = setIntervalTypeLineWorkflowsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<IntervalTypeLineWorkflow>>("/v2/interval_type_line_workflows/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetIntervalTypeLineWorkflows", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Set per-line workflows of a custom interval type Set the workflow of one custom interval type on one or more lines. &#x60;interval_type&#x60; (id or name) and &#x60;workflows&#x60; (at least one &#x60;{line, workflow_type}&#x60; entry) are required.  &#x60;workflow_type&#x60; is the desired state on that line: - &#x60;AUTO&#x60;: intervals of this type are generated automatically (from a mapped metric; see   &#x60;set_metric_interval_type_mapping&#x60;). - &#x60;MANUAL&#x60;: intervals are entered by operators. - &#x60;OFF&#x60;: the type is disabled on the line but its workflow row is kept. - &#x60;NONE&#x60;: remove the workflow from the line entirely.  Idempotent: a line already in the requested state is left untouched. Lines not listed are not changed. A line may appear only once. If the interval type has never been used on a line&#39;s factory, it is registered on that factory first (that requires the type to already be registered on another factory of the organization; types that exist only through &#x60;set_interval_type&#x60; cannot be configured per line yet and return 400). All changes are applied in one transaction.  Built-in interval types (RUN, BATCH, STATE) are rejected. Requires an organization admin and write permission on every listed line. Returns one entry per requested line, in request order, with the resulting workflow (&#x60;NONE&#x60; for removed). 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setIntervalTypeLineWorkflowsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;IntervalTypeLineWorkflow&gt;</returns>
        public async System.Threading.Tasks.Task<List<IntervalTypeLineWorkflow>> SetIntervalTypeLineWorkflowsAsync(SetIntervalTypeLineWorkflowsRequest setIntervalTypeLineWorkflowsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<IntervalTypeLineWorkflow>> localVarResponse = await SetIntervalTypeLineWorkflowsWithHttpInfoAsync(setIntervalTypeLineWorkflowsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Set per-line workflows of a custom interval type Set the workflow of one custom interval type on one or more lines. &#x60;interval_type&#x60; (id or name) and &#x60;workflows&#x60; (at least one &#x60;{line, workflow_type}&#x60; entry) are required.  &#x60;workflow_type&#x60; is the desired state on that line: - &#x60;AUTO&#x60;: intervals of this type are generated automatically (from a mapped metric; see   &#x60;set_metric_interval_type_mapping&#x60;). - &#x60;MANUAL&#x60;: intervals are entered by operators. - &#x60;OFF&#x60;: the type is disabled on the line but its workflow row is kept. - &#x60;NONE&#x60;: remove the workflow from the line entirely.  Idempotent: a line already in the requested state is left untouched. Lines not listed are not changed. A line may appear only once. If the interval type has never been used on a line&#39;s factory, it is registered on that factory first (that requires the type to already be registered on another factory of the organization; types that exist only through &#x60;set_interval_type&#x60; cannot be configured per line yet and return 400). All changes are applied in one transaction.  Built-in interval types (RUN, BATCH, STATE) are rejected. Requires an organization admin and write permission on every listed line. Returns one entry per requested line, in request order, with the resulting workflow (&#x60;NONE&#x60; for removed). 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setIntervalTypeLineWorkflowsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;IntervalTypeLineWorkflow&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<IntervalTypeLineWorkflow>>> SetIntervalTypeLineWorkflowsWithHttpInfoAsync(SetIntervalTypeLineWorkflowsRequest setIntervalTypeLineWorkflowsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setIntervalTypeLineWorkflowsRequest' is set
            if (setIntervalTypeLineWorkflowsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setIntervalTypeLineWorkflowsRequest' when calling IntervalsApi->SetIntervalTypeLineWorkflows");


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

            localVarRequestOptions.Data = setIntervalTypeLineWorkflowsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<IntervalTypeLineWorkflow>>("/v2/interval_type_line_workflows/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetIntervalTypeLineWorkflows", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Map a metric to a custom interval type Make a metric feed a custom interval type on the metric&#39;s line. &#x60;metric_id&#x60; and &#x60;interval_type&#x60; (id or name) are required. A metric feeds at most one type: mapping it again to a different type replaces the previous mapping, and mapping it to the type it already feeds changes nothing.  Because a mapping only produces intervals when the type&#39;s workflow on the line is &#x60;AUTO&#x60;, this also sets that workflow to &#x60;AUTO&#x60; on the metric&#39;s line (creating it, or switching it from &#x60;MANUAL&#x60;/&#x60;OFF&#x60;). The workflow of a previously mapped type is left as it was. If the type has never been used on the line&#39;s factory it is registered there first (same rule as &#x60;set_interval_type_line_workflows&#x60;). All changes are applied in one transaction.  Built-in interval types (RUN, BATCH, STATE) are rejected. The metric and the interval type must belong to the caller&#39;s organization. Requires an organization admin and write permission on the metric&#39;s line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricIntervalTypeMappingRequest"></param>
        /// <returns>MetricIntervalTypeMapping</returns>
        public MetricIntervalTypeMapping SetMetricIntervalTypeMapping(SetMetricIntervalTypeMappingRequest setMetricIntervalTypeMappingRequest)
        {
            Oden.Client.ApiResponse<MetricIntervalTypeMapping> localVarResponse = SetMetricIntervalTypeMappingWithHttpInfo(setMetricIntervalTypeMappingRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Map a metric to a custom interval type Make a metric feed a custom interval type on the metric&#39;s line. &#x60;metric_id&#x60; and &#x60;interval_type&#x60; (id or name) are required. A metric feeds at most one type: mapping it again to a different type replaces the previous mapping, and mapping it to the type it already feeds changes nothing.  Because a mapping only produces intervals when the type&#39;s workflow on the line is &#x60;AUTO&#x60;, this also sets that workflow to &#x60;AUTO&#x60; on the metric&#39;s line (creating it, or switching it from &#x60;MANUAL&#x60;/&#x60;OFF&#x60;). The workflow of a previously mapped type is left as it was. If the type has never been used on the line&#39;s factory it is registered there first (same rule as &#x60;set_interval_type_line_workflows&#x60;). All changes are applied in one transaction.  Built-in interval types (RUN, BATCH, STATE) are rejected. The metric and the interval type must belong to the caller&#39;s organization. Requires an organization admin and write permission on the metric&#39;s line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricIntervalTypeMappingRequest"></param>
        /// <returns>ApiResponse of MetricIntervalTypeMapping</returns>
        public Oden.Client.ApiResponse<MetricIntervalTypeMapping> SetMetricIntervalTypeMappingWithHttpInfo(SetMetricIntervalTypeMappingRequest setMetricIntervalTypeMappingRequest)
        {
            // verify the required parameter 'setMetricIntervalTypeMappingRequest' is set
            if (setMetricIntervalTypeMappingRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setMetricIntervalTypeMappingRequest' when calling IntervalsApi->SetMetricIntervalTypeMapping");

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

            localVarRequestOptions.Data = setMetricIntervalTypeMappingRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<MetricIntervalTypeMapping>("/v2/metric_interval_type_mapping/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetMetricIntervalTypeMapping", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Map a metric to a custom interval type Make a metric feed a custom interval type on the metric&#39;s line. &#x60;metric_id&#x60; and &#x60;interval_type&#x60; (id or name) are required. A metric feeds at most one type: mapping it again to a different type replaces the previous mapping, and mapping it to the type it already feeds changes nothing.  Because a mapping only produces intervals when the type&#39;s workflow on the line is &#x60;AUTO&#x60;, this also sets that workflow to &#x60;AUTO&#x60; on the metric&#39;s line (creating it, or switching it from &#x60;MANUAL&#x60;/&#x60;OFF&#x60;). The workflow of a previously mapped type is left as it was. If the type has never been used on the line&#39;s factory it is registered there first (same rule as &#x60;set_interval_type_line_workflows&#x60;). All changes are applied in one transaction.  Built-in interval types (RUN, BATCH, STATE) are rejected. The metric and the interval type must belong to the caller&#39;s organization. Requires an organization admin and write permission on the metric&#39;s line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricIntervalTypeMappingRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of MetricIntervalTypeMapping</returns>
        public async System.Threading.Tasks.Task<MetricIntervalTypeMapping> SetMetricIntervalTypeMappingAsync(SetMetricIntervalTypeMappingRequest setMetricIntervalTypeMappingRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<MetricIntervalTypeMapping> localVarResponse = await SetMetricIntervalTypeMappingWithHttpInfoAsync(setMetricIntervalTypeMappingRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Map a metric to a custom interval type Make a metric feed a custom interval type on the metric&#39;s line. &#x60;metric_id&#x60; and &#x60;interval_type&#x60; (id or name) are required. A metric feeds at most one type: mapping it again to a different type replaces the previous mapping, and mapping it to the type it already feeds changes nothing.  Because a mapping only produces intervals when the type&#39;s workflow on the line is &#x60;AUTO&#x60;, this also sets that workflow to &#x60;AUTO&#x60; on the metric&#39;s line (creating it, or switching it from &#x60;MANUAL&#x60;/&#x60;OFF&#x60;). The workflow of a previously mapped type is left as it was. If the type has never been used on the line&#39;s factory it is registered there first (same rule as &#x60;set_interval_type_line_workflows&#x60;). All changes are applied in one transaction.  Built-in interval types (RUN, BATCH, STATE) are rejected. The metric and the interval type must belong to the caller&#39;s organization. Requires an organization admin and write permission on the metric&#39;s line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setMetricIntervalTypeMappingRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (MetricIntervalTypeMapping)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<MetricIntervalTypeMapping>> SetMetricIntervalTypeMappingWithHttpInfoAsync(SetMetricIntervalTypeMappingRequest setMetricIntervalTypeMappingRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setMetricIntervalTypeMappingRequest' is set
            if (setMetricIntervalTypeMappingRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setMetricIntervalTypeMappingRequest' when calling IntervalsApi->SetMetricIntervalTypeMapping");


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

            localVarRequestOptions.Data = setMetricIntervalTypeMappingRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<MetricIntervalTypeMapping>("/v2/metric_interval_type_mapping/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetMetricIntervalTypeMapping", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update an interval Update an existing Interval. This endpoint only updates intervals and will not create new ones.  Must include &#x60;line&#x60;, &#x60;type&#x60;, and &#x60;id&#x60;. The &#x60;id&#x60; must reference an existing interval.  This interval&#39;s properties can be modified using the following fields: - &#x60;name&#x60;: Update the interval name - &#x60;start_time&#x60;: Modify the start time - &#x60;end_time&#x60;: Modify the end time - &#x60;metadata&#x60;: Update metadata (product, target, category, reason, etc.)  If the interval does not exist, a 404 error will be returned.  **Note:** The &#x60;id&#x60; must be obtained from either: - The response when creating an interval via &#x60;/v2/interval/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60; 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <returns>List&lt;Interval&gt;</returns>
        public List<Interval> UpdateInterval(Interval interval)
        {
            Oden.Client.ApiResponse<List<Interval>> localVarResponse = UpdateIntervalWithHttpInfo(interval);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update an interval Update an existing Interval. This endpoint only updates intervals and will not create new ones.  Must include &#x60;line&#x60;, &#x60;type&#x60;, and &#x60;id&#x60;. The &#x60;id&#x60; must reference an existing interval.  This interval&#39;s properties can be modified using the following fields: - &#x60;name&#x60;: Update the interval name - &#x60;start_time&#x60;: Modify the start time - &#x60;end_time&#x60;: Modify the end time - &#x60;metadata&#x60;: Update metadata (product, target, category, reason, etc.)  If the interval does not exist, a 404 error will be returned.  **Note:** The &#x60;id&#x60; must be obtained from either: - The response when creating an interval via &#x60;/v2/interval/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60; 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <returns>ApiResponse of List&lt;Interval&gt;</returns>
        public Oden.Client.ApiResponse<List<Interval>> UpdateIntervalWithHttpInfo(Interval interval)
        {
            // verify the required parameter 'interval' is set
            if (interval == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'interval' when calling IntervalsApi->UpdateInterval");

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

            localVarRequestOptions.Data = interval;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<Interval>>("/v2/interval/update", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateInterval", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Update an interval Update an existing Interval. This endpoint only updates intervals and will not create new ones.  Must include &#x60;line&#x60;, &#x60;type&#x60;, and &#x60;id&#x60;. The &#x60;id&#x60; must reference an existing interval.  This interval&#39;s properties can be modified using the following fields: - &#x60;name&#x60;: Update the interval name - &#x60;start_time&#x60;: Modify the start time - &#x60;end_time&#x60;: Modify the end time - &#x60;metadata&#x60;: Update metadata (product, target, category, reason, etc.)  If the interval does not exist, a 404 error will be returned.  **Note:** The &#x60;id&#x60; must be obtained from either: - The response when creating an interval via &#x60;/v2/interval/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60; 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Interval&gt;</returns>
        public async System.Threading.Tasks.Task<List<Interval>> UpdateIntervalAsync(Interval interval, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<Interval>> localVarResponse = await UpdateIntervalWithHttpInfoAsync(interval, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Update an interval Update an existing Interval. This endpoint only updates intervals and will not create new ones.  Must include &#x60;line&#x60;, &#x60;type&#x60;, and &#x60;id&#x60;. The &#x60;id&#x60; must reference an existing interval.  This interval&#39;s properties can be modified using the following fields: - &#x60;name&#x60;: Update the interval name - &#x60;start_time&#x60;: Modify the start time - &#x60;end_time&#x60;: Modify the end time - &#x60;metadata&#x60;: Update metadata (product, target, category, reason, etc.)  If the interval does not exist, a 404 error will be returned.  **Note:** The &#x60;id&#x60; must be obtained from either: - The response when creating an interval via &#x60;/v2/interval/set&#x60; - Searching for intervals via &#x60;/v2/interval/search&#x60; 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="interval"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Interval&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<Interval>>> UpdateIntervalWithHttpInfoAsync(Interval interval, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'interval' is set
            if (interval == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'interval' when calling IntervalsApi->UpdateInterval");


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

            localVarRequestOptions.Data = interval;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Interval>>("/v2/interval/update", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateInterval", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
