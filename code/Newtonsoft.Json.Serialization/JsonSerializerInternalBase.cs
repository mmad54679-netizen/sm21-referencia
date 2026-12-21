// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 384098-384137

internal abstract class JsonSerializerInternalBase // TypeDefIndex: 6909
{
	// Fields
	[NullableAttribute] // RVA: 0xE18850 Offset: 0xE18850 VA: 0xE18850
	private ErrorContext _currentErrorContext; // 0x10
	[NullableAttribute] // RVA: 0xE18864 Offset: 0xE18864 VA: 0xE18864
	private BidirectionalDictionary<string, object> _mappings; // 0x18
	internal readonly JsonSerializer Serializer; // 0x20
	[NullableAttribute] // RVA: 0xE188D8 Offset: 0xE188D8 VA: 0xE188D8
	internal readonly ITraceWriter TraceWriter; // 0x28
	[NullableAttribute] // RVA: 0xE188EC Offset: 0xE188EC VA: 0xE188EC
	protected JsonSerializerProxy InternalSerializer; // 0x30

	// Properties
	internal BidirectionalDictionary<string, object> DefaultReferenceMappings { get; }

	// Methods

	// RVA: 0x1E2DB14 Offset: 0x1E2DB14 VA: 0x1E2DB14
	protected void .ctor(JsonSerializer serializer) { }

	// RVA: 0x1E2DBA4 Offset: 0x1E2DBA4 VA: 0x1E2DBA4
	internal BidirectionalDictionary<string, object> get_DefaultReferenceMappings() { }

	// RVA: 0x1E2DC7C Offset: 0x1E2DC7C VA: 0x1E2DC7C
	protected NullValueHandling ResolvedNullValueHandling(JsonObjectContract containerContract, JsonProperty property) { }

	// RVA: 0x1E2DCFC Offset: 0x1E2DCFC VA: 0x1E2DCFC
	private ErrorContext GetErrorContext(object currentObject, object member, string path, Exception error) { }

	// RVA: 0x1E2DDE8 Offset: 0x1E2DDE8 VA: 0x1E2DDE8
	protected void ClearErrorContext() { }

	[NullableContextAttribute] // RVA: 0xE1BFBC Offset: 0xE1BFBC VA: 0xE1BFBC
	// RVA: 0x1E2DE70 Offset: 0x1E2DE70 VA: 0x1E2DE70
	protected bool IsErrorHandled(object currentObject, JsonContract contract, object keyValue, IJsonLineInfo lineInfo, string path, Exception ex) { }
}

// Namespace: 
[NullableAttribute] // RVA: 0xE143D8 Offset: 0xE143D8 VA: 0xE143D8
