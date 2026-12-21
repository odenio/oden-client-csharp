# Oden.Model.SetMetricGroupRequest
A metric group to create (no `id`) or update (with `id`). 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** | The group to update. Omit to create. | [optional] 
**Name** | **string** | Display name. Required on create. | [optional] 
**Description** | **string** |  | [optional] 
**UnitKindOfQuantity** | **string** | What the group measures. A metric can only be mapped into a group whose kind matches the kind of the metric&#39;s unit.  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

