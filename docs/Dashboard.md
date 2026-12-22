# Oden.Model.Dashboard
A dashboard and, from `get_dashboard`, its OQL modules.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | 
**VersionId** | **Guid** |  | [optional] [readonly] 
**Name** | **string** |  | 
**Description** | **string** |  | [optional] 
**NumColumns** | **int** | Number of layout columns modules are placed in. | 
**Private** | **bool** | A private dashboard is only listed for its creator. | 
**Creator** | **string** | Username of the creator. | [optional] [readonly] 
**OrganizationId** | **Guid** |  | [readonly] 
**Variables** | [**List&lt;DashboardVariable&gt;**](DashboardVariable.md) |  | [optional] 
**Usergroups** | [**List&lt;DashboardUsergroupsInner&gt;**](DashboardUsergroupsInner.md) | Teams the dashboard is shared with. Returned by &#x60;search_dashboards&#x60;, &#x60;create_dashboard&#x60; and &#x60;update_dashboard&#x60;.  | [optional] 
**Modules** | [**List&lt;DashboardModule&gt;**](DashboardModule.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

