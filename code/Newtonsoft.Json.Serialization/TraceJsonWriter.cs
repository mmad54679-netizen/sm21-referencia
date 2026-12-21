// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 385090-385269

internal class TraceJsonWriter : JsonWriter // TypeDefIndex: 6928
{
	// Fields
	private readonly JsonWriter _innerWriter; // 0x60
	private readonly JsonTextWriter _textWriter; // 0x68
	private readonly StringWriter _sw; // 0x70

	// Methods

	// RVA: 0x2008204 Offset: 0x2008204 VA: 0x2008204
	public void .ctor(JsonWriter innerWriter) { }

	// RVA: 0x20083B8 Offset: 0x20083B8 VA: 0x20083B8
	public string GetSerializedJsonMessage() { }

	// RVA: 0x20083D8 Offset: 0x20083D8 VA: 0x20083D8 Slot: 38
	public override void WriteValue(Decimal value) { }

	// RVA: 0x2008450 Offset: 0x2008450 VA: 0x2008450 Slot: 55
	public override void WriteValue(Nullable<Decimal> value) { }

	// RVA: 0x2008548 Offset: 0x2008548 VA: 0x2008548 Slot: 32
	public override void WriteValue(bool value) { }

	// RVA: 0x20085B0 Offset: 0x20085B0 VA: 0x20085B0 Slot: 49
	public override void WriteValue(Nullable<bool> value) { }

	// RVA: 0x200866C Offset: 0x200866C VA: 0x200866C Slot: 36
	public override void WriteValue(byte value) { }

	// RVA: 0x20086D0 Offset: 0x20086D0 VA: 0x20086D0 Slot: 53
	public override void WriteValue(Nullable<byte> value) { }

	// RVA: 0x2008784 Offset: 0x2008784 VA: 0x2008784 Slot: 35
	public override void WriteValue(char value) { }

	// RVA: 0x20087E8 Offset: 0x20087E8 VA: 0x20087E8 Slot: 52
	public override void WriteValue(Nullable<char> value) { }

	[NullableContextAttribute] // RVA: 0xE1C370 Offset: 0xE1C370 VA: 0xE1C370
	// RVA: 0x200889C Offset: 0x200889C VA: 0x200889C Slot: 60
	public override void WriteValue(byte[] value) { }

	// RVA: 0x2008914 Offset: 0x2008914 VA: 0x2008914 Slot: 39
	public override void WriteValue(DateTime value) { }

	// RVA: 0x2008978 Offset: 0x2008978 VA: 0x2008978 Slot: 56
	public override void WriteValue(Nullable<DateTime> value) { }

	// RVA: 0x2008A34 Offset: 0x2008A34 VA: 0x2008A34 Slot: 40
	public override void WriteValue(DateTimeOffset value) { }

	// RVA: 0x2008AAC Offset: 0x2008AAC VA: 0x2008AAC Slot: 57
	public override void WriteValue(Nullable<DateTimeOffset> value) { }

	// RVA: 0x2008BA4 Offset: 0x2008BA4 VA: 0x2008BA4 Slot: 31
	public override void WriteValue(double value) { }

	// RVA: 0x2008C10 Offset: 0x2008C10 VA: 0x2008C10 Slot: 48
	public override void WriteValue(Nullable<double> value) { }

	// RVA: 0x2008CD0 Offset: 0x2008CD0 VA: 0x2008CD0 Slot: 22
	public override void WriteUndefined() { }

	// RVA: 0x2008D28 Offset: 0x2008D28 VA: 0x2008D28 Slot: 21
	public override void WriteNull() { }

	// RVA: 0x2008D80 Offset: 0x2008D80 VA: 0x2008D80 Slot: 30
	public override void WriteValue(float value) { }

	// RVA: 0x2008DEC Offset: 0x2008DEC VA: 0x2008DEC Slot: 47
	public override void WriteValue(Nullable<float> value) { }

	// RVA: 0x2008EA0 Offset: 0x2008EA0 VA: 0x2008EA0 Slot: 41
	public override void WriteValue(Guid value) { }

	// RVA: 0x2008F18 Offset: 0x2008F18 VA: 0x2008F18 Slot: 58
	public override void WriteValue(Nullable<Guid> value) { }

	// RVA: 0x2009010 Offset: 0x2009010 VA: 0x2009010 Slot: 26
	public override void WriteValue(int value) { }

	// RVA: 0x2009074 Offset: 0x2009074 VA: 0x2009074 Slot: 43
	public override void WriteValue(Nullable<int> value) { }

	// RVA: 0x2009124 Offset: 0x2009124 VA: 0x2009124 Slot: 28
	public override void WriteValue(long value) { }

	// RVA: 0x2009188 Offset: 0x2009188 VA: 0x2009188 Slot: 45
	public override void WriteValue(Nullable<long> value) { }

