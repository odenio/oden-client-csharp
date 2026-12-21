# Oden.Model.ProcessAIConfig
One revision of a line's Process AI config.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**FrontendConfigId** | **Guid** | Id of the stored config. Absent for a legacy config that has not been saved in the stage-based format yet. | [optional] [readonly] 
**Line** | [**Line**](Line.md) |  | [optional] 
**Revision** | **long** | Revision number, starting at 0. Pass it to &#x60;set_process_ai_config&#x60; for optimistic concurrency. | [optional] [readonly] 
**ValidFrom** | **DateTime** | When this revision became active. | [optional] [readonly] 
**ValidTo** | **DateTime** | When this revision was superseded. Absent for the current revision. | [optional] [readonly] 
**UpdatedByUserId** | **Guid** | Id of the user who saved this revision. | [optional] [readonly] 
**UpdatedByUsername** | **string** | Username of the user who saved this revision. | [optional] [readonly] 
**Config** | **Dictionary&lt;string, Object&gt;** | The full Process AI configuration document. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

