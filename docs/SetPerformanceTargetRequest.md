# Oden.Model.SetPerformanceTargetRequest
A target for a product on a line's performance metric group. The metric group is found from the line, so it is not part of the input. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Line** | [**Line**](Line.md) |  | 
**Product** | [**Product**](Product.md) |  | 
**TargetValue** | **double** | The target rate. Required; a request without it is rejected with 400. | [optional] 
**Lsl** | **double** | Lower specification limit. Defaults to 90% of &#x60;target_value&#x60;. | [optional] 
**Usl** | **double** | Upper specification limit. Defaults to 110% of &#x60;target_value&#x60;. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

