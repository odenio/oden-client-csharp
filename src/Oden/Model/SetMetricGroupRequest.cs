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
    /// A metric group to create (no &#x60;id&#x60;) or update (with &#x60;id&#x60;). 
    /// </summary>
    [DataContract(Name = "set_metric_group_request")]
    public partial class SetMetricGroupRequest : IValidatableObject
    {
        /// <summary>
        /// What the group measures. A metric can only be mapped into a group whose kind matches the kind of the metric&#39;s unit. 
        /// </summary>
        /// <value>What the group measures. A metric can only be mapped into a group whose kind matches the kind of the metric&#39;s unit. </value>
        [JsonConverter(typeof(StringEnumConverter))]
        public enum UnitKindOfQuantityEnum
        {
            /// <summary>
            /// Enum KindOfQuantityMass for value: MASS
            /// </summary>
            [EnumMember(Value = "MASS")]
            KindOfQuantityMass = 1,

            /// <summary>
            /// Enum KindOfQuantityLength for value: LENGTH
            /// </summary>
            [EnumMember(Value = "LENGTH")]
            KindOfQuantityLength = 2,

            /// <summary>
            /// Enum KindOfQuantityTime for value: TIME
            /// </summary>
            [EnumMember(Value = "TIME")]
            KindOfQuantityTime = 3,

            /// <summary>
            /// Enum KindOfQuantityAmountOfSubstance for value: AMOUNT_OF_SUBSTANCE
            /// </summary>
            [EnumMember(Value = "AMOUNT_OF_SUBSTANCE")]
            KindOfQuantityAmountOfSubstance = 4,

            /// <summary>
            /// Enum KindOfQuantityElectricCurrent for value: ELECTRIC_CURRENT
            /// </summary>
            [EnumMember(Value = "ELECTRIC_CURRENT")]
            KindOfQuantityElectricCurrent = 5,

            /// <summary>
            /// Enum KindOfQuantityTemperature for value: TEMPERATURE
            /// </summary>
            [EnumMember(Value = "TEMPERATURE")]
            KindOfQuantityTemperature = 6,

            /// <summary>
            /// Enum KindOfQuantityLuminousIntensity for value: LUMINOUS_INTENSITY
            /// </summary>
            [EnumMember(Value = "LUMINOUS_INTENSITY")]
            KindOfQuantityLuminousIntensity = 7,

            /// <summary>
            /// Enum KindOfQuantityVolume for value: VOLUME
            /// </summary>
            [EnumMember(Value = "VOLUME")]
            KindOfQuantityVolume = 8,

            /// <summary>
            /// Enum KindOfQuantityArea for value: AREA
            /// </summary>
            [EnumMember(Value = "AREA")]
            KindOfQuantityArea = 9,

            /// <summary>
            /// Enum KindOfQuantityVelocity for value: VELOCITY
            /// </summary>
            [EnumMember(Value = "VELOCITY")]
            KindOfQuantityVelocity = 10,

            /// <summary>
            /// Enum KindOfQuantityAcceleration for value: ACCELERATION
            /// </summary>
            [EnumMember(Value = "ACCELERATION")]
            KindOfQuantityAcceleration = 11,

            /// <summary>
            /// Enum KindOfQuantityFrequency for value: FREQUENCY
            /// </summary>
            [EnumMember(Value = "FREQUENCY")]
            KindOfQuantityFrequency = 12,

            /// <summary>
            /// Enum KindOfQuantityPressure for value: PRESSURE
            /// </summary>
            [EnumMember(Value = "PRESSURE")]
            KindOfQuantityPressure = 13,

            /// <summary>
            /// Enum KindOfQuantityMaxDensity for value: MAX_DENSITY
            /// </summary>
            [EnumMember(Value = "MAX_DENSITY")]
            KindOfQuantityMaxDensity = 14,

            /// <summary>
            /// Enum KindOfQuantityAreaMassDensity for value: AREA_MASS_DENSITY
            /// </summary>
            [EnumMember(Value = "AREA_MASS_DENSITY")]
            KindOfQuantityAreaMassDensity = 15,

            /// <summary>
            /// Enum KindOfQuantityLinearMassDensity for value: LINEAR_MASS_DENSITY
            /// </summary>
            [EnumMember(Value = "LINEAR_MASS_DENSITY")]
            KindOfQuantityLinearMassDensity = 16,

            /// <summary>
            /// Enum KindOfQuantityBinary for value: BINARY
            /// </summary>
            [EnumMember(Value = "BINARY")]
            KindOfQuantityBinary = 17,

            /// <summary>
            /// Enum KindOfQuantityCount for value: COUNT
            /// </summary>
            [EnumMember(Value = "COUNT")]
            KindOfQuantityCount = 18,

            /// <summary>
            /// Enum KindOfQuantityRatio for value: RATIO
            /// </summary>
            [EnumMember(Value = "RATIO")]
            KindOfQuantityRatio = 19,

            /// <summary>
            /// Enum KindOfQuantityForce for value: FORCE
            /// </summary>
            [EnumMember(Value = "FORCE")]
            KindOfQuantityForce = 20,

            /// <summary>
            /// Enum KindOfQuantityMassFlowRate for value: MASS_FLOW_RATE
            /// </summary>
            [EnumMember(Value = "MASS_FLOW_RATE")]
            KindOfQuantityMassFlowRate = 21,

            /// <summary>
            /// Enum KindOfQuantityVolumeFlowRate for value: VOLUME_FLOW_RATE
            /// </summary>
            [EnumMember(Value = "VOLUME_FLOW_RATE")]
            KindOfQuantityVolumeFlowRate = 22,

            /// <summary>
            /// Enum KindOfQuantityVoltage for value: VOLTAGE
            /// </summary>
            [EnumMember(Value = "VOLTAGE")]
            KindOfQuantityVoltage = 23,

            /// <summary>
            /// Enum KindOfQuantityPower for value: POWER
            /// </summary>
            [EnumMember(Value = "POWER")]
            KindOfQuantityPower = 24,

            /// <summary>
            /// Enum KindOfQuantityEnergy for value: ENERGY
            /// </summary>
            [EnumMember(Value = "ENERGY")]
            KindOfQuantityEnergy = 25,

            /// <summary>
            /// Enum KindOfQuantityPlaneAngle for value: PLANE_ANGLE
            /// </summary>
            [EnumMember(Value = "PLANE_ANGLE")]
            KindOfQuantityPlaneAngle = 26,

            /// <summary>
            /// Enum KindOfQuantitySolidAngle for value: SOLID_ANGLE
            /// </summary>
            [EnumMember(Value = "SOLID_ANGLE")]
            KindOfQuantitySolidAngle = 27
        }


        /// <summary>
        /// What the group measures. A metric can only be mapped into a group whose kind matches the kind of the metric&#39;s unit. 
        /// </summary>
        /// <value>What the group measures. A metric can only be mapped into a group whose kind matches the kind of the metric&#39;s unit. </value>
        [DataMember(Name = "unit_kind_of_quantity", EmitDefaultValue = false)]
        public UnitKindOfQuantityEnum? UnitKindOfQuantity { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="SetMetricGroupRequest" /> class.
        /// </summary>
        /// <param name="id">The group to update. Omit to create..</param>
        /// <param name="name">Display name. Required on create..</param>
        /// <param name="description">description.</param>
        /// <param name="unitKindOfQuantity">What the group measures. A metric can only be mapped into a group whose kind matches the kind of the metric&#39;s unit. .</param>
        public SetMetricGroupRequest(Guid id = default, string name = default, string description = default, UnitKindOfQuantityEnum? unitKindOfQuantity = default)
        {
            this.Id = id;
            this.Name = name;
            this.Description = description;
            this.UnitKindOfQuantity = unitKindOfQuantity;
        }

        /// <summary>
        /// The group to update. Omit to create.
        /// </summary>
        /// <value>The group to update. Omit to create.</value>
        [DataMember(Name = "id", EmitDefaultValue = false)]
        public Guid Id { get; set; }

        /// <summary>
        /// Display name. Required on create.
        /// </summary>
        /// <value>Display name. Required on create.</value>
        [DataMember(Name = "name", EmitDefaultValue = false)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or Sets Description
        /// </summary>
        [DataMember(Name = "description", EmitDefaultValue = false)]
        public string Description { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SetMetricGroupRequest {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  UnitKindOfQuantity: ").Append(UnitKindOfQuantity).Append("\n");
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
            // Name (string) maxLength
            if (this.Name != null && this.Name.Length > 1000)
            {
                yield return new ValidationResult("Invalid value for Name, length must be less than 1000.", new [] { "Name" });
            }

            // Description (string) maxLength
            if (this.Description != null && this.Description.Length > 1000)
            {
                yield return new ValidationResult("Invalid value for Description, length must be less than 1000.", new [] { "Description" });
            }

            yield break;
        }
    }

}
