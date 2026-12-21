# Oden.Model.WindowedMetric
A windowed metric (deprecated: read and delete only). Exactly one of `template_name` and `formula` is set. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] 
**Name** | **string** |  | [optional] 
**DisplayName** | **string** |  | [optional] 
**Description** | **string** |  | [optional] 
**Visible** | **bool** |  | [optional] 
**UseDeltasum** | **bool** |  | [optional] 
**UnitId** | **int** |  | [optional] 
**DisplayDecimals** | **int** |  | [optional] 
**WindowSize** | **int** |  | [optional] 
**WindowSlide** | **int** |  | [optional] 
**TemplateName** | **string** |  | [optional] 
**Formula** | **string** | A JavaScript expression over the source metrics&#39; &#x60;var_name&#x60;s. | [optional] 
**Revision** | **int** |  | [optional] [readonly] 
**Machine** | [**SetCalculatedMetricRequestMachine**](SetCalculatedMetricRequestMachine.md) |  | [optional] 
**Line** | [**Line**](Line.md) |  | [optional] 
**SourceMetrics** | [**List&lt;WindowedMetricSourceMetricsInner&gt;**](WindowedMetricSourceMetricsInner.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

