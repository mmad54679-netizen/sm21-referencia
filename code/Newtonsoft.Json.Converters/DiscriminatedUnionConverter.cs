// namespace: Newtonsoft.Json.Converters
// kind: class
// source: dump.cs lines 388311-388342

public class DiscriminatedUnionConverter : JsonConverter // TypeDefIndex: 6986
{
	// Fields
	private static readonly ThreadSafeStore<Type, DiscriminatedUnionConverter.Union> UnionCache; // 0x0
	private static readonly ThreadSafeStore<Type, Type> UnionTypeLookupCache; // 0x8

	// Methods

	// RVA: 0x1A44D58 Offset: 0x1A44D58 VA: 0x1A44D58
	private static Type CreateUnionTypeLookup(Type t) { }

	// RVA: 0x1A44F68 Offset: 0x1A44F68 VA: 0x1A44F68
	private static DiscriminatedUnionConverter.Union CreateUnion(Type t) { }

	// RVA: 0x1A4578C Offset: 0x1A4578C VA: 0x1A4578C Slot: 4
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

	// RVA: 0x1A45BE0 Offset: 0x1A45BE0 VA: 0x1A45BE0 Slot: 5
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	// RVA: 0x1A461E0 Offset: 0x1A461E0 VA: 0x1A461E0 Slot: 6
	public override bool CanConvert(Type objectType) { }

	// RVA: 0x1A46470 Offset: 0x1A46470 VA: 0x1A46470
	public void .ctor() { }

	// RVA: 0x1A46478 Offset: 0x1A46478 VA: 0x1A46478
	private static void .cctor() { }
}

// Namespace: 
[NullableAttribute] // RVA: 0xE151F0 Offset: 0xE151F0 VA: 0xE151F0
