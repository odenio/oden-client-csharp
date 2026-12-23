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
    public interface IOQLApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Delete an OQL macro
        /// </summary>
        /// <remarks>
        /// Deletes a macro by &#x60;id&#x60; (required) and returns it as it was before deletion. A macro that is still in use, for example by a page, an app, a scheduled query or an OQL-generated metric, is not deleted: the call returns a 412 that says what uses it. Remove those uses first. The revision history is kept, and &#x60;search_oql_macro_revisions&#x60; still lists it. Deleting an already deleted macro, or another organization&#39;s macro, is a 404.  Requires an organization admin token; global macros can be deleted only by Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>OQLMacro</returns>
        OQLMacro DeleteOqlMacro(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);

        /// <summary>
        /// Delete an OQL macro
        /// </summary>
        /// <remarks>
        /// Deletes a macro by &#x60;id&#x60; (required) and returns it as it was before deletion. A macro that is still in use, for example by a page, an app, a scheduled query or an OQL-generated metric, is not deleted: the call returns a 412 that says what uses it. Remove those uses first. The revision history is kept, and &#x60;search_oql_macro_revisions&#x60; still lists it. Deleting an already deleted macro, or another organization&#39;s macro, is a 404.  Requires an organization admin token; global macros can be deleted only by Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of OQLMacro</returns>
        ApiResponse<OQLMacro> DeleteOqlMacroWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);
        /// <summary>
        /// Restore an OQL macro to an earlier revision
        /// </summary>
        /// <remarks>
        /// Writes the &#x60;name&#x60;, &#x60;expansion&#x60;, &#x60;description&#x60;, &#x60;variables&#x60;, &#x60;returns&#x60; and &#x60;update_frequency&#x60; of revision &#x60;revision&#x60; of macro &#x60;id&#x60; as a new revision, and returns the macro after the restore. Earlier revisions are untouched, so a restore can itself be undone. &#x60;forge_enabled&#x60; keeps its current value. Both &#x60;id&#x60; and &#x60;revision&#x60; are required.  A deleted macro cannot be restored (400); create a new one with &#x60;set_oql_macro&#x60; from the revision&#39;s content instead. If the restored &#x60;name&#x60; is now used by another macro of your organization, the restore is a 409.  Requires an organization admin token; global macros can be restored only by Oden admins. Another organization&#39;s macro, or a revision that does not exist, is a 404. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restoreOqlMacroRevisionRequest"></param>
        /// <returns>OQLMacro</returns>
        OQLMacro RestoreOqlMacroRevision(RestoreOqlMacroRevisionRequest restoreOqlMacroRevisionRequest);

        /// <summary>
        /// Restore an OQL macro to an earlier revision
        /// </summary>
        /// <remarks>
        /// Writes the &#x60;name&#x60;, &#x60;expansion&#x60;, &#x60;description&#x60;, &#x60;variables&#x60;, &#x60;returns&#x60; and &#x60;update_frequency&#x60; of revision &#x60;revision&#x60; of macro &#x60;id&#x60; as a new revision, and returns the macro after the restore. Earlier revisions are untouched, so a restore can itself be undone. &#x60;forge_enabled&#x60; keeps its current value. Both &#x60;id&#x60; and &#x60;revision&#x60; are required.  A deleted macro cannot be restored (400); create a new one with &#x60;set_oql_macro&#x60; from the revision&#39;s content instead. If the restored &#x60;name&#x60; is now used by another macro of your organization, the restore is a 409.  Requires an organization admin token; global macros can be restored only by Oden admins. Another organization&#39;s macro, or a revision that does not exist, is a 404. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restoreOqlMacroRevisionRequest"></param>
        /// <returns>ApiResponse of OQLMacro</returns>
        ApiResponse<OQLMacro> RestoreOqlMacroRevisionWithHttpInfo(RestoreOqlMacroRevisionRequest restoreOqlMacroRevisionRequest);
        /// <summary>
        /// Run an OQL query
        /// </summary>
        /// <remarks>
        /// Run an OQL (Oden Query Language) query.  For reference on writing OQL queries, see:  [https://platform.oden.app/knowledge/how-do-i-write-queries-in-oden-query-language-oql](https://platform.oden.app/knowledge/how-do-i-write-queries-in-oden-query-language-oql) 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="oQLQuery"></param>
        /// <param name="format">Format of the response. Can be &#x60;json&#x60;, &#x60;jsonextended&#x60; or &#x60;csv&#x60;. If unspecified, defaults to &#x60;jsonextended&#x60;.  (optional, default to json)</param>
        /// <returns></returns>
        void RunOqlQuery(OQLQuery oQLQuery, string format = default);

        /// <summary>
        /// Run an OQL query
        /// </summary>
        /// <remarks>
        /// Run an OQL (Oden Query Language) query.  For reference on writing OQL queries, see:  [https://platform.oden.app/knowledge/how-do-i-write-queries-in-oden-query-language-oql](https://platform.oden.app/knowledge/how-do-i-write-queries-in-oden-query-language-oql) 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="oQLQuery"></param>
        /// <param name="format">Format of the response. Can be &#x60;json&#x60;, &#x60;jsonextended&#x60; or &#x60;csv&#x60;. If unspecified, defaults to &#x60;jsonextended&#x60;.  (optional, default to json)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> RunOqlQueryWithHttpInfo(OQLQuery oQLQuery, string format = default);
        /// <summary>
        /// List an OQL macro&#39;s revisions
        /// </summary>
        /// <remarks>
        /// Returns the revision history of one macro (&#x60;id&#x60; required), newest first, including deleted macros. Each revision carries the full macro content at that point, when it was in effect (&#x60;valid_from&#x60;/&#x60;valid_to&#x60;; &#x60;valid_to&#x60; is absent on the current revision) and who wrote it. The final revision of a deleted macro has &#x60;deleted: true&#x60;. &#x60;limit&#x60; caps how many are returned (default 20, maximum 200).  Use a &#x60;revision&#x60; number with &#x60;restore_oql_macro_revision&#x60; to roll back.  Any user of the organization may list revisions of its own and global macros; another organization&#39;s macro is a 404. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacroRevisionsRequest"></param>
        /// <returns>List&lt;OQLMacroRevision&gt;</returns>
        List<OQLMacroRevision> SearchOqlMacroRevisions(SearchOqlMacroRevisionsRequest searchOqlMacroRevisionsRequest);

        /// <summary>
        /// List an OQL macro&#39;s revisions
        /// </summary>
        /// <remarks>
        /// Returns the revision history of one macro (&#x60;id&#x60; required), newest first, including deleted macros. Each revision carries the full macro content at that point, when it was in effect (&#x60;valid_from&#x60;/&#x60;valid_to&#x60;; &#x60;valid_to&#x60; is absent on the current revision) and who wrote it. The final revision of a deleted macro has &#x60;deleted: true&#x60;. &#x60;limit&#x60; caps how many are returned (default 20, maximum 200).  Use a &#x60;revision&#x60; number with &#x60;restore_oql_macro_revision&#x60; to roll back.  Any user of the organization may list revisions of its own and global macros; another organization&#39;s macro is a 404. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacroRevisionsRequest"></param>
        /// <returns>ApiResponse of List&lt;OQLMacroRevision&gt;</returns>
        ApiResponse<List<OQLMacroRevision>> SearchOqlMacroRevisionsWithHttpInfo(SearchOqlMacroRevisionsRequest searchOqlMacroRevisionsRequest);
        /// <summary>
        /// Search OQL macros
        /// </summary>
        /// <remarks>
        /// Lists the OQL macros your organization can use: its own macros plus Oden&#39;s global macros (&#x60;global: true&#x60;). Filter by exact &#x60;id&#x60;, exact &#x60;name&#x60;, or a case-insensitive &#x60;name_contains&#x60; substring; omit all filters to list every macro. Filters combine with AND. No match returns an empty list.  A macro&#39;s &#x60;id&#x60; is the &#x60;datasetId&#x60; Page Builder components reference, and the &#x60;macro_id&#x60; of turbine scheduled queries. Macros with a &#x60;returns&#x60; schema (&#x60;is_dataset: true&#x60;) are usable as Page Builder datasets.  Any user of the organization may search. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacrosRequest"></param>
        /// <returns>List&lt;OQLMacro&gt;</returns>
        List<OQLMacro> SearchOqlMacros(SearchOqlMacrosRequest searchOqlMacrosRequest);

        /// <summary>
        /// Search OQL macros
        /// </summary>
        /// <remarks>
        /// Lists the OQL macros your organization can use: its own macros plus Oden&#39;s global macros (&#x60;global: true&#x60;). Filter by exact &#x60;id&#x60;, exact &#x60;name&#x60;, or a case-insensitive &#x60;name_contains&#x60; substring; omit all filters to list every macro. Filters combine with AND. No match returns an empty list.  A macro&#39;s &#x60;id&#x60; is the &#x60;datasetId&#x60; Page Builder components reference, and the &#x60;macro_id&#x60; of turbine scheduled queries. Macros with a &#x60;returns&#x60; schema (&#x60;is_dataset: true&#x60;) are usable as Page Builder datasets.  Any user of the organization may search. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacrosRequest"></param>
        /// <returns>ApiResponse of List&lt;OQLMacro&gt;</returns>
        ApiResponse<List<OQLMacro>> SearchOqlMacrosWithHttpInfo(SearchOqlMacrosRequest searchOqlMacrosRequest);
        /// <summary>
        /// Create or update an OQL macro
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;expansion&#x60; are required. The macro is created in your organization. A name already used by another active macro of your organization is a 409; update that macro by &#x60;id&#x60; instead. Create is not idempotent: repeating it after a success returns 409.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value; send &#x60;description: \&quot;\&quot;&#x60; to clear the description, and &#x60;null&#x60; for &#x60;variables&#x60;, &#x60;returns&#x60; or &#x60;update_frequency&#x60; to clear them. Every update writes a new revision (see &#x60;search_oql_macro_revisions&#x60;). Another organization&#39;s macro is reported as not found. Updating a deleted macro is a 404.  &#x60;name&#x60; is the macro&#39;s call signature, e.g. &#x60;line_oee($line_id, $start, $end)&#x60;, and &#x60;expansion&#x60; is the OQL body, with &#x60;$variable&#x60; placeholders for the parameters. The body is not executed or validated here; run it with &#x60;run_oql_query&#x60; first. When a dashboard, page or scheduled query uses the macro, it runs with the permissions of the user viewing or running it.  Requires an organization admin token. Global macros (&#x60;global: true&#x60;) can be created, updated or deleted only by Oden admins, and only Oden admins can set &#x60;forge_enabled&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setOqlMacroRequest"></param>
        /// <returns>OQLMacro</returns>
        OQLMacro SetOqlMacro(SetOqlMacroRequest setOqlMacroRequest);

        /// <summary>
        /// Create or update an OQL macro
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;expansion&#x60; are required. The macro is created in your organization. A name already used by another active macro of your organization is a 409; update that macro by &#x60;id&#x60; instead. Create is not idempotent: repeating it after a success returns 409.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value; send &#x60;description: \&quot;\&quot;&#x60; to clear the description, and &#x60;null&#x60; for &#x60;variables&#x60;, &#x60;returns&#x60; or &#x60;update_frequency&#x60; to clear them. Every update writes a new revision (see &#x60;search_oql_macro_revisions&#x60;). Another organization&#39;s macro is reported as not found. Updating a deleted macro is a 404.  &#x60;name&#x60; is the macro&#39;s call signature, e.g. &#x60;line_oee($line_id, $start, $end)&#x60;, and &#x60;expansion&#x60; is the OQL body, with &#x60;$variable&#x60; placeholders for the parameters. The body is not executed or validated here; run it with &#x60;run_oql_query&#x60; first. When a dashboard, page or scheduled query uses the macro, it runs with the permissions of the user viewing or running it.  Requires an organization admin token. Global macros (&#x60;global: true&#x60;) can be created, updated or deleted only by Oden admins, and only Oden admins can set &#x60;forge_enabled&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setOqlMacroRequest"></param>
        /// <returns>ApiResponse of OQLMacro</returns>
        ApiResponse<OQLMacro> SetOqlMacroWithHttpInfo(SetOqlMacroRequest setOqlMacroRequest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IOQLApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Delete an OQL macro
        /// </summary>
        /// <remarks>
        /// Deletes a macro by &#x60;id&#x60; (required) and returns it as it was before deletion. A macro that is still in use, for example by a page, an app, a scheduled query or an OQL-generated metric, is not deleted: the call returns a 412 that says what uses it. Remove those uses first. The revision history is kept, and &#x60;search_oql_macro_revisions&#x60; still lists it. Deleting an already deleted macro, or another organization&#39;s macro, is a 404.  Requires an organization admin token; global macros can be deleted only by Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of OQLMacro</returns>
        System.Threading.Tasks.Task<OQLMacro> DeleteOqlMacroAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete an OQL macro
        /// </summary>
        /// <remarks>
        /// Deletes a macro by &#x60;id&#x60; (required) and returns it as it was before deletion. A macro that is still in use, for example by a page, an app, a scheduled query or an OQL-generated metric, is not deleted: the call returns a 412 that says what uses it. Remove those uses first. The revision history is kept, and &#x60;search_oql_macro_revisions&#x60; still lists it. Deleting an already deleted macro, or another organization&#39;s macro, is a 404.  Requires an organization admin token; global macros can be deleted only by Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (OQLMacro)</returns>
        System.Threading.Tasks.Task<ApiResponse<OQLMacro>> DeleteOqlMacroWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Restore an OQL macro to an earlier revision
        /// </summary>
        /// <remarks>
        /// Writes the &#x60;name&#x60;, &#x60;expansion&#x60;, &#x60;description&#x60;, &#x60;variables&#x60;, &#x60;returns&#x60; and &#x60;update_frequency&#x60; of revision &#x60;revision&#x60; of macro &#x60;id&#x60; as a new revision, and returns the macro after the restore. Earlier revisions are untouched, so a restore can itself be undone. &#x60;forge_enabled&#x60; keeps its current value. Both &#x60;id&#x60; and &#x60;revision&#x60; are required.  A deleted macro cannot be restored (400); create a new one with &#x60;set_oql_macro&#x60; from the revision&#39;s content instead. If the restored &#x60;name&#x60; is now used by another macro of your organization, the restore is a 409.  Requires an organization admin token; global macros can be restored only by Oden admins. Another organization&#39;s macro, or a revision that does not exist, is a 404. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restoreOqlMacroRevisionRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of OQLMacro</returns>
        System.Threading.Tasks.Task<OQLMacro> RestoreOqlMacroRevisionAsync(RestoreOqlMacroRevisionRequest restoreOqlMacroRevisionRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Restore an OQL macro to an earlier revision
        /// </summary>
        /// <remarks>
        /// Writes the &#x60;name&#x60;, &#x60;expansion&#x60;, &#x60;description&#x60;, &#x60;variables&#x60;, &#x60;returns&#x60; and &#x60;update_frequency&#x60; of revision &#x60;revision&#x60; of macro &#x60;id&#x60; as a new revision, and returns the macro after the restore. Earlier revisions are untouched, so a restore can itself be undone. &#x60;forge_enabled&#x60; keeps its current value. Both &#x60;id&#x60; and &#x60;revision&#x60; are required.  A deleted macro cannot be restored (400); create a new one with &#x60;set_oql_macro&#x60; from the revision&#39;s content instead. If the restored &#x60;name&#x60; is now used by another macro of your organization, the restore is a 409.  Requires an organization admin token; global macros can be restored only by Oden admins. Another organization&#39;s macro, or a revision that does not exist, is a 404. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restoreOqlMacroRevisionRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (OQLMacro)</returns>
        System.Threading.Tasks.Task<ApiResponse<OQLMacro>> RestoreOqlMacroRevisionWithHttpInfoAsync(RestoreOqlMacroRevisionRequest restoreOqlMacroRevisionRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Run an OQL query
        /// </summary>
        /// <remarks>
        /// Run an OQL (Oden Query Language) query.  For reference on writing OQL queries, see:  [https://platform.oden.app/knowledge/how-do-i-write-queries-in-oden-query-language-oql](https://platform.oden.app/knowledge/how-do-i-write-queries-in-oden-query-language-oql) 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="oQLQuery"></param>
        /// <param name="format">Format of the response. Can be &#x60;json&#x60;, &#x60;jsonextended&#x60; or &#x60;csv&#x60;. If unspecified, defaults to &#x60;jsonextended&#x60;.  (optional, default to json)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task RunOqlQueryAsync(OQLQuery oQLQuery, string format = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Run an OQL query
        /// </summary>
        /// <remarks>
        /// Run an OQL (Oden Query Language) query.  For reference on writing OQL queries, see:  [https://platform.oden.app/knowledge/how-do-i-write-queries-in-oden-query-language-oql](https://platform.oden.app/knowledge/how-do-i-write-queries-in-oden-query-language-oql) 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="oQLQuery"></param>
        /// <param name="format">Format of the response. Can be &#x60;json&#x60;, &#x60;jsonextended&#x60; or &#x60;csv&#x60;. If unspecified, defaults to &#x60;jsonextended&#x60;.  (optional, default to json)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> RunOqlQueryWithHttpInfoAsync(OQLQuery oQLQuery, string format = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List an OQL macro&#39;s revisions
        /// </summary>
        /// <remarks>
        /// Returns the revision history of one macro (&#x60;id&#x60; required), newest first, including deleted macros. Each revision carries the full macro content at that point, when it was in effect (&#x60;valid_from&#x60;/&#x60;valid_to&#x60;; &#x60;valid_to&#x60; is absent on the current revision) and who wrote it. The final revision of a deleted macro has &#x60;deleted: true&#x60;. &#x60;limit&#x60; caps how many are returned (default 20, maximum 200).  Use a &#x60;revision&#x60; number with &#x60;restore_oql_macro_revision&#x60; to roll back.  Any user of the organization may list revisions of its own and global macros; another organization&#39;s macro is a 404. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacroRevisionsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;OQLMacroRevision&gt;</returns>
        System.Threading.Tasks.Task<List<OQLMacroRevision>> SearchOqlMacroRevisionsAsync(SearchOqlMacroRevisionsRequest searchOqlMacroRevisionsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List an OQL macro&#39;s revisions
        /// </summary>
        /// <remarks>
        /// Returns the revision history of one macro (&#x60;id&#x60; required), newest first, including deleted macros. Each revision carries the full macro content at that point, when it was in effect (&#x60;valid_from&#x60;/&#x60;valid_to&#x60;; &#x60;valid_to&#x60; is absent on the current revision) and who wrote it. The final revision of a deleted macro has &#x60;deleted: true&#x60;. &#x60;limit&#x60; caps how many are returned (default 20, maximum 200).  Use a &#x60;revision&#x60; number with &#x60;restore_oql_macro_revision&#x60; to roll back.  Any user of the organization may list revisions of its own and global macros; another organization&#39;s macro is a 404. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacroRevisionsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;OQLMacroRevision&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<OQLMacroRevision>>> SearchOqlMacroRevisionsWithHttpInfoAsync(SearchOqlMacroRevisionsRequest searchOqlMacroRevisionsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search OQL macros
        /// </summary>
        /// <remarks>
        /// Lists the OQL macros your organization can use: its own macros plus Oden&#39;s global macros (&#x60;global: true&#x60;). Filter by exact &#x60;id&#x60;, exact &#x60;name&#x60;, or a case-insensitive &#x60;name_contains&#x60; substring; omit all filters to list every macro. Filters combine with AND. No match returns an empty list.  A macro&#39;s &#x60;id&#x60; is the &#x60;datasetId&#x60; Page Builder components reference, and the &#x60;macro_id&#x60; of turbine scheduled queries. Macros with a &#x60;returns&#x60; schema (&#x60;is_dataset: true&#x60;) are usable as Page Builder datasets.  Any user of the organization may search. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacrosRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;OQLMacro&gt;</returns>
        System.Threading.Tasks.Task<List<OQLMacro>> SearchOqlMacrosAsync(SearchOqlMacrosRequest searchOqlMacrosRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search OQL macros
        /// </summary>
        /// <remarks>
        /// Lists the OQL macros your organization can use: its own macros plus Oden&#39;s global macros (&#x60;global: true&#x60;). Filter by exact &#x60;id&#x60;, exact &#x60;name&#x60;, or a case-insensitive &#x60;name_contains&#x60; substring; omit all filters to list every macro. Filters combine with AND. No match returns an empty list.  A macro&#39;s &#x60;id&#x60; is the &#x60;datasetId&#x60; Page Builder components reference, and the &#x60;macro_id&#x60; of turbine scheduled queries. Macros with a &#x60;returns&#x60; schema (&#x60;is_dataset: true&#x60;) are usable as Page Builder datasets.  Any user of the organization may search. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacrosRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;OQLMacro&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<OQLMacro>>> SearchOqlMacrosWithHttpInfoAsync(SearchOqlMacrosRequest searchOqlMacrosRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update an OQL macro
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;expansion&#x60; are required. The macro is created in your organization. A name already used by another active macro of your organization is a 409; update that macro by &#x60;id&#x60; instead. Create is not idempotent: repeating it after a success returns 409.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value; send &#x60;description: \&quot;\&quot;&#x60; to clear the description, and &#x60;null&#x60; for &#x60;variables&#x60;, &#x60;returns&#x60; or &#x60;update_frequency&#x60; to clear them. Every update writes a new revision (see &#x60;search_oql_macro_revisions&#x60;). Another organization&#39;s macro is reported as not found. Updating a deleted macro is a 404.  &#x60;name&#x60; is the macro&#39;s call signature, e.g. &#x60;line_oee($line_id, $start, $end)&#x60;, and &#x60;expansion&#x60; is the OQL body, with &#x60;$variable&#x60; placeholders for the parameters. The body is not executed or validated here; run it with &#x60;run_oql_query&#x60; first. When a dashboard, page or scheduled query uses the macro, it runs with the permissions of the user viewing or running it.  Requires an organization admin token. Global macros (&#x60;global: true&#x60;) can be created, updated or deleted only by Oden admins, and only Oden admins can set &#x60;forge_enabled&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setOqlMacroRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of OQLMacro</returns>
        System.Threading.Tasks.Task<OQLMacro> SetOqlMacroAsync(SetOqlMacroRequest setOqlMacroRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update an OQL macro
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;expansion&#x60; are required. The macro is created in your organization. A name already used by another active macro of your organization is a 409; update that macro by &#x60;id&#x60; instead. Create is not idempotent: repeating it after a success returns 409.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value; send &#x60;description: \&quot;\&quot;&#x60; to clear the description, and &#x60;null&#x60; for &#x60;variables&#x60;, &#x60;returns&#x60; or &#x60;update_frequency&#x60; to clear them. Every update writes a new revision (see &#x60;search_oql_macro_revisions&#x60;). Another organization&#39;s macro is reported as not found. Updating a deleted macro is a 404.  &#x60;name&#x60; is the macro&#39;s call signature, e.g. &#x60;line_oee($line_id, $start, $end)&#x60;, and &#x60;expansion&#x60; is the OQL body, with &#x60;$variable&#x60; placeholders for the parameters. The body is not executed or validated here; run it with &#x60;run_oql_query&#x60; first. When a dashboard, page or scheduled query uses the macro, it runs with the permissions of the user viewing or running it.  Requires an organization admin token. Global macros (&#x60;global: true&#x60;) can be created, updated or deleted only by Oden admins, and only Oden admins can set &#x60;forge_enabled&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setOqlMacroRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (OQLMacro)</returns>
        System.Threading.Tasks.Task<ApiResponse<OQLMacro>> SetOqlMacroWithHttpInfoAsync(SetOqlMacroRequest setOqlMacroRequest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IOQLApi : IOQLApiSync, IOQLApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class OQLApi : IDisposable, IOQLApi
    {
        private Oden.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="OQLApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public OQLApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OQLApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public OQLApi(string basePath)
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
        /// Initializes a new instance of the <see cref="OQLApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public OQLApi(Oden.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="OQLApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public OQLApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OQLApi"/> class.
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
        public OQLApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="OQLApi"/> class using Configuration object.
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
        public OQLApi(HttpClient client, Oden.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="OQLApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public OQLApi(Oden.Client.ISynchronousClient client, Oden.Client.IAsynchronousClient asyncClient, Oden.Client.IReadableConfiguration configuration)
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
        /// Delete an OQL macro Deletes a macro by &#x60;id&#x60; (required) and returns it as it was before deletion. A macro that is still in use, for example by a page, an app, a scheduled query or an OQL-generated metric, is not deleted: the call returns a 412 that says what uses it. Remove those uses first. The revision history is kept, and &#x60;search_oql_macro_revisions&#x60; still lists it. Deleting an already deleted macro, or another organization&#39;s macro, is a 404.  Requires an organization admin token; global macros can be deleted only by Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>OQLMacro</returns>
        public OQLMacro DeleteOqlMacro(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            Oden.Client.ApiResponse<OQLMacro> localVarResponse = DeleteOqlMacroWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete an OQL macro Deletes a macro by &#x60;id&#x60; (required) and returns it as it was before deletion. A macro that is still in use, for example by a page, an app, a scheduled query or an OQL-generated metric, is not deleted: the call returns a 412 that says what uses it. Remove those uses first. The revision history is kept, and &#x60;search_oql_macro_revisions&#x60; still lists it. Deleting an already deleted macro, or another organization&#39;s macro, is a 404.  Requires an organization admin token; global macros can be deleted only by Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of OQLMacro</returns>
        public Oden.Client.ApiResponse<OQLMacro> DeleteOqlMacroWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling OQLApi->DeleteOqlMacro");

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
            var localVarResponse = this.Client.Post<OQLMacro>("/v2/oql_macro/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteOqlMacro", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete an OQL macro Deletes a macro by &#x60;id&#x60; (required) and returns it as it was before deletion. A macro that is still in use, for example by a page, an app, a scheduled query or an OQL-generated metric, is not deleted: the call returns a 412 that says what uses it. Remove those uses first. The revision history is kept, and &#x60;search_oql_macro_revisions&#x60; still lists it. Deleting an already deleted macro, or another organization&#39;s macro, is a 404.  Requires an organization admin token; global macros can be deleted only by Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of OQLMacro</returns>
        public async System.Threading.Tasks.Task<OQLMacro> DeleteOqlMacroAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<OQLMacro> localVarResponse = await DeleteOqlMacroWithHttpInfoAsync(searchUnmappedTagsRequestDevicesInner, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete an OQL macro Deletes a macro by &#x60;id&#x60; (required) and returns it as it was before deletion. A macro that is still in use, for example by a page, an app, a scheduled query or an OQL-generated metric, is not deleted: the call returns a 412 that says what uses it. Remove those uses first. The revision history is kept, and &#x60;search_oql_macro_revisions&#x60; still lists it. Deleting an already deleted macro, or another organization&#39;s macro, is a 404.  Requires an organization admin token; global macros can be deleted only by Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (OQLMacro)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<OQLMacro>> DeleteOqlMacroWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling OQLApi->DeleteOqlMacro");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<OQLMacro>("/v2/oql_macro/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteOqlMacro", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Restore an OQL macro to an earlier revision Writes the &#x60;name&#x60;, &#x60;expansion&#x60;, &#x60;description&#x60;, &#x60;variables&#x60;, &#x60;returns&#x60; and &#x60;update_frequency&#x60; of revision &#x60;revision&#x60; of macro &#x60;id&#x60; as a new revision, and returns the macro after the restore. Earlier revisions are untouched, so a restore can itself be undone. &#x60;forge_enabled&#x60; keeps its current value. Both &#x60;id&#x60; and &#x60;revision&#x60; are required.  A deleted macro cannot be restored (400); create a new one with &#x60;set_oql_macro&#x60; from the revision&#39;s content instead. If the restored &#x60;name&#x60; is now used by another macro of your organization, the restore is a 409.  Requires an organization admin token; global macros can be restored only by Oden admins. Another organization&#39;s macro, or a revision that does not exist, is a 404. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restoreOqlMacroRevisionRequest"></param>
        /// <returns>OQLMacro</returns>
        public OQLMacro RestoreOqlMacroRevision(RestoreOqlMacroRevisionRequest restoreOqlMacroRevisionRequest)
        {
            Oden.Client.ApiResponse<OQLMacro> localVarResponse = RestoreOqlMacroRevisionWithHttpInfo(restoreOqlMacroRevisionRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Restore an OQL macro to an earlier revision Writes the &#x60;name&#x60;, &#x60;expansion&#x60;, &#x60;description&#x60;, &#x60;variables&#x60;, &#x60;returns&#x60; and &#x60;update_frequency&#x60; of revision &#x60;revision&#x60; of macro &#x60;id&#x60; as a new revision, and returns the macro after the restore. Earlier revisions are untouched, so a restore can itself be undone. &#x60;forge_enabled&#x60; keeps its current value. Both &#x60;id&#x60; and &#x60;revision&#x60; are required.  A deleted macro cannot be restored (400); create a new one with &#x60;set_oql_macro&#x60; from the revision&#39;s content instead. If the restored &#x60;name&#x60; is now used by another macro of your organization, the restore is a 409.  Requires an organization admin token; global macros can be restored only by Oden admins. Another organization&#39;s macro, or a revision that does not exist, is a 404. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restoreOqlMacroRevisionRequest"></param>
        /// <returns>ApiResponse of OQLMacro</returns>
        public Oden.Client.ApiResponse<OQLMacro> RestoreOqlMacroRevisionWithHttpInfo(RestoreOqlMacroRevisionRequest restoreOqlMacroRevisionRequest)
        {
            // verify the required parameter 'restoreOqlMacroRevisionRequest' is set
            if (restoreOqlMacroRevisionRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'restoreOqlMacroRevisionRequest' when calling OQLApi->RestoreOqlMacroRevision");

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

            localVarRequestOptions.Data = restoreOqlMacroRevisionRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<OQLMacro>("/v2/oql_macro_revision/restore", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RestoreOqlMacroRevision", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Restore an OQL macro to an earlier revision Writes the &#x60;name&#x60;, &#x60;expansion&#x60;, &#x60;description&#x60;, &#x60;variables&#x60;, &#x60;returns&#x60; and &#x60;update_frequency&#x60; of revision &#x60;revision&#x60; of macro &#x60;id&#x60; as a new revision, and returns the macro after the restore. Earlier revisions are untouched, so a restore can itself be undone. &#x60;forge_enabled&#x60; keeps its current value. Both &#x60;id&#x60; and &#x60;revision&#x60; are required.  A deleted macro cannot be restored (400); create a new one with &#x60;set_oql_macro&#x60; from the revision&#39;s content instead. If the restored &#x60;name&#x60; is now used by another macro of your organization, the restore is a 409.  Requires an organization admin token; global macros can be restored only by Oden admins. Another organization&#39;s macro, or a revision that does not exist, is a 404. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restoreOqlMacroRevisionRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of OQLMacro</returns>
        public async System.Threading.Tasks.Task<OQLMacro> RestoreOqlMacroRevisionAsync(RestoreOqlMacroRevisionRequest restoreOqlMacroRevisionRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<OQLMacro> localVarResponse = await RestoreOqlMacroRevisionWithHttpInfoAsync(restoreOqlMacroRevisionRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Restore an OQL macro to an earlier revision Writes the &#x60;name&#x60;, &#x60;expansion&#x60;, &#x60;description&#x60;, &#x60;variables&#x60;, &#x60;returns&#x60; and &#x60;update_frequency&#x60; of revision &#x60;revision&#x60; of macro &#x60;id&#x60; as a new revision, and returns the macro after the restore. Earlier revisions are untouched, so a restore can itself be undone. &#x60;forge_enabled&#x60; keeps its current value. Both &#x60;id&#x60; and &#x60;revision&#x60; are required.  A deleted macro cannot be restored (400); create a new one with &#x60;set_oql_macro&#x60; from the revision&#39;s content instead. If the restored &#x60;name&#x60; is now used by another macro of your organization, the restore is a 409.  Requires an organization admin token; global macros can be restored only by Oden admins. Another organization&#39;s macro, or a revision that does not exist, is a 404. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restoreOqlMacroRevisionRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (OQLMacro)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<OQLMacro>> RestoreOqlMacroRevisionWithHttpInfoAsync(RestoreOqlMacroRevisionRequest restoreOqlMacroRevisionRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'restoreOqlMacroRevisionRequest' is set
            if (restoreOqlMacroRevisionRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'restoreOqlMacroRevisionRequest' when calling OQLApi->RestoreOqlMacroRevision");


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

            localVarRequestOptions.Data = restoreOqlMacroRevisionRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<OQLMacro>("/v2/oql_macro_revision/restore", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RestoreOqlMacroRevision", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Run an OQL query Run an OQL (Oden Query Language) query.  For reference on writing OQL queries, see:  [https://platform.oden.app/knowledge/how-do-i-write-queries-in-oden-query-language-oql](https://platform.oden.app/knowledge/how-do-i-write-queries-in-oden-query-language-oql) 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="oQLQuery"></param>
        /// <param name="format">Format of the response. Can be &#x60;json&#x60;, &#x60;jsonextended&#x60; or &#x60;csv&#x60;. If unspecified, defaults to &#x60;jsonextended&#x60;.  (optional, default to json)</param>
        /// <returns></returns>
        public void RunOqlQuery(OQLQuery oQLQuery, string format = default)
        {
            RunOqlQueryWithHttpInfo(oQLQuery, format);
        }

        /// <summary>
        /// Run an OQL query Run an OQL (Oden Query Language) query.  For reference on writing OQL queries, see:  [https://platform.oden.app/knowledge/how-do-i-write-queries-in-oden-query-language-oql](https://platform.oden.app/knowledge/how-do-i-write-queries-in-oden-query-language-oql) 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="oQLQuery"></param>
        /// <param name="format">Format of the response. Can be &#x60;json&#x60;, &#x60;jsonextended&#x60; or &#x60;csv&#x60;. If unspecified, defaults to &#x60;jsonextended&#x60;.  (optional, default to json)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public Oden.Client.ApiResponse<Object> RunOqlQueryWithHttpInfo(OQLQuery oQLQuery, string format = default)
        {
            // verify the required parameter 'oQLQuery' is set
            if (oQLQuery == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'oQLQuery' when calling OQLApi->RunOqlQuery");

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

            if (format != null)
            {
                localVarRequestOptions.QueryParameters.Add(Oden.Client.ClientUtils.ParameterToMultiMap("", "format", format));
            }
            localVarRequestOptions.Data = oQLQuery;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Object>("/v2/oql/query", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RunOqlQuery", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Run an OQL query Run an OQL (Oden Query Language) query.  For reference on writing OQL queries, see:  [https://platform.oden.app/knowledge/how-do-i-write-queries-in-oden-query-language-oql](https://platform.oden.app/knowledge/how-do-i-write-queries-in-oden-query-language-oql) 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="oQLQuery"></param>
        /// <param name="format">Format of the response. Can be &#x60;json&#x60;, &#x60;jsonextended&#x60; or &#x60;csv&#x60;. If unspecified, defaults to &#x60;jsonextended&#x60;.  (optional, default to json)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task RunOqlQueryAsync(OQLQuery oQLQuery, string format = default, System.Threading.CancellationToken cancellationToken = default)
        {
            await RunOqlQueryWithHttpInfoAsync(oQLQuery, format, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Run an OQL query Run an OQL (Oden Query Language) query.  For reference on writing OQL queries, see:  [https://platform.oden.app/knowledge/how-do-i-write-queries-in-oden-query-language-oql](https://platform.oden.app/knowledge/how-do-i-write-queries-in-oden-query-language-oql) 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="oQLQuery"></param>
        /// <param name="format">Format of the response. Can be &#x60;json&#x60;, &#x60;jsonextended&#x60; or &#x60;csv&#x60;. If unspecified, defaults to &#x60;jsonextended&#x60;.  (optional, default to json)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Object>> RunOqlQueryWithHttpInfoAsync(OQLQuery oQLQuery, string format = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'oQLQuery' is set
            if (oQLQuery == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'oQLQuery' when calling OQLApi->RunOqlQuery");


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

            if (format != null)
            {
                localVarRequestOptions.QueryParameters.Add(Oden.Client.ClientUtils.ParameterToMultiMap("", "format", format));
            }
            localVarRequestOptions.Data = oQLQuery;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Object>("/v2/oql/query", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RunOqlQuery", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List an OQL macro&#39;s revisions Returns the revision history of one macro (&#x60;id&#x60; required), newest first, including deleted macros. Each revision carries the full macro content at that point, when it was in effect (&#x60;valid_from&#x60;/&#x60;valid_to&#x60;; &#x60;valid_to&#x60; is absent on the current revision) and who wrote it. The final revision of a deleted macro has &#x60;deleted: true&#x60;. &#x60;limit&#x60; caps how many are returned (default 20, maximum 200).  Use a &#x60;revision&#x60; number with &#x60;restore_oql_macro_revision&#x60; to roll back.  Any user of the organization may list revisions of its own and global macros; another organization&#39;s macro is a 404. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacroRevisionsRequest"></param>
        /// <returns>List&lt;OQLMacroRevision&gt;</returns>
        public List<OQLMacroRevision> SearchOqlMacroRevisions(SearchOqlMacroRevisionsRequest searchOqlMacroRevisionsRequest)
        {
            Oden.Client.ApiResponse<List<OQLMacroRevision>> localVarResponse = SearchOqlMacroRevisionsWithHttpInfo(searchOqlMacroRevisionsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List an OQL macro&#39;s revisions Returns the revision history of one macro (&#x60;id&#x60; required), newest first, including deleted macros. Each revision carries the full macro content at that point, when it was in effect (&#x60;valid_from&#x60;/&#x60;valid_to&#x60;; &#x60;valid_to&#x60; is absent on the current revision) and who wrote it. The final revision of a deleted macro has &#x60;deleted: true&#x60;. &#x60;limit&#x60; caps how many are returned (default 20, maximum 200).  Use a &#x60;revision&#x60; number with &#x60;restore_oql_macro_revision&#x60; to roll back.  Any user of the organization may list revisions of its own and global macros; another organization&#39;s macro is a 404. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacroRevisionsRequest"></param>
        /// <returns>ApiResponse of List&lt;OQLMacroRevision&gt;</returns>
        public Oden.Client.ApiResponse<List<OQLMacroRevision>> SearchOqlMacroRevisionsWithHttpInfo(SearchOqlMacroRevisionsRequest searchOqlMacroRevisionsRequest)
        {
            // verify the required parameter 'searchOqlMacroRevisionsRequest' is set
            if (searchOqlMacroRevisionsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchOqlMacroRevisionsRequest' when calling OQLApi->SearchOqlMacroRevisions");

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
            var localVarResponse = this.Client.Post<List<OQLMacroRevision>>("/v2/oql_macro_revision/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchOqlMacroRevisions", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List an OQL macro&#39;s revisions Returns the revision history of one macro (&#x60;id&#x60; required), newest first, including deleted macros. Each revision carries the full macro content at that point, when it was in effect (&#x60;valid_from&#x60;/&#x60;valid_to&#x60;; &#x60;valid_to&#x60; is absent on the current revision) and who wrote it. The final revision of a deleted macro has &#x60;deleted: true&#x60;. &#x60;limit&#x60; caps how many are returned (default 20, maximum 200).  Use a &#x60;revision&#x60; number with &#x60;restore_oql_macro_revision&#x60; to roll back.  Any user of the organization may list revisions of its own and global macros; another organization&#39;s macro is a 404. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacroRevisionsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;OQLMacroRevision&gt;</returns>
        public async System.Threading.Tasks.Task<List<OQLMacroRevision>> SearchOqlMacroRevisionsAsync(SearchOqlMacroRevisionsRequest searchOqlMacroRevisionsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<OQLMacroRevision>> localVarResponse = await SearchOqlMacroRevisionsWithHttpInfoAsync(searchOqlMacroRevisionsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List an OQL macro&#39;s revisions Returns the revision history of one macro (&#x60;id&#x60; required), newest first, including deleted macros. Each revision carries the full macro content at that point, when it was in effect (&#x60;valid_from&#x60;/&#x60;valid_to&#x60;; &#x60;valid_to&#x60; is absent on the current revision) and who wrote it. The final revision of a deleted macro has &#x60;deleted: true&#x60;. &#x60;limit&#x60; caps how many are returned (default 20, maximum 200).  Use a &#x60;revision&#x60; number with &#x60;restore_oql_macro_revision&#x60; to roll back.  Any user of the organization may list revisions of its own and global macros; another organization&#39;s macro is a 404. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacroRevisionsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;OQLMacroRevision&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<OQLMacroRevision>>> SearchOqlMacroRevisionsWithHttpInfoAsync(SearchOqlMacroRevisionsRequest searchOqlMacroRevisionsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchOqlMacroRevisionsRequest' is set
            if (searchOqlMacroRevisionsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchOqlMacroRevisionsRequest' when calling OQLApi->SearchOqlMacroRevisions");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<OQLMacroRevision>>("/v2/oql_macro_revision/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchOqlMacroRevisions", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search OQL macros Lists the OQL macros your organization can use: its own macros plus Oden&#39;s global macros (&#x60;global: true&#x60;). Filter by exact &#x60;id&#x60;, exact &#x60;name&#x60;, or a case-insensitive &#x60;name_contains&#x60; substring; omit all filters to list every macro. Filters combine with AND. No match returns an empty list.  A macro&#39;s &#x60;id&#x60; is the &#x60;datasetId&#x60; Page Builder components reference, and the &#x60;macro_id&#x60; of turbine scheduled queries. Macros with a &#x60;returns&#x60; schema (&#x60;is_dataset: true&#x60;) are usable as Page Builder datasets.  Any user of the organization may search. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacrosRequest"></param>
        /// <returns>List&lt;OQLMacro&gt;</returns>
        public List<OQLMacro> SearchOqlMacros(SearchOqlMacrosRequest searchOqlMacrosRequest)
        {
            Oden.Client.ApiResponse<List<OQLMacro>> localVarResponse = SearchOqlMacrosWithHttpInfo(searchOqlMacrosRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search OQL macros Lists the OQL macros your organization can use: its own macros plus Oden&#39;s global macros (&#x60;global: true&#x60;). Filter by exact &#x60;id&#x60;, exact &#x60;name&#x60;, or a case-insensitive &#x60;name_contains&#x60; substring; omit all filters to list every macro. Filters combine with AND. No match returns an empty list.  A macro&#39;s &#x60;id&#x60; is the &#x60;datasetId&#x60; Page Builder components reference, and the &#x60;macro_id&#x60; of turbine scheduled queries. Macros with a &#x60;returns&#x60; schema (&#x60;is_dataset: true&#x60;) are usable as Page Builder datasets.  Any user of the organization may search. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacrosRequest"></param>
        /// <returns>ApiResponse of List&lt;OQLMacro&gt;</returns>
        public Oden.Client.ApiResponse<List<OQLMacro>> SearchOqlMacrosWithHttpInfo(SearchOqlMacrosRequest searchOqlMacrosRequest)
        {
            // verify the required parameter 'searchOqlMacrosRequest' is set
            if (searchOqlMacrosRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchOqlMacrosRequest' when calling OQLApi->SearchOqlMacros");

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

            localVarRequestOptions.Data = searchOqlMacrosRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<OQLMacro>>("/v2/oql_macro/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchOqlMacros", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search OQL macros Lists the OQL macros your organization can use: its own macros plus Oden&#39;s global macros (&#x60;global: true&#x60;). Filter by exact &#x60;id&#x60;, exact &#x60;name&#x60;, or a case-insensitive &#x60;name_contains&#x60; substring; omit all filters to list every macro. Filters combine with AND. No match returns an empty list.  A macro&#39;s &#x60;id&#x60; is the &#x60;datasetId&#x60; Page Builder components reference, and the &#x60;macro_id&#x60; of turbine scheduled queries. Macros with a &#x60;returns&#x60; schema (&#x60;is_dataset: true&#x60;) are usable as Page Builder datasets.  Any user of the organization may search. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacrosRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;OQLMacro&gt;</returns>
        public async System.Threading.Tasks.Task<List<OQLMacro>> SearchOqlMacrosAsync(SearchOqlMacrosRequest searchOqlMacrosRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<OQLMacro>> localVarResponse = await SearchOqlMacrosWithHttpInfoAsync(searchOqlMacrosRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search OQL macros Lists the OQL macros your organization can use: its own macros plus Oden&#39;s global macros (&#x60;global: true&#x60;). Filter by exact &#x60;id&#x60;, exact &#x60;name&#x60;, or a case-insensitive &#x60;name_contains&#x60; substring; omit all filters to list every macro. Filters combine with AND. No match returns an empty list.  A macro&#39;s &#x60;id&#x60; is the &#x60;datasetId&#x60; Page Builder components reference, and the &#x60;macro_id&#x60; of turbine scheduled queries. Macros with a &#x60;returns&#x60; schema (&#x60;is_dataset: true&#x60;) are usable as Page Builder datasets.  Any user of the organization may search. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchOqlMacrosRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;OQLMacro&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<OQLMacro>>> SearchOqlMacrosWithHttpInfoAsync(SearchOqlMacrosRequest searchOqlMacrosRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchOqlMacrosRequest' is set
            if (searchOqlMacrosRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchOqlMacrosRequest' when calling OQLApi->SearchOqlMacros");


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

            localVarRequestOptions.Data = searchOqlMacrosRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<OQLMacro>>("/v2/oql_macro/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchOqlMacros", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update an OQL macro **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;expansion&#x60; are required. The macro is created in your organization. A name already used by another active macro of your organization is a 409; update that macro by &#x60;id&#x60; instead. Create is not idempotent: repeating it after a success returns 409.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value; send &#x60;description: \&quot;\&quot;&#x60; to clear the description, and &#x60;null&#x60; for &#x60;variables&#x60;, &#x60;returns&#x60; or &#x60;update_frequency&#x60; to clear them. Every update writes a new revision (see &#x60;search_oql_macro_revisions&#x60;). Another organization&#39;s macro is reported as not found. Updating a deleted macro is a 404.  &#x60;name&#x60; is the macro&#39;s call signature, e.g. &#x60;line_oee($line_id, $start, $end)&#x60;, and &#x60;expansion&#x60; is the OQL body, with &#x60;$variable&#x60; placeholders for the parameters. The body is not executed or validated here; run it with &#x60;run_oql_query&#x60; first. When a dashboard, page or scheduled query uses the macro, it runs with the permissions of the user viewing or running it.  Requires an organization admin token. Global macros (&#x60;global: true&#x60;) can be created, updated or deleted only by Oden admins, and only Oden admins can set &#x60;forge_enabled&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setOqlMacroRequest"></param>
        /// <returns>OQLMacro</returns>
        public OQLMacro SetOqlMacro(SetOqlMacroRequest setOqlMacroRequest)
        {
            Oden.Client.ApiResponse<OQLMacro> localVarResponse = SetOqlMacroWithHttpInfo(setOqlMacroRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update an OQL macro **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;expansion&#x60; are required. The macro is created in your organization. A name already used by another active macro of your organization is a 409; update that macro by &#x60;id&#x60; instead. Create is not idempotent: repeating it after a success returns 409.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value; send &#x60;description: \&quot;\&quot;&#x60; to clear the description, and &#x60;null&#x60; for &#x60;variables&#x60;, &#x60;returns&#x60; or &#x60;update_frequency&#x60; to clear them. Every update writes a new revision (see &#x60;search_oql_macro_revisions&#x60;). Another organization&#39;s macro is reported as not found. Updating a deleted macro is a 404.  &#x60;name&#x60; is the macro&#39;s call signature, e.g. &#x60;line_oee($line_id, $start, $end)&#x60;, and &#x60;expansion&#x60; is the OQL body, with &#x60;$variable&#x60; placeholders for the parameters. The body is not executed or validated here; run it with &#x60;run_oql_query&#x60; first. When a dashboard, page or scheduled query uses the macro, it runs with the permissions of the user viewing or running it.  Requires an organization admin token. Global macros (&#x60;global: true&#x60;) can be created, updated or deleted only by Oden admins, and only Oden admins can set &#x60;forge_enabled&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setOqlMacroRequest"></param>
        /// <returns>ApiResponse of OQLMacro</returns>
        public Oden.Client.ApiResponse<OQLMacro> SetOqlMacroWithHttpInfo(SetOqlMacroRequest setOqlMacroRequest)
        {
            // verify the required parameter 'setOqlMacroRequest' is set
            if (setOqlMacroRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setOqlMacroRequest' when calling OQLApi->SetOqlMacro");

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

            localVarRequestOptions.Data = setOqlMacroRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<OQLMacro>("/v2/oql_macro/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetOqlMacro", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update an OQL macro **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;expansion&#x60; are required. The macro is created in your organization. A name already used by another active macro of your organization is a 409; update that macro by &#x60;id&#x60; instead. Create is not idempotent: repeating it after a success returns 409.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value; send &#x60;description: \&quot;\&quot;&#x60; to clear the description, and &#x60;null&#x60; for &#x60;variables&#x60;, &#x60;returns&#x60; or &#x60;update_frequency&#x60; to clear them. Every update writes a new revision (see &#x60;search_oql_macro_revisions&#x60;). Another organization&#39;s macro is reported as not found. Updating a deleted macro is a 404.  &#x60;name&#x60; is the macro&#39;s call signature, e.g. &#x60;line_oee($line_id, $start, $end)&#x60;, and &#x60;expansion&#x60; is the OQL body, with &#x60;$variable&#x60; placeholders for the parameters. The body is not executed or validated here; run it with &#x60;run_oql_query&#x60; first. When a dashboard, page or scheduled query uses the macro, it runs with the permissions of the user viewing or running it.  Requires an organization admin token. Global macros (&#x60;global: true&#x60;) can be created, updated or deleted only by Oden admins, and only Oden admins can set &#x60;forge_enabled&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setOqlMacroRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of OQLMacro</returns>
        public async System.Threading.Tasks.Task<OQLMacro> SetOqlMacroAsync(SetOqlMacroRequest setOqlMacroRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<OQLMacro> localVarResponse = await SetOqlMacroWithHttpInfoAsync(setOqlMacroRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update an OQL macro **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;expansion&#x60; are required. The macro is created in your organization. A name already used by another active macro of your organization is a 409; update that macro by &#x60;id&#x60; instead. Create is not idempotent: repeating it after a success returns 409.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value; send &#x60;description: \&quot;\&quot;&#x60; to clear the description, and &#x60;null&#x60; for &#x60;variables&#x60;, &#x60;returns&#x60; or &#x60;update_frequency&#x60; to clear them. Every update writes a new revision (see &#x60;search_oql_macro_revisions&#x60;). Another organization&#39;s macro is reported as not found. Updating a deleted macro is a 404.  &#x60;name&#x60; is the macro&#39;s call signature, e.g. &#x60;line_oee($line_id, $start, $end)&#x60;, and &#x60;expansion&#x60; is the OQL body, with &#x60;$variable&#x60; placeholders for the parameters. The body is not executed or validated here; run it with &#x60;run_oql_query&#x60; first. When a dashboard, page or scheduled query uses the macro, it runs with the permissions of the user viewing or running it.  Requires an organization admin token. Global macros (&#x60;global: true&#x60;) can be created, updated or deleted only by Oden admins, and only Oden admins can set &#x60;forge_enabled&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setOqlMacroRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (OQLMacro)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<OQLMacro>> SetOqlMacroWithHttpInfoAsync(SetOqlMacroRequest setOqlMacroRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setOqlMacroRequest' is set
            if (setOqlMacroRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setOqlMacroRequest' when calling OQLApi->SetOqlMacro");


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

            localVarRequestOptions.Data = setOqlMacroRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<OQLMacro>("/v2/oql_macro/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetOqlMacro", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
