// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 384411-384553

internal class JsonSerializerInternalWriter : JsonSerializerInternalBase // TypeDefIndex: 6916
{
	// Fields
	[NullableAttribute] // RVA: 0xE189E8 Offset: 0xE189E8 VA: 0xE189E8
	private Type _rootType; // 0x38
	private int _rootLevel; // 0x40
	private readonly List<object> _serializeStack; // 0x48

	// Methods

	// RVA: 0x1E39904 Offset: 0x1E39904 VA: 0x1E39904
	public void .ctor(JsonSerializer serializer) { }

	[NullableContextAttribute] // RVA: 0xE1C174 Offset: 0xE1C174 VA: 0xE1C174
	// RVA: 0x1E39980 Offset: 0x1E39980 VA: 0x1E39980
	public void Serialize(JsonWriter jsonWriter, object value, Type objectType) { }

	// RVA: 0x1E3A62C Offset: 0x1E3A62C VA: 0x1E3A62C
	private JsonSerializerProxy GetInternalSerializer() { }

	[NullableContextAttribute] // RVA: 0xE1C188 Offset: 0xE1C188 VA: 0xE1C188
	// RVA: 0x1E39BD0 Offset: 0x1E39BD0 VA: 0x1E39BD0
	private JsonContract GetContractSafe(object value) { }

	// RVA: 0x1E3A71C Offset: 0x1E3A71C VA: 0x1E3A71C
	private JsonContract GetContract(object value) { }

	// RVA: 0x1E3A7F8 Offset: 0x1E3A7F8 VA: 0x1E3A7F8
	private void SerializePrimitive(JsonWriter writer, object value, JsonPrimitiveContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerProperty) { }

	[NullableContextAttribute] // RVA: 0xE1C19C Offset: 0xE1C19C VA: 0xE1C19C
	// RVA: 0x1E39FEC Offset: 0x1E39FEC VA: 0x1E39FEC
	private void SerializeValue(JsonWriter writer, object value, JsonContract valueContract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerProperty) { }

