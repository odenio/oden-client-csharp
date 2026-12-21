# Oden.Model.SetLineRequest
Create (omit `id`; `name` and `factory` required) or update (with `id`; omitted fields are preserved) a line. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] 
**Name** | **string** |  | [optional] 
**SecondaryName** | **string** |  | [optional] 
**Factory** | [**Factory**](Factory.md) |  | [optional] 
**Visible** | **bool** |  | [optional] [default to true]
**WorkflowRuns** | **WorkflowMode** |  | [optional] 
**WorkflowBatches** | **WorkflowMode** |  | [optional] 
**WorkflowStates** | **WorkflowMode** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

