# Oden.Model.PageComponent
One node of a page's component tree.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | 
**ParentId** | **Guid?** | The parent component; null for a root. | [optional] 
**Type** | **string** | Component type, e.g. &#x60;grid&#x60;, &#x60;gridTile&#x60;, &#x60;value&#x60;, &#x60;lineChart&#x60;, &#x60;bar&#x60;, &#x60;sidebar&#x60;, &#x60;alarms&#x60;, &#x60;text&#x60;, &#x60;collection&#x60;, &#x60;button&#x60;. | 
**Parameters** | **Object** | The component&#39;s settings (a JSON object). Datasets are bound with &#x60;dataset.datasetId&#x60; (an OQL macro id). | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

