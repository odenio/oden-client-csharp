# Oden.Model.DeviceTags
The tags one device is streaming, split into those no active metric maps and a count of those it does. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Device** | [**DeviceTagsDevice**](DeviceTagsDevice.md) |  | 
**Factory** | [**Factory**](Factory.md) |  | 
**UnmappedTags** | **List&lt;string&gt;** | Streaming tag names with no active metric mapped to them, sorted. | [readonly] 
**ObservedTagCount** | **int** | Number of tags in the device&#39;s message this hour. | [readonly] 
**MappedTagCount** | **int** | How many of the observed tags are mapped to a metric (&#x60;observed_tag_count&#x60; minus unmapped). | [readonly] 
**HasRecentMessage** | **bool** | False when the device sent no telemetry this hour, in which case the tag lists are empty because nothing was observed, not because everything is mapped.  | [readonly] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

