// namespace: Newtonsoft.Json.Converters
// kind: class
// source: dump.cs lines 388213-388244

public class BinaryConverter : JsonConverter // TypeDefIndex: 6982
{
	// Fields
	[NullableAttribute] // RVA: 0xE1A118 Offset: 0xE1A118 VA: 0xE1A118
	private static ReflectionObject _reflectionObject; // 0x0

	// Methods

	// RVA: 0x1A426F0 Offset: 0x1A426F0 VA: 0x1A426F0 Slot: 4
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

	// RVA: 0x1A42754 Offset: 0x1A42754 VA: 0x1A42754
	private byte[] GetByteArray(object value) { }

	// RVA: 0x1A42918 Offset: 0x1A42918 VA: 0x1A42918
	private static void EnsureReflectionObject(Type t) { }

	// RVA: 0x1A42AA8 Offset: 0x1A42AA8 VA: 0x1A42AA8 Slot: 5
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	// RVA: 0x1A42EA4 Offset: 0x1A42EA4 VA: 0x1A42EA4
	private byte[] ReadByteArray(JsonReader reader) { }

	// RVA: 0x1A430C4 Offset: 0x1A430C4 VA: 0x1A430C4 Slot: 6
	public override bool CanConvert(Type objectType) { }

	// RVA: 0x1A431DC Offset: 0x1A431DC VA: 0x1A431DC
	public void .ctor() { }
}

// Namespace: Newtonsoft.Json.Converters
[ObsoleteAttribute] // RVA: 0xE150F8 Offset: 0xE150F8 VA: 0xE150F8
