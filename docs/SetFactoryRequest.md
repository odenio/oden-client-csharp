# Oden.Model.SetFactoryRequest
Create (omit `id`; `name` and `timezone` required; Oden admins only) or update (with `id`; omitted fields are preserved) a factory. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] 
**OrganizationId** | **Guid** | Create only, Oden admins: the organization to create the factory in. Defaults to your own. On update it must match the factory&#39;s organization.  | [optional] 
**Name** | **string** |  | [optional] 
**SecondaryName** | **string** |  | [optional] 
**Timezone** | **string** | IANA time zone, e.g. America/New_York | [optional] 
**Visible** | **bool** |  | [optional] [default to true]

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

