# Oden.Model.ShiftGroup
A shift group: a factory's set of shifts for the ISO weekdays in `days`, applied to the lines in `lines`. As a `set_shift_group` body, `id` selects the group to update; without `id` the group is found by `name` in `factory`, or created (`name` and `days` required). Omitted fields are kept. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **int** |  | [optional] 
**Name** | **string** |  | [optional] 
**Description** | **string** |  | [optional] 
**Factory** | [**Factory**](Factory.md) |  | [optional] 
**Days** | **List&lt;int&gt;** | ISO weekdays, 1 &#x3D; Monday through 7 &#x3D; Sunday. At least one. | [optional] 
**Lines** | [**List&lt;Line&gt;**](Line.md) | Lines of the group&#39;s factory the group applies to, each by &#x60;id&#x60; or &#x60;name&#x60;. On set, replaces the group&#39;s current lines.  | [optional] 
**Primary** | **bool** | Whether this is the primary shift group of its lines. Defaults to false on create. | [optional] 
**Timezone** | **string** | The factory&#39;s timezone, in which shift times are expressed. | [optional] [readonly] 
**Shifts** | [**List&lt;Shift&gt;**](Shift.md) | The group&#39;s shifts, ordered by id. On set, the complete list; existing shifts not listed are deleted.  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

