# Oden.Model.MetricGroupMapping
A metric's membership in a metric group. In requests, give `metric_id` and `metric_group`; `line_id` and `changed` are returned by the mapping write endpoints. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**MetricId** | **Guid** |  | 
**MetricGroup** | [**MetricGroup**](MetricGroup.md) |  | 
**LineId** | **Guid** | The line the metric is on. | [optional] [readonly] 
**Changed** | **bool** | False when the mapping was already in the requested state. | [optional] [readonly] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

