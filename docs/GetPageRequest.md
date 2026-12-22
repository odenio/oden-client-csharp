# Oden.Model.GetPageRequest
Identify the page by `id` or `url_slug`; optionally pick a revision.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] 
**UrlSlug** | **string** |  | [optional] 
**Revision** | **long** | A specific revision from the page&#39;s history. | [optional] 
**Draft** | **bool** | Return the most recently written revision instead of the active one. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

