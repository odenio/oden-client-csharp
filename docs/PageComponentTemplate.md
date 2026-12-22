# Oden.Model.PageComponentTemplate
A reusable component subtree. Create by omitting `id` (`name` and `config` required); update with `id`, where omitted fields are preserved. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] 
**Name** | **string** |  | [optional] 
**Description** | **string** |  | [optional] 
**Global** | **bool** | True for Oden&#39;s templates shared with every organization. Set on create (Oden admins only); cannot be changed on update. | [optional] 
**Config** | **Object** | The template body, a JSON object, normally &#x60;{\&quot;root_id\&quot;, \&quot;components\&quot;}&#x60;. | [optional] 
**Revision** | **long** |  | [optional] [readonly] 
**UpdatedAt** | **DateTime** |  | [optional] [readonly] 
**UpdatedBy** | **string** |  | [optional] [readonly] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

