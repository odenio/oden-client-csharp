# Oden.Model.RestorePageRevisionRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | 
**Revision** | **long** | The revision whose content to restore. | 
**AsDraft** | **bool** | Save the restored content as an unpublished draft. | [optional] [default to false]
**ExpectedRevision** | **long** | Refuse the write with 409 unless the page&#39;s latest revision is this number. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

