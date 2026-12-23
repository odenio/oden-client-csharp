# Oden.Model.User
A user of an organization.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | 
**Username** | **string** |  | 
**Type** | **UserType** |  | 
**OrgAdmin** | **bool** | Whether the user is an organization admin. | 
**Teams** | [**List&lt;UserTeam&gt;**](UserTeam.md) | The teams the user is in. Not returned when creating a user. | [optional] 
**Factory** | [**Factory**](Factory.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

