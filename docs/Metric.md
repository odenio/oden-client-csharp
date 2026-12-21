# Oden.Model.Metric
A metric (tag) on a line.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] [readonly] 
**Name** | **string** | The tag name (the key the device sends). | [optional] 
**DisplayName** | **string** |  | [optional] 
**Kind** | **string** | How a metric is produced. Only &#x60;raw&#x60; metrics (tags read from a device) can be written through this API. | [optional] [readonly] 
**Line** | [**Line**](Line.md) |  | [optional] 
**Machine** | [**SetCalculatedMetricRequestMachine**](SetCalculatedMetricRequestMachine.md) |  | [optional] 
**DeviceId** | **Guid** |  | [optional] [readonly] 
**Unit** | [**Unit**](Unit.md) |  | [optional] 
**Visible** | **bool** |  | [optional] 
**UseDeltasum** | **bool** |  | [optional] 
**DisplayDecimals** | **int** |  | [optional] 
**Disabled** | **bool** |  | [optional] 
**Type** | **MetricType** |  | [optional] 
**ProtocolConfig** | **Dictionary&lt;string, Object&gt;** | The device-specific tag configuration. Not set for non-raw metrics. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

