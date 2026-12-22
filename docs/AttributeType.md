# Oden.Model.AttributeType
A line attribute type of your organization: a name plus the values it allows (for example \"Process Type\" with values \"Extrusion\" and \"Molding\"). Wherever a request references an attribute type, identify it by `id` or exact `name`; `id` wins when both are sent. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] 
**Name** | **string** |  | [optional] 
**Values** | **List&lt;string&gt;** | The values the type allows. On &#x60;set_attribute_type&#x60;, the complete new list. | [optional] 
**CreatedAt** | **DateTime** |  | [optional] [readonly] 
**UpdatedAt** | **DateTime?** |  | [optional] [readonly] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

