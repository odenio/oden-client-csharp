# Oden.Model.SetActionSchemaRequest
Create (omit `id`; `name` required) or update (with `id`; omitted or null fields are preserved) an action schema. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** | The schema to update. Omit to create. | [optional] 
**Name** | **string** | Schema name, unique within your organization. Required on create. | [optional] 
**Inputs** | **Dictionary&lt;string, Object&gt;** | Input declarations: key -&gt; &#x60;{\&quot;type\&quot;: \&quot;string\&quot; | \&quot;number\&quot; | \&quot;options\&quot;, \&quot;required\&quot;: &lt;bool&gt;}&#x60;.  | [optional] 
**FormSchema** | **Dictionary&lt;string, Object&gt;** | JSON Schema (draft-07) for the operator form. | [optional] 
**UiSchema** | **Dictionary&lt;string, Object&gt;** | react-jsonschema-form UI schema. | [optional] 
**WriteTemplate** | **Dictionary&lt;string, Object&gt;** | What a submission writes, e.g. &#x60;{\&quot;Reason\&quot;: \&quot;{{formData.reason}}\&quot;, \&quot;At\&quot;: \&quot;{{now}}\&quot;}&#x60;. &#x60;{}&#x60; is spread mode.  | [optional] 
**ExpectedRevision** | **long** | Update only: the revision you last read. The update is a 409 if the schema has changed since.  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

