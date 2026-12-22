# Oden.Model.SetLineAttributesRequest
Attribute values to set on one line.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Line** | [**Line**](Line.md) |  | 
**Attributes** | [**List&lt;LineAttribute&gt;**](LineAttribute.md) |  | 
**Mode** | **string** | How values already on the line are treated: - &#x60;replace_types&#x60;: replace the line&#39;s values of each mentioned type; keep other types - &#x60;replace_all&#x60;: the sent list becomes the line&#39;s complete set - &#x60;add&#x60;: add the values; remove nothing  | [optional] [default to ModeEnum.LineAttributesSetModeReplaceTypes]

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

