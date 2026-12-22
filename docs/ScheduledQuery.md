# Oden.Model.ScheduledQuery
A scheduled OQL query (Turbine query, detector) and its configuration. As a `set` body: omit `id` to create, include it to update (omitted fields are preserved); send at most one of `query` and `macro_id`. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** |  | [optional] 
**Label** | **string** |  | [optional] 
**Enabled** | **bool** |  | [optional] 
**TaskType** | **string** | What a scheduled query does with its result: - &#x60;create_custom_interval&#x60;: starts and ends custom intervals as lines breach - &#x60;create_run_interval&#x60;: starts and ends runs - &#x60;create_custom_interval_bulk&#x60;: writes every returned row as an interval  | [optional] 
**Schedule** | **string** | Run cadence as a duration, e.g. &#x60;60s&#x60;. | [optional] 
**Query** | **string** | Inline OQL. Null when the scheduled query runs a macro. | [optional] 
**MacroId** | **Guid?** | The OQL macro run instead of &#x60;query&#x60;. Null when &#x60;query&#x60; is set. | [optional] 
**Variables** | **Dictionary&lt;string, string&gt;** | Static &#x60;$name&#x60; substitutions applied before execution. | [optional] 
**DefaultValue** | **string** |  | [optional] 
**IntervalType** | [**IntervalType**](IntervalType.md) |  | [optional] 
**Created** | **DateTime** |  | [optional] [readonly] 
**Updated** | **DateTime** |  | [optional] [readonly] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

