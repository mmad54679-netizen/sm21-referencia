// namespace: Newtonsoft.Json
// kind: class
// source: dump.cs lines 376788-376821

public class JsonReaderException : JsonException // TypeDefIndex: 6758
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE15BA8 Offset: 0xE15BA8 VA: 0xE15BA8
	private readonly int <LineNumber>k__BackingField; // 0x88
	[CompilerGeneratedAttribute] // RVA: 0xE15BB8 Offset: 0xE15BB8 VA: 0xE15BB8
	private readonly int <LinePosition>k__BackingField; // 0x8C
	[CompilerGeneratedAttribute] // RVA: 0xE15BC8 Offset: 0xE15BC8 VA: 0xE15BC8
	[NullableAttribute] // RVA: 0xE15BC8 Offset: 0xE15BC8 VA: 0xE15BC8
	private readonly string <Path>k__BackingField; // 0x90

	// Methods

	// RVA: 0x1A59F40 Offset: 0x1A59F40 VA: 0x1A59F40
	public void .ctor() { }

	// RVA: 0x1A59F44 Offset: 0x1A59F44 VA: 0x1A59F44
	public void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1A59F48 Offset: 0x1A59F48 VA: 0x1A59F48
	public void .ctor(string message, string path, int lineNumber, int linePosition, Exception innerException) { }

	// RVA: 0x1A56D50 Offset: 0x1A56D50 VA: 0x1A56D50
	internal static JsonReaderException Create(JsonReader reader, string message) { }

	// RVA: 0x1A57224 Offset: 0x1A57224 VA: 0x1A57224
	internal static JsonReaderException Create(JsonReader reader, string message, Exception ex) { }

	// RVA: 0x1A59F88 Offset: 0x1A59F88 VA: 0x1A59F88
	internal static JsonReaderException Create(IJsonLineInfo lineInfo, string path, string message, Exception ex) { }
}

// Namespace: Newtonsoft.Json
[AttributeUsageAttribute] // RVA: 0xE12FC0 Offset: 0xE12FC0 VA: 0xE12FC0
