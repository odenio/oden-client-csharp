# Oden.Model.SetMetricsRequestMetricsInner
One metric to create or update. With `id`, updates that metric; without it, `machine` and `name` are required and an existing metric with that name on that machine is updated, otherwise one is created. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] 
**Name** | **string** | The tag name (the key the device sends). Required on create; cannot be changed. | [optional] 
**DisplayName** | **string** | Defaults to &#x60;name&#x60; on create. | [optional] 
**Machine** | [**SetCalculatedMetricRequestMachine**](SetCalculatedMetricRequestMachine.md) |  | [optional] 
**Unit** | **string** | A unit name such as &#x60;kilogram&#x60; or &#x60;Celsius&#x60;; &#x60;\&quot;\&quot;&#x60; clears the unit. | [optional] 
**Visible** | **bool** | Defaults to true on create. | [optional] 
**UseDeltasum** | **bool** | Defaults to false on create. | [optional] 
**DisplayDecimals** | **int** |  | [optional] 
**Disabled** | **bool** | Defaults to false on create. | [optional] 
**Type** | **MetricType** |  | [optional] 
**ProtocolConfig** | **Dictionary&lt;string, Object&gt;** | The device-specific tag configuration. Replaces the whole current config when given. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

