# Oden.Model.MetricGroupLabel
One label on a metric group.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** | What a metric group means for a line. The common ones: &#x60;PERFORMANCE&#x60; (line speed), &#x60;PRODUCTION&#x60; (output count), &#x60;QUALITY&#x60;, &#x60;CYCLE_TIME&#x60;, &#x60;UPTIME&#x60;, &#x60;PROCESS&#x60; (a process variable), &#x60;SET_POINT&#x60;, &#x60;CONTROLLABLE&#x60;, &#x60;MATERIAL&#x60;, &#x60;COST&#x60;.  | 
**Priority** | **int** | Lower wins when several of a line&#39;s groups carry the label. Required for COST, COST_TARGET, CYCLE_TIME, MATERIAL, PERFORMANCE, PRODUCTION and QUALITY.  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

