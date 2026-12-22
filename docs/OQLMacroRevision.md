# Oden.Model.OQLMacroRevision
One historical revision of an OQL macro, as listed by `search_oql_macro_revisions`.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] 
**Revision** | **long** |  | [optional] 
**Name** | **string** |  | [optional] 
**Expansion** | **string** |  | [optional] 
**Description** | **string** |  | [optional] 
**Variables** | **Object** |  | [optional] 
**Returns** | **Object** |  | [optional] 
**UpdateFrequency** | **Object** |  | [optional] 
**Global** | **bool** |  | [optional] 
**ForgeEnabled** | **bool** |  | [optional] 
**ValidFrom** | **DateTime** | When this revision took effect. | [optional] 
**ValidTo** | **DateTime** | When this revision was superseded or the macro deleted; absent on the current revision. | [optional] 
**Deleted** | **bool** | True on the revision that records the macro&#39;s deletion. | [optional] 
**UpdatedBy** | **string** | Username of whoever wrote this revision, when known. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

