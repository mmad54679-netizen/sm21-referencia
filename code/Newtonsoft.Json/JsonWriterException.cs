// namespace: Newtonsoft.Json
// kind: class
// source: dump.cs lines 378222-378247

public class JsonWriterException : JsonException // TypeDefIndex: 6769
{
	// Fields
	[NullableAttribute] // RVA: 0xE15F80 Offset: 0xE15F80 VA: 0xE15F80
	[CompilerGeneratedAttribute] // RVA: 0xE15F80 Offset: 0xE15F80 VA: 0xE15F80
	private readonly string <Path>k__BackingField; // 0x88

	// Methods

	// RVA: 0x1CB3B68 Offset: 0x1CB3B68 VA: 0x1CB3B68
	public void .ctor() { }

	// RVA: 0x1CB3B70 Offset: 0x1CB3B70 VA: 0x1CB3B70
	public void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1CB3B78 Offset: 0x1CB3B78 VA: 0x1CB3B78
	public void .ctor(string message, string path, Exception innerException) { }

	// RVA: 0x1CADBA8 Offset: 0x1CADBA8 VA: 0x1CADBA8
	internal static JsonWriterException Create(JsonWriter writer, string message, Exception ex) { }

	// RVA: 0x1CB3BA8 Offset: 0x1CB3BA8 VA: 0x1CB3BA8
	internal static JsonWriterException Create(string path, string message, Exception ex) { }
}

// Namespace: Newtonsoft.Json
