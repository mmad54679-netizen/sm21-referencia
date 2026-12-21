// namespace: Newtonsoft.Json.Converters
// kind: class
// source: dump.cs lines 388506-388543

public class RegexConverter : JsonConverter // TypeDefIndex: 6994
{
	// Methods

	// RVA: 0x1A4802C Offset: 0x1A4802C VA: 0x1A4802C Slot: 4
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

	// RVA: 0x1A48418 Offset: 0x1A48418 VA: 0x1A48418
	private bool HasFlag(RegexOptions options, RegexOptions flag) { }

	// RVA: 0x1A48158 Offset: 0x1A48158 VA: 0x1A48158
	private void WriteBson(BsonWriter writer, Regex regex) { }

	// RVA: 0x1A4826C Offset: 0x1A4826C VA: 0x1A4826C
	private void WriteJson(JsonWriter writer, Regex regex, JsonSerializer serializer) { }

	// RVA: 0x1A48424 Offset: 0x1A48424 VA: 0x1A48424 Slot: 5
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	// RVA: 0x1A48700 Offset: 0x1A48700 VA: 0x1A48700
	private object ReadRegexString(JsonReader reader) { }

	// RVA: 0x1A484EC Offset: 0x1A484EC VA: 0x1A484EC
	private Regex ReadRegexObject(JsonReader reader, JsonSerializer serializer) { }

	// RVA: 0x1A4884C Offset: 0x1A4884C VA: 0x1A4884C Slot: 6
	public override bool CanConvert(Type objectType) { }

	// RVA: 0x1A488D0 Offset: 0x1A488D0 VA: 0x1A488D0
	private bool IsRegex(Type objectType) { }

	// RVA: 0x1A48954 Offset: 0x1A48954 VA: 0x1A48954
	public void .ctor() { }
}

// Namespace: Newtonsoft.Json.Converters
[NullableAttribute] // RVA: 0xE15338 Offset: 0xE15338 VA: 0xE15338
[NullableContextAttribute] // RVA: 0xE15338 Offset: 0xE15338 VA: 0xE15338
