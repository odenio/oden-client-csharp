# Oden.Model.MetricGroup
An object representing a metric group; a grouping of like metrics across lines, factories.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** |  | [optional] 
**Description** | **string** |  | [optional] 
**Id** | **Guid** |  | [optional] 
**UnitKindOfQuantity** | **string** |  | [optional] 
**Labels** | [**List&lt;MetricGroupLabel&gt;**](MetricGroupLabel.md) | The group&#39;s labels. Returned by search and by the metric group write endpoints; ignored on input.  | [optional] [readonly] 
**Match** | **Match** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

