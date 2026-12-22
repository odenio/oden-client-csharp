# Oden.Model.CreateDashboardModuleRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**DashboardId** | **Guid** |  | 
**Name** | **string** |  | 
**Description** | **string** |  | [optional] 
**Statement** | **string** | The module&#39;s OQL. | 
**Visualization** | **string** |  | 
**Row** | **int** |  | [optional] [default to 0]
**Col** | **int** |  | [optional] [default to 0]
**NumColumns** | **int** |  | [optional] [default to 1]
**Options** | **Object** | Visualization options, as a JSON object or a JSON-encoded string. | [optional] 
**Question** | **string** | Oden-admin only. | [optional] 
**Interpretation** | **string** | Oden-admin only. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

