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
    public interface IUsersApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Create an operator or monitor login for a factory
        /// </summary>
        /// <remarks>
        /// Creates an operator or monitor user: a login shared by a factory&#39;s shop floor screens rather than one person&#39;s account. You choose the password; no email is sent, and the password is never returned.  &#x60;username&#x60; must have the form of an email address. &#x60;factory&#x60; is a factory of your organization, by &#x60;id&#x60; or &#x60;name&#x60;. A username already used in that factory is a 400.  After a 500, check &#x60;search_users&#x60; before trying again: the user can exist without a working login, in which case delete it and create it again.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createFactoryUserRequest"></param>
        /// <returns>User</returns>
        User CreateFactoryUser(CreateFactoryUserRequest createFactoryUserRequest);

        /// <summary>
        /// Create an operator or monitor login for a factory
        /// </summary>
        /// <remarks>
        /// Creates an operator or monitor user: a login shared by a factory&#39;s shop floor screens rather than one person&#39;s account. You choose the password; no email is sent, and the password is never returned.  &#x60;username&#x60; must have the form of an email address. &#x60;factory&#x60; is a factory of your organization, by &#x60;id&#x60; or &#x60;name&#x60;. A username already used in that factory is a 400.  After a 500, check &#x60;search_users&#x60; before trying again: the user can exist without a working login, in which case delete it and create it again.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createFactoryUserRequest"></param>
        /// <returns>ApiResponse of User</returns>
        ApiResponse<User> CreateFactoryUserWithHttpInfo(CreateFactoryUserRequest createFactoryUserRequest);
        /// <summary>
        /// Create a user and email them an invite
        /// </summary>
        /// <remarks>
        /// Creates a user in your organization who signs in to Oden with their own email address, and emails them an invite to activate their account. No email is sent when their email domain signs in through your organization&#39;s SSO.  &#x60;username&#x60; must be an email address, and one already in use is a 409. Set &#x60;org_admin&#x60; to make the user an organization admin, who can manage users and change configuration for the whole organization. It defaults to false.  Creating a user who was deleted earlier restores them with their previous id and teams. Their organization admin status is set by this request.  For a shared operator or monitor login, use &#x60;create_factory_user&#x60;.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createUserRequest"></param>
        /// <returns>User</returns>
        User CreateUser(CreateUserRequest createUserRequest);

        /// <summary>
        /// Create a user and email them an invite
        /// </summary>
        /// <remarks>
        /// Creates a user in your organization who signs in to Oden with their own email address, and emails them an invite to activate their account. No email is sent when their email domain signs in through your organization&#39;s SSO.  &#x60;username&#x60; must be an email address, and one already in use is a 409. Set &#x60;org_admin&#x60; to make the user an organization admin, who can manage users and change configuration for the whole organization. It defaults to false.  Creating a user who was deleted earlier restores them with their previous id and teams. Their organization admin status is set by this request.  For a shared operator or monitor login, use &#x60;create_factory_user&#x60;.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createUserRequest"></param>
        /// <returns>ApiResponse of User</returns>
        ApiResponse<User> CreateUserWithHttpInfo(CreateUserRequest createUserRequest);
        /// <summary>
        /// Delete a user
        /// </summary>
        /// <remarks>
        /// Deletes the user with &#x60;id&#x60;, of any type, and their login, so they can no longer sign in. The login of a user who signs in through SSO belongs to your identity provider and is not deleted, but it no longer gives access to Oden.  A 503 means the delete did not finish; send the same request again. You cannot delete your own user (403).  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>DeleteUser200Response</returns>
        DeleteUser200Response DeleteUser(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);

        /// <summary>
        /// Delete a user
        /// </summary>
        /// <remarks>
        /// Deletes the user with &#x60;id&#x60;, of any type, and their login, so they can no longer sign in. The login of a user who signs in through SSO belongs to your identity provider and is not deleted, but it no longer gives access to Oden.  A 503 means the delete did not finish; send the same request again. You cannot delete your own user (403).  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of DeleteUser200Response</returns>
        ApiResponse<DeleteUser200Response> DeleteUserWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);
        /// <summary>
        /// Email a user a new invite
        /// </summary>
        /// <remarks>
        /// Sends a new invite to a user who has not activated their account yet, for example because the first invite expired.  A user who has already activated is a 409, and should reset their password instead. A user with no login is also a 409, and must be deleted and created again. SSO, operator and monitor users have no invite (400).  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>DeleteUser200Response</returns>
        DeleteUser200Response ResendUserInvite(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);

        /// <summary>
        /// Email a user a new invite
        /// </summary>
        /// <remarks>
        /// Sends a new invite to a user who has not activated their account yet, for example because the first invite expired.  A user who has already activated is a 409, and should reset their password instead. A user with no login is also a 409, and must be deleted and created again. SSO, operator and monitor users have no invite (400).  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of DeleteUser200Response</returns>
        ApiResponse<DeleteUser200Response> ResendUserInviteWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);
        /// <summary>
        /// Search the users of your organization
        /// </summary>
        /// <remarks>
        /// Returns your organization&#39;s active users, ordered by username, with their type, organization admin status and teams. With no filters it returns every user.  User types are &#x60;default&#x60; (a person who signs in to Oden), and &#x60;operator&#x60; and &#x60;monitor&#x60; (a login shared by a factory&#39;s shop floor screens).  &#x60;username&#x60; matches the whole username, ignoring case. An unknown &#x60;id&#x60; is a 404; any other search with no match returns an empty list. The factory of an operator or monitor user is not returned.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUsersRequest"></param>
        /// <returns>List&lt;User&gt;</returns>
        List<User> SearchUsers(SearchUsersRequest searchUsersRequest);

        /// <summary>
        /// Search the users of your organization
        /// </summary>
        /// <remarks>
        /// Returns your organization&#39;s active users, ordered by username, with their type, organization admin status and teams. With no filters it returns every user.  User types are &#x60;default&#x60; (a person who signs in to Oden), and &#x60;operator&#x60; and &#x60;monitor&#x60; (a login shared by a factory&#39;s shop floor screens).  &#x60;username&#x60; matches the whole username, ignoring case. An unknown &#x60;id&#x60; is a 404; any other search with no match returns an empty list. The factory of an operator or monitor user is not returned.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUsersRequest"></param>
        /// <returns>ApiResponse of List&lt;User&gt;</returns>
        ApiResponse<List<User>> SearchUsersWithHttpInfo(SearchUsersRequest searchUsersRequest);
        /// <summary>
        /// Change the username, password or factory of an operator or monitor login
        /// </summary>
        /// <remarks>
        /// Updates the operator or monitor user with &#x60;id&#x60;. Fields you omit keep their current value, and at least one is required. Changing the password affects every screen that uses this login. The password is never returned.  &#x60;factory&#x60; is a factory of the user&#39;s organization, by &#x60;id&#x60; or &#x60;name&#x60;.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateFactoryUserRequest"></param>
        /// <returns>User</returns>
        User UpdateFactoryUser(UpdateFactoryUserRequest updateFactoryUserRequest);

        /// <summary>
        /// Change the username, password or factory of an operator or monitor login
        /// </summary>
        /// <remarks>
        /// Updates the operator or monitor user with &#x60;id&#x60;. Fields you omit keep their current value, and at least one is required. Changing the password affects every screen that uses this login. The password is never returned.  &#x60;factory&#x60; is a factory of the user&#39;s organization, by &#x60;id&#x60; or &#x60;name&#x60;.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateFactoryUserRequest"></param>
        /// <returns>ApiResponse of User</returns>
        ApiResponse<User> UpdateFactoryUserWithHttpInfo(UpdateFactoryUserRequest updateFactoryUserRequest);
        /// <summary>
        /// Grant or remove a user&#39;s organization admin status
        /// </summary>
        /// <remarks>
        /// Sets whether the user with &#x60;id&#x60; is an organization admin. Organization admins can manage users and change configuration for the whole organization. Only &#x60;default&#x60; users can be admins.  You cannot remove your own admin status (403).  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateUserRequest"></param>
        /// <returns>User</returns>
        User UpdateUser(UpdateUserRequest updateUserRequest);

        /// <summary>
        /// Grant or remove a user&#39;s organization admin status
        /// </summary>
        /// <remarks>
        /// Sets whether the user with &#x60;id&#x60; is an organization admin. Organization admins can manage users and change configuration for the whole organization. Only &#x60;default&#x60; users can be admins.  You cannot remove your own admin status (403).  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateUserRequest"></param>
        /// <returns>ApiResponse of User</returns>
        ApiResponse<User> UpdateUserWithHttpInfo(UpdateUserRequest updateUserRequest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IUsersApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Create an operator or monitor login for a factory
        /// </summary>
        /// <remarks>
        /// Creates an operator or monitor user: a login shared by a factory&#39;s shop floor screens rather than one person&#39;s account. You choose the password; no email is sent, and the password is never returned.  &#x60;username&#x60; must have the form of an email address. &#x60;factory&#x60; is a factory of your organization, by &#x60;id&#x60; or &#x60;name&#x60;. A username already used in that factory is a 400.  After a 500, check &#x60;search_users&#x60; before trying again: the user can exist without a working login, in which case delete it and create it again.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createFactoryUserRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of User</returns>
        System.Threading.Tasks.Task<User> CreateFactoryUserAsync(CreateFactoryUserRequest createFactoryUserRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create an operator or monitor login for a factory
        /// </summary>
        /// <remarks>
        /// Creates an operator or monitor user: a login shared by a factory&#39;s shop floor screens rather than one person&#39;s account. You choose the password; no email is sent, and the password is never returned.  &#x60;username&#x60; must have the form of an email address. &#x60;factory&#x60; is a factory of your organization, by &#x60;id&#x60; or &#x60;name&#x60;. A username already used in that factory is a 400.  After a 500, check &#x60;search_users&#x60; before trying again: the user can exist without a working login, in which case delete it and create it again.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createFactoryUserRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (User)</returns>
        System.Threading.Tasks.Task<ApiResponse<User>> CreateFactoryUserWithHttpInfoAsync(CreateFactoryUserRequest createFactoryUserRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a user and email them an invite
        /// </summary>
        /// <remarks>
        /// Creates a user in your organization who signs in to Oden with their own email address, and emails them an invite to activate their account. No email is sent when their email domain signs in through your organization&#39;s SSO.  &#x60;username&#x60; must be an email address, and one already in use is a 409. Set &#x60;org_admin&#x60; to make the user an organization admin, who can manage users and change configuration for the whole organization. It defaults to false.  Creating a user who was deleted earlier restores them with their previous id and teams. Their organization admin status is set by this request.  For a shared operator or monitor login, use &#x60;create_factory_user&#x60;.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createUserRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of User</returns>
        System.Threading.Tasks.Task<User> CreateUserAsync(CreateUserRequest createUserRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a user and email them an invite
        /// </summary>
        /// <remarks>
        /// Creates a user in your organization who signs in to Oden with their own email address, and emails them an invite to activate their account. No email is sent when their email domain signs in through your organization&#39;s SSO.  &#x60;username&#x60; must be an email address, and one already in use is a 409. Set &#x60;org_admin&#x60; to make the user an organization admin, who can manage users and change configuration for the whole organization. It defaults to false.  Creating a user who was deleted earlier restores them with their previous id and teams. Their organization admin status is set by this request.  For a shared operator or monitor login, use &#x60;create_factory_user&#x60;.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createUserRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (User)</returns>
        System.Threading.Tasks.Task<ApiResponse<User>> CreateUserWithHttpInfoAsync(CreateUserRequest createUserRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a user
        /// </summary>
        /// <remarks>
        /// Deletes the user with &#x60;id&#x60;, of any type, and their login, so they can no longer sign in. The login of a user who signs in through SSO belongs to your identity provider and is not deleted, but it no longer gives access to Oden.  A 503 means the delete did not finish; send the same request again. You cannot delete your own user (403).  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DeleteUser200Response</returns>
        System.Threading.Tasks.Task<DeleteUser200Response> DeleteUserAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a user
        /// </summary>
        /// <remarks>
        /// Deletes the user with &#x60;id&#x60;, of any type, and their login, so they can no longer sign in. The login of a user who signs in through SSO belongs to your identity provider and is not deleted, but it no longer gives access to Oden.  A 503 means the delete did not finish; send the same request again. You cannot delete your own user (403).  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DeleteUser200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<DeleteUser200Response>> DeleteUserWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Email a user a new invite
        /// </summary>
        /// <remarks>
        /// Sends a new invite to a user who has not activated their account yet, for example because the first invite expired.  A user who has already activated is a 409, and should reset their password instead. A user with no login is also a 409, and must be deleted and created again. SSO, operator and monitor users have no invite (400).  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DeleteUser200Response</returns>
        System.Threading.Tasks.Task<DeleteUser200Response> ResendUserInviteAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Email a user a new invite
        /// </summary>
        /// <remarks>
        /// Sends a new invite to a user who has not activated their account yet, for example because the first invite expired.  A user who has already activated is a 409, and should reset their password instead. A user with no login is also a 409, and must be deleted and created again. SSO, operator and monitor users have no invite (400).  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DeleteUser200Response)</returns>
        System.Threading.Tasks.Task<ApiResponse<DeleteUser200Response>> ResendUserInviteWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search the users of your organization
        /// </summary>
        /// <remarks>
        /// Returns your organization&#39;s active users, ordered by username, with their type, organization admin status and teams. With no filters it returns every user.  User types are &#x60;default&#x60; (a person who signs in to Oden), and &#x60;operator&#x60; and &#x60;monitor&#x60; (a login shared by a factory&#39;s shop floor screens).  &#x60;username&#x60; matches the whole username, ignoring case. An unknown &#x60;id&#x60; is a 404; any other search with no match returns an empty list. The factory of an operator or monitor user is not returned.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUsersRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;User&gt;</returns>
        System.Threading.Tasks.Task<List<User>> SearchUsersAsync(SearchUsersRequest searchUsersRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search the users of your organization
        /// </summary>
        /// <remarks>
        /// Returns your organization&#39;s active users, ordered by username, with their type, organization admin status and teams. With no filters it returns every user.  User types are &#x60;default&#x60; (a person who signs in to Oden), and &#x60;operator&#x60; and &#x60;monitor&#x60; (a login shared by a factory&#39;s shop floor screens).  &#x60;username&#x60; matches the whole username, ignoring case. An unknown &#x60;id&#x60; is a 404; any other search with no match returns an empty list. The factory of an operator or monitor user is not returned.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUsersRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;User&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<User>>> SearchUsersWithHttpInfoAsync(SearchUsersRequest searchUsersRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Change the username, password or factory of an operator or monitor login
        /// </summary>
        /// <remarks>
        /// Updates the operator or monitor user with &#x60;id&#x60;. Fields you omit keep their current value, and at least one is required. Changing the password affects every screen that uses this login. The password is never returned.  &#x60;factory&#x60; is a factory of the user&#39;s organization, by &#x60;id&#x60; or &#x60;name&#x60;.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateFactoryUserRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of User</returns>
        System.Threading.Tasks.Task<User> UpdateFactoryUserAsync(UpdateFactoryUserRequest updateFactoryUserRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Change the username, password or factory of an operator or monitor login
        /// </summary>
        /// <remarks>
        /// Updates the operator or monitor user with &#x60;id&#x60;. Fields you omit keep their current value, and at least one is required. Changing the password affects every screen that uses this login. The password is never returned.  &#x60;factory&#x60; is a factory of the user&#39;s organization, by &#x60;id&#x60; or &#x60;name&#x60;.  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateFactoryUserRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (User)</returns>
        System.Threading.Tasks.Task<ApiResponse<User>> UpdateFactoryUserWithHttpInfoAsync(UpdateFactoryUserRequest updateFactoryUserRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Grant or remove a user&#39;s organization admin status
        /// </summary>
        /// <remarks>
        /// Sets whether the user with &#x60;id&#x60; is an organization admin. Organization admins can manage users and change configuration for the whole organization. Only &#x60;default&#x60; users can be admins.  You cannot remove your own admin status (403).  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateUserRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of User</returns>
        System.Threading.Tasks.Task<User> UpdateUserAsync(UpdateUserRequest updateUserRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Grant or remove a user&#39;s organization admin status
        /// </summary>
        /// <remarks>
        /// Sets whether the user with &#x60;id&#x60; is an organization admin. Organization admins can manage users and change configuration for the whole organization. Only &#x60;default&#x60; users can be admins.  You cannot remove your own admin status (403).  Requires an organization admin token. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateUserRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (User)</returns>
        System.Threading.Tasks.Task<ApiResponse<User>> UpdateUserWithHttpInfoAsync(UpdateUserRequest updateUserRequest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IUsersApi : IUsersApiSync, IUsersApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class UsersApi : IDisposable, IUsersApi
    {
        private Oden.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public UsersApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public UsersApi(string basePath)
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
        /// Initializes a new instance of the <see cref="UsersApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public UsersApi(Oden.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="UsersApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public UsersApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersApi"/> class.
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
        public UsersApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="UsersApi"/> class using Configuration object.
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
        public UsersApi(HttpClient client, Oden.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="UsersApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public UsersApi(Oden.Client.ISynchronousClient client, Oden.Client.IAsynchronousClient asyncClient, Oden.Client.IReadableConfiguration configuration)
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
        /// Create an operator or monitor login for a factory Creates an operator or monitor user: a login shared by a factory&#39;s shop floor screens rather than one person&#39;s account. You choose the password; no email is sent, and the password is never returned.  &#x60;username&#x60; must have the form of an email address. &#x60;factory&#x60; is a factory of your organization, by &#x60;id&#x60; or &#x60;name&#x60;. A username already used in that factory is a 400.  After a 500, check &#x60;search_users&#x60; before trying again: the user can exist without a working login, in which case delete it and create it again.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createFactoryUserRequest"></param>
        /// <returns>User</returns>
        public User CreateFactoryUser(CreateFactoryUserRequest createFactoryUserRequest)
        {
            Oden.Client.ApiResponse<User> localVarResponse = CreateFactoryUserWithHttpInfo(createFactoryUserRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create an operator or monitor login for a factory Creates an operator or monitor user: a login shared by a factory&#39;s shop floor screens rather than one person&#39;s account. You choose the password; no email is sent, and the password is never returned.  &#x60;username&#x60; must have the form of an email address. &#x60;factory&#x60; is a factory of your organization, by &#x60;id&#x60; or &#x60;name&#x60;. A username already used in that factory is a 400.  After a 500, check &#x60;search_users&#x60; before trying again: the user can exist without a working login, in which case delete it and create it again.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createFactoryUserRequest"></param>
        /// <returns>ApiResponse of User</returns>
        public Oden.Client.ApiResponse<User> CreateFactoryUserWithHttpInfo(CreateFactoryUserRequest createFactoryUserRequest)
        {
            // verify the required parameter 'createFactoryUserRequest' is set
            if (createFactoryUserRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'createFactoryUserRequest' when calling UsersApi->CreateFactoryUser");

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

            localVarRequestOptions.Data = createFactoryUserRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<User>("/v2/factory_user/create", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateFactoryUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create an operator or monitor login for a factory Creates an operator or monitor user: a login shared by a factory&#39;s shop floor screens rather than one person&#39;s account. You choose the password; no email is sent, and the password is never returned.  &#x60;username&#x60; must have the form of an email address. &#x60;factory&#x60; is a factory of your organization, by &#x60;id&#x60; or &#x60;name&#x60;. A username already used in that factory is a 400.  After a 500, check &#x60;search_users&#x60; before trying again: the user can exist without a working login, in which case delete it and create it again.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createFactoryUserRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of User</returns>
        public async System.Threading.Tasks.Task<User> CreateFactoryUserAsync(CreateFactoryUserRequest createFactoryUserRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<User> localVarResponse = await CreateFactoryUserWithHttpInfoAsync(createFactoryUserRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create an operator or monitor login for a factory Creates an operator or monitor user: a login shared by a factory&#39;s shop floor screens rather than one person&#39;s account. You choose the password; no email is sent, and the password is never returned.  &#x60;username&#x60; must have the form of an email address. &#x60;factory&#x60; is a factory of your organization, by &#x60;id&#x60; or &#x60;name&#x60;. A username already used in that factory is a 400.  After a 500, check &#x60;search_users&#x60; before trying again: the user can exist without a working login, in which case delete it and create it again.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createFactoryUserRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (User)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<User>> CreateFactoryUserWithHttpInfoAsync(CreateFactoryUserRequest createFactoryUserRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'createFactoryUserRequest' is set
            if (createFactoryUserRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'createFactoryUserRequest' when calling UsersApi->CreateFactoryUser");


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

            localVarRequestOptions.Data = createFactoryUserRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<User>("/v2/factory_user/create", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateFactoryUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a user and email them an invite Creates a user in your organization who signs in to Oden with their own email address, and emails them an invite to activate their account. No email is sent when their email domain signs in through your organization&#39;s SSO.  &#x60;username&#x60; must be an email address, and one already in use is a 409. Set &#x60;org_admin&#x60; to make the user an organization admin, who can manage users and change configuration for the whole organization. It defaults to false.  Creating a user who was deleted earlier restores them with their previous id and teams. Their organization admin status is set by this request.  For a shared operator or monitor login, use &#x60;create_factory_user&#x60;.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createUserRequest"></param>
        /// <returns>User</returns>
        public User CreateUser(CreateUserRequest createUserRequest)
        {
            Oden.Client.ApiResponse<User> localVarResponse = CreateUserWithHttpInfo(createUserRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a user and email them an invite Creates a user in your organization who signs in to Oden with their own email address, and emails them an invite to activate their account. No email is sent when their email domain signs in through your organization&#39;s SSO.  &#x60;username&#x60; must be an email address, and one already in use is a 409. Set &#x60;org_admin&#x60; to make the user an organization admin, who can manage users and change configuration for the whole organization. It defaults to false.  Creating a user who was deleted earlier restores them with their previous id and teams. Their organization admin status is set by this request.  For a shared operator or monitor login, use &#x60;create_factory_user&#x60;.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createUserRequest"></param>
        /// <returns>ApiResponse of User</returns>
        public Oden.Client.ApiResponse<User> CreateUserWithHttpInfo(CreateUserRequest createUserRequest)
        {
            // verify the required parameter 'createUserRequest' is set
            if (createUserRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'createUserRequest' when calling UsersApi->CreateUser");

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

            localVarRequestOptions.Data = createUserRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<User>("/v2/user/create", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a user and email them an invite Creates a user in your organization who signs in to Oden with their own email address, and emails them an invite to activate their account. No email is sent when their email domain signs in through your organization&#39;s SSO.  &#x60;username&#x60; must be an email address, and one already in use is a 409. Set &#x60;org_admin&#x60; to make the user an organization admin, who can manage users and change configuration for the whole organization. It defaults to false.  Creating a user who was deleted earlier restores them with their previous id and teams. Their organization admin status is set by this request.  For a shared operator or monitor login, use &#x60;create_factory_user&#x60;.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createUserRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of User</returns>
        public async System.Threading.Tasks.Task<User> CreateUserAsync(CreateUserRequest createUserRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<User> localVarResponse = await CreateUserWithHttpInfoAsync(createUserRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a user and email them an invite Creates a user in your organization who signs in to Oden with their own email address, and emails them an invite to activate their account. No email is sent when their email domain signs in through your organization&#39;s SSO.  &#x60;username&#x60; must be an email address, and one already in use is a 409. Set &#x60;org_admin&#x60; to make the user an organization admin, who can manage users and change configuration for the whole organization. It defaults to false.  Creating a user who was deleted earlier restores them with their previous id and teams. Their organization admin status is set by this request.  For a shared operator or monitor login, use &#x60;create_factory_user&#x60;.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="createUserRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (User)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<User>> CreateUserWithHttpInfoAsync(CreateUserRequest createUserRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'createUserRequest' is set
            if (createUserRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'createUserRequest' when calling UsersApi->CreateUser");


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

            localVarRequestOptions.Data = createUserRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<User>("/v2/user/create", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a user Deletes the user with &#x60;id&#x60;, of any type, and their login, so they can no longer sign in. The login of a user who signs in through SSO belongs to your identity provider and is not deleted, but it no longer gives access to Oden.  A 503 means the delete did not finish; send the same request again. You cannot delete your own user (403).  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>DeleteUser200Response</returns>
        public DeleteUser200Response DeleteUser(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            Oden.Client.ApiResponse<DeleteUser200Response> localVarResponse = DeleteUserWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a user Deletes the user with &#x60;id&#x60;, of any type, and their login, so they can no longer sign in. The login of a user who signs in through SSO belongs to your identity provider and is not deleted, but it no longer gives access to Oden.  A 503 means the delete did not finish; send the same request again. You cannot delete your own user (403).  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of DeleteUser200Response</returns>
        public Oden.Client.ApiResponse<DeleteUser200Response> DeleteUserWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling UsersApi->DeleteUser");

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
            var localVarResponse = this.Client.Post<DeleteUser200Response>("/v2/user/delete", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Delete a user Deletes the user with &#x60;id&#x60;, of any type, and their login, so they can no longer sign in. The login of a user who signs in through SSO belongs to your identity provider and is not deleted, but it no longer gives access to Oden.  A 503 means the delete did not finish; send the same request again. You cannot delete your own user (403).  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DeleteUser200Response</returns>
        public async System.Threading.Tasks.Task<DeleteUser200Response> DeleteUserAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<DeleteUser200Response> localVarResponse = await DeleteUserWithHttpInfoAsync(searchUnmappedTagsRequestDevicesInner, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a user Deletes the user with &#x60;id&#x60;, of any type, and their login, so they can no longer sign in. The login of a user who signs in through SSO belongs to your identity provider and is not deleted, but it no longer gives access to Oden.  A 503 means the delete did not finish; send the same request again. You cannot delete your own user (403).  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DeleteUser200Response)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<DeleteUser200Response>> DeleteUserWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling UsersApi->DeleteUser");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<DeleteUser200Response>("/v2/user/delete", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Email a user a new invite Sends a new invite to a user who has not activated their account yet, for example because the first invite expired.  A user who has already activated is a 409, and should reset their password instead. A user with no login is also a 409, and must be deleted and created again. SSO, operator and monitor users have no invite (400).  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>DeleteUser200Response</returns>
        public DeleteUser200Response ResendUserInvite(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            Oden.Client.ApiResponse<DeleteUser200Response> localVarResponse = ResendUserInviteWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Email a user a new invite Sends a new invite to a user who has not activated their account yet, for example because the first invite expired.  A user who has already activated is a 409, and should reset their password instead. A user with no login is also a 409, and must be deleted and created again. SSO, operator and monitor users have no invite (400).  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of DeleteUser200Response</returns>
        public Oden.Client.ApiResponse<DeleteUser200Response> ResendUserInviteWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling UsersApi->ResendUserInvite");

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
            var localVarResponse = this.Client.Post<DeleteUser200Response>("/v2/user_invite/resend", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ResendUserInvite", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Email a user a new invite Sends a new invite to a user who has not activated their account yet, for example because the first invite expired.  A user who has already activated is a 409, and should reset their password instead. A user with no login is also a 409, and must be deleted and created again. SSO, operator and monitor users have no invite (400).  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DeleteUser200Response</returns>
        public async System.Threading.Tasks.Task<DeleteUser200Response> ResendUserInviteAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<DeleteUser200Response> localVarResponse = await ResendUserInviteWithHttpInfoAsync(searchUnmappedTagsRequestDevicesInner, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Email a user a new invite Sends a new invite to a user who has not activated their account yet, for example because the first invite expired.  A user who has already activated is a 409, and should reset their password instead. A user with no login is also a 409, and must be deleted and created again. SSO, operator and monitor users have no invite (400).  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DeleteUser200Response)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<DeleteUser200Response>> ResendUserInviteWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling UsersApi->ResendUserInvite");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<DeleteUser200Response>("/v2/user_invite/resend", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ResendUserInvite", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search the users of your organization Returns your organization&#39;s active users, ordered by username, with their type, organization admin status and teams. With no filters it returns every user.  User types are &#x60;default&#x60; (a person who signs in to Oden), and &#x60;operator&#x60; and &#x60;monitor&#x60; (a login shared by a factory&#39;s shop floor screens).  &#x60;username&#x60; matches the whole username, ignoring case. An unknown &#x60;id&#x60; is a 404; any other search with no match returns an empty list. The factory of an operator or monitor user is not returned.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUsersRequest"></param>
        /// <returns>List&lt;User&gt;</returns>
        public List<User> SearchUsers(SearchUsersRequest searchUsersRequest)
        {
            Oden.Client.ApiResponse<List<User>> localVarResponse = SearchUsersWithHttpInfo(searchUsersRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search the users of your organization Returns your organization&#39;s active users, ordered by username, with their type, organization admin status and teams. With no filters it returns every user.  User types are &#x60;default&#x60; (a person who signs in to Oden), and &#x60;operator&#x60; and &#x60;monitor&#x60; (a login shared by a factory&#39;s shop floor screens).  &#x60;username&#x60; matches the whole username, ignoring case. An unknown &#x60;id&#x60; is a 404; any other search with no match returns an empty list. The factory of an operator or monitor user is not returned.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUsersRequest"></param>
        /// <returns>ApiResponse of List&lt;User&gt;</returns>
        public Oden.Client.ApiResponse<List<User>> SearchUsersWithHttpInfo(SearchUsersRequest searchUsersRequest)
        {
            // verify the required parameter 'searchUsersRequest' is set
            if (searchUsersRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUsersRequest' when calling UsersApi->SearchUsers");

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

            localVarRequestOptions.Data = searchUsersRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<User>>("/v2/user/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchUsers", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search the users of your organization Returns your organization&#39;s active users, ordered by username, with their type, organization admin status and teams. With no filters it returns every user.  User types are &#x60;default&#x60; (a person who signs in to Oden), and &#x60;operator&#x60; and &#x60;monitor&#x60; (a login shared by a factory&#39;s shop floor screens).  &#x60;username&#x60; matches the whole username, ignoring case. An unknown &#x60;id&#x60; is a 404; any other search with no match returns an empty list. The factory of an operator or monitor user is not returned.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUsersRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;User&gt;</returns>
        public async System.Threading.Tasks.Task<List<User>> SearchUsersAsync(SearchUsersRequest searchUsersRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<User>> localVarResponse = await SearchUsersWithHttpInfoAsync(searchUsersRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search the users of your organization Returns your organization&#39;s active users, ordered by username, with their type, organization admin status and teams. With no filters it returns every user.  User types are &#x60;default&#x60; (a person who signs in to Oden), and &#x60;operator&#x60; and &#x60;monitor&#x60; (a login shared by a factory&#39;s shop floor screens).  &#x60;username&#x60; matches the whole username, ignoring case. An unknown &#x60;id&#x60; is a 404; any other search with no match returns an empty list. The factory of an operator or monitor user is not returned.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUsersRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;User&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<User>>> SearchUsersWithHttpInfoAsync(SearchUsersRequest searchUsersRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchUsersRequest' is set
            if (searchUsersRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUsersRequest' when calling UsersApi->SearchUsers");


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

            localVarRequestOptions.Data = searchUsersRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<User>>("/v2/user/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchUsers", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Change the username, password or factory of an operator or monitor login Updates the operator or monitor user with &#x60;id&#x60;. Fields you omit keep their current value, and at least one is required. Changing the password affects every screen that uses this login. The password is never returned.  &#x60;factory&#x60; is a factory of the user&#39;s organization, by &#x60;id&#x60; or &#x60;name&#x60;.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateFactoryUserRequest"></param>
        /// <returns>User</returns>
        public User UpdateFactoryUser(UpdateFactoryUserRequest updateFactoryUserRequest)
        {
            Oden.Client.ApiResponse<User> localVarResponse = UpdateFactoryUserWithHttpInfo(updateFactoryUserRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Change the username, password or factory of an operator or monitor login Updates the operator or monitor user with &#x60;id&#x60;. Fields you omit keep their current value, and at least one is required. Changing the password affects every screen that uses this login. The password is never returned.  &#x60;factory&#x60; is a factory of the user&#39;s organization, by &#x60;id&#x60; or &#x60;name&#x60;.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateFactoryUserRequest"></param>
        /// <returns>ApiResponse of User</returns>
        public Oden.Client.ApiResponse<User> UpdateFactoryUserWithHttpInfo(UpdateFactoryUserRequest updateFactoryUserRequest)
        {
            // verify the required parameter 'updateFactoryUserRequest' is set
            if (updateFactoryUserRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'updateFactoryUserRequest' when calling UsersApi->UpdateFactoryUser");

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

            localVarRequestOptions.Data = updateFactoryUserRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<User>("/v2/factory_user/update", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateFactoryUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Change the username, password or factory of an operator or monitor login Updates the operator or monitor user with &#x60;id&#x60;. Fields you omit keep their current value, and at least one is required. Changing the password affects every screen that uses this login. The password is never returned.  &#x60;factory&#x60; is a factory of the user&#39;s organization, by &#x60;id&#x60; or &#x60;name&#x60;.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateFactoryUserRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of User</returns>
        public async System.Threading.Tasks.Task<User> UpdateFactoryUserAsync(UpdateFactoryUserRequest updateFactoryUserRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<User> localVarResponse = await UpdateFactoryUserWithHttpInfoAsync(updateFactoryUserRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Change the username, password or factory of an operator or monitor login Updates the operator or monitor user with &#x60;id&#x60;. Fields you omit keep their current value, and at least one is required. Changing the password affects every screen that uses this login. The password is never returned.  &#x60;factory&#x60; is a factory of the user&#39;s organization, by &#x60;id&#x60; or &#x60;name&#x60;.  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateFactoryUserRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (User)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<User>> UpdateFactoryUserWithHttpInfoAsync(UpdateFactoryUserRequest updateFactoryUserRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'updateFactoryUserRequest' is set
            if (updateFactoryUserRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'updateFactoryUserRequest' when calling UsersApi->UpdateFactoryUser");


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

            localVarRequestOptions.Data = updateFactoryUserRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<User>("/v2/factory_user/update", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateFactoryUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Grant or remove a user&#39;s organization admin status Sets whether the user with &#x60;id&#x60; is an organization admin. Organization admins can manage users and change configuration for the whole organization. Only &#x60;default&#x60; users can be admins.  You cannot remove your own admin status (403).  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateUserRequest"></param>
        /// <returns>User</returns>
        public User UpdateUser(UpdateUserRequest updateUserRequest)
        {
            Oden.Client.ApiResponse<User> localVarResponse = UpdateUserWithHttpInfo(updateUserRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Grant or remove a user&#39;s organization admin status Sets whether the user with &#x60;id&#x60; is an organization admin. Organization admins can manage users and change configuration for the whole organization. Only &#x60;default&#x60; users can be admins.  You cannot remove your own admin status (403).  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateUserRequest"></param>
        /// <returns>ApiResponse of User</returns>
        public Oden.Client.ApiResponse<User> UpdateUserWithHttpInfo(UpdateUserRequest updateUserRequest)
        {
            // verify the required parameter 'updateUserRequest' is set
            if (updateUserRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'updateUserRequest' when calling UsersApi->UpdateUser");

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

            localVarRequestOptions.Data = updateUserRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<User>("/v2/user/update", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Grant or remove a user&#39;s organization admin status Sets whether the user with &#x60;id&#x60; is an organization admin. Organization admins can manage users and change configuration for the whole organization. Only &#x60;default&#x60; users can be admins.  You cannot remove your own admin status (403).  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateUserRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of User</returns>
        public async System.Threading.Tasks.Task<User> UpdateUserAsync(UpdateUserRequest updateUserRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<User> localVarResponse = await UpdateUserWithHttpInfoAsync(updateUserRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Grant or remove a user&#39;s organization admin status Sets whether the user with &#x60;id&#x60; is an organization admin. Organization admins can manage users and change configuration for the whole organization. Only &#x60;default&#x60; users can be admins.  You cannot remove your own admin status (403).  Requires an organization admin token. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="updateUserRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (User)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<User>> UpdateUserWithHttpInfoAsync(UpdateUserRequest updateUserRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'updateUserRequest' is set
            if (updateUserRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'updateUserRequest' when calling UsersApi->UpdateUser");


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

            localVarRequestOptions.Data = updateUserRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<User>("/v2/user/update", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("UpdateUser", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
