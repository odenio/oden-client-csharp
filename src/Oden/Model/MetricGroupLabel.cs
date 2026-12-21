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
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using System.ComponentModel.DataAnnotations;
using FileParameter = Oden.Client.FileParameter;
using OpenAPIDateConverter = Oden.Client.OpenAPIDateConverter;

namespace Oden.Model
{
    /// <summary>
    /// One label on a metric group.
    /// </summary>
    [DataContract(Name = "MetricGroupLabel")]
    public partial class MetricGroupLabel : IValidatableObject
    {
        /// <summary>
        /// What a metric group means for a line. The common ones: &#x60;PERFORMANCE&#x60; (line speed), &#x60;PRODUCTION&#x60; (output count), &#x60;QUALITY&#x60;, &#x60;CYCLE_TIME&#x60;, &#x60;UPTIME&#x60;, &#x60;PROCESS&#x60; (a process variable), &#x60;SET_POINT&#x60;, &#x60;CONTROLLABLE&#x60;, &#x60;MATERIAL&#x60;, &#x60;COST&#x60;. 
        /// </summary>
        /// <value>What a metric group means for a line. The common ones: &#x60;PERFORMANCE&#x60; (line speed), &#x60;PRODUCTION&#x60; (output count), &#x60;QUALITY&#x60;, &#x60;CYCLE_TIME&#x60;, &#x60;UPTIME&#x60;, &#x60;PROCESS&#x60; (a process variable), &#x60;SET_POINT&#x60;, &#x60;CONTROLLABLE&#x60;, &#x60;MATERIAL&#x60;, &#x60;COST&#x60;. </value>
        [JsonConverter(typeof(StringEnumConverter))]
        public enum NameEnum
        {
            /// <summary>
            /// Enum LabelControllable for value: CONTROLLABLE
            /// </summary>
            [EnumMember(Value = "CONTROLLABLE")]
            LabelControllable = 1,

            /// <summary>
            /// Enum LabelCost for value: COST
            /// </summary>
            [EnumMember(Value = "COST")]
            LabelCost = 2,

            /// <summary>
            /// Enum LabelCostTarget for value: COST_TARGET
            /// </summary>
            [EnumMember(Value = "COST_TARGET")]
            LabelCostTarget = 3,

            /// <summary>
            /// Enum LabelCycleTime for value: CYCLE_TIME
            /// </summary>
            [EnumMember(Value = "CYCLE_TIME")]
            LabelCycleTime = 4,

            /// <summary>
            /// Enum LabelFaultCode for value: FAULT_CODE
            /// </summary>
            [EnumMember(Value = "FAULT_CODE")]
            LabelFaultCode = 5,

            /// <summary>
            /// Enum LabelMaterial for value: MATERIAL
            /// </summary>
            [EnumMember(Value = "MATERIAL")]
            LabelMaterial = 6,

            /// <summary>
            /// Enum LabelPerformance for value: PERFORMANCE
            /// </summary>
            [EnumMember(Value = "PERFORMANCE")]
            LabelPerformance = 7,

            /// <summary>
            /// Enum LabelPPOProcessMetric for value: PPO_PROCESS_METRIC
            /// </summary>
            [EnumMember(Value = "PPO_PROCESS_METRIC")]
            LabelPPOProcessMetric = 8,

            /// <summary>
            /// Enum LabelPrediction for value: PREDICTION
            /// </summary>
            [EnumMember(Value = "PREDICTION")]
            LabelPrediction = 9,

            /// <summary>
            /// Enum LabelPredictiveQualityInput for value: PREDICTIVE_QUALITY_INPUT
            /// </summary>
            [EnumMember(Value = "PREDICTIVE_QUALITY_INPUT")]
            LabelPredictiveQualityInput = 10,

            /// <summary>
            /// Enum LabelProcess for value: PROCESS
            /// </summary>
            [EnumMember(Value = "PROCESS")]
            LabelProcess = 11,

            /// <summary>
            /// Enum LabelProduction for value: PRODUCTION
            /// </summary>
            [EnumMember(Value = "PRODUCTION")]
            LabelProduction = 12,

            /// <summary>
            /// Enum LabelQuality for value: QUALITY
            /// </summary>
            [EnumMember(Value = "QUALITY")]
            LabelQuality = 13,

