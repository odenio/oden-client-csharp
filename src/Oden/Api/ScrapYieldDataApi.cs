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
    public interface IScrapYieldDataApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Delete a scrap/yield record
        /// </summary>
        /// <remarks>
        /// Deletes Scrap Yield record by ID and line 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapYieldRequest"></param>
        /// <returns></returns>
        void DeleteScrapYield(SearchScrapYieldRequest searchScrapYieldRequest);

        /// <summary>
        /// Delete a scrap/yield record
        /// </summary>
        /// <remarks>
        /// Deletes Scrap Yield record by ID and line 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapYieldRequest"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> DeleteScrapYieldWithHttpInfo(SearchScrapYieldRequest searchScrapYieldRequest);
        /// <summary>
        /// Delete a factory&#39;s scrap/yield schema
        /// </summary>
        /// <remarks>
        /// Deletes the factory&#39;s scrap/yield schema, identified by &#x60;factory&#x60; or by schema &#x60;id&#x60;. Scrap/yield records already sent are kept, but the factory has no schema to read new ones until another is set. Returns the deleted schema; deleting a factory with no schema is a 404.  Requires an organization admin token and write access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <returns>ScrapYieldSchema</returns>
        ScrapYieldSchema DeleteScrapYieldSchema(ScrapYieldSchema scrapYieldSchema);

        /// <summary>
        /// Delete a factory&#39;s scrap/yield schema
        /// </summary>
        /// <remarks>
        /// Deletes the factory&#39;s scrap/yield schema, identified by &#x60;factory&#x60; or by schema &#x60;id&#x60;. Scrap/yield records already sent are kept, but the factory has no schema to read new ones until another is set. Returns the deleted schema; deleting a factory with no schema is a 404.  Requires an organization admin token and write access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <returns>ApiResponse of ScrapYieldSchema</returns>
        ApiResponse<ScrapYieldSchema> DeleteScrapYieldSchemaWithHttpInfo(ScrapYieldSchema scrapYieldSchema);
        /// <summary>
        /// Search a factory&#39;s scrap codes
        /// </summary>
        /// <remarks>
        /// Lists the scrap codes (scrap reasons) defined for a factory, sorted by &#x60;code&#x60;. &#x60;factory&#x60; is required; optionally filter by exact &#x60;code&#x60; or &#x60;display_name&#x60;. Returns an empty list when nothing matches.  Requires read access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapCodesRequest"></param>
        /// <returns>List&lt;ScrapCode&gt;</returns>
        List<ScrapCode> SearchScrapCodes(SearchScrapCodesRequest searchScrapCodesRequest);

        /// <summary>
        /// Search a factory&#39;s scrap codes
        /// </summary>
        /// <remarks>
        /// Lists the scrap codes (scrap reasons) defined for a factory, sorted by &#x60;code&#x60;. &#x60;factory&#x60; is required; optionally filter by exact &#x60;code&#x60; or &#x60;display_name&#x60;. Returns an empty list when nothing matches.  Requires read access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapCodesRequest"></param>
        /// <returns>ApiResponse of List&lt;ScrapCode&gt;</returns>
        ApiResponse<List<ScrapCode>> SearchScrapCodesWithHttpInfo(SearchScrapCodesRequest searchScrapCodesRequest);
        /// <summary>
        /// Search scrap/yield records
        /// </summary>
        /// <remarks>
        /// Searches for scrap/yield records for a given Interval 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapYieldRequest"></param>
        /// <returns></returns>
        void SearchScrapYield(SearchScrapYieldRequest searchScrapYieldRequest);

        /// <summary>
        /// Search scrap/yield records
        /// </summary>
        /// <remarks>
        /// Searches for scrap/yield records for a given Interval 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapYieldRequest"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> SearchScrapYieldWithHttpInfo(SearchScrapYieldRequest searchScrapYieldRequest);
        /// <summary>
        /// Get a factory&#39;s scrap/yield schema
        /// </summary>
        /// <remarks>
        /// Returns the scrap/yield schema that tells Oden how to read the &#x60;raw_data&#x60; of scrap/yield records sent to &#x60;set_scrap_yield&#x60;. A factory has at most one active schema.  Identify it by &#x60;factory&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;) or by the schema &#x60;id&#x60;. Searching by factory returns an empty list when the factory has no schema; an unknown schema &#x60;id&#x60; is a 404.  Requires read access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <returns>List&lt;ScrapYieldSchema&gt;</returns>
        List<ScrapYieldSchema> SearchScrapYieldSchemas(ScrapYieldSchema scrapYieldSchema);

        /// <summary>
        /// Get a factory&#39;s scrap/yield schema
        /// </summary>
        /// <remarks>
        /// Returns the scrap/yield schema that tells Oden how to read the &#x60;raw_data&#x60; of scrap/yield records sent to &#x60;set_scrap_yield&#x60;. A factory has at most one active schema.  Identify it by &#x60;factory&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;) or by the schema &#x60;id&#x60;. Searching by factory returns an empty list when the factory has no schema; an unknown schema &#x60;id&#x60; is a 404.  Requires read access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <returns>ApiResponse of List&lt;ScrapYieldSchema&gt;</returns>
        ApiResponse<List<ScrapYieldSchema>> SearchScrapYieldSchemasWithHttpInfo(ScrapYieldSchema scrapYieldSchema);
        /// <summary>
        /// Create scrap codes for a factory
        /// </summary>
        /// <remarks>
        /// Ensures each listed scrap code exists in the factory, creating the missing ones. Idempotent: a code that already exists is returned as it is, and its &#x60;display_name&#x60; is NOT changed (renaming existing codes is not supported). Codes not in the list are left alone.  &#x60;factory&#x60; and at least one entry in &#x60;scrap_codes&#x60; are required; each entry needs a non-empty &#x60;code&#x60;, unique within the request (at most 500 per call). The scrap code values in scrap/yield &#x60;raw_data&#x60; (see &#x60;scrap_code_json_path&#x60; on the factory&#39;s scrap/yield schema) refer to &#x60;code&#x60;.  Requires an organization admin token and write access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setScrapCodesRequest"></param>
        /// <returns>List&lt;ScrapCode&gt;</returns>
        List<ScrapCode> SetScrapCodes(SetScrapCodesRequest setScrapCodesRequest);

        /// <summary>
        /// Create scrap codes for a factory
        /// </summary>
        /// <remarks>
        /// Ensures each listed scrap code exists in the factory, creating the missing ones. Idempotent: a code that already exists is returned as it is, and its &#x60;display_name&#x60; is NOT changed (renaming existing codes is not supported). Codes not in the list are left alone.  &#x60;factory&#x60; and at least one entry in &#x60;scrap_codes&#x60; are required; each entry needs a non-empty &#x60;code&#x60;, unique within the request (at most 500 per call). The scrap code values in scrap/yield &#x60;raw_data&#x60; (see &#x60;scrap_code_json_path&#x60; on the factory&#39;s scrap/yield schema) refer to &#x60;code&#x60;.  Requires an organization admin token and write access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setScrapCodesRequest"></param>
        /// <returns>ApiResponse of List&lt;ScrapCode&gt;</returns>
        ApiResponse<List<ScrapCode>> SetScrapCodesWithHttpInfo(SetScrapCodesRequest setScrapCodesRequest);
        /// <summary>
        /// Create or update a scrap/yield record
        /// </summary>
        /// <remarks>
        /// Uploads scrap or yield raw data.  Notes:  - If &#x60;id&#x60; is provided the existing Scrap/Yield record will be updated.  - If &#x60;id&#x60; is omitted a new Scrap/Yield record will be created.  - The scrap yield for an interval is an aggregate of all scrap yield raw data records associated with that interval     - Therefore, multiple scrap yield records can exist for a single interval, each contributing to the \&quot;aggregate\&quot; (i.e. sum total) scrap/yield of that interval  - Changing an aggregate can be done by either adding another record with an offset, or updating an existing record.     - Example: If you have 3 scrap records in an interval: 50 50 50 &#x3D; 150 and want to make the aggregate 100 for a given interval, either update one of the existing scrap records from 50 -&gt; 0, or add a new one with value -50  - Duplicate keys should be avoided, see Schema docs above for details. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setScrapYieldRequest"></param>
        /// <param name="pattern">Optional pattern type to use for matching: - &#x60;exact&#x60; for exact match - &#x60;contains&#x60; for the string to be contained in the query - &#x60;regex&#x60; to match based on a regular expression  (optional, default to exact)</param>
        /// <returns></returns>
        void SetScrapYield(SetScrapYieldRequest setScrapYieldRequest, string pattern = default);

        /// <summary>
        /// Create or update a scrap/yield record
        /// </summary>
        /// <remarks>
        /// Uploads scrap or yield raw data.  Notes:  - If &#x60;id&#x60; is provided the existing Scrap/Yield record will be updated.  - If &#x60;id&#x60; is omitted a new Scrap/Yield record will be created.  - The scrap yield for an interval is an aggregate of all scrap yield raw data records associated with that interval     - Therefore, multiple scrap yield records can exist for a single interval, each contributing to the \&quot;aggregate\&quot; (i.e. sum total) scrap/yield of that interval  - Changing an aggregate can be done by either adding another record with an offset, or updating an existing record.     - Example: If you have 3 scrap records in an interval: 50 50 50 &#x3D; 150 and want to make the aggregate 100 for a given interval, either update one of the existing scrap records from 50 -&gt; 0, or add a new one with value -50  - Duplicate keys should be avoided, see Schema docs above for details. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setScrapYieldRequest"></param>
        /// <param name="pattern">Optional pattern type to use for matching: - &#x60;exact&#x60; for exact match - &#x60;contains&#x60; for the string to be contained in the query - &#x60;regex&#x60; to match based on a regular expression  (optional, default to exact)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> SetScrapYieldWithHttpInfo(SetScrapYieldRequest setScrapYieldRequest, string pattern = default);
        /// <summary>
        /// Create or update a factory&#39;s scrap/yield schema
        /// </summary>
        /// <remarks>
        /// Configures how scrap/yield &#x60;raw_data&#x60; is read for a factory. A factory has at most one schema, so this is an upsert keyed on the factory.  - &#x60;scrap_json_path&#x60; / &#x60;yield_json_path&#x60;: the top-level key in   &#x60;raw_data&#x60; holding the scrap / yield amount, e.g. &#x60;scrap&#x60; for   &#x60;{\&quot;scrap\&quot;: 12.5, \&quot;yield\&quot;: 300}&#x60;. This is a plain key name, not a   JSONPath expression (no &#x60;$.&#x60;), and nested keys are not supported. - &#x60;scrap_code_json_path&#x60;: optional top-level key holding the scrap code   (reason); send an empty string to clear it. - &#x60;scrap_conversion_factor&#x60; / &#x60;yield_conversion_factor&#x60;: multipliers   (greater than 0) applied to the raw amounts. - &#x60;scrap_unit&#x60; / &#x60;yield_unit&#x60;: the unit of the converted amounts, by   &#x60;id&#x60;. Unit ids are not validated against the unit catalog.  **Create** (the factory has no schema yet): &#x60;factory&#x60; and every field above except &#x60;scrap_code_json_path&#x60; are required.  **Update** (the factory already has a schema, or &#x60;id&#x60; is given): fields you omit keep their current value. A schema cannot be moved to another factory. Sending the current values again is a no-op.  Requires an organization admin token and write access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <returns>ScrapYieldSchema</returns>
        ScrapYieldSchema SetScrapYieldSchema(ScrapYieldSchema scrapYieldSchema);

        /// <summary>
        /// Create or update a factory&#39;s scrap/yield schema
        /// </summary>
        /// <remarks>
        /// Configures how scrap/yield &#x60;raw_data&#x60; is read for a factory. A factory has at most one schema, so this is an upsert keyed on the factory.  - &#x60;scrap_json_path&#x60; / &#x60;yield_json_path&#x60;: the top-level key in   &#x60;raw_data&#x60; holding the scrap / yield amount, e.g. &#x60;scrap&#x60; for   &#x60;{\&quot;scrap\&quot;: 12.5, \&quot;yield\&quot;: 300}&#x60;. This is a plain key name, not a   JSONPath expression (no &#x60;$.&#x60;), and nested keys are not supported. - &#x60;scrap_code_json_path&#x60;: optional top-level key holding the scrap code   (reason); send an empty string to clear it. - &#x60;scrap_conversion_factor&#x60; / &#x60;yield_conversion_factor&#x60;: multipliers   (greater than 0) applied to the raw amounts. - &#x60;scrap_unit&#x60; / &#x60;yield_unit&#x60;: the unit of the converted amounts, by   &#x60;id&#x60;. Unit ids are not validated against the unit catalog.  **Create** (the factory has no schema yet): &#x60;factory&#x60; and every field above except &#x60;scrap_code_json_path&#x60; are required.  **Update** (the factory already has a schema, or &#x60;id&#x60; is given): fields you omit keep their current value. A schema cannot be moved to another factory. Sending the current values again is a no-op.  Requires an organization admin token and write access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <returns>ApiResponse of ScrapYieldSchema</returns>
        ApiResponse<ScrapYieldSchema> SetScrapYieldSchemaWithHttpInfo(ScrapYieldSchema scrapYieldSchema);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IScrapYieldDataApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Delete a scrap/yield record
        /// </summary>
        /// <remarks>
        /// Deletes Scrap Yield record by ID and line 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapYieldRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task DeleteScrapYieldAsync(SearchScrapYieldRequest searchScrapYieldRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a scrap/yield record
        /// </summary>
        /// <remarks>
        /// Deletes Scrap Yield record by ID and line 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapYieldRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> DeleteScrapYieldWithHttpInfoAsync(SearchScrapYieldRequest searchScrapYieldRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a factory&#39;s scrap/yield schema
        /// </summary>
        /// <remarks>
        /// Deletes the factory&#39;s scrap/yield schema, identified by &#x60;factory&#x60; or by schema &#x60;id&#x60;. Scrap/yield records already sent are kept, but the factory has no schema to read new ones until another is set. Returns the deleted schema; deleting a factory with no schema is a 404.  Requires an organization admin token and write access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ScrapYieldSchema</returns>
        System.Threading.Tasks.Task<ScrapYieldSchema> DeleteScrapYieldSchemaAsync(ScrapYieldSchema scrapYieldSchema, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a factory&#39;s scrap/yield schema
        /// </summary>
        /// <remarks>
        /// Deletes the factory&#39;s scrap/yield schema, identified by &#x60;factory&#x60; or by schema &#x60;id&#x60;. Scrap/yield records already sent are kept, but the factory has no schema to read new ones until another is set. Returns the deleted schema; deleting a factory with no schema is a 404.  Requires an organization admin token and write access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ScrapYieldSchema)</returns>
        System.Threading.Tasks.Task<ApiResponse<ScrapYieldSchema>> DeleteScrapYieldSchemaWithHttpInfoAsync(ScrapYieldSchema scrapYieldSchema, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search a factory&#39;s scrap codes
        /// </summary>
        /// <remarks>
        /// Lists the scrap codes (scrap reasons) defined for a factory, sorted by &#x60;code&#x60;. &#x60;factory&#x60; is required; optionally filter by exact &#x60;code&#x60; or &#x60;display_name&#x60;. Returns an empty list when nothing matches.  Requires read access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapCodesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ScrapCode&gt;</returns>
        System.Threading.Tasks.Task<List<ScrapCode>> SearchScrapCodesAsync(SearchScrapCodesRequest searchScrapCodesRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search a factory&#39;s scrap codes
        /// </summary>
        /// <remarks>
        /// Lists the scrap codes (scrap reasons) defined for a factory, sorted by &#x60;code&#x60;. &#x60;factory&#x60; is required; optionally filter by exact &#x60;code&#x60; or &#x60;display_name&#x60;. Returns an empty list when nothing matches.  Requires read access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapCodesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ScrapCode&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<ScrapCode>>> SearchScrapCodesWithHttpInfoAsync(SearchScrapCodesRequest searchScrapCodesRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search scrap/yield records
        /// </summary>
        /// <remarks>
        /// Searches for scrap/yield records for a given Interval 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapYieldRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task SearchScrapYieldAsync(SearchScrapYieldRequest searchScrapYieldRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search scrap/yield records
        /// </summary>
        /// <remarks>
        /// Searches for scrap/yield records for a given Interval 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapYieldRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> SearchScrapYieldWithHttpInfoAsync(SearchScrapYieldRequest searchScrapYieldRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a factory&#39;s scrap/yield schema
        /// </summary>
        /// <remarks>
        /// Returns the scrap/yield schema that tells Oden how to read the &#x60;raw_data&#x60; of scrap/yield records sent to &#x60;set_scrap_yield&#x60;. A factory has at most one active schema.  Identify it by &#x60;factory&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;) or by the schema &#x60;id&#x60;. Searching by factory returns an empty list when the factory has no schema; an unknown schema &#x60;id&#x60; is a 404.  Requires read access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ScrapYieldSchema&gt;</returns>
        System.Threading.Tasks.Task<List<ScrapYieldSchema>> SearchScrapYieldSchemasAsync(ScrapYieldSchema scrapYieldSchema, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a factory&#39;s scrap/yield schema
        /// </summary>
        /// <remarks>
        /// Returns the scrap/yield schema that tells Oden how to read the &#x60;raw_data&#x60; of scrap/yield records sent to &#x60;set_scrap_yield&#x60;. A factory has at most one active schema.  Identify it by &#x60;factory&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;) or by the schema &#x60;id&#x60;. Searching by factory returns an empty list when the factory has no schema; an unknown schema &#x60;id&#x60; is a 404.  Requires read access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ScrapYieldSchema&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<ScrapYieldSchema>>> SearchScrapYieldSchemasWithHttpInfoAsync(ScrapYieldSchema scrapYieldSchema, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create scrap codes for a factory
        /// </summary>
        /// <remarks>
        /// Ensures each listed scrap code exists in the factory, creating the missing ones. Idempotent: a code that already exists is returned as it is, and its &#x60;display_name&#x60; is NOT changed (renaming existing codes is not supported). Codes not in the list are left alone.  &#x60;factory&#x60; and at least one entry in &#x60;scrap_codes&#x60; are required; each entry needs a non-empty &#x60;code&#x60;, unique within the request (at most 500 per call). The scrap code values in scrap/yield &#x60;raw_data&#x60; (see &#x60;scrap_code_json_path&#x60; on the factory&#39;s scrap/yield schema) refer to &#x60;code&#x60;.  Requires an organization admin token and write access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setScrapCodesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ScrapCode&gt;</returns>
        System.Threading.Tasks.Task<List<ScrapCode>> SetScrapCodesAsync(SetScrapCodesRequest setScrapCodesRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create scrap codes for a factory
        /// </summary>
        /// <remarks>
        /// Ensures each listed scrap code exists in the factory, creating the missing ones. Idempotent: a code that already exists is returned as it is, and its &#x60;display_name&#x60; is NOT changed (renaming existing codes is not supported). Codes not in the list are left alone.  &#x60;factory&#x60; and at least one entry in &#x60;scrap_codes&#x60; are required; each entry needs a non-empty &#x60;code&#x60;, unique within the request (at most 500 per call). The scrap code values in scrap/yield &#x60;raw_data&#x60; (see &#x60;scrap_code_json_path&#x60; on the factory&#39;s scrap/yield schema) refer to &#x60;code&#x60;.  Requires an organization admin token and write access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setScrapCodesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ScrapCode&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<ScrapCode>>> SetScrapCodesWithHttpInfoAsync(SetScrapCodesRequest setScrapCodesRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update a scrap/yield record
        /// </summary>
        /// <remarks>
        /// Uploads scrap or yield raw data.  Notes:  - If &#x60;id&#x60; is provided the existing Scrap/Yield record will be updated.  - If &#x60;id&#x60; is omitted a new Scrap/Yield record will be created.  - The scrap yield for an interval is an aggregate of all scrap yield raw data records associated with that interval     - Therefore, multiple scrap yield records can exist for a single interval, each contributing to the \&quot;aggregate\&quot; (i.e. sum total) scrap/yield of that interval  - Changing an aggregate can be done by either adding another record with an offset, or updating an existing record.     - Example: If you have 3 scrap records in an interval: 50 50 50 &#x3D; 150 and want to make the aggregate 100 for a given interval, either update one of the existing scrap records from 50 -&gt; 0, or add a new one with value -50  - Duplicate keys should be avoided, see Schema docs above for details. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setScrapYieldRequest"></param>
        /// <param name="pattern">Optional pattern type to use for matching: - &#x60;exact&#x60; for exact match - &#x60;contains&#x60; for the string to be contained in the query - &#x60;regex&#x60; to match based on a regular expression  (optional, default to exact)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task SetScrapYieldAsync(SetScrapYieldRequest setScrapYieldRequest, string pattern = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update a scrap/yield record
        /// </summary>
        /// <remarks>
        /// Uploads scrap or yield raw data.  Notes:  - If &#x60;id&#x60; is provided the existing Scrap/Yield record will be updated.  - If &#x60;id&#x60; is omitted a new Scrap/Yield record will be created.  - The scrap yield for an interval is an aggregate of all scrap yield raw data records associated with that interval     - Therefore, multiple scrap yield records can exist for a single interval, each contributing to the \&quot;aggregate\&quot; (i.e. sum total) scrap/yield of that interval  - Changing an aggregate can be done by either adding another record with an offset, or updating an existing record.     - Example: If you have 3 scrap records in an interval: 50 50 50 &#x3D; 150 and want to make the aggregate 100 for a given interval, either update one of the existing scrap records from 50 -&gt; 0, or add a new one with value -50  - Duplicate keys should be avoided, see Schema docs above for details. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setScrapYieldRequest"></param>
        /// <param name="pattern">Optional pattern type to use for matching: - &#x60;exact&#x60; for exact match - &#x60;contains&#x60; for the string to be contained in the query - &#x60;regex&#x60; to match based on a regular expression  (optional, default to exact)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> SetScrapYieldWithHttpInfoAsync(SetScrapYieldRequest setScrapYieldRequest, string pattern = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update a factory&#39;s scrap/yield schema
        /// </summary>
        /// <remarks>
        /// Configures how scrap/yield &#x60;raw_data&#x60; is read for a factory. A factory has at most one schema, so this is an upsert keyed on the factory.  - &#x60;scrap_json_path&#x60; / &#x60;yield_json_path&#x60;: the top-level key in   &#x60;raw_data&#x60; holding the scrap / yield amount, e.g. &#x60;scrap&#x60; for   &#x60;{\&quot;scrap\&quot;: 12.5, \&quot;yield\&quot;: 300}&#x60;. This is a plain key name, not a   JSONPath expression (no &#x60;$.&#x60;), and nested keys are not supported. - &#x60;scrap_code_json_path&#x60;: optional top-level key holding the scrap code   (reason); send an empty string to clear it. - &#x60;scrap_conversion_factor&#x60; / &#x60;yield_conversion_factor&#x60;: multipliers   (greater than 0) applied to the raw amounts. - &#x60;scrap_unit&#x60; / &#x60;yield_unit&#x60;: the unit of the converted amounts, by   &#x60;id&#x60;. Unit ids are not validated against the unit catalog.  **Create** (the factory has no schema yet): &#x60;factory&#x60; and every field above except &#x60;scrap_code_json_path&#x60; are required.  **Update** (the factory already has a schema, or &#x60;id&#x60; is given): fields you omit keep their current value. A schema cannot be moved to another factory. Sending the current values again is a no-op.  Requires an organization admin token and write access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ScrapYieldSchema</returns>
        System.Threading.Tasks.Task<ScrapYieldSchema> SetScrapYieldSchemaAsync(ScrapYieldSchema scrapYieldSchema, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update a factory&#39;s scrap/yield schema
        /// </summary>
        /// <remarks>
        /// Configures how scrap/yield &#x60;raw_data&#x60; is read for a factory. A factory has at most one schema, so this is an upsert keyed on the factory.  - &#x60;scrap_json_path&#x60; / &#x60;yield_json_path&#x60;: the top-level key in   &#x60;raw_data&#x60; holding the scrap / yield amount, e.g. &#x60;scrap&#x60; for   &#x60;{\&quot;scrap\&quot;: 12.5, \&quot;yield\&quot;: 300}&#x60;. This is a plain key name, not a   JSONPath expression (no &#x60;$.&#x60;), and nested keys are not supported. - &#x60;scrap_code_json_path&#x60;: optional top-level key holding the scrap code   (reason); send an empty string to clear it. - &#x60;scrap_conversion_factor&#x60; / &#x60;yield_conversion_factor&#x60;: multipliers   (greater than 0) applied to the raw amounts. - &#x60;scrap_unit&#x60; / &#x60;yield_unit&#x60;: the unit of the converted amounts, by   &#x60;id&#x60;. Unit ids are not validated against the unit catalog.  **Create** (the factory has no schema yet): &#x60;factory&#x60; and every field above except &#x60;scrap_code_json_path&#x60; are required.  **Update** (the factory already has a schema, or &#x60;id&#x60; is given): fields you omit keep their current value. A schema cannot be moved to another factory. Sending the current values again is a no-op.  Requires an organization admin token and write access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ScrapYieldSchema)</returns>
        System.Threading.Tasks.Task<ApiResponse<ScrapYieldSchema>> SetScrapYieldSchemaWithHttpInfoAsync(ScrapYieldSchema scrapYieldSchema, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IScrapYieldDataApi : IScrapYieldDataApiSync, IScrapYieldDataApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class ScrapYieldDataApi : IDisposable, IScrapYieldDataApi
    {
        private Oden.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="ScrapYieldDataApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public ScrapYieldDataApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScrapYieldDataApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public ScrapYieldDataApi(string basePath)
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
        /// Initializes a new instance of the <see cref="ScrapYieldDataApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public ScrapYieldDataApi(Oden.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="ScrapYieldDataApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public ScrapYieldDataApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScrapYieldDataApi"/> class.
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
        public ScrapYieldDataApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="ScrapYieldDataApi"/> class using Configuration object.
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
        public ScrapYieldDataApi(HttpClient client, Oden.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="ScrapYieldDataApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public ScrapYieldDataApi(Oden.Client.ISynchronousClient client, Oden.Client.IAsynchronousClient asyncClient, Oden.Client.IReadableConfiguration configuration)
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
        /// Delete a scrap/yield record Deletes Scrap Yield record by ID and line 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapYieldRequest"></param>
        /// <returns></returns>
        public void DeleteScrapYield(SearchScrapYieldRequest searchScrapYieldRequest)
        {
            DeleteScrapYieldWithHttpInfo(searchScrapYieldRequest);
        }

        /// <summary>
        /// Delete a scrap/yield record Deletes Scrap Yield record by ID and line 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapYieldRequest"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        public Oden.Client.ApiResponse<Object> DeleteScrapYieldWithHttpInfo(SearchScrapYieldRequest searchScrapYieldRequest)
        {
            // verify the required parameter 'searchScrapYieldRequest' is set
            if (searchScrapYieldRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchScrapYieldRequest' when calling ScrapYieldDataApi->DeleteScrapYield");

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

            localVarRequestOptions.Data = searchScrapYieldRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Object>("/v2/scrap_yield/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteScrapYield", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a scrap/yield record Deletes Scrap Yield record by ID and line 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapYieldRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task DeleteScrapYieldAsync(SearchScrapYieldRequest searchScrapYieldRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            await DeleteScrapYieldWithHttpInfoAsync(searchScrapYieldRequest, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Delete a scrap/yield record Deletes Scrap Yield record by ID and line 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapYieldRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Object>> DeleteScrapYieldWithHttpInfoAsync(SearchScrapYieldRequest searchScrapYieldRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchScrapYieldRequest' is set
            if (searchScrapYieldRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchScrapYieldRequest' when calling ScrapYieldDataApi->DeleteScrapYield");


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

            localVarRequestOptions.Data = searchScrapYieldRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Object>("/v2/scrap_yield/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteScrapYield", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a factory&#39;s scrap/yield schema Deletes the factory&#39;s scrap/yield schema, identified by &#x60;factory&#x60; or by schema &#x60;id&#x60;. Scrap/yield records already sent are kept, but the factory has no schema to read new ones until another is set. Returns the deleted schema; deleting a factory with no schema is a 404.  Requires an organization admin token and write access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <returns>ScrapYieldSchema</returns>
        public ScrapYieldSchema DeleteScrapYieldSchema(ScrapYieldSchema scrapYieldSchema)
        {
            Oden.Client.ApiResponse<ScrapYieldSchema> localVarResponse = DeleteScrapYieldSchemaWithHttpInfo(scrapYieldSchema);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a factory&#39;s scrap/yield schema Deletes the factory&#39;s scrap/yield schema, identified by &#x60;factory&#x60; or by schema &#x60;id&#x60;. Scrap/yield records already sent are kept, but the factory has no schema to read new ones until another is set. Returns the deleted schema; deleting a factory with no schema is a 404.  Requires an organization admin token and write access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <returns>ApiResponse of ScrapYieldSchema</returns>
        public Oden.Client.ApiResponse<ScrapYieldSchema> DeleteScrapYieldSchemaWithHttpInfo(ScrapYieldSchema scrapYieldSchema)
        {
            // verify the required parameter 'scrapYieldSchema' is set
            if (scrapYieldSchema == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'scrapYieldSchema' when calling ScrapYieldDataApi->DeleteScrapYieldSchema");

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

            localVarRequestOptions.Data = scrapYieldSchema;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<ScrapYieldSchema>("/v2/scrap_yield_schema/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteScrapYieldSchema", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a factory&#39;s scrap/yield schema Deletes the factory&#39;s scrap/yield schema, identified by &#x60;factory&#x60; or by schema &#x60;id&#x60;. Scrap/yield records already sent are kept, but the factory has no schema to read new ones until another is set. Returns the deleted schema; deleting a factory with no schema is a 404.  Requires an organization admin token and write access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ScrapYieldSchema</returns>
        public async System.Threading.Tasks.Task<ScrapYieldSchema> DeleteScrapYieldSchemaAsync(ScrapYieldSchema scrapYieldSchema, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<ScrapYieldSchema> localVarResponse = await DeleteScrapYieldSchemaWithHttpInfoAsync(scrapYieldSchema, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a factory&#39;s scrap/yield schema Deletes the factory&#39;s scrap/yield schema, identified by &#x60;factory&#x60; or by schema &#x60;id&#x60;. Scrap/yield records already sent are kept, but the factory has no schema to read new ones until another is set. Returns the deleted schema; deleting a factory with no schema is a 404.  Requires an organization admin token and write access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ScrapYieldSchema)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<ScrapYieldSchema>> DeleteScrapYieldSchemaWithHttpInfoAsync(ScrapYieldSchema scrapYieldSchema, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'scrapYieldSchema' is set
            if (scrapYieldSchema == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'scrapYieldSchema' when calling ScrapYieldDataApi->DeleteScrapYieldSchema");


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

            localVarRequestOptions.Data = scrapYieldSchema;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<ScrapYieldSchema>("/v2/scrap_yield_schema/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteScrapYieldSchema", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search a factory&#39;s scrap codes Lists the scrap codes (scrap reasons) defined for a factory, sorted by &#x60;code&#x60;. &#x60;factory&#x60; is required; optionally filter by exact &#x60;code&#x60; or &#x60;display_name&#x60;. Returns an empty list when nothing matches.  Requires read access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapCodesRequest"></param>
        /// <returns>List&lt;ScrapCode&gt;</returns>
        public List<ScrapCode> SearchScrapCodes(SearchScrapCodesRequest searchScrapCodesRequest)
        {
            Oden.Client.ApiResponse<List<ScrapCode>> localVarResponse = SearchScrapCodesWithHttpInfo(searchScrapCodesRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search a factory&#39;s scrap codes Lists the scrap codes (scrap reasons) defined for a factory, sorted by &#x60;code&#x60;. &#x60;factory&#x60; is required; optionally filter by exact &#x60;code&#x60; or &#x60;display_name&#x60;. Returns an empty list when nothing matches.  Requires read access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapCodesRequest"></param>
        /// <returns>ApiResponse of List&lt;ScrapCode&gt;</returns>
        public Oden.Client.ApiResponse<List<ScrapCode>> SearchScrapCodesWithHttpInfo(SearchScrapCodesRequest searchScrapCodesRequest)
        {
            // verify the required parameter 'searchScrapCodesRequest' is set
            if (searchScrapCodesRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchScrapCodesRequest' when calling ScrapYieldDataApi->SearchScrapCodes");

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

            localVarRequestOptions.Data = searchScrapCodesRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<ScrapCode>>("/v2/scrap_code/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchScrapCodes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search a factory&#39;s scrap codes Lists the scrap codes (scrap reasons) defined for a factory, sorted by &#x60;code&#x60;. &#x60;factory&#x60; is required; optionally filter by exact &#x60;code&#x60; or &#x60;display_name&#x60;. Returns an empty list when nothing matches.  Requires read access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapCodesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ScrapCode&gt;</returns>
        public async System.Threading.Tasks.Task<List<ScrapCode>> SearchScrapCodesAsync(SearchScrapCodesRequest searchScrapCodesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<ScrapCode>> localVarResponse = await SearchScrapCodesWithHttpInfoAsync(searchScrapCodesRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search a factory&#39;s scrap codes Lists the scrap codes (scrap reasons) defined for a factory, sorted by &#x60;code&#x60;. &#x60;factory&#x60; is required; optionally filter by exact &#x60;code&#x60; or &#x60;display_name&#x60;. Returns an empty list when nothing matches.  Requires read access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapCodesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ScrapCode&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<ScrapCode>>> SearchScrapCodesWithHttpInfoAsync(SearchScrapCodesRequest searchScrapCodesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchScrapCodesRequest' is set
            if (searchScrapCodesRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchScrapCodesRequest' when calling ScrapYieldDataApi->SearchScrapCodes");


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

            localVarRequestOptions.Data = searchScrapCodesRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<ScrapCode>>("/v2/scrap_code/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchScrapCodes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search scrap/yield records Searches for scrap/yield records for a given Interval 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapYieldRequest"></param>
        /// <returns></returns>
        public void SearchScrapYield(SearchScrapYieldRequest searchScrapYieldRequest)
        {
            SearchScrapYieldWithHttpInfo(searchScrapYieldRequest);
        }

        /// <summary>
        /// Search scrap/yield records Searches for scrap/yield records for a given Interval 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapYieldRequest"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        public Oden.Client.ApiResponse<Object> SearchScrapYieldWithHttpInfo(SearchScrapYieldRequest searchScrapYieldRequest)
        {
            // verify the required parameter 'searchScrapYieldRequest' is set
            if (searchScrapYieldRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchScrapYieldRequest' when calling ScrapYieldDataApi->SearchScrapYield");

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

            localVarRequestOptions.Data = searchScrapYieldRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Object>("/v2/scrap_yield/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchScrapYield", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search scrap/yield records Searches for scrap/yield records for a given Interval 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapYieldRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task SearchScrapYieldAsync(SearchScrapYieldRequest searchScrapYieldRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            await SearchScrapYieldWithHttpInfoAsync(searchScrapYieldRequest, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Search scrap/yield records Searches for scrap/yield records for a given Interval 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchScrapYieldRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Object>> SearchScrapYieldWithHttpInfoAsync(SearchScrapYieldRequest searchScrapYieldRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchScrapYieldRequest' is set
            if (searchScrapYieldRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchScrapYieldRequest' when calling ScrapYieldDataApi->SearchScrapYield");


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

            localVarRequestOptions.Data = searchScrapYieldRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Object>("/v2/scrap_yield/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchScrapYield", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a factory&#39;s scrap/yield schema Returns the scrap/yield schema that tells Oden how to read the &#x60;raw_data&#x60; of scrap/yield records sent to &#x60;set_scrap_yield&#x60;. A factory has at most one active schema.  Identify it by &#x60;factory&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;) or by the schema &#x60;id&#x60;. Searching by factory returns an empty list when the factory has no schema; an unknown schema &#x60;id&#x60; is a 404.  Requires read access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <returns>List&lt;ScrapYieldSchema&gt;</returns>
        public List<ScrapYieldSchema> SearchScrapYieldSchemas(ScrapYieldSchema scrapYieldSchema)
        {
            Oden.Client.ApiResponse<List<ScrapYieldSchema>> localVarResponse = SearchScrapYieldSchemasWithHttpInfo(scrapYieldSchema);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a factory&#39;s scrap/yield schema Returns the scrap/yield schema that tells Oden how to read the &#x60;raw_data&#x60; of scrap/yield records sent to &#x60;set_scrap_yield&#x60;. A factory has at most one active schema.  Identify it by &#x60;factory&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;) or by the schema &#x60;id&#x60;. Searching by factory returns an empty list when the factory has no schema; an unknown schema &#x60;id&#x60; is a 404.  Requires read access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <returns>ApiResponse of List&lt;ScrapYieldSchema&gt;</returns>
        public Oden.Client.ApiResponse<List<ScrapYieldSchema>> SearchScrapYieldSchemasWithHttpInfo(ScrapYieldSchema scrapYieldSchema)
        {
            // verify the required parameter 'scrapYieldSchema' is set
            if (scrapYieldSchema == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'scrapYieldSchema' when calling ScrapYieldDataApi->SearchScrapYieldSchemas");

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

            localVarRequestOptions.Data = scrapYieldSchema;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<ScrapYieldSchema>>("/v2/scrap_yield_schema/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchScrapYieldSchemas", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a factory&#39;s scrap/yield schema Returns the scrap/yield schema that tells Oden how to read the &#x60;raw_data&#x60; of scrap/yield records sent to &#x60;set_scrap_yield&#x60;. A factory has at most one active schema.  Identify it by &#x60;factory&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;) or by the schema &#x60;id&#x60;. Searching by factory returns an empty list when the factory has no schema; an unknown schema &#x60;id&#x60; is a 404.  Requires read access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ScrapYieldSchema&gt;</returns>
        public async System.Threading.Tasks.Task<List<ScrapYieldSchema>> SearchScrapYieldSchemasAsync(ScrapYieldSchema scrapYieldSchema, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<ScrapYieldSchema>> localVarResponse = await SearchScrapYieldSchemasWithHttpInfoAsync(scrapYieldSchema, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a factory&#39;s scrap/yield schema Returns the scrap/yield schema that tells Oden how to read the &#x60;raw_data&#x60; of scrap/yield records sent to &#x60;set_scrap_yield&#x60;. A factory has at most one active schema.  Identify it by &#x60;factory&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;) or by the schema &#x60;id&#x60;. Searching by factory returns an empty list when the factory has no schema; an unknown schema &#x60;id&#x60; is a 404.  Requires read access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ScrapYieldSchema&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<ScrapYieldSchema>>> SearchScrapYieldSchemasWithHttpInfoAsync(ScrapYieldSchema scrapYieldSchema, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'scrapYieldSchema' is set
            if (scrapYieldSchema == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'scrapYieldSchema' when calling ScrapYieldDataApi->SearchScrapYieldSchemas");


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

            localVarRequestOptions.Data = scrapYieldSchema;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<ScrapYieldSchema>>("/v2/scrap_yield_schema/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchScrapYieldSchemas", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create scrap codes for a factory Ensures each listed scrap code exists in the factory, creating the missing ones. Idempotent: a code that already exists is returned as it is, and its &#x60;display_name&#x60; is NOT changed (renaming existing codes is not supported). Codes not in the list are left alone.  &#x60;factory&#x60; and at least one entry in &#x60;scrap_codes&#x60; are required; each entry needs a non-empty &#x60;code&#x60;, unique within the request (at most 500 per call). The scrap code values in scrap/yield &#x60;raw_data&#x60; (see &#x60;scrap_code_json_path&#x60; on the factory&#39;s scrap/yield schema) refer to &#x60;code&#x60;.  Requires an organization admin token and write access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setScrapCodesRequest"></param>
        /// <returns>List&lt;ScrapCode&gt;</returns>
        public List<ScrapCode> SetScrapCodes(SetScrapCodesRequest setScrapCodesRequest)
        {
            Oden.Client.ApiResponse<List<ScrapCode>> localVarResponse = SetScrapCodesWithHttpInfo(setScrapCodesRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create scrap codes for a factory Ensures each listed scrap code exists in the factory, creating the missing ones. Idempotent: a code that already exists is returned as it is, and its &#x60;display_name&#x60; is NOT changed (renaming existing codes is not supported). Codes not in the list are left alone.  &#x60;factory&#x60; and at least one entry in &#x60;scrap_codes&#x60; are required; each entry needs a non-empty &#x60;code&#x60;, unique within the request (at most 500 per call). The scrap code values in scrap/yield &#x60;raw_data&#x60; (see &#x60;scrap_code_json_path&#x60; on the factory&#39;s scrap/yield schema) refer to &#x60;code&#x60;.  Requires an organization admin token and write access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setScrapCodesRequest"></param>
        /// <returns>ApiResponse of List&lt;ScrapCode&gt;</returns>
        public Oden.Client.ApiResponse<List<ScrapCode>> SetScrapCodesWithHttpInfo(SetScrapCodesRequest setScrapCodesRequest)
        {
            // verify the required parameter 'setScrapCodesRequest' is set
            if (setScrapCodesRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setScrapCodesRequest' when calling ScrapYieldDataApi->SetScrapCodes");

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

            localVarRequestOptions.Data = setScrapCodesRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<ScrapCode>>("/v2/scrap_codes/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetScrapCodes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create scrap codes for a factory Ensures each listed scrap code exists in the factory, creating the missing ones. Idempotent: a code that already exists is returned as it is, and its &#x60;display_name&#x60; is NOT changed (renaming existing codes is not supported). Codes not in the list are left alone.  &#x60;factory&#x60; and at least one entry in &#x60;scrap_codes&#x60; are required; each entry needs a non-empty &#x60;code&#x60;, unique within the request (at most 500 per call). The scrap code values in scrap/yield &#x60;raw_data&#x60; (see &#x60;scrap_code_json_path&#x60; on the factory&#39;s scrap/yield schema) refer to &#x60;code&#x60;.  Requires an organization admin token and write access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setScrapCodesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ScrapCode&gt;</returns>
        public async System.Threading.Tasks.Task<List<ScrapCode>> SetScrapCodesAsync(SetScrapCodesRequest setScrapCodesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<ScrapCode>> localVarResponse = await SetScrapCodesWithHttpInfoAsync(setScrapCodesRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create scrap codes for a factory Ensures each listed scrap code exists in the factory, creating the missing ones. Idempotent: a code that already exists is returned as it is, and its &#x60;display_name&#x60; is NOT changed (renaming existing codes is not supported). Codes not in the list are left alone.  &#x60;factory&#x60; and at least one entry in &#x60;scrap_codes&#x60; are required; each entry needs a non-empty &#x60;code&#x60;, unique within the request (at most 500 per call). The scrap code values in scrap/yield &#x60;raw_data&#x60; (see &#x60;scrap_code_json_path&#x60; on the factory&#39;s scrap/yield schema) refer to &#x60;code&#x60;.  Requires an organization admin token and write access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setScrapCodesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ScrapCode&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<ScrapCode>>> SetScrapCodesWithHttpInfoAsync(SetScrapCodesRequest setScrapCodesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setScrapCodesRequest' is set
            if (setScrapCodesRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setScrapCodesRequest' when calling ScrapYieldDataApi->SetScrapCodes");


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

            localVarRequestOptions.Data = setScrapCodesRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<ScrapCode>>("/v2/scrap_codes/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetScrapCodes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a scrap/yield record Uploads scrap or yield raw data.  Notes:  - If &#x60;id&#x60; is provided the existing Scrap/Yield record will be updated.  - If &#x60;id&#x60; is omitted a new Scrap/Yield record will be created.  - The scrap yield for an interval is an aggregate of all scrap yield raw data records associated with that interval     - Therefore, multiple scrap yield records can exist for a single interval, each contributing to the \&quot;aggregate\&quot; (i.e. sum total) scrap/yield of that interval  - Changing an aggregate can be done by either adding another record with an offset, or updating an existing record.     - Example: If you have 3 scrap records in an interval: 50 50 50 &#x3D; 150 and want to make the aggregate 100 for a given interval, either update one of the existing scrap records from 50 -&gt; 0, or add a new one with value -50  - Duplicate keys should be avoided, see Schema docs above for details. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setScrapYieldRequest"></param>
        /// <param name="pattern">Optional pattern type to use for matching: - &#x60;exact&#x60; for exact match - &#x60;contains&#x60; for the string to be contained in the query - &#x60;regex&#x60; to match based on a regular expression  (optional, default to exact)</param>
        /// <returns></returns>
        public void SetScrapYield(SetScrapYieldRequest setScrapYieldRequest, string pattern = default)
        {
            SetScrapYieldWithHttpInfo(setScrapYieldRequest, pattern);
        }

        /// <summary>
        /// Create or update a scrap/yield record Uploads scrap or yield raw data.  Notes:  - If &#x60;id&#x60; is provided the existing Scrap/Yield record will be updated.  - If &#x60;id&#x60; is omitted a new Scrap/Yield record will be created.  - The scrap yield for an interval is an aggregate of all scrap yield raw data records associated with that interval     - Therefore, multiple scrap yield records can exist for a single interval, each contributing to the \&quot;aggregate\&quot; (i.e. sum total) scrap/yield of that interval  - Changing an aggregate can be done by either adding another record with an offset, or updating an existing record.     - Example: If you have 3 scrap records in an interval: 50 50 50 &#x3D; 150 and want to make the aggregate 100 for a given interval, either update one of the existing scrap records from 50 -&gt; 0, or add a new one with value -50  - Duplicate keys should be avoided, see Schema docs above for details. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setScrapYieldRequest"></param>
        /// <param name="pattern">Optional pattern type to use for matching: - &#x60;exact&#x60; for exact match - &#x60;contains&#x60; for the string to be contained in the query - &#x60;regex&#x60; to match based on a regular expression  (optional, default to exact)</param>
        /// <returns>ApiResponse of Object(void)</returns>
        public Oden.Client.ApiResponse<Object> SetScrapYieldWithHttpInfo(SetScrapYieldRequest setScrapYieldRequest, string pattern = default)
        {
            // verify the required parameter 'setScrapYieldRequest' is set
            if (setScrapYieldRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setScrapYieldRequest' when calling ScrapYieldDataApi->SetScrapYield");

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

            if (pattern != null)
            {
                localVarRequestOptions.QueryParameters.Add(Oden.Client.ClientUtils.ParameterToMultiMap("", "pattern", pattern));
            }
            localVarRequestOptions.Data = setScrapYieldRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Object>("/v2/scrap_yield/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetScrapYield", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a scrap/yield record Uploads scrap or yield raw data.  Notes:  - If &#x60;id&#x60; is provided the existing Scrap/Yield record will be updated.  - If &#x60;id&#x60; is omitted a new Scrap/Yield record will be created.  - The scrap yield for an interval is an aggregate of all scrap yield raw data records associated with that interval     - Therefore, multiple scrap yield records can exist for a single interval, each contributing to the \&quot;aggregate\&quot; (i.e. sum total) scrap/yield of that interval  - Changing an aggregate can be done by either adding another record with an offset, or updating an existing record.     - Example: If you have 3 scrap records in an interval: 50 50 50 &#x3D; 150 and want to make the aggregate 100 for a given interval, either update one of the existing scrap records from 50 -&gt; 0, or add a new one with value -50  - Duplicate keys should be avoided, see Schema docs above for details. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setScrapYieldRequest"></param>
        /// <param name="pattern">Optional pattern type to use for matching: - &#x60;exact&#x60; for exact match - &#x60;contains&#x60; for the string to be contained in the query - &#x60;regex&#x60; to match based on a regular expression  (optional, default to exact)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task SetScrapYieldAsync(SetScrapYieldRequest setScrapYieldRequest, string pattern = default, System.Threading.CancellationToken cancellationToken = default)
        {
            await SetScrapYieldWithHttpInfoAsync(setScrapYieldRequest, pattern, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Create or update a scrap/yield record Uploads scrap or yield raw data.  Notes:  - If &#x60;id&#x60; is provided the existing Scrap/Yield record will be updated.  - If &#x60;id&#x60; is omitted a new Scrap/Yield record will be created.  - The scrap yield for an interval is an aggregate of all scrap yield raw data records associated with that interval     - Therefore, multiple scrap yield records can exist for a single interval, each contributing to the \&quot;aggregate\&quot; (i.e. sum total) scrap/yield of that interval  - Changing an aggregate can be done by either adding another record with an offset, or updating an existing record.     - Example: If you have 3 scrap records in an interval: 50 50 50 &#x3D; 150 and want to make the aggregate 100 for a given interval, either update one of the existing scrap records from 50 -&gt; 0, or add a new one with value -50  - Duplicate keys should be avoided, see Schema docs above for details. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setScrapYieldRequest"></param>
        /// <param name="pattern">Optional pattern type to use for matching: - &#x60;exact&#x60; for exact match - &#x60;contains&#x60; for the string to be contained in the query - &#x60;regex&#x60; to match based on a regular expression  (optional, default to exact)</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Object>> SetScrapYieldWithHttpInfoAsync(SetScrapYieldRequest setScrapYieldRequest, string pattern = default, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setScrapYieldRequest' is set
            if (setScrapYieldRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setScrapYieldRequest' when calling ScrapYieldDataApi->SetScrapYield");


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

            if (pattern != null)
            {
                localVarRequestOptions.QueryParameters.Add(Oden.Client.ClientUtils.ParameterToMultiMap("", "pattern", pattern));
            }
            localVarRequestOptions.Data = setScrapYieldRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Object>("/v2/scrap_yield/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetScrapYield", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a factory&#39;s scrap/yield schema Configures how scrap/yield &#x60;raw_data&#x60; is read for a factory. A factory has at most one schema, so this is an upsert keyed on the factory.  - &#x60;scrap_json_path&#x60; / &#x60;yield_json_path&#x60;: the top-level key in   &#x60;raw_data&#x60; holding the scrap / yield amount, e.g. &#x60;scrap&#x60; for   &#x60;{\&quot;scrap\&quot;: 12.5, \&quot;yield\&quot;: 300}&#x60;. This is a plain key name, not a   JSONPath expression (no &#x60;$.&#x60;), and nested keys are not supported. - &#x60;scrap_code_json_path&#x60;: optional top-level key holding the scrap code   (reason); send an empty string to clear it. - &#x60;scrap_conversion_factor&#x60; / &#x60;yield_conversion_factor&#x60;: multipliers   (greater than 0) applied to the raw amounts. - &#x60;scrap_unit&#x60; / &#x60;yield_unit&#x60;: the unit of the converted amounts, by   &#x60;id&#x60;. Unit ids are not validated against the unit catalog.  **Create** (the factory has no schema yet): &#x60;factory&#x60; and every field above except &#x60;scrap_code_json_path&#x60; are required.  **Update** (the factory already has a schema, or &#x60;id&#x60; is given): fields you omit keep their current value. A schema cannot be moved to another factory. Sending the current values again is a no-op.  Requires an organization admin token and write access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <returns>ScrapYieldSchema</returns>
        public ScrapYieldSchema SetScrapYieldSchema(ScrapYieldSchema scrapYieldSchema)
        {
            Oden.Client.ApiResponse<ScrapYieldSchema> localVarResponse = SetScrapYieldSchemaWithHttpInfo(scrapYieldSchema);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a factory&#39;s scrap/yield schema Configures how scrap/yield &#x60;raw_data&#x60; is read for a factory. A factory has at most one schema, so this is an upsert keyed on the factory.  - &#x60;scrap_json_path&#x60; / &#x60;yield_json_path&#x60;: the top-level key in   &#x60;raw_data&#x60; holding the scrap / yield amount, e.g. &#x60;scrap&#x60; for   &#x60;{\&quot;scrap\&quot;: 12.5, \&quot;yield\&quot;: 300}&#x60;. This is a plain key name, not a   JSONPath expression (no &#x60;$.&#x60;), and nested keys are not supported. - &#x60;scrap_code_json_path&#x60;: optional top-level key holding the scrap code   (reason); send an empty string to clear it. - &#x60;scrap_conversion_factor&#x60; / &#x60;yield_conversion_factor&#x60;: multipliers   (greater than 0) applied to the raw amounts. - &#x60;scrap_unit&#x60; / &#x60;yield_unit&#x60;: the unit of the converted amounts, by   &#x60;id&#x60;. Unit ids are not validated against the unit catalog.  **Create** (the factory has no schema yet): &#x60;factory&#x60; and every field above except &#x60;scrap_code_json_path&#x60; are required.  **Update** (the factory already has a schema, or &#x60;id&#x60; is given): fields you omit keep their current value. A schema cannot be moved to another factory. Sending the current values again is a no-op.  Requires an organization admin token and write access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <returns>ApiResponse of ScrapYieldSchema</returns>
        public Oden.Client.ApiResponse<ScrapYieldSchema> SetScrapYieldSchemaWithHttpInfo(ScrapYieldSchema scrapYieldSchema)
        {
            // verify the required parameter 'scrapYieldSchema' is set
            if (scrapYieldSchema == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'scrapYieldSchema' when calling ScrapYieldDataApi->SetScrapYieldSchema");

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

            localVarRequestOptions.Data = scrapYieldSchema;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<ScrapYieldSchema>("/v2/scrap_yield_schema/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetScrapYieldSchema", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a factory&#39;s scrap/yield schema Configures how scrap/yield &#x60;raw_data&#x60; is read for a factory. A factory has at most one schema, so this is an upsert keyed on the factory.  - &#x60;scrap_json_path&#x60; / &#x60;yield_json_path&#x60;: the top-level key in   &#x60;raw_data&#x60; holding the scrap / yield amount, e.g. &#x60;scrap&#x60; for   &#x60;{\&quot;scrap\&quot;: 12.5, \&quot;yield\&quot;: 300}&#x60;. This is a plain key name, not a   JSONPath expression (no &#x60;$.&#x60;), and nested keys are not supported. - &#x60;scrap_code_json_path&#x60;: optional top-level key holding the scrap code   (reason); send an empty string to clear it. - &#x60;scrap_conversion_factor&#x60; / &#x60;yield_conversion_factor&#x60;: multipliers   (greater than 0) applied to the raw amounts. - &#x60;scrap_unit&#x60; / &#x60;yield_unit&#x60;: the unit of the converted amounts, by   &#x60;id&#x60;. Unit ids are not validated against the unit catalog.  **Create** (the factory has no schema yet): &#x60;factory&#x60; and every field above except &#x60;scrap_code_json_path&#x60; are required.  **Update** (the factory already has a schema, or &#x60;id&#x60; is given): fields you omit keep their current value. A schema cannot be moved to another factory. Sending the current values again is a no-op.  Requires an organization admin token and write access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ScrapYieldSchema</returns>
        public async System.Threading.Tasks.Task<ScrapYieldSchema> SetScrapYieldSchemaAsync(ScrapYieldSchema scrapYieldSchema, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<ScrapYieldSchema> localVarResponse = await SetScrapYieldSchemaWithHttpInfoAsync(scrapYieldSchema, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a factory&#39;s scrap/yield schema Configures how scrap/yield &#x60;raw_data&#x60; is read for a factory. A factory has at most one schema, so this is an upsert keyed on the factory.  - &#x60;scrap_json_path&#x60; / &#x60;yield_json_path&#x60;: the top-level key in   &#x60;raw_data&#x60; holding the scrap / yield amount, e.g. &#x60;scrap&#x60; for   &#x60;{\&quot;scrap\&quot;: 12.5, \&quot;yield\&quot;: 300}&#x60;. This is a plain key name, not a   JSONPath expression (no &#x60;$.&#x60;), and nested keys are not supported. - &#x60;scrap_code_json_path&#x60;: optional top-level key holding the scrap code   (reason); send an empty string to clear it. - &#x60;scrap_conversion_factor&#x60; / &#x60;yield_conversion_factor&#x60;: multipliers   (greater than 0) applied to the raw amounts. - &#x60;scrap_unit&#x60; / &#x60;yield_unit&#x60;: the unit of the converted amounts, by   &#x60;id&#x60;. Unit ids are not validated against the unit catalog.  **Create** (the factory has no schema yet): &#x60;factory&#x60; and every field above except &#x60;scrap_code_json_path&#x60; are required.  **Update** (the factory already has a schema, or &#x60;id&#x60; is given): fields you omit keep their current value. A schema cannot be moved to another factory. Sending the current values again is a no-op.  Requires an organization admin token and write access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="scrapYieldSchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ScrapYieldSchema)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<ScrapYieldSchema>> SetScrapYieldSchemaWithHttpInfoAsync(ScrapYieldSchema scrapYieldSchema, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'scrapYieldSchema' is set
            if (scrapYieldSchema == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'scrapYieldSchema' when calling ScrapYieldDataApi->SetScrapYieldSchema");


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

            localVarRequestOptions.Data = scrapYieldSchema;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<ScrapYieldSchema>("/v2/scrap_yield_schema/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetScrapYieldSchema", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
