# Oden.Model.ActionSchemaRevision
One historical revision of an action schema.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] [readonly] 
**Revision** | **long** |  | [optional] [readonly] 
**Name** | **string** |  | [optional] [readonly] 
**Inputs** | **Dictionary&lt;string, Object&gt;** |  | [optional] 
**FormSchema** | **Dictionary&lt;string, Object&gt;** |  | [optional] 
**UiSchema** | **Dictionary&lt;string, Object&gt;** |  | [optional] 
**WriteTemplate** | **Dictionary&lt;string, Object&gt;** |  | [optional] 
**ValidFrom** | **DateTime** | When this revision took effect. | [optional] [readonly] 
**ValidTo** | **DateTime** | When this revision was superseded or the schema deleted; absent on the current revision. | [optional] [readonly] 
**UpdatedBy** | **string** | Username of whoever wrote this revision, when known. | [optional] [readonly] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

