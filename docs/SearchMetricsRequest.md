# Oden.Model.SearchMetricsRequest
Filters for a metric search on one line. `line` is required; the other filters are combined with AND.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Line** | [**Line**](Line.md) |  | 
**Id** | **Guid** |  | [optional] 
**Name** | **string** | Exact tag name. | [optional] 
**DisplayName** | **string** | Exact display name. | [optional] 
**Machine** | [**SetCalculatedMetricRequestMachine**](SetCalculatedMetricRequestMachine.md) |  | [optional] 
**MetricGroup** | [**MetricGroup**](MetricGroup.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

