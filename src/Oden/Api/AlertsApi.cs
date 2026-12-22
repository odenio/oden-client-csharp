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
    public interface IAlertsApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Disable a threshold alert
        /// </summary>
        /// <remarks>
        /// Stops an alert from firing by setting &#x60;active: false&#x60;. Alerts cannot be deleted: a disabled alert keeps its definition, lines and subscribers, still appears in &#x60;search_alerts&#x60;, and comes back with &#x60;set_alert&#x60; and &#x60;active: true&#x60;. Disabling an alert that is already disabled returns it unchanged.  Requires an organization admin token, plus write permission on a target alert&#39;s lines. A state-duration alert&#39;s lines cannot be read yet, so disabling one checks only the organization admin role. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>Alert</returns>
        Alert DisableAlert(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);

        /// <summary>
        /// Disable a threshold alert
        /// </summary>
        /// <remarks>
        /// Stops an alert from firing by setting &#x60;active: false&#x60;. Alerts cannot be deleted: a disabled alert keeps its definition, lines and subscribers, still appears in &#x60;search_alerts&#x60;, and comes back with &#x60;set_alert&#x60; and &#x60;active: true&#x60;. Disabling an alert that is already disabled returns it unchanged.  Requires an organization admin token, plus write permission on a target alert&#39;s lines. A state-duration alert&#39;s lines cannot be read yet, so disabling one checks only the organization admin role. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of Alert</returns>
        ApiResponse<Alert> DisableAlertWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner);
        /// <summary>
        /// Search threshold alerts
        /// </summary>
        /// <remarks>
        /// Returns your organization&#39;s threshold alerts (the platform&#39;s \&quot;Manage Organization - Alerts\&quot;), optionally filtered by &#x60;id&#x60;, exact &#x60;name&#x60;, &#x60;kind&#x60;, or &#x60;active&#x60;. Omit every filter to list all alerts, enabled and disabled.  There are two kinds: - &#x60;target&#x60;: fires when a metric group&#39;s value on a line stays past a   limit derived from the running product&#39;s target for at least   &#x60;duration_seconds&#x60;, while the line is in &#x60;category&#x60;. The limit is   &#x60;usl * scale + offset&#x60; for &#x60;bound: upper&#x60; and &#x60;lsl * scale + offset&#x60;   for &#x60;bound: lower&#x60;. - &#x60;state_duration&#x60;: fires when a line stays in &#x60;category&#x60; (and, if set,   the state reason &#x60;reason_name&#x60;) for at least &#x60;duration_seconds&#x60;.  Each alert lists its email &#x60;subscriptions&#x60;. &#x60;lines&#x60; is listed for target alerts. It is omitted for state-duration alerts because the platform cannot list their lines yet.  Any user in the organization may search. Target alerts on lines you cannot read are left out. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchAlertsRequest"></param>
        /// <returns>List&lt;Alert&gt;</returns>
        List<Alert> SearchAlerts(SearchAlertsRequest searchAlertsRequest);

        /// <summary>
        /// Search threshold alerts
        /// </summary>
        /// <remarks>
        /// Returns your organization&#39;s threshold alerts (the platform&#39;s \&quot;Manage Organization - Alerts\&quot;), optionally filtered by &#x60;id&#x60;, exact &#x60;name&#x60;, &#x60;kind&#x60;, or &#x60;active&#x60;. Omit every filter to list all alerts, enabled and disabled.  There are two kinds: - &#x60;target&#x60;: fires when a metric group&#39;s value on a line stays past a   limit derived from the running product&#39;s target for at least   &#x60;duration_seconds&#x60;, while the line is in &#x60;category&#x60;. The limit is   &#x60;usl * scale + offset&#x60; for &#x60;bound: upper&#x60; and &#x60;lsl * scale + offset&#x60;   for &#x60;bound: lower&#x60;. - &#x60;state_duration&#x60;: fires when a line stays in &#x60;category&#x60; (and, if set,   the state reason &#x60;reason_name&#x60;) for at least &#x60;duration_seconds&#x60;.  Each alert lists its email &#x60;subscriptions&#x60;. &#x60;lines&#x60; is listed for target alerts. It is omitted for state-duration alerts because the platform cannot list their lines yet.  Any user in the organization may search. Target alerts on lines you cannot read are left out. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchAlertsRequest"></param>
        /// <returns>ApiResponse of List&lt;Alert&gt;</returns>
        ApiResponse<List<Alert>> SearchAlertsWithHttpInfo(SearchAlertsRequest searchAlertsRequest);
        /// <summary>
        /// Create or update a threshold alert
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;kind&#x60;, &#x60;name&#x60;, &#x60;category&#x60;, &#x60;duration_seconds&#x60; and at least one entry in &#x60;lines&#x60; are required. Target alerts also need &#x60;metric_group&#x60; and &#x60;bound&#x60;. &#x60;scale&#x60; defaults to 1, &#x60;offset&#x60; to 0, and &#x60;active&#x60; to true. A name that another alert of your organization already uses is a 409, so a retried create does not make a duplicate.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. &#x60;kind&#x60; cannot change. Send &#x60;reason_name: \&quot;\&quot;&#x60; to clear a state-duration alert&#39;s reason.  &#x60;lines&#x60; and &#x60;subscriptions.emails&#x60; **add to** what the alert already has. Lines and subscribers cannot be removed through this API. To stop an alert, call &#x60;disable_alert&#x60; (or send &#x60;active: false&#x60;). Re-sending a line or email that is already attached is a no-op. &#x60;auto_snooze_seconds&#x60; and &#x60;once_per_violation&#x60; apply to every email in this request&#39;s &#x60;subscriptions.emails&#x60;. A new subscriber without them gets 1800 seconds and true.  References: - &#x60;lines&#x60;: each by &#x60;id&#x60;, by &#x60;name&#x60; plus &#x60;factory&#x60;, or by &#x60;secondary_name&#x60;. - &#x60;metric_group&#x60;: by &#x60;id&#x60; or &#x60;name&#x60;. - &#x60;category&#x60;: by &#x60;id&#x60; or &#x60;name&#x60;. It can be one of your organization&#39;s   categories or a built-in one. - &#x60;reason_name&#x60; (state-duration only): must be a state reason under   &#x60;category&#x60; on at least one line in this request&#39;s &#x60;lines&#x60;. It is   checked whenever &#x60;reason_name&#x60; or &#x60;category&#x60; is sent, so include a   line that defines the reason in those updates.  Everything referenced must belong to your organization. You also need write permission on every line in &#x60;lines&#x60; and, for a target alert being updated, on the lines it already has. A state-duration alert&#39;s existing lines cannot be read yet, so an update to one checks only the lines in the request.  Requires an organization admin token. A token not associated with an organization gets a 403. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setAlertRequest"></param>
        /// <returns>Alert</returns>
        Alert SetAlert(SetAlertRequest setAlertRequest);

        /// <summary>
        /// Create or update a threshold alert
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;kind&#x60;, &#x60;name&#x60;, &#x60;category&#x60;, &#x60;duration_seconds&#x60; and at least one entry in &#x60;lines&#x60; are required. Target alerts also need &#x60;metric_group&#x60; and &#x60;bound&#x60;. &#x60;scale&#x60; defaults to 1, &#x60;offset&#x60; to 0, and &#x60;active&#x60; to true. A name that another alert of your organization already uses is a 409, so a retried create does not make a duplicate.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. &#x60;kind&#x60; cannot change. Send &#x60;reason_name: \&quot;\&quot;&#x60; to clear a state-duration alert&#39;s reason.  &#x60;lines&#x60; and &#x60;subscriptions.emails&#x60; **add to** what the alert already has. Lines and subscribers cannot be removed through this API. To stop an alert, call &#x60;disable_alert&#x60; (or send &#x60;active: false&#x60;). Re-sending a line or email that is already attached is a no-op. &#x60;auto_snooze_seconds&#x60; and &#x60;once_per_violation&#x60; apply to every email in this request&#39;s &#x60;subscriptions.emails&#x60;. A new subscriber without them gets 1800 seconds and true.  References: - &#x60;lines&#x60;: each by &#x60;id&#x60;, by &#x60;name&#x60; plus &#x60;factory&#x60;, or by &#x60;secondary_name&#x60;. - &#x60;metric_group&#x60;: by &#x60;id&#x60; or &#x60;name&#x60;. - &#x60;category&#x60;: by &#x60;id&#x60; or &#x60;name&#x60;. It can be one of your organization&#39;s   categories or a built-in one. - &#x60;reason_name&#x60; (state-duration only): must be a state reason under   &#x60;category&#x60; on at least one line in this request&#39;s &#x60;lines&#x60;. It is   checked whenever &#x60;reason_name&#x60; or &#x60;category&#x60; is sent, so include a   line that defines the reason in those updates.  Everything referenced must belong to your organization. You also need write permission on every line in &#x60;lines&#x60; and, for a target alert being updated, on the lines it already has. A state-duration alert&#39;s existing lines cannot be read yet, so an update to one checks only the lines in the request.  Requires an organization admin token. A token not associated with an organization gets a 403. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setAlertRequest"></param>
        /// <returns>ApiResponse of Alert</returns>
        ApiResponse<Alert> SetAlertWithHttpInfo(SetAlertRequest setAlertRequest);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IAlertsApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Disable a threshold alert
        /// </summary>
        /// <remarks>
        /// Stops an alert from firing by setting &#x60;active: false&#x60;. Alerts cannot be deleted: a disabled alert keeps its definition, lines and subscribers, still appears in &#x60;search_alerts&#x60;, and comes back with &#x60;set_alert&#x60; and &#x60;active: true&#x60;. Disabling an alert that is already disabled returns it unchanged.  Requires an organization admin token, plus write permission on a target alert&#39;s lines. A state-duration alert&#39;s lines cannot be read yet, so disabling one checks only the organization admin role. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Alert</returns>
        System.Threading.Tasks.Task<Alert> DisableAlertAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Disable a threshold alert
        /// </summary>
        /// <remarks>
        /// Stops an alert from firing by setting &#x60;active: false&#x60;. Alerts cannot be deleted: a disabled alert keeps its definition, lines and subscribers, still appears in &#x60;search_alerts&#x60;, and comes back with &#x60;set_alert&#x60; and &#x60;active: true&#x60;. Disabling an alert that is already disabled returns it unchanged.  Requires an organization admin token, plus write permission on a target alert&#39;s lines. A state-duration alert&#39;s lines cannot be read yet, so disabling one checks only the organization admin role. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Alert)</returns>
        System.Threading.Tasks.Task<ApiResponse<Alert>> DisableAlertWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search threshold alerts
        /// </summary>
        /// <remarks>
        /// Returns your organization&#39;s threshold alerts (the platform&#39;s \&quot;Manage Organization - Alerts\&quot;), optionally filtered by &#x60;id&#x60;, exact &#x60;name&#x60;, &#x60;kind&#x60;, or &#x60;active&#x60;. Omit every filter to list all alerts, enabled and disabled.  There are two kinds: - &#x60;target&#x60;: fires when a metric group&#39;s value on a line stays past a   limit derived from the running product&#39;s target for at least   &#x60;duration_seconds&#x60;, while the line is in &#x60;category&#x60;. The limit is   &#x60;usl * scale + offset&#x60; for &#x60;bound: upper&#x60; and &#x60;lsl * scale + offset&#x60;   for &#x60;bound: lower&#x60;. - &#x60;state_duration&#x60;: fires when a line stays in &#x60;category&#x60; (and, if set,   the state reason &#x60;reason_name&#x60;) for at least &#x60;duration_seconds&#x60;.  Each alert lists its email &#x60;subscriptions&#x60;. &#x60;lines&#x60; is listed for target alerts. It is omitted for state-duration alerts because the platform cannot list their lines yet.  Any user in the organization may search. Target alerts on lines you cannot read are left out. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchAlertsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Alert&gt;</returns>
        System.Threading.Tasks.Task<List<Alert>> SearchAlertsAsync(SearchAlertsRequest searchAlertsRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search threshold alerts
        /// </summary>
        /// <remarks>
        /// Returns your organization&#39;s threshold alerts (the platform&#39;s \&quot;Manage Organization - Alerts\&quot;), optionally filtered by &#x60;id&#x60;, exact &#x60;name&#x60;, &#x60;kind&#x60;, or &#x60;active&#x60;. Omit every filter to list all alerts, enabled and disabled.  There are two kinds: - &#x60;target&#x60;: fires when a metric group&#39;s value on a line stays past a   limit derived from the running product&#39;s target for at least   &#x60;duration_seconds&#x60;, while the line is in &#x60;category&#x60;. The limit is   &#x60;usl * scale + offset&#x60; for &#x60;bound: upper&#x60; and &#x60;lsl * scale + offset&#x60;   for &#x60;bound: lower&#x60;. - &#x60;state_duration&#x60;: fires when a line stays in &#x60;category&#x60; (and, if set,   the state reason &#x60;reason_name&#x60;) for at least &#x60;duration_seconds&#x60;.  Each alert lists its email &#x60;subscriptions&#x60;. &#x60;lines&#x60; is listed for target alerts. It is omitted for state-duration alerts because the platform cannot list their lines yet.  Any user in the organization may search. Target alerts on lines you cannot read are left out. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchAlertsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Alert&gt;)</returns>
        System.Threading.Tasks.Task<ApiResponse<List<Alert>>> SearchAlertsWithHttpInfoAsync(SearchAlertsRequest searchAlertsRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create or update a threshold alert
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;kind&#x60;, &#x60;name&#x60;, &#x60;category&#x60;, &#x60;duration_seconds&#x60; and at least one entry in &#x60;lines&#x60; are required. Target alerts also need &#x60;metric_group&#x60; and &#x60;bound&#x60;. &#x60;scale&#x60; defaults to 1, &#x60;offset&#x60; to 0, and &#x60;active&#x60; to true. A name that another alert of your organization already uses is a 409, so a retried create does not make a duplicate.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. &#x60;kind&#x60; cannot change. Send &#x60;reason_name: \&quot;\&quot;&#x60; to clear a state-duration alert&#39;s reason.  &#x60;lines&#x60; and &#x60;subscriptions.emails&#x60; **add to** what the alert already has. Lines and subscribers cannot be removed through this API. To stop an alert, call &#x60;disable_alert&#x60; (or send &#x60;active: false&#x60;). Re-sending a line or email that is already attached is a no-op. &#x60;auto_snooze_seconds&#x60; and &#x60;once_per_violation&#x60; apply to every email in this request&#39;s &#x60;subscriptions.emails&#x60;. A new subscriber without them gets 1800 seconds and true.  References: - &#x60;lines&#x60;: each by &#x60;id&#x60;, by &#x60;name&#x60; plus &#x60;factory&#x60;, or by &#x60;secondary_name&#x60;. - &#x60;metric_group&#x60;: by &#x60;id&#x60; or &#x60;name&#x60;. - &#x60;category&#x60;: by &#x60;id&#x60; or &#x60;name&#x60;. It can be one of your organization&#39;s   categories or a built-in one. - &#x60;reason_name&#x60; (state-duration only): must be a state reason under   &#x60;category&#x60; on at least one line in this request&#39;s &#x60;lines&#x60;. It is   checked whenever &#x60;reason_name&#x60; or &#x60;category&#x60; is sent, so include a   line that defines the reason in those updates.  Everything referenced must belong to your organization. You also need write permission on every line in &#x60;lines&#x60; and, for a target alert being updated, on the lines it already has. A state-duration alert&#39;s existing lines cannot be read yet, so an update to one checks only the lines in the request.  Requires an organization admin token. A token not associated with an organization gets a 403. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setAlertRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Alert</returns>
        System.Threading.Tasks.Task<Alert> SetAlertAsync(SetAlertRequest setAlertRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update a threshold alert
        /// </summary>
        /// <remarks>
        /// **Create** (no &#x60;id&#x60;): &#x60;kind&#x60;, &#x60;name&#x60;, &#x60;category&#x60;, &#x60;duration_seconds&#x60; and at least one entry in &#x60;lines&#x60; are required. Target alerts also need &#x60;metric_group&#x60; and &#x60;bound&#x60;. &#x60;scale&#x60; defaults to 1, &#x60;offset&#x60; to 0, and &#x60;active&#x60; to true. A name that another alert of your organization already uses is a 409, so a retried create does not make a duplicate.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. &#x60;kind&#x60; cannot change. Send &#x60;reason_name: \&quot;\&quot;&#x60; to clear a state-duration alert&#39;s reason.  &#x60;lines&#x60; and &#x60;subscriptions.emails&#x60; **add to** what the alert already has. Lines and subscribers cannot be removed through this API. To stop an alert, call &#x60;disable_alert&#x60; (or send &#x60;active: false&#x60;). Re-sending a line or email that is already attached is a no-op. &#x60;auto_snooze_seconds&#x60; and &#x60;once_per_violation&#x60; apply to every email in this request&#39;s &#x60;subscriptions.emails&#x60;. A new subscriber without them gets 1800 seconds and true.  References: - &#x60;lines&#x60;: each by &#x60;id&#x60;, by &#x60;name&#x60; plus &#x60;factory&#x60;, or by &#x60;secondary_name&#x60;. - &#x60;metric_group&#x60;: by &#x60;id&#x60; or &#x60;name&#x60;. - &#x60;category&#x60;: by &#x60;id&#x60; or &#x60;name&#x60;. It can be one of your organization&#39;s   categories or a built-in one. - &#x60;reason_name&#x60; (state-duration only): must be a state reason under   &#x60;category&#x60; on at least one line in this request&#39;s &#x60;lines&#x60;. It is   checked whenever &#x60;reason_name&#x60; or &#x60;category&#x60; is sent, so include a   line that defines the reason in those updates.  Everything referenced must belong to your organization. You also need write permission on every line in &#x60;lines&#x60; and, for a target alert being updated, on the lines it already has. A state-duration alert&#39;s existing lines cannot be read yet, so an update to one checks only the lines in the request.  Requires an organization admin token. A token not associated with an organization gets a 403. 
        /// </remarks>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setAlertRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Alert)</returns>
        System.Threading.Tasks.Task<ApiResponse<Alert>> SetAlertWithHttpInfoAsync(SetAlertRequest setAlertRequest, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IAlertsApi : IAlertsApiSync, IAlertsApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class AlertsApi : IDisposable, IAlertsApi
    {
        private Oden.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <returns></returns>
        public AlertsApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertsApi"/> class.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public AlertsApi(string basePath)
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
        /// Initializes a new instance of the <see cref="AlertsApi"/> class using Configuration object.
        /// **IMPORTANT** This will also create an instance of HttpClient, which is less than ideal.
        /// It's better to reuse the <see href="https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">HttpClient and HttpClientHandler</see>.
        /// </summary>
        /// <param name="configuration">An instance of Configuration.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        public AlertsApi(Oden.Client.Configuration configuration)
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
        /// Initializes a new instance of the <see cref="AlertsApi"/> class.
        /// </summary>
        /// <param name="client">An instance of HttpClient.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns></returns>
        /// <remarks>
        /// Some configuration settings will not be applied without passing an HttpClientHandler.
        /// The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings.
        /// </remarks>
        public AlertsApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertsApi"/> class.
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
        public AlertsApi(HttpClient client, string basePath, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="AlertsApi"/> class using Configuration object.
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
        public AlertsApi(HttpClient client, Oden.Client.Configuration configuration, HttpClientHandler handler = null)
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
        /// Initializes a new instance of the <see cref="AlertsApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public AlertsApi(Oden.Client.ISynchronousClient client, Oden.Client.IAsynchronousClient asyncClient, Oden.Client.IReadableConfiguration configuration)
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
        /// Disable a threshold alert Stops an alert from firing by setting &#x60;active: false&#x60;. Alerts cannot be deleted: a disabled alert keeps its definition, lines and subscribers, still appears in &#x60;search_alerts&#x60;, and comes back with &#x60;set_alert&#x60; and &#x60;active: true&#x60;. Disabling an alert that is already disabled returns it unchanged.  Requires an organization admin token, plus write permission on a target alert&#39;s lines. A state-duration alert&#39;s lines cannot be read yet, so disabling one checks only the organization admin role. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>Alert</returns>
        public Alert DisableAlert(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            Oden.Client.ApiResponse<Alert> localVarResponse = DisableAlertWithHttpInfo(searchUnmappedTagsRequestDevicesInner);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Disable a threshold alert Stops an alert from firing by setting &#x60;active: false&#x60;. Alerts cannot be deleted: a disabled alert keeps its definition, lines and subscribers, still appears in &#x60;search_alerts&#x60;, and comes back with &#x60;set_alert&#x60; and &#x60;active: true&#x60;. Disabling an alert that is already disabled returns it unchanged.  Requires an organization admin token, plus write permission on a target alert&#39;s lines. A state-duration alert&#39;s lines cannot be read yet, so disabling one checks only the organization admin role. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <returns>ApiResponse of Alert</returns>
        public Oden.Client.ApiResponse<Alert> DisableAlertWithHttpInfo(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling AlertsApi->DisableAlert");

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
            var localVarResponse = this.Client.Post<Alert>("/v2/alert/disable", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DisableAlert", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Disable a threshold alert Stops an alert from firing by setting &#x60;active: false&#x60;. Alerts cannot be deleted: a disabled alert keeps its definition, lines and subscribers, still appears in &#x60;search_alerts&#x60;, and comes back with &#x60;set_alert&#x60; and &#x60;active: true&#x60;. Disabling an alert that is already disabled returns it unchanged.  Requires an organization admin token, plus write permission on a target alert&#39;s lines. A state-duration alert&#39;s lines cannot be read yet, so disabling one checks only the organization admin role. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Alert</returns>
        public async System.Threading.Tasks.Task<Alert> DisableAlertAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<Alert> localVarResponse = await DisableAlertWithHttpInfoAsync(searchUnmappedTagsRequestDevicesInner, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Disable a threshold alert Stops an alert from firing by setting &#x60;active: false&#x60;. Alerts cannot be deleted: a disabled alert keeps its definition, lines and subscribers, still appears in &#x60;search_alerts&#x60;, and comes back with &#x60;set_alert&#x60; and &#x60;active: true&#x60;. Disabling an alert that is already disabled returns it unchanged.  Requires an organization admin token, plus write permission on a target alert&#39;s lines. A state-duration alert&#39;s lines cannot be read yet, so disabling one checks only the organization admin role. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchUnmappedTagsRequestDevicesInner"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Alert)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Alert>> DisableAlertWithHttpInfoAsync(SearchUnmappedTagsRequestDevicesInner searchUnmappedTagsRequestDevicesInner, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchUnmappedTagsRequestDevicesInner' is set
            if (searchUnmappedTagsRequestDevicesInner == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchUnmappedTagsRequestDevicesInner' when calling AlertsApi->DisableAlert");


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

            var localVarResponse = await this.AsynchronousClient.PostAsync<Alert>("/v2/alert/disable", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DisableAlert", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search threshold alerts Returns your organization&#39;s threshold alerts (the platform&#39;s \&quot;Manage Organization - Alerts\&quot;), optionally filtered by &#x60;id&#x60;, exact &#x60;name&#x60;, &#x60;kind&#x60;, or &#x60;active&#x60;. Omit every filter to list all alerts, enabled and disabled.  There are two kinds: - &#x60;target&#x60;: fires when a metric group&#39;s value on a line stays past a   limit derived from the running product&#39;s target for at least   &#x60;duration_seconds&#x60;, while the line is in &#x60;category&#x60;. The limit is   &#x60;usl * scale + offset&#x60; for &#x60;bound: upper&#x60; and &#x60;lsl * scale + offset&#x60;   for &#x60;bound: lower&#x60;. - &#x60;state_duration&#x60;: fires when a line stays in &#x60;category&#x60; (and, if set,   the state reason &#x60;reason_name&#x60;) for at least &#x60;duration_seconds&#x60;.  Each alert lists its email &#x60;subscriptions&#x60;. &#x60;lines&#x60; is listed for target alerts. It is omitted for state-duration alerts because the platform cannot list their lines yet.  Any user in the organization may search. Target alerts on lines you cannot read are left out. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchAlertsRequest"></param>
        /// <returns>List&lt;Alert&gt;</returns>
        public List<Alert> SearchAlerts(SearchAlertsRequest searchAlertsRequest)
        {
            Oden.Client.ApiResponse<List<Alert>> localVarResponse = SearchAlertsWithHttpInfo(searchAlertsRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search threshold alerts Returns your organization&#39;s threshold alerts (the platform&#39;s \&quot;Manage Organization - Alerts\&quot;), optionally filtered by &#x60;id&#x60;, exact &#x60;name&#x60;, &#x60;kind&#x60;, or &#x60;active&#x60;. Omit every filter to list all alerts, enabled and disabled.  There are two kinds: - &#x60;target&#x60;: fires when a metric group&#39;s value on a line stays past a   limit derived from the running product&#39;s target for at least   &#x60;duration_seconds&#x60;, while the line is in &#x60;category&#x60;. The limit is   &#x60;usl * scale + offset&#x60; for &#x60;bound: upper&#x60; and &#x60;lsl * scale + offset&#x60;   for &#x60;bound: lower&#x60;. - &#x60;state_duration&#x60;: fires when a line stays in &#x60;category&#x60; (and, if set,   the state reason &#x60;reason_name&#x60;) for at least &#x60;duration_seconds&#x60;.  Each alert lists its email &#x60;subscriptions&#x60;. &#x60;lines&#x60; is listed for target alerts. It is omitted for state-duration alerts because the platform cannot list their lines yet.  Any user in the organization may search. Target alerts on lines you cannot read are left out. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchAlertsRequest"></param>
        /// <returns>ApiResponse of List&lt;Alert&gt;</returns>
        public Oden.Client.ApiResponse<List<Alert>> SearchAlertsWithHttpInfo(SearchAlertsRequest searchAlertsRequest)
        {
            // verify the required parameter 'searchAlertsRequest' is set
            if (searchAlertsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchAlertsRequest' when calling AlertsApi->SearchAlerts");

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

            localVarRequestOptions.Data = searchAlertsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<Alert>>("/v2/alert/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchAlerts", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search threshold alerts Returns your organization&#39;s threshold alerts (the platform&#39;s \&quot;Manage Organization - Alerts\&quot;), optionally filtered by &#x60;id&#x60;, exact &#x60;name&#x60;, &#x60;kind&#x60;, or &#x60;active&#x60;. Omit every filter to list all alerts, enabled and disabled.  There are two kinds: - &#x60;target&#x60;: fires when a metric group&#39;s value on a line stays past a   limit derived from the running product&#39;s target for at least   &#x60;duration_seconds&#x60;, while the line is in &#x60;category&#x60;. The limit is   &#x60;usl * scale + offset&#x60; for &#x60;bound: upper&#x60; and &#x60;lsl * scale + offset&#x60;   for &#x60;bound: lower&#x60;. - &#x60;state_duration&#x60;: fires when a line stays in &#x60;category&#x60; (and, if set,   the state reason &#x60;reason_name&#x60;) for at least &#x60;duration_seconds&#x60;.  Each alert lists its email &#x60;subscriptions&#x60;. &#x60;lines&#x60; is listed for target alerts. It is omitted for state-duration alerts because the platform cannot list their lines yet.  Any user in the organization may search. Target alerts on lines you cannot read are left out. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchAlertsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;Alert&gt;</returns>
        public async System.Threading.Tasks.Task<List<Alert>> SearchAlertsAsync(SearchAlertsRequest searchAlertsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<List<Alert>> localVarResponse = await SearchAlertsWithHttpInfoAsync(searchAlertsRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search threshold alerts Returns your organization&#39;s threshold alerts (the platform&#39;s \&quot;Manage Organization - Alerts\&quot;), optionally filtered by &#x60;id&#x60;, exact &#x60;name&#x60;, &#x60;kind&#x60;, or &#x60;active&#x60;. Omit every filter to list all alerts, enabled and disabled.  There are two kinds: - &#x60;target&#x60;: fires when a metric group&#39;s value on a line stays past a   limit derived from the running product&#39;s target for at least   &#x60;duration_seconds&#x60;, while the line is in &#x60;category&#x60;. The limit is   &#x60;usl * scale + offset&#x60; for &#x60;bound: upper&#x60; and &#x60;lsl * scale + offset&#x60;   for &#x60;bound: lower&#x60;. - &#x60;state_duration&#x60;: fires when a line stays in &#x60;category&#x60; (and, if set,   the state reason &#x60;reason_name&#x60;) for at least &#x60;duration_seconds&#x60;.  Each alert lists its email &#x60;subscriptions&#x60;. &#x60;lines&#x60; is listed for target alerts. It is omitted for state-duration alerts because the platform cannot list their lines yet.  Any user in the organization may search. Target alerts on lines you cannot read are left out. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="searchAlertsRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;Alert&gt;)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<List<Alert>>> SearchAlertsWithHttpInfoAsync(SearchAlertsRequest searchAlertsRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'searchAlertsRequest' is set
            if (searchAlertsRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'searchAlertsRequest' when calling AlertsApi->SearchAlerts");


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

            localVarRequestOptions.Data = searchAlertsRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<List<Alert>>("/v2/alert/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchAlerts", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a threshold alert **Create** (no &#x60;id&#x60;): &#x60;kind&#x60;, &#x60;name&#x60;, &#x60;category&#x60;, &#x60;duration_seconds&#x60; and at least one entry in &#x60;lines&#x60; are required. Target alerts also need &#x60;metric_group&#x60; and &#x60;bound&#x60;. &#x60;scale&#x60; defaults to 1, &#x60;offset&#x60; to 0, and &#x60;active&#x60; to true. A name that another alert of your organization already uses is a 409, so a retried create does not make a duplicate.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. &#x60;kind&#x60; cannot change. Send &#x60;reason_name: \&quot;\&quot;&#x60; to clear a state-duration alert&#39;s reason.  &#x60;lines&#x60; and &#x60;subscriptions.emails&#x60; **add to** what the alert already has. Lines and subscribers cannot be removed through this API. To stop an alert, call &#x60;disable_alert&#x60; (or send &#x60;active: false&#x60;). Re-sending a line or email that is already attached is a no-op. &#x60;auto_snooze_seconds&#x60; and &#x60;once_per_violation&#x60; apply to every email in this request&#39;s &#x60;subscriptions.emails&#x60;. A new subscriber without them gets 1800 seconds and true.  References: - &#x60;lines&#x60;: each by &#x60;id&#x60;, by &#x60;name&#x60; plus &#x60;factory&#x60;, or by &#x60;secondary_name&#x60;. - &#x60;metric_group&#x60;: by &#x60;id&#x60; or &#x60;name&#x60;. - &#x60;category&#x60;: by &#x60;id&#x60; or &#x60;name&#x60;. It can be one of your organization&#39;s   categories or a built-in one. - &#x60;reason_name&#x60; (state-duration only): must be a state reason under   &#x60;category&#x60; on at least one line in this request&#39;s &#x60;lines&#x60;. It is   checked whenever &#x60;reason_name&#x60; or &#x60;category&#x60; is sent, so include a   line that defines the reason in those updates.  Everything referenced must belong to your organization. You also need write permission on every line in &#x60;lines&#x60; and, for a target alert being updated, on the lines it already has. A state-duration alert&#39;s existing lines cannot be read yet, so an update to one checks only the lines in the request.  Requires an organization admin token. A token not associated with an organization gets a 403. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setAlertRequest"></param>
        /// <returns>Alert</returns>
        public Alert SetAlert(SetAlertRequest setAlertRequest)
        {
            Oden.Client.ApiResponse<Alert> localVarResponse = SetAlertWithHttpInfo(setAlertRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a threshold alert **Create** (no &#x60;id&#x60;): &#x60;kind&#x60;, &#x60;name&#x60;, &#x60;category&#x60;, &#x60;duration_seconds&#x60; and at least one entry in &#x60;lines&#x60; are required. Target alerts also need &#x60;metric_group&#x60; and &#x60;bound&#x60;. &#x60;scale&#x60; defaults to 1, &#x60;offset&#x60; to 0, and &#x60;active&#x60; to true. A name that another alert of your organization already uses is a 409, so a retried create does not make a duplicate.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. &#x60;kind&#x60; cannot change. Send &#x60;reason_name: \&quot;\&quot;&#x60; to clear a state-duration alert&#39;s reason.  &#x60;lines&#x60; and &#x60;subscriptions.emails&#x60; **add to** what the alert already has. Lines and subscribers cannot be removed through this API. To stop an alert, call &#x60;disable_alert&#x60; (or send &#x60;active: false&#x60;). Re-sending a line or email that is already attached is a no-op. &#x60;auto_snooze_seconds&#x60; and &#x60;once_per_violation&#x60; apply to every email in this request&#39;s &#x60;subscriptions.emails&#x60;. A new subscriber without them gets 1800 seconds and true.  References: - &#x60;lines&#x60;: each by &#x60;id&#x60;, by &#x60;name&#x60; plus &#x60;factory&#x60;, or by &#x60;secondary_name&#x60;. - &#x60;metric_group&#x60;: by &#x60;id&#x60; or &#x60;name&#x60;. - &#x60;category&#x60;: by &#x60;id&#x60; or &#x60;name&#x60;. It can be one of your organization&#39;s   categories or a built-in one. - &#x60;reason_name&#x60; (state-duration only): must be a state reason under   &#x60;category&#x60; on at least one line in this request&#39;s &#x60;lines&#x60;. It is   checked whenever &#x60;reason_name&#x60; or &#x60;category&#x60; is sent, so include a   line that defines the reason in those updates.  Everything referenced must belong to your organization. You also need write permission on every line in &#x60;lines&#x60; and, for a target alert being updated, on the lines it already has. A state-duration alert&#39;s existing lines cannot be read yet, so an update to one checks only the lines in the request.  Requires an organization admin token. A token not associated with an organization gets a 403. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setAlertRequest"></param>
        /// <returns>ApiResponse of Alert</returns>
        public Oden.Client.ApiResponse<Alert> SetAlertWithHttpInfo(SetAlertRequest setAlertRequest)
        {
            // verify the required parameter 'setAlertRequest' is set
            if (setAlertRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setAlertRequest' when calling AlertsApi->SetAlert");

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

            localVarRequestOptions.Data = setAlertRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<Alert>("/v2/alert/set", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetAlert", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create or update a threshold alert **Create** (no &#x60;id&#x60;): &#x60;kind&#x60;, &#x60;name&#x60;, &#x60;category&#x60;, &#x60;duration_seconds&#x60; and at least one entry in &#x60;lines&#x60; are required. Target alerts also need &#x60;metric_group&#x60; and &#x60;bound&#x60;. &#x60;scale&#x60; defaults to 1, &#x60;offset&#x60; to 0, and &#x60;active&#x60; to true. A name that another alert of your organization already uses is a 409, so a retried create does not make a duplicate.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. &#x60;kind&#x60; cannot change. Send &#x60;reason_name: \&quot;\&quot;&#x60; to clear a state-duration alert&#39;s reason.  &#x60;lines&#x60; and &#x60;subscriptions.emails&#x60; **add to** what the alert already has. Lines and subscribers cannot be removed through this API. To stop an alert, call &#x60;disable_alert&#x60; (or send &#x60;active: false&#x60;). Re-sending a line or email that is already attached is a no-op. &#x60;auto_snooze_seconds&#x60; and &#x60;once_per_violation&#x60; apply to every email in this request&#39;s &#x60;subscriptions.emails&#x60;. A new subscriber without them gets 1800 seconds and true.  References: - &#x60;lines&#x60;: each by &#x60;id&#x60;, by &#x60;name&#x60; plus &#x60;factory&#x60;, or by &#x60;secondary_name&#x60;. - &#x60;metric_group&#x60;: by &#x60;id&#x60; or &#x60;name&#x60;. - &#x60;category&#x60;: by &#x60;id&#x60; or &#x60;name&#x60;. It can be one of your organization&#39;s   categories or a built-in one. - &#x60;reason_name&#x60; (state-duration only): must be a state reason under   &#x60;category&#x60; on at least one line in this request&#39;s &#x60;lines&#x60;. It is   checked whenever &#x60;reason_name&#x60; or &#x60;category&#x60; is sent, so include a   line that defines the reason in those updates.  Everything referenced must belong to your organization. You also need write permission on every line in &#x60;lines&#x60; and, for a target alert being updated, on the lines it already has. A state-duration alert&#39;s existing lines cannot be read yet, so an update to one checks only the lines in the request.  Requires an organization admin token. A token not associated with an organization gets a 403. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setAlertRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of Alert</returns>
        public async System.Threading.Tasks.Task<Alert> SetAlertAsync(SetAlertRequest setAlertRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            Oden.Client.ApiResponse<Alert> localVarResponse = await SetAlertWithHttpInfoAsync(setAlertRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create or update a threshold alert **Create** (no &#x60;id&#x60;): &#x60;kind&#x60;, &#x60;name&#x60;, &#x60;category&#x60;, &#x60;duration_seconds&#x60; and at least one entry in &#x60;lines&#x60; are required. Target alerts also need &#x60;metric_group&#x60; and &#x60;bound&#x60;. &#x60;scale&#x60; defaults to 1, &#x60;offset&#x60; to 0, and &#x60;active&#x60; to true. A name that another alert of your organization already uses is a 409, so a retried create does not make a duplicate.  **Update** (with &#x60;id&#x60;): fields you omit keep their current value. &#x60;kind&#x60; cannot change. Send &#x60;reason_name: \&quot;\&quot;&#x60; to clear a state-duration alert&#39;s reason.  &#x60;lines&#x60; and &#x60;subscriptions.emails&#x60; **add to** what the alert already has. Lines and subscribers cannot be removed through this API. To stop an alert, call &#x60;disable_alert&#x60; (or send &#x60;active: false&#x60;). Re-sending a line or email that is already attached is a no-op. &#x60;auto_snooze_seconds&#x60; and &#x60;once_per_violation&#x60; apply to every email in this request&#39;s &#x60;subscriptions.emails&#x60;. A new subscriber without them gets 1800 seconds and true.  References: - &#x60;lines&#x60;: each by &#x60;id&#x60;, by &#x60;name&#x60; plus &#x60;factory&#x60;, or by &#x60;secondary_name&#x60;. - &#x60;metric_group&#x60;: by &#x60;id&#x60; or &#x60;name&#x60;. - &#x60;category&#x60;: by &#x60;id&#x60; or &#x60;name&#x60;. It can be one of your organization&#39;s   categories or a built-in one. - &#x60;reason_name&#x60; (state-duration only): must be a state reason under   &#x60;category&#x60; on at least one line in this request&#39;s &#x60;lines&#x60;. It is   checked whenever &#x60;reason_name&#x60; or &#x60;category&#x60; is sent, so include a   line that defines the reason in those updates.  Everything referenced must belong to your organization. You also need write permission on every line in &#x60;lines&#x60; and, for a target alert being updated, on the lines it already has. A state-duration alert&#39;s existing lines cannot be read yet, so an update to one checks only the lines in the request.  Requires an organization admin token. A token not associated with an organization gets a 403. 
        /// </summary>
        /// <exception cref="Oden.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="setAlertRequest"></param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (Alert)</returns>
        public async System.Threading.Tasks.Task<Oden.Client.ApiResponse<Alert>> SetAlertWithHttpInfoAsync(SetAlertRequest setAlertRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'setAlertRequest' is set
            if (setAlertRequest == null)
                throw new Oden.Client.ApiException(400, "Missing required parameter 'setAlertRequest' when calling AlertsApi->SetAlert");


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

            localVarRequestOptions.Data = setAlertRequest;

            // authentication (APIKeyAuth) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("Authorization")))
            {
                localVarRequestOptions.HeaderParameters.Add("Authorization", this.Configuration.GetApiKeyWithPrefix("Authorization"));
            }

            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Alert>("/v2/alert/set", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SetAlert", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
