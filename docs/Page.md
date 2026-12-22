# Oden.Model.Page
A Page Builder page, as one revision. Searches return metadata only (no `variables`, `config` or `components`). 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] [readonly] 
**Name** | **string** |  | [optional] 
**Description** | **string** |  | [optional] 
**UrlSlug** | **string** |  | [optional] 
**Enabled** | **bool** |  | [optional] 
**Labels** | [**List&lt;SetPageRequestLabelsInner&gt;**](SetPageRequestLabelsInner.md) |  | [optional] 
**Revision** | **long** |  | [optional] [readonly] 
**Status** | **PageRevisionStatus** |  | [optional] 
**UpdatedAt** | **DateTime** | When this revision was written. | [optional] [readonly] 
**UpdatedBy** | **string** | Username of whoever wrote this revision. | [optional] [readonly] 
**Variables** | **Object** | Page variables (a JSON object), e.g. the line a page is scoped to. Null when unset. | [optional] 
**Config** | **Object** | Page-level settings (a JSON object), e.g. &#x60;{\&quot;canvas\&quot;:{\&quot;width\&quot;:1920,\&quot;height\&quot;:1080,\&quot;fontBase\&quot;:16}}&#x60;. Null when unset. | [optional] 
**Components** | [**List&lt;PageComponent&gt;**](PageComponent.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

