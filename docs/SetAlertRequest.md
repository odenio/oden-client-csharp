# Oden.Model.SetAlertRequest
Create (omit `id`) or update (with `id`; omitted fields are kept) a threshold alert. `lines` and `subscriptions` only add. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] 
**Kind** | **AlertKind** |  | [optional] 
**Name** | **string** |  | [optional] 
**Description** | **string** |  | [optional] 
**Active** | **bool** |  | [optional] [default to true]
**Category** | [**StateCategory**](StateCategory.md) |  | [optional] 
**ReasonName** | **string** | State-duration alerts only. Narrows the alert to one state reason; \&quot;\&quot; clears it. | [optional] 
**MetricGroup** | [**MetricGroup**](MetricGroup.md) |  | [optional] 
**Bound** | **AlertBound** |  | [optional] 
**Scale** | **double** |  | [optional] [default to 1D]
**Offset** | **double** |  | [optional] [default to 0D]
**DurationSeconds** | **int** |  | [optional] 
**Lines** | [**List&lt;Line&gt;**](Line.md) |  | [optional] 
**Subscriptions** | [**SetAlertRequestSubscriptions**](SetAlertRequestSubscriptions.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

