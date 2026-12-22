# Oden.Model.ScheduledQueryTask
One scheduled execution of a scheduled query.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] [readonly] 
**ScheduledQueryId** | **Guid** |  | [optional] [readonly] 
**Status** | **ScheduledQueryTaskStatus** |  | [optional] 
**Timestamp** | **DateTime** | The scheduled time the execution covers. | [optional] [readonly] 
**Metadata** | **string** | Execution details as recorded by Turbine; for a failed task, the error. | [optional] [readonly] 
**Retries** | **int** |  | [optional] [readonly] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

