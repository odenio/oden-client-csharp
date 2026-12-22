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
    public interface ILineAttributesApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Delete a line attribute type
        /// </summary>
        /// <remarks>
        /// Deletes a line attribute type identified by &#x60;id&#x60; or by &#x60;name&#x60; (&#x60;id&#x60; wins when both are sent). Its values are deleted with it, and every line tagged with one of them loses that tag. Returns the type as it was before deletion. Deleting a type that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="attributeType"></param>
        /// <returns>AttributeType</returns>
        AttributeType DeleteAttributeType(AttributeType attributeType);

        /// <summary>
        /// Delete a line attribute type
        /// </summary>
        /// <remarks>
        /// Deletes a line attribute type identified by &#x60;id&#x60; or by &#x60;name&#x60; (&#x60;id&#x60; wins when both are sent). Its values are deleted with it, and every line tagged with one of them loses that tag. Returns the type as it was before deletion. Deleting a type that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="attributeType"></param>
        /// <returns>ApiResponse of AttributeType</returns>
        ApiResponse<AttributeType> DeleteAttributeTypeWithHttpInfo(AttributeType attributeType);
        /// <summary>
        /// Remove attribute values from a line
        /// </summary>
        /// <remarks>
        /// Removes the listed attribute values from one &#x60;line&#x60; (required; by &#x60;id&#x60;, or &#x60;name&#x60; plus &#x60;factory&#x60;). &#x60;attributes&#x60; is required and needs at least one entry, each an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;) and a &#x60;value&#x60; that type allows. Removing a value the line does not carry is a no-op, so the call is idempotent. The attribute types and their values are not changed. Returns the line&#39;s complete attribute set after the change.  Requires an organization admin token and write permission on the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteLineAttributesRequest"></param>
        /// <returns>SearchLineAttributes200ResponseInner</returns>
        SearchLineAttributes200ResponseInner DeleteLineAttributes(DeleteLineAttributesRequest deleteLineAttributesRequest);

        /// <summary>
        /// Remove attribute values from a line
        /// </summary>
        /// <remarks>
        /// Removes the listed attribute values from one &#x60;line&#x60; (required; by &#x60;id&#x60;, or &#x60;name&#x60; plus &#x60;factory&#x60;). &#x60;attributes&#x60; is required and needs at least one entry, each an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;) and a &#x60;value&#x60; that type allows. Removing a value the line does not carry is a no-op, so the call is idempotent. The attribute types and their values are not changed. Returns the line&#39;s complete attribute set after the change.  Requires an organization admin token and write permission on the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteLineAttributesRequest"></param>
        /// <returns>ApiResponse of SearchLineAttributes200ResponseInner</returns>
        ApiResponse<SearchLineAttributes200ResponseInner> DeleteLineAttributesWithHttpInfo(DeleteLineAttributesRequest deleteLineAttributesRequest);
        /// <summary>
        /// Search line attribute types
        /// </summary>
        /// <remarks>
        /// Lists the line attribute types defined for your organization, each with the values it allows. A line attribute type (for example \&quot;Process Type\&quot; with values \&quot;Extrusion\&quot; and \&quot;Molding\&quot;) classifies lines; use &#x60;set_line_attributes&#x60; to tag a line with one of its values and &#x60;search_lines_by_attribute&#x60; to find lines by value.  Filter by &#x60;id&#x60; or exact &#x60;name&#x60;; send &#x60;{}&#x60; to list every type. The result is always an array, empty when nothing matches. Sorted by name.  Line attribute types are not product attributes: for those use &#x60;search_product_attributes&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <returns>List&lt;AttributeType&gt;</returns>
        List<AttributeType> SearchAttributeTypes(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine);

        /// <summary>
        /// Search line attribute types
        /// </summary>
        /// <remarks>
        /// Lists the line attribute types defined for your organization, each with the values it allows. A line attribute type (for example \&quot;Process Type\&quot; with values \&quot;Extrusion\&quot; and \&quot;Molding\&quot;) classifies lines; use &#x60;set_line_attributes&#x60; to tag a line with one of its values and &#x60;search_lines_by_attribute&#x60; to find lines by value.  Filter by &#x60;id&#x60; or exact &#x60;name&#x60;; send &#x60;{}&#x60; to list every type. The result is always an array, empty when nothing matches. Sorted by name.  Line attribute types are not product attributes: for those use &#x60;search_product_attributes&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <returns>ApiResponse of List&lt;AttributeType&gt;</returns>
        ApiResponse<List<AttributeType>> SearchAttributeTypesWithHttpInfo(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine);
        /// <summary>
        /// Get the attribute values set on lines
        /// </summary>
        /// <remarks>
        /// Returns the attribute values currently set on each of the given &#x60;lines&#x60; (required, at least one). Identify each line by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;, as in &#x60;search_lines&#x60;; each entry must resolve to exactly one line. Returns one entry per line, in request order, with an empty &#x60;attributes&#x60; list for a line that has none. Requires read permission on every line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchLineAttributesRequest"></param>
        /// <returns>List&lt;SearchLineAttributes200ResponseInner&gt;</returns>
        List<SearchLineAttributes200ResponseInner> SearchLineAttributes(SearchLineAttributesRequest searchLineAttributesRequest);

        /// <summary>
        /// Get the attribute values set on lines
        /// </summary>
        /// <remarks>
        /// Returns the attribute values currently set on each of the given &#x60;lines&#x60; (required, at least one). Identify each line by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;, as in &#x60;search_lines&#x60;; each entry must resolve to exactly one line. Returns one entry per line, in request order, with an empty &#x60;attributes&#x60; list for a line that has none. Requires read permission on every line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchLineAttributesRequest"></param>
        /// <returns>ApiResponse of List&lt;SearchLineAttributes200ResponseInner&gt;</returns>
        ApiResponse<List<SearchLineAttributes200ResponseInner>> SearchLineAttributesWithHttpInfo(SearchLineAttributesRequest searchLineAttributesRequest);
        /// <summary>
        /// Find lines by attribute value
        /// </summary>
        /// <remarks>
        /// Returns the visible lines of your organization whose attribute values match &#x60;conditions&#x60; (required, at least one). Each condition names an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;), a &#x60;value&#x60; that type allows, and an &#x60;operator&#x60;: &#x60;equal&#x60; (default, the line carries the value) or &#x60;not_equal&#x60; (it does not). &#x60;combiner&#x60; joins the conditions: &#x60;and&#x60; (default, every condition holds) or &#x60;or&#x60; (at least one holds).  Lines you cannot read are left out. Returns an empty array when nothing matches; an unknown attribute type is 404 and a value the type does not allow is 400. Sorted by line name. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchLinesByAttributeRequest"></param>
        /// <returns>List&lt;Line&gt;</returns>
        List<Line> SearchLinesByAttribute(SearchLinesByAttributeRequest searchLinesByAttributeRequest);

        /// <summary>
        /// Find lines by attribute value
        /// </summary>
        /// <remarks>
        /// Returns the visible lines of your organization whose attribute values match &#x60;conditions&#x60; (required, at least one). Each condition names an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;), a &#x60;value&#x60; that type allows, and an &#x60;operator&#x60;: &#x60;equal&#x60; (default, the line carries the value) or &#x60;not_equal&#x60; (it does not). &#x60;combiner&#x60; joins the conditions: &#x60;and&#x60; (default, every condition holds) or &#x60;or&#x60; (at least one holds).  Lines you cannot read are left out. Returns an empty array when nothing matches; an unknown attribute type is 404 and a value the type does not allow is 400. Sorted by line name. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchLinesByAttributeRequest"></param>
        /// <returns>ApiResponse of List&lt;Line&gt;</returns>
        ApiResponse<List<Line>> SearchLinesByAttributeWithHttpInfo(SearchLinesByAttributeRequest searchLinesByAttributeRequest);
        /// <summary>
        /// Create or update a line attribute type
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; is required; &#x60;values&#x60; is the optional list of allowed values. Creating a type whose &#x60;name&#x60; already exists in your organization returns the existing type unchanged when &#x60;values&#x60; is omitted or lists exactly the same values (so a retry is safe), and 409 otherwise; update it by &#x60;id&#x60; instead.  **Update** (with &#x60;id&#x60;): &#x60;name&#x60; renames the type (409 if another type already has that name). &#x60;values&#x60;, when present, is the complete new list of allowed values: values not in it are removed, and every line tagged with a removed value loses that tag. Omit &#x60;values&#x60; to keep them unchanged. &#x60;values: []&#x60; is rejected; delete the type instead. Values are case-sensitive and must be unique and non-empty.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="attributeType"></param>
        /// <returns>AttributeType</returns>
        AttributeType SetAttributeType(AttributeType attributeType);

        /// <summary>
        /// Create or update a line attribute type
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; is required; &#x60;values&#x60; is the optional list of allowed values. Creating a type whose &#x60;name&#x60; already exists in your organization returns the existing type unchanged when &#x60;values&#x60; is omitted or lists exactly the same values (so a retry is safe), and 409 otherwise; update it by &#x60;id&#x60; instead.  **Update** (with &#x60;id&#x60;): &#x60;name&#x60; renames the type (409 if another type already has that name). &#x60;values&#x60;, when present, is the complete new list of allowed values: values not in it are removed, and every line tagged with a removed value loses that tag. Omit &#x60;values&#x60; to keep them unchanged. &#x60;values: []&#x60; is rejected; delete the type instead. Values are case-sensitive and must be unique and non-empty.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="attributeType"></param>
        /// <returns>ApiResponse of AttributeType</returns>
        ApiResponse<AttributeType> SetAttributeTypeWithHttpInfo(AttributeType attributeType);
        /// <summary>
        /// Set attribute values on a line
        /// </summary>
        /// <remarks>
        /// Sets attribute values on one &#x60;line&#x60; (required; by &#x60;id&#x60;, or &#x60;name&#x60; plus &#x60;factory&#x60;). Each entry of &#x60;attributes&#x60; names an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;) of the line&#39;s organization and one of that type&#39;s allowed &#x60;values&#x60;; the type and value must already exist (create them with &#x60;set_attribute_type&#x60;). A line may carry several values of the same type.  &#x60;mode&#x60; decides what happens to values already on the line: - &#x60;replace_types&#x60; (default): for each attribute type mentioned in   &#x60;attributes&#x60;, the line&#39;s values of that type become exactly the ones sent;   values of types not mentioned are kept. Setting \&quot;Process Type\&quot; does not drop   an existing \&quot;Region\&quot;. - &#x60;replace_all&#x60;: &#x60;attributes&#x60; is the line&#39;s complete new set; every current   value not in it is removed. &#x60;attributes: []&#x60; clears the line. - &#x60;add&#x60;: the values are added; nothing is removed.  Every mode is idempotent. Unknown or other-organization attribute types are 404, values a type does not allow are 400 (the error lists the allowed values), and nothing is written in either case. Returns the line&#39;s complete attribute set after the change.  Requires an organization admin token and write permission on the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setLineAttributesRequest"></param>
        /// <returns>SearchLineAttributes200ResponseInner</returns>
        SearchLineAttributes200ResponseInner SetLineAttributes(SetLineAttributesRequest setLineAttributesRequest);

        /// <summary>
        /// Set attribute values on a line
        /// </summary>
        /// <remarks>
        /// Sets attribute values on one &#x60;line&#x60; (required; by &#x60;id&#x60;, or &#x60;name&#x60; plus &#x60;factory&#x60;). Each entry of &#x60;attributes&#x60; names an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;) of the line&#39;s organization and one of that type&#39;s allowed &#x60;values&#x60;; the type and value must already exist (create them with &#x60;set_attribute_type&#x60;). A line may carry several values of the same type.  &#x60;mode&#x60; decides what happens to values already on the line: - &#x60;replace_types&#x60; (default): for each attribute type mentioned in   &#x60;attributes&#x60;, the line&#39;s values of that type become exactly the ones sent;   values of types not mentioned are kept. Setting \&quot;Process Type\&quot; does not drop   an existing \&quot;Region\&quot;. - &#x60;replace_all&#x60;: &#x60;attributes&#x60; is the line&#39;s complete new set; every current   value not in it is removed. &#x60;attributes: []&#x60; clears the line. - &#x60;add&#x60;: the values are added; nothing is removed.  Every mode is idempotent. Unknown or other-organization attribute types are 404, values a type does not allow are 400 (the error lists the allowed values), and nothing is written in either case. Returns the line&#39;s complete attribute set after the change.  Requires an organization admin token and write permission on the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setLineAttributesRequest"></param>
        /// <returns>ApiResponse of SearchLineAttributes200ResponseInner</returns>
        ApiResponse<SearchLineAttributes200ResponseInner> SetLineAttributesWithHttpInfo(SetLineAttributesRequest setLineAttributesRequest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface ILineAttributesApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Delete a line attribute type
        /// </summary>
        /// <remarks>
        /// Deletes a line attribute type identified by &#x60;id&#x60; or by &#x60;name&#x60; (&#x60;id&#x60; wins when both are sent). Its values are deleted with it, and every line tagged with one of them loses that tag. Returns the type as it was before deletion. Deleting a type that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="attributeType"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AttributeType</returns>
        System.Threading.Tasks.Task<AttributeType> DeleteAttributeTypeAsync(AttributeType attributeType, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a line attribute type
        /// </summary>
        /// <remarks>
        /// Deletes a line attribute type identified by &#x60;id&#x60; or by &#x60;name&#x60; (&#x60;id&#x60; wins when both are sent). Its values are deleted with it, and every line tagged with one of them loses that tag. Returns the type as it was before deletion. Deleting a type that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="attributeType"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AttributeType)</returns>
        System.Threading.Tasks.Task<ApiResponse<AttributeType>> DeleteAttributeTypeWithHttpInfoAsync(AttributeType attributeType, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Remove attribute values from a line
        /// </summary>
        /// <remarks>
        /// Removes the listed attribute values from one &#x60;line&#x60; (required; by &#x60;id&#x60;, or &#x60;name&#x60; plus &#x60;factory&#x60;). &#x60;attributes&#x60; is required and needs at least one entry, each an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;) and a &#x60;value&#x60; that type allows. Removing a value the line does not carry is a no-op, so the call is idempotent. The attribute types and their values are not changed. Returns the line&#39;s complete attribute set after the change.  Requires an organization admin token and write permission on the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteLineAttributesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchLineAttributes200ResponseInner</returns>
        System.Threading.Tasks.Task<SearchLineAttributes200ResponseInner> DeleteLineAttributesAsync(DeleteLineAttributesRequest deleteLineAttributesRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Remove attribute values from a line
        /// </summary>
        /// <remarks>
        /// Removes the listed attribute values from one &#x60;line&#x60; (required; by &#x60;id&#x60;, or &#x60;name&#x60; plus &#x60;factory&#x60;). &#x60;attributes&#x60; is required and needs at least one entry, each an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;) and a &#x60;value&#x60; that type allows. Removing a value the line does not carry is a no-op, so the call is idempotent. The attribute types and their values are not changed. Returns the line&#39;s complete attribute set after the change.  Requires an organization admin token and write permission on the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteLineAttributesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchLineAttributes200ResponseInner)</returns>
        System.Threading.Tasks.Task<ApiResponse<SearchLineAttributes200ResponseInner>> DeleteLineAttributesWithHttpInfoAsync(DeleteLineAttributesRequest deleteLineAttributesRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search line attribute types
        /// </summary>
        /// <remarks>
        /// Lists the line attribute types defined for your organization, each with the values it allows. A line attribute type (for example \&quot;Process Type\&quot; with values \&quot;Extrusion\&quot; and \&quot;Molding\&quot;) classifies lines; use &#x60;set_line_attributes&#x60; to tag a line with one of its values and &#x60;search_lines_by_attribute&#x60; to find lines by value.  Filter by &#x60;id&#x60; or exact &#x60;name&#x60;; send &#x60;{}&#x60; to list every type. The result is always an array, empty when nothing matches. Sorted by name.  Line attribute types are not product attributes: for those use &#x60;search_product_attributes&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;AttributeType&gt;</returns>
        System.Threading.Tasks.Task<List<AttributeType>> SearchAttributeTypesAsync(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search line attribute types
        /// </summary>
        /// <remarks>
        /// Lists the line attribute types defined for your organization, each with the values it allows. A line attribute type (for example \&quot;Process Type\&quot; with values \&quot;Extrusion\&quot; and \&quot;Molding\&quot;) classifies lines; use &#x60;set_line_attributes&#x60; to tag a line with one of its values and &#x60;search_lines_by_attribute&#x60; to find lines by value.  Filter by &#x60;id&#x60; or exact &#x60;name&#x60;; send &#x60;{}&#x60; to list every type. The result is always an array, empty when nothing matches. Sorted by name.  Line attribute types are not product attributes: for those use &#x60;search_product_attributes&#x60;. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;AttributeType&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<AttributeType>>> SearchAttributeTypesWithHttpInfoAsync(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get the attribute values set on lines
        /// </summary>
        /// <remarks>
        /// Returns the attribute values currently set on each of the given &#x60;lines&#x60; (required, at least one). Identify each line by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;, as in &#x60;search_lines&#x60;; each entry must resolve to exactly one line. Returns one entry per line, in request order, with an empty &#x60;attributes&#x60; list for a line that has none. Requires read permission on every line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchLineAttributesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;SearchLineAttributes200ResponseInner&gt;</returns>
        System.Threading.Tasks.Task<List<SearchLineAttributes200ResponseInner>> SearchLineAttributesAsync(SearchLineAttributesRequest searchLineAttributesRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Get the attribute values set on lines
        /// </summary>
        /// <remarks>
        /// Returns the attribute values currently set on each of the given &#x60;lines&#x60; (required, at least one). Identify each line by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;, as in &#x60;search_lines&#x60;; each entry must resolve to exactly one line. Returns one entry per line, in request order, with an empty &#x60;attributes&#x60; list for a line that has none. Requires read permission on every line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchLineAttributesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;SearchLineAttributes200ResponseInner&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<SearchLineAttributes200ResponseInner>>> SearchLineAttributesWithHttpInfoAsync(SearchLineAttributesRequest searchLineAttributesRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Find lines by attribute value
        /// </summary>
        /// <remarks>
        /// Returns the visible lines of your organization whose attribute values match &#x60;conditions&#x60; (required, at least one). Each condition names an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;), a &#x60;value&#x60; that type allows, and an &#x60;operator&#x60;: &#x60;equal&#x60; (default, the line carries the value) or &#x60;not_equal&#x60; (it does not). &#x60;combiner&#x60; joins the conditions: &#x60;and&#x60; (default, every condition holds) or &#x60;or&#x60; (at least one holds).  Lines you cannot read are left out. Returns an empty array when nothing matches; an unknown attribute type is 404 and a value the type does not allow is 400. Sorted by line name. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchLinesByAttributeRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Line&gt;</returns>
        System.Threading.Tasks.Task<List<Line>> SearchLinesByAttributeAsync(SearchLinesByAttributeRequest searchLinesByAttributeRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Find lines by attribute value
        /// </summary>
        /// <remarks>
        /// Returns the visible lines of your organization whose attribute values match &#x60;conditions&#x60; (required, at least one). Each condition names an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;), a &#x60;value&#x60; that type allows, and an &#x60;operator&#x60;: &#x60;equal&#x60; (default, the line carries the value) or &#x60;not_equal&#x60; (it does not). &#x60;combiner&#x60; joins the conditions: &#x60;and&#x60; (default, every condition holds) or &#x60;or&#x60; (at least one holds).  Lines you cannot read are left out. Returns an empty array when nothing matches; an unknown attribute type is 404 and a value the type does not allow is 400. Sorted by line name. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchLinesByAttributeRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Line&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Line>>> SearchLinesByAttributeWithHttpInfoAsync(SearchLinesByAttributeRequest searchLinesByAttributeRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update a line attribute type
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; is required; &#x60;values&#x60; is the optional list of allowed values. Creating a type whose &#x60;name&#x60; already exists in your organization returns the existing type unchanged when &#x60;values&#x60; is omitted or lists exactly the same values (so a retry is safe), and 409 otherwise; update it by &#x60;id&#x60; instead.  **Update** (with &#x60;id&#x60;): &#x60;name&#x60; renames the type (409 if another type already has that name). &#x60;values&#x60;, when present, is the complete new list of allowed values: values not in it are removed, and every line tagged with a removed value loses that tag. Omit &#x60;values&#x60; to keep them unchanged. &#x60;values: []&#x60; is rejected; delete the type instead. Values are case-sensitive and must be unique and non-empty.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="attributeType"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AttributeType</returns>
        System.Threading.Tasks.Task<AttributeType> SetAttributeTypeAsync(AttributeType attributeType, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update a line attribute type
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;name&#x60; is required; &#x60;values&#x60; is the optional list of allowed values. Creating a type whose &#x60;name&#x60; already exists in your organization returns the existing type unchanged when &#x60;values&#x60; is omitted or lists exactly the same values (so a retry is safe), and 409 otherwise; update it by &#x60;id&#x60; instead.  **Update** (with &#x60;id&#x60;): &#x60;name&#x60; renames the type (409 if another type already has that name). &#x60;values&#x60;, when present, is the complete new list of allowed values: values not in it are removed, and every line tagged with a removed value loses that tag. Omit &#x60;values&#x60; to keep them unchanged. &#x60;values: []&#x60; is rejected; delete the type instead. Values are case-sensitive and must be unique and non-empty.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="attributeType"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AttributeType)</returns>
        System.Threading.Tasks.Task<ApiResponse<AttributeType>> SetAttributeTypeWithHttpInfoAsync(AttributeType attributeType, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set attribute values on a line
        /// </summary>
        /// <remarks>
        /// Sets attribute values on one &#x60;line&#x60; (required; by &#x60;id&#x60;, or &#x60;name&#x60; plus &#x60;factory&#x60;). Each entry of &#x60;attributes&#x60; names an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;) of the line&#39;s organization and one of that type&#39;s allowed &#x60;values&#x60;; the type and value must already exist (create them with &#x60;set_attribute_type&#x60;). A line may carry several values of the same type.  &#x60;mode&#x60; decides what happens to values already on the line: - &#x60;replace_types&#x60; (default): for each attribute type mentioned in   &#x60;attributes&#x60;, the line&#39;s values of that type become exactly the ones sent;   values of types not mentioned are kept. Setting \&quot;Process Type\&quot; does not drop   an existing \&quot;Region\&quot;. - &#x60;replace_all&#x60;: &#x60;attributes&#x60; is the line&#39;s complete new set; every current   value not in it is removed. &#x60;attributes: []&#x60; clears the line. - &#x60;add&#x60;: the values are added; nothing is removed.  Every mode is idempotent. Unknown or other-organization attribute types are 404, values a type does not allow are 400 (the error lists the allowed values), and nothing is written in either case. Returns the line&#39;s complete attribute set after the change.  Requires an organization admin token and write permission on the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setLineAttributesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchLineAttributes200ResponseInner</returns>
        System.Threading.Tasks.Task<SearchLineAttributes200ResponseInner> SetLineAttributesAsync(SetLineAttributesRequest setLineAttributesRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Set attribute values on a line
        /// </summary>
        /// <remarks>
        /// Sets attribute values on one &#x60;line&#x60; (required; by &#x60;id&#x60;, or &#x60;name&#x60; plus &#x60;factory&#x60;). Each entry of &#x60;attributes&#x60; names an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;) of the line&#39;s organization and one of that type&#39;s allowed &#x60;values&#x60;; the type and value must already exist (create them with &#x60;set_attribute_type&#x60;). A line may carry several values of the same type.  &#x60;mode&#x60; decides what happens to values already on the line: - &#x60;replace_types&#x60; (default): for each attribute type mentioned in   &#x60;attributes&#x60;, the line&#39;s values of that type become exactly the ones sent;   values of types not mentioned are kept. Setting \&quot;Process Type\&quot; does not drop   an existing \&quot;Region\&quot;. - &#x60;replace_all&#x60;: &#x60;attributes&#x60; is the line&#39;s complete new set; every current   value not in it is removed. &#x60;attributes: []&#x60; clears the line. - &#x60;add&#x60;: the values are added; nothing is removed.  Every mode is idempotent. Unknown or other-organization attribute types are 404, values a type does not allow are 400 (the error lists the allowed values), and nothing is written in either case. Returns the line&#39;s complete attribute set after the change.  Requires an organization admin token and write permission on the line. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setLineAttributesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchLineAttributes200ResponseInner)</returns>
        System.Threading.Tasks.Task<ApiResponse<SearchLineAttributes200ResponseInner>> SetLineAttributesWithHttpInfoAsync(SetLineAttributesRequest setLineAttributesRequest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface ILineAttributesApi : ILineAttributesApiSync, ILineAttributesApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class LineAttributesApi : IDisposable, ILineAttributesApi
    {
        private Oden.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="LineAttributesApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public LineAttributesApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LineAttributesApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public LineAttributesApi(string basePath)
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
        /// Initializes a new instance of the <see cref="LineAttributesApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public LineAttributesApi(Oden.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="LineAttributesApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public LineAttributesApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LineAttributesApi"/> class.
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
        public LineAttributesApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="LineAttributesApi"/> class using Configuration object.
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
        public LineAttributesApi(HttpClient client, Oden.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="LineAttributesApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public LineAttributesApi(Oden.Client.ISynchronousClient client, Oden.Client.IAsynchronousClient asyncClient, Oden.Client.IReadableConfiguration configuration)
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
        /// Delete a line attribute type Deletes a line attribute type identified by &#x60;id&#x60; or by &#x60;name&#x60; (&#x60;id&#x60; wins when both are sent). Its values are deleted with it, and every line tagged with one of them loses that tag. Returns the type as it was before deletion. Deleting a type that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="attributeType"></param>
        /// <returns>AttributeType</returns>
        public AttributeType DeleteAttributeType(AttributeType attributeType)
        {
            Oden.Client.ApiResponse<AttributeType> localVarResponse = DeleteAttributeTypeWithHttpInfo(attributeType);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a line attribute type Deletes a line attribute type identified by &#x60;id&#x60; or by &#x60;name&#x60; (&#x60;id&#x60; wins when both are sent). Its values are deleted with it, and every line tagged with one of them loses that tag. Returns the type as it was before deletion. Deleting a type that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="attributeType"></param>
        /// <returns>ApiResponse of AttributeType</returns>
        public Oden.Client.ApiResponse<AttributeType> DeleteAttributeTypeWithHttpInfo(AttributeType attributeType)
        {
            // verify the required parameter 'attributeType' is set
            if (attributeType == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'attributeType' when calling LineAttributesApi->DeleteAttributeType");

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

            localVarRequestOptions.Data = attributeType;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<AttributeType>("/v2/attribute_type/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteAttributeType", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a line attribute type Deletes a line attribute type identified by &#x60;id&#x60; or by &#x60;name&#x60; (&#x60;id&#x60; wins when both are sent). Its values are deleted with it, and every line tagged with one of them loses that tag. Returns the type as it was before deletion. Deleting a type that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="attributeType"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AttributeType</returns>
        public async System.Threading.Tasks.Task<AttributeType> DeleteAttributeTypeAsync(AttributeType attributeType, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<AttributeType> localVarResponse = await DeleteAttributeTypeWithHttpInfoAsync(attributeType, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a line attribute type Deletes a line attribute type identified by &#x60;id&#x60; or by &#x60;name&#x60; (&#x60;id&#x60; wins when both are sent). Its values are deleted with it, and every line tagged with one of them loses that tag. Returns the type as it was before deletion. Deleting a type that does not exist (or was already deleted) is a 404.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="attributeType"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AttributeType)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<AttributeType>> DeleteAttributeTypeWithHttpInfoAsync(AttributeType attributeType, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'attributeType' is set
            if (attributeType == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'attributeType' when calling LineAttributesApi->DeleteAttributeType");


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

            localVarRequestOptions.Data = attributeType;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<AttributeType>("/v2/attribute_type/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteAttributeType", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Remove attribute values from a line Removes the listed attribute values from one &#x60;line&#x60; (required; by &#x60;id&#x60;, or &#x60;name&#x60; plus &#x60;factory&#x60;). &#x60;attributes&#x60; is required and needs at least one entry, each an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;) and a &#x60;value&#x60; that type allows. Removing a value the line does not carry is a no-op, so the call is idempotent. The attribute types and their values are not changed. Returns the line&#39;s complete attribute set after the change.  Requires an organization admin token and write permission on the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteLineAttributesRequest"></param>
        /// <returns>SearchLineAttributes200ResponseInner</returns>
        public SearchLineAttributes200ResponseInner DeleteLineAttributes(DeleteLineAttributesRequest deleteLineAttributesRequest)
        {
            Oden.Client.ApiResponse<SearchLineAttributes200ResponseInner> localVarResponse = DeleteLineAttributesWithHttpInfo(deleteLineAttributesRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Remove attribute values from a line Removes the listed attribute values from one &#x60;line&#x60; (required; by &#x60;id&#x60;, or &#x60;name&#x60; plus &#x60;factory&#x60;). &#x60;attributes&#x60; is required and needs at least one entry, each an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;) and a &#x60;value&#x60; that type allows. Removing a value the line does not carry is a no-op, so the call is idempotent. The attribute types and their values are not changed. Returns the line&#39;s complete attribute set after the change.  Requires an organization admin token and write permission on the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteLineAttributesRequest"></param>
        /// <returns>ApiResponse of SearchLineAttributes200ResponseInner</returns>
        public Oden.Client.ApiResponse<SearchLineAttributes200ResponseInner> DeleteLineAttributesWithHttpInfo(DeleteLineAttributesRequest deleteLineAttributesRequest)
        {
            // verify the required parameter 'deleteLineAttributesRequest' is set
            if (deleteLineAttributesRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'deleteLineAttributesRequest' when calling LineAttributesApi->DeleteLineAttributes");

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

            localVarRequestOptions.Data = deleteLineAttributesRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<SearchLineAttributes200ResponseInner>("/v2/line_attributes/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteLineAttributes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Remove attribute values from a line Removes the listed attribute values from one &#x60;line&#x60; (required; by &#x60;id&#x60;, or &#x60;name&#x60; plus &#x60;factory&#x60;). &#x60;attributes&#x60; is required and needs at least one entry, each an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;) and a &#x60;value&#x60; that type allows. Removing a value the line does not carry is a no-op, so the call is idempotent. The attribute types and their values are not changed. Returns the line&#39;s complete attribute set after the change.  Requires an organization admin token and write permission on the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteLineAttributesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchLineAttributes200ResponseInner</returns>
        public async System.Threading.Tasks.Task<SearchLineAttributes200ResponseInner> DeleteLineAttributesAsync(DeleteLineAttributesRequest deleteLineAttributesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<SearchLineAttributes200ResponseInner> localVarResponse = await DeleteLineAttributesWithHttpInfoAsync(deleteLineAttributesRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Remove attribute values from a line Removes the listed attribute values from one &#x60;line&#x60; (required; by &#x60;id&#x60;, or &#x60;name&#x60; plus &#x60;factory&#x60;). &#x60;attributes&#x60; is required and needs at least one entry, each an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;) and a &#x60;value&#x60; that type allows. Removing a value the line does not carry is a no-op, so the call is idempotent. The attribute types and their values are not changed. Returns the line&#39;s complete attribute set after the change.  Requires an organization admin token and write permission on the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteLineAttributesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchLineAttributes200ResponseInner)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<SearchLineAttributes200ResponseInner>> DeleteLineAttributesWithHttpInfoAsync(DeleteLineAttributesRequest deleteLineAttributesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'deleteLineAttributesRequest' is set
            if (deleteLineAttributesRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'deleteLineAttributesRequest' when calling LineAttributesApi->DeleteLineAttributes");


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

            localVarRequestOptions.Data = deleteLineAttributesRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<SearchLineAttributes200ResponseInner>("/v2/line_attributes/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteLineAttributes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search line attribute types Lists the line attribute types defined for your organization, each with the values it allows. A line attribute type (for example \&quot;Process Type\&quot; with values \&quot;Extrusion\&quot; and \&quot;Molding\&quot;) classifies lines; use &#x60;set_line_attributes&#x60; to tag a line with one of its values and &#x60;search_lines_by_attribute&#x60; to find lines by value.  Filter by &#x60;id&#x60; or exact &#x60;name&#x60;; send &#x60;{}&#x60; to list every type. The result is always an array, empty when nothing matches. Sorted by name.  Line attribute types are not product attributes: for those use &#x60;search_product_attributes&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <returns>List&lt;AttributeType&gt;</returns>
        public List<AttributeType> SearchAttributeTypes(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine)
        {
            Oden.Client.ApiResponse<List<AttributeType>> localVarResponse = SearchAttributeTypesWithHttpInfo(setCalculatedMetricRequestMachine);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search line attribute types Lists the line attribute types defined for your organization, each with the values it allows. A line attribute type (for example \&quot;Process Type\&quot; with values \&quot;Extrusion\&quot; and \&quot;Molding\&quot;) classifies lines; use &#x60;set_line_attributes&#x60; to tag a line with one of its values and &#x60;search_lines_by_attribute&#x60; to find lines by value.  Filter by &#x60;id&#x60; or exact &#x60;name&#x60;; send &#x60;{}&#x60; to list every type. The result is always an array, empty when nothing matches. Sorted by name.  Line attribute types are not product attributes: for those use &#x60;search_product_attributes&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <returns>ApiResponse of List&lt;AttributeType&gt;</returns>
        public Oden.Client.ApiResponse<List<AttributeType>> SearchAttributeTypesWithHttpInfo(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine)
        {
            // verify the required parameter 'setCalculatedMetricRequestMachine' is set
            if (setCalculatedMetricRequestMachine == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setCalculatedMetricRequestMachine' when calling LineAttributesApi->SearchAttributeTypes");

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
            var localVarResponse = this.Client.Post<List<AttributeType>>("/v2/attribute_type/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchAttributeTypes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search line attribute types Lists the line attribute types defined for your organization, each with the values it allows. A line attribute type (for example \&quot;Process Type\&quot; with values \&quot;Extrusion\&quot; and \&quot;Molding\&quot;) classifies lines; use &#x60;set_line_attributes&#x60; to tag a line with one of its values and &#x60;search_lines_by_attribute&#x60; to find lines by value.  Filter by &#x60;id&#x60; or exact &#x60;name&#x60;; send &#x60;{}&#x60; to list every type. The result is always an array, empty when nothing matches. Sorted by name.  Line attribute types are not product attributes: for those use &#x60;search_product_attributes&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;AttributeType&gt;</returns>
        public async System.Threading.Tasks.Task<List<AttributeType>> SearchAttributeTypesAsync(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<AttributeType>> localVarResponse = await SearchAttributeTypesWithHttpInfoAsync(setCalculatedMetricRequestMachine, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search line attribute types Lists the line attribute types defined for your organization, each with the values it allows. A line attribute type (for example \&quot;Process Type\&quot; with values \&quot;Extrusion\&quot; and \&quot;Molding\&quot;) classifies lines; use &#x60;set_line_attributes&#x60; to tag a line with one of its values and &#x60;search_lines_by_attribute&#x60; to find lines by value.  Filter by &#x60;id&#x60; or exact &#x60;name&#x60;; send &#x60;{}&#x60; to list every type. The result is always an array, empty when nothing matches. Sorted by name.  Line attribute types are not product attributes: for those use &#x60;search_product_attributes&#x60;. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setCalculatedMetricRequestMachine"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;AttributeType&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<AttributeType>>> SearchAttributeTypesWithHttpInfoAsync(SetCalculatedMetricRequestMachine setCalculatedMetricRequestMachine, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setCalculatedMetricRequestMachine' is set
            if (setCalculatedMetricRequestMachine == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setCalculatedMetricRequestMachine' when calling LineAttributesApi->SearchAttributeTypes");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<AttributeType>>("/v2/attribute_type/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchAttributeTypes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the attribute values set on lines Returns the attribute values currently set on each of the given &#x60;lines&#x60; (required, at least one). Identify each line by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;, as in &#x60;search_lines&#x60;; each entry must resolve to exactly one line. Returns one entry per line, in request order, with an empty &#x60;attributes&#x60; list for a line that has none. Requires read permission on every line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchLineAttributesRequest"></param>
        /// <returns>List&lt;SearchLineAttributes200ResponseInner&gt;</returns>
        public List<SearchLineAttributes200ResponseInner> SearchLineAttributes(SearchLineAttributesRequest searchLineAttributesRequest)
        {
            Oden.Client.ApiResponse<List<SearchLineAttributes200ResponseInner>> localVarResponse = SearchLineAttributesWithHttpInfo(searchLineAttributesRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the attribute values set on lines Returns the attribute values currently set on each of the given &#x60;lines&#x60; (required, at least one). Identify each line by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;, as in &#x60;search_lines&#x60;; each entry must resolve to exactly one line. Returns one entry per line, in request order, with an empty &#x60;attributes&#x60; list for a line that has none. Requires read permission on every line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchLineAttributesRequest"></param>
        /// <returns>ApiResponse of List&lt;SearchLineAttributes200ResponseInner&gt;</returns>
        public Oden.Client.ApiResponse<List<SearchLineAttributes200ResponseInner>> SearchLineAttributesWithHttpInfo(SearchLineAttributesRequest searchLineAttributesRequest)
        {
            // verify the required parameter 'searchLineAttributesRequest' is set
            if (searchLineAttributesRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchLineAttributesRequest' when calling LineAttributesApi->SearchLineAttributes");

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

            localVarRequestOptions.Data = searchLineAttributesRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<SearchLineAttributes200ResponseInner>>("/v2/line_attributes/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchLineAttributes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get the attribute values set on lines Returns the attribute values currently set on each of the given &#x60;lines&#x60; (required, at least one). Identify each line by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;, as in &#x60;search_lines&#x60;; each entry must resolve to exactly one line. Returns one entry per line, in request order, with an empty &#x60;attributes&#x60; list for a line that has none. Requires read permission on every line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchLineAttributesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;SearchLineAttributes200ResponseInner&gt;</returns>
        public async System.Threading.Tasks.Task<List<SearchLineAttributes200ResponseInner>> SearchLineAttributesAsync(SearchLineAttributesRequest searchLineAttributesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<SearchLineAttributes200ResponseInner>> localVarResponse = await SearchLineAttributesWithHttpInfoAsync(searchLineAttributesRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get the attribute values set on lines Returns the attribute values currently set on each of the given &#x60;lines&#x60; (required, at least one). Identify each line by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;, as in &#x60;search_lines&#x60;; each entry must resolve to exactly one line. Returns one entry per line, in request order, with an empty &#x60;attributes&#x60; list for a line that has none. Requires read permission on every line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchLineAttributesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;SearchLineAttributes200ResponseInner&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<SearchLineAttributes200ResponseInner>>> SearchLineAttributesWithHttpInfoAsync(SearchLineAttributesRequest searchLineAttributesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchLineAttributesRequest' is set
            if (searchLineAttributesRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchLineAttributesRequest' when calling LineAttributesApi->SearchLineAttributes");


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

            localVarRequestOptions.Data = searchLineAttributesRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<SearchLineAttributes200ResponseInner>>("/v2/line_attributes/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchLineAttributes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Find lines by attribute value Returns the visible lines of your organization whose attribute values match &#x60;conditions&#x60; (required, at least one). Each condition names an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;), a &#x60;value&#x60; that type allows, and an &#x60;operator&#x60;: &#x60;equal&#x60; (default, the line carries the value) or &#x60;not_equal&#x60; (it does not). &#x60;combiner&#x60; joins the conditions: &#x60;and&#x60; (default, every condition holds) or &#x60;or&#x60; (at least one holds).  Lines you cannot read are left out. Returns an empty array when nothing matches; an unknown attribute type is 404 and a value the type does not allow is 400. Sorted by line name. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchLinesByAttributeRequest"></param>
        /// <returns>List&lt;Line&gt;</returns>
        public List<Line> SearchLinesByAttribute(SearchLinesByAttributeRequest searchLinesByAttributeRequest)
        {
            Oden.Client.ApiResponse<List<Line>> localVarResponse = SearchLinesByAttributeWithHttpInfo(searchLinesByAttributeRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Find lines by attribute value Returns the visible lines of your organization whose attribute values match &#x60;conditions&#x60; (required, at least one). Each condition names an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;), a &#x60;value&#x60; that type allows, and an &#x60;operator&#x60;: &#x60;equal&#x60; (default, the line carries the value) or &#x60;not_equal&#x60; (it does not). &#x60;combiner&#x60; joins the conditions: &#x60;and&#x60; (default, every condition holds) or &#x60;or&#x60; (at least one holds).  Lines you cannot read are left out. Returns an empty array when nothing matches; an unknown attribute type is 404 and a value the type does not allow is 400. Sorted by line name. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchLinesByAttributeRequest"></param>
        /// <returns>ApiResponse of List&lt;Line&gt;</returns>
        public Oden.Client.ApiResponse<List<Line>> SearchLinesByAttributeWithHttpInfo(SearchLinesByAttributeRequest searchLinesByAttributeRequest)
        {
            // verify the required parameter 'searchLinesByAttributeRequest' is set
            if (searchLinesByAttributeRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchLinesByAttributeRequest' when calling LineAttributesApi->SearchLinesByAttribute");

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

            localVarRequestOptions.Data = searchLinesByAttributeRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<Line>>("/v2/line/search_by_attributes", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchLinesByAttribute", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Find lines by attribute value Returns the visible lines of your organization whose attribute values match &#x60;conditions&#x60; (required, at least one). Each condition names an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;), a &#x60;value&#x60; that type allows, and an &#x60;operator&#x60;: &#x60;equal&#x60; (default, the line carries the value) or &#x60;not_equal&#x60; (it does not). &#x60;combiner&#x60; joins the conditions: &#x60;and&#x60; (default, every condition holds) or &#x60;or&#x60; (at least one holds).  Lines you cannot read are left out. Returns an empty array when nothing matches; an unknown attribute type is 404 and a value the type does not allow is 400. Sorted by line name. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchLinesByAttributeRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Line&gt;</returns>
        public async System.Threading.Tasks.Task<List<Line>> SearchLinesByAttributeAsync(SearchLinesByAttributeRequest searchLinesByAttributeRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<Line>> localVarResponse = await SearchLinesByAttributeWithHttpInfoAsync(searchLinesByAttributeRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Find lines by attribute value Returns the visible lines of your organization whose attribute values match &#x60;conditions&#x60; (required, at least one). Each condition names an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;), a &#x60;value&#x60; that type allows, and an &#x60;operator&#x60;: &#x60;equal&#x60; (default, the line carries the value) or &#x60;not_equal&#x60; (it does not). &#x60;combiner&#x60; joins the conditions: &#x60;and&#x60; (default, every condition holds) or &#x60;or&#x60; (at least one holds).  Lines you cannot read are left out. Returns an empty array when nothing matches; an unknown attribute type is 404 and a value the type does not allow is 400. Sorted by line name. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchLinesByAttributeRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Line&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<Line>>> SearchLinesByAttributeWithHttpInfoAsync(SearchLinesByAttributeRequest searchLinesByAttributeRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchLinesByAttributeRequest' is set
            if (searchLinesByAttributeRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchLinesByAttributeRequest' when calling LineAttributesApi->SearchLinesByAttribute");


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

            localVarRequestOptions.Data = searchLinesByAttributeRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Line>>("/v2/line/search_by_attributes", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchLinesByAttribute", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a line attribute type **Create** (no &#x60;id&#x60;): &#x60;name&#x60; is required; &#x60;values&#x60; is the optional list of allowed values. Creating a type whose &#x60;name&#x60; already exists in your organization returns the existing type unchanged when &#x60;values&#x60; is omitted or lists exactly the same values (so a retry is safe), and 409 otherwise; update it by &#x60;id&#x60; instead.  **Update** (with &#x60;id&#x60;): &#x60;name&#x60; renames the type (409 if another type already has that name). &#x60;values&#x60;, when present, is the complete new list of allowed values: values not in it are removed, and every line tagged with a removed value loses that tag. Omit &#x60;values&#x60; to keep them unchanged. &#x60;values: []&#x60; is rejected; delete the type instead. Values are case-sensitive and must be unique and non-empty.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="attributeType"></param>
        /// <returns>AttributeType</returns>
        public AttributeType SetAttributeType(AttributeType attributeType)
        {
            Oden.Client.ApiResponse<AttributeType> localVarResponse = SetAttributeTypeWithHttpInfo(attributeType);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a line attribute type **Create** (no &#x60;id&#x60;): &#x60;name&#x60; is required; &#x60;values&#x60; is the optional list of allowed values. Creating a type whose &#x60;name&#x60; already exists in your organization returns the existing type unchanged when &#x60;values&#x60; is omitted or lists exactly the same values (so a retry is safe), and 409 otherwise; update it by &#x60;id&#x60; instead.  **Update** (with &#x60;id&#x60;): &#x60;name&#x60; renames the type (409 if another type already has that name). &#x60;values&#x60;, when present, is the complete new list of allowed values: values not in it are removed, and every line tagged with a removed value loses that tag. Omit &#x60;values&#x60; to keep them unchanged. &#x60;values: []&#x60; is rejected; delete the type instead. Values are case-sensitive and must be unique and non-empty.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="attributeType"></param>
        /// <returns>ApiResponse of AttributeType</returns>
        public Oden.Client.ApiResponse<AttributeType> SetAttributeTypeWithHttpInfo(AttributeType attributeType)
        {
            // verify the required parameter 'attributeType' is set
            if (attributeType == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'attributeType' when calling LineAttributesApi->SetAttributeType");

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

            localVarRequestOptions.Data = attributeType;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<AttributeType>("/v2/attribute_type/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetAttributeType", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a line attribute type **Create** (no &#x60;id&#x60;): &#x60;name&#x60; is required; &#x60;values&#x60; is the optional list of allowed values. Creating a type whose &#x60;name&#x60; already exists in your organization returns the existing type unchanged when &#x60;values&#x60; is omitted or lists exactly the same values (so a retry is safe), and 409 otherwise; update it by &#x60;id&#x60; instead.  **Update** (with &#x60;id&#x60;): &#x60;name&#x60; renames the type (409 if another type already has that name). &#x60;values&#x60;, when present, is the complete new list of allowed values: values not in it are removed, and every line tagged with a removed value loses that tag. Omit &#x60;values&#x60; to keep them unchanged. &#x60;values: []&#x60; is rejected; delete the type instead. Values are case-sensitive and must be unique and non-empty.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="attributeType"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of AttributeType</returns>
        public async System.Threading.Tasks.Task<AttributeType> SetAttributeTypeAsync(AttributeType attributeType, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<AttributeType> localVarResponse = await SetAttributeTypeWithHttpInfoAsync(attributeType, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a line attribute type **Create** (no &#x60;id&#x60;): &#x60;name&#x60; is required; &#x60;values&#x60; is the optional list of allowed values. Creating a type whose &#x60;name&#x60; already exists in your organization returns the existing type unchanged when &#x60;values&#x60; is omitted or lists exactly the same values (so a retry is safe), and 409 otherwise; update it by &#x60;id&#x60; instead.  **Update** (with &#x60;id&#x60;): &#x60;name&#x60; renames the type (409 if another type already has that name). &#x60;values&#x60;, when present, is the complete new list of allowed values: values not in it are removed, and every line tagged with a removed value loses that tag. Omit &#x60;values&#x60; to keep them unchanged. &#x60;values: []&#x60; is rejected; delete the type instead. Values are case-sensitive and must be unique and non-empty.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="attributeType"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (AttributeType)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<AttributeType>> SetAttributeTypeWithHttpInfoAsync(AttributeType attributeType, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'attributeType' is set
            if (attributeType == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'attributeType' when calling LineAttributesApi->SetAttributeType");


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

            localVarRequestOptions.Data = attributeType;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<AttributeType>("/v2/attribute_type/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetAttributeType", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Set attribute values on a line Sets attribute values on one &#x60;line&#x60; (required; by &#x60;id&#x60;, or &#x60;name&#x60; plus &#x60;factory&#x60;). Each entry of &#x60;attributes&#x60; names an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;) of the line&#39;s organization and one of that type&#39;s allowed &#x60;values&#x60;; the type and value must already exist (create them with &#x60;set_attribute_type&#x60;). A line may carry several values of the same type.  &#x60;mode&#x60; decides what happens to values already on the line: - &#x60;replace_types&#x60; (default): for each attribute type mentioned in   &#x60;attributes&#x60;, the line&#39;s values of that type become exactly the ones sent;   values of types not mentioned are kept. Setting \&quot;Process Type\&quot; does not drop   an existing \&quot;Region\&quot;. - &#x60;replace_all&#x60;: &#x60;attributes&#x60; is the line&#39;s complete new set; every current   value not in it is removed. &#x60;attributes: []&#x60; clears the line. - &#x60;add&#x60;: the values are added; nothing is removed.  Every mode is idempotent. Unknown or other-organization attribute types are 404, values a type does not allow are 400 (the error lists the allowed values), and nothing is written in either case. Returns the line&#39;s complete attribute set after the change.  Requires an organization admin token and write permission on the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setLineAttributesRequest"></param>
        /// <returns>SearchLineAttributes200ResponseInner</returns>
        public SearchLineAttributes200ResponseInner SetLineAttributes(SetLineAttributesRequest setLineAttributesRequest)
        {
            Oden.Client.ApiResponse<SearchLineAttributes200ResponseInner> localVarResponse = SetLineAttributesWithHttpInfo(setLineAttributesRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Set attribute values on a line Sets attribute values on one &#x60;line&#x60; (required; by &#x60;id&#x60;, or &#x60;name&#x60; plus &#x60;factory&#x60;). Each entry of &#x60;attributes&#x60; names an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;) of the line&#39;s organization and one of that type&#39;s allowed &#x60;values&#x60;; the type and value must already exist (create them with &#x60;set_attribute_type&#x60;). A line may carry several values of the same type.  &#x60;mode&#x60; decides what happens to values already on the line: - &#x60;replace_types&#x60; (default): for each attribute type mentioned in   &#x60;attributes&#x60;, the line&#39;s values of that type become exactly the ones sent;   values of types not mentioned are kept. Setting \&quot;Process Type\&quot; does not drop   an existing \&quot;Region\&quot;. - &#x60;replace_all&#x60;: &#x60;attributes&#x60; is the line&#39;s complete new set; every current   value not in it is removed. &#x60;attributes: []&#x60; clears the line. - &#x60;add&#x60;: the values are added; nothing is removed.  Every mode is idempotent. Unknown or other-organization attribute types are 404, values a type does not allow are 400 (the error lists the allowed values), and nothing is written in either case. Returns the line&#39;s complete attribute set after the change.  Requires an organization admin token and write permission on the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setLineAttributesRequest"></param>
        /// <returns>ApiResponse of SearchLineAttributes200ResponseInner</returns>
        public Oden.Client.ApiResponse<SearchLineAttributes200ResponseInner> SetLineAttributesWithHttpInfo(SetLineAttributesRequest setLineAttributesRequest)
        {
            // verify the required parameter 'setLineAttributesRequest' is set
            if (setLineAttributesRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setLineAttributesRequest' when calling LineAttributesApi->SetLineAttributes");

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

            localVarRequestOptions.Data = setLineAttributesRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<SearchLineAttributes200ResponseInner>("/v2/line_attributes/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetLineAttributes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Set attribute values on a line Sets attribute values on one &#x60;line&#x60; (required; by &#x60;id&#x60;, or &#x60;name&#x60; plus &#x60;factory&#x60;). Each entry of &#x60;attributes&#x60; names an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;) of the line&#39;s organization and one of that type&#39;s allowed &#x60;values&#x60;; the type and value must already exist (create them with &#x60;set_attribute_type&#x60;). A line may carry several values of the same type.  &#x60;mode&#x60; decides what happens to values already on the line: - &#x60;replace_types&#x60; (default): for each attribute type mentioned in   &#x60;attributes&#x60;, the line&#39;s values of that type become exactly the ones sent;   values of types not mentioned are kept. Setting \&quot;Process Type\&quot; does not drop   an existing \&quot;Region\&quot;. - &#x60;replace_all&#x60;: &#x60;attributes&#x60; is the line&#39;s complete new set; every current   value not in it is removed. &#x60;attributes: []&#x60; clears the line. - &#x60;add&#x60;: the values are added; nothing is removed.  Every mode is idempotent. Unknown or other-organization attribute types are 404, values a type does not allow are 400 (the error lists the allowed values), and nothing is written in either case. Returns the line&#39;s complete attribute set after the change.  Requires an organization admin token and write permission on the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setLineAttributesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchLineAttributes200ResponseInner</returns>
        public async System.Threading.Tasks.Task<SearchLineAttributes200ResponseInner> SetLineAttributesAsync(SetLineAttributesRequest setLineAttributesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<SearchLineAttributes200ResponseInner> localVarResponse = await SetLineAttributesWithHttpInfoAsync(setLineAttributesRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Set attribute values on a line Sets attribute values on one &#x60;line&#x60; (required; by &#x60;id&#x60;, or &#x60;name&#x60; plus &#x60;factory&#x60;). Each entry of &#x60;attributes&#x60; names an attribute type (by &#x60;id&#x60; or &#x60;name&#x60;) of the line&#39;s organization and one of that type&#39;s allowed &#x60;values&#x60;; the type and value must already exist (create them with &#x60;set_attribute_type&#x60;). A line may carry several values of the same type.  &#x60;mode&#x60; decides what happens to values already on the line: - &#x60;replace_types&#x60; (default): for each attribute type mentioned in   &#x60;attributes&#x60;, the line&#39;s values of that type become exactly the ones sent;   values of types not mentioned are kept. Setting \&quot;Process Type\&quot; does not drop   an existing \&quot;Region\&quot;. - &#x60;replace_all&#x60;: &#x60;attributes&#x60; is the line&#39;s complete new set; every current   value not in it is removed. &#x60;attributes: []&#x60; clears the line. - &#x60;add&#x60;: the values are added; nothing is removed.  Every mode is idempotent. Unknown or other-organization attribute types are 404, values a type does not allow are 400 (the error lists the allowed values), and nothing is written in either case. Returns the line&#39;s complete attribute set after the change.  Requires an organization admin token and write permission on the line. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setLineAttributesRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchLineAttributes200ResponseInner)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<SearchLineAttributes200ResponseInner>> SetLineAttributesWithHttpInfoAsync(SetLineAttributesRequest setLineAttributesRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setLineAttributesRequest' is set
            if (setLineAttributesRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setLineAttributesRequest' when calling LineAttributesApi->SetLineAttributes");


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

            localVarRequestOptions.Data = setLineAttributesRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<SearchLineAttributes200ResponseInner>("/v2/line_attributes/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetLineAttributes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
