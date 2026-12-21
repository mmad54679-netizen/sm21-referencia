// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 384068-384097

public class JsonPropertyCollection : KeyedCollection<string, JsonProperty> // TypeDefIndex: 6908
{
	// Fields
	private readonly Type _type; // 0x38
	private readonly List<JsonProperty> _list; // 0x40

	// Methods

	// RVA: 0x1E2BE18 Offset: 0x1E2BE18 VA: 0x1E2BE18
	public void .ctor(Type type) { }

	// RVA: 0x1E2D634 Offset: 0x1E2D634 VA: 0x1E2D634 Slot: 38
	protected override string GetKeyForItem(JsonProperty item) { }

	// RVA: 0x1E2D64C Offset: 0x1E2D64C VA: 0x1E2D64C
	public void AddProperty(JsonProperty property) { }

	// RVA: 0x1E2D904 Offset: 0x1E2D904 VA: 0x1E2D904
	public JsonProperty GetClosestMatchProperty(string propertyName) { }

	// RVA: 0x1E2DA34 Offset: 0x1E2DA34 VA: 0x1E2DA34
	private bool TryGetValue(string key, out JsonProperty item) { }

	// RVA: 0x1E2D948 Offset: 0x1E2D948 VA: 0x1E2D948
	public JsonProperty GetProperty(string propertyName, StringComparison comparisonType) { }
}

// Namespace: Newtonsoft.Json.Serialization
[NullableContextAttribute] // RVA: 0xE14398 Offset: 0xE14398 VA: 0xE14398
[NullableAttribute] // RVA: 0xE14398 Offset: 0xE14398 VA: 0xE14398
