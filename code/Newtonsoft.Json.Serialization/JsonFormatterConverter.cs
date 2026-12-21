// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 383465-383518

internal class JsonFormatterConverter : IFormatterConverter // TypeDefIndex: 6902
{
	// Fields
	private readonly JsonSerializerInternalReader _reader; // 0x10
	private readonly JsonISerializableContract _contract; // 0x18
	[NullableAttribute] // RVA: 0xE18270 Offset: 0xE18270 VA: 0xE18270
	private readonly JsonProperty _member; // 0x20

	// Methods

	// RVA: 0x1E2C134 Offset: 0x1E2C134 VA: 0x1E2C134
	public void .ctor(JsonSerializerInternalReader reader, JsonISerializableContract contract, JsonProperty member) { }

	// RVA: -1 Offset: -1
	private T GetTokenValue<T>(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175AB18 Offset: 0x175AB18 VA: 0x175AB18
	|-JsonFormatterConverter.GetTokenValue<bool>
	|
	|-RVA: 0x175ACB0 Offset: 0x175ACB0 VA: 0x175ACB0
	|-JsonFormatterConverter.GetTokenValue<int>
	|
	|-RVA: 0x175AE48 Offset: 0x175AE48 VA: 0x175AE48
	|-JsonFormatterConverter.GetTokenValue<long>
	|
	|-RVA: 0x175AFE0 Offset: 0x175AFE0 VA: 0x175AFE0
	|-JsonFormatterConverter.GetTokenValue<object>
	|-JsonFormatterConverter.GetTokenValue<string>
	|
	|-RVA: 0x175B170 Offset: 0x175B170 VA: 0x175B170
	|-JsonFormatterConverter.GetTokenValue<float>
	*/

	// RVA: 0x1E2C1D4 Offset: 0x1E2C1D4 VA: 0x1E2C1D4 Slot: 4
	public object Convert(object value, Type type) { }

	// RVA: 0x1E2C3D0 Offset: 0x1E2C3D0 VA: 0x1E2C3D0 Slot: 5
	public bool ToBoolean(object value) { }

	// RVA: 0x1E2C430 Offset: 0x1E2C430 VA: 0x1E2C430 Slot: 6
	public int ToInt32(object value) { }

	// RVA: 0x1E2C490 Offset: 0x1E2C490 VA: 0x1E2C490 Slot: 7
	public long ToInt64(object value) { }

	// RVA: 0x1E2C4F0 Offset: 0x1E2C4F0 VA: 0x1E2C4F0 Slot: 8
	public float ToSingle(object value) { }

	// RVA: 0x1E2C550 Offset: 0x1E2C550 VA: 0x1E2C550 Slot: 9
	public string ToString(object value) { }
}

// Namespace: Newtonsoft.Json.Serialization