	[NullableContextAttribute] // RVA: 0xE1C384 Offset: 0xE1C384 VA: 0xE1C384
	// RVA: 0x2009244 Offset: 0x2009244 VA: 0x2009244 Slot: 62
	public override void WriteValue(object value) { }

	// RVA: 0x2009324 Offset: 0x2009324 VA: 0x2009324 Slot: 37
	public override void WriteValue(sbyte value) { }

	// RVA: 0x2009388 Offset: 0x2009388 VA: 0x2009388 Slot: 54
	public override void WriteValue(Nullable<sbyte> value) { }

	// RVA: 0x200943C Offset: 0x200943C VA: 0x200943C Slot: 33
	public override void WriteValue(short value) { }

	// RVA: 0x20094A0 Offset: 0x20094A0 VA: 0x20094A0 Slot: 50
	public override void WriteValue(Nullable<short> value) { }

	[NullableContextAttribute] // RVA: 0xE1C398 Offset: 0xE1C398 VA: 0xE1C398
	// RVA: 0x2009554 Offset: 0x2009554 VA: 0x2009554 Slot: 25
	public override void WriteValue(string value) { }

	// RVA: 0x20095B8 Offset: 0x20095B8 VA: 0x20095B8 Slot: 42
	public override void WriteValue(TimeSpan value) { }

	// RVA: 0x200961C Offset: 0x200961C VA: 0x200961C Slot: 59
	public override void WriteValue(Nullable<TimeSpan> value) { }

	// RVA: 0x20096D8 Offset: 0x20096D8 VA: 0x20096D8 Slot: 27
	public override void WriteValue(uint value) { }

	// RVA: 0x200973C Offset: 0x200973C VA: 0x200973C Slot: 44
	public override void WriteValue(Nullable<uint> value) { }

	// RVA: 0x20097EC Offset: 0x20097EC VA: 0x20097EC Slot: 29
	public override void WriteValue(ulong value) { }

	// RVA: 0x2009850 Offset: 0x2009850 VA: 0x2009850 Slot: 46
	public override void WriteValue(Nullable<ulong> value) { }

	[NullableContextAttribute] // RVA: 0xE1C3AC Offset: 0xE1C3AC VA: 0xE1C3AC
	// RVA: 0x200990C Offset: 0x200990C VA: 0x200990C Slot: 61
	public override void WriteValue(Uri value) { }

	// RVA: 0x20099EC Offset: 0x20099EC VA: 0x20099EC Slot: 34
	public override void WriteValue(ushort value) { }

	// RVA: 0x2009A50 Offset: 0x2009A50 VA: 0x2009A50 Slot: 51
	public override void WriteValue(Nullable<ushort> value) { }

	[NullableContextAttribute] // RVA: 0xE1C3C0 Offset: 0xE1C3C0 VA: 0xE1C3C0
	// RVA: 0x2009B04 Offset: 0x2009B04 VA: 0x2009B04 Slot: 63
	public override void WriteComment(string text) { }

	// RVA: 0x2009B68 Offset: 0x2009B68 VA: 0x2009B68 Slot: 9
	public override void WriteStartArray() { }

	// RVA: 0x2009BB8 Offset: 0x2009BB8 VA: 0x2009BB8 Slot: 10
	public override void WriteEndArray() { }

	// RVA: 0x2009C08 Offset: 0x2009C08 VA: 0x2009C08 Slot: 11
	public override void WriteStartConstructor(string name) { }

	// RVA: 0x2009C64 Offset: 0x2009C64 VA: 0x2009C64 Slot: 12
	public override void WriteEndConstructor() { }

	// RVA: 0x2009CB4 Offset: 0x2009CB4 VA: 0x2009CB4 Slot: 13
	public override void WritePropertyName(string name) { }

	// RVA: 0x2009D18 Offset: 0x2009D18 VA: 0x2009D18 Slot: 14
	public override void WritePropertyName(string name, bool escape) { }

	// RVA: 0x2009D90 Offset: 0x2009D90 VA: 0x2009D90 Slot: 7
	public override void WriteStartObject() { }

	// RVA: 0x2009DE0 Offset: 0x2009DE0 VA: 0x2009DE0 Slot: 8
	public override void WriteEndObject() { }

	[NullableContextAttribute] // RVA: 0xE1C3D4 Offset: 0xE1C3D4 VA: 0xE1C3D4
	// RVA: 0x2009E30 Offset: 0x2009E30 VA: 0x2009E30 Slot: 24
	public override void WriteRawValue(string json) { }

	[NullableContextAttribute] // RVA: 0xE1C3E8 Offset: 0xE1C3E8 VA: 0xE1C3E8
	// RVA: 0x2009E94 Offset: 0x2009E94 VA: 0x2009E94 Slot: 23
	public override void WriteRaw(string json) { }

	// RVA: 0x2009EF8 Offset: 0x2009EF8 VA: 0x2009EF8 Slot: 6
	public override void Close() { }
}

// Namespace: Newtonsoft.Json.Linq
