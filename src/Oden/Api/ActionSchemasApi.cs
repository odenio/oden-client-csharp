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
    public interface IActionSchemasApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Delete an action schema
        /// </summary>
        /// <remarks>
        /// Deletes an action schema by &#x60;id&#x60; (required) and returns it as it was before deletion. Page Builder buttons that reference it stop working; nothing checks for them first. The revision history is kept and &#x60;search_action_schema_revisions&#x60; still lists it. Deleting an already deleted schema, or another organization&#39;s schema, is a 404.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ActionSchema</returns>
        ActionSchema DeleteActionSchema(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);

        /// <summary>
        /// Delete an action schema
        /// </summary>
        /// <remarks>
        /// Deletes an action schema by &#x60;id&#x60; (required) and returns it as it was before deletion. Page Builder buttons that reference it stop working; nothing checks for them first. The revision history is kept and &#x60;search_action_schema_revisions&#x60; still lists it. Deleting an already deleted schema, or another organization&#39;s schema, is a 404.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of ActionSchema</returns>
        ApiResponse<ActionSchema> DeleteActionSchemaWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);
        /// <summary>
        /// Restore an action schema to an earlier revision
        /// </summary>
        /// <remarks>
        /// Writes the &#x60;name&#x60;, &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; of revision &#x60;revision&#x60; of schema &#x60;id&#x60; as a new revision, and returns the schema after the restore. Earlier revisions are untouched, so a restore can itself be undone. Both &#x60;id&#x60; and &#x60;revision&#x60; are required.  A deleted schema cannot be restored (400); create a new one with &#x60;set_action_schema&#x60; from the revision&#39;s content instead. If the restored &#x60;name&#x60; is now used by another schema of your organization, the restore is a 409.  Requires an organization admin token. Another organization&#39;s schema, or a revision that does not exist, is a 404. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restoreActionSchemaRevisionRequest"></param>
        /// <returns>ActionSchema</returns>
        ActionSchema RestoreActionSchemaRevision(RestoreActionSchemaRevisionRequest restoreActionSchemaRevisionRequest);

        /// <summary>
        /// Restore an action schema to an earlier revision
        /// </summary>
        /// <remarks>
        /// Writes the &#x60;name&#x60;, &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; of revision &#x60;revision&#x60; of schema &#x60;id&#x60; as a new revision, and returns the schema after the restore. Earlier revisions are untouched, so a restore can itself be undone. Both &#x60;id&#x60; and &#x60;revision&#x60; are required.  A deleted schema cannot be restored (400); create a new one with &#x60;set_action_schema&#x60; from the revision&#39;s content instead. If the restored &#x60;name&#x60; is now used by another schema of your organization, the restore is a 409.  Requires an organization admin token. Another organization&#39;s schema, or a revision that does not exist, is a 404. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restoreActionSchemaRevisionRequest"></param>
        /// <returns>ApiResponse of ActionSchema</returns>
        ApiResponse<ActionSchema> RestoreActionSchemaRevisionWithHttpInfo(RestoreActionSchemaRevisionRequest restoreActionSchemaRevisionRequest);
        /// <summary>
        /// List an action schema&#39;s revisions
        /// </summary>
        /// <remarks>
        /// Returns the revision history of one action schema (&#x60;id&#x60; required), newest first, including deleted schemas. Each revision carries the schema&#39;s full content at that point, when it was in effect (&#x60;valid_from&#x60;/&#x60;valid_to&#x60;; &#x60;valid_to&#x60; is absent on the current revision) and who wrote it. When the newest revision has a &#x60;valid_to&#x60;, the schema has been deleted. Revisions are numbered from 0. &#x60;limit&#x60; caps how many are returned (default 20, maximum 200).  Use a &#x60;revision&#x60; number with &#x60;restore_action_schema_revision&#x60; to roll back.  Any user of the organization may list revisions; another organization&#39;s schema is a 404. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacroRevisionsRequest"></param>
        /// <returns>List&lt;ActionSchemaRevision&gt;</returns>
        List<ActionSchemaRevision> SearchActionSchemaRevisions(SearchOqlMacroRevisionsRequest searchOqlMacroRevisionsRequest);

        /// <summary>
        /// List an action schema&#39;s revisions
        /// </summary>
        /// <remarks>
        /// Returns the revision history of one action schema (&#x60;id&#x60; required), newest first, including deleted schemas. Each revision carries the schema&#39;s full content at that point, when it was in effect (&#x60;valid_from&#x60;/&#x60;valid_to&#x60;; &#x60;valid_to&#x60; is absent on the current revision) and who wrote it. When the newest revision has a &#x60;valid_to&#x60;, the schema has been deleted. Revisions are numbered from 0. &#x60;limit&#x60; caps how many are returned (default 20, maximum 200).  Use a &#x60;revision&#x60; number with &#x60;restore_action_schema_revision&#x60; to roll back.  Any user of the organization may list revisions; another organization&#39;s schema is a 404. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacroRevisionsRequest"></param>
        /// <returns>ApiResponse of List&lt;ActionSchemaRevision&gt;</returns>
        ApiResponse<List<ActionSchemaRevision>> SearchActionSchemaRevisionsWithHttpInfo(SearchOqlMacroRevisionsRequest searchOqlMacroRevisionsRequest);
        /// <summary>
        /// Search action schemas
        /// </summary>
        /// <remarks>
        /// Lists your organization&#39;s action schemas. Filter by exact &#x60;id&#x60; or exact &#x60;name&#x60;; omit both to list every schema. Filters combine with AND. No match returns an empty list. Results are sorted by name.  An action schema defines the form an operator fills in from a Page Builder &#x60;button&#x60; component (which references it as &#x60;actionSchemaId&#x60;) and what the submission writes: - &#x60;inputs&#x60;: runtime context the schema needs, an object mapping a key to   &#x60;{\&quot;type\&quot;: \&quot;string\&quot; | \&quot;number\&quot; | \&quot;options\&quot;, \&quot;required\&quot;: &lt;bool&gt;}&#x60;. - &#x60;form_schema&#x60;: a JSON Schema (draft-07) for the form fields. A field can   take its choices from an input with &#x60;\&quot;x-options\&quot;: \&quot;{{inputs.&lt;key&gt;}}\&quot;&#x60;. - &#x60;ui_schema&#x60;: a react-jsonschema-form UI schema for those fields. - &#x60;write_template&#x60;: what a submission writes, with &#x60;{{formData.&lt;field&gt;}}&#x60;   and &#x60;{{now}}&#x60; expressions. &#x60;{}&#x60; is \&quot;spread mode\&quot;: all form data is   written under the schema&#39;s &#x60;name&#x60; with a &#x60;Responded At&#x60; timestamp.  Any user of the organization may search. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <returns>List&lt;ActionSchema&gt;</returns>
        List<ActionSchema> SearchActionSchemas(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine);

        /// <summary>
        /// Search action schemas
        /// </summary>
        /// <remarks>
        /// Lists your organization&#39;s action schemas. Filter by exact &#x60;id&#x60; or exact &#x60;name&#x60;; omit both to list every schema. Filters combine with AND. No match returns an empty list. Results are sorted by name.  An action schema defines the form an operator fills in from a Page Builder &#x60;button&#x60; component (which references it as &#x60;actionSchemaId&#x60;) and what the submission writes: - &#x60;inputs&#x60;: runtime context the schema needs, an object mapping a key to   &#x60;{\&quot;type\&quot;: \&quot;string\&quot; | \&quot;number\&quot; | \&quot;options\&quot;, \&quot;required\&quot;: &lt;bool&gt;}&#x60;. - &#x60;form_schema&#x60;: a JSON Schema (draft-07) for the form fields. A field can   take its choices from an input with &#x60;\&quot;x-options\&quot;: \&quot;{{inputs.&lt;key&gt;}}\&quot;&#x60;. - &#x60;ui_schema&#x60;: a react-jsonschema-form UI schema for those fields. - &#x60;write_template&#x60;: what a submission writes, with &#x60;{{formData.&lt;field&gt;}}&#x60;   and &#x60;{{now}}&#x60; expressions. &#x60;{}&#x60; is \&quot;spread mode\&quot;: all form data is   written under the schema&#39;s &#x60;name&#x60; with a &#x60;Responded At&#x60; timestamp.  Any user of the organization may search. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <returns>ApiResponse of List&lt;ActionSchema&gt;</returns>
        ApiResponse<List<ActionSchema>> SearchActionSchemasWithHttpInfo(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine);
        /// <summary>
        /// Create or update an action schema
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; is required; &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; default to &#x60;{}&#x60;. The schema is created in your organization. A name already used by another of your organization&#39;s schemas is a 409; update that schema by &#x60;id&#x60; instead. Create is not idempotent: repeating it after a success returns 409.  **Update** (with &#x60;id&#x60;): fields you omit (or send as &#x60;null&#x60;) keep their current value; send &#x60;{}&#x60; to clear one. Every update writes a new revision (see &#x60;search_action_schema_revisions&#x60;). Pass &#x60;expected_revision&#x60; (the &#x60;revision&#x60; from &#x60;search_action_schemas&#x60;) to fail with a 409 instead of overwriting a change someone else made since you read it. Another organization&#39;s schema, and a deleted one, is a 404.  &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; must each be a JSON object (a string holding a JSON object is also accepted). Each value of &#x60;inputs&#x60; must be &#x60;{\&quot;type\&quot;: \&quot;string\&quot; | \&quot;number\&quot; | \&quot;options\&quot;, \&quot;required\&quot;: true | false}&#x60;. Template expressions are not checked. See &#x60;search_action_schemas&#x60; for what each field means.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setActionSchemaRequest"></param>
        /// <returns>ActionSchema</returns>
        ActionSchema SetActionSchema(SetActionSchemaRequest setActionSchemaRequest);

        /// <summary>
        /// Create or update an action schema
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; is required; &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; default to &#x60;{}&#x60;. The schema is created in your organization. A name already used by another of your organization&#39;s schemas is a 409; update that schema by &#x60;id&#x60; instead. Create is not idempotent: repeating it after a success returns 409.  **Update** (with &#x60;id&#x60;): fields you omit (or send as &#x60;null&#x60;) keep their current value; send &#x60;{}&#x60; to clear one. Every update writes a new revision (see &#x60;search_action_schema_revisions&#x60;). Pass &#x60;expected_revision&#x60; (the &#x60;revision&#x60; from &#x60;search_action_schemas&#x60;) to fail with a 409 instead of overwriting a change someone else made since you read it. Another organization&#39;s schema, and a deleted one, is a 404.  &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; must each be a JSON object (a string holding a JSON object is also accepted). Each value of &#x60;inputs&#x60; must be &#x60;{\&quot;type\&quot;: \&quot;string\&quot; | \&quot;number\&quot; | \&quot;options\&quot;, \&quot;required\&quot;: true | false}&#x60;. Template expressions are not checked. See &#x60;search_action_schemas&#x60; for what each field means.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setActionSchemaRequest"></param>
        /// <returns>ApiResponse of ActionSchema</returns>
        ApiResponse<ActionSchema> SetActionSchemaWithHttpInfo(SetActionSchemaRequest setActionSchemaRequest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IActionSchemasApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Delete an action schema
        /// </summary>
        /// <remarks>
        /// Deletes an action schema by &#x60;id&#x60; (required) and returns it as it was before deletion. Page Builder buttons that reference it stop working; nothing checks for them first. The revision history is kept and &#x60;search_action_schema_revisions&#x60; still lists it. Deleting an already deleted schema, or another organization&#39;s schema, is a 404.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ActionSchema</returns>
        System.Threading.Tasks.Task<ActionSchema> DeleteActionSchemaAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete an action schema
        /// </summary>
        /// <remarks>
        /// Deletes an action schema by &#x60;id&#x60; (required) and returns it as it was before deletion. Page Builder buttons that reference it stop working; nothing checks for them first. The revision history is kept and &#x60;search_action_schema_revisions&#x60; still lists it. Deleting an already deleted schema, or another organization&#39;s schema, is a 404.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ActionSchema)</returns>
        System.Threading.Tasks.Task<ApiResponse<ActionSchema>> DeleteActionSchemaWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Restore an action schema to an earlier revision
        /// </summary>
        /// <remarks>
        /// Writes the &#x60;name&#x60;, &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; of revision &#x60;revision&#x60; of schema &#x60;id&#x60; as a new revision, and returns the schema after the restore. Earlier revisions are untouched, so a restore can itself be undone. Both &#x60;id&#x60; and &#x60;revision&#x60; are required.  A deleted schema cannot be restored (400); create a new one with &#x60;set_action_schema&#x60; from the revision&#39;s content instead. If the restored &#x60;name&#x60; is now used by another schema of your organization, the restore is a 409.  Requires an organization admin token. Another organization&#39;s schema, or a revision that does not exist, is a 404. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restoreActionSchemaRevisionRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ActionSchema</returns>
        System.Threading.Tasks.Task<ActionSchema> RestoreActionSchemaRevisionAsync(RestoreActionSchemaRevisionRequest restoreActionSchemaRevisionRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Restore an action schema to an earlier revision
        /// </summary>
        /// <remarks>
        /// Writes the &#x60;name&#x60;, &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; of revision &#x60;revision&#x60; of schema &#x60;id&#x60; as a new revision, and returns the schema after the restore. Earlier revisions are untouched, so a restore can itself be undone. Both &#x60;id&#x60; and &#x60;revision&#x60; are required.  A deleted schema cannot be restored (400); create a new one with &#x60;set_action_schema&#x60; from the revision&#39;s content instead. If the restored &#x60;name&#x60; is now used by another schema of your organization, the restore is a 409.  Requires an organization admin token. Another organization&#39;s schema, or a revision that does not exist, is a 404. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restoreActionSchemaRevisionRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ActionSchema)</returns>
        System.Threading.Tasks.Task<ApiResponse<ActionSchema>> RestoreActionSchemaRevisionWithHttpInfoAsync(RestoreActionSchemaRevisionRequest restoreActionSchemaRevisionRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List an action schema&#39;s revisions
        /// </summary>
        /// <remarks>
        /// Returns the revision history of one action schema (&#x60;id&#x60; required), newest first, including deleted schemas. Each revision carries the schema&#39;s full content at that point, when it was in effect (&#x60;valid_from&#x60;/&#x60;valid_to&#x60;; &#x60;valid_to&#x60; is absent on the current revision) and who wrote it. When the newest revision has a &#x60;valid_to&#x60;, the schema has been deleted. Revisions are numbered from 0. &#x60;limit&#x60; caps how many are returned (default 20, maximum 200).  Use a &#x60;revision&#x60; number with &#x60;restore_action_schema_revision&#x60; to roll back.  Any user of the organization may list revisions; another organization&#39;s schema is a 404. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacroRevisionsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ActionSchemaRevision&gt;</returns>
        System.Threading.Tasks.Task<List<ActionSchemaRevision>> SearchActionSchemaRevisionsAsync(SearchOqlMacroRevisionsRequest searchOqlMacroRevisionsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List an action schema&#39;s revisions
        /// </summary>
        /// <remarks>
        /// Returns the revision history of one action schema (&#x60;id&#x60; required), newest first, including deleted schemas. Each revision carries the schema&#39;s full content at that point, when it was in effect (&#x60;valid_from&#x60;/&#x60;valid_to&#x60;; &#x60;valid_to&#x60; is absent on the current revision) and who wrote it. When the newest revision has a &#x60;valid_to&#x60;, the schema has been deleted. Revisions are numbered from 0. &#x60;limit&#x60; caps how many are returned (default 20, maximum 200).  Use a &#x60;revision&#x60; number with &#x60;restore_action_schema_revision&#x60; to roll back.  Any user of the organization may list revisions; another organization&#39;s schema is a 404. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacroRevisionsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ActionSchemaRevision&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<ActionSchemaRevision>>> SearchActionSchemaRevisionsWithHttpInfoAsync(SearchOqlMacroRevisionsRequest searchOqlMacroRevisionsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search action schemas
        /// </summary>
        /// <remarks>
        /// Lists your organization&#39;s action schemas. Filter by exact &#x60;id&#x60; or exact &#x60;name&#x60;; omit both to list every schema. Filters combine with AND. No match returns an empty list. Results are sorted by name.  An action schema defines the form an operator fills in from a Page Builder &#x60;button&#x60; component (which references it as &#x60;actionSchemaId&#x60;) and what the submission writes: - &#x60;inputs&#x60;: runtime context the schema needs, an object mapping a key to   &#x60;{\&quot;type\&quot;: \&quot;string\&quot; | \&quot;number\&quot; | \&quot;options\&quot;, \&quot;required\&quot;: &lt;bool&gt;}&#x60;. - &#x60;form_schema&#x60;: a JSON Schema (draft-07) for the form fields. A field can   take its choices from an input with &#x60;\&quot;x-options\&quot;: \&quot;{{inputs.&lt;key&gt;}}\&quot;&#x60;. - &#x60;ui_schema&#x60;: a react-jsonschema-form UI schema for those fields. - &#x60;write_template&#x60;: what a submission writes, with &#x60;{{formData.&lt;field&gt;}}&#x60;   and &#x60;{{now}}&#x60; expressions. &#x60;{}&#x60; is \&quot;spread mode\&quot;: all form data is   written under the schema&#39;s &#x60;name&#x60; with a &#x60;Responded At&#x60; timestamp.  Any user of the organization may search. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ActionSchema&gt;</returns>
        System.Threading.Tasks.Task<List<ActionSchema>> SearchActionSchemasAsync(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search action schemas
        /// </summary>
        /// <remarks>
        /// Lists your organization&#39;s action schemas. Filter by exact &#x60;id&#x60; or exact &#x60;name&#x60;; omit both to list every schema. Filters combine with AND. No match returns an empty list. Results are sorted by name.  An action schema defines the form an operator fills in from a Page Builder &#x60;button&#x60; component (which references it as &#x60;actionSchemaId&#x60;) and what the submission writes: - &#x60;inputs&#x60;: runtime context the schema needs, an object mapping a key to   &#x60;{\&quot;type\&quot;: \&quot;string\&quot; | \&quot;number\&quot; | \&quot;options\&quot;, \&quot;required\&quot;: &lt;bool&gt;}&#x60;. - &#x60;form_schema&#x60;: a JSON Schema (draft-07) for the form fields. A field can   take its choices from an input with &#x60;\&quot;x-options\&quot;: \&quot;{{inputs.&lt;key&gt;}}\&quot;&#x60;. - &#x60;ui_schema&#x60;: a react-jsonschema-form UI schema for those fields. - &#x60;write_template&#x60;: what a submission writes, with &#x60;{{formData.&lt;field&gt;}}&#x60;   and &#x60;{{now}}&#x60; expressions. &#x60;{}&#x60; is \&quot;spread mode\&quot;: all form data is   written under the schema&#39;s &#x60;name&#x60; with a &#x60;Responded At&#x60; timestamp.  Any user of the organization may search. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ActionSchema&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<ActionSchema>>> SearchActionSchemasWithHttpInfoAsync(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update an action schema
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; is required; &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; default to &#x60;{}&#x60;. The schema is created in your organization. A name already used by another of your organization&#39;s schemas is a 409; update that schema by &#x60;id&#x60; instead. Create is not idempotent: repeating it after a success returns 409.  **Update** (with &#x60;id&#x60;): fields you omit (or send as &#x60;null&#x60;) keep their current value; send &#x60;{}&#x60; to clear one. Every update writes a new revision (see &#x60;search_action_schema_revisions&#x60;). Pass &#x60;expected_revision&#x60; (the &#x60;revision&#x60; from &#x60;search_action_schemas&#x60;) to fail with a 409 instead of overwriting a change someone else made since you read it. Another organization&#39;s schema, and a deleted one, is a 404.  &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; must each be a JSON object (a string holding a JSON object is also accepted). Each value of &#x60;inputs&#x60; must be &#x60;{\&quot;type\&quot;: \&quot;string\&quot; | \&quot;number\&quot; | \&quot;options\&quot;, \&quot;required\&quot;: true | false}&#x60;. Template expressions are not checked. See &#x60;search_action_schemas&#x60; for what each field means.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setActionSchemaRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ActionSchema</returns>
        System.Threading.Tasks.Task<ActionSchema> SetActionSchemaAsync(SetActionSchemaRequest setActionSchemaRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update an action schema
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; is required; &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; default to &#x60;{}&#x60;. The schema is created in your organization. A name already used by another of your organization&#39;s schemas is a 409; update that schema by &#x60;id&#x60; instead. Create is not idempotent: repeating it after a success returns 409.  **Update** (with &#x60;id&#x60;): fields you omit (or send as &#x60;null&#x60;) keep their current value; send &#x60;{}&#x60; to clear one. Every update writes a new revision (see &#x60;search_action_schema_revisions&#x60;). Pass &#x60;expected_revision&#x60; (the &#x60;revision&#x60; from &#x60;search_action_schemas&#x60;) to fail with a 409 instead of overwriting a change someone else made since you read it. Another organization&#39;s schema, and a deleted one, is a 404.  &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; must each be a JSON object (a string holding a JSON object is also accepted). Each value of &#x60;inputs&#x60; must be &#x60;{\&quot;type\&quot;: \&quot;string\&quot; | \&quot;number\&quot; | \&quot;options\&quot;, \&quot;required\&quot;: true | false}&#x60;. Template expressions are not checked. See &#x60;search_action_schemas&#x60; for what each field means.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setActionSchemaRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ActionSchema)</returns>
        System.Threading.Tasks.Task<ApiResponse<ActionSchema>> SetActionSchemaWithHttpInfoAsync(SetActionSchemaRequest setActionSchemaRequest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IActionSchemasApi : IActionSchemasApiSync, IActionSchemasApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class ActionSchemasApi : IDisposable, IActionSchemasApi
    {
        private Oden.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionSchemasApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public ActionSchemasApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionSchemasApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public ActionSchemasApi(string basePath)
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
        /// Initializes a new instance of the <see cref="ActionSchemasApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public ActionSchemasApi(Oden.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="ActionSchemasApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public ActionSchemasApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionSchemasApi"/> class.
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
        public ActionSchemasApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="ActionSchemasApi"/> class using Configuration object.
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
        public ActionSchemasApi(HttpClient client, Oden.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="ActionSchemasApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public ActionSchemasApi(Oden.Client.ISynchronousClient client, Oden.Client.IAsynchronousClient asyncClient, Oden.Client.IReadableConfiguration configuration)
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
        /// Delete an action schema Deletes an action schema by &#x60;id&#x60; (required) and returns it as it was before deletion. Page Builder buttons that reference it stop working; nothing checks for them first. The revision history is kept and &#x60;search_action_schema_revisions&#x60; still lists it. Deleting an already deleted schema, or another organization&#39;s schema, is a 404.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ActionSchema</returns>
        public ActionSchema DeleteActionSchema(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            Oden.Client.ApiResponse<ActionSchema> localVarResponse = DeleteActionSchemaWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete an action schema Deletes an action schema by &#x60;id&#x60; (required) and returns it as it was before deletion. Page Builder buttons that reference it stop working; nothing checks for them first. The revision history is kept and &#x60;search_action_schema_revisions&#x60; still lists it. Deleting an already deleted schema, or another organization&#39;s schema, is a 404.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of ActionSchema</returns>
        public Oden.Client.ApiResponse<ActionSchema> DeleteActionSchemaWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling ActionSchemasApi->DeleteActionSchema");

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
            var localVarResponse = this.Client.Post<ActionSchema>("/v2/action_schema/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteActionSchema", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete an action schema Deletes an action schema by &#x60;id&#x60; (required) and returns it as it was before deletion. Page Builder buttons that reference it stop working; nothing checks for them first. The revision history is kept and &#x60;search_action_schema_revisions&#x60; still lists it. Deleting an already deleted schema, or another organization&#39;s schema, is a 404.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ActionSchema</returns>
        public async System.Threading.Tasks.Task<ActionSchema> DeleteActionSchemaAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<ActionSchema> localVarResponse = await DeleteActionSchemaWithHttpInfoAsync(searchUnmappedTagsRequestDevicesInner, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete an action schema Deletes an action schema by &#x60;id&#x60; (required) and returns it as it was before deletion. Page Builder buttons that reference it stop working; nothing checks for them first. The revision history is kept and &#x60;search_action_schema_revisions&#x60; still lists it. Deleting an already deleted schema, or another organization&#39;s schema, is a 404.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ActionSchema)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<ActionSchema>> DeleteActionSchemaWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling ActionSchemasApi->DeleteActionSchema");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<ActionSchema>("/v2/action_schema/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteActionSchema", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Restore an action schema to an earlier revision Writes the &#x60;name&#x60;, &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; of revision &#x60;revision&#x60; of schema &#x60;id&#x60; as a new revision, and returns the schema after the restore. Earlier revisions are untouched, so a restore can itself be undone. Both &#x60;id&#x60; and &#x60;revision&#x60; are required.  A deleted schema cannot be restored (400); create a new one with &#x60;set_action_schema&#x60; from the revision&#39;s content instead. If the restored &#x60;name&#x60; is now used by another schema of your organization, the restore is a 409.  Requires an organization admin token. Another organization&#39;s schema, or a revision that does not exist, is a 404. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restoreActionSchemaRevisionRequest"></param>
        /// <returns>ActionSchema</returns>
        public ActionSchema RestoreActionSchemaRevision(RestoreActionSchemaRevisionRequest restoreActionSchemaRevisionRequest)
        {
            Oden.Client.ApiResponse<ActionSchema> localVarResponse = RestoreActionSchemaRevisionWithHttpInfo(restoreActionSchemaRevisionRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Restore an action schema to an earlier revision Writes the &#x60;name&#x60;, &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; of revision &#x60;revision&#x60; of schema &#x60;id&#x60; as a new revision, and returns the schema after the restore. Earlier revisions are untouched, so a restore can itself be undone. Both &#x60;id&#x60; and &#x60;revision&#x60; are required.  A deleted schema cannot be restored (400); create a new one with &#x60;set_action_schema&#x60; from the revision&#39;s content instead. If the restored &#x60;name&#x60; is now used by another schema of your organization, the restore is a 409.  Requires an organization admin token. Another organization&#39;s schema, or a revision that does not exist, is a 404. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restoreActionSchemaRevisionRequest"></param>
        /// <returns>ApiResponse of ActionSchema</returns>
        public Oden.Client.ApiResponse<ActionSchema> RestoreActionSchemaRevisionWithHttpInfo(RestoreActionSchemaRevisionRequest restoreActionSchemaRevisionRequest)
        {
            // verify the required parameter 'restoreActionSchemaRevisionRequest' is set
            if (restoreActionSchemaRevisionRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'restoreActionSchemaRevisionRequest' when calling ActionSchemasApi->RestoreActionSchemaRevision");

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

            localVarRequestOptions.Data = restoreActionSchemaRevisionRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<ActionSchema>("/v2/action_schema_revision/restore", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RestoreActionSchemaRevision", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Restore an action schema to an earlier revision Writes the &#x60;name&#x60;, &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; of revision &#x60;revision&#x60; of schema &#x60;id&#x60; as a new revision, and returns the schema after the restore. Earlier revisions are untouched, so a restore can itself be undone. Both &#x60;id&#x60; and &#x60;revision&#x60; are required.  A deleted schema cannot be restored (400); create a new one with &#x60;set_action_schema&#x60; from the revision&#39;s content instead. If the restored &#x60;name&#x60; is now used by another schema of your organization, the restore is a 409.  Requires an organization admin token. Another organization&#39;s schema, or a revision that does not exist, is a 404. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restoreActionSchemaRevisionRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ActionSchema</returns>
        public async System.Threading.Tasks.Task<ActionSchema> RestoreActionSchemaRevisionAsync(RestoreActionSchemaRevisionRequest restoreActionSchemaRevisionRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<ActionSchema> localVarResponse = await RestoreActionSchemaRevisionWithHttpInfoAsync(restoreActionSchemaRevisionRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Restore an action schema to an earlier revision Writes the &#x60;name&#x60;, &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; of revision &#x60;revision&#x60; of schema &#x60;id&#x60; as a new revision, and returns the schema after the restore. Earlier revisions are untouched, so a restore can itself be undone. Both &#x60;id&#x60; and &#x60;revision&#x60; are required.  A deleted schema cannot be restored (400); create a new one with &#x60;set_action_schema&#x60; from the revision&#39;s content instead. If the restored &#x60;name&#x60; is now used by another schema of your organization, the restore is a 409.  Requires an organization admin token. Another organization&#39;s schema, or a revision that does not exist, is a 404. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restoreActionSchemaRevisionRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ActionSchema)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<ActionSchema>> RestoreActionSchemaRevisionWithHttpInfoAsync(RestoreActionSchemaRevisionRequest restoreActionSchemaRevisionRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'restoreActionSchemaRevisionRequest' is set
            if (restoreActionSchemaRevisionRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'restoreActionSchemaRevisionRequest' when calling ActionSchemasApi->RestoreActionSchemaRevision");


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

            localVarRequestOptions.Data = restoreActionSchemaRevisionRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<ActionSchema>("/v2/action_schema_revision/restore", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RestoreActionSchemaRevision", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List an action schema&#39;s revisions Returns the revision history of one action schema (&#x60;id&#x60; required), newest first, including deleted schemas. Each revision carries the schema&#39;s full content at that point, when it was in effect (&#x60;valid_from&#x60;/&#x60;valid_to&#x60;; &#x60;valid_to&#x60; is absent on the current revision) and who wrote it. When the newest revision has a &#x60;valid_to&#x60;, the schema has been deleted. Revisions are numbered from 0. &#x60;limit&#x60; caps how many are returned (default 20, maximum 200).  Use a &#x60;revision&#x60; number with &#x60;restore_action_schema_revision&#x60; to roll back.  Any user of the organization may list revisions; another organization&#39;s schema is a 404. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacroRevisionsRequest"></param>
        /// <returns>List&lt;ActionSchemaRevision&gt;</returns>
        public List<ActionSchemaRevision> SearchActionSchemaRevisions(SearchOqlMacroRevisionsRequest searchOqlMacroRevisionsRequest)
        {
            Oden.Client.ApiResponse<List<ActionSchemaRevision>> localVarResponse = SearchActionSchemaRevisionsWithHttpInfo(searchOqlMacroRevisionsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List an action schema&#39;s revisions Returns the revision history of one action schema (&#x60;id&#x60; required), newest first, including deleted schemas. Each revision carries the schema&#39;s full content at that point, when it was in effect (&#x60;valid_from&#x60;/&#x60;valid_to&#x60;; &#x60;valid_to&#x60; is absent on the current revision) and who wrote it. When the newest revision has a &#x60;valid_to&#x60;, the schema has been deleted. Revisions are numbered from 0. &#x60;limit&#x60; caps how many are returned (default 20, maximum 200).  Use a &#x60;revision&#x60; number with &#x60;restore_action_schema_revision&#x60; to roll back.  Any user of the organization may list revisions; another organization&#39;s schema is a 404. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacroRevisionsRequest"></param>
        /// <returns>ApiResponse of List&lt;ActionSchemaRevision&gt;</returns>
        public Oden.Client.ApiResponse<List<ActionSchemaRevision>> SearchActionSchemaRevisionsWithHttpInfo(SearchOqlMacroRevisionsRequest searchOqlMacroRevisionsRequest)
        {
            // verify the required parameter 'searchOqlMacroRevisionsRequest' is set
            if (searchOqlMacroRevisionsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchOqlMacroRevisionsRequest' when calling ActionSchemasApi->SearchActionSchemaRevisions");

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

            localVarRequestOptions.Data = searchOqlMacroRevisionsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<ActionSchemaRevision>>("/v2/action_schema_revision/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchActionSchemaRevisions", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List an action schema&#39;s revisions Returns the revision history of one action schema (&#x60;id&#x60; required), newest first, including deleted schemas. Each revision carries the schema&#39;s full content at that point, when it was in effect (&#x60;valid_from&#x60;/&#x60;valid_to&#x60;; &#x60;valid_to&#x60; is absent on the current revision) and who wrote it. When the newest revision has a &#x60;valid_to&#x60;, the schema has been deleted. Revisions are numbered from 0. &#x60;limit&#x60; caps how many are returned (default 20, maximum 200).  Use a &#x60;revision&#x60; number with &#x60;restore_action_schema_revision&#x60; to roll back.  Any user of the organization may list revisions; another organization&#39;s schema is a 404. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacroRevisionsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ActionSchemaRevision&gt;</returns>
        public async System.Threading.Tasks.Task<List<ActionSchemaRevision>> SearchActionSchemaRevisionsAsync(SearchOqlMacroRevisionsRequest searchOqlMacroRevisionsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<ActionSchemaRevision>> localVarResponse = await SearchActionSchemaRevisionsWithHttpInfoAsync(searchOqlMacroRevisionsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List an action schema&#39;s revisions Returns the revision history of one action schema (&#x60;id&#x60; required), newest first, including deleted schemas. Each revision carries the schema&#39;s full content at that point, when it was in effect (&#x60;valid_from&#x60;/&#x60;valid_to&#x60;; &#x60;valid_to&#x60; is absent on the current revision) and who wrote it. When the newest revision has a &#x60;valid_to&#x60;, the schema has been deleted. Revisions are numbered from 0. &#x60;limit&#x60; caps how many are returned (default 20, maximum 200).  Use a &#x60;revision&#x60; number with &#x60;restore_action_schema_revision&#x60; to roll back.  Any user of the organization may list revisions; another organization&#39;s schema is a 404. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacroRevisionsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ActionSchemaRevision&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<ActionSchemaRevision>>> SearchActionSchemaRevisionsWithHttpInfoAsync(SearchOqlMacroRevisionsRequest searchOqlMacroRevisionsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchOqlMacroRevisionsRequest' is set
            if (searchOqlMacroRevisionsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchOqlMacroRevisionsRequest' when calling ActionSchemasApi->SearchActionSchemaRevisions");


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

            localVarRequestOptions.Data = searchOqlMacroRevisionsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<ActionSchemaRevision>>("/v2/action_schema_revision/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchActionSchemaRevisions", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search action schemas Lists your organization&#39;s action schemas. Filter by exact &#x60;id&#x60; or exact &#x60;name&#x60;; omit both to list every schema. Filters combine with AND. No match returns an empty list. Results are sorted by name.  An action schema defines the form an operator fills in from a Page Builder &#x60;button&#x60; component (which references it as &#x60;actionSchemaId&#x60;) and what the submission writes: - &#x60;inputs&#x60;: runtime context the schema needs, an object mapping a key to   &#x60;{\&quot;type\&quot;: \&quot;string\&quot; | \&quot;number\&quot; | \&quot;options\&quot;, \&quot;required\&quot;: &lt;bool&gt;}&#x60;. - &#x60;form_schema&#x60;: a JSON Schema (draft-07) for the form fields. A field can   take its choices from an input with &#x60;\&quot;x-options\&quot;: \&quot;{{inputs.&lt;key&gt;}}\&quot;&#x60;. - &#x60;ui_schema&#x60;: a react-jsonschema-form UI schema for those fields. - &#x60;write_template&#x60;: what a submission writes, with &#x60;{{formData.&lt;field&gt;}}&#x60;   and &#x60;{{now}}&#x60; expressions. &#x60;{}&#x60; is \&quot;spread mode\&quot;: all form data is   written under the schema&#39;s &#x60;name&#x60; with a &#x60;Responded At&#x60; timestamp.  Any user of the organization may search. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <returns>List&lt;ActionSchema&gt;</returns>
        public List<ActionSchema> SearchActionSchemas(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine)
        {
            Oden.Client.ApiResponse<List<ActionSchema>> localVarResponse = SearchActionSchemasWithHttpInfo(setCalculatedMetricRequestMachine);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search action schemas Lists your organization&#39;s action schemas. Filter by exact &#x60;id&#x60; or exact &#x60;name&#x60;; omit both to list every schema. Filters combine with AND. No match returns an empty list. Results are sorted by name.  An action schema defines the form an operator fills in from a Page Builder &#x60;button&#x60; component (which references it as &#x60;actionSchemaId&#x60;) and what the submission writes: - &#x60;inputs&#x60;: runtime context the schema needs, an object mapping a key to   &#x60;{\&quot;type\&quot;: \&quot;string\&quot; | \&quot;number\&quot; | \&quot;options\&quot;, \&quot;required\&quot;: &lt;bool&gt;}&#x60;. - &#x60;form_schema&#x60;: a JSON Schema (draft-07) for the form fields. A field can   take its choices from an input with &#x60;\&quot;x-options\&quot;: \&quot;{{inputs.&lt;key&gt;}}\&quot;&#x60;. - &#x60;ui_schema&#x60;: a react-jsonschema-form UI schema for those fields. - &#x60;write_template&#x60;: what a submission writes, with &#x60;{{formData.&lt;field&gt;}}&#x60;   and &#x60;{{now}}&#x60; expressions. &#x60;{}&#x60; is \&quot;spread mode\&quot;: all form data is   written under the schema&#39;s &#x60;name&#x60; with a &#x60;Responded At&#x60; timestamp.  Any user of the organization may search. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <returns>ApiResponse of List&lt;ActionSchema&gt;</returns>
        public Oden.Client.ApiResponse<List<ActionSchema>> SearchActionSchemasWithHttpInfo(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine)
        {
            // verify the required parameter 'setCalculatedMetricRequestMachine' is set
            if (setCalculatedMetricRequestMachine == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setCalculatedMetricRequestMachine' when calling ActionSchemasApi->SearchActionSchemas");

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

            localVarRequestOptions.Data = setCalculatedMetricRequestMachine;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<ActionSchema>>("/v2/action_schema/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchActionSchemas", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search action schemas Lists your organization&#39;s action schemas. Filter by exact &#x60;id&#x60; or exact &#x60;name&#x60;; omit both to list every schema. Filters combine with AND. No match returns an empty list. Results are sorted by name.  An action schema defines the form an operator fills in from a Page Builder &#x60;button&#x60; component (which references it as &#x60;actionSchemaId&#x60;) and what the submission writes: - &#x60;inputs&#x60;: runtime context the schema needs, an object mapping a key to   &#x60;{\&quot;type\&quot;: \&quot;string\&quot; | \&quot;number\&quot; | \&quot;options\&quot;, \&quot;required\&quot;: &lt;bool&gt;}&#x60;. - &#x60;form_schema&#x60;: a JSON Schema (draft-07) for the form fields. A field can   take its choices from an input with &#x60;\&quot;x-options\&quot;: \&quot;{{inputs.&lt;key&gt;}}\&quot;&#x60;. - &#x60;ui_schema&#x60;: a react-jsonschema-form UI schema for those fields. - &#x60;write_template&#x60;: what a submission writes, with &#x60;{{formData.&lt;field&gt;}}&#x60;   and &#x60;{{now}}&#x60; expressions. &#x60;{}&#x60; is \&quot;spread mode\&quot;: all form data is   written under the schema&#39;s &#x60;name&#x60; with a &#x60;Responded At&#x60; timestamp.  Any user of the organization may search. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ActionSchema&gt;</returns>
        public async System.Threading.Tasks.Task<List<ActionSchema>> SearchActionSchemasAsync(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<ActionSchema>> localVarResponse = await SearchActionSchemasWithHttpInfoAsync(setCalculatedMetricRequestMachine, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search action schemas Lists your organization&#39;s action schemas. Filter by exact &#x60;id&#x60; or exact &#x60;name&#x60;; omit both to list every schema. Filters combine with AND. No match returns an empty list. Results are sorted by name.  An action schema defines the form an operator fills in from a Page Builder &#x60;button&#x60; component (which references it as &#x60;actionSchemaId&#x60;) and what the submission writes: - &#x60;inputs&#x60;: runtime context the schema needs, an object mapping a key to   &#x60;{\&quot;type\&quot;: \&quot;string\&quot; | \&quot;number\&quot; | \&quot;options\&quot;, \&quot;required\&quot;: &lt;bool&gt;}&#x60;. - &#x60;form_schema&#x60;: a JSON Schema (draft-07) for the form fields. A field can   take its choices from an input with &#x60;\&quot;x-options\&quot;: \&quot;{{inputs.&lt;key&gt;}}\&quot;&#x60;. - &#x60;ui_schema&#x60;: a react-jsonschema-form UI schema for those fields. - &#x60;write_template&#x60;: what a submission writes, with &#x60;{{formData.&lt;field&gt;}}&#x60;   and &#x60;{{now}}&#x60; expressions. &#x60;{}&#x60; is \&quot;spread mode\&quot;: all form data is   written under the schema&#39;s &#x60;name&#x60; with a &#x60;Responded At&#x60; timestamp.  Any user of the organization may search. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ActionSchema&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<ActionSchema>>> SearchActionSchemasWithHttpInfoAsync(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setCalculatedMetricRequestMachine' is set
            if (setCalculatedMetricRequestMachine == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setCalculatedMetricRequestMachine' when calling ActionSchemasApi->SearchActionSchemas");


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

            localVarRequestOptions.Data = setCalculatedMetricRequestMachine;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<ActionSchema>>("/v2/action_schema/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchActionSchemas", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update an action schema **Create** (no &#x60;id&#x60;): &#x60;name&#x60; is required; &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; default to &#x60;{}&#x60;. The schema is created in your organization. A name already used by another of your organization&#39;s schemas is a 409; update that schema by &#x60;id&#x60; instead. Create is not idempotent: repeating it after a success returns 409.  **Update** (with &#x60;id&#x60;): fields you omit (or send as &#x60;null&#x60;) keep their current value; send &#x60;{}&#x60; to clear one. Every update writes a new revision (see &#x60;search_action_schema_revisions&#x60;). Pass &#x60;expected_revision&#x60; (the &#x60;revision&#x60; from &#x60;search_action_schemas&#x60;) to fail with a 409 instead of overwriting a change someone else made since you read it. Another organization&#39;s schema, and a deleted one, is a 404.  &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; must each be a JSON object (a string holding a JSON object is also accepted). Each value of &#x60;inputs&#x60; must be &#x60;{\&quot;type\&quot;: \&quot;string\&quot; | \&quot;number\&quot; | \&quot;options\&quot;, \&quot;required\&quot;: true | false}&#x60;. Template expressions are not checked. See &#x60;search_action_schemas&#x60; for what each field means.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setActionSchemaRequest"></param>
        /// <returns>ActionSchema</returns>
        public ActionSchema SetActionSchema(SetActionSchemaRequest setActionSchemaRequest)
        {
            Oden.Client.ApiResponse<ActionSchema> localVarResponse = SetActionSchemaWithHttpInfo(setActionSchemaRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update an action schema **Create** (no &#x60;id&#x60;): &#x60;name&#x60; is required; &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; default to &#x60;{}&#x60;. The schema is created in your organization. A name already used by another of your organization&#39;s schemas is a 409; update that schema by &#x60;id&#x60; instead. Create is not idempotent: repeating it after a success returns 409.  **Update** (with &#x60;id&#x60;): fields you omit (or send as &#x60;null&#x60;) keep their current value; send &#x60;{}&#x60; to clear one. Every update writes a new revision (see &#x60;search_action_schema_revisions&#x60;). Pass &#x60;expected_revision&#x60; (the &#x60;revision&#x60; from &#x60;search_action_schemas&#x60;) to fail with a 409 instead of overwriting a change someone else made since you read it. Another organization&#39;s schema, and a deleted one, is a 404.  &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; must each be a JSON object (a string holding a JSON object is also accepted). Each value of &#x60;inputs&#x60; must be &#x60;{\&quot;type\&quot;: \&quot;string\&quot; | \&quot;number\&quot; | \&quot;options\&quot;, \&quot;required\&quot;: true | false}&#x60;. Template expressions are not checked. See &#x60;search_action_schemas&#x60; for what each field means.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setActionSchemaRequest"></param>
        /// <returns>ApiResponse of ActionSchema</returns>
        public Oden.Client.ApiResponse<ActionSchema> SetActionSchemaWithHttpInfo(SetActionSchemaRequest setActionSchemaRequest)
        {
            // verify the required parameter 'setActionSchemaRequest' is set
            if (setActionSchemaRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setActionSchemaRequest' when calling ActionSchemasApi->SetActionSchema");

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

            localVarRequestOptions.Data = setActionSchemaRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<ActionSchema>("/v2/action_schema/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetActionSchema", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update an action schema **Create** (no &#x60;id&#x60;): &#x60;name&#x60; is required; &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; default to &#x60;{}&#x60;. The schema is created in your organization. A name already used by another of your organization&#39;s schemas is a 409; update that schema by &#x60;id&#x60; instead. Create is not idempotent: repeating it after a success returns 409.  **Update** (with &#x60;id&#x60;): fields you omit (or send as &#x60;null&#x60;) keep their current value; send &#x60;{}&#x60; to clear one. Every update writes a new revision (see &#x60;search_action_schema_revisions&#x60;). Pass &#x60;expected_revision&#x60; (the &#x60;revision&#x60; from &#x60;search_action_schemas&#x60;) to fail with a 409 instead of overwriting a change someone else made since you read it. Another organization&#39;s schema, and a deleted one, is a 404.  &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; must each be a JSON object (a string holding a JSON object is also accepted). Each value of &#x60;inputs&#x60; must be &#x60;{\&quot;type\&quot;: \&quot;string\&quot; | \&quot;number\&quot; | \&quot;options\&quot;, \&quot;required\&quot;: true | false}&#x60;. Template expressions are not checked. See &#x60;search_action_schemas&#x60; for what each field means.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setActionSchemaRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ActionSchema</returns>
        public async System.Threading.Tasks.Task<ActionSchema> SetActionSchemaAsync(SetActionSchemaRequest setActionSchemaRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<ActionSchema> localVarResponse = await SetActionSchemaWithHttpInfoAsync(setActionSchemaRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update an action schema **Create** (no &#x60;id&#x60;): &#x60;name&#x60; is required; &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; default to &#x60;{}&#x60;. The schema is created in your organization. A name already used by another of your organization&#39;s schemas is a 409; update that schema by &#x60;id&#x60; instead. Create is not idempotent: repeating it after a success returns 409.  **Update** (with &#x60;id&#x60;): fields you omit (or send as &#x60;null&#x60;) keep their current value; send &#x60;{}&#x60; to clear one. Every update writes a new revision (see &#x60;search_action_schema_revisions&#x60;). Pass &#x60;expected_revision&#x60; (the &#x60;revision&#x60; from &#x60;search_action_schemas&#x60;) to fail with a 409 instead of overwriting a change someone else made since you read it. Another organization&#39;s schema, and a deleted one, is a 404.  &#x60;inputs&#x60;, &#x60;form_schema&#x60;, &#x60;ui_schema&#x60; and &#x60;write_template&#x60; must each be a JSON object (a string holding a JSON object is also accepted). Each value of &#x60;inputs&#x60; must be &#x60;{\&quot;type\&quot;: \&quot;string\&quot; | \&quot;number\&quot; | \&quot;options\&quot;, \&quot;required\&quot;: true | false}&#x60;. Template expressions are not checked. See &#x60;search_action_schemas&#x60; for what each field means.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setActionSchemaRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ActionSchema)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<ActionSchema>> SetActionSchemaWithHttpInfoAsync(SetActionSchemaRequest setActionSchemaRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setActionSchemaRequest' is set
            if (setActionSchemaRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setActionSchemaRequest' when calling ActionSchemasApi->SetActionSchema");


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

            localVarRequestOptions.Data = setActionSchemaRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<ActionSchema>("/v2/action_schema/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetActionSchema", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
