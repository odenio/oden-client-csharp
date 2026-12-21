# Oden.Model.Product
An entity representing a product

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] 
**Name** | **string** |  | [optional] 
**OutputMultiplier** | **long** | How many units of output one production cycle of this product yields (for example, 4 for a four-cavity mold). Used when counting output. Only read by &#x60;product/set&#x60;; ignored by search and delete.  | [optional] 
**Match** | **Match** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

