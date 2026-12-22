# Oden.Model.Alert
A threshold alert and its subscribers.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] 
**Kind** | **AlertKind** |  | [optional] 
**Name** | **string** |  | [optional] 
**Description** | **string** |  | [optional] 
**Active** | **bool** | False when the alert is disabled and does not fire. | [optional] 
**Category** | [**StateCategory**](StateCategory.md) |  | [optional] 
**ReasonName** | **string** | State-duration alerts only. The state reason the alert is narrowed to, if any. | [optional] 
**MetricGroup** | [**MetricGroup**](MetricGroup.md) |  | [optional] 
**Bound** | **AlertBound** |  | [optional] 
**Scale** | **double** | Target alerts only. Multiplies the target limit. | [optional] 
**Offset** | **double** | Target alerts only. Added to the scaled target limit. | [optional] 
**DurationSeconds** | **int** | How long the condition must hold before the alert fires. | [optional] 
**Lines** | [**List&lt;Line&gt;**](Line.md) | The lines the alert watches. Omitted for state-duration alerts, except in the response that creates one, because the platform cannot list their lines yet.  | [optional] 
**Subscriptions** | [**List&lt;AlertSubscription&gt;**](AlertSubscription.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

