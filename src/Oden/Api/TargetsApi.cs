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
    public interface ITargetsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Create or update many metric targets at once
        /// </summary>
        /// <remarks>
        /// Create or update up to 500 Targets in one request. Each item in &#x60;targets&#x60; takes the same fields as &#x60;target/set&#x60; (&#x60;line&#x60;, &#x60;metric_group&#x60;, &#x60;product&#x60;, &#x60;target_value&#x60;, &#x60;lsl&#x60;, &#x60;usl&#x60;, all required), and an existing target for the same line, metric group, and product is updated in place.  The request is **all-or-nothing**: every item is resolved and checked before anything is written, and the writes run in one transaction. If any item is invalid, refers to something that does not exist, or is on a line the caller cannot write, the request fails with that item&#39;s error, the error message names the item&#39;s index, and no target is changed.  Unlike &#x60;target/set&#x60;, this endpoint never creates products: every &#x60;product&#x60; must already exist. A product that is not yet mapped to the item&#39;s line is mapped to it as a side effect of setting the target.  Requires an organization admin with write access to every line in the request. Each item&#39;s metric group and product must belong to the same organization as its line.  The response lists the resulting targets in request order. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="bulkSetTargetsRequest"></param>
        /// <returns>List&lt;Target&gt;</returns>
        List<Target> BulkSetTargets(BulkSetTargetsRequest bulkSetTargetsRequest);

        /// <summary>
        /// Create or update many metric targets at once
        /// </summary>
        /// <remarks>
        /// Create or update up to 500 Targets in one request. Each item in &#x60;targets&#x60; takes the same fields as &#x60;target/set&#x60; (&#x60;line&#x60;, &#x60;metric_group&#x60;, &#x60;product&#x60;, &#x60;target_value&#x60;, &#x60;lsl&#x60;, &#x60;usl&#x60;, all required), and an existing target for the same line, metric group, and product is updated in place.  The request is **all-or-nothing**: every item is resolved and checked before anything is written, and the writes run in one transaction. If any item is invalid, refers to something that does not exist, or is on a line the caller cannot write, the request fails with that item&#39;s error, the error message names the item&#39;s index, and no target is changed.  Unlike &#x60;target/set&#x60;, this endpoint never creates products: every &#x60;product&#x60; must already exist. A product that is not yet mapped to the item&#39;s line is mapped to it as a side effect of setting the target.  Requires an organization admin with write access to every line in the request. Each item&#39;s metric group and product must belong to the same organization as its line.  The response lists the resulting targets in request order. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="bulkSetTargetsRequest"></param>
        /// <returns>ApiResponse of List&lt;Target&gt;</returns>
        ApiResponse<List<Target>> BulkSetTargetsWithHttpInfo(BulkSetTargetsRequest bulkSetTargetsRequest);
        /// <summary>
        /// Delete a metric target
        /// </summary>
        /// <remarks>
        /// Delete the Target for one &#x60;line&#x60;, &#x60;metric_group&#x60;, and &#x60;product&#x60;. All three are required, and each may be identified the same way as in &#x60;target/set&#x60; (any unique identifier from its &#x60;search&#x60; endpoint). &#x60;target_value&#x60;, &#x60;lsl&#x60;, &#x60;usl&#x60;, and &#x60;match&#x60; are ignored.  - The product, its mapping to the line, and the metric group are not changed. - Fails with 404 if any of the three does not exist in the line&#39;s organization, or if no target is set   for that combination. Deleting an already-deleted target therefore returns 404.  Requires an organization admin with write access to the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <returns>Target</returns>
        Target DeleteTarget(Target target);

        /// <summary>
        /// Delete a metric target
        /// </summary>
        /// <remarks>
        /// Delete the Target for one &#x60;line&#x60;, &#x60;metric_group&#x60;, and &#x60;product&#x60;. All three are required, and each may be identified the same way as in &#x60;target/set&#x60; (any unique identifier from its &#x60;search&#x60; endpoint). &#x60;target_value&#x60;, &#x60;lsl&#x60;, &#x60;usl&#x60;, and &#x60;match&#x60; are ignored.  - The product, its mapping to the line, and the metric group are not changed. - Fails with 404 if any of the three does not exist in the line&#39;s organization, or if no target is set   for that combination. Deleting an already-deleted target therefore returns 404.  Requires an organization admin with write access to the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <returns>ApiResponse of Target</returns>
        ApiResponse<Target> DeleteTargetWithHttpInfo(Target target);
        /// <summary>
        /// Search metric targets
        /// </summary>
        /// <remarks>
        /// Search for a Target by &#x60;line&#x60;, &#x60;metric_group&#x60;, and &#x60;product&#x60;. For each of these inputs, any of their unique indentifiers (as described in their &#x60;search&#x60; endpoint) may be used. See examples. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <returns>List&lt;Target&gt;</returns>
        List<Target> SearchTargets(Target target);

        /// <summary>
        /// Search metric targets
        /// </summary>
        /// <remarks>
        /// Search for a Target by &#x60;line&#x60;, &#x60;metric_group&#x60;, and &#x60;product&#x60;. For each of these inputs, any of their unique indentifiers (as described in their &#x60;search&#x60; endpoint) may be used. See examples. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <returns>ApiResponse of List&lt;Target&gt;</returns>
        ApiResponse<List<Target>> SearchTargetsWithHttpInfo(Target target);
        /// <summary>
        /// Create or update a line&#39;s performance (rate) target for a product
        /// </summary>
        /// <remarks>
        /// Create or update the Target for a product on the metric group a line uses for performance (its rate metric, the metric group labelled &#x60;performance&#x60; with the highest priority on that line). Use this when you know the target rate but not which metric group the line uses for it; otherwise use &#x60;target/set&#x60;.  - &#x60;line&#x60;, &#x60;product&#x60;, and &#x60;target_value&#x60; are required. - &#x60;lsl&#x60; defaults to 90% of &#x60;target_value&#x60; and &#x60;usl&#x60; to 110% of it. After defaults are applied,   &#x60;lsl &lt;&#x3D; target_value &lt;&#x3D; usl&#x60; must hold (so a negative &#x60;target_value&#x60; needs explicit limits). - The product must already exist. A product that is not yet mapped to the line is mapped to it as a   side effect. - Fails with 404 if the line has no performance metric group. - Setting the same values again changes nothing.  Requires an organization admin with write access to the line. The product must belong to the line&#39;s organization. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setPerformanceTargetRequest"></param>
        /// <returns>Target</returns>
        Target SetPerformanceTarget(SetPerformanceTargetRequest setPerformanceTargetRequest);

        /// <summary>
        /// Create or update a line&#39;s performance (rate) target for a product
        /// </summary>
        /// <remarks>
        /// Create or update the Target for a product on the metric group a line uses for performance (its rate metric, the metric group labelled &#x60;performance&#x60; with the highest priority on that line). Use this when you know the target rate but not which metric group the line uses for it; otherwise use &#x60;target/set&#x60;.  - &#x60;line&#x60;, &#x60;product&#x60;, and &#x60;target_value&#x60; are required. - &#x60;lsl&#x60; defaults to 90% of &#x60;target_value&#x60; and &#x60;usl&#x60; to 110% of it. After defaults are applied,   &#x60;lsl &lt;&#x3D; target_value &lt;&#x3D; usl&#x60; must hold (so a negative &#x60;target_value&#x60; needs explicit limits). - The product must already exist. A product that is not yet mapped to the line is mapped to it as a   side effect. - Fails with 404 if the line has no performance metric group. - Setting the same values again changes nothing.  Requires an organization admin with write access to the line. The product must belong to the line&#39;s organization. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setPerformanceTargetRequest"></param>
        /// <returns>ApiResponse of Target</returns>
        ApiResponse<Target> SetPerformanceTargetWithHttpInfo(SetPerformanceTargetRequest setPerformanceTargetRequest);
        /// <summary>
        /// Create or update a metric target
        /// </summary>
        /// <remarks>
        /// Create or update a Target.  First the endpoint will search for a Target by &#x60;metric_group&#x60;, &#x60;product&#x60;, and &#x60;line&#x60;: - If the target does not exist a new target is created. - If the product or its mapping to the given line does not exist, they will be created. - If a target exists but with different parameters, it will be updated. - If the target exists with all the same parameters nothing is done.  &#x60;line&#x60;, &#x60;metric_group&#x60;, &#x60;product&#x60;, &#x60;target_value&#x60;, &#x60;lsl&#x60;, and &#x60;usl&#x60; are all required.  Requires an organization admin with write access to the line. The line, metric group, and product must all belong to the line&#39;s organization (the caller&#39;s organization unless the caller is an Oden admin). The product and mapping that may be created are created in that organization, on that line only. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <returns>Target</returns>
        Target SetTarget(Target target);

        /// <summary>
        /// Create or update a metric target
        /// </summary>
        /// <remarks>
        /// Create or update a Target.  First the endpoint will search for a Target by &#x60;metric_group&#x60;, &#x60;product&#x60;, and &#x60;line&#x60;: - If the target does not exist a new target is created. - If the product or its mapping to the given line does not exist, they will be created. - If a target exists but with different parameters, it will be updated. - If the target exists with all the same parameters nothing is done.  &#x60;line&#x60;, &#x60;metric_group&#x60;, &#x60;product&#x60;, &#x60;target_value&#x60;, &#x60;lsl&#x60;, and &#x60;usl&#x60; are all required.  Requires an organization admin with write access to the line. The line, metric group, and product must all belong to the line&#39;s organization (the caller&#39;s organization unless the caller is an Oden admin). The product and mapping that may be created are created in that organization, on that line only. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <returns>ApiResponse of Target</returns>
        ApiResponse<Target> SetTargetWithHttpInfo(Target target);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface ITargetsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Create or update many metric targets at once
        /// </summary>
        /// <remarks>
        /// Create or update up to 500 Targets in one request. Each item in &#x60;targets&#x60; takes the same fields as &#x60;target/set&#x60; (&#x60;line&#x60;, &#x60;metric_group&#x60;, &#x60;product&#x60;, &#x60;target_value&#x60;, &#x60;lsl&#x60;, &#x60;usl&#x60;, all required), and an existing target for the same line, metric group, and product is updated in place.  The request is **all-or-nothing**: every item is resolved and checked before anything is written, and the writes run in one transaction. If any item is invalid, refers to something that does not exist, or is on a line the caller cannot write, the request fails with that item&#39;s error, the error message names the item&#39;s index, and no target is changed.  Unlike &#x60;target/set&#x60;, this endpoint never creates products: every &#x60;product&#x60; must already exist. A product that is not yet mapped to the item&#39;s line is mapped to it as a side effect of setting the target.  Requires an organization admin with write access to every line in the request. Each item&#39;s metric group and product must belong to the same organization as its line.  The response lists the resulting targets in request order. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="bulkSetTargetsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Target&gt;</returns>
        System.Threading.Tasks.Task<List<Target>> BulkSetTargetsAsync(BulkSetTargetsRequest bulkSetTargetsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update many metric targets at once
        /// </summary>
        /// <remarks>
        /// Create or update up to 500 Targets in one request. Each item in &#x60;targets&#x60; takes the same fields as &#x60;target/set&#x60; (&#x60;line&#x60;, &#x60;metric_group&#x60;, &#x60;product&#x60;, &#x60;target_value&#x60;, &#x60;lsl&#x60;, &#x60;usl&#x60;, all required), and an existing target for the same line, metric group, and product is updated in place.  The request is **all-or-nothing**: every item is resolved and checked before anything is written, and the writes run in one transaction. If any item is invalid, refers to something that does not exist, or is on a line the caller cannot write, the request fails with that item&#39;s error, the error message names the item&#39;s index, and no target is changed.  Unlike &#x60;target/set&#x60;, this endpoint never creates products: every &#x60;product&#x60; must already exist. A product that is not yet mapped to the item&#39;s line is mapped to it as a side effect of setting the target.  Requires an organization admin with write access to every line in the request. Each item&#39;s metric group and product must belong to the same organization as its line.  The response lists the resulting targets in request order. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="bulkSetTargetsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Target&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Target>>> BulkSetTargetsWithHttpInfoAsync(BulkSetTargetsRequest bulkSetTargetsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a metric target
        /// </summary>
        /// <remarks>
        /// Delete the Target for one &#x60;line&#x60;, &#x60;metric_group&#x60;, and &#x60;product&#x60;. All three are required, and each may be identified the same way as in &#x60;target/set&#x60; (any unique identifier from its &#x60;search&#x60; endpoint). &#x60;target_value&#x60;, &#x60;lsl&#x60;, &#x60;usl&#x60;, and &#x60;match&#x60; are ignored.  - The product, its mapping to the line, and the metric group are not changed. - Fails with 404 if any of the three does not exist in the line&#39;s organization, or if no target is set   for that combination. Deleting an already-deleted target therefore returns 404.  Requires an organization admin with write access to the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Target</returns>
        System.Threading.Tasks.Task<Target> DeleteTargetAsync(Target target, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a metric target
        /// </summary>
        /// <remarks>
        /// Delete the Target for one &#x60;line&#x60;, &#x60;metric_group&#x60;, and &#x60;product&#x60;. All three are required, and each may be identified the same way as in &#x60;target/set&#x60; (any unique identifier from its &#x60;search&#x60; endpoint). &#x60;target_value&#x60;, &#x60;lsl&#x60;, &#x60;usl&#x60;, and &#x60;match&#x60; are ignored.  - The product, its mapping to the line, and the metric group are not changed. - Fails with 404 if any of the three does not exist in the line&#39;s organization, or if no target is set   for that combination. Deleting an already-deleted target therefore returns 404.  Requires an organization admin with write access to the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Target)</returns>
        System.Threading.Tasks.Task<ApiResponse<Target>> DeleteTargetWithHttpInfoAsync(Target target, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search metric targets
        /// </summary>
        /// <remarks>
        /// Search for a Target by &#x60;line&#x60;, &#x60;metric_group&#x60;, and &#x60;product&#x60;. For each of these inputs, any of their unique indentifiers (as described in their &#x60;search&#x60; endpoint) may be used. See examples. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Target&gt;</returns>
        System.Threading.Tasks.Task<List<Target>> SearchTargetsAsync(Target target, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search metric targets
        /// </summary>
        /// <remarks>
        /// Search for a Target by &#x60;line&#x60;, &#x60;metric_group&#x60;, and &#x60;product&#x60;. For each of these inputs, any of their unique indentifiers (as described in their &#x60;search&#x60; endpoint) may be used. See examples. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Target&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Target>>> SearchTargetsWithHttpInfoAsync(Target target, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update a line&#39;s performance (rate) target for a product
        /// </summary>
        /// <remarks>
        /// Create or update the Target for a product on the metric group a line uses for performance (its rate metric, the metric group labelled &#x60;performance&#x60; with the highest priority on that line). Use this when you know the target rate but not which metric group the line uses for it; otherwise use &#x60;target/set&#x60;.  - &#x60;line&#x60;, &#x60;product&#x60;, and &#x60;target_value&#x60; are required. - &#x60;lsl&#x60; defaults to 90% of &#x60;target_value&#x60; and &#x60;usl&#x60; to 110% of it. After defaults are applied,   &#x60;lsl &lt;&#x3D; target_value &lt;&#x3D; usl&#x60; must hold (so a negative &#x60;target_value&#x60; needs explicit limits). - The product must already exist. A product that is not yet mapped to the line is mapped to it as a   side effect. - Fails with 404 if the line has no performance metric group. - Setting the same values again changes nothing.  Requires an organization admin with write access to the line. The product must belong to the line&#39;s organization. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setPerformanceTargetRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Target</returns>
        System.Threading.Tasks.Task<Target> SetPerformanceTargetAsync(SetPerformanceTargetRequest setPerformanceTargetRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update a line&#39;s performance (rate) target for a product
        /// </summary>
        /// <remarks>
        /// Create or update the Target for a product on the metric group a line uses for performance (its rate metric, the metric group labelled &#x60;performance&#x60; with the highest priority on that line). Use this when you know the target rate but not which metric group the line uses for it; otherwise use &#x60;target/set&#x60;.  - &#x60;line&#x60;, &#x60;product&#x60;, and &#x60;target_value&#x60; are required. - &#x60;lsl&#x60; defaults to 90% of &#x60;target_value&#x60; and &#x60;usl&#x60; to 110% of it. After defaults are applied,   &#x60;lsl &lt;&#x3D; target_value &lt;&#x3D; usl&#x60; must hold (so a negative &#x60;target_value&#x60; needs explicit limits). - The product must already exist. A product that is not yet mapped to the line is mapped to it as a   side effect. - Fails with 404 if the line has no performance metric group. - Setting the same values again changes nothing.  Requires an organization admin with write access to the line. The product must belong to the line&#39;s organization. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setPerformanceTargetRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Target)</returns>
        System.Threading.Tasks.Task<ApiResponse<Target>> SetPerformanceTargetWithHttpInfoAsync(SetPerformanceTargetRequest setPerformanceTargetRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update a metric target
        /// </summary>
        /// <remarks>
        /// Create or update a Target.  First the endpoint will search for a Target by &#x60;metric_group&#x60;, &#x60;product&#x60;, and &#x60;line&#x60;: - If the target does not exist a new target is created. - If the product or its mapping to the given line does not exist, they will be created. - If a target exists but with different parameters, it will be updated. - If the target exists with all the same parameters nothing is done.  &#x60;line&#x60;, &#x60;metric_group&#x60;, &#x60;product&#x60;, &#x60;target_value&#x60;, &#x60;lsl&#x60;, and &#x60;usl&#x60; are all required.  Requires an organization admin with write access to the line. The line, metric group, and product must all belong to the line&#39;s organization (the caller&#39;s organization unless the caller is an Oden admin). The product and mapping that may be created are created in that organization, on that line only. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Target</returns>
        System.Threading.Tasks.Task<Target> SetTargetAsync(Target target, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update a metric target
        /// </summary>
        /// <remarks>
        /// Create or update a Target.  First the endpoint will search for a Target by &#x60;metric_group&#x60;, &#x60;product&#x60;, and &#x60;line&#x60;: - If the target does not exist a new target is created. - If the product or its mapping to the given line does not exist, they will be created. - If a target exists but with different parameters, it will be updated. - If the target exists with all the same parameters nothing is done.  &#x60;line&#x60;, &#x60;metric_group&#x60;, &#x60;product&#x60;, &#x60;target_value&#x60;, &#x60;lsl&#x60;, and &#x60;usl&#x60; are all required.  Requires an organization admin with write access to the line. The line, metric group, and product must all belong to the line&#39;s organization (the caller&#39;s organization unless the caller is an Oden admin). The product and mapping that may be created are created in that organization, on that line only. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Target)</returns>
        System.Threading.Tasks.Task<ApiResponse<Target>> SetTargetWithHttpInfoAsync(Target target, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface ITargetsApi : ITargetsApiSync, ITargetsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class TargetsApi : IDisposable, ITargetsApi
    {
        private Oden.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="TargetsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public TargetsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TargetsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public TargetsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="TargetsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public TargetsApi(Oden.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="TargetsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public TargetsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TargetsApi"/> class.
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
        public TargetsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="TargetsApi"/> class using Configuration object.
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
        public TargetsApi(HttpClient client, Oden.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="TargetsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public TargetsApi(Oden.Client.ISynchronousClient client, Oden.Client.IAsynchronousClient asyncClient, Oden.Client.IReadableConfiguration configuration)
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
        /// Create or update many metric targets at once Create or update up to 500 Targets in one request. Each item in &#x60;targets&#x60; takes the same fields as &#x60;target/set&#x60; (&#x60;line&#x60;, &#x60;metric_group&#x60;, &#x60;product&#x60;, &#x60;target_value&#x60;, &#x60;lsl&#x60;, &#x60;usl&#x60;, all required), and an existing target for the same line, metric group, and product is updated in place.  The request is **all-or-nothing**: every item is resolved and checked before anything is written, and the writes run in one transaction. If any item is invalid, refers to something that does not exist, or is on a line the caller cannot write, the request fails with that item&#39;s error, the error message names the item&#39;s index, and no target is changed.  Unlike &#x60;target/set&#x60;, this endpoint never creates products: every &#x60;product&#x60; must already exist. A product that is not yet mapped to the item&#39;s line is mapped to it as a side effect of setting the target.  Requires an organization admin with write access to every line in the request. Each item&#39;s metric group and product must belong to the same organization as its line.  The response lists the resulting targets in request order. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="bulkSetTargetsRequest"></param>
        /// <returns>List&lt;Target&gt;</returns>
        public List<Target> BulkSetTargets(BulkSetTargetsRequest bulkSetTargetsRequest)
        {
            Oden.Client.ApiResponse<List<Target>> localVarResponse = BulkSetTargetsWithHttpInfo(bulkSetTargetsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update many metric targets at once Create or update up to 500 Targets in one request. Each item in &#x60;targets&#x60; takes the same fields as &#x60;target/set&#x60; (&#x60;line&#x60;, &#x60;metric_group&#x60;, &#x60;product&#x60;, &#x60;target_value&#x60;, &#x60;lsl&#x60;, &#x60;usl&#x60;, all required), and an existing target for the same line, metric group, and product is updated in place.  The request is **all-or-nothing**: every item is resolved and checked before anything is written, and the writes run in one transaction. If any item is invalid, refers to something that does not exist, or is on a line the caller cannot write, the request fails with that item&#39;s error, the error message names the item&#39;s index, and no target is changed.  Unlike &#x60;target/set&#x60;, this endpoint never creates products: every &#x60;product&#x60; must already exist. A product that is not yet mapped to the item&#39;s line is mapped to it as a side effect of setting the target.  Requires an organization admin with write access to every line in the request. Each item&#39;s metric group and product must belong to the same organization as its line.  The response lists the resulting targets in request order. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="bulkSetTargetsRequest"></param>
        /// <returns>ApiResponse of List&lt;Target&gt;</returns>
        public Oden.Client.ApiResponse<List<Target>> BulkSetTargetsWithHttpInfo(BulkSetTargetsRequest bulkSetTargetsRequest)
        {
            // verify the required parameter 'bulkSetTargetsRequest' is set
            if (bulkSetTargetsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'bulkSetTargetsRequest' when calling TargetsApi->BulkSetTargets");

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

            localVarRequestOptions.Data = bulkSetTargetsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<Target>>("/v2/targets/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("BulkSetTargets", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update many metric targets at once Create or update up to 500 Targets in one request. Each item in &#x60;targets&#x60; takes the same fields as &#x60;target/set&#x60; (&#x60;line&#x60;, &#x60;metric_group&#x60;, &#x60;product&#x60;, &#x60;target_value&#x60;, &#x60;lsl&#x60;, &#x60;usl&#x60;, all required), and an existing target for the same line, metric group, and product is updated in place.  The request is **all-or-nothing**: every item is resolved and checked before anything is written, and the writes run in one transaction. If any item is invalid, refers to something that does not exist, or is on a line the caller cannot write, the request fails with that item&#39;s error, the error message names the item&#39;s index, and no target is changed.  Unlike &#x60;target/set&#x60;, this endpoint never creates products: every &#x60;product&#x60; must already exist. A product that is not yet mapped to the item&#39;s line is mapped to it as a side effect of setting the target.  Requires an organization admin with write access to every line in the request. Each item&#39;s metric group and product must belong to the same organization as its line.  The response lists the resulting targets in request order. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="bulkSetTargetsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Target&gt;</returns>
        public async System.Threading.Tasks.Task<List<Target>> BulkSetTargetsAsync(BulkSetTargetsRequest bulkSetTargetsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<Target>> localVarResponse = await BulkSetTargetsWithHttpInfoAsync(bulkSetTargetsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update many metric targets at once Create or update up to 500 Targets in one request. Each item in &#x60;targets&#x60; takes the same fields as &#x60;target/set&#x60; (&#x60;line&#x60;, &#x60;metric_group&#x60;, &#x60;product&#x60;, &#x60;target_value&#x60;, &#x60;lsl&#x60;, &#x60;usl&#x60;, all required), and an existing target for the same line, metric group, and product is updated in place.  The request is **all-or-nothing**: every item is resolved and checked before anything is written, and the writes run in one transaction. If any item is invalid, refers to something that does not exist, or is on a line the caller cannot write, the request fails with that item&#39;s error, the error message names the item&#39;s index, and no target is changed.  Unlike &#x60;target/set&#x60;, this endpoint never creates products: every &#x60;product&#x60; must already exist. A product that is not yet mapped to the item&#39;s line is mapped to it as a side effect of setting the target.  Requires an organization admin with write access to every line in the request. Each item&#39;s metric group and product must belong to the same organization as its line.  The response lists the resulting targets in request order. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="bulkSetTargetsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Target&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<Target>>> BulkSetTargetsWithHttpInfoAsync(BulkSetTargetsRequest bulkSetTargetsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'bulkSetTargetsRequest' is set
            if (bulkSetTargetsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'bulkSetTargetsRequest' when calling TargetsApi->BulkSetTargets");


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

            localVarRequestOptions.Data = bulkSetTargetsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Target>>("/v2/targets/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("BulkSetTargets", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a metric target Delete the Target for one &#x60;line&#x60;, &#x60;metric_group&#x60;, and &#x60;product&#x60;. All three are required, and each may be identified the same way as in &#x60;target/set&#x60; (any unique identifier from its &#x60;search&#x60; endpoint). &#x60;target_value&#x60;, &#x60;lsl&#x60;, &#x60;usl&#x60;, and &#x60;match&#x60; are ignored.  - The product, its mapping to the line, and the metric group are not changed. - Fails with 404 if any of the three does not exist in the line&#39;s organization, or if no target is set   for that combination. Deleting an already-deleted target therefore returns 404.  Requires an organization admin with write access to the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <returns>Target</returns>
        public Target DeleteTarget(Target target)
        {
            Oden.Client.ApiResponse<Target> localVarResponse = DeleteTargetWithHttpInfo(target);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a metric target Delete the Target for one &#x60;line&#x60;, &#x60;metric_group&#x60;, and &#x60;product&#x60;. All three are required, and each may be identified the same way as in &#x60;target/set&#x60; (any unique identifier from its &#x60;search&#x60; endpoint). &#x60;target_value&#x60;, &#x60;lsl&#x60;, &#x60;usl&#x60;, and &#x60;match&#x60; are ignored.  - The product, its mapping to the line, and the metric group are not changed. - Fails with 404 if any of the three does not exist in the line&#39;s organization, or if no target is set   for that combination. Deleting an already-deleted target therefore returns 404.  Requires an organization admin with write access to the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <returns>ApiResponse of Target</returns>
        public Oden.Client.ApiResponse<Target> DeleteTargetWithHttpInfo(Target target)
        {
            // verify the required parameter 'target' is set
            if (target == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'target' when calling TargetsApi->DeleteTarget");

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

            localVarRequestOptions.Data = target;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Target>("/v2/target/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteTarget", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a metric target Delete the Target for one &#x60;line&#x60;, &#x60;metric_group&#x60;, and &#x60;product&#x60;. All three are required, and each may be identified the same way as in &#x60;target/set&#x60; (any unique identifier from its &#x60;search&#x60; endpoint). &#x60;target_value&#x60;, &#x60;lsl&#x60;, &#x60;usl&#x60;, and &#x60;match&#x60; are ignored.  - The product, its mapping to the line, and the metric group are not changed. - Fails with 404 if any of the three does not exist in the line&#39;s organization, or if no target is set   for that combination. Deleting an already-deleted target therefore returns 404.  Requires an organization admin with write access to the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Target</returns>
        public async System.Threading.Tasks.Task<Target> DeleteTargetAsync(Target target, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<Target> localVarResponse = await DeleteTargetWithHttpInfoAsync(target, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a metric target Delete the Target for one &#x60;line&#x60;, &#x60;metric_group&#x60;, and &#x60;product&#x60;. All three are required, and each may be identified the same way as in &#x60;target/set&#x60; (any unique identifier from its &#x60;search&#x60; endpoint). &#x60;target_value&#x60;, &#x60;lsl&#x60;, &#x60;usl&#x60;, and &#x60;match&#x60; are ignored.  - The product, its mapping to the line, and the metric group are not changed. - Fails with 404 if any of the three does not exist in the line&#39;s organization, or if no target is set   for that combination. Deleting an already-deleted target therefore returns 404.  Requires an organization admin with write access to the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Target)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Target>> DeleteTargetWithHttpInfoAsync(Target target, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'target' is set
            if (target == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'target' when calling TargetsApi->DeleteTarget");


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

            localVarRequestOptions.Data = target;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Target>("/v2/target/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteTarget", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search metric targets Search for a Target by &#x60;line&#x60;, &#x60;metric_group&#x60;, and &#x60;product&#x60;. For each of these inputs, any of their unique indentifiers (as described in their &#x60;search&#x60; endpoint) may be used. See examples. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <returns>List&lt;Target&gt;</returns>
        public List<Target> SearchTargets(Target target)
        {
            Oden.Client.ApiResponse<List<Target>> localVarResponse = SearchTargetsWithHttpInfo(target);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search metric targets Search for a Target by &#x60;line&#x60;, &#x60;metric_group&#x60;, and &#x60;product&#x60;. For each of these inputs, any of their unique indentifiers (as described in their &#x60;search&#x60; endpoint) may be used. See examples. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <returns>ApiResponse of List&lt;Target&gt;</returns>
        public Oden.Client.ApiResponse<List<Target>> SearchTargetsWithHttpInfo(Target target)
        {
            // verify the required parameter 'target' is set
            if (target == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'target' when calling TargetsApi->SearchTargets");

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

            localVarRequestOptions.Data = target;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<Target>>("/v2/target/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchTargets", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search metric targets Search for a Target by &#x60;line&#x60;, &#x60;metric_group&#x60;, and &#x60;product&#x60;. For each of these inputs, any of their unique indentifiers (as described in their &#x60;search&#x60; endpoint) may be used. See examples. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Target&gt;</returns>
        public async System.Threading.Tasks.Task<List<Target>> SearchTargetsAsync(Target target, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<Target>> localVarResponse = await SearchTargetsWithHttpInfoAsync(target, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search metric targets Search for a Target by &#x60;line&#x60;, &#x60;metric_group&#x60;, and &#x60;product&#x60;. For each of these inputs, any of their unique indentifiers (as described in their &#x60;search&#x60; endpoint) may be used. See examples. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Target&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<Target>>> SearchTargetsWithHttpInfoAsync(Target target, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'target' is set
            if (target == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'target' when calling TargetsApi->SearchTargets");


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

            localVarRequestOptions.Data = target;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Target>>("/v2/target/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchTargets", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a line&#39;s performance (rate) target for a product Create or update the Target for a product on the metric group a line uses for performance (its rate metric, the metric group labelled &#x60;performance&#x60; with the highest priority on that line). Use this when you know the target rate but not which metric group the line uses for it; otherwise use &#x60;target/set&#x60;.  - &#x60;line&#x60;, &#x60;product&#x60;, and &#x60;target_value&#x60; are required. - &#x60;lsl&#x60; defaults to 90% of &#x60;target_value&#x60; and &#x60;usl&#x60; to 110% of it. After defaults are applied,   &#x60;lsl &lt;&#x3D; target_value &lt;&#x3D; usl&#x60; must hold (so a negative &#x60;target_value&#x60; needs explicit limits). - The product must already exist. A product that is not yet mapped to the line is mapped to it as a   side effect. - Fails with 404 if the line has no performance metric group. - Setting the same values again changes nothing.  Requires an organization admin with write access to the line. The product must belong to the line&#39;s organization. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setPerformanceTargetRequest"></param>
        /// <returns>Target</returns>
        public Target SetPerformanceTarget(SetPerformanceTargetRequest setPerformanceTargetRequest)
        {
            Oden.Client.ApiResponse<Target> localVarResponse = SetPerformanceTargetWithHttpInfo(setPerformanceTargetRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a line&#39;s performance (rate) target for a product Create or update the Target for a product on the metric group a line uses for performance (its rate metric, the metric group labelled &#x60;performance&#x60; with the highest priority on that line). Use this when you know the target rate but not which metric group the line uses for it; otherwise use &#x60;target/set&#x60;.  - &#x60;line&#x60;, &#x60;product&#x60;, and &#x60;target_value&#x60; are required. - &#x60;lsl&#x60; defaults to 90% of &#x60;target_value&#x60; and &#x60;usl&#x60; to 110% of it. After defaults are applied,   &#x60;lsl &lt;&#x3D; target_value &lt;&#x3D; usl&#x60; must hold (so a negative &#x60;target_value&#x60; needs explicit limits). - The product must already exist. A product that is not yet mapped to the line is mapped to it as a   side effect. - Fails with 404 if the line has no performance metric group. - Setting the same values again changes nothing.  Requires an organization admin with write access to the line. The product must belong to the line&#39;s organization. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setPerformanceTargetRequest"></param>
        /// <returns>ApiResponse of Target</returns>
        public Oden.Client.ApiResponse<Target> SetPerformanceTargetWithHttpInfo(SetPerformanceTargetRequest setPerformanceTargetRequest)
        {
            // verify the required parameter 'setPerformanceTargetRequest' is set
            if (setPerformanceTargetRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setPerformanceTargetRequest' when calling TargetsApi->SetPerformanceTarget");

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

            localVarRequestOptions.Data = setPerformanceTargetRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Target>("/v2/performance_target/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetPerformanceTarget", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a line&#39;s performance (rate) target for a product Create or update the Target for a product on the metric group a line uses for performance (its rate metric, the metric group labelled &#x60;performance&#x60; with the highest priority on that line). Use this when you know the target rate but not which metric group the line uses for it; otherwise use &#x60;target/set&#x60;.  - &#x60;line&#x60;, &#x60;product&#x60;, and &#x60;target_value&#x60; are required. - &#x60;lsl&#x60; defaults to 90% of &#x60;target_value&#x60; and &#x60;usl&#x60; to 110% of it. After defaults are applied,   &#x60;lsl &lt;&#x3D; target_value &lt;&#x3D; usl&#x60; must hold (so a negative &#x60;target_value&#x60; needs explicit limits). - The product must already exist. A product that is not yet mapped to the line is mapped to it as a   side effect. - Fails with 404 if the line has no performance metric group. - Setting the same values again changes nothing.  Requires an organization admin with write access to the line. The product must belong to the line&#39;s organization. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setPerformanceTargetRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Target</returns>
        public async System.Threading.Tasks.Task<Target> SetPerformanceTargetAsync(SetPerformanceTargetRequest setPerformanceTargetRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<Target> localVarResponse = await SetPerformanceTargetWithHttpInfoAsync(setPerformanceTargetRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a line&#39;s performance (rate) target for a product Create or update the Target for a product on the metric group a line uses for performance (its rate metric, the metric group labelled &#x60;performance&#x60; with the highest priority on that line). Use this when you know the target rate but not which metric group the line uses for it; otherwise use &#x60;target/set&#x60;.  - &#x60;line&#x60;, &#x60;product&#x60;, and &#x60;target_value&#x60; are required. - &#x60;lsl&#x60; defaults to 90% of &#x60;target_value&#x60; and &#x60;usl&#x60; to 110% of it. After defaults are applied,   &#x60;lsl &lt;&#x3D; target_value &lt;&#x3D; usl&#x60; must hold (so a negative &#x60;target_value&#x60; needs explicit limits). - The product must already exist. A product that is not yet mapped to the line is mapped to it as a   side effect. - Fails with 404 if the line has no performance metric group. - Setting the same values again changes nothing.  Requires an organization admin with write access to the line. The product must belong to the line&#39;s organization. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setPerformanceTargetRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Target)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Target>> SetPerformanceTargetWithHttpInfoAsync(SetPerformanceTargetRequest setPerformanceTargetRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setPerformanceTargetRequest' is set
            if (setPerformanceTargetRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setPerformanceTargetRequest' when calling TargetsApi->SetPerformanceTarget");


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

            localVarRequestOptions.Data = setPerformanceTargetRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Target>("/v2/performance_target/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetPerformanceTarget", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a metric target Create or update a Target.  First the endpoint will search for a Target by &#x60;metric_group&#x60;, &#x60;product&#x60;, and &#x60;line&#x60;: - If the target does not exist a new target is created. - If the product or its mapping to the given line does not exist, they will be created. - If a target exists but with different parameters, it will be updated. - If the target exists with all the same parameters nothing is done.  &#x60;line&#x60;, &#x60;metric_group&#x60;, &#x60;product&#x60;, &#x60;target_value&#x60;, &#x60;lsl&#x60;, and &#x60;usl&#x60; are all required.  Requires an organization admin with write access to the line. The line, metric group, and product must all belong to the line&#39;s organization (the caller&#39;s organization unless the caller is an Oden admin). The product and mapping that may be created are created in that organization, on that line only. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <returns>Target</returns>
        public Target SetTarget(Target target)
        {
            Oden.Client.ApiResponse<Target> localVarResponse = SetTargetWithHttpInfo(target);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a metric target Create or update a Target.  First the endpoint will search for a Target by &#x60;metric_group&#x60;, &#x60;product&#x60;, and &#x60;line&#x60;: - If the target does not exist a new target is created. - If the product or its mapping to the given line does not exist, they will be created. - If a target exists but with different parameters, it will be updated. - If the target exists with all the same parameters nothing is done.  &#x60;line&#x60;, &#x60;metric_group&#x60;, &#x60;product&#x60;, &#x60;target_value&#x60;, &#x60;lsl&#x60;, and &#x60;usl&#x60; are all required.  Requires an organization admin with write access to the line. The line, metric group, and product must all belong to the line&#39;s organization (the caller&#39;s organization unless the caller is an Oden admin). The product and mapping that may be created are created in that organization, on that line only. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <returns>ApiResponse of Target</returns>
        public Oden.Client.ApiResponse<Target> SetTargetWithHttpInfo(Target target)
        {
            // verify the required parameter 'target' is set
            if (target == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'target' when calling TargetsApi->SetTarget");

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

            localVarRequestOptions.Data = target;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Target>("/v2/target/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetTarget", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a metric target Create or update a Target.  First the endpoint will search for a Target by &#x60;metric_group&#x60;, &#x60;product&#x60;, and &#x60;line&#x60;: - If the target does not exist a new target is created. - If the product or its mapping to the given line does not exist, they will be created. - If a target exists but with different parameters, it will be updated. - If the target exists with all the same parameters nothing is done.  &#x60;line&#x60;, &#x60;metric_group&#x60;, &#x60;product&#x60;, &#x60;target_value&#x60;, &#x60;lsl&#x60;, and &#x60;usl&#x60; are all required.  Requires an organization admin with write access to the line. The line, metric group, and product must all belong to the line&#39;s organization (the caller&#39;s organization unless the caller is an Oden admin). The product and mapping that may be created are created in that organization, on that line only. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Target</returns>
        public async System.Threading.Tasks.Task<Target> SetTargetAsync(Target target, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<Target> localVarResponse = await SetTargetWithHttpInfoAsync(target, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a metric target Create or update a Target.  First the endpoint will search for a Target by &#x60;metric_group&#x60;, &#x60;product&#x60;, and &#x60;line&#x60;: - If the target does not exist a new target is created. - If the product or its mapping to the given line does not exist, they will be created. - If a target exists but with different parameters, it will be updated. - If the target exists with all the same parameters nothing is done.  &#x60;line&#x60;, &#x60;metric_group&#x60;, &#x60;product&#x60;, &#x60;target_value&#x60;, &#x60;lsl&#x60;, and &#x60;usl&#x60; are all required.  Requires an organization admin with write access to the line. The line, metric group, and product must all belong to the line&#39;s organization (the caller&#39;s organization unless the caller is an Oden admin). The product and mapping that may be created are created in that organization, on that line only. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="target"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Target)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Target>> SetTargetWithHttpInfoAsync(Target target, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'target' is set
            if (target == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'target' when calling TargetsApi->SetTarget");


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

            localVarRequestOptions.Data = target;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Target>("/v2/target/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetTarget", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
