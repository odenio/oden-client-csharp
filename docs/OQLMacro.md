# Oden.Model.OQLMacro
An OQL macro: a named, parameterized OQL expansion owned by an organization, or global (no organization) and shared by every organization. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** | The macro id; Page Builder components reference it as &#x60;datasetId&#x60;. | [optional] 
**Name** | **string** | The macro&#39;s call signature, e.g. &#x60;line_oee($line_id, $start, $end)&#x60;. | [optional] 
**Expansion** | **string** | The OQL body, with &#x60;$variable&#x60; placeholders. | [optional] 
**Description** | **string** |  | [optional] 
**Variables** | **Object** | Variable definitions (a JSON object), when set. | [optional] 
**Returns** | **Object** | Return column schema (JSON), when set. Its presence makes the macro a Page Builder dataset. | [optional] 
**UpdateFrequency** | **Object** | Polling interval configuration (JSON), when set. | [optional] 
**IsDataset** | **bool** | True when the macro has a &#x60;returns&#x60; schema. | [optional] [readonly] 
**Global** | **bool** | True for Oden&#39;s global macros, which have no organization and are shared by all organizations. | [optional] 
**ForgeEnabled** | **bool** |  | [optional] 
**Revision** | **long** | The current revision number; every update increments it. | [optional] [readonly] 
**CreatedAt** | **DateTime** |  | [optional] [readonly] 
**UpdatedAt** | **DateTime** |  | [optional] [readonly] 
**UpdatedBy** | **string** | Username of whoever wrote the current revision, when known. | [optional] [readonly] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

