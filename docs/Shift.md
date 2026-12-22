# Oden.Model.Shift
A shift, a named block of time inside a shift group. In a `set_shift_group` request an entry matches an existing shift of the group by `id`, else by `name`, and a match keeps the fields you omit. A new shift needs `name`, `start_hour` and `length_minutes`. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **int** |  | [optional] 
**Name** | **string** |  | [optional] 
**Description** | **string** |  | [optional] 
**StartHour** | **int** | Hour of day the shift starts, in the factory&#39;s timezone. | [optional] 
**StartMinute** | **int** | Minute of the hour the shift starts. Defaults to 0 for a new shift. | [optional] 
**LengthMinutes** | **int** | Duration of the shift in minutes. | [optional] 
**FirstShift** | **bool** | Whether this is the first shift of the day. At most one per group; defaults to false for a new shift. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

