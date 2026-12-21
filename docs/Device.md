# Oden.Model.Device
A device: the data source in a factory that machines read tags from. When referenced from another entity, identify it by `id` or by `display_name`. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] 
**DisplayName** | **string** |  | [optional] 
**Factory** | [**Factory**](Factory.md) |  | [optional] 
**EdgeAddress** | **string** |  | [optional] 
**Port** | **long** |  | [optional] 
**BatchSize** | **long** |  | [optional] 
**CustomerSlug** | **string** |  | [optional] [readonly] 
**SiteSlug** | **string** |  | [optional] [readonly] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

