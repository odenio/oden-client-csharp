# Oden.Model.SetDeviceRequest
Create (omit `id`; `factory` and `display_name` required) or update (with `id`; omitted, empty or zero fields are preserved) a device. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] 
**Factory** | [**Factory**](Factory.md) |  | [optional] 
**DisplayName** | **string** |  | [optional] 
**EdgeAddress** | **string** |  | [optional] 
**Port** | **long** |  | [optional] 
**BatchSize** | **long** |  | [optional] 
**CustomerSlug** | **string** | Create only. Defaults to the organization name. | [optional] 
**SiteSlug** | **string** | Create only. Defaults to the factory name. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

