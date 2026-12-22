# Oden.Model.ActionSchema
An org-level action schema: the form an operator fills in from a Page Builder `button` (which references it as `actionSchemaId`) and what a submission writes. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** | The schema id; Page Builder buttons reference it as &#x60;actionSchemaId&#x60;. | [optional] 
**Name** | **string** |  | [optional] 
**OrganizationId** | **Guid** |  | [optional] [readonly] 
**Inputs** | **Dictionary&lt;string, Object&gt;** | Input declarations, key -&gt; &#x60;{type, required}&#x60;. | [optional] 
**FormSchema** | **Dictionary&lt;string, Object&gt;** | JSON Schema (draft-07) for the operator form. | [optional] 
**UiSchema** | **Dictionary&lt;string, Object&gt;** | react-jsonschema-form UI schema. | [optional] 
**WriteTemplate** | **Dictionary&lt;string, Object&gt;** | What a submission writes; &#x60;{}&#x60; is spread mode. | [optional] 
**Revision** | **long** | The current revision number, from 0; every update increments it. | [optional] [readonly] 
**UpdatedAt** | **DateTime** | When the current revision was written. | [optional] [readonly] 
**UpdatedBy** | **string** | Username of whoever wrote the current revision, when known. | [optional] [readonly] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

