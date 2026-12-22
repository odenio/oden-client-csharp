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
    public interface IShiftsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Delete a shift group and its shifts
        /// </summary>
        /// <remarks>
        /// Permanently deletes the shift group with &#x60;id&#x60;, together with its shifts. Its lines no longer have those shifts. Not reversible; find the id with &#x60;search_shift_groups&#x60;.  Requires an organization admin token and write access to the group&#39;s factory and lines. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteShiftGroupRequest"></param>
        /// <returns>DeleteShiftGroup200Response</returns>
        DeleteShiftGroup200Response DeleteShiftGroup(DeleteShiftGroupRequest deleteShiftGroupRequest);

        /// <summary>
        /// Delete a shift group and its shifts
        /// </summary>
        /// <remarks>
        /// Permanently deletes the shift group with &#x60;id&#x60;, together with its shifts. Its lines no longer have those shifts. Not reversible; find the id with &#x60;search_shift_groups&#x60;.  Requires an organization admin token and write access to the group&#39;s factory and lines. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteShiftGroupRequest"></param>
        /// <returns>ApiResponse of DeleteShiftGroup200Response</returns>
        ApiResponse<DeleteShiftGroup200Response> DeleteShiftGroupWithHttpInfo(DeleteShiftGroupRequest deleteShiftGroupRequest);
        /// <summary>
        /// Search shift groups by id, line, or factory
        /// </summary>
        /// <remarks>
        /// Returns shift groups with their lines and shifts. A shift group belongs to a factory, lists the lines it applies to and the ISO weekdays it covers (1 &#x3D; Monday through 7 &#x3D; Sunday), and contains shifts: named blocks of time with a start hour and minute and a length in minutes, in the factory&#39;s &#x60;timezone&#x60;.  Supply one of: - &#x60;id&#x60;: one shift group. - &#x60;line&#x60; (by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;): the groups assigned   to that line. - &#x60;factory&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;): every group in the factory, including   groups assigned to no lines.  &#x60;name&#x60; narrows the result to an exact group name. Returns an empty list when nothing matches (an unknown &#x60;id&#x60; is a 404).  Requires read access to the line, or to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchShiftGroupsRequest"></param>
        /// <returns>List&lt;ShiftGroup&gt;</returns>
        List<ShiftGroup> SearchShiftGroups(SearchShiftGroupsRequest searchShiftGroupsRequest);

        /// <summary>
        /// Search shift groups by id, line, or factory
        /// </summary>
        /// <remarks>
        /// Returns shift groups with their lines and shifts. A shift group belongs to a factory, lists the lines it applies to and the ISO weekdays it covers (1 &#x3D; Monday through 7 &#x3D; Sunday), and contains shifts: named blocks of time with a start hour and minute and a length in minutes, in the factory&#39;s &#x60;timezone&#x60;.  Supply one of: - &#x60;id&#x60;: one shift group. - &#x60;line&#x60; (by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;): the groups assigned   to that line. - &#x60;factory&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;): every group in the factory, including   groups assigned to no lines.  &#x60;name&#x60; narrows the result to an exact group name. Returns an empty list when nothing matches (an unknown &#x60;id&#x60; is a 404).  Requires read access to the line, or to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchShiftGroupsRequest"></param>
        /// <returns>ApiResponse of List&lt;ShiftGroup&gt;</returns>
        ApiResponse<List<ShiftGroup>> SearchShiftGroupsWithHttpInfo(SearchShiftGroupsRequest searchShiftGroupsRequest);
        /// <summary>
        /// Create or update a shift group, its lines, and its shifts
        /// </summary>
        /// <remarks>
        /// Creates or updates a shift group in a factory, including the lines it applies to and the shifts it contains. Omitted fields keep their current value.  **Which group**: with &#x60;id&#x60;, that group is updated; &#x60;factory&#x60; may be omitted, and if given must be the group&#39;s factory (a group cannot be moved). Without &#x60;id&#x60;, &#x60;factory&#x60; is required and the group is found by &#x60;name&#x60; in that factory: if one exists it is updated, otherwise a new group is created, which needs &#x60;name&#x60; and &#x60;days&#x60;. Repeating a create is therefore safe.  **lines**: when given, replaces the group&#39;s lines (an empty list removes them all). Each entry is a line of the group&#39;s factory, by &#x60;id&#x60; or &#x60;name&#x60;; other line fields are ignored.  **shifts**: when given, is the group&#39;s complete list of shifts. An entry with &#x60;id&#x60;, or with the &#x60;name&#x60; of an existing shift of the group, updates that shift (its omitted fields are kept); any other entry creates a shift and needs &#x60;name&#x60;, &#x60;start_hour&#x60; and &#x60;length_minutes&#x60;. Existing shifts not in the list are deleted, so &#x60;[]&#x60; removes them all. Shift names must be unique within the group and at most one shift may be &#x60;first_shift&#x60;.  &#x60;days&#x60; are ISO weekdays, 1 &#x3D; Monday through 7 &#x3D; Sunday. A line can belong to at most one &#x60;primary&#x60; group, so a primary group cannot take a line that is already in another primary group (400).  Renaming a group onto the name of another group in the same factory is a 409.  Requires an organization admin token and write access to the factory and to every line the group applies to before or after the change. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="shiftGroup"></param>
        /// <returns>ShiftGroup</returns>
        ShiftGroup SetShiftGroup(ShiftGroup shiftGroup);

        /// <summary>
        /// Create or update a shift group, its lines, and its shifts
        /// </summary>
        /// <remarks>
        /// Creates or updates a shift group in a factory, including the lines it applies to and the shifts it contains. Omitted fields keep their current value.  **Which group**: with &#x60;id&#x60;, that group is updated; &#x60;factory&#x60; may be omitted, and if given must be the group&#39;s factory (a group cannot be moved). Without &#x60;id&#x60;, &#x60;factory&#x60; is required and the group is found by &#x60;name&#x60; in that factory: if one exists it is updated, otherwise a new group is created, which needs &#x60;name&#x60; and &#x60;days&#x60;. Repeating a create is therefore safe.  **lines**: when given, replaces the group&#39;s lines (an empty list removes them all). Each entry is a line of the group&#39;s factory, by &#x60;id&#x60; or &#x60;name&#x60;; other line fields are ignored.  **shifts**: when given, is the group&#39;s complete list of shifts. An entry with &#x60;id&#x60;, or with the &#x60;name&#x60; of an existing shift of the group, updates that shift (its omitted fields are kept); any other entry creates a shift and needs &#x60;name&#x60;, &#x60;start_hour&#x60; and &#x60;length_minutes&#x60;. Existing shifts not in the list are deleted, so &#x60;[]&#x60; removes them all. Shift names must be unique within the group and at most one shift may be &#x60;first_shift&#x60;.  &#x60;days&#x60; are ISO weekdays, 1 &#x3D; Monday through 7 &#x3D; Sunday. A line can belong to at most one &#x60;primary&#x60; group, so a primary group cannot take a line that is already in another primary group (400).  Renaming a group onto the name of another group in the same factory is a 409.  Requires an organization admin token and write access to the factory and to every line the group applies to before or after the change. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="shiftGroup"></param>
        /// <returns>ApiResponse of ShiftGroup</returns>
        ApiResponse<ShiftGroup> SetShiftGroupWithHttpInfo(ShiftGroup shiftGroup);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IShiftsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Delete a shift group and its shifts
        /// </summary>
        /// <remarks>
        /// Permanently deletes the shift group with &#x60;id&#x60;, together with its shifts. Its lines no longer have those shifts. Not reversible; find the id with &#x60;search_shift_groups&#x60;.  Requires an organization admin token and write access to the group&#39;s factory and lines. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteShiftGroupRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DeleteShiftGroup200Response</returns>
        System.Threading.Tasks.Task<DeleteShiftGroup200Response> DeleteShiftGroupAsync(DeleteShiftGroupRequest deleteShiftGroupRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a shift group and its shifts
        /// </summary>
        /// <remarks>
        /// Permanently deletes the shift group with &#x60;id&#x60;, together with its shifts. Its lines no longer have those shifts. Not reversible; find the id with &#x60;search_shift_groups&#x60;.  Requires an organization admin token and write access to the group&#39;s factory and lines. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteShiftGroupRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DeleteShiftGroup200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<DeleteShiftGroup200Response>> DeleteShiftGroupWithHttpInfoAsync(DeleteShiftGroupRequest deleteShiftGroupRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search shift groups by id, line, or factory
        /// </summary>
        /// <remarks>
        /// Returns shift groups with their lines and shifts. A shift group belongs to a factory, lists the lines it applies to and the ISO weekdays it covers (1 &#x3D; Monday through 7 &#x3D; Sunday), and contains shifts: named blocks of time with a start hour and minute and a length in minutes, in the factory&#39;s &#x60;timezone&#x60;.  Supply one of: - &#x60;id&#x60;: one shift group. - &#x60;line&#x60; (by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;): the groups assigned   to that line. - &#x60;factory&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;): every group in the factory, including   groups assigned to no lines.  &#x60;name&#x60; narrows the result to an exact group name. Returns an empty list when nothing matches (an unknown &#x60;id&#x60; is a 404).  Requires read access to the line, or to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchShiftGroupsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ShiftGroup&gt;</returns>
        System.Threading.Tasks.Task<List<ShiftGroup>> SearchShiftGroupsAsync(SearchShiftGroupsRequest searchShiftGroupsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search shift groups by id, line, or factory
        /// </summary>
        /// <remarks>
        /// Returns shift groups with their lines and shifts. A shift group belongs to a factory, lists the lines it applies to and the ISO weekdays it covers (1 &#x3D; Monday through 7 &#x3D; Sunday), and contains shifts: named blocks of time with a start hour and minute and a length in minutes, in the factory&#39;s &#x60;timezone&#x60;.  Supply one of: - &#x60;id&#x60;: one shift group. - &#x60;line&#x60; (by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;): the groups assigned   to that line. - &#x60;factory&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;): every group in the factory, including   groups assigned to no lines.  &#x60;name&#x60; narrows the result to an exact group name. Returns an empty list when nothing matches (an unknown &#x60;id&#x60; is a 404).  Requires read access to the line, or to the factory. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchShiftGroupsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ShiftGroup&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<ShiftGroup>>> SearchShiftGroupsWithHttpInfoAsync(SearchShiftGroupsRequest searchShiftGroupsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update a shift group, its lines, and its shifts
        /// </summary>
        /// <remarks>
        /// Creates or updates a shift group in a factory, including the lines it applies to and the shifts it contains. Omitted fields keep their current value.  **Which group**: with &#x60;id&#x60;, that group is updated; &#x60;factory&#x60; may be omitted, and if given must be the group&#39;s factory (a group cannot be moved). Without &#x60;id&#x60;, &#x60;factory&#x60; is required and the group is found by &#x60;name&#x60; in that factory: if one exists it is updated, otherwise a new group is created, which needs &#x60;name&#x60; and &#x60;days&#x60;. Repeating a create is therefore safe.  **lines**: when given, replaces the group&#39;s lines (an empty list removes them all). Each entry is a line of the group&#39;s factory, by &#x60;id&#x60; or &#x60;name&#x60;; other line fields are ignored.  **shifts**: when given, is the group&#39;s complete list of shifts. An entry with &#x60;id&#x60;, or with the &#x60;name&#x60; of an existing shift of the group, updates that shift (its omitted fields are kept); any other entry creates a shift and needs &#x60;name&#x60;, &#x60;start_hour&#x60; and &#x60;length_minutes&#x60;. Existing shifts not in the list are deleted, so &#x60;[]&#x60; removes them all. Shift names must be unique within the group and at most one shift may be &#x60;first_shift&#x60;.  &#x60;days&#x60; are ISO weekdays, 1 &#x3D; Monday through 7 &#x3D; Sunday. A line can belong to at most one &#x60;primary&#x60; group, so a primary group cannot take a line that is already in another primary group (400).  Renaming a group onto the name of another group in the same factory is a 409.  Requires an organization admin token and write access to the factory and to every line the group applies to before or after the change. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="shiftGroup"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ShiftGroup</returns>
        System.Threading.Tasks.Task<ShiftGroup> SetShiftGroupAsync(ShiftGroup shiftGroup, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update a shift group, its lines, and its shifts
        /// </summary>
        /// <remarks>
        /// Creates or updates a shift group in a factory, including the lines it applies to and the shifts it contains. Omitted fields keep their current value.  **Which group**: with &#x60;id&#x60;, that group is updated; &#x60;factory&#x60; may be omitted, and if given must be the group&#39;s factory (a group cannot be moved). Without &#x60;id&#x60;, &#x60;factory&#x60; is required and the group is found by &#x60;name&#x60; in that factory: if one exists it is updated, otherwise a new group is created, which needs &#x60;name&#x60; and &#x60;days&#x60;. Repeating a create is therefore safe.  **lines**: when given, replaces the group&#39;s lines (an empty list removes them all). Each entry is a line of the group&#39;s factory, by &#x60;id&#x60; or &#x60;name&#x60;; other line fields are ignored.  **shifts**: when given, is the group&#39;s complete list of shifts. An entry with &#x60;id&#x60;, or with the &#x60;name&#x60; of an existing shift of the group, updates that shift (its omitted fields are kept); any other entry creates a shift and needs &#x60;name&#x60;, &#x60;start_hour&#x60; and &#x60;length_minutes&#x60;. Existing shifts not in the list are deleted, so &#x60;[]&#x60; removes them all. Shift names must be unique within the group and at most one shift may be &#x60;first_shift&#x60;.  &#x60;days&#x60; are ISO weekdays, 1 &#x3D; Monday through 7 &#x3D; Sunday. A line can belong to at most one &#x60;primary&#x60; group, so a primary group cannot take a line that is already in another primary group (400).  Renaming a group onto the name of another group in the same factory is a 409.  Requires an organization admin token and write access to the factory and to every line the group applies to before or after the change. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="shiftGroup"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ShiftGroup)</returns>
        System.Threading.Tasks.Task<ApiResponse<ShiftGroup>> SetShiftGroupWithHttpInfoAsync(ShiftGroup shiftGroup, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IShiftsApi : IShiftsApiSync, IShiftsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class ShiftsApi : IDisposable, IShiftsApi
    {
        private Oden.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="ShiftsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public ShiftsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ShiftsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public ShiftsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="ShiftsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public ShiftsApi(Oden.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="ShiftsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public ShiftsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ShiftsApi"/> class.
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
        public ShiftsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="ShiftsApi"/> class using Configuration object.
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
        public ShiftsApi(HttpClient client, Oden.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="ShiftsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public ShiftsApi(Oden.Client.ISynchronousClient client, Oden.Client.IAsynchronousClient asyncClient, Oden.Client.IReadableConfiguration configuration)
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
        /// Delete a shift group and its shifts Permanently deletes the shift group with &#x60;id&#x60;, together with its shifts. Its lines no longer have those shifts. Not reversible; find the id with &#x60;search_shift_groups&#x60;.  Requires an organization admin token and write access to the group&#39;s factory and lines. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteShiftGroupRequest"></param>
        /// <returns>DeleteShiftGroup200Response</returns>
        public DeleteShiftGroup200Response DeleteShiftGroup(DeleteShiftGroupRequest deleteShiftGroupRequest)
        {
            Oden.Client.ApiResponse<DeleteShiftGroup200Response> localVarResponse = DeleteShiftGroupWithHttpInfo(deleteShiftGroupRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a shift group and its shifts Permanently deletes the shift group with &#x60;id&#x60;, together with its shifts. Its lines no longer have those shifts. Not reversible; find the id with &#x60;search_shift_groups&#x60;.  Requires an organization admin token and write access to the group&#39;s factory and lines. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteShiftGroupRequest"></param>
        /// <returns>ApiResponse of DeleteShiftGroup200Response</returns>
        public Oden.Client.ApiResponse<DeleteShiftGroup200Response> DeleteShiftGroupWithHttpInfo(DeleteShiftGroupRequest deleteShiftGroupRequest)
        {
            // verify the required parameter 'deleteShiftGroupRequest' is set
            if (deleteShiftGroupRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'deleteShiftGroupRequest' when calling ShiftsApi->DeleteShiftGroup");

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

            localVarRequestOptions.Data = deleteShiftGroupRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<DeleteShiftGroup200Response>("/v2/shift_group/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteShiftGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a shift group and its shifts Permanently deletes the shift group with &#x60;id&#x60;, together with its shifts. Its lines no longer have those shifts. Not reversible; find the id with &#x60;search_shift_groups&#x60;.  Requires an organization admin token and write access to the group&#39;s factory and lines. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteShiftGroupRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DeleteShiftGroup200Response</returns>
        public async System.Threading.Tasks.Task<DeleteShiftGroup200Response> DeleteShiftGroupAsync(DeleteShiftGroupRequest deleteShiftGroupRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<DeleteShiftGroup200Response> localVarResponse = await DeleteShiftGroupWithHttpInfoAsync(deleteShiftGroupRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a shift group and its shifts Permanently deletes the shift group with &#x60;id&#x60;, together with its shifts. Its lines no longer have those shifts. Not reversible; find the id with &#x60;search_shift_groups&#x60;.  Requires an organization admin token and write access to the group&#39;s factory and lines. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="deleteShiftGroupRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DeleteShiftGroup200Response)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<DeleteShiftGroup200Response>> DeleteShiftGroupWithHttpInfoAsync(DeleteShiftGroupRequest deleteShiftGroupRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'deleteShiftGroupRequest' is set
            if (deleteShiftGroupRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'deleteShiftGroupRequest' when calling ShiftsApi->DeleteShiftGroup");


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

            localVarRequestOptions.Data = deleteShiftGroupRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<DeleteShiftGroup200Response>("/v2/shift_group/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteShiftGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search shift groups by id, line, or factory Returns shift groups with their lines and shifts. A shift group belongs to a factory, lists the lines it applies to and the ISO weekdays it covers (1 &#x3D; Monday through 7 &#x3D; Sunday), and contains shifts: named blocks of time with a start hour and minute and a length in minutes, in the factory&#39;s &#x60;timezone&#x60;.  Supply one of: - &#x60;id&#x60;: one shift group. - &#x60;line&#x60; (by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;): the groups assigned   to that line. - &#x60;factory&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;): every group in the factory, including   groups assigned to no lines.  &#x60;name&#x60; narrows the result to an exact group name. Returns an empty list when nothing matches (an unknown &#x60;id&#x60; is a 404).  Requires read access to the line, or to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchShiftGroupsRequest"></param>
        /// <returns>List&lt;ShiftGroup&gt;</returns>
        public List<ShiftGroup> SearchShiftGroups(SearchShiftGroupsRequest searchShiftGroupsRequest)
        {
            Oden.Client.ApiResponse<List<ShiftGroup>> localVarResponse = SearchShiftGroupsWithHttpInfo(searchShiftGroupsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search shift groups by id, line, or factory Returns shift groups with their lines and shifts. A shift group belongs to a factory, lists the lines it applies to and the ISO weekdays it covers (1 &#x3D; Monday through 7 &#x3D; Sunday), and contains shifts: named blocks of time with a start hour and minute and a length in minutes, in the factory&#39;s &#x60;timezone&#x60;.  Supply one of: - &#x60;id&#x60;: one shift group. - &#x60;line&#x60; (by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;): the groups assigned   to that line. - &#x60;factory&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;): every group in the factory, including   groups assigned to no lines.  &#x60;name&#x60; narrows the result to an exact group name. Returns an empty list when nothing matches (an unknown &#x60;id&#x60; is a 404).  Requires read access to the line, or to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchShiftGroupsRequest"></param>
        /// <returns>ApiResponse of List&lt;ShiftGroup&gt;</returns>
        public Oden.Client.ApiResponse<List<ShiftGroup>> SearchShiftGroupsWithHttpInfo(SearchShiftGroupsRequest searchShiftGroupsRequest)
        {
            // verify the required parameter 'searchShiftGroupsRequest' is set
            if (searchShiftGroupsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchShiftGroupsRequest' when calling ShiftsApi->SearchShiftGroups");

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

            localVarRequestOptions.Data = searchShiftGroupsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<ShiftGroup>>("/v2/shift_group/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchShiftGroups", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search shift groups by id, line, or factory Returns shift groups with their lines and shifts. A shift group belongs to a factory, lists the lines it applies to and the ISO weekdays it covers (1 &#x3D; Monday through 7 &#x3D; Sunday), and contains shifts: named blocks of time with a start hour and minute and a length in minutes, in the factory&#39;s &#x60;timezone&#x60;.  Supply one of: - &#x60;id&#x60;: one shift group. - &#x60;line&#x60; (by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;): the groups assigned   to that line. - &#x60;factory&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;): every group in the factory, including   groups assigned to no lines.  &#x60;name&#x60; narrows the result to an exact group name. Returns an empty list when nothing matches (an unknown &#x60;id&#x60; is a 404).  Requires read access to the line, or to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchShiftGroupsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;ShiftGroup&gt;</returns>
        public async System.Threading.Tasks.Task<List<ShiftGroup>> SearchShiftGroupsAsync(SearchShiftGroupsRequest searchShiftGroupsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<ShiftGroup>> localVarResponse = await SearchShiftGroupsWithHttpInfoAsync(searchShiftGroupsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search shift groups by id, line, or factory Returns shift groups with their lines and shifts. A shift group belongs to a factory, lists the lines it applies to and the ISO weekdays it covers (1 &#x3D; Monday through 7 &#x3D; Sunday), and contains shifts: named blocks of time with a start hour and minute and a length in minutes, in the factory&#39;s &#x60;timezone&#x60;.  Supply one of: - &#x60;id&#x60;: one shift group. - &#x60;line&#x60; (by &#x60;id&#x60;, or by &#x60;name&#x60; plus &#x60;factory&#x60;): the groups assigned   to that line. - &#x60;factory&#x60; (by &#x60;id&#x60; or &#x60;name&#x60;): every group in the factory, including   groups assigned to no lines.  &#x60;name&#x60; narrows the result to an exact group name. Returns an empty list when nothing matches (an unknown &#x60;id&#x60; is a 404).  Requires read access to the line, or to the factory. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchShiftGroupsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;ShiftGroup&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<ShiftGroup>>> SearchShiftGroupsWithHttpInfoAsync(SearchShiftGroupsRequest searchShiftGroupsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchShiftGroupsRequest' is set
            if (searchShiftGroupsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchShiftGroupsRequest' when calling ShiftsApi->SearchShiftGroups");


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

            localVarRequestOptions.Data = searchShiftGroupsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<ShiftGroup>>("/v2/shift_group/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchShiftGroups", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a shift group, its lines, and its shifts Creates or updates a shift group in a factory, including the lines it applies to and the shifts it contains. Omitted fields keep their current value.  **Which group**: with &#x60;id&#x60;, that group is updated; &#x60;factory&#x60; may be omitted, and if given must be the group&#39;s factory (a group cannot be moved). Without &#x60;id&#x60;, &#x60;factory&#x60; is required and the group is found by &#x60;name&#x60; in that factory: if one exists it is updated, otherwise a new group is created, which needs &#x60;name&#x60; and &#x60;days&#x60;. Repeating a create is therefore safe.  **lines**: when given, replaces the group&#39;s lines (an empty list removes them all). Each entry is a line of the group&#39;s factory, by &#x60;id&#x60; or &#x60;name&#x60;; other line fields are ignored.  **shifts**: when given, is the group&#39;s complete list of shifts. An entry with &#x60;id&#x60;, or with the &#x60;name&#x60; of an existing shift of the group, updates that shift (its omitted fields are kept); any other entry creates a shift and needs &#x60;name&#x60;, &#x60;start_hour&#x60; and &#x60;length_minutes&#x60;. Existing shifts not in the list are deleted, so &#x60;[]&#x60; removes them all. Shift names must be unique within the group and at most one shift may be &#x60;first_shift&#x60;.  &#x60;days&#x60; are ISO weekdays, 1 &#x3D; Monday through 7 &#x3D; Sunday. A line can belong to at most one &#x60;primary&#x60; group, so a primary group cannot take a line that is already in another primary group (400).  Renaming a group onto the name of another group in the same factory is a 409.  Requires an organization admin token and write access to the factory and to every line the group applies to before or after the change. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="shiftGroup"></param>
        /// <returns>ShiftGroup</returns>
        public ShiftGroup SetShiftGroup(ShiftGroup shiftGroup)
        {
            Oden.Client.ApiResponse<ShiftGroup> localVarResponse = SetShiftGroupWithHttpInfo(shiftGroup);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a shift group, its lines, and its shifts Creates or updates a shift group in a factory, including the lines it applies to and the shifts it contains. Omitted fields keep their current value.  **Which group**: with &#x60;id&#x60;, that group is updated; &#x60;factory&#x60; may be omitted, and if given must be the group&#39;s factory (a group cannot be moved). Without &#x60;id&#x60;, &#x60;factory&#x60; is required and the group is found by &#x60;name&#x60; in that factory: if one exists it is updated, otherwise a new group is created, which needs &#x60;name&#x60; and &#x60;days&#x60;. Repeating a create is therefore safe.  **lines**: when given, replaces the group&#39;s lines (an empty list removes them all). Each entry is a line of the group&#39;s factory, by &#x60;id&#x60; or &#x60;name&#x60;; other line fields are ignored.  **shifts**: when given, is the group&#39;s complete list of shifts. An entry with &#x60;id&#x60;, or with the &#x60;name&#x60; of an existing shift of the group, updates that shift (its omitted fields are kept); any other entry creates a shift and needs &#x60;name&#x60;, &#x60;start_hour&#x60; and &#x60;length_minutes&#x60;. Existing shifts not in the list are deleted, so &#x60;[]&#x60; removes them all. Shift names must be unique within the group and at most one shift may be &#x60;first_shift&#x60;.  &#x60;days&#x60; are ISO weekdays, 1 &#x3D; Monday through 7 &#x3D; Sunday. A line can belong to at most one &#x60;primary&#x60; group, so a primary group cannot take a line that is already in another primary group (400).  Renaming a group onto the name of another group in the same factory is a 409.  Requires an organization admin token and write access to the factory and to every line the group applies to before or after the change. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="shiftGroup"></param>
        /// <returns>ApiResponse of ShiftGroup</returns>
        public Oden.Client.ApiResponse<ShiftGroup> SetShiftGroupWithHttpInfo(ShiftGroup shiftGroup)
        {
            // verify the required parameter 'shiftGroup' is set
            if (shiftGroup == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'shiftGroup' when calling ShiftsApi->SetShiftGroup");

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

            localVarRequestOptions.Data = shiftGroup;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<ShiftGroup>("/v2/shift_group/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetShiftGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a shift group, its lines, and its shifts Creates or updates a shift group in a factory, including the lines it applies to and the shifts it contains. Omitted fields keep their current value.  **Which group**: with &#x60;id&#x60;, that group is updated; &#x60;factory&#x60; may be omitted, and if given must be the group&#39;s factory (a group cannot be moved). Without &#x60;id&#x60;, &#x60;factory&#x60; is required and the group is found by &#x60;name&#x60; in that factory: if one exists it is updated, otherwise a new group is created, which needs &#x60;name&#x60; and &#x60;days&#x60;. Repeating a create is therefore safe.  **lines**: when given, replaces the group&#39;s lines (an empty list removes them all). Each entry is a line of the group&#39;s factory, by &#x60;id&#x60; or &#x60;name&#x60;; other line fields are ignored.  **shifts**: when given, is the group&#39;s complete list of shifts. An entry with &#x60;id&#x60;, or with the &#x60;name&#x60; of an existing shift of the group, updates that shift (its omitted fields are kept); any other entry creates a shift and needs &#x60;name&#x60;, &#x60;start_hour&#x60; and &#x60;length_minutes&#x60;. Existing shifts not in the list are deleted, so &#x60;[]&#x60; removes them all. Shift names must be unique within the group and at most one shift may be &#x60;first_shift&#x60;.  &#x60;days&#x60; are ISO weekdays, 1 &#x3D; Monday through 7 &#x3D; Sunday. A line can belong to at most one &#x60;primary&#x60; group, so a primary group cannot take a line that is already in another primary group (400).  Renaming a group onto the name of another group in the same factory is a 409.  Requires an organization admin token and write access to the factory and to every line the group applies to before or after the change. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="shiftGroup"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ShiftGroup</returns>
        public async System.Threading.Tasks.Task<ShiftGroup> SetShiftGroupAsync(ShiftGroup shiftGroup, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<ShiftGroup> localVarResponse = await SetShiftGroupWithHttpInfoAsync(shiftGroup, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a shift group, its lines, and its shifts Creates or updates a shift group in a factory, including the lines it applies to and the shifts it contains. Omitted fields keep their current value.  **Which group**: with &#x60;id&#x60;, that group is updated; &#x60;factory&#x60; may be omitted, and if given must be the group&#39;s factory (a group cannot be moved). Without &#x60;id&#x60;, &#x60;factory&#x60; is required and the group is found by &#x60;name&#x60; in that factory: if one exists it is updated, otherwise a new group is created, which needs &#x60;name&#x60; and &#x60;days&#x60;. Repeating a create is therefore safe.  **lines**: when given, replaces the group&#39;s lines (an empty list removes them all). Each entry is a line of the group&#39;s factory, by &#x60;id&#x60; or &#x60;name&#x60;; other line fields are ignored.  **shifts**: when given, is the group&#39;s complete list of shifts. An entry with &#x60;id&#x60;, or with the &#x60;name&#x60; of an existing shift of the group, updates that shift (its omitted fields are kept); any other entry creates a shift and needs &#x60;name&#x60;, &#x60;start_hour&#x60; and &#x60;length_minutes&#x60;. Existing shifts not in the list are deleted, so &#x60;[]&#x60; removes them all. Shift names must be unique within the group and at most one shift may be &#x60;first_shift&#x60;.  &#x60;days&#x60; are ISO weekdays, 1 &#x3D; Monday through 7 &#x3D; Sunday. A line can belong to at most one &#x60;primary&#x60; group, so a primary group cannot take a line that is already in another primary group (400).  Renaming a group onto the name of another group in the same factory is a 409.  Requires an organization admin token and write access to the factory and to every line the group applies to before or after the change. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="shiftGroup"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ShiftGroup)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<ShiftGroup>> SetShiftGroupWithHttpInfoAsync(ShiftGroup shiftGroup, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'shiftGroup' is set
            if (shiftGroup == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'shiftGroup' when calling ShiftsApi->SetShiftGroup");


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

            localVarRequestOptions.Data = shiftGroup;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<ShiftGroup>("/v2/shift_group/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetShiftGroup", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
