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
    public interface IProcessAIApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Get the Process AI config for a line
        /// </summary>
        /// <remarks>
        /// Returns the current (latest revision) Process AI configuration for one line. Identify the line by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;.  &#x60;config&#x60; is the full configuration document the Platform UI edits: &#x60;stages[]&#x60; (each with &#x60;stageId&#x60;, &#x60;stageName&#x60;, &#x60;stageStatusOQL&#x60;, &#x60;processMetrics[]&#x60;, &#x60;recommendation&#x60;, &#x60;stablePeriods&#x60;, &#x60;currentConditions&#x60;), &#x60;monitorValues[]&#x60;, &#x60;footerValues[]&#x60;, &#x60;variables[]&#x60;, &#x60;valueCapture&#x60;, &#x60;version&#x60; and &#x60;description&#x60;.  &#x60;revision&#x60; is the number to pass back to &#x60;set_process_ai_config&#x60; for optimistic concurrency. A line that only has a legacy (v1) config is returned converted to the stage-based format, with no &#x60;revision&#x60; or &#x60;frontend_config_id&#x60;; saving it creates the first stage-based revision.  Returns 404 when the line does not exist, belongs to another organization, or has no Process AI config. Requires read permission on the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getProcessAiConfigRequest"></param>
        /// <returns>ProcessAIConfig</returns>
        ProcessAIConfig GetProcessAiConfig(GetProcessAiConfigRequest getProcessAiConfigRequest);

        /// <summary>
        /// Get the Process AI config for a line
        /// </summary>
        /// <remarks>
        /// Returns the current (latest revision) Process AI configuration for one line. Identify the line by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;.  &#x60;config&#x60; is the full configuration document the Platform UI edits: &#x60;stages[]&#x60; (each with &#x60;stageId&#x60;, &#x60;stageName&#x60;, &#x60;stageStatusOQL&#x60;, &#x60;processMetrics[]&#x60;, &#x60;recommendation&#x60;, &#x60;stablePeriods&#x60;, &#x60;currentConditions&#x60;), &#x60;monitorValues[]&#x60;, &#x60;footerValues[]&#x60;, &#x60;variables[]&#x60;, &#x60;valueCapture&#x60;, &#x60;version&#x60; and &#x60;description&#x60;.  &#x60;revision&#x60; is the number to pass back to &#x60;set_process_ai_config&#x60; for optimistic concurrency. A line that only has a legacy (v1) config is returned converted to the stage-based format, with no &#x60;revision&#x60; or &#x60;frontend_config_id&#x60;; saving it creates the first stage-based revision.  Returns 404 when the line does not exist, belongs to another organization, or has no Process AI config. Requires read permission on the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getProcessAiConfigRequest"></param>
        /// <returns>ApiResponse of ProcessAIConfig</returns>
        ApiResponse<ProcessAIConfig> GetProcessAiConfigWithHttpInfo(GetProcessAiConfigRequest getProcessAiConfigRequest);
        /// <summary>
        /// List revisions of a line&#39;s Process AI config
        /// </summary>
        /// <remarks>
        /// Returns the revision history of a line&#39;s stage-based Process AI config, newest first, including the full &#x60;config&#x60; of each revision, when it became active (&#x60;valid_from&#x60;), when it was superseded (&#x60;valid_to&#x60;, absent for the current revision) and who saved it.  &#x60;limit&#x60; caps how many revisions are returned (default 10, maximum 50). To roll back, pass an older revision&#39;s &#x60;config&#x60; to &#x60;set_process_ai_config&#x60; with the current &#x60;revision&#x60;.  Returns 404 when the line does not exist or belongs to another organization, and an empty list when the line has no stage-based config. Requires read permission on the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchProcessAiConfigRevisionsRequest"></param>
        /// <returns>List&lt;ProcessAIConfig&gt;</returns>
        List<ProcessAIConfig> SearchProcessAiConfigRevisions(SearchProcessAiConfigRevisionsRequest searchProcessAiConfigRevisionsRequest);

        /// <summary>
        /// List revisions of a line&#39;s Process AI config
        /// </summary>
        /// <remarks>
        /// Returns the revision history of a line&#39;s stage-based Process AI config, newest first, including the full &#x60;config&#x60; of each revision, when it became active (&#x60;valid_from&#x60;), when it was superseded (&#x60;valid_to&#x60;, absent for the current revision) and who saved it.  &#x60;limit&#x60; caps how many revisions are returned (default 10, maximum 50). To roll back, pass an older revision&#39;s &#x60;config&#x60; to &#x60;set_process_ai_config&#x60; with the current &#x60;revision&#x60;.  Returns 404 when the line does not exist or belongs to another organization, and an empty list when the line has no stage-based config. Requires read permission on the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchProcessAiConfigRevisionsRequest"></param>
        /// <returns>ApiResponse of List&lt;ProcessAIConfig&gt;</returns>
        ApiResponse<List<ProcessAIConfig>> SearchProcessAiConfigRevisionsWithHttpInfo(SearchProcessAiConfigRevisionsRequest searchProcessAiConfigRevisionsRequest);
        /// <summary>
        /// Save and publish a line&#39;s Process AI config
        /// </summary>
        /// <remarks>
        /// Replaces the whole Process AI config of a line with &#x60;config&#x60; and publishes it, exactly as Save + Publish in the Platform UI does. Read the current config with &#x60;get_process_ai_config&#x60;, edit it, and send the full document back; fields you leave out of &#x60;config&#x60; are not kept. &#x60;config&#x60; must be a JSON object; only the parts the save acts on (&#x60;stages&#x60;, &#x60;processMetrics[].metricGroupId&#x60;, &#x60;stageStatusOQL&#x60;, &#x60;variables&#x60;) are validated.  Creates the line&#39;s config if it has none, otherwise writes a new revision. Pass the &#x60;revision&#x60; you read to fail with 409 instead of overwriting a newer save; omit it to write unconditionally (and when the line has no config yet).  Saving also, in one transaction: - ensures the &#x60;process_ai_active_recommendation&#x60; and &#x60;Operator Session&#x60;   custom interval types exist with an AUTO workflow on the line; - for every distinct &#x60;processMetrics[].metricGroupId&#x60;, upserts a   recommendation metric (&#x60;&lt;metric name&gt;-rec&#x60;) on the line, a   recommendation metric group and the mapping between them; - when stage status intervals are enabled for the organization,   creates or updates the scheduled query behind each stage&#39;s   &#x60;stageStatusOQL&#x60; (writing &#x60;intervalTypeId&#x60;, &#x60;customIntervalTypeId&#x60;,   &#x60;intervalTypeName&#x60; and &#x60;scheduledQueryId&#x60; back into the stage) and   disables managed stage status queries for the line that no stage   references any more.  Every &#x60;metricGroupId&#x60; and &#x60;scheduledQueryId&#x60; must belong to the line&#39;s organization (404 otherwise). Requires write permission on the line; creating, updating or disabling stage status scheduled queries also requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setProcessAiConfigRequest"></param>
        /// <returns>ProcessAIConfig</returns>
        ProcessAIConfig SetProcessAiConfig(SetProcessAiConfigRequest setProcessAiConfigRequest);

        /// <summary>
        /// Save and publish a line&#39;s Process AI config
        /// </summary>
        /// <remarks>
        /// Replaces the whole Process AI config of a line with &#x60;config&#x60; and publishes it, exactly as Save + Publish in the Platform UI does. Read the current config with &#x60;get_process_ai_config&#x60;, edit it, and send the full document back; fields you leave out of &#x60;config&#x60; are not kept. &#x60;config&#x60; must be a JSON object; only the parts the save acts on (&#x60;stages&#x60;, &#x60;processMetrics[].metricGroupId&#x60;, &#x60;stageStatusOQL&#x60;, &#x60;variables&#x60;) are validated.  Creates the line&#39;s config if it has none, otherwise writes a new revision. Pass the &#x60;revision&#x60; you read to fail with 409 instead of overwriting a newer save; omit it to write unconditionally (and when the line has no config yet).  Saving also, in one transaction: - ensures the &#x60;process_ai_active_recommendation&#x60; and &#x60;Operator Session&#x60;   custom interval types exist with an AUTO workflow on the line; - for every distinct &#x60;processMetrics[].metricGroupId&#x60;, upserts a   recommendation metric (&#x60;&lt;metric name&gt;-rec&#x60;) on the line, a   recommendation metric group and the mapping between them; - when stage status intervals are enabled for the organization,   creates or updates the scheduled query behind each stage&#39;s   &#x60;stageStatusOQL&#x60; (writing &#x60;intervalTypeId&#x60;, &#x60;customIntervalTypeId&#x60;,   &#x60;intervalTypeName&#x60; and &#x60;scheduledQueryId&#x60; back into the stage) and   disables managed stage status queries for the line that no stage   references any more.  Every &#x60;metricGroupId&#x60; and &#x60;scheduledQueryId&#x60; must belong to the line&#39;s organization (404 otherwise). Requires write permission on the line; creating, updating or disabling stage status scheduled queries also requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setProcessAiConfigRequest"></param>
        /// <returns>ApiResponse of ProcessAIConfig</returns>
        ApiResponse<ProcessAIConfig> SetProcessAiConfigWithHttpInfo(SetProcessAiConfigRequest setProcessAiConfigRequest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IProcessAIApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Get the Process AI config for a line
        /// </summary>
        /// <remarks>
        /// Returns the current (latest revision) Process AI configuration for one line. Identify the line by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;.  &#x60;config&#x60; is the full configuration document the Platform UI edits: &#x60;stages[]&#x60; (each with &#x60;stageId&#x60;, &#x60;stageName&#x60;, &#x60;stageStatusOQL&#x60;, &#x60;processMetrics[]&#x60;, &#x60;recommendation&#x60;, &#x60;stablePeriods&#x60;, &#x60;currentConditions&#x60;), &#x60;monitorValues[]&#x60;, &#x60;footerValues[]&#x60;, &#x60;variables[]&#x60;, &#x60;valueCapture&#x60;, &#x60;version&#x60; and &#x60;description&#x60;.  &#x60;revision&#x60; is the number to pass back to &#x60;set_process_ai_config&#x60; for optimistic concurrency. A line that only has a legacy (v1) config is returned converted to the stage-based format, with no &#x60;revision&#x60; or &#x60;frontend_config_id&#x60;; saving it creates the first stage-based revision.  Returns 404 when the line does not exist, belongs to another organization, or has no Process AI config. Requires read permission on the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getProcessAiConfigRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ProcessAIConfig</returns>
        System.Threading.Tasks.Task<ProcessAIConfig> GetProcessAiConfigAsync(GetProcessAiConfigRequest getProcessAiConfigRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get the Process AI config for a line
        /// </summary>
        /// <remarks>
        /// Returns the current (latest revision) Process AI configuration for one line. Identify the line by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;.  &#x60;config&#x60; is the full configuration document the Platform UI edits: &#x60;stages[]&#x60; (each with &#x60;stageId&#x60;, &#x60;stageName&#x60;, &#x60;stageStatusOQL&#x60;, &#x60;processMetrics[]&#x60;, &#x60;recommendation&#x60;, &#x60;stablePeriods&#x60;, &#x60;currentConditions&#x60;), &#x60;monitorValues[]&#x60;, &#x60;footerValues[]&#x60;, &#x60;variables[]&#x60;, &#x60;valueCapture&#x60;, &#x60;version&#x60; and &#x60;description&#x60;.  &#x60;revision&#x60; is the number to pass back to &#x60;set_process_ai_config&#x60; for optimistic concurrency. A line that only has a legacy (v1) config is returned converted to the stage-based format, with no &#x60;revision&#x60; or &#x60;frontend_config_id&#x60;; saving it creates the first stage-based revision.  Returns 404 when the line does not exist, belongs to another organization, or has no Process AI config. Requires read permission on the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getProcessAiConfigRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ProcessAIConfig)</returns>
        System.Threading.Tasks.Task<ApiResponse<ProcessAIConfig>> GetProcessAiConfigWithHttpInfoAsync(GetProcessAiConfigRequest getProcessAiConfigRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List revisions of a line&#39;s Process AI config
        /// </summary>
        /// <remarks>
        /// Returns the revision history of a line&#39;s stage-based Process AI config, newest first, including the full &#x60;config&#x60; of each revision, when it became active (&#x60;valid_from&#x60;), when it was superseded (&#x60;valid_to&#x60;, absent for the current revision) and who saved it.  &#x60;limit&#x60; caps how many revisions are returned (default 10, maximum 50). To roll back, pass an older revision&#39;s &#x60;config&#x60; to &#x60;set_process_ai_config&#x60; with the current &#x60;revision&#x60;.  Returns 404 when the line does not exist or belongs to another organization, and an empty list when the line has no stage-based config. Requires read permission on the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchProcessAiConfigRevisionsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ProcessAIConfig&gt;</returns>
        System.Threading.Tasks.Task<List<ProcessAIConfig>> SearchProcessAiConfigRevisionsAsync(SearchProcessAiConfigRevisionsRequest searchProcessAiConfigRevisionsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List revisions of a line&#39;s Process AI config
        /// </summary>
        /// <remarks>
        /// Returns the revision history of a line&#39;s stage-based Process AI config, newest first, including the full &#x60;config&#x60; of each revision, when it became active (&#x60;valid_from&#x60;), when it was superseded (&#x60;valid_to&#x60;, absent for the current revision) and who saved it.  &#x60;limit&#x60; caps how many revisions are returned (default 10, maximum 50). To roll back, pass an older revision&#39;s &#x60;config&#x60; to &#x60;set_process_ai_config&#x60; with the current &#x60;revision&#x60;.  Returns 404 when the line does not exist or belongs to another organization, and an empty list when the line has no stage-based config. Requires read permission on the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchProcessAiConfigRevisionsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ProcessAIConfig&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<ProcessAIConfig>>> SearchProcessAiConfigRevisionsWithHttpInfoAsync(SearchProcessAiConfigRevisionsRequest searchProcessAiConfigRevisionsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Save and publish a line&#39;s Process AI config
        /// </summary>
        /// <remarks>
        /// Replaces the whole Process AI config of a line with &#x60;config&#x60; and publishes it, exactly as Save + Publish in the Platform UI does. Read the current config with &#x60;get_process_ai_config&#x60;, edit it, and send the full document back; fields you leave out of &#x60;config&#x60; are not kept. &#x60;config&#x60; must be a JSON object; only the parts the save acts on (&#x60;stages&#x60;, &#x60;processMetrics[].metricGroupId&#x60;, &#x60;stageStatusOQL&#x60;, &#x60;variables&#x60;) are validated.  Creates the line&#39;s config if it has none, otherwise writes a new revision. Pass the &#x60;revision&#x60; you read to fail with 409 instead of overwriting a newer save; omit it to write unconditionally (and when the line has no config yet).  Saving also, in one transaction: - ensures the &#x60;process_ai_active_recommendation&#x60; and &#x60;Operator Session&#x60;   custom interval types exist with an AUTO workflow on the line; - for every distinct &#x60;processMetrics[].metricGroupId&#x60;, upserts a   recommendation metric (&#x60;&lt;metric name&gt;-rec&#x60;) on the line, a   recommendation metric group and the mapping between them; - when stage status intervals are enabled for the organization,   creates or updates the scheduled query behind each stage&#39;s   &#x60;stageStatusOQL&#x60; (writing &#x60;intervalTypeId&#x60;, &#x60;customIntervalTypeId&#x60;,   &#x60;intervalTypeName&#x60; and &#x60;scheduledQueryId&#x60; back into the stage) and   disables managed stage status queries for the line that no stage   references any more.  Every &#x60;metricGroupId&#x60; and &#x60;scheduledQueryId&#x60; must belong to the line&#39;s organization (404 otherwise). Requires write permission on the line; creating, updating or disabling stage status scheduled queries also requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setProcessAiConfigRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ProcessAIConfig</returns>
        System.Threading.Tasks.Task<ProcessAIConfig> SetProcessAiConfigAsync(SetProcessAiConfigRequest setProcessAiConfigRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Save and publish a line&#39;s Process AI config
        /// </summary>
        /// <remarks>
        /// Replaces the whole Process AI config of a line with &#x60;config&#x60; and publishes it, exactly as Save + Publish in the Platform UI does. Read the current config with &#x60;get_process_ai_config&#x60;, edit it, and send the full document back; fields you leave out of &#x60;config&#x60; are not kept. &#x60;config&#x60; must be a JSON object; only the parts the save acts on (&#x60;stages&#x60;, &#x60;processMetrics[].metricGroupId&#x60;, &#x60;stageStatusOQL&#x60;, &#x60;variables&#x60;) are validated.  Creates the line&#39;s config if it has none, otherwise writes a new revision. Pass the &#x60;revision&#x60; you read to fail with 409 instead of overwriting a newer save; omit it to write unconditionally (and when the line has no config yet).  Saving also, in one transaction: - ensures the &#x60;process_ai_active_recommendation&#x60; and &#x60;Operator Session&#x60;   custom interval types exist with an AUTO workflow on the line; - for every distinct &#x60;processMetrics[].metricGroupId&#x60;, upserts a   recommendation metric (&#x60;&lt;metric name&gt;-rec&#x60;) on the line, a   recommendation metric group and the mapping between them; - when stage status intervals are enabled for the organization,   creates or updates the scheduled query behind each stage&#39;s   &#x60;stageStatusOQL&#x60; (writing &#x60;intervalTypeId&#x60;, &#x60;customIntervalTypeId&#x60;,   &#x60;intervalTypeName&#x60; and &#x60;scheduledQueryId&#x60; back into the stage) and   disables managed stage status queries for the line that no stage   references any more.  Every &#x60;metricGroupId&#x60; and &#x60;scheduledQueryId&#x60; must belong to the line&#39;s organization (404 otherwise). Requires write permission on the line; creating, updating or disabling stage status scheduled queries also requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setProcessAiConfigRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ProcessAIConfig)</returns>
        System.Threading.Tasks.Task<ApiResponse<ProcessAIConfig>> SetProcessAiConfigWithHttpInfoAsync(SetProcessAiConfigRequest setProcessAiConfigRequest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IProcessAIApi : IProcessAIApiSync, IProcessAIApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class ProcessAIApi : IDisposable, IProcessAIApi
    {
        private Oden.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProcessAIApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public ProcessAIApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProcessAIApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public ProcessAIApi(string basePath)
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
        /// Initializes a new instance of the <see cref="ProcessAIApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public ProcessAIApi(Oden.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="ProcessAIApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public ProcessAIApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProcessAIApi"/> class.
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
        public ProcessAIApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="ProcessAIApi"/> class using Configuration object.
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
        public ProcessAIApi(HttpClient client, Oden.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="ProcessAIApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public ProcessAIApi(Oden.Client.ISynchronousClient client, Oden.Client.IAsynchronousClient asyncClient, Oden.Client.IReadableConfiguration configuration)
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
        /// Get the Process AI config for a line Returns the current (latest revision) Process AI configuration for one line. Identify the line by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;.  &#x60;config&#x60; is the full configuration document the Platform UI edits: &#x60;stages[]&#x60; (each with &#x60;stageId&#x60;, &#x60;stageName&#x60;, &#x60;stageStatusOQL&#x60;, &#x60;processMetrics[]&#x60;, &#x60;recommendation&#x60;, &#x60;stablePeriods&#x60;, &#x60;currentConditions&#x60;), &#x60;monitorValues[]&#x60;, &#x60;footerValues[]&#x60;, &#x60;variables[]&#x60;, &#x60;valueCapture&#x60;, &#x60;version&#x60; and &#x60;description&#x60;.  &#x60;revision&#x60; is the number to pass back to &#x60;set_process_ai_config&#x60; for optimistic concurrency. A line that only has a legacy (v1) config is returned converted to the stage-based format, with no &#x60;revision&#x60; or &#x60;frontend_config_id&#x60;; saving it creates the first stage-based revision.  Returns 404 when the line does not exist, belongs to another organization, or has no Process AI config. Requires read permission on the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getProcessAiConfigRequest"></param>
        /// <returns>ProcessAIConfig</returns>
        public ProcessAIConfig GetProcessAiConfig(GetProcessAiConfigRequest getProcessAiConfigRequest)
        {
            Oden.Client.ApiResponse<ProcessAIConfig> localVarResponse = GetProcessAiConfigWithHttpInfo(getProcessAiConfigRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the Process AI config for a line Returns the current (latest revision) Process AI configuration for one line. Identify the line by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;.  &#x60;config&#x60; is the full configuration document the Platform UI edits: &#x60;stages[]&#x60; (each with &#x60;stageId&#x60;, &#x60;stageName&#x60;, &#x60;stageStatusOQL&#x60;, &#x60;processMetrics[]&#x60;, &#x60;recommendation&#x60;, &#x60;stablePeriods&#x60;, &#x60;currentConditions&#x60;), &#x60;monitorValues[]&#x60;, &#x60;footerValues[]&#x60;, &#x60;variables[]&#x60;, &#x60;valueCapture&#x60;, &#x60;version&#x60; and &#x60;description&#x60;.  &#x60;revision&#x60; is the number to pass back to &#x60;set_process_ai_config&#x60; for optimistic concurrency. A line that only has a legacy (v1) config is returned converted to the stage-based format, with no &#x60;revision&#x60; or &#x60;frontend_config_id&#x60;; saving it creates the first stage-based revision.  Returns 404 when the line does not exist, belongs to another organization, or has no Process AI config. Requires read permission on the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getProcessAiConfigRequest"></param>
        /// <returns>ApiResponse of ProcessAIConfig</returns>
        public Oden.Client.ApiResponse<ProcessAIConfig> GetProcessAiConfigWithHttpInfo(GetProcessAiConfigRequest getProcessAiConfigRequest)
        {
            // verify the required parameter 'getProcessAiConfigRequest' is set
            if (getProcessAiConfigRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'getProcessAiConfigRequest' when calling ProcessAIApi->GetProcessAiConfig");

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

            localVarRequestOptions.Data = getProcessAiConfigRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<ProcessAIConfig>("/v2/process_ai_config/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetProcessAiConfig", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the Process AI config for a line Returns the current (latest revision) Process AI configuration for one line. Identify the line by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;.  &#x60;config&#x60; is the full configuration document the Platform UI edits: &#x60;stages[]&#x60; (each with &#x60;stageId&#x60;, &#x60;stageName&#x60;, &#x60;stageStatusOQL&#x60;, &#x60;processMetrics[]&#x60;, &#x60;recommendation&#x60;, &#x60;stablePeriods&#x60;, &#x60;currentConditions&#x60;), &#x60;monitorValues[]&#x60;, &#x60;footerValues[]&#x60;, &#x60;variables[]&#x60;, &#x60;valueCapture&#x60;, &#x60;version&#x60; and &#x60;description&#x60;.  &#x60;revision&#x60; is the number to pass back to &#x60;set_process_ai_config&#x60; for optimistic concurrency. A line that only has a legacy (v1) config is returned converted to the stage-based format, with no &#x60;revision&#x60; or &#x60;frontend_config_id&#x60;; saving it creates the first stage-based revision.  Returns 404 when the line does not exist, belongs to another organization, or has no Process AI config. Requires read permission on the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getProcessAiConfigRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ProcessAIConfig</returns>
        public async System.Threading.Tasks.Task<ProcessAIConfig> GetProcessAiConfigAsync(GetProcessAiConfigRequest getProcessAiConfigRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<ProcessAIConfig> localVarResponse = await GetProcessAiConfigWithHttpInfoAsync(getProcessAiConfigRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the Process AI config for a line Returns the current (latest revision) Process AI configuration for one line. Identify the line by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;.  &#x60;config&#x60; is the full configuration document the Platform UI edits: &#x60;stages[]&#x60; (each with &#x60;stageId&#x60;, &#x60;stageName&#x60;, &#x60;stageStatusOQL&#x60;, &#x60;processMetrics[]&#x60;, &#x60;recommendation&#x60;, &#x60;stablePeriods&#x60;, &#x60;currentConditions&#x60;), &#x60;monitorValues[]&#x60;, &#x60;footerValues[]&#x60;, &#x60;variables[]&#x60;, &#x60;valueCapture&#x60;, &#x60;version&#x60; and &#x60;description&#x60;.  &#x60;revision&#x60; is the number to pass back to &#x60;set_process_ai_config&#x60; for optimistic concurrency. A line that only has a legacy (v1) config is returned converted to the stage-based format, with no &#x60;revision&#x60; or &#x60;frontend_config_id&#x60;; saving it creates the first stage-based revision.  Returns 404 when the line does not exist, belongs to another organization, or has no Process AI config. Requires read permission on the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getProcessAiConfigRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ProcessAIConfig)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<ProcessAIConfig>> GetProcessAiConfigWithHttpInfoAsync(GetProcessAiConfigRequest getProcessAiConfigRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'getProcessAiConfigRequest' is set
            if (getProcessAiConfigRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'getProcessAiConfigRequest' when calling ProcessAIApi->GetProcessAiConfig");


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

            localVarRequestOptions.Data = getProcessAiConfigRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<ProcessAIConfig>("/v2/process_ai_config/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetProcessAiConfig", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List revisions of a line&#39;s Process AI config Returns the revision history of a line&#39;s stage-based Process AI config, newest first, including the full &#x60;config&#x60; of each revision, when it became active (&#x60;valid_from&#x60;), when it was superseded (&#x60;valid_to&#x60;, absent for the current revision) and who saved it.  &#x60;limit&#x60; caps how many revisions are returned (default 10, maximum 50). To roll back, pass an older revision&#39;s &#x60;config&#x60; to &#x60;set_process_ai_config&#x60; with the current &#x60;revision&#x60;.  Returns 404 when the line does not exist or belongs to another organization, and an empty list when the line has no stage-based config. Requires read permission on the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchProcessAiConfigRevisionsRequest"></param>
        /// <returns>List&lt;ProcessAIConfig&gt;</returns>
        public List<ProcessAIConfig> SearchProcessAiConfigRevisions(SearchProcessAiConfigRevisionsRequest searchProcessAiConfigRevisionsRequest)
        {
            Oden.Client.ApiResponse<List<ProcessAIConfig>> localVarResponse = SearchProcessAiConfigRevisionsWithHttpInfo(searchProcessAiConfigRevisionsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List revisions of a line&#39;s Process AI config Returns the revision history of a line&#39;s stage-based Process AI config, newest first, including the full &#x60;config&#x60; of each revision, when it became active (&#x60;valid_from&#x60;), when it was superseded (&#x60;valid_to&#x60;, absent for the current revision) and who saved it.  &#x60;limit&#x60; caps how many revisions are returned (default 10, maximum 50). To roll back, pass an older revision&#39;s &#x60;config&#x60; to &#x60;set_process_ai_config&#x60; with the current &#x60;revision&#x60;.  Returns 404 when the line does not exist or belongs to another organization, and an empty list when the line has no stage-based config. Requires read permission on the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchProcessAiConfigRevisionsRequest"></param>
        /// <returns>ApiResponse of List&lt;ProcessAIConfig&gt;</returns>
        public Oden.Client.ApiResponse<List<ProcessAIConfig>> SearchProcessAiConfigRevisionsWithHttpInfo(SearchProcessAiConfigRevisionsRequest searchProcessAiConfigRevisionsRequest)
        {
            // verify the required parameter 'searchProcessAiConfigRevisionsRequest' is set
            if (searchProcessAiConfigRevisionsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchProcessAiConfigRevisionsRequest' when calling ProcessAIApi->SearchProcessAiConfigRevisions");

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

            localVarRequestOptions.Data = searchProcessAiConfigRevisionsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<ProcessAIConfig>>("/v2/process_ai_config_revisions/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchProcessAiConfigRevisions", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List revisions of a line&#39;s Process AI config Returns the revision history of a line&#39;s stage-based Process AI config, newest first, including the full &#x60;config&#x60; of each revision, when it became active (&#x60;valid_from&#x60;), when it was superseded (&#x60;valid_to&#x60;, absent for the current revision) and who saved it.  &#x60;limit&#x60; caps how many revisions are returned (default 10, maximum 50). To roll back, pass an older revision&#39;s &#x60;config&#x60; to &#x60;set_process_ai_config&#x60; with the current &#x60;revision&#x60;.  Returns 404 when the line does not exist or belongs to another organization, and an empty list when the line has no stage-based config. Requires read permission on the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchProcessAiConfigRevisionsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ProcessAIConfig&gt;</returns>
        public async System.Threading.Tasks.Task<List<ProcessAIConfig>> SearchProcessAiConfigRevisionsAsync(SearchProcessAiConfigRevisionsRequest searchProcessAiConfigRevisionsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<ProcessAIConfig>> localVarResponse = await SearchProcessAiConfigRevisionsWithHttpInfoAsync(searchProcessAiConfigRevisionsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List revisions of a line&#39;s Process AI config Returns the revision history of a line&#39;s stage-based Process AI config, newest first, including the full &#x60;config&#x60; of each revision, when it became active (&#x60;valid_from&#x60;), when it was superseded (&#x60;valid_to&#x60;, absent for the current revision) and who saved it.  &#x60;limit&#x60; caps how many revisions are returned (default 10, maximum 50). To roll back, pass an older revision&#39;s &#x60;config&#x60; to &#x60;set_process_ai_config&#x60; with the current &#x60;revision&#x60;.  Returns 404 when the line does not exist or belongs to another organization, and an empty list when the line has no stage-based config. Requires read permission on the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchProcessAiConfigRevisionsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ProcessAIConfig&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<ProcessAIConfig>>> SearchProcessAiConfigRevisionsWithHttpInfoAsync(SearchProcessAiConfigRevisionsRequest searchProcessAiConfigRevisionsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchProcessAiConfigRevisionsRequest' is set
            if (searchProcessAiConfigRevisionsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchProcessAiConfigRevisionsRequest' when calling ProcessAIApi->SearchProcessAiConfigRevisions");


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

            localVarRequestOptions.Data = searchProcessAiConfigRevisionsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<ProcessAIConfig>>("/v2/process_ai_config_revisions/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchProcessAiConfigRevisions", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Save and publish a line&#39;s Process AI config Replaces the whole Process AI config of a line with &#x60;config&#x60; and publishes it, exactly as Save + Publish in the Platform UI does. Read the current config with &#x60;get_process_ai_config&#x60;, edit it, and send the full document back; fields you leave out of &#x60;config&#x60; are not kept. &#x60;config&#x60; must be a JSON object; only the parts the save acts on (&#x60;stages&#x60;, &#x60;processMetrics[].metricGroupId&#x60;, &#x60;stageStatusOQL&#x60;, &#x60;variables&#x60;) are validated.  Creates the line&#39;s config if it has none, otherwise writes a new revision. Pass the &#x60;revision&#x60; you read to fail with 409 instead of overwriting a newer save; omit it to write unconditionally (and when the line has no config yet).  Saving also, in one transaction: - ensures the &#x60;process_ai_active_recommendation&#x60; and &#x60;Operator Session&#x60;   custom interval types exist with an AUTO workflow on the line; - for every distinct &#x60;processMetrics[].metricGroupId&#x60;, upserts a   recommendation metric (&#x60;&lt;metric name&gt;-rec&#x60;) on the line, a   recommendation metric group and the mapping between them; - when stage status intervals are enabled for the organization,   creates or updates the scheduled query behind each stage&#39;s   &#x60;stageStatusOQL&#x60; (writing &#x60;intervalTypeId&#x60;, &#x60;customIntervalTypeId&#x60;,   &#x60;intervalTypeName&#x60; and &#x60;scheduledQueryId&#x60; back into the stage) and   disables managed stage status queries for the line that no stage   references any more.  Every &#x60;metricGroupId&#x60; and &#x60;scheduledQueryId&#x60; must belong to the line&#39;s organization (404 otherwise). Requires write permission on the line; creating, updating or disabling stage status scheduled queries also requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setProcessAiConfigRequest"></param>
        /// <returns>ProcessAIConfig</returns>
        public ProcessAIConfig SetProcessAiConfig(SetProcessAiConfigRequest setProcessAiConfigRequest)
        {
            Oden.Client.ApiResponse<ProcessAIConfig> localVarResponse = SetProcessAiConfigWithHttpInfo(setProcessAiConfigRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Save and publish a line&#39;s Process AI config Replaces the whole Process AI config of a line with &#x60;config&#x60; and publishes it, exactly as Save + Publish in the Platform UI does. Read the current config with &#x60;get_process_ai_config&#x60;, edit it, and send the full document back; fields you leave out of &#x60;config&#x60; are not kept. &#x60;config&#x60; must be a JSON object; only the parts the save acts on (&#x60;stages&#x60;, &#x60;processMetrics[].metricGroupId&#x60;, &#x60;stageStatusOQL&#x60;, &#x60;variables&#x60;) are validated.  Creates the line&#39;s config if it has none, otherwise writes a new revision. Pass the &#x60;revision&#x60; you read to fail with 409 instead of overwriting a newer save; omit it to write unconditionally (and when the line has no config yet).  Saving also, in one transaction: - ensures the &#x60;process_ai_active_recommendation&#x60; and &#x60;Operator Session&#x60;   custom interval types exist with an AUTO workflow on the line; - for every distinct &#x60;processMetrics[].metricGroupId&#x60;, upserts a   recommendation metric (&#x60;&lt;metric name&gt;-rec&#x60;) on the line, a   recommendation metric group and the mapping between them; - when stage status intervals are enabled for the organization,   creates or updates the scheduled query behind each stage&#39;s   &#x60;stageStatusOQL&#x60; (writing &#x60;intervalTypeId&#x60;, &#x60;customIntervalTypeId&#x60;,   &#x60;intervalTypeName&#x60; and &#x60;scheduledQueryId&#x60; back into the stage) and   disables managed stage status queries for the line that no stage   references any more.  Every &#x60;metricGroupId&#x60; and &#x60;scheduledQueryId&#x60; must belong to the line&#39;s organization (404 otherwise). Requires write permission on the line; creating, updating or disabling stage status scheduled queries also requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setProcessAiConfigRequest"></param>
        /// <returns>ApiResponse of ProcessAIConfig</returns>
        public Oden.Client.ApiResponse<ProcessAIConfig> SetProcessAiConfigWithHttpInfo(SetProcessAiConfigRequest setProcessAiConfigRequest)
        {
            // verify the required parameter 'setProcessAiConfigRequest' is set
            if (setProcessAiConfigRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setProcessAiConfigRequest' when calling ProcessAIApi->SetProcessAiConfig");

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

            localVarRequestOptions.Data = setProcessAiConfigRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<ProcessAIConfig>("/v2/process_ai_config/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetProcessAiConfig", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Save and publish a line&#39;s Process AI config Replaces the whole Process AI config of a line with &#x60;config&#x60; and publishes it, exactly as Save + Publish in the Platform UI does. Read the current config with &#x60;get_process_ai_config&#x60;, edit it, and send the full document back; fields you leave out of &#x60;config&#x60; are not kept. &#x60;config&#x60; must be a JSON object; only the parts the save acts on (&#x60;stages&#x60;, &#x60;processMetrics[].metricGroupId&#x60;, &#x60;stageStatusOQL&#x60;, &#x60;variables&#x60;) are validated.  Creates the line&#39;s config if it has none, otherwise writes a new revision. Pass the &#x60;revision&#x60; you read to fail with 409 instead of overwriting a newer save; omit it to write unconditionally (and when the line has no config yet).  Saving also, in one transaction: - ensures the &#x60;process_ai_active_recommendation&#x60; and &#x60;Operator Session&#x60;   custom interval types exist with an AUTO workflow on the line; - for every distinct &#x60;processMetrics[].metricGroupId&#x60;, upserts a   recommendation metric (&#x60;&lt;metric name&gt;-rec&#x60;) on the line, a   recommendation metric group and the mapping between them; - when stage status intervals are enabled for the organization,   creates or updates the scheduled query behind each stage&#39;s   &#x60;stageStatusOQL&#x60; (writing &#x60;intervalTypeId&#x60;, &#x60;customIntervalTypeId&#x60;,   &#x60;intervalTypeName&#x60; and &#x60;scheduledQueryId&#x60; back into the stage) and   disables managed stage status queries for the line that no stage   references any more.  Every &#x60;metricGroupId&#x60; and &#x60;scheduledQueryId&#x60; must belong to the line&#39;s organization (404 otherwise). Requires write permission on the line; creating, updating or disabling stage status scheduled queries also requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setProcessAiConfigRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ProcessAIConfig</returns>
        public async System.Threading.Tasks.Task<ProcessAIConfig> SetProcessAiConfigAsync(SetProcessAiConfigRequest setProcessAiConfigRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<ProcessAIConfig> localVarResponse = await SetProcessAiConfigWithHttpInfoAsync(setProcessAiConfigRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Save and publish a line&#39;s Process AI config Replaces the whole Process AI config of a line with &#x60;config&#x60; and publishes it, exactly as Save + Publish in the Platform UI does. Read the current config with &#x60;get_process_ai_config&#x60;, edit it, and send the full document back; fields you leave out of &#x60;config&#x60; are not kept. &#x60;config&#x60; must be a JSON object; only the parts the save acts on (&#x60;stages&#x60;, &#x60;processMetrics[].metricGroupId&#x60;, &#x60;stageStatusOQL&#x60;, &#x60;variables&#x60;) are validated.  Creates the line&#39;s config if it has none, otherwise writes a new revision. Pass the &#x60;revision&#x60; you read to fail with 409 instead of overwriting a newer save; omit it to write unconditionally (and when the line has no config yet).  Saving also, in one transaction: - ensures the &#x60;process_ai_active_recommendation&#x60; and &#x60;Operator Session&#x60;   custom interval types exist with an AUTO workflow on the line; - for every distinct &#x60;processMetrics[].metricGroupId&#x60;, upserts a   recommendation metric (&#x60;&lt;metric name&gt;-rec&#x60;) on the line, a   recommendation metric group and the mapping between them; - when stage status intervals are enabled for the organization,   creates or updates the scheduled query behind each stage&#39;s   &#x60;stageStatusOQL&#x60; (writing &#x60;intervalTypeId&#x60;, &#x60;customIntervalTypeId&#x60;,   &#x60;intervalTypeName&#x60; and &#x60;scheduledQueryId&#x60; back into the stage) and   disables managed stage status queries for the line that no stage   references any more.  Every &#x60;metricGroupId&#x60; and &#x60;scheduledQueryId&#x60; must belong to the line&#39;s organization (404 otherwise). Requires write permission on the line; creating, updating or disabling stage status scheduled queries also requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setProcessAiConfigRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ProcessAIConfig)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<ProcessAIConfig>> SetProcessAiConfigWithHttpInfoAsync(SetProcessAiConfigRequest setProcessAiConfigRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setProcessAiConfigRequest' is set
            if (setProcessAiConfigRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setProcessAiConfigRequest' when calling ProcessAIApi->SetProcessAiConfig");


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

            localVarRequestOptions.Data = setProcessAiConfigRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<ProcessAIConfig>("/v2/process_ai_config/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetProcessAiConfig", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
