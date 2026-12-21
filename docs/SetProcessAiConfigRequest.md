# Oden.Model.SetProcessAiConfigRequest
The full Process AI config to save for a line.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Line** | [**Line**](Line.md) |  | 
**Config** | **Dictionary&lt;string, Object&gt;** | The full Process AI configuration document. Replaces the current config. | 
**Revision** | **long** | The revision you read. When set, the save fails with 409 if the line&#39;s current revision is different. Omit when the line has no config yet.  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

