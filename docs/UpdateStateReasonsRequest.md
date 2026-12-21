# Oden.Model.UpdateStateReasonsRequest
Change the existing reason `name` under `category` on every line in `lines`. At least one of `new_name` and `active` is required. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Lines** | [**List&lt;Line&gt;**](Line.md) |  | 
**Category** | [**StateCategory**](StateCategory.md) |  | 
**Name** | **string** | The reason&#39;s current name. | 
**NewName** | **string** | Rename the reason to this. | [optional] 
**Active** | **bool** | Activate (true) or deactivate (false) the reason. Omit to keep each line&#39;s current value. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

