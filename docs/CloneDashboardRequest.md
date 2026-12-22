# Oden.Model.CloneDashboardRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**SourceDashboardId** | **Guid** |  | 
**Name** | **string** |  | 
**Description** | **string** | Copied from the source when omitted. | [optional] 
**Private** | **bool** |  | [optional] [default to false]
**NumColumns** | **int** | Copied from the source when omitted. | [optional] 
**Variables** | [**List&lt;DashboardVariable&gt;**](DashboardVariable.md) | Copied from the source when omitted. | [optional] 
**UsergroupIds** | **List&lt;Guid&gt;** | User groups (teams) of your organization to attach. | [optional] 
**ModuleNameReplacements** | **Dictionary&lt;string, string&gt;** | New module names keyed by the exact source module name. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