	[NullableContextAttribute] // RVA: 0xE1C1B0 Offset: 0xE1C1B0 VA: 0xE1C1B0
	// RVA: 0x1E3D3C4 Offset: 0x1E3D3C4 VA: 0x1E3D3C4
	private Nullable<bool> ResolveIsReference(JsonContract contract, JsonProperty property, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	[NullableContextAttribute] // RVA: 0xE1C1C4 Offset: 0xE1C1C4 VA: 0xE1C1C4
	// RVA: 0x1E39BE0 Offset: 0x1E39BE0 VA: 0x1E39BE0
	private bool ShouldWriteReference(object value, JsonProperty property, JsonContract valueContract, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	[NullableContextAttribute] // RVA: 0xE1C1D8 Offset: 0xE1C1D8 VA: 0xE1C1D8
	// RVA: 0x1E3D484 Offset: 0x1E3D484 VA: 0x1E3D484
	private bool ShouldWriteProperty(object memberValue, JsonObjectContract containerContract, JsonProperty property) { }

	[NullableContextAttribute] // RVA: 0xE1C1EC Offset: 0xE1C1EC VA: 0xE1C1EC
	// RVA: 0x1E3D568 Offset: 0x1E3D568 VA: 0x1E3D568
	private bool CheckForCircularReference(JsonWriter writer, object value, JsonProperty property, JsonContract contract, JsonContainerContract containerContract, JsonProperty containerProperty) { }

	// RVA: 0x1E39D70 Offset: 0x1E39D70 VA: 0x1E39D70
	private void WriteReference(JsonWriter writer, object value) { }

	// RVA: 0x1E3DAA4 Offset: 0x1E3DAA4 VA: 0x1E3DAA4
	private string GetReference(JsonWriter writer, object value) { }

	// RVA: 0x1E3DCA4 Offset: 0x1E3DCA4 VA: 0x1E3DCA4
	internal static bool TryConvertToString(object value, Type type, out string s) { }

	// RVA: 0x1E3C128 Offset: 0x1E3C128 VA: 0x1E3C128
	private void SerializeString(JsonWriter writer, object value, JsonStringContract contract) { }

	// RVA: 0x1E3DF70 Offset: 0x1E3DF70 VA: 0x1E3DF70
	private void OnSerializing(JsonWriter writer, JsonContract contract, object value) { }

	// RVA: 0x1E3E180 Offset: 0x1E3E180 VA: 0x1E3E180
	private void OnSerialized(JsonWriter writer, JsonContract contract, object value) { }

	// RVA: 0x1E3B2E0 Offset: 0x1E3B2E0 VA: 0x1E3B2E0
	private void SerializeObject(JsonWriter writer, object value, JsonObjectContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	// RVA: 0x1E3E4CC Offset: 0x1E3E4CC VA: 0x1E3E4CC
	private bool CalculatePropertyValues(JsonWriter writer, object value, JsonContainerContract contract, JsonProperty member, JsonProperty property, out JsonContract memberContract, out object memberValue) { }

	// RVA: 0x1E3E390 Offset: 0x1E3E390 VA: 0x1E3E390
	private void WriteObjectStart(JsonWriter writer, object value, JsonContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	// RVA: 0x1E3F278 Offset: 0x1E3F278 VA: 0x1E3F278
	private bool HasCreatorParameter(JsonContainerContract contract, JsonProperty property) { }

	// RVA: 0x1E3F338 Offset: 0x1E3F338 VA: 0x1E3F338
	private void WriteReferenceIdProperty(JsonWriter writer, Type type, object value) { }

	// RVA: 0x1E3AB94 Offset: 0x1E3AB94 VA: 0x1E3AB94
	private void WriteTypeProperty(JsonWriter writer, Type type) { }

	// RVA: 0x1E3D55C Offset: 0x1E3D55C VA: 0x1E3D55C
	private bool HasFlag(DefaultValueHandling value, DefaultValueHandling flag) { }

	// RVA: 0x1E3D478 Offset: 0x1E3D478 VA: 0x1E3D478
	private bool HasFlag(PreserveReferencesHandling value, PreserveReferencesHandling flag) { }

	// RVA: 0x1E3F57C Offset: 0x1E3F57C VA: 0x1E3F57C
	private bool HasFlag(TypeNameHandling value, TypeNameHandling flag) { }

	// RVA: 0x1E3AE08 Offset: 0x1E3AE08 VA: 0x1E3AE08
	private void SerializeConvertable(JsonWriter writer, JsonConverter converter, object value, JsonContract contract, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	// RVA: 0x1E3B900 Offset: 0x1E3B900 VA: 0x1E3B900
	private void SerializeList(JsonWriter writer, IEnumerable values, JsonArrayContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	// RVA: 0x1E3BF58 Offset: 0x1E3BF58 VA: 0x1E3BF58
	private void SerializeMultidimensionalArray(JsonWriter writer, Array values, JsonArrayContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	// RVA: 0x1E3F80C Offset: 0x1E3F80C VA: 0x1E3F80C
	private void SerializeMultidimensionalArray(JsonWriter writer, Array values, JsonArrayContract contract, JsonProperty member, int initialDepth, int[] indices) { }

	// RVA: 0x1E3F588 Offset: 0x1E3F588 VA: 0x1E3F588
	private bool WriteStartArray(JsonWriter writer, object values, JsonArrayContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerProperty) { }

	// RVA: 0x1E3CFCC Offset: 0x1E3CFCC VA: 0x1E3CFCC
	private void SerializeISerializable(JsonWriter writer, ISerializable value, JsonISerializableContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	// RVA: 0x1E3C944 Offset: 0x1E3C944 VA: 0x1E3C944
	private void SerializeDynamic(JsonWriter writer, IDynamicMetaObjectProvider value, JsonDynamicContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	[NullableContextAttribute] // RVA: 0xE1C200 Offset: 0xE1C200 VA: 0xE1C200
	// RVA: 0x1E3FB98 Offset: 0x1E3FB98 VA: 0x1E3FB98
	private bool ShouldWriteDynamicProperty(object memberValue) { }

	[NullableContextAttribute] // RVA: 0xE1C214 Offset: 0xE1C214 VA: 0xE1C214
	// RVA: 0x1E3A974 Offset: 0x1E3A974 VA: 0x1E3A974
	private bool ShouldWriteType(TypeNameHandling typeNameHandlingFlag, JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerProperty) { }

	// RVA: 0x1E3C1B8 Offset: 0x1E3C1B8 VA: 0x1E3C1B8
	private void SerializeDictionary(JsonWriter writer, IDictionary values, JsonDictionaryContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	// RVA: 0x1E3E8E8 Offset: 0x1E3E8E8 VA: 0x1E3E8E8
	private string GetPropertyName(JsonWriter writer, object name, JsonContract contract, out bool escape) { }

	// RVA: 0x1E3A5B4 Offset: 0x1E3A5B4 VA: 0x1E3A5B4
	private void HandleError(JsonWriter writer, int initialDepth) { }

	// RVA: 0x1E3EDB8 Offset: 0x1E3EDB8 VA: 0x1E3EDB8
	private bool ShouldSerialize(JsonWriter writer, JsonProperty property, object target) { }

	// RVA: 0x1E3F018 Offset: 0x1E3F018 VA: 0x1E3F018
	private bool IsSpecified(JsonWriter writer, JsonProperty property, object target) { }
}

// Namespace: Newtonsoft.Json.Serialization
[NullableAttribute] // RVA: 0xE144E0 Offset: 0xE144E0 VA: 0xE144E0
[NullableContextAttribute] // RVA: 0xE144E0 Offset: 0xE144E0 VA: 0xE144E0
