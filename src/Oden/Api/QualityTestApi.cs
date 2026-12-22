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
    public interface IQualityTestApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Delete multiple quality tests
        /// </summary>
        /// <remarks>
        /// Bulk deletes quality tests, either: - All quality tests on a given &#x60;line&#x60; whose &#x60;timsetamp&#x60; is between &#x60;start_time&#x60; and &#x60;end_time&#x60; OR - All quality tests whose &#x60;id&#x60; is supplied  It will do one or the other, with a bias for &#x60;id&#x60;&#39;s if both are supplied. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="bulkDeleteQualityTestsRequest"></param>
        /// <returns></returns>
        void BulkDeleteQualityTests(BulkDeleteQualityTestsRequest bulkDeleteQualityTestsRequest);

        /// <summary>
        /// Delete multiple quality tests
        /// </summary>
        /// <remarks>
        /// Bulk deletes quality tests, either: - All quality tests on a given &#x60;line&#x60; whose &#x60;timsetamp&#x60; is between &#x60;start_time&#x60; and &#x60;end_time&#x60; OR - All quality tests whose &#x60;id&#x60; is supplied  It will do one or the other, with a bias for &#x60;id&#x60;&#39;s if both are supplied. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="bulkDeleteQualityTestsRequest"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> BulkDeleteQualityTestsWithHttpInfo(BulkDeleteQualityTestsRequest bulkDeleteQualityTestsRequest);
        /// <summary>
        /// Delete a quality test
        /// </summary>
        /// <remarks>
        /// Searches for uniqueQuality Test by:  - &#x60;id&#x60;  OR  - &#x60;interval&#x60; (of type &#x60;RUN&#x60; or &#x60;BATCH&#x60;)*  *This only work if there is a single quality test record for the interval. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <returns></returns>
        void DeleteQualityTest(QualityTest qualityTest);

        /// <summary>
        /// Delete a quality test
        /// </summary>
        /// <remarks>
        /// Searches for uniqueQuality Test by:  - &#x60;id&#x60;  OR  - &#x60;interval&#x60; (of type &#x60;RUN&#x60; or &#x60;BATCH&#x60;)*  *This only work if there is a single quality test record for the interval. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> DeleteQualityTestWithHttpInfo(QualityTest qualityTest);
        /// <summary>
        /// Search quality schemas for a factory
        /// </summary>
        /// <remarks>
        /// Searches for Quality Schema[s] by:  - &#x60;factory&#x60; 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualitySchema"></param>
        /// <returns></returns>
        void SearchQualitySchemas(QualitySchema qualitySchema);

        /// <summary>
        /// Search quality schemas for a factory
        /// </summary>
        /// <remarks>
        /// Searches for Quality Schema[s] by:  - &#x60;factory&#x60; 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualitySchema"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> SearchQualitySchemasWithHttpInfo(QualitySchema qualitySchema);
        /// <summary>
        /// Search quality tests
        /// </summary>
        /// <remarks>
        /// Searches for Quality Test[s] by:  - &#x60;id&#x60;  OR  - &#x60;interval&#x60; (of type &#x60;RUN&#x60; or &#x60;BATCH&#x60;) 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <returns></returns>
        void SearchQualityTests(QualityTest qualityTest);

        /// <summary>
        /// Search quality tests
        /// </summary>
        /// <remarks>
        /// Searches for Quality Test[s] by:  - &#x60;id&#x60;  OR  - &#x60;interval&#x60; (of type &#x60;RUN&#x60; or &#x60;BATCH&#x60;) 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> SearchQualityTestsWithHttpInfo(QualityTest qualityTest);
        /// <summary>
        /// Create or update an offline quality schema
        /// </summary>
        /// <remarks>
        /// Creates or updates a quality schema, which defines the fields of the offline quality (lab) test results sent to &#x60;set_quality_test&#x60;. A factory can have several schemas; tests reference one by its &#x60;id&#x60;.  &#x60;schema&#x60; is a JSON array (or a string containing one) of field definitions, each an object with: - &#x60;name&#x60; (required, unique): the key in the test results - &#x60;type&#x60; (required): one of &#x60;string&#x60;, &#x60;integer&#x60;, &#x60;float&#x60;, &#x60;bool&#x60;,   &#x60;object&#x60;, &#x60;array&#x60; - &#x60;label&#x60;: display name; &#x60;required&#x60;, &#x60;identifier&#x60;: booleans   (&#x60;identifier&#x60; fields together identify a test)  **Create** (no &#x60;id&#x60;): &#x60;factory&#x60; and &#x60;schema&#x60; are required. If the factory already has a schema with the same &#x60;schema&#x60; and &#x60;description&#x60;, that one is returned instead of creating a duplicate.  **Update** (with &#x60;id&#x60;, the stringified integer returned on create): &#x60;factory&#x60; is still required and must be the schema&#39;s factory. Fields you omit keep their current value.  Requires an organization admin token and write access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualitySchema"></param>
        /// <returns>QualitySchema</returns>
        QualitySchema SetQualitySchema(QualitySchema qualitySchema);

        /// <summary>
        /// Create or update an offline quality schema
        /// </summary>
        /// <remarks>
        /// Creates or updates a quality schema, which defines the fields of the offline quality (lab) test results sent to &#x60;set_quality_test&#x60;. A factory can have several schemas; tests reference one by its &#x60;id&#x60;.  &#x60;schema&#x60; is a JSON array (or a string containing one) of field definitions, each an object with: - &#x60;name&#x60; (required, unique): the key in the test results - &#x60;type&#x60; (required): one of &#x60;string&#x60;, &#x60;integer&#x60;, &#x60;float&#x60;, &#x60;bool&#x60;,   &#x60;object&#x60;, &#x60;array&#x60; - &#x60;label&#x60;: display name; &#x60;required&#x60;, &#x60;identifier&#x60;: booleans   (&#x60;identifier&#x60; fields together identify a test)  **Create** (no &#x60;id&#x60;): &#x60;factory&#x60; and &#x60;schema&#x60; are required. If the factory already has a schema with the same &#x60;schema&#x60; and &#x60;description&#x60;, that one is returned instead of creating a duplicate.  **Update** (with &#x60;id&#x60;, the stringified integer returned on create): &#x60;factory&#x60; is still required and must be the schema&#39;s factory. Fields you omit keep their current value.  Requires an organization admin token and write access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualitySchema"></param>
        /// <returns>ApiResponse of QualitySchema</returns>
        ApiResponse<QualitySchema> SetQualitySchemaWithHttpInfo(QualitySchema qualitySchema);
        /// <summary>
        /// Create or update a quality test result
        /// </summary>
        /// <remarks>
        /// Create or update a Quality Test record: - To update &#x60;id&#x60; must be supplied. Only the supplied fields will be updated, the rest will remain unchanged. - If &#x60;id&#x60; is not supplied, a new &#x60;quality_test_record&#x60; will be created. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <returns></returns>
        void SetQualityTest(QualityTest qualityTest);

        /// <summary>
        /// Create or update a quality test result
        /// </summary>
        /// <remarks>
        /// Create or update a Quality Test record: - To update &#x60;id&#x60; must be supplied. Only the supplied fields will be updated, the rest will remain unchanged. - If &#x60;id&#x60; is not supplied, a new &#x60;quality_test_record&#x60; will be created. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> SetQualityTestWithHttpInfo(QualityTest qualityTest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IQualityTestApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Delete multiple quality tests
        /// </summary>
        /// <remarks>
        /// Bulk deletes quality tests, either: - All quality tests on a given &#x60;line&#x60; whose &#x60;timsetamp&#x60; is between &#x60;start_time&#x60; and &#x60;end_time&#x60; OR - All quality tests whose &#x60;id&#x60; is supplied  It will do one or the other, with a bias for &#x60;id&#x60;&#39;s if both are supplied. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="bulkDeleteQualityTestsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task BulkDeleteQualityTestsAsync(BulkDeleteQualityTestsRequest bulkDeleteQualityTestsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete multiple quality tests
        /// </summary>
        /// <remarks>
        /// Bulk deletes quality tests, either: - All quality tests on a given &#x60;line&#x60; whose &#x60;timsetamp&#x60; is between &#x60;start_time&#x60; and &#x60;end_time&#x60; OR - All quality tests whose &#x60;id&#x60; is supplied  It will do one or the other, with a bias for &#x60;id&#x60;&#39;s if both are supplied. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="bulkDeleteQualityTestsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> BulkDeleteQualityTestsWithHttpInfoAsync(BulkDeleteQualityTestsRequest bulkDeleteQualityTestsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a quality test
        /// </summary>
        /// <remarks>
        /// Searches for uniqueQuality Test by:  - &#x60;id&#x60;  OR  - &#x60;interval&#x60; (of type &#x60;RUN&#x60; or &#x60;BATCH&#x60;)*  *This only work if there is a single quality test record for the interval. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task DeleteQualityTestAsync(QualityTest qualityTest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a quality test
        /// </summary>
        /// <remarks>
        /// Searches for uniqueQuality Test by:  - &#x60;id&#x60;  OR  - &#x60;interval&#x60; (of type &#x60;RUN&#x60; or &#x60;BATCH&#x60;)*  *This only work if there is a single quality test record for the interval. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> DeleteQualityTestWithHttpInfoAsync(QualityTest qualityTest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search quality schemas for a factory
        /// </summary>
        /// <remarks>
        /// Searches for Quality Schema[s] by:  - &#x60;factory&#x60; 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualitySchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task SearchQualitySchemasAsync(QualitySchema qualitySchema, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search quality schemas for a factory
        /// </summary>
        /// <remarks>
        /// Searches for Quality Schema[s] by:  - &#x60;factory&#x60; 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualitySchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> SearchQualitySchemasWithHttpInfoAsync(QualitySchema qualitySchema, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search quality tests
        /// </summary>
        /// <remarks>
        /// Searches for Quality Test[s] by:  - &#x60;id&#x60;  OR  - &#x60;interval&#x60; (of type &#x60;RUN&#x60; or &#x60;BATCH&#x60;) 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task SearchQualityTestsAsync(QualityTest qualityTest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search quality tests
        /// </summary>
        /// <remarks>
        /// Searches for Quality Test[s] by:  - &#x60;id&#x60;  OR  - &#x60;interval&#x60; (of type &#x60;RUN&#x60; or &#x60;BATCH&#x60;) 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> SearchQualityTestsWithHttpInfoAsync(QualityTest qualityTest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update an offline quality schema
        /// </summary>
        /// <remarks>
        /// Creates or updates a quality schema, which defines the fields of the offline quality (lab) test results sent to &#x60;set_quality_test&#x60;. A factory can have several schemas; tests reference one by its &#x60;id&#x60;.  &#x60;schema&#x60; is a JSON array (or a string containing one) of field definitions, each an object with: - &#x60;name&#x60; (required, unique): the key in the test results - &#x60;type&#x60; (required): one of &#x60;string&#x60;, &#x60;integer&#x60;, &#x60;float&#x60;, &#x60;bool&#x60;,   &#x60;object&#x60;, &#x60;array&#x60; - &#x60;label&#x60;: display name; &#x60;required&#x60;, &#x60;identifier&#x60;: booleans   (&#x60;identifier&#x60; fields together identify a test)  **Create** (no &#x60;id&#x60;): &#x60;factory&#x60; and &#x60;schema&#x60; are required. If the factory already has a schema with the same &#x60;schema&#x60; and &#x60;description&#x60;, that one is returned instead of creating a duplicate.  **Update** (with &#x60;id&#x60;, the stringified integer returned on create): &#x60;factory&#x60; is still required and must be the schema&#39;s factory. Fields you omit keep their current value.  Requires an organization admin token and write access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualitySchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of QualitySchema</returns>
        System.Threading.Tasks.Task<QualitySchema> SetQualitySchemaAsync(QualitySchema qualitySchema, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update an offline quality schema
        /// </summary>
        /// <remarks>
        /// Creates or updates a quality schema, which defines the fields of the offline quality (lab) test results sent to &#x60;set_quality_test&#x60;. A factory can have several schemas; tests reference one by its &#x60;id&#x60;.  &#x60;schema&#x60; is a JSON array (or a string containing one) of field definitions, each an object with: - &#x60;name&#x60; (required, unique): the key in the test results - &#x60;type&#x60; (required): one of &#x60;string&#x60;, &#x60;integer&#x60;, &#x60;float&#x60;, &#x60;bool&#x60;,   &#x60;object&#x60;, &#x60;array&#x60; - &#x60;label&#x60;: display name; &#x60;required&#x60;, &#x60;identifier&#x60;: booleans   (&#x60;identifier&#x60; fields together identify a test)  **Create** (no &#x60;id&#x60;): &#x60;factory&#x60; and &#x60;schema&#x60; are required. If the factory already has a schema with the same &#x60;schema&#x60; and &#x60;description&#x60;, that one is returned instead of creating a duplicate.  **Update** (with &#x60;id&#x60;, the stringified integer returned on create): &#x60;factory&#x60; is still required and must be the schema&#39;s factory. Fields you omit keep their current value.  Requires an organization admin token and write access to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualitySchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (QualitySchema)</returns>
        System.Threading.Tasks.Task<ApiResponse<QualitySchema>> SetQualitySchemaWithHttpInfoAsync(QualitySchema qualitySchema, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update a quality test result
        /// </summary>
        /// <remarks>
        /// Create or update a Quality Test record: - To update &#x60;id&#x60; must be supplied. Only the supplied fields will be updated, the rest will remain unchanged. - If &#x60;id&#x60; is not supplied, a new &#x60;quality_test_record&#x60; will be created. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        System.Threading.Tasks.Task SetQualityTestAsync(QualityTest qualityTest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update a quality test result
        /// </summary>
        /// <remarks>
        /// Create or update a Quality Test record: - To update &#x60;id&#x60; must be supplied. Only the supplied fields will be updated, the rest will remain unchanged. - If &#x60;id&#x60; is not supplied, a new &#x60;quality_test_record&#x60; will be created. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        System.Threading.Tasks.Task<ApiResponse<Object>> SetQualityTestWithHttpInfoAsync(QualityTest qualityTest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IQualityTestApi : IQualityTestApiSync, IQualityTestApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class QualityTestApi : IDisposable, IQualityTestApi
    {
        private Oden.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="QualityTestApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public QualityTestApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QualityTestApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public QualityTestApi(string basePath)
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
        /// Initializes a new instance of the <see cref="QualityTestApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public QualityTestApi(Oden.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="QualityTestApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public QualityTestApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QualityTestApi"/> class.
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
        public QualityTestApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="QualityTestApi"/> class using Configuration object.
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
        public QualityTestApi(HttpClient client, Oden.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="QualityTestApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public QualityTestApi(Oden.Client.ISynchronousClient client, Oden.Client.IAsynchronousClient asyncClient, Oden.Client.IReadableConfiguration configuration)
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
        /// Delete multiple quality tests Bulk deletes quality tests, either: - All quality tests on a given &#x60;line&#x60; whose &#x60;timsetamp&#x60; is between &#x60;start_time&#x60; and &#x60;end_time&#x60; OR - All quality tests whose &#x60;id&#x60; is supplied  It will do one or the other, with a bias for &#x60;id&#x60;&#39;s if both are supplied. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="bulkDeleteQualityTestsRequest"></param>
        /// <returns></returns>
        public void BulkDeleteQualityTests(BulkDeleteQualityTestsRequest bulkDeleteQualityTestsRequest)
        {
            BulkDeleteQualityTestsWithHttpInfo(bulkDeleteQualityTestsRequest);
        }

        /// <summary>
        /// Delete multiple quality tests Bulk deletes quality tests, either: - All quality tests on a given &#x60;line&#x60; whose &#x60;timsetamp&#x60; is between &#x60;start_time&#x60; and &#x60;end_time&#x60; OR - All quality tests whose &#x60;id&#x60; is supplied  It will do one or the other, with a bias for &#x60;id&#x60;&#39;s if both are supplied. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="bulkDeleteQualityTestsRequest"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        public Oden.Client.ApiResponse<Object> BulkDeleteQualityTestsWithHttpInfo(BulkDeleteQualityTestsRequest bulkDeleteQualityTestsRequest)
        {
            // verify the required parameter 'bulkDeleteQualityTestsRequest' is set
            if (bulkDeleteQualityTestsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'bulkDeleteQualityTestsRequest' when calling QualityTestApi->BulkDeleteQualityTests");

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

            localVarRequestOptions.Data = bulkDeleteQualityTestsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Object>("/v2/quality_tests/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("BulkDeleteQualityTests", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete multiple quality tests Bulk deletes quality tests, either: - All quality tests on a given &#x60;line&#x60; whose &#x60;timsetamp&#x60; is between &#x60;start_time&#x60; and &#x60;end_time&#x60; OR - All quality tests whose &#x60;id&#x60; is supplied  It will do one or the other, with a bias for &#x60;id&#x60;&#39;s if both are supplied. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="bulkDeleteQualityTestsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task BulkDeleteQualityTestsAsync(BulkDeleteQualityTestsRequest bulkDeleteQualityTestsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            await BulkDeleteQualityTestsWithHttpInfoAsync(bulkDeleteQualityTestsRequest, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Delete multiple quality tests Bulk deletes quality tests, either: - All quality tests on a given &#x60;line&#x60; whose &#x60;timsetamp&#x60; is between &#x60;start_time&#x60; and &#x60;end_time&#x60; OR - All quality tests whose &#x60;id&#x60; is supplied  It will do one or the other, with a bias for &#x60;id&#x60;&#39;s if both are supplied. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="bulkDeleteQualityTestsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Object>> BulkDeleteQualityTestsWithHttpInfoAsync(BulkDeleteQualityTestsRequest bulkDeleteQualityTestsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'bulkDeleteQualityTestsRequest' is set
            if (bulkDeleteQualityTestsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'bulkDeleteQualityTestsRequest' when calling QualityTestApi->BulkDeleteQualityTests");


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

            localVarRequestOptions.Data = bulkDeleteQualityTestsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Object>("/v2/quality_tests/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("BulkDeleteQualityTests", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a quality test Searches for uniqueQuality Test by:  - &#x60;id&#x60;  OR  - &#x60;interval&#x60; (of type &#x60;RUN&#x60; or &#x60;BATCH&#x60;)*  *This only work if there is a single quality test record for the interval. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <returns></returns>
        public void DeleteQualityTest(QualityTest qualityTest)
        {
            DeleteQualityTestWithHttpInfo(qualityTest);
        }

        /// <summary>
        /// Delete a quality test Searches for uniqueQuality Test by:  - &#x60;id&#x60;  OR  - &#x60;interval&#x60; (of type &#x60;RUN&#x60; or &#x60;BATCH&#x60;)*  *This only work if there is a single quality test record for the interval. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        public Oden.Client.ApiResponse<Object> DeleteQualityTestWithHttpInfo(QualityTest qualityTest)
        {
            // verify the required parameter 'qualityTest' is set
            if (qualityTest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'qualityTest' when calling QualityTestApi->DeleteQualityTest");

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

            localVarRequestOptions.Data = qualityTest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Object>("/v2/quality_test/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteQualityTest", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a quality test Searches for uniqueQuality Test by:  - &#x60;id&#x60;  OR  - &#x60;interval&#x60; (of type &#x60;RUN&#x60; or &#x60;BATCH&#x60;)*  *This only work if there is a single quality test record for the interval. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task DeleteQualityTestAsync(QualityTest qualityTest, System.Threading.CancellationToken cancellationToken = default)
        {
            await DeleteQualityTestWithHttpInfoAsync(qualityTest, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Delete a quality test Searches for uniqueQuality Test by:  - &#x60;id&#x60;  OR  - &#x60;interval&#x60; (of type &#x60;RUN&#x60; or &#x60;BATCH&#x60;)*  *This only work if there is a single quality test record for the interval. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Object>> DeleteQualityTestWithHttpInfoAsync(QualityTest qualityTest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'qualityTest' is set
            if (qualityTest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'qualityTest' when calling QualityTestApi->DeleteQualityTest");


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

            localVarRequestOptions.Data = qualityTest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Object>("/v2/quality_test/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteQualityTest", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search quality schemas for a factory Searches for Quality Schema[s] by:  - &#x60;factory&#x60; 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualitySchema"></param>
        /// <returns></returns>
        public void SearchQualitySchemas(QualitySchema qualitySchema)
        {
            SearchQualitySchemasWithHttpInfo(qualitySchema);
        }

        /// <summary>
        /// Search quality schemas for a factory Searches for Quality Schema[s] by:  - &#x60;factory&#x60; 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualitySchema"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        public Oden.Client.ApiResponse<Object> SearchQualitySchemasWithHttpInfo(QualitySchema qualitySchema)
        {
            // verify the required parameter 'qualitySchema' is set
            if (qualitySchema == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'qualitySchema' when calling QualityTestApi->SearchQualitySchemas");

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

            localVarRequestOptions.Data = qualitySchema;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Object>("/v2/quality_schema/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchQualitySchemas", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search quality schemas for a factory Searches for Quality Schema[s] by:  - &#x60;factory&#x60; 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualitySchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task SearchQualitySchemasAsync(QualitySchema qualitySchema, System.Threading.CancellationToken cancellationToken = default)
        {
            await SearchQualitySchemasWithHttpInfoAsync(qualitySchema, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Search quality schemas for a factory Searches for Quality Schema[s] by:  - &#x60;factory&#x60; 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualitySchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Object>> SearchQualitySchemasWithHttpInfoAsync(QualitySchema qualitySchema, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'qualitySchema' is set
            if (qualitySchema == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'qualitySchema' when calling QualityTestApi->SearchQualitySchemas");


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

            localVarRequestOptions.Data = qualitySchema;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Object>("/v2/quality_schema/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchQualitySchemas", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search quality tests Searches for Quality Test[s] by:  - &#x60;id&#x60;  OR  - &#x60;interval&#x60; (of type &#x60;RUN&#x60; or &#x60;BATCH&#x60;) 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <returns></returns>
        public void SearchQualityTests(QualityTest qualityTest)
        {
            SearchQualityTestsWithHttpInfo(qualityTest);
        }

        /// <summary>
        /// Search quality tests Searches for Quality Test[s] by:  - &#x60;id&#x60;  OR  - &#x60;interval&#x60; (of type &#x60;RUN&#x60; or &#x60;BATCH&#x60;) 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        public Oden.Client.ApiResponse<Object> SearchQualityTestsWithHttpInfo(QualityTest qualityTest)
        {
            // verify the required parameter 'qualityTest' is set
            if (qualityTest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'qualityTest' when calling QualityTestApi->SearchQualityTests");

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

            localVarRequestOptions.Data = qualityTest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Object>("/v2/quality_test/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchQualityTests", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search quality tests Searches for Quality Test[s] by:  - &#x60;id&#x60;  OR  - &#x60;interval&#x60; (of type &#x60;RUN&#x60; or &#x60;BATCH&#x60;) 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task SearchQualityTestsAsync(QualityTest qualityTest, System.Threading.CancellationToken cancellationToken = default)
        {
            await SearchQualityTestsWithHttpInfoAsync(qualityTest, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Search quality tests Searches for Quality Test[s] by:  - &#x60;id&#x60;  OR  - &#x60;interval&#x60; (of type &#x60;RUN&#x60; or &#x60;BATCH&#x60;) 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Object>> SearchQualityTestsWithHttpInfoAsync(QualityTest qualityTest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'qualityTest' is set
            if (qualityTest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'qualityTest' when calling QualityTestApi->SearchQualityTests");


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

            localVarRequestOptions.Data = qualityTest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Object>("/v2/quality_test/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchQualityTests", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update an offline quality schema Creates or updates a quality schema, which defines the fields of the offline quality (lab) test results sent to &#x60;set_quality_test&#x60;. A factory can have several schemas; tests reference one by its &#x60;id&#x60;.  &#x60;schema&#x60; is a JSON array (or a string containing one) of field definitions, each an object with: - &#x60;name&#x60; (required, unique): the key in the test results - &#x60;type&#x60; (required): one of &#x60;string&#x60;, &#x60;integer&#x60;, &#x60;float&#x60;, &#x60;bool&#x60;,   &#x60;object&#x60;, &#x60;array&#x60; - &#x60;label&#x60;: display name; &#x60;required&#x60;, &#x60;identifier&#x60;: booleans   (&#x60;identifier&#x60; fields together identify a test)  **Create** (no &#x60;id&#x60;): &#x60;factory&#x60; and &#x60;schema&#x60; are required. If the factory already has a schema with the same &#x60;schema&#x60; and &#x60;description&#x60;, that one is returned instead of creating a duplicate.  **Update** (with &#x60;id&#x60;, the stringified integer returned on create): &#x60;factory&#x60; is still required and must be the schema&#39;s factory. Fields you omit keep their current value.  Requires an organization admin token and write access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualitySchema"></param>
        /// <returns>QualitySchema</returns>
        public QualitySchema SetQualitySchema(QualitySchema qualitySchema)
        {
            Oden.Client.ApiResponse<QualitySchema> localVarResponse = SetQualitySchemaWithHttpInfo(qualitySchema);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update an offline quality schema Creates or updates a quality schema, which defines the fields of the offline quality (lab) test results sent to &#x60;set_quality_test&#x60;. A factory can have several schemas; tests reference one by its &#x60;id&#x60;.  &#x60;schema&#x60; is a JSON array (or a string containing one) of field definitions, each an object with: - &#x60;name&#x60; (required, unique): the key in the test results - &#x60;type&#x60; (required): one of &#x60;string&#x60;, &#x60;integer&#x60;, &#x60;float&#x60;, &#x60;bool&#x60;,   &#x60;object&#x60;, &#x60;array&#x60; - &#x60;label&#x60;: display name; &#x60;required&#x60;, &#x60;identifier&#x60;: booleans   (&#x60;identifier&#x60; fields together identify a test)  **Create** (no &#x60;id&#x60;): &#x60;factory&#x60; and &#x60;schema&#x60; are required. If the factory already has a schema with the same &#x60;schema&#x60; and &#x60;description&#x60;, that one is returned instead of creating a duplicate.  **Update** (with &#x60;id&#x60;, the stringified integer returned on create): &#x60;factory&#x60; is still required and must be the schema&#39;s factory. Fields you omit keep their current value.  Requires an organization admin token and write access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualitySchema"></param>
        /// <returns>ApiResponse of QualitySchema</returns>
        public Oden.Client.ApiResponse<QualitySchema> SetQualitySchemaWithHttpInfo(QualitySchema qualitySchema)
        {
            // verify the required parameter 'qualitySchema' is set
            if (qualitySchema == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'qualitySchema' when calling QualityTestApi->SetQualitySchema");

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

            localVarRequestOptions.Data = qualitySchema;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<QualitySchema>("/v2/quality_schema/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetQualitySchema", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update an offline quality schema Creates or updates a quality schema, which defines the fields of the offline quality (lab) test results sent to &#x60;set_quality_test&#x60;. A factory can have several schemas; tests reference one by its &#x60;id&#x60;.  &#x60;schema&#x60; is a JSON array (or a string containing one) of field definitions, each an object with: - &#x60;name&#x60; (required, unique): the key in the test results - &#x60;type&#x60; (required): one of &#x60;string&#x60;, &#x60;integer&#x60;, &#x60;float&#x60;, &#x60;bool&#x60;,   &#x60;object&#x60;, &#x60;array&#x60; - &#x60;label&#x60;: display name; &#x60;required&#x60;, &#x60;identifier&#x60;: booleans   (&#x60;identifier&#x60; fields together identify a test)  **Create** (no &#x60;id&#x60;): &#x60;factory&#x60; and &#x60;schema&#x60; are required. If the factory already has a schema with the same &#x60;schema&#x60; and &#x60;description&#x60;, that one is returned instead of creating a duplicate.  **Update** (with &#x60;id&#x60;, the stringified integer returned on create): &#x60;factory&#x60; is still required and must be the schema&#39;s factory. Fields you omit keep their current value.  Requires an organization admin token and write access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualitySchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of QualitySchema</returns>
        public async System.Threading.Tasks.Task<QualitySchema> SetQualitySchemaAsync(QualitySchema qualitySchema, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<QualitySchema> localVarResponse = await SetQualitySchemaWithHttpInfoAsync(qualitySchema, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update an offline quality schema Creates or updates a quality schema, which defines the fields of the offline quality (lab) test results sent to &#x60;set_quality_test&#x60;. A factory can have several schemas; tests reference one by its &#x60;id&#x60;.  &#x60;schema&#x60; is a JSON array (or a string containing one) of field definitions, each an object with: - &#x60;name&#x60; (required, unique): the key in the test results - &#x60;type&#x60; (required): one of &#x60;string&#x60;, &#x60;integer&#x60;, &#x60;float&#x60;, &#x60;bool&#x60;,   &#x60;object&#x60;, &#x60;array&#x60; - &#x60;label&#x60;: display name; &#x60;required&#x60;, &#x60;identifier&#x60;: booleans   (&#x60;identifier&#x60; fields together identify a test)  **Create** (no &#x60;id&#x60;): &#x60;factory&#x60; and &#x60;schema&#x60; are required. If the factory already has a schema with the same &#x60;schema&#x60; and &#x60;description&#x60;, that one is returned instead of creating a duplicate.  **Update** (with &#x60;id&#x60;, the stringified integer returned on create): &#x60;factory&#x60; is still required and must be the schema&#39;s factory. Fields you omit keep their current value.  Requires an organization admin token and write access to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualitySchema"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (QualitySchema)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<QualitySchema>> SetQualitySchemaWithHttpInfoAsync(QualitySchema qualitySchema, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'qualitySchema' is set
            if (qualitySchema == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'qualitySchema' when calling QualityTestApi->SetQualitySchema");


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

            localVarRequestOptions.Data = qualitySchema;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<QualitySchema>("/v2/quality_schema/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetQualitySchema", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a quality test result Create or update a Quality Test record: - To update &#x60;id&#x60; must be supplied. Only the supplied fields will be updated, the rest will remain unchanged. - If &#x60;id&#x60; is not supplied, a new &#x60;quality_test_record&#x60; will be created. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <returns></returns>
        public void SetQualityTest(QualityTest qualityTest)
        {
            SetQualityTestWithHttpInfo(qualityTest);
        }

        /// <summary>
        /// Create or update a quality test result Create or update a Quality Test record: - To update &#x60;id&#x60; must be supplied. Only the supplied fields will be updated, the rest will remain unchanged. - If &#x60;id&#x60; is not supplied, a new &#x60;quality_test_record&#x60; will be created. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <returns>ApiResponse of Object(void)</returns>
        public Oden.Client.ApiResponse<Object> SetQualityTestWithHttpInfo(QualityTest qualityTest)
        {
            // verify the required parameter 'qualityTest' is set
            if (qualityTest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'qualityTest' when calling QualityTestApi->SetQualityTest");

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

            localVarRequestOptions.Data = qualityTest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Object>("/v2/quality_test/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetQualityTest", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a quality test result Create or update a Quality Test record: - To update &#x60;id&#x60; must be supplied. Only the supplied fields will be updated, the rest will remain unchanged. - If &#x60;id&#x60; is not supplied, a new &#x60;quality_test_record&#x60; will be created. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of void</returns>
        public async System.Threading.Tasks.Task SetQualityTestAsync(QualityTest qualityTest, System.Threading.CancellationToken cancellationToken = default)
        {
            await SetQualityTestWithHttpInfoAsync(qualityTest, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Create or update a quality test result Create or update a Quality Test record: - To update &#x60;id&#x60; must be supplied. Only the supplied fields will be updated, the rest will remain unchanged. - If &#x60;id&#x60; is not supplied, a new &#x60;quality_test_record&#x60; will be created. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="qualityTest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Object>> SetQualityTestWithHttpInfoAsync(QualityTest qualityTest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'qualityTest' is set
            if (qualityTest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'qualityTest' when calling QualityTestApi->SetQualityTest");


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

            localVarRequestOptions.Data = qualityTest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Object>("/v2/quality_test/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetQualityTest", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
