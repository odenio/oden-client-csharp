# Oden.Model.SearchScheduledQueryTasksRequest
Filters for a scheduled query task search.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ScheduledQuery** | [**SearchUnmappedTagsRequestDevicesInner**](SearchUnmappedTagsRequestDevicesInner.md) |  | [optional] 
**Start** | **DateTime** |  | 
**End** | **DateTime** | Exclusive; at most 24 hours after &#x60;start&#x60;. | 
**Status** | [**List&lt;ScheduledQueryTaskStatus&gt;**](ScheduledQueryTaskStatus.md) | Defaults to &#x60;[failed]&#x60;. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

