# Oden.Model.SetCalculatedMetricRequest
Create (omit `id`; `machine`, `name`, `formula` and `components` required) or update (with `id`; omitted fields are preserved) a calculated metric on `line`. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Line** | [**Line**](Line.md) |  | 
**Id** | **Guid** |  | [optional] 
**Machine** | [**SetCalculatedMetricRequestMachine**](SetCalculatedMetricRequestMachine.md) |  | [optional] 
**Name** | **string** |  | [optional] 
**DisplayName** | **string** |  | [optional] 
**Description** | **string** |  | [optional] 
**Visible** | **bool** | Defaults to false on create. | [optional] 
**UseDeltasum** | **bool** | Defaults to false on create. | [optional] 
**UnitId** | **int** | A unit id, as listed by Oden&#39;s units. | [optional] 
**DisplayDecimals** | **int** |  | [optional] 
**Formula** | **string** |  | [optional] 
**Components** | [**List&lt;SetCalculatedMetricRequestComponentsInner&gt;**](SetCalculatedMetricRequestComponentsInner.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

