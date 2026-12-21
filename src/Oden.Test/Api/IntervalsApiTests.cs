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
using System.IO;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using Xunit;

using Oden.Client;
using Oden.Api;
// uncomment below to import models
//using Oden.Model;

namespace Oden.Test.Api
{
    /// <summary>
    ///  Class for testing IntervalsApi
    /// </summary>
    /// <remarks>
    /// This file is automatically generated by OpenAPI Generator (https://openapi-generator.tech).
    /// Please update the test case below to test the API endpoint.
    /// </remarks>
    public class IntervalsApiTests : IDisposable
    {
        private IntervalsApi instance;

        public IntervalsApiTests()
        {
            instance = new IntervalsApi();
        }

        public void Dispose()
        {
            // Cleanup when everything is done.
        }

        /// <summary>
        /// Test an instance of IntervalsApi
        /// </summary>
        [Fact]
        public void InstanceTest()
        {
            // TODO uncomment below to test 'IsType' IntervalsApi
            //Assert.IsType<IntervalsApi>(instance);
        }

        /// <summary>
        /// Test BulkDeleteIntervals
        /// </summary>
        [Fact]
        public void BulkDeleteIntervalsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //IntervalBulkDelete intervalBulkDelete = null;
            //var response = instance.BulkDeleteIntervals(intervalBulkDelete);
            //Assert.IsType<BulkDeleteIntervals200Response>(response);
        }

        /// <summary>
        /// Test BulkSetIntervals
        /// </summary>
        [Fact]
        public void BulkSetIntervalsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //IntervalBulkCreate intervalBulkCreate = null;
            //var response = instance.BulkSetIntervals(intervalBulkCreate);
            //Assert.IsType<List<string>>(response);
        }

        /// <summary>
        /// Test BulkUpdateIntervals
        /// </summary>
        [Fact]
        public void BulkUpdateIntervalsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //IntervalBulkUpdate intervalBulkUpdate = null;
            //var response = instance.BulkUpdateIntervals(intervalBulkUpdate);
            //Assert.IsType<BulkUpdateIntervals200Response>(response);
        }

        /// <summary>
        /// Test DeleteInterval
        /// </summary>
        [Fact]
        public void DeleteIntervalTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //Interval interval = null;
            //var response = instance.DeleteInterval(interval);
            //Assert.IsType<List<Interval>>(response);
        }

        /// <summary>
        /// Test DeleteIntervalType
        /// </summary>
        [Fact]
        public void DeleteIntervalTypeTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //IntervalType intervalType = null;
            //var response = instance.DeleteIntervalType(intervalType);
            //Assert.IsType<IntervalType>(response);
        }

        /// <summary>
        /// Test DeleteMetricIntervalTypeMapping
        /// </summary>
        [Fact]
        public void DeleteMetricIntervalTypeMappingTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //DeleteMetricIntervalTypeMappingRequest deleteMetricIntervalTypeMappingRequest = null;
            //var response = instance.DeleteMetricIntervalTypeMapping(deleteMetricIntervalTypeMappingRequest);
            //Assert.IsType<MetricIntervalTypeMapping>(response);
        }

        /// <summary>
        /// Test SearchIntervalTypeLineWorkflows
        /// </summary>
        [Fact]
        public void SearchIntervalTypeLineWorkflowsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //SearchIntervalTypeLineWorkflowsRequest searchIntervalTypeLineWorkflowsRequest = null;
            //var response = instance.SearchIntervalTypeLineWorkflows(searchIntervalTypeLineWorkflowsRequest);
            //Assert.IsType<List<IntervalTypeLineWorkflow>>(response);
        }

        /// <summary>
        /// Test SearchIntervalTypes
        /// </summary>
        [Fact]
        public void SearchIntervalTypesTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //IntervalType intervalType = null;
            //var response = instance.SearchIntervalTypes(intervalType);
            //Assert.IsType<List<IntervalType>>(response);
        }

        /// <summary>
        /// Test SearchIntervals
        /// </summary>
        [Fact]
        public void SearchIntervalsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //Interval interval = null;
            //var response = instance.SearchIntervals(interval);
            //Assert.IsType<List<Interval>>(response);
        }

        /// <summary>
        /// Test SearchMetricIntervalTypeMappings
        /// </summary>
        [Fact]
        public void SearchMetricIntervalTypeMappingsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //SearchMetricIntervalTypeMappingsRequest searchMetricIntervalTypeMappingsRequest = null;
            //var response = instance.SearchMetricIntervalTypeMappings(searchMetricIntervalTypeMappingsRequest);
            //Assert.IsType<List<MetricIntervalTypeMapping>>(response);
        }

        /// <summary>
        /// Test SetInterval
        /// </summary>
        [Fact]
        public void SetIntervalTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //Interval interval = null;
            //var response = instance.SetInterval(interval);
            //Assert.IsType<List<Interval>>(response);
        }

        /// <summary>
        /// Test SetIntervalType
        /// </summary>
        [Fact]
        public void SetIntervalTypeTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //IntervalTypeSet intervalTypeSet = null;
            //var response = instance.SetIntervalType(intervalTypeSet);
            //Assert.IsType<IntervalType>(response);
        }

        /// <summary>
        /// Test SetIntervalTypeLineWorkflows
        /// </summary>
        [Fact]
        public void SetIntervalTypeLineWorkflowsTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //SetIntervalTypeLineWorkflowsRequest setIntervalTypeLineWorkflowsRequest = null;
            //var response = instance.SetIntervalTypeLineWorkflows(setIntervalTypeLineWorkflowsRequest);
            //Assert.IsType<List<IntervalTypeLineWorkflow>>(response);
        }

        /// <summary>
        /// Test SetMetricIntervalTypeMapping
        /// </summary>
        [Fact]
        public void SetMetricIntervalTypeMappingTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //SetMetricIntervalTypeMappingRequest setMetricIntervalTypeMappingRequest = null;
            //var response = instance.SetMetricIntervalTypeMapping(setMetricIntervalTypeMappingRequest);
            //Assert.IsType<MetricIntervalTypeMapping>(response);
        }

        /// <summary>
        /// Test UpdateInterval
        /// </summary>
        [Fact]
        public void UpdateIntervalTest()
        {
            // TODO uncomment below to test the method and replace null with proper value
            //Interval interval = null;
            //var response = instance.UpdateInterval(interval);
            //Assert.IsType<List<Interval>>(response);
        }
    }
}
