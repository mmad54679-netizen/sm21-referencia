// namespace: (global)
// kind: enum
// source: dump.cs lines 378202-378221

internal enum JsonWriter.State // TypeDefIndex: 6768
{
	// Fields
	public int value__; // 0x0
	public const JsonWriter.State Start = 0;
	public const JsonWriter.State Property = 1;
	public const JsonWriter.State ObjectStart = 2;
	public const JsonWriter.State Object = 3;
	public const JsonWriter.State ArrayStart = 4;
	public const JsonWriter.State Array = 5;
	public const JsonWriter.State ConstructorStart = 6;
	public const JsonWriter.State Constructor = 7;
	public const JsonWriter.State Closed = 8;
	public const JsonWriter.State Error = 9;
}

// Namespace: Newtonsoft.Json
[NullableContextAttribute] // RVA: 0xE13188 Offset: 0xE13188 VA: 0xE13188
[NullableAttribute] // RVA: 0xE13188 Offset: 0xE13188 VA: 0xE13188
[Serializable]
