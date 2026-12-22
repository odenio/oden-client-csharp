# Oden.Model.ScrapYieldSchema
Scrap yield schema represents a factory's scrap/yield data ingestion configuration. The json paths are top-level keys of a scrap/yield record's `raw_data`. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] 
**Factory** | [**Factory**](Factory.md) |  | [optional] 
**ScrapJsonPath** | **string** | Top-level raw_data key holding the scrap amount. | [optional] 
**ScrapConversionFactor** | **double** |  | [optional] 
**ScrapUnit** | [**Unit**](Unit.md) |  | [optional] 
**YieldJsonPath** | **string** | Top-level raw_data key holding the yield amount. | [optional] 
**YieldConversionFactor** | **double** |  | [optional] 
**YieldUnit** | [**Unit**](Unit.md) |  | [optional] 
**ScrapCodeJsonPath** | **string** | Top-level raw_data key holding the scrap code; empty when unused. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

