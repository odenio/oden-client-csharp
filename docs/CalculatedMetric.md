# Oden.Model.CalculatedMetric
A calculated metric: `formula` evaluated over `components`, each bound to a metric on a machine of the same line. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] 
**NumericId** | **int** |  | [optional] [readonly] 
**Name** | **string** |  | [optional] 
**DisplayName** | **string** |  | [optional] 
**Description** | **string** |  | [optional] 
**Visible** | **bool** |  | [optional] 
**UseDeltasum** | **bool** |  | [optional] 
**UnitId** | **int?** |  | [optional] 
**DisplayDecimals** | **int?** |  | [optional] 
**Formula** | **string** |  | [optional] 
**Machine** | [**SetCalculatedMetricRequestMachine**](SetCalculatedMetricRequestMachine.md) |  | [optional] 
**Line** | [**Line**](Line.md) |  | [optional] 
**Components** | [**List&lt;SetCalculatedMetricRequestComponentsInner&gt;**](SetCalculatedMetricRequestComponentsInner.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

