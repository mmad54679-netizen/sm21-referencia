// namespace: Newtonsoft.Json.Linq
// kind: class
// source: dump.cs lines 386839-386977

public class JTokenWriter : JsonWriter // TypeDefIndex: 6952
{
	// Fields
	private JContainer _token; // 0x60
	private JContainer _parent; // 0x68
	private JValue _value; // 0x70
	private JToken _current; // 0x78

	// Properties
	public JToken Token { get; }

	// Methods

	// RVA: 0x1AC54C0 Offset: 0x1AC54C0 VA: 0x1AC54C0
	public JToken get_Token() { }

	// RVA: 0x1AC54D8 Offset: 0x1AC54D8 VA: 0x1AC54D8
	public void .ctor() { }

	// RVA: 0x1AC5540 Offset: 0x1AC5540 VA: 0x1AC5540 Slot: 6
	public override void Close() { }

	// RVA: 0x1AC5548 Offset: 0x1AC5548 VA: 0x1AC5548 Slot: 7
	public override void WriteStartObject() { }

	[NullableContextAttribute] // RVA: 0xE1CBC8 Offset: 0xE1CBC8 VA: 0xE1CBC8
	// RVA: 0x1AC55D4 Offset: 0x1AC55D4 VA: 0x1AC55D4
	private void AddParent(JContainer container) { }

	// RVA: 0x1AC5618 Offset: 0x1AC5618 VA: 0x1AC5618
	private void RemoveParent() { }

	// RVA: 0x1AC5674 Offset: 0x1AC5674 VA: 0x1AC5674 Slot: 9
	public override void WriteStartArray() { }

	[NullableContextAttribute] // RVA: 0xE1CBDC Offset: 0xE1CBDC VA: 0xE1CBDC
	// RVA: 0x1AC5700 Offset: 0x1AC5700 VA: 0x1AC5700 Slot: 11
	public override void WriteStartConstructor(string name) { }

	// RVA: 0x1AC57A0 Offset: 0x1AC57A0 VA: 0x1AC57A0 Slot: 17
	protected override void WriteEnd(JsonToken token) { }

	[NullableContextAttribute] // RVA: 0xE1CBF0 Offset: 0xE1CBF0 VA: 0xE1CBF0
	// RVA: 0x1AC57A4 Offset: 0x1AC57A4 VA: 0x1AC57A4 Slot: 13
	public override void WritePropertyName(string name) { }

	// RVA: 0x1AC5888 Offset: 0x1AC5888 VA: 0x1AC5888
	private void AddValue(object value, JsonToken token) { }

	// RVA: 0x1AC5940 Offset: 0x1AC5940 VA: 0x1AC5940
	internal void AddValue(JValue value, JsonToken token) { }

	// RVA: 0x1AC5A38 Offset: 0x1AC5A38 VA: 0x1AC5A38 Slot: 62
	public override void WriteValue(object value) { }

	// RVA: 0x1AC5AD8 Offset: 0x1AC5AD8 VA: 0x1AC5AD8 Slot: 21
	public override void WriteNull() { }

	// RVA: 0x1AC5B04 Offset: 0x1AC5B04 VA: 0x1AC5B04 Slot: 22
	public override void WriteUndefined() { }

	// RVA: 0x1AC5B30 Offset: 0x1AC5B30 VA: 0x1AC5B30 Slot: 23
	public override void WriteRaw(string json) { }

	// RVA: 0x1AC5BB4 Offset: 0x1AC5BB4 VA: 0x1AC5BB4 Slot: 63
	public override void WriteComment(string text) { }

	// RVA: 0x1AC5C50 Offset: 0x1AC5C50 VA: 0x1AC5C50 Slot: 25
	public override void WriteValue(string value) { }

	// RVA: 0x1AC5C84 Offset: 0x1AC5C84 VA: 0x1AC5C84 Slot: 26
	public override void WriteValue(int value) { }

	[CLSCompliantAttribute] // RVA: 0xE1CC04 Offset: 0xE1CC04 VA: 0xE1CC04
	// RVA: 0x1AC5D08 Offset: 0x1AC5D08 VA: 0x1AC5D08 Slot: 27
	public override void WriteValue(uint value) { }