            /// <summary>
            /// Enum LabelRCAExclude for value: RCA_EXCLUDE
            /// </summary>
            [EnumMember(Value = "RCA_EXCLUDE")]
            LabelRCAExclude = 14,

            /// <summary>
            /// Enum LabelRecSysInput for value: REC_SYS_INPUT
            /// </summary>
            [EnumMember(Value = "REC_SYS_INPUT")]
            LabelRecSysInput = 15,

            /// <summary>
            /// Enum LabelSetPoint for value: SET_POINT
            /// </summary>
            [EnumMember(Value = "SET_POINT")]
            LabelSetPoint = 16,

            /// <summary>
            /// Enum LabelStability for value: STABILITY
            /// </summary>
            [EnumMember(Value = "STABILITY")]
            LabelStability = 17,

            /// <summary>
            /// Enum LabelUptime for value: UPTIME
            /// </summary>
            [EnumMember(Value = "UPTIME")]
            LabelUptime = 18
        }


        /// <summary>
        /// What a metric group means for a line. The common ones: &#x60;PERFORMANCE&#x60; (line speed), &#x60;PRODUCTION&#x60; (output count), &#x60;QUALITY&#x60;, &#x60;CYCLE_TIME&#x60;, &#x60;UPTIME&#x60;, &#x60;PROCESS&#x60; (a process variable), &#x60;SET_POINT&#x60;, &#x60;CONTROLLABLE&#x60;, &#x60;MATERIAL&#x60;, &#x60;COST&#x60;. 
        /// </summary>
        /// <value>What a metric group means for a line. The common ones: &#x60;PERFORMANCE&#x60; (line speed), &#x60;PRODUCTION&#x60; (output count), &#x60;QUALITY&#x60;, &#x60;CYCLE_TIME&#x60;, &#x60;UPTIME&#x60;, &#x60;PROCESS&#x60; (a process variable), &#x60;SET_POINT&#x60;, &#x60;CONTROLLABLE&#x60;, &#x60;MATERIAL&#x60;, &#x60;COST&#x60;. </value>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        public NameEnum Name { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="MetricGroupLabel" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected MetricGroupLabel() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="MetricGroupLabel" /> class.
        /// </summary>
        /// <param name="name">What a metric group means for a line. The common ones: &#x60;PERFORMANCE&#x60; (line speed), &#x60;PRODUCTION&#x60; (output count), &#x60;QUALITY&#x60;, &#x60;CYCLE_TIME&#x60;, &#x60;UPTIME&#x60;, &#x60;PROCESS&#x60; (a process variable), &#x60;SET_POINT&#x60;, &#x60;CONTROLLABLE&#x60;, &#x60;MATERIAL&#x60;, &#x60;COST&#x60;.  (required).</param>
        /// <param name="priority">Lower wins when several of a line&#39;s groups carry the label. Required for COST, COST_TARGET, CYCLE_TIME, MATERIAL, PERFORMANCE, PRODUCTION and QUALITY. .</param>
        public MetricGroupLabel(NameEnum name = default, int priority = default)
        {
            this.Name = name;
            this.Priority = priority;
        }

        /// <summary>
        /// Lower wins when several of a line&#39;s groups carry the label. Required for COST, COST_TARGET, CYCLE_TIME, MATERIAL, PERFORMANCE, PRODUCTION and QUALITY. 
        /// </summary>
        /// <value>Lower wins when several of a line&#39;s groups carry the label. Required for COST, COST_TARGET, CYCLE_TIME, MATERIAL, PERFORMANCE, PRODUCTION and QUALITY. </value>
        [DataMember(Name = "priority", EmitDefaultValue = false)]
        public int Priority { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class MetricGroupLabel {\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Priority: ").Append(Priority).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns the JSON string presentation of the object
        /// </summary>
        /// <returns>JSON string presentation of the object</returns>
        public virtual string ToJson()
        {
            return Newtonsoft.Json.JsonConvert.SerializeObject(this, Newtonsoft.Json.Formatting.Indented);
        }

        /// <summary>
        /// To validate all properties of the instance
        /// </summary>
        /// <param name="validationContext">Validation context</param>
        /// <returns>Validation Result</returns>
        IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
        {
            // Priority (int) minimum
            if (this.Priority < (int)1)
            {
                yield return new ValidationResult("Invalid value for Priority, must be a value greater than or equal to 1.", new [] { "Priority" });
            }

            yield break;
        }
    }

}
