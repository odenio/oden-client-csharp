# Oden.Model.SetPageRequest
Create (omit `id`; `name` and `url_slug` required) or save a new revision (with `id`) of a page. On update, omitted fields are preserved, but `components`, when sent, replaces the whole component tree. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] 
**Name** | **string** |  | [optional] 
**Description** | **string** | Send an empty string to clear. | [optional] 
**UrlSlug** | **string** | The page&#39;s URL path segment, unique within your organization. | [optional] 
**Enabled** | **bool** |  | [optional] [default to true]
**Labels** | [**List&lt;SetPageRequestLabelsInner&gt;**](SetPageRequestLabelsInner.md) | Replaces the page&#39;s labels. Send an empty list to clear. | [optional] 
**Variables** | **Object** | Page variables (a JSON object). Replaces the current value. | [optional] 
**Config** | **Object** | Page-level settings (a JSON object). Replaces the current value. | [optional] 
**Components** | [**List&lt;SetPageRequestComponentsInner&gt;**](SetPageRequestComponentsInner.md) | The whole component tree. Omit to keep the current tree. | [optional] 
**AsDraft** | **bool** | Save as an unpublished draft (update only). | [optional] [default to false]
**ExpectedRevision** | **long** | Refuse the write with 409 unless the page&#39;s latest revision is this number (update only). | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

