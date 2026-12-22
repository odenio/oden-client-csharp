# Oden.Model.UpdateDashboardRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | 
**Name** | **string** |  | [optional] 
**Description** | **string** | Send an empty string to clear. | [optional] 
**Private** | **bool** |  | [optional] 
**NumColumns** | **int** |  | [optional] 
**Variables** | [**List&lt;DashboardVariable&gt;**](DashboardVariable.md) |  | [optional] 
**UsergroupIds** | **List&lt;Guid&gt;** | The complete new set of teams; omit to keep the current teams, send an empty list to detach them all.  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

