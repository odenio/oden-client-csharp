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
    public interface IPagesApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Delete a page
        /// </summary>
        /// <remarks>
        /// Deletes a page and its components. The history is kept but the page no longer appears in searches and cannot be read or restored through the API. Deleting a page that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>SearchUnmappedTagsRequestDevicesInner</returns>
        SearchUnmappedTagsRequestDevicesInner DeletePage(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);

        /// <summary>
        /// Delete a page
        /// </summary>
        /// <remarks>
        /// Deletes a page and its components. The history is kept but the page no longer appears in searches and cannot be read or restored through the API. Deleting a page that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of SearchUnmappedTagsRequestDevicesInner</returns>
        ApiResponse<SearchUnmappedTagsRequestDevicesInner> DeletePageWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);
        /// <summary>
        /// Delete a page component template
        /// </summary>
        /// <remarks>
        /// Deletes one of your organization&#39;s component templates. Pages that copied its components keep them; a &#x60;templateLink&#x60; to it no longer resolves. Global templates can only be deleted by Oden admins.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>SearchUnmappedTagsRequestDevicesInner</returns>
        SearchUnmappedTagsRequestDevicesInner DeletePageComponentTemplate(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);

        /// <summary>
        /// Delete a page component template
        /// </summary>
        /// <remarks>
        /// Deletes one of your organization&#39;s component templates. Pages that copied its components keep them; a &#x60;templateLink&#x60; to it no longer resolves. Global templates can only be deleted by Oden admins.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of SearchUnmappedTagsRequestDevicesInner</returns>
        ApiResponse<SearchUnmappedTagsRequestDevicesInner> DeletePageComponentTemplateWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);
        /// <summary>
        /// Get a page&#39;s full configuration
        /// </summary>
        /// <remarks>
        /// Returns one page with its component tree, variables and config. Identify the page by &#x60;id&#x60; or by &#x60;url_slug&#x60;.  Which revision is returned: - default: the active (published) revision, which is what users see. - &#x60;draft: true&#x60;: the most recently written revision. This is an   unpublished draft when one has been saved since the last publish,   otherwise it is the active revision. Check &#x60;status&#x60;. - &#x60;revision: N&#x60;: that revision from the page&#39;s history (see   &#x60;search_page_revisions&#x60;).  &#x60;revision&#x60; and &#x60;draft&#x60; cannot be combined. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getPageRequest"></param>
        /// <returns>Page</returns>
        Page GetPage(GetPageRequest getPageRequest);

        /// <summary>
        /// Get a page&#39;s full configuration
        /// </summary>
        /// <remarks>
        /// Returns one page with its component tree, variables and config. Identify the page by &#x60;id&#x60; or by &#x60;url_slug&#x60;.  Which revision is returned: - default: the active (published) revision, which is what users see. - &#x60;draft: true&#x60;: the most recently written revision. This is an   unpublished draft when one has been saved since the last publish,   otherwise it is the active revision. Check &#x60;status&#x60;. - &#x60;revision: N&#x60;: that revision from the page&#39;s history (see   &#x60;search_page_revisions&#x60;).  &#x60;revision&#x60; and &#x60;draft&#x60; cannot be combined. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getPageRequest"></param>
        /// <returns>ApiResponse of Page</returns>
        ApiResponse<Page> GetPageWithHttpInfo(GetPageRequest getPageRequest);
        /// <summary>
        /// Publish a page revision
        /// </summary>
        /// <remarks>
        /// Makes a revision the active one users see. Omit &#x60;revision&#x60; to publish the latest revision (normally the draft saved with &#x60;set_page&#x60; &#x60;as_draft: true&#x60;). Publishing the revision that is already active is a no-op that returns the page.  To bring back an older, superseded revision use &#x60;restore_page_revision&#x60; instead, which copies it into a new revision.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="publishPageRequest"></param>
        /// <returns>Page</returns>
        Page PublishPage(PublishPageRequest publishPageRequest);

        /// <summary>
        /// Publish a page revision
        /// </summary>
        /// <remarks>
        /// Makes a revision the active one users see. Omit &#x60;revision&#x60; to publish the latest revision (normally the draft saved with &#x60;set_page&#x60; &#x60;as_draft: true&#x60;). Publishing the revision that is already active is a no-op that returns the page.  To bring back an older, superseded revision use &#x60;restore_page_revision&#x60; instead, which copies it into a new revision.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="publishPageRequest"></param>
        /// <returns>ApiResponse of Page</returns>
        ApiResponse<Page> PublishPageWithHttpInfo(PublishPageRequest publishPageRequest);
        /// <summary>
        /// Restore an earlier page revision
        /// </summary>
        /// <remarks>
        /// Copies revision &#x60;revision&#x60; (metadata and component tree) into a new revision of the page. History is kept: the restored content gets the next revision number. Published immediately unless &#x60;as_draft: true&#x60;. The same dataset and template checks as &#x60;set_page&#x60; apply.  &#x60;expected_revision&#x60; works as in &#x60;set_page&#x60;.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restorePageRevisionRequest"></param>
        /// <returns>Page</returns>
        Page RestorePageRevision(RestorePageRevisionRequest restorePageRevisionRequest);

        /// <summary>
        /// Restore an earlier page revision
        /// </summary>
        /// <remarks>
        /// Copies revision &#x60;revision&#x60; (metadata and component tree) into a new revision of the page. History is kept: the restored content gets the next revision number. Published immediately unless &#x60;as_draft: true&#x60;. The same dataset and template checks as &#x60;set_page&#x60; apply.  &#x60;expected_revision&#x60; works as in &#x60;set_page&#x60;.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restorePageRevisionRequest"></param>
        /// <returns>ApiResponse of Page</returns>
        ApiResponse<Page> RestorePageRevisionWithHttpInfo(RestorePageRevisionRequest restorePageRevisionRequest);
        /// <summary>
        /// Search page component templates
        /// </summary>
        /// <remarks>
        /// Lists the reusable component subtrees available to your organization: its own and Oden&#39;s global ones (&#x60;global: true&#x60;). Filter by &#x60;id&#x60; or by &#x60;name&#x60; (case-insensitive substring).  A template&#39;s &#x60;config&#x60; is normally &#x60;{\&quot;root_id\&quot;: \&quot;...\&quot;, \&quot;components\&quot;: [{\&quot;id\&quot;, \&quot;parent_id\&quot;, \&quot;type\&quot;, \&quot;parameters\&quot;}]}&#x60;. To use one, copy its components into a page with &#x60;set_page&#x60; (new ids are fine) and optionally set &#x60;templateLink: {\&quot;templateId\&quot;: \&quot;&lt;id&gt;\&quot;}&#x60; in the root component&#39;s &#x60;parameters&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <returns>List&lt;PageComponentTemplate&gt;</returns>
        List<PageComponentTemplate> SearchPageComponentTemplates(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine);

        /// <summary>
        /// Search page component templates
        /// </summary>
        /// <remarks>
        /// Lists the reusable component subtrees available to your organization: its own and Oden&#39;s global ones (&#x60;global: true&#x60;). Filter by &#x60;id&#x60; or by &#x60;name&#x60; (case-insensitive substring).  A template&#39;s &#x60;config&#x60; is normally &#x60;{\&quot;root_id\&quot;: \&quot;...\&quot;, \&quot;components\&quot;: [{\&quot;id\&quot;, \&quot;parent_id\&quot;, \&quot;type\&quot;, \&quot;parameters\&quot;}]}&#x60;. To use one, copy its components into a page with &#x60;set_page&#x60; (new ids are fine) and optionally set &#x60;templateLink: {\&quot;templateId\&quot;: \&quot;&lt;id&gt;\&quot;}&#x60; in the root component&#39;s &#x60;parameters&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <returns>ApiResponse of List&lt;PageComponentTemplate&gt;</returns>
        ApiResponse<List<PageComponentTemplate>> SearchPageComponentTemplatesWithHttpInfo(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine);
        /// <summary>
        /// List a page&#39;s revisions
        /// </summary>
        /// <remarks>
        /// Lists a page&#39;s revisions, newest first, without their components. Use &#x60;get_page&#x60; with &#x60;revision&#x60; to read one in full.  &#x60;status&#x60; is &#x60;active&#x60; for the published revision, &#x60;draft&#x60; for a revision saved as a draft and never published, and &#x60;inactive&#x60; for a revision that was active earlier and has been superseded. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchPageRevisionsRequest"></param>
        /// <returns>List&lt;PageRevision&gt;</returns>
        List<PageRevision> SearchPageRevisions(SearchPageRevisionsRequest searchPageRevisionsRequest);

        /// <summary>
        /// List a page&#39;s revisions
        /// </summary>
        /// <remarks>
        /// Lists a page&#39;s revisions, newest first, without their components. Use &#x60;get_page&#x60; with &#x60;revision&#x60; to read one in full.  &#x60;status&#x60; is &#x60;active&#x60; for the published revision, &#x60;draft&#x60; for a revision saved as a draft and never published, and &#x60;inactive&#x60; for a revision that was active earlier and has been superseded. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchPageRevisionsRequest"></param>
        /// <returns>ApiResponse of List&lt;PageRevision&gt;</returns>
        ApiResponse<List<PageRevision>> SearchPageRevisionsWithHttpInfo(SearchPageRevisionsRequest searchPageRevisionsRequest);
        /// <summary>
        /// Search page templates
        /// </summary>
        /// <remarks>
        /// Lists the whole-page templates available to your organization: its own and Oden&#39;s global ones (&#x60;global: true&#x60;). Filter by &#x60;id&#x60; or by &#x60;name&#x60; (case-insensitive substring). Read-only. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <returns>List&lt;PageTemplate&gt;</returns>
        List<PageTemplate> SearchPageTemplates(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine);

        /// <summary>
        /// Search page templates
        /// </summary>
        /// <remarks>
        /// Lists the whole-page templates available to your organization: its own and Oden&#39;s global ones (&#x60;global: true&#x60;). Filter by &#x60;id&#x60; or by &#x60;name&#x60; (case-insensitive substring). Read-only. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <returns>ApiResponse of List&lt;PageTemplate&gt;</returns>
        ApiResponse<List<PageTemplate>> SearchPageTemplatesWithHttpInfo(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine);
        /// <summary>
        /// Search Page Builder pages
        /// </summary>
        /// <remarks>
        /// Lists your organization&#39;s Page Builder pages (the successor to dashboards). Returns metadata only; use &#x60;get_page&#x60; for a page&#39;s components, variables and config.  Every filter is optional and they combine with AND: &#x60;id&#x60; and &#x60;url_slug&#x60; match exactly, &#x60;name&#x60; is a case-insensitive substring match, &#x60;label&#x60; matches any label value. Results are sorted by name.  Any user of the organization can read its pages. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchPagesRequest"></param>
        /// <returns>List&lt;Page&gt;</returns>
        List<Page> SearchPages(SearchPagesRequest searchPagesRequest);

        /// <summary>
        /// Search Page Builder pages
        /// </summary>
        /// <remarks>
        /// Lists your organization&#39;s Page Builder pages (the successor to dashboards). Returns metadata only; use &#x60;get_page&#x60; for a page&#39;s components, variables and config.  Every filter is optional and they combine with AND: &#x60;id&#x60; and &#x60;url_slug&#x60; match exactly, &#x60;name&#x60; is a case-insensitive substring match, &#x60;label&#x60; matches any label value. Results are sorted by name.  Any user of the organization can read its pages. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchPagesRequest"></param>
        /// <returns>ApiResponse of List&lt;Page&gt;</returns>
        ApiResponse<List<Page>> SearchPagesWithHttpInfo(SearchPagesRequest searchPagesRequest);
        /// <summary>
        /// Create a page, or save a new revision of one
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;url_slug&#x60; are required. The page is created in your organization and published immediately; &#x60;as_draft&#x60; and &#x60;expected_revision&#x60; are not accepted on create.  **Update** (with &#x60;id&#x60;): writes a new revision. Fields you omit keep their current value. With &#x60;as_draft: true&#x60; the revision is saved as a draft that users do not see until &#x60;publish_page&#x60;; drafts are based on the latest revision. Without it the revision is published immediately and is based on the active revision (an unpublished draft is left in history, not merged).  &#x60;components&#x60;, when sent, is the **whole** component tree and replaces the previous one; omit it to keep the current tree. To change one component, read the page with &#x60;get_page&#x60;, edit the tree, and send it back. An empty list is rejected.  Component ids: keep the &#x60;id&#x60; of components already on the page. For new components use a placeholder such as &#x60;\&quot;new:tile-1\&quot;&#x60; and refer to it from &#x60;parent_id&#x60; or from inside other components&#39; &#x60;parameters&#x60; (e.g. &#x60;childOrder&#x60;, layout entries); the server replaces it with a new UUID everywhere it appears as a whole string or object key, so pick a placeholder that is not otherwise used in &#x60;parameters&#x60;. Any id that is not already on this page is treated as a placeholder. The response carries the final ids. Every &#x60;parent_id&#x60; must name another component in the request.  Datasets: every &#x60;datasetId&#x60; inside component &#x60;parameters&#x60; must be the id of an OQL macro of the page&#39;s organization or a global macro, and every &#x60;templateLink.templateId&#x60; must be a component template of the page&#39;s organization or a global one.  &#x60;expected_revision&#x60; enables optimistic concurrency: the write is refused with 409 when the page&#39;s latest revision is not that number. The check runs just before the write and is not atomic with it.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setPageRequest"></param>
        /// <returns>Page</returns>
        Page SetPage(SetPageRequest setPageRequest);

        /// <summary>
        /// Create a page, or save a new revision of one
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;url_slug&#x60; are required. The page is created in your organization and published immediately; &#x60;as_draft&#x60; and &#x60;expected_revision&#x60; are not accepted on create.  **Update** (with &#x60;id&#x60;): writes a new revision. Fields you omit keep their current value. With &#x60;as_draft: true&#x60; the revision is saved as a draft that users do not see until &#x60;publish_page&#x60;; drafts are based on the latest revision. Without it the revision is published immediately and is based on the active revision (an unpublished draft is left in history, not merged).  &#x60;components&#x60;, when sent, is the **whole** component tree and replaces the previous one; omit it to keep the current tree. To change one component, read the page with &#x60;get_page&#x60;, edit the tree, and send it back. An empty list is rejected.  Component ids: keep the &#x60;id&#x60; of components already on the page. For new components use a placeholder such as &#x60;\&quot;new:tile-1\&quot;&#x60; and refer to it from &#x60;parent_id&#x60; or from inside other components&#39; &#x60;parameters&#x60; (e.g. &#x60;childOrder&#x60;, layout entries); the server replaces it with a new UUID everywhere it appears as a whole string or object key, so pick a placeholder that is not otherwise used in &#x60;parameters&#x60;. Any id that is not already on this page is treated as a placeholder. The response carries the final ids. Every &#x60;parent_id&#x60; must name another component in the request.  Datasets: every &#x60;datasetId&#x60; inside component &#x60;parameters&#x60; must be the id of an OQL macro of the page&#39;s organization or a global macro, and every &#x60;templateLink.templateId&#x60; must be a component template of the page&#39;s organization or a global one.  &#x60;expected_revision&#x60; enables optimistic concurrency: the write is refused with 409 when the page&#39;s latest revision is not that number. The check runs just before the write and is not atomic with it.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setPageRequest"></param>
        /// <returns>ApiResponse of Page</returns>
        ApiResponse<Page> SetPageWithHttpInfo(SetPageRequest setPageRequest);
        /// <summary>
        /// Create or update a page component template
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;config&#x60; are required. The template belongs to your organization, or is global when &#x60;global: true&#x60;.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. A template cannot move between your organization and global.  Every &#x60;datasetId&#x60; inside &#x60;config&#x60; must be an OQL macro of the template&#39;s organization or a global macro (global templates may only reference global macros).  Requires an organization admin token; global templates can only be written by Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="pageComponentTemplate"></param>
        /// <returns>PageComponentTemplate</returns>
        PageComponentTemplate SetPageComponentTemplate(PageComponentTemplate pageComponentTemplate);

        /// <summary>
        /// Create or update a page component template
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;config&#x60; are required. The template belongs to your organization, or is global when &#x60;global: true&#x60;.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. A template cannot move between your organization and global.  Every &#x60;datasetId&#x60; inside &#x60;config&#x60; must be an OQL macro of the template&#39;s organization or a global macro (global templates may only reference global macros).  Requires an organization admin token; global templates can only be written by Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="pageComponentTemplate"></param>
        /// <returns>ApiResponse of PageComponentTemplate</returns>
        ApiResponse<PageComponentTemplate> SetPageComponentTemplateWithHttpInfo(PageComponentTemplate pageComponentTemplate);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IPagesApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Delete a page
        /// </summary>
        /// <remarks>
        /// Deletes a page and its components. The history is kept but the page no longer appears in searches and cannot be read or restored through the API. Deleting a page that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchUnmappedTagsRequestDevicesInner</returns>
        System.Threading.Tasks.Task<SearchUnmappedTagsRequestDevicesInner> DeletePageAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a page
        /// </summary>
        /// <remarks>
        /// Deletes a page and its components. The history is kept but the page no longer appears in searches and cannot be read or restored through the API. Deleting a page that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchUnmappedTagsRequestDevicesInner)</returns>
        System.Threading.Tasks.Task<ApiResponse<SearchUnmappedTagsRequestDevicesInner>> DeletePageWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a page component template
        /// </summary>
        /// <remarks>
        /// Deletes one of your organization&#39;s component templates. Pages that copied its components keep them; a &#x60;templateLink&#x60; to it no longer resolves. Global templates can only be deleted by Oden admins.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchUnmappedTagsRequestDevicesInner</returns>
        System.Threading.Tasks.Task<SearchUnmappedTagsRequestDevicesInner> DeletePageComponentTemplateAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a page component template
        /// </summary>
        /// <remarks>
        /// Deletes one of your organization&#39;s component templates. Pages that copied its components keep them; a &#x60;templateLink&#x60; to it no longer resolves. Global templates can only be deleted by Oden admins.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchUnmappedTagsRequestDevicesInner)</returns>
        System.Threading.Tasks.Task<ApiResponse<SearchUnmappedTagsRequestDevicesInner>> DeletePageComponentTemplateWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a page&#39;s full configuration
        /// </summary>
        /// <remarks>
        /// Returns one page with its component tree, variables and config. Identify the page by &#x60;id&#x60; or by &#x60;url_slug&#x60;.  Which revision is returned: - default: the active (published) revision, which is what users see. - &#x60;draft: true&#x60;: the most recently written revision. This is an   unpublished draft when one has been saved since the last publish,   otherwise it is the active revision. Check &#x60;status&#x60;. - &#x60;revision: N&#x60;: that revision from the page&#39;s history (see   &#x60;search_page_revisions&#x60;).  &#x60;revision&#x60; and &#x60;draft&#x60; cannot be combined. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getPageRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Page</returns>
        System.Threading.Tasks.Task<Page> GetPageAsync(GetPageRequest getPageRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a page&#39;s full configuration
        /// </summary>
        /// <remarks>
        /// Returns one page with its component tree, variables and config. Identify the page by &#x60;id&#x60; or by &#x60;url_slug&#x60;.  Which revision is returned: - default: the active (published) revision, which is what users see. - &#x60;draft: true&#x60;: the most recently written revision. This is an   unpublished draft when one has been saved since the last publish,   otherwise it is the active revision. Check &#x60;status&#x60;. - &#x60;revision: N&#x60;: that revision from the page&#39;s history (see   &#x60;search_page_revisions&#x60;).  &#x60;revision&#x60; and &#x60;draft&#x60; cannot be combined. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getPageRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Page)</returns>
        System.Threading.Tasks.Task<ApiResponse<Page>> GetPageWithHttpInfoAsync(GetPageRequest getPageRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Publish a page revision
        /// </summary>
        /// <remarks>
        /// Makes a revision the active one users see. Omit &#x60;revision&#x60; to publish the latest revision (normally the draft saved with &#x60;set_page&#x60; &#x60;as_draft: true&#x60;). Publishing the revision that is already active is a no-op that returns the page.  To bring back an older, superseded revision use &#x60;restore_page_revision&#x60; instead, which copies it into a new revision.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="publishPageRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Page</returns>
        System.Threading.Tasks.Task<Page> PublishPageAsync(PublishPageRequest publishPageRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Publish a page revision
        /// </summary>
        /// <remarks>
        /// Makes a revision the active one users see. Omit &#x60;revision&#x60; to publish the latest revision (normally the draft saved with &#x60;set_page&#x60; &#x60;as_draft: true&#x60;). Publishing the revision that is already active is a no-op that returns the page.  To bring back an older, superseded revision use &#x60;restore_page_revision&#x60; instead, which copies it into a new revision.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="publishPageRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Page)</returns>
        System.Threading.Tasks.Task<ApiResponse<Page>> PublishPageWithHttpInfoAsync(PublishPageRequest publishPageRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Restore an earlier page revision
        /// </summary>
        /// <remarks>
        /// Copies revision &#x60;revision&#x60; (metadata and component tree) into a new revision of the page. History is kept: the restored content gets the next revision number. Published immediately unless &#x60;as_draft: true&#x60;. The same dataset and template checks as &#x60;set_page&#x60; apply.  &#x60;expected_revision&#x60; works as in &#x60;set_page&#x60;.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restorePageRevisionRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Page</returns>
        System.Threading.Tasks.Task<Page> RestorePageRevisionAsync(RestorePageRevisionRequest restorePageRevisionRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Restore an earlier page revision
        /// </summary>
        /// <remarks>
        /// Copies revision &#x60;revision&#x60; (metadata and component tree) into a new revision of the page. History is kept: the restored content gets the next revision number. Published immediately unless &#x60;as_draft: true&#x60;. The same dataset and template checks as &#x60;set_page&#x60; apply.  &#x60;expected_revision&#x60; works as in &#x60;set_page&#x60;.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restorePageRevisionRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Page)</returns>
        System.Threading.Tasks.Task<ApiResponse<Page>> RestorePageRevisionWithHttpInfoAsync(RestorePageRevisionRequest restorePageRevisionRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search page component templates
        /// </summary>
        /// <remarks>
        /// Lists the reusable component subtrees available to your organization: its own and Oden&#39;s global ones (&#x60;global: true&#x60;). Filter by &#x60;id&#x60; or by &#x60;name&#x60; (case-insensitive substring).  A template&#39;s &#x60;config&#x60; is normally &#x60;{\&quot;root_id\&quot;: \&quot;...\&quot;, \&quot;components\&quot;: [{\&quot;id\&quot;, \&quot;parent_id\&quot;, \&quot;type\&quot;, \&quot;parameters\&quot;}]}&#x60;. To use one, copy its components into a page with &#x60;set_page&#x60; (new ids are fine) and optionally set &#x60;templateLink: {\&quot;templateId\&quot;: \&quot;&lt;id&gt;\&quot;}&#x60; in the root component&#39;s &#x60;parameters&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PageComponentTemplate&gt;</returns>
        System.Threading.Tasks.Task<List<PageComponentTemplate>> SearchPageComponentTemplatesAsync(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search page component templates
        /// </summary>
        /// <remarks>
        /// Lists the reusable component subtrees available to your organization: its own and Oden&#39;s global ones (&#x60;global: true&#x60;). Filter by &#x60;id&#x60; or by &#x60;name&#x60; (case-insensitive substring).  A template&#39;s &#x60;config&#x60; is normally &#x60;{\&quot;root_id\&quot;: \&quot;...\&quot;, \&quot;components\&quot;: [{\&quot;id\&quot;, \&quot;parent_id\&quot;, \&quot;type\&quot;, \&quot;parameters\&quot;}]}&#x60;. To use one, copy its components into a page with &#x60;set_page&#x60; (new ids are fine) and optionally set &#x60;templateLink: {\&quot;templateId\&quot;: \&quot;&lt;id&gt;\&quot;}&#x60; in the root component&#39;s &#x60;parameters&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PageComponentTemplate&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<PageComponentTemplate>>> SearchPageComponentTemplatesWithHttpInfoAsync(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List a page&#39;s revisions
        /// </summary>
        /// <remarks>
        /// Lists a page&#39;s revisions, newest first, without their components. Use &#x60;get_page&#x60; with &#x60;revision&#x60; to read one in full.  &#x60;status&#x60; is &#x60;active&#x60; for the published revision, &#x60;draft&#x60; for a revision saved as a draft and never published, and &#x60;inactive&#x60; for a revision that was active earlier and has been superseded. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchPageRevisionsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PageRevision&gt;</returns>
        System.Threading.Tasks.Task<List<PageRevision>> SearchPageRevisionsAsync(SearchPageRevisionsRequest searchPageRevisionsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List a page&#39;s revisions
        /// </summary>
        /// <remarks>
        /// Lists a page&#39;s revisions, newest first, without their components. Use &#x60;get_page&#x60; with &#x60;revision&#x60; to read one in full.  &#x60;status&#x60; is &#x60;active&#x60; for the published revision, &#x60;draft&#x60; for a revision saved as a draft and never published, and &#x60;inactive&#x60; for a revision that was active earlier and has been superseded. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchPageRevisionsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PageRevision&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<PageRevision>>> SearchPageRevisionsWithHttpInfoAsync(SearchPageRevisionsRequest searchPageRevisionsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search page templates
        /// </summary>
        /// <remarks>
        /// Lists the whole-page templates available to your organization: its own and Oden&#39;s global ones (&#x60;global: true&#x60;). Filter by &#x60;id&#x60; or by &#x60;name&#x60; (case-insensitive substring). Read-only. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PageTemplate&gt;</returns>
        System.Threading.Tasks.Task<List<PageTemplate>> SearchPageTemplatesAsync(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search page templates
        /// </summary>
        /// <remarks>
        /// Lists the whole-page templates available to your organization: its own and Oden&#39;s global ones (&#x60;global: true&#x60;). Filter by &#x60;id&#x60; or by &#x60;name&#x60; (case-insensitive substring). Read-only. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PageTemplate&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<PageTemplate>>> SearchPageTemplatesWithHttpInfoAsync(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search Page Builder pages
        /// </summary>
        /// <remarks>
        /// Lists your organization&#39;s Page Builder pages (the successor to dashboards). Returns metadata only; use &#x60;get_page&#x60; for a page&#39;s components, variables and config.  Every filter is optional and they combine with AND: &#x60;id&#x60; and &#x60;url_slug&#x60; match exactly, &#x60;name&#x60; is a case-insensitive substring match, &#x60;label&#x60; matches any label value. Results are sorted by name.  Any user of the organization can read its pages. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchPagesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Page&gt;</returns>
        System.Threading.Tasks.Task<List<Page>> SearchPagesAsync(SearchPagesRequest searchPagesRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search Page Builder pages
        /// </summary>
        /// <remarks>
        /// Lists your organization&#39;s Page Builder pages (the successor to dashboards). Returns metadata only; use &#x60;get_page&#x60; for a page&#39;s components, variables and config.  Every filter is optional and they combine with AND: &#x60;id&#x60; and &#x60;url_slug&#x60; match exactly, &#x60;name&#x60; is a case-insensitive substring match, &#x60;label&#x60; matches any label value. Results are sorted by name.  Any user of the organization can read its pages. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchPagesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Page&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Page>>> SearchPagesWithHttpInfoAsync(SearchPagesRequest searchPagesRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a page, or save a new revision of one
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;url_slug&#x60; are required. The page is created in your organization and published immediately; &#x60;as_draft&#x60; and &#x60;expected_revision&#x60; are not accepted on create.  **Update** (with &#x60;id&#x60;): writes a new revision. Fields you omit keep their current value. With &#x60;as_draft: true&#x60; the revision is saved as a draft that users do not see until &#x60;publish_page&#x60;; drafts are based on the latest revision. Without it the revision is published immediately and is based on the active revision (an unpublished draft is left in history, not merged).  &#x60;components&#x60;, when sent, is the **whole** component tree and replaces the previous one; omit it to keep the current tree. To change one component, read the page with &#x60;get_page&#x60;, edit the tree, and send it back. An empty list is rejected.  Component ids: keep the &#x60;id&#x60; of components already on the page. For new components use a placeholder such as &#x60;\&quot;new:tile-1\&quot;&#x60; and refer to it from &#x60;parent_id&#x60; or from inside other components&#39; &#x60;parameters&#x60; (e.g. &#x60;childOrder&#x60;, layout entries); the server replaces it with a new UUID everywhere it appears as a whole string or object key, so pick a placeholder that is not otherwise used in &#x60;parameters&#x60;. Any id that is not already on this page is treated as a placeholder. The response carries the final ids. Every &#x60;parent_id&#x60; must name another component in the request.  Datasets: every &#x60;datasetId&#x60; inside component &#x60;parameters&#x60; must be the id of an OQL macro of the page&#39;s organization or a global macro, and every &#x60;templateLink.templateId&#x60; must be a component template of the page&#39;s organization or a global one.  &#x60;expected_revision&#x60; enables optimistic concurrency: the write is refused with 409 when the page&#39;s latest revision is not that number. The check runs just before the write and is not atomic with it.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setPageRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Page</returns>
        System.Threading.Tasks.Task<Page> SetPageAsync(SetPageRequest setPageRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a page, or save a new revision of one
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;url_slug&#x60; are required. The page is created in your organization and published immediately; &#x60;as_draft&#x60; and &#x60;expected_revision&#x60; are not accepted on create.  **Update** (with &#x60;id&#x60;): writes a new revision. Fields you omit keep their current value. With &#x60;as_draft: true&#x60; the revision is saved as a draft that users do not see until &#x60;publish_page&#x60;; drafts are based on the latest revision. Without it the revision is published immediately and is based on the active revision (an unpublished draft is left in history, not merged).  &#x60;components&#x60;, when sent, is the **whole** component tree and replaces the previous one; omit it to keep the current tree. To change one component, read the page with &#x60;get_page&#x60;, edit the tree, and send it back. An empty list is rejected.  Component ids: keep the &#x60;id&#x60; of components already on the page. For new components use a placeholder such as &#x60;\&quot;new:tile-1\&quot;&#x60; and refer to it from &#x60;parent_id&#x60; or from inside other components&#39; &#x60;parameters&#x60; (e.g. &#x60;childOrder&#x60;, layout entries); the server replaces it with a new UUID everywhere it appears as a whole string or object key, so pick a placeholder that is not otherwise used in &#x60;parameters&#x60;. Any id that is not already on this page is treated as a placeholder. The response carries the final ids. Every &#x60;parent_id&#x60; must name another component in the request.  Datasets: every &#x60;datasetId&#x60; inside component &#x60;parameters&#x60; must be the id of an OQL macro of the page&#39;s organization or a global macro, and every &#x60;templateLink.templateId&#x60; must be a component template of the page&#39;s organization or a global one.  &#x60;expected_revision&#x60; enables optimistic concurrency: the write is refused with 409 when the page&#39;s latest revision is not that number. The check runs just before the write and is not atomic with it.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setPageRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Page)</returns>
        System.Threading.Tasks.Task<ApiResponse<Page>> SetPageWithHttpInfoAsync(SetPageRequest setPageRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update a page component template
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;config&#x60; are required. The template belongs to your organization, or is global when &#x60;global: true&#x60;.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. A template cannot move between your organization and global.  Every &#x60;datasetId&#x60; inside &#x60;config&#x60; must be an OQL macro of the template&#39;s organization or a global macro (global templates may only reference global macros).  Requires an organization admin token; global templates can only be written by Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="pageComponentTemplate"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PageComponentTemplate</returns>
        System.Threading.Tasks.Task<PageComponentTemplate> SetPageComponentTemplateAsync(PageComponentTemplate pageComponentTemplate, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update a page component template
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;config&#x60; are required. The template belongs to your organization, or is global when &#x60;global: true&#x60;.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. A template cannot move between your organization and global.  Every &#x60;datasetId&#x60; inside &#x60;config&#x60; must be an OQL macro of the template&#39;s organization or a global macro (global templates may only reference global macros).  Requires an organization admin token; global templates can only be written by Oden admins. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="pageComponentTemplate"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PageComponentTemplate)</returns>
        System.Threading.Tasks.Task<ApiResponse<PageComponentTemplate>> SetPageComponentTemplateWithHttpInfoAsync(PageComponentTemplate pageComponentTemplate, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IPagesApi : IPagesApiSync, IPagesApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class PagesApi : IDisposable, IPagesApi
    {
        private Oden.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="PagesApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public PagesApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PagesApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public PagesApi(string basePath)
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
        /// Initializes a new instance of the <see cref="PagesApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public PagesApi(Oden.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="PagesApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public PagesApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PagesApi"/> class.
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
        public PagesApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="PagesApi"/> class using Configuration object.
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
        public PagesApi(HttpClient client, Oden.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="PagesApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public PagesApi(Oden.Client.ISynchronousClient client, Oden.Client.IAsynchronousClient asyncClient, Oden.Client.IReadableConfiguration configuration)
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
        /// Delete a page Deletes a page and its components. The history is kept but the page no longer appears in searches and cannot be read or restored through the API. Deleting a page that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>SearchUnmappedTagsRequestDevicesInner</returns>
        public SearchUnmappedTagsRequestDevicesInner DeletePage(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            Oden.Client.ApiResponse<SearchUnmappedTagsRequestDevicesInner> localVarResponse = DeletePageWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a page Deletes a page and its components. The history is kept but the page no longer appears in searches and cannot be read or restored through the API. Deleting a page that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of SearchUnmappedTagsRequestDevicesInner</returns>
        public Oden.Client.ApiResponse<SearchUnmappedTagsRequestDevicesInner> DeletePageWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling PagesApi->DeletePage");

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
            var localVarResponse = this.Client.Post<SearchUnmappedTagsRequestDevicesInner>("/v2/page/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeletePage", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a page Deletes a page and its components. The history is kept but the page no longer appears in searches and cannot be read or restored through the API. Deleting a page that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchUnmappedTagsRequestDevicesInner</returns>
        public async System.Threading.Tasks.Task<SearchUnmappedTagsRequestDevicesInner> DeletePageAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<SearchUnmappedTagsRequestDevicesInner> localVarResponse = await DeletePageWithHttpInfoAsync(searchUnmappedTagsRequestDevicesInner, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a page Deletes a page and its components. The history is kept but the page no longer appears in searches and cannot be read or restored through the API. Deleting a page that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchUnmappedTagsRequestDevicesInner)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<SearchUnmappedTagsRequestDevicesInner>> DeletePageWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling PagesApi->DeletePage");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<SearchUnmappedTagsRequestDevicesInner>("/v2/page/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeletePage", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a page component template Deletes one of your organization&#39;s component templates. Pages that copied its components keep them; a &#x60;templateLink&#x60; to it no longer resolves. Global templates can only be deleted by Oden admins.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>SearchUnmappedTagsRequestDevicesInner</returns>
        public SearchUnmappedTagsRequestDevicesInner DeletePageComponentTemplate(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            Oden.Client.ApiResponse<SearchUnmappedTagsRequestDevicesInner> localVarResponse = DeletePageComponentTemplateWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a page component template Deletes one of your organization&#39;s component templates. Pages that copied its components keep them; a &#x60;templateLink&#x60; to it no longer resolves. Global templates can only be deleted by Oden admins.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of SearchUnmappedTagsRequestDevicesInner</returns>
        public Oden.Client.ApiResponse<SearchUnmappedTagsRequestDevicesInner> DeletePageComponentTemplateWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling PagesApi->DeletePageComponentTemplate");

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
            var localVarResponse = this.Client.Post<SearchUnmappedTagsRequestDevicesInner>("/v2/page_component_template/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeletePageComponentTemplate", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a page component template Deletes one of your organization&#39;s component templates. Pages that copied its components keep them; a &#x60;templateLink&#x60; to it no longer resolves. Global templates can only be deleted by Oden admins.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchUnmappedTagsRequestDevicesInner</returns>
        public async System.Threading.Tasks.Task<SearchUnmappedTagsRequestDevicesInner> DeletePageComponentTemplateAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<SearchUnmappedTagsRequestDevicesInner> localVarResponse = await DeletePageComponentTemplateWithHttpInfoAsync(searchUnmappedTagsRequestDevicesInner, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a page component template Deletes one of your organization&#39;s component templates. Pages that copied its components keep them; a &#x60;templateLink&#x60; to it no longer resolves. Global templates can only be deleted by Oden admins.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchUnmappedTagsRequestDevicesInner)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<SearchUnmappedTagsRequestDevicesInner>> DeletePageComponentTemplateWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling PagesApi->DeletePageComponentTemplate");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<SearchUnmappedTagsRequestDevicesInner>("/v2/page_component_template/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeletePageComponentTemplate", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a page&#39;s full configuration Returns one page with its component tree, variables and config. Identify the page by &#x60;id&#x60; or by &#x60;url_slug&#x60;.  Which revision is returned: - default: the active (published) revision, which is what users see. - &#x60;draft: true&#x60;: the most recently written revision. This is an   unpublished draft when one has been saved since the last publish,   otherwise it is the active revision. Check &#x60;status&#x60;. - &#x60;revision: N&#x60;: that revision from the page&#39;s history (see   &#x60;search_page_revisions&#x60;).  &#x60;revision&#x60; and &#x60;draft&#x60; cannot be combined. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getPageRequest"></param>
        /// <returns>Page</returns>
        public Page GetPage(GetPageRequest getPageRequest)
        {
            Oden.Client.ApiResponse<Page> localVarResponse = GetPageWithHttpInfo(getPageRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a page&#39;s full configuration Returns one page with its component tree, variables and config. Identify the page by &#x60;id&#x60; or by &#x60;url_slug&#x60;.  Which revision is returned: - default: the active (published) revision, which is what users see. - &#x60;draft: true&#x60;: the most recently written revision. This is an   unpublished draft when one has been saved since the last publish,   otherwise it is the active revision. Check &#x60;status&#x60;. - &#x60;revision: N&#x60;: that revision from the page&#39;s history (see   &#x60;search_page_revisions&#x60;).  &#x60;revision&#x60; and &#x60;draft&#x60; cannot be combined. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getPageRequest"></param>
        /// <returns>ApiResponse of Page</returns>
        public Oden.Client.ApiResponse<Page> GetPageWithHttpInfo(GetPageRequest getPageRequest)
        {
            // verify the required parameter 'getPageRequest' is set
            if (getPageRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'getPageRequest' when calling PagesApi->GetPage");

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

            localVarRequestOptions.Data = getPageRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Page>("/v2/page/get", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPage", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a page&#39;s full configuration Returns one page with its component tree, variables and config. Identify the page by &#x60;id&#x60; or by &#x60;url_slug&#x60;.  Which revision is returned: - default: the active (published) revision, which is what users see. - &#x60;draft: true&#x60;: the most recently written revision. This is an   unpublished draft when one has been saved since the last publish,   otherwise it is the active revision. Check &#x60;status&#x60;. - &#x60;revision: N&#x60;: that revision from the page&#39;s history (see   &#x60;search_page_revisions&#x60;).  &#x60;revision&#x60; and &#x60;draft&#x60; cannot be combined. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getPageRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Page</returns>
        public async System.Threading.Tasks.Task<Page> GetPageAsync(GetPageRequest getPageRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<Page> localVarResponse = await GetPageWithHttpInfoAsync(getPageRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a page&#39;s full configuration Returns one page with its component tree, variables and config. Identify the page by &#x60;id&#x60; or by &#x60;url_slug&#x60;.  Which revision is returned: - default: the active (published) revision, which is what users see. - &#x60;draft: true&#x60;: the most recently written revision. This is an   unpublished draft when one has been saved since the last publish,   otherwise it is the active revision. Check &#x60;status&#x60;. - &#x60;revision: N&#x60;: that revision from the page&#39;s history (see   &#x60;search_page_revisions&#x60;).  &#x60;revision&#x60; and &#x60;draft&#x60; cannot be combined. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="getPageRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Page)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Page>> GetPageWithHttpInfoAsync(GetPageRequest getPageRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'getPageRequest' is set
            if (getPageRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'getPageRequest' when calling PagesApi->GetPage");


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

            localVarRequestOptions.Data = getPageRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Page>("/v2/page/get", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetPage", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Publish a page revision Makes a revision the active one users see. Omit &#x60;revision&#x60; to publish the latest revision (normally the draft saved with &#x60;set_page&#x60; &#x60;as_draft: true&#x60;). Publishing the revision that is already active is a no-op that returns the page.  To bring back an older, superseded revision use &#x60;restore_page_revision&#x60; instead, which copies it into a new revision.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="publishPageRequest"></param>
        /// <returns>Page</returns>
        public Page PublishPage(PublishPageRequest publishPageRequest)
        {
            Oden.Client.ApiResponse<Page> localVarResponse = PublishPageWithHttpInfo(publishPageRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Publish a page revision Makes a revision the active one users see. Omit &#x60;revision&#x60; to publish the latest revision (normally the draft saved with &#x60;set_page&#x60; &#x60;as_draft: true&#x60;). Publishing the revision that is already active is a no-op that returns the page.  To bring back an older, superseded revision use &#x60;restore_page_revision&#x60; instead, which copies it into a new revision.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="publishPageRequest"></param>
        /// <returns>ApiResponse of Page</returns>
        public Oden.Client.ApiResponse<Page> PublishPageWithHttpInfo(PublishPageRequest publishPageRequest)
        {
            // verify the required parameter 'publishPageRequest' is set
            if (publishPageRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'publishPageRequest' when calling PagesApi->PublishPage");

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

            localVarRequestOptions.Data = publishPageRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Page>("/v2/page/publish", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PublishPage", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Publish a page revision Makes a revision the active one users see. Omit &#x60;revision&#x60; to publish the latest revision (normally the draft saved with &#x60;set_page&#x60; &#x60;as_draft: true&#x60;). Publishing the revision that is already active is a no-op that returns the page.  To bring back an older, superseded revision use &#x60;restore_page_revision&#x60; instead, which copies it into a new revision.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="publishPageRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Page</returns>
        public async System.Threading.Tasks.Task<Page> PublishPageAsync(PublishPageRequest publishPageRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<Page> localVarResponse = await PublishPageWithHttpInfoAsync(publishPageRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Publish a page revision Makes a revision the active one users see. Omit &#x60;revision&#x60; to publish the latest revision (normally the draft saved with &#x60;set_page&#x60; &#x60;as_draft: true&#x60;). Publishing the revision that is already active is a no-op that returns the page.  To bring back an older, superseded revision use &#x60;restore_page_revision&#x60; instead, which copies it into a new revision.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="publishPageRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Page)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Page>> PublishPageWithHttpInfoAsync(PublishPageRequest publishPageRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'publishPageRequest' is set
            if (publishPageRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'publishPageRequest' when calling PagesApi->PublishPage");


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

            localVarRequestOptions.Data = publishPageRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Page>("/v2/page/publish", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PublishPage", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Restore an earlier page revision Copies revision &#x60;revision&#x60; (metadata and component tree) into a new revision of the page. History is kept: the restored content gets the next revision number. Published immediately unless &#x60;as_draft: true&#x60;. The same dataset and template checks as &#x60;set_page&#x60; apply.  &#x60;expected_revision&#x60; works as in &#x60;set_page&#x60;.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restorePageRevisionRequest"></param>
        /// <returns>Page</returns>
        public Page RestorePageRevision(RestorePageRevisionRequest restorePageRevisionRequest)
        {
            Oden.Client.ApiResponse<Page> localVarResponse = RestorePageRevisionWithHttpInfo(restorePageRevisionRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Restore an earlier page revision Copies revision &#x60;revision&#x60; (metadata and component tree) into a new revision of the page. History is kept: the restored content gets the next revision number. Published immediately unless &#x60;as_draft: true&#x60;. The same dataset and template checks as &#x60;set_page&#x60; apply.  &#x60;expected_revision&#x60; works as in &#x60;set_page&#x60;.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restorePageRevisionRequest"></param>
        /// <returns>ApiResponse of Page</returns>
        public Oden.Client.ApiResponse<Page> RestorePageRevisionWithHttpInfo(RestorePageRevisionRequest restorePageRevisionRequest)
        {
            // verify the required parameter 'restorePageRevisionRequest' is set
            if (restorePageRevisionRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'restorePageRevisionRequest' when calling PagesApi->RestorePageRevision");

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

            localVarRequestOptions.Data = restorePageRevisionRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Page>("/v2/page_revision/restore", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RestorePageRevision", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Restore an earlier page revision Copies revision &#x60;revision&#x60; (metadata and component tree) into a new revision of the page. History is kept: the restored content gets the next revision number. Published immediately unless &#x60;as_draft: true&#x60;. The same dataset and template checks as &#x60;set_page&#x60; apply.  &#x60;expected_revision&#x60; works as in &#x60;set_page&#x60;.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restorePageRevisionRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Page</returns>
        public async System.Threading.Tasks.Task<Page> RestorePageRevisionAsync(RestorePageRevisionRequest restorePageRevisionRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<Page> localVarResponse = await RestorePageRevisionWithHttpInfoAsync(restorePageRevisionRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Restore an earlier page revision Copies revision &#x60;revision&#x60; (metadata and component tree) into a new revision of the page. History is kept: the restored content gets the next revision number. Published immediately unless &#x60;as_draft: true&#x60;. The same dataset and template checks as &#x60;set_page&#x60; apply.  &#x60;expected_revision&#x60; works as in &#x60;set_page&#x60;.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="restorePageRevisionRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Page)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Page>> RestorePageRevisionWithHttpInfoAsync(RestorePageRevisionRequest restorePageRevisionRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'restorePageRevisionRequest' is set
            if (restorePageRevisionRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'restorePageRevisionRequest' when calling PagesApi->RestorePageRevision");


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

            localVarRequestOptions.Data = restorePageRevisionRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Page>("/v2/page_revision/restore", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("RestorePageRevision", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search page component templates Lists the reusable component subtrees available to your organization: its own and Oden&#39;s global ones (&#x60;global: true&#x60;). Filter by &#x60;id&#x60; or by &#x60;name&#x60; (case-insensitive substring).  A template&#39;s &#x60;config&#x60; is normally &#x60;{\&quot;root_id\&quot;: \&quot;...\&quot;, \&quot;components\&quot;: [{\&quot;id\&quot;, \&quot;parent_id\&quot;, \&quot;type\&quot;, \&quot;parameters\&quot;}]}&#x60;. To use one, copy its components into a page with &#x60;set_page&#x60; (new ids are fine) and optionally set &#x60;templateLink: {\&quot;templateId\&quot;: \&quot;&lt;id&gt;\&quot;}&#x60; in the root component&#39;s &#x60;parameters&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <returns>List&lt;PageComponentTemplate&gt;</returns>
        public List<PageComponentTemplate> SearchPageComponentTemplates(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine)
        {
            Oden.Client.ApiResponse<List<PageComponentTemplate>> localVarResponse = SearchPageComponentTemplatesWithHttpInfo(setCalculatedMetricRequestMachine);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search page component templates Lists the reusable component subtrees available to your organization: its own and Oden&#39;s global ones (&#x60;global: true&#x60;). Filter by &#x60;id&#x60; or by &#x60;name&#x60; (case-insensitive substring).  A template&#39;s &#x60;config&#x60; is normally &#x60;{\&quot;root_id\&quot;: \&quot;...\&quot;, \&quot;components\&quot;: [{\&quot;id\&quot;, \&quot;parent_id\&quot;, \&quot;type\&quot;, \&quot;parameters\&quot;}]}&#x60;. To use one, copy its components into a page with &#x60;set_page&#x60; (new ids are fine) and optionally set &#x60;templateLink: {\&quot;templateId\&quot;: \&quot;&lt;id&gt;\&quot;}&#x60; in the root component&#39;s &#x60;parameters&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <returns>ApiResponse of List&lt;PageComponentTemplate&gt;</returns>
        public Oden.Client.ApiResponse<List<PageComponentTemplate>> SearchPageComponentTemplatesWithHttpInfo(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine)
        {
            // verify the required parameter 'setCalculatedMetricRequestMachine' is set
            if (setCalculatedMetricRequestMachine == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setCalculatedMetricRequestMachine' when calling PagesApi->SearchPageComponentTemplates");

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
            var localVarResponse = this.Client.Post<List<PageComponentTemplate>>("/v2/page_component_template/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchPageComponentTemplates", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search page component templates Lists the reusable component subtrees available to your organization: its own and Oden&#39;s global ones (&#x60;global: true&#x60;). Filter by &#x60;id&#x60; or by &#x60;name&#x60; (case-insensitive substring).  A template&#39;s &#x60;config&#x60; is normally &#x60;{\&quot;root_id\&quot;: \&quot;...\&quot;, \&quot;components\&quot;: [{\&quot;id\&quot;, \&quot;parent_id\&quot;, \&quot;type\&quot;, \&quot;parameters\&quot;}]}&#x60;. To use one, copy its components into a page with &#x60;set_page&#x60; (new ids are fine) and optionally set &#x60;templateLink: {\&quot;templateId\&quot;: \&quot;&lt;id&gt;\&quot;}&#x60; in the root component&#39;s &#x60;parameters&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PageComponentTemplate&gt;</returns>
        public async System.Threading.Tasks.Task<List<PageComponentTemplate>> SearchPageComponentTemplatesAsync(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<PageComponentTemplate>> localVarResponse = await SearchPageComponentTemplatesWithHttpInfoAsync(setCalculatedMetricRequestMachine, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search page component templates Lists the reusable component subtrees available to your organization: its own and Oden&#39;s global ones (&#x60;global: true&#x60;). Filter by &#x60;id&#x60; or by &#x60;name&#x60; (case-insensitive substring).  A template&#39;s &#x60;config&#x60; is normally &#x60;{\&quot;root_id\&quot;: \&quot;...\&quot;, \&quot;components\&quot;: [{\&quot;id\&quot;, \&quot;parent_id\&quot;, \&quot;type\&quot;, \&quot;parameters\&quot;}]}&#x60;. To use one, copy its components into a page with &#x60;set_page&#x60; (new ids are fine) and optionally set &#x60;templateLink: {\&quot;templateId\&quot;: \&quot;&lt;id&gt;\&quot;}&#x60; in the root component&#39;s &#x60;parameters&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PageComponentTemplate&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<PageComponentTemplate>>> SearchPageComponentTemplatesWithHttpInfoAsync(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setCalculatedMetricRequestMachine' is set
            if (setCalculatedMetricRequestMachine == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setCalculatedMetricRequestMachine' when calling PagesApi->SearchPageComponentTemplates");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<PageComponentTemplate>>("/v2/page_component_template/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchPageComponentTemplates", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List a page&#39;s revisions Lists a page&#39;s revisions, newest first, without their components. Use &#x60;get_page&#x60; with &#x60;revision&#x60; to read one in full.  &#x60;status&#x60; is &#x60;active&#x60; for the published revision, &#x60;draft&#x60; for a revision saved as a draft and never published, and &#x60;inactive&#x60; for a revision that was active earlier and has been superseded. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchPageRevisionsRequest"></param>
        /// <returns>List&lt;PageRevision&gt;</returns>
        public List<PageRevision> SearchPageRevisions(SearchPageRevisionsRequest searchPageRevisionsRequest)
        {
            Oden.Client.ApiResponse<List<PageRevision>> localVarResponse = SearchPageRevisionsWithHttpInfo(searchPageRevisionsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List a page&#39;s revisions Lists a page&#39;s revisions, newest first, without their components. Use &#x60;get_page&#x60; with &#x60;revision&#x60; to read one in full.  &#x60;status&#x60; is &#x60;active&#x60; for the published revision, &#x60;draft&#x60; for a revision saved as a draft and never published, and &#x60;inactive&#x60; for a revision that was active earlier and has been superseded. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchPageRevisionsRequest"></param>
        /// <returns>ApiResponse of List&lt;PageRevision&gt;</returns>
        public Oden.Client.ApiResponse<List<PageRevision>> SearchPageRevisionsWithHttpInfo(SearchPageRevisionsRequest searchPageRevisionsRequest)
        {
            // verify the required parameter 'searchPageRevisionsRequest' is set
            if (searchPageRevisionsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchPageRevisionsRequest' when calling PagesApi->SearchPageRevisions");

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

            localVarRequestOptions.Data = searchPageRevisionsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<PageRevision>>("/v2/page_revision/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchPageRevisions", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List a page&#39;s revisions Lists a page&#39;s revisions, newest first, without their components. Use &#x60;get_page&#x60; with &#x60;revision&#x60; to read one in full.  &#x60;status&#x60; is &#x60;active&#x60; for the published revision, &#x60;draft&#x60; for a revision saved as a draft and never published, and &#x60;inactive&#x60; for a revision that was active earlier and has been superseded. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchPageRevisionsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PageRevision&gt;</returns>
        public async System.Threading.Tasks.Task<List<PageRevision>> SearchPageRevisionsAsync(SearchPageRevisionsRequest searchPageRevisionsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<PageRevision>> localVarResponse = await SearchPageRevisionsWithHttpInfoAsync(searchPageRevisionsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List a page&#39;s revisions Lists a page&#39;s revisions, newest first, without their components. Use &#x60;get_page&#x60; with &#x60;revision&#x60; to read one in full.  &#x60;status&#x60; is &#x60;active&#x60; for the published revision, &#x60;draft&#x60; for a revision saved as a draft and never published, and &#x60;inactive&#x60; for a revision that was active earlier and has been superseded. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchPageRevisionsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PageRevision&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<PageRevision>>> SearchPageRevisionsWithHttpInfoAsync(SearchPageRevisionsRequest searchPageRevisionsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchPageRevisionsRequest' is set
            if (searchPageRevisionsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchPageRevisionsRequest' when calling PagesApi->SearchPageRevisions");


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

            localVarRequestOptions.Data = searchPageRevisionsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<PageRevision>>("/v2/page_revision/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchPageRevisions", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search page templates Lists the whole-page templates available to your organization: its own and Oden&#39;s global ones (&#x60;global: true&#x60;). Filter by &#x60;id&#x60; or by &#x60;name&#x60; (case-insensitive substring). Read-only. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <returns>List&lt;PageTemplate&gt;</returns>
        public List<PageTemplate> SearchPageTemplates(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine)
        {
            Oden.Client.ApiResponse<List<PageTemplate>> localVarResponse = SearchPageTemplatesWithHttpInfo(setCalculatedMetricRequestMachine);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search page templates Lists the whole-page templates available to your organization: its own and Oden&#39;s global ones (&#x60;global: true&#x60;). Filter by &#x60;id&#x60; or by &#x60;name&#x60; (case-insensitive substring). Read-only. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <returns>ApiResponse of List&lt;PageTemplate&gt;</returns>
        public Oden.Client.ApiResponse<List<PageTemplate>> SearchPageTemplatesWithHttpInfo(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine)
        {
            // verify the required parameter 'setCalculatedMetricRequestMachine' is set
            if (setCalculatedMetricRequestMachine == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setCalculatedMetricRequestMachine' when calling PagesApi->SearchPageTemplates");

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
            var localVarResponse = this.Client.Post<List<PageTemplate>>("/v2/page_template/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchPageTemplates", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search page templates Lists the whole-page templates available to your organization: its own and Oden&#39;s global ones (&#x60;global: true&#x60;). Filter by &#x60;id&#x60; or by &#x60;name&#x60; (case-insensitive substring). Read-only. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;PageTemplate&gt;</returns>
        public async System.Threading.Tasks.Task<List<PageTemplate>> SearchPageTemplatesAsync(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<PageTemplate>> localVarResponse = await SearchPageTemplatesWithHttpInfoAsync(setCalculatedMetricRequestMachine, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search page templates Lists the whole-page templates available to your organization: its own and Oden&#39;s global ones (&#x60;global: true&#x60;). Filter by &#x60;id&#x60; or by &#x60;name&#x60; (case-insensitive substring). Read-only. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;PageTemplate&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<PageTemplate>>> SearchPageTemplatesWithHttpInfoAsync(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setCalculatedMetricRequestMachine' is set
            if (setCalculatedMetricRequestMachine == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setCalculatedMetricRequestMachine' when calling PagesApi->SearchPageTemplates");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<PageTemplate>>("/v2/page_template/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchPageTemplates", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search Page Builder pages Lists your organization&#39;s Page Builder pages (the successor to dashboards). Returns metadata only; use &#x60;get_page&#x60; for a page&#39;s components, variables and config.  Every filter is optional and they combine with AND: &#x60;id&#x60; and &#x60;url_slug&#x60; match exactly, &#x60;name&#x60; is a case-insensitive substring match, &#x60;label&#x60; matches any label value. Results are sorted by name.  Any user of the organization can read its pages. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchPagesRequest"></param>
        /// <returns>List&lt;Page&gt;</returns>
        public List<Page> SearchPages(SearchPagesRequest searchPagesRequest)
        {
            Oden.Client.ApiResponse<List<Page>> localVarResponse = SearchPagesWithHttpInfo(searchPagesRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search Page Builder pages Lists your organization&#39;s Page Builder pages (the successor to dashboards). Returns metadata only; use &#x60;get_page&#x60; for a page&#39;s components, variables and config.  Every filter is optional and they combine with AND: &#x60;id&#x60; and &#x60;url_slug&#x60; match exactly, &#x60;name&#x60; is a case-insensitive substring match, &#x60;label&#x60; matches any label value. Results are sorted by name.  Any user of the organization can read its pages. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchPagesRequest"></param>
        /// <returns>ApiResponse of List&lt;Page&gt;</returns>
        public Oden.Client.ApiResponse<List<Page>> SearchPagesWithHttpInfo(SearchPagesRequest searchPagesRequest)
        {
            // verify the required parameter 'searchPagesRequest' is set
            if (searchPagesRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchPagesRequest' when calling PagesApi->SearchPages");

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

            localVarRequestOptions.Data = searchPagesRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<Page>>("/v2/page/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchPages", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search Page Builder pages Lists your organization&#39;s Page Builder pages (the successor to dashboards). Returns metadata only; use &#x60;get_page&#x60; for a page&#39;s components, variables and config.  Every filter is optional and they combine with AND: &#x60;id&#x60; and &#x60;url_slug&#x60; match exactly, &#x60;name&#x60; is a case-insensitive substring match, &#x60;label&#x60; matches any label value. Results are sorted by name.  Any user of the organization can read its pages. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchPagesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Page&gt;</returns>
        public async System.Threading.Tasks.Task<List<Page>> SearchPagesAsync(SearchPagesRequest searchPagesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<Page>> localVarResponse = await SearchPagesWithHttpInfoAsync(searchPagesRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search Page Builder pages Lists your organization&#39;s Page Builder pages (the successor to dashboards). Returns metadata only; use &#x60;get_page&#x60; for a page&#39;s components, variables and config.  Every filter is optional and they combine with AND: &#x60;id&#x60; and &#x60;url_slug&#x60; match exactly, &#x60;name&#x60; is a case-insensitive substring match, &#x60;label&#x60; matches any label value. Results are sorted by name.  Any user of the organization can read its pages. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchPagesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Page&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<Page>>> SearchPagesWithHttpInfoAsync(SearchPagesRequest searchPagesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchPagesRequest' is set
            if (searchPagesRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchPagesRequest' when calling PagesApi->SearchPages");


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

            localVarRequestOptions.Data = searchPagesRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Page>>("/v2/page/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchPages", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a page, or save a new revision of one **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;url_slug&#x60; are required. The page is created in your organization and published immediately; &#x60;as_draft&#x60; and &#x60;expected_revision&#x60; are not accepted on create.  **Update** (with &#x60;id&#x60;): writes a new revision. Fields you omit keep their current value. With &#x60;as_draft: true&#x60; the revision is saved as a draft that users do not see until &#x60;publish_page&#x60;; drafts are based on the latest revision. Without it the revision is published immediately and is based on the active revision (an unpublished draft is left in history, not merged).  &#x60;components&#x60;, when sent, is the **whole** component tree and replaces the previous one; omit it to keep the current tree. To change one component, read the page with &#x60;get_page&#x60;, edit the tree, and send it back. An empty list is rejected.  Component ids: keep the &#x60;id&#x60; of components already on the page. For new components use a placeholder such as &#x60;\&quot;new:tile-1\&quot;&#x60; and refer to it from &#x60;parent_id&#x60; or from inside other components&#39; &#x60;parameters&#x60; (e.g. &#x60;childOrder&#x60;, layout entries); the server replaces it with a new UUID everywhere it appears as a whole string or object key, so pick a placeholder that is not otherwise used in &#x60;parameters&#x60;. Any id that is not already on this page is treated as a placeholder. The response carries the final ids. Every &#x60;parent_id&#x60; must name another component in the request.  Datasets: every &#x60;datasetId&#x60; inside component &#x60;parameters&#x60; must be the id of an OQL macro of the page&#39;s organization or a global macro, and every &#x60;templateLink.templateId&#x60; must be a component template of the page&#39;s organization or a global one.  &#x60;expected_revision&#x60; enables optimistic concurrency: the write is refused with 409 when the page&#39;s latest revision is not that number. The check runs just before the write and is not atomic with it.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setPageRequest"></param>
        /// <returns>Page</returns>
        public Page SetPage(SetPageRequest setPageRequest)
        {
            Oden.Client.ApiResponse<Page> localVarResponse = SetPageWithHttpInfo(setPageRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a page, or save a new revision of one **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;url_slug&#x60; are required. The page is created in your organization and published immediately; &#x60;as_draft&#x60; and &#x60;expected_revision&#x60; are not accepted on create.  **Update** (with &#x60;id&#x60;): writes a new revision. Fields you omit keep their current value. With &#x60;as_draft: true&#x60; the revision is saved as a draft that users do not see until &#x60;publish_page&#x60;; drafts are based on the latest revision. Without it the revision is published immediately and is based on the active revision (an unpublished draft is left in history, not merged).  &#x60;components&#x60;, when sent, is the **whole** component tree and replaces the previous one; omit it to keep the current tree. To change one component, read the page with &#x60;get_page&#x60;, edit the tree, and send it back. An empty list is rejected.  Component ids: keep the &#x60;id&#x60; of components already on the page. For new components use a placeholder such as &#x60;\&quot;new:tile-1\&quot;&#x60; and refer to it from &#x60;parent_id&#x60; or from inside other components&#39; &#x60;parameters&#x60; (e.g. &#x60;childOrder&#x60;, layout entries); the server replaces it with a new UUID everywhere it appears as a whole string or object key, so pick a placeholder that is not otherwise used in &#x60;parameters&#x60;. Any id that is not already on this page is treated as a placeholder. The response carries the final ids. Every &#x60;parent_id&#x60; must name another component in the request.  Datasets: every &#x60;datasetId&#x60; inside component &#x60;parameters&#x60; must be the id of an OQL macro of the page&#39;s organization or a global macro, and every &#x60;templateLink.templateId&#x60; must be a component template of the page&#39;s organization or a global one.  &#x60;expected_revision&#x60; enables optimistic concurrency: the write is refused with 409 when the page&#39;s latest revision is not that number. The check runs just before the write and is not atomic with it.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setPageRequest"></param>
        /// <returns>ApiResponse of Page</returns>
        public Oden.Client.ApiResponse<Page> SetPageWithHttpInfo(SetPageRequest setPageRequest)
        {
            // verify the required parameter 'setPageRequest' is set
            if (setPageRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setPageRequest' when calling PagesApi->SetPage");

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

            localVarRequestOptions.Data = setPageRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Page>("/v2/page/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetPage", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a page, or save a new revision of one **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;url_slug&#x60; are required. The page is created in your organization and published immediately; &#x60;as_draft&#x60; and &#x60;expected_revision&#x60; are not accepted on create.  **Update** (with &#x60;id&#x60;): writes a new revision. Fields you omit keep their current value. With &#x60;as_draft: true&#x60; the revision is saved as a draft that users do not see until &#x60;publish_page&#x60;; drafts are based on the latest revision. Without it the revision is published immediately and is based on the active revision (an unpublished draft is left in history, not merged).  &#x60;components&#x60;, when sent, is the **whole** component tree and replaces the previous one; omit it to keep the current tree. To change one component, read the page with &#x60;get_page&#x60;, edit the tree, and send it back. An empty list is rejected.  Component ids: keep the &#x60;id&#x60; of components already on the page. For new components use a placeholder such as &#x60;\&quot;new:tile-1\&quot;&#x60; and refer to it from &#x60;parent_id&#x60; or from inside other components&#39; &#x60;parameters&#x60; (e.g. &#x60;childOrder&#x60;, layout entries); the server replaces it with a new UUID everywhere it appears as a whole string or object key, so pick a placeholder that is not otherwise used in &#x60;parameters&#x60;. Any id that is not already on this page is treated as a placeholder. The response carries the final ids. Every &#x60;parent_id&#x60; must name another component in the request.  Datasets: every &#x60;datasetId&#x60; inside component &#x60;parameters&#x60; must be the id of an OQL macro of the page&#39;s organization or a global macro, and every &#x60;templateLink.templateId&#x60; must be a component template of the page&#39;s organization or a global one.  &#x60;expected_revision&#x60; enables optimistic concurrency: the write is refused with 409 when the page&#39;s latest revision is not that number. The check runs just before the write and is not atomic with it.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setPageRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Page</returns>
        public async System.Threading.Tasks.Task<Page> SetPageAsync(SetPageRequest setPageRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<Page> localVarResponse = await SetPageWithHttpInfoAsync(setPageRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a page, or save a new revision of one **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;url_slug&#x60; are required. The page is created in your organization and published immediately; &#x60;as_draft&#x60; and &#x60;expected_revision&#x60; are not accepted on create.  **Update** (with &#x60;id&#x60;): writes a new revision. Fields you omit keep their current value. With &#x60;as_draft: true&#x60; the revision is saved as a draft that users do not see until &#x60;publish_page&#x60;; drafts are based on the latest revision. Without it the revision is published immediately and is based on the active revision (an unpublished draft is left in history, not merged).  &#x60;components&#x60;, when sent, is the **whole** component tree and replaces the previous one; omit it to keep the current tree. To change one component, read the page with &#x60;get_page&#x60;, edit the tree, and send it back. An empty list is rejected.  Component ids: keep the &#x60;id&#x60; of components already on the page. For new components use a placeholder such as &#x60;\&quot;new:tile-1\&quot;&#x60; and refer to it from &#x60;parent_id&#x60; or from inside other components&#39; &#x60;parameters&#x60; (e.g. &#x60;childOrder&#x60;, layout entries); the server replaces it with a new UUID everywhere it appears as a whole string or object key, so pick a placeholder that is not otherwise used in &#x60;parameters&#x60;. Any id that is not already on this page is treated as a placeholder. The response carries the final ids. Every &#x60;parent_id&#x60; must name another component in the request.  Datasets: every &#x60;datasetId&#x60; inside component &#x60;parameters&#x60; must be the id of an OQL macro of the page&#39;s organization or a global macro, and every &#x60;templateLink.templateId&#x60; must be a component template of the page&#39;s organization or a global one.  &#x60;expected_revision&#x60; enables optimistic concurrency: the write is refused with 409 when the page&#39;s latest revision is not that number. The check runs just before the write and is not atomic with it.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setPageRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Page)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Page>> SetPageWithHttpInfoAsync(SetPageRequest setPageRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setPageRequest' is set
            if (setPageRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setPageRequest' when calling PagesApi->SetPage");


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

            localVarRequestOptions.Data = setPageRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Page>("/v2/page/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetPage", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a page component template **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;config&#x60; are required. The template belongs to your organization, or is global when &#x60;global: true&#x60;.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. A template cannot move between your organization and global.  Every &#x60;datasetId&#x60; inside &#x60;config&#x60; must be an OQL macro of the template&#39;s organization or a global macro (global templates may only reference global macros).  Requires an organization admin token; global templates can only be written by Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="pageComponentTemplate"></param>
        /// <returns>PageComponentTemplate</returns>
        public PageComponentTemplate SetPageComponentTemplate(PageComponentTemplate pageComponentTemplate)
        {
            Oden.Client.ApiResponse<PageComponentTemplate> localVarResponse = SetPageComponentTemplateWithHttpInfo(pageComponentTemplate);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a page component template **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;config&#x60; are required. The template belongs to your organization, or is global when &#x60;global: true&#x60;.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. A template cannot move between your organization and global.  Every &#x60;datasetId&#x60; inside &#x60;config&#x60; must be an OQL macro of the template&#39;s organization or a global macro (global templates may only reference global macros).  Requires an organization admin token; global templates can only be written by Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="pageComponentTemplate"></param>
        /// <returns>ApiResponse of PageComponentTemplate</returns>
        public Oden.Client.ApiResponse<PageComponentTemplate> SetPageComponentTemplateWithHttpInfo(PageComponentTemplate pageComponentTemplate)
        {
            // verify the required parameter 'pageComponentTemplate' is set
            if (pageComponentTemplate == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'pageComponentTemplate' when calling PagesApi->SetPageComponentTemplate");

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

            localVarRequestOptions.Data = pageComponentTemplate;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<PageComponentTemplate>("/v2/page_component_template/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetPageComponentTemplate", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a page component template **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;config&#x60; are required. The template belongs to your organization, or is global when &#x60;global: true&#x60;.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. A template cannot move between your organization and global.  Every &#x60;datasetId&#x60; inside &#x60;config&#x60; must be an OQL macro of the template&#39;s organization or a global macro (global templates may only reference global macros).  Requires an organization admin token; global templates can only be written by Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="pageComponentTemplate"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PageComponentTemplate</returns>
        public async System.Threading.Tasks.Task<PageComponentTemplate> SetPageComponentTemplateAsync(PageComponentTemplate pageComponentTemplate, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<PageComponentTemplate> localVarResponse = await SetPageComponentTemplateWithHttpInfoAsync(pageComponentTemplate, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a page component template **Create** (no &#x60;id&#x60;): &#x60;name&#x60; and &#x60;config&#x60; are required. The template belongs to your organization, or is global when &#x60;global: true&#x60;.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. A template cannot move between your organization and global.  Every &#x60;datasetId&#x60; inside &#x60;config&#x60; must be an OQL macro of the template&#39;s organization or a global macro (global templates may only reference global macros).  Requires an organization admin token; global templates can only be written by Oden admins. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="pageComponentTemplate"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PageComponentTemplate)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<PageComponentTemplate>> SetPageComponentTemplateWithHttpInfoAsync(PageComponentTemplate pageComponentTemplate, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'pageComponentTemplate' is set
            if (pageComponentTemplate == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'pageComponentTemplate' when calling PagesApi->SetPageComponentTemplate");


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

            localVarRequestOptions.Data = pageComponentTemplate;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<PageComponentTemplate>("/v2/page_component_template/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetPageComponentTemplate", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