	// RVA: 0x1AC5D8C Offset: 0x1AC5D8C VA: 0x1AC5D8C Slot: 28
	public override void WriteValue(long value) { }

	[CLSCompliantAttribute] // RVA: 0xE1CC18 Offset: 0xE1CC18 VA: 0xE1CC18
	// RVA: 0x1AC5E10 Offset: 0x1AC5E10 VA: 0x1AC5E10 Slot: 29
	public override void WriteValue(ulong value) { }

	// RVA: 0x1AC5E94 Offset: 0x1AC5E94 VA: 0x1AC5E94 Slot: 30
	public override void WriteValue(float value) { }

	// RVA: 0x1AC5F18 Offset: 0x1AC5F18 VA: 0x1AC5F18 Slot: 31
	public override void WriteValue(double value) { }

	// RVA: 0x1AC5F9C Offset: 0x1AC5F9C VA: 0x1AC5F9C Slot: 32
	public override void WriteValue(bool value) { }

	// RVA: 0x1AC6020 Offset: 0x1AC6020 VA: 0x1AC6020 Slot: 33
	public override void WriteValue(short value) { }

	[CLSCompliantAttribute] // RVA: 0xE1CC2C Offset: 0xE1CC2C VA: 0xE1CC2C
	// RVA: 0x1AC60A4 Offset: 0x1AC60A4 VA: 0x1AC60A4 Slot: 34
	public override void WriteValue(ushort value) { }

	// RVA: 0x1AC6128 Offset: 0x1AC6128 VA: 0x1AC6128 Slot: 35
	public override void WriteValue(char value) { }

	// RVA: 0x1AC61D0 Offset: 0x1AC61D0 VA: 0x1AC61D0 Slot: 36
	public override void WriteValue(byte value) { }

	[CLSCompliantAttribute] // RVA: 0xE1CC40 Offset: 0xE1CC40 VA: 0xE1CC40
	// RVA: 0x1AC6254 Offset: 0x1AC6254 VA: 0x1AC6254 Slot: 37
	public override void WriteValue(sbyte value) { }

	// RVA: 0x1AC62D8 Offset: 0x1AC62D8 VA: 0x1AC62D8 Slot: 38
	public override void WriteValue(Decimal value) { }

	// RVA: 0x1AC636C Offset: 0x1AC636C VA: 0x1AC636C Slot: 39
	public override void WriteValue(DateTime value) { }

	// RVA: 0x1AC6428 Offset: 0x1AC6428 VA: 0x1AC6428 Slot: 40
	public override void WriteValue(DateTimeOffset value) { }

	// RVA: 0x1AC64BC Offset: 0x1AC64BC VA: 0x1AC64BC Slot: 60
	public override void WriteValue(byte[] value) { }

	// RVA: 0x1AC64F0 Offset: 0x1AC64F0 VA: 0x1AC64F0 Slot: 42
	public override void WriteValue(TimeSpan value) { }

	// RVA: 0x1AC6574 Offset: 0x1AC6574 VA: 0x1AC6574 Slot: 41
	public override void WriteValue(Guid value) { }

	// RVA: 0x1AC6608 Offset: 0x1AC6608 VA: 0x1AC6608 Slot: 61
	public override void WriteValue(Uri value) { }

	[NullableContextAttribute] // RVA: 0xE1CC54 Offset: 0xE1CC54 VA: 0xE1CC54
	// RVA: 0x1AC663C Offset: 0x1AC663C VA: 0x1AC663C Slot: 16
	internal override void WriteToken(JsonReader reader, bool writeChildren, bool writeDateConstructorAsDate, bool writeComments) { }
}

// Namespace: Newtonsoft.Json.Linq
[NullableAttribute] // RVA: 0xE14C6C Offset: 0xE14C6C VA: 0xE14C6C
[NullableContextAttribute] // RVA: 0xE14C6C Offset: 0xE14C6C VA: 0xE14C6C
