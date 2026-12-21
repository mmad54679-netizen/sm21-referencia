// namespace: Newtonsoft.Json
// kind: class
// source: dump.cs lines 376829-376869

public class JsonSerializationException : JsonException // TypeDefIndex: 6760
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE15C04 Offset: 0xE15C04 VA: 0xE15C04
	private readonly int <LineNumber>k__BackingField; // 0x88
	[CompilerGeneratedAttribute] // RVA: 0xE15C14 Offset: 0xE15C14 VA: 0xE15C14
	private readonly int <LinePosition>k__BackingField; // 0x8C
	[NullableAttribute] // RVA: 0xE15C24 Offset: 0xE15C24 VA: 0xE15C24
	[CompilerGeneratedAttribute] // RVA: 0xE15C24 Offset: 0xE15C24 VA: 0xE15C24
	private readonly string <Path>k__BackingField; // 0x90

	// Methods

	// RVA: 0x1A5A190 Offset: 0x1A5A190 VA: 0x1A5A190
	public void .ctor() { }

	// RVA: 0x1A42AA4 Offset: 0x1A42AA4 VA: 0x1A42AA4
	public void .ctor(string message) { }

	// RVA: 0x1A5A194 Offset: 0x1A5A194 VA: 0x1A5A194
	public void .ctor(string message, Exception innerException) { }

	// RVA: 0x1A5A198 Offset: 0x1A5A198 VA: 0x1A5A198
	public void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1A5A19C Offset: 0x1A5A19C VA: 0x1A5A19C
	public void .ctor(string message, string path, int lineNumber, int linePosition, Exception innerException) { }

	// RVA: 0x1A42E9C Offset: 0x1A42E9C VA: 0x1A42E9C
	internal static JsonSerializationException Create(JsonReader reader, string message) { }

	// RVA: 0x1A5A1DC Offset: 0x1A5A1DC VA: 0x1A5A1DC
	internal static JsonSerializationException Create(JsonReader reader, string message, Exception ex) { }

	// RVA: 0x1A5A268 Offset: 0x1A5A268 VA: 0x1A5A268
	internal static JsonSerializationException Create(IJsonLineInfo lineInfo, string path, string message, Exception ex) { }
}

// Namespace: Newtonsoft.Json
[NullableAttribute] // RVA: 0xE13034 Offset: 0xE13034 VA: 0xE13034
[NullableContextAttribute] // RVA: 0xE13034 Offset: 0xE13034 VA: 0xE13034
