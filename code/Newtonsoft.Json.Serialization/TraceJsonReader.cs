// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 384999-385089

internal class TraceJsonReader : JsonReader, IJsonLineInfo // TypeDefIndex: 6927
{
	// Fields
	private readonly JsonReader _innerReader; // 0x78
	private readonly JsonTextWriter _textWriter; // 0x80
	private readonly StringWriter _sw; // 0x88

	// Properties
	public override int Depth { get; }
	public override string Path { get; }
	public override JsonToken TokenType { get; }
	[NullableAttribute] // RVA: 0xE223AC Offset: 0xE223AC VA: 0xE223AC
	public override object Value { get; }
	[NullableAttribute] // RVA: 0xE223C0 Offset: 0xE223C0 VA: 0xE223C0
	public override Type ValueType { get; }
	private int Newtonsoft.Json.IJsonLineInfo.LineNumber { get; }
	private int Newtonsoft.Json.IJsonLineInfo.LinePosition { get; }

	// Methods

	// RVA: 0x2007AE4 Offset: 0x2007AE4 VA: 0x2007AE4
	public void .ctor(JsonReader innerReader) { }

	// RVA: 0x2007C10 Offset: 0x2007C10 VA: 0x2007C10
	public string GetDeserializedJsonMessage() { }

	// RVA: 0x2007C30 Offset: 0x2007C30 VA: 0x2007C30 Slot: 10
	public override bool Read() { }

	// RVA: 0x2007CAC Offset: 0x2007CAC VA: 0x2007CAC Slot: 11
	public override Nullable<int> ReadAsInt32() { }

	[NullableContextAttribute] // RVA: 0xE1C320 Offset: 0xE1C320 VA: 0xE1C320
	// RVA: 0x2007CF0 Offset: 0x2007CF0 VA: 0x2007CF0 Slot: 12
	public override string ReadAsString() { }

	[NullableContextAttribute] // RVA: 0xE1C334 Offset: 0xE1C334 VA: 0xE1C334
	// RVA: 0x2007D34 Offset: 0x2007D34 VA: 0x2007D34 Slot: 13
	public override byte[] ReadAsBytes() { }

	// RVA: 0x2007D7C Offset: 0x2007D7C VA: 0x2007D7C Slot: 16
	public override Nullable<Decimal> ReadAsDecimal() { }

	// RVA: 0x2007DB8 Offset: 0x2007DB8 VA: 0x2007DB8 Slot: 14
	public override Nullable<double> ReadAsDouble() { }

	// RVA: 0x2007E10 Offset: 0x2007E10 VA: 0x2007E10 Slot: 15
	public override Nullable<bool> ReadAsBoolean() { }

	// RVA: 0x2007E58 Offset: 0x2007E58 VA: 0x2007E58 Slot: 17
	public override Nullable<DateTime> ReadAsDateTime() { }

	// RVA: 0x2007EB0 Offset: 0x2007EB0 VA: 0x2007EB0 Slot: 18
	public override Nullable<DateTimeOffset> ReadAsDateTimeOffset() { }

	// RVA: 0x2007C74 Offset: 0x2007C74 VA: 0x2007C74
	public void WriteCurrentToken() { }

	// RVA: 0x2007EEC Offset: 0x2007EEC VA: 0x2007EEC Slot: 8
	public override int get_Depth() { }

	// RVA: 0x2007F0C Offset: 0x2007F0C VA: 0x2007F0C Slot: 9
	public override string get_Path() { }

	// RVA: 0x2007F2C Offset: 0x2007F2C VA: 0x2007F2C Slot: 5
	public override JsonToken get_TokenType() { }

	[NullableContextAttribute] // RVA: 0xE1C348 Offset: 0xE1C348 VA: 0xE1C348
	// RVA: 0x2007F4C Offset: 0x2007F4C VA: 0x2007F4C Slot: 6
	public override object get_Value() { }

	[NullableContextAttribute] // RVA: 0xE1C35C Offset: 0xE1C35C VA: 0xE1C35C
	// RVA: 0x2007F6C Offset: 0x2007F6C VA: 0x2007F6C Slot: 7
	public override Type get_ValueType() { }

	// RVA: 0x2007F8C Offset: 0x2007F8C VA: 0x2007F8C Slot: 20
	public override void Close() { }

	// RVA: 0x2007FB0 Offset: 0x2007FB0 VA: 0x2007FB0 Slot: 21
	private bool Newtonsoft.Json.IJsonLineInfo.HasLineInfo() { }

	// RVA: 0x2008074 Offset: 0x2008074 VA: 0x2008074 Slot: 22
	private int Newtonsoft.Json.IJsonLineInfo.get_LineNumber() { }

	// RVA: 0x200813C Offset: 0x200813C VA: 0x200813C Slot: 23
	private int Newtonsoft.Json.IJsonLineInfo.get_LinePosition() { }
}

// Namespace: Newtonsoft.Json.Serialization
[NullableContextAttribute] // RVA: 0xE146B4 Offset: 0xE146B4 VA: 0xE146B4
[NullableAttribute] // RVA: 0xE146B4 Offset: 0xE146B4 VA: 0xE146B4
