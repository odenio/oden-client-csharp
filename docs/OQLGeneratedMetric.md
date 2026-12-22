# Oden.Model.OQLGeneratedMetric
An OQL-generated metric and its configuration. As a `set` body: omit `id` to create, include it to update (omitted fields are preserved). 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] 
**Name** | **string** | The published metric name, &#x60;display_name&#x60; in snake_case. | [optional] [readonly] 
**DisplayName** | **string** |  | [optional] 
**Description** | **string** |  | [optional] 
**Label** | **string** |  | [optional] 
**Enabled** | **bool** |  | [optional] 
**Line** | [**Line**](Line.md) | The line of &#x60;machine_id&#x60;, where the metric is published. | [optional] [readonly] 
**MachineId** | **Guid** |  | [optional] 
**MacroId** | **Guid** |  | [optional] 
**Variables** | **Dictionary&lt;string, string&gt;** |  | [optional] 
**ColumnConfig** | **Dictionary&lt;string, string&gt;** |  | [optional] 
**Schedule** | **string** |  | [optional] 
**UseDeltasum** | **bool** |  | [optional] 
**DisplayDecimals** | **int?** |  | [optional] 
**UnitId** | **int?** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

