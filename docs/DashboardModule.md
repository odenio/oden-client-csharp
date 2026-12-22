# Oden.Model.DashboardModule
An OQL (v2) dashboard module.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | 
**DashboardId** | **Guid** |  | 
**Name** | **string** |  | 
**Description** | **string** |  | [optional] 
**Statement** | **string** | The module&#39;s OQL. | 
**Visualization** | **string** | Visualization type, e.g. &#x60;table&#x60;, &#x60;line_chart&#x60;, &#x60;bar&#x60;. | 
**Row** | **int** |  | 
**Col** | **int** | 0-based column. | 
**NumColumns** | **int** | Columns the module spans. | 
**Options** | **Object** | Visualization options (any JSON value, usually an object). | [optional] 
**Question** | **string** | Oden-admin only. | [optional] 
**Interpretation** | **string** | Oden-admin only. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

