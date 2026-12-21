// namespace: Newtonsoft.Json
// kind: class
// source: dump.cs lines 377564-377766

public class JsonTextWriter : JsonWriter // TypeDefIndex: 6765
{
	// Fields
	private readonly bool _safeAsync; // 0x60
	private readonly TextWriter _writer; // 0x68
	[NullableAttribute] // RVA: 0xE15EC0 Offset: 0xE15EC0 VA: 0xE15EC0
	private Base64Encoder _base64Encoder; // 0x70
	private char _indentChar; // 0x78
	private int _indentation; // 0x7C
	private char _quoteChar; // 0x80
	private bool _quoteName; // 0x82
	[NullableAttribute] // RVA: 0xE15ED4 Offset: 0xE15ED4 VA: 0xE15ED4
	private bool[] _charEscapeFlags; // 0x88
	[NullableAttribute] // RVA: 0xE15EE8 Offset: 0xE15EE8 VA: 0xE15EE8
	private char[] _writeBuffer; // 0x90
	[NullableAttribute] // RVA: 0xE15EFC Offset: 0xE15EFC VA: 0xE15EFC
	private IArrayPool<char> _arrayPool; // 0x98
	[NullableAttribute] // RVA: 0xE15F10 Offset: 0xE15F10 VA: 0xE15F10
	private char[] _indentChars; // 0xA0

	// Properties
	private Base64Encoder Base64Encoder { get; }
	public char QuoteChar { get; }

	// Methods

	// RVA: 0x1CAD5CC Offset: 0x1CAD5CC VA: 0x1CAD5CC
	private Base64Encoder get_Base64Encoder() { }

	// RVA: 0x1CAD648 Offset: 0x1CAD648 VA: 0x1CAD648
	public char get_QuoteChar() { }

	// RVA: 0x1CAD650 Offset: 0x1CAD650 VA: 0x1CAD650
	public void .ctor(TextWriter textWriter) { }

	// RVA: 0x1CAD868 Offset: 0x1CAD868 VA: 0x1CAD868 Slot: 6
	public override void Close() { }

	// RVA: 0x1CAD8A8 Offset: 0x1CAD8A8 VA: 0x1CAD8A8
	private void CloseBufferAndWriter() { }

	// RVA: 0x1CAD900 Offset: 0x1CAD900 VA: 0x1CAD900 Slot: 7
	public override void WriteStartObject() { }

	// RVA: 0x1CAD988 Offset: 0x1CAD988 VA: 0x1CAD988 Slot: 9
	public override void WriteStartArray() { }

	// RVA: 0x1CAD9CC Offset: 0x1CAD9CC VA: 0x1CAD9CC Slot: 11
	public override void WriteStartConstructor(string name) { }

	// RVA: 0x1CADA84 Offset: 0x1CADA84 VA: 0x1CADA84 Slot: 17
	protected override void WriteEnd(JsonToken token) { }

	// RVA: 0x1CADBDC Offset: 0x1CADBDC VA: 0x1CADBDC Slot: 13
	public override void WritePropertyName(string name) { }

	// RVA: 0x1CADD28 Offset: 0x1CADD28 VA: 0x1CADD28 Slot: 14
	public override void WritePropertyName(string name, bool escape) { }

	// RVA: 0x1CADE04 Offset: 0x1CADE04 VA: 0x1CADE04 Slot: 5
	internal override void OnStringEscapeHandlingChanged() { }

	// RVA: 0x1CAD7E4 Offset: 0x1CAD7E4 VA: 0x1CAD7E4
	private void UpdateCharEscapeFlags() { }

	// RVA: 0x1CADE08 Offset: 0x1CADE08 VA: 0x1CADE08 Slot: 18
	protected override void WriteIndent() { }

	// RVA: 0x1CADF9C Offset: 0x1CADF9C VA: 0x1CADF9C
	private int SetIndentChars() { }

	// RVA: 0x1CAE090 Offset: 0x1CAE090 VA: 0x1CAE090 Slot: 19
	protected override void WriteValueDelimiter() { }

	// RVA: 0x1CAE0B8 Offset: 0x1CAE0B8 VA: 0x1CAE0B8 Slot: 20
	protected override void WriteIndentSpace() { }

	// RVA: 0x1CAE0E0 Offset: 0x1CAE0E0 VA: 0x1CAE0E0
	private void WriteValueInternal(string value, JsonToken token) { }

	[NullableContextAttribute] // RVA: 0xE1AA1C Offset: 0xE1AA1C VA: 0xE1AA1C
	// RVA: 0x1CAE104 Offset: 0x1CAE104 VA: 0x1CAE104 Slot: 62
	public override void WriteValue(object value) { }

	// RVA: 0x1CAE364 Offset: 0x1CAE364 VA: 0x1CAE364 Slot: 21
	public override void WriteNull() { }

	// RVA: 0x1CAE408 Offset: 0x1CAE408 VA: 0x1CAE408 Slot: 22
	public override void WriteUndefined() { }

	[NullableContextAttribute] // RVA: 0xE1AA30 Offset: 0xE1AA30 VA: 0xE1AA30
	// RVA: 0x1CAE4AC Offset: 0x1CAE4AC VA: 0x1CAE4AC Slot: 23
	public override void WriteRaw(string json) { }

	[NullableContextAttribute] // RVA: 0xE1AA44 Offset: 0xE1AA44 VA: 0xE1AA44
	// RVA: 0x1CAE4D4 Offset: 0x1CAE4D4 VA: 0x1CAE4D4 Slot: 25
	public override void WriteValue(string value) { }

	// RVA: 0x1CADC44 Offset: 0x1CADC44 VA: 0x1CADC44
	private void WriteEscapedString(string value, bool quote) { }

	// RVA: 0x1CAE5E0 Offset: 0x1CAE5E0 VA: 0x1CAE5E0 Slot: 26
	public override void WriteValue(int value) { }

	[CLSCompliantAttribute] // RVA: 0xE1AA58 Offset: 0xE1AA58 VA: 0xE1AA58
	// RVA: 0x1CAE678 Offset: 0x1CAE678 VA: 0x1CAE678 Slot: 27
	public override void WriteValue(uint value) { }

	// RVA: 0x1CAE710 Offset: 0x1CAE710 VA: 0x1CAE710 Slot: 28
	public override void WriteValue(long value) { }

	[CLSCompliantAttribute] // RVA: 0xE1AA6C Offset: 0xE1AA6C VA: 0xE1AA6C
	// RVA: 0x1CAE758 Offset: 0x1CAE758 VA: 0x1CAE758 Slot: 29
	public override void WriteValue(ulong value) { }

	// RVA: 0x1CAE824 Offset: 0x1CAE824 VA: 0x1CAE824 Slot: 30
	public override void WriteValue(float value) { }

	// RVA: 0x1CAE8F8 Offset: 0x1CAE8F8 VA: 0x1CAE8F8 Slot: 47
	public override void WriteValue(Nullable<float> value) { }

	// RVA: 0x1CAE9FC Offset: 0x1CAE9FC VA: 0x1CAE9FC Slot: 31
	public override void WriteValue(double value) { }

	// RVA: 0x1CAEAD0 Offset: 0x1CAEAD0 VA: 0x1CAEAD0 Slot: 48
	public override void WriteValue(Nullable<double> value) { }

	// RVA: 0x1CAEBD8 Offset: 0x1CAEBD8 VA: 0x1CAEBD8 Slot: 32
	public override void WriteValue(bool value) { }

	// RVA: 0x1CAEC90 Offset: 0x1CAEC90 VA: 0x1CAEC90 Slot: 33
	public override void WriteValue(short value) { }

	[CLSCompliantAttribute] // RVA: 0xE1AA80 Offset: 0xE1AA80 VA: 0xE1AA80
	// RVA: 0x1CAECD8 Offset: 0x1CAECD8 VA: 0x1CAECD8 Slot: 34
	public override void WriteValue(ushort value) { }

	// RVA: 0x1CAED20 Offset: 0x1CAED20 VA: 0x1CAED20 Slot: 35
	public override void WriteValue(char value) { }

	// RVA: 0x1CAEDD8 Offset: 0x1CAEDD8 VA: 0x1CAEDD8 Slot: 36
	public override void WriteValue(byte value) { }

	[CLSCompliantAttribute] // RVA: 0xE1AA94 Offset: 0xE1AA94 VA: 0xE1AA94
	// RVA: 0x1CAEE20 Offset: 0x1CAEE20 VA: 0x1CAEE20 Slot: 37
	public override void WriteValue(sbyte value) { }

	// RVA: 0x1CAEE68 Offset: 0x1CAEE68 VA: 0x1CAEE68 Slot: 38
	public override void WriteValue(Decimal value) { }

	// RVA: 0x1CAEF28 Offset: 0x1CAEF28 VA: 0x1CAEF28 Slot: 39
	public override void WriteValue(DateTime value) { }

	// RVA: 0x1CAF0A0 Offset: 0x1CAF0A0 VA: 0x1CAF0A0
	private int WriteValueToBuffer(DateTime value) { }

	[NullableContextAttribute] // RVA: 0xE1AAA8 Offset: 0xE1AAA8 VA: 0xE1AAA8
	// RVA: 0x1CAF238 Offset: 0x1CAF238 VA: 0x1CAF238 Slot: 60
	public override void WriteValue(byte[] value) { }

	// RVA: 0x1CAF304 Offset: 0x1CAF304 VA: 0x1CAF304 Slot: 40
	public override void WriteValue(DateTimeOffset value) { }

	// RVA: 0x1CAF430 Offset: 0x1CAF430 VA: 0x1CAF430
	private int WriteValueToBuffer(DateTimeOffset value) { }

	// RVA: 0x1CAF57C Offset: 0x1CAF57C VA: 0x1CAF57C Slot: 41
	public override void WriteValue(Guid value) { }

	// RVA: 0x1CAF68C Offset: 0x1CAF68C VA: 0x1CAF68C Slot: 42
	public override void WriteValue(TimeSpan value) { }

	[NullableContextAttribute] // RVA: 0xE1AABC Offset: 0xE1AABC VA: 0xE1AABC
	// RVA: 0x1CAF794 Offset: 0x1CAF794 VA: 0x1CAF794 Slot: 61
	public override void WriteValue(Uri value) { }

	[NullableContextAttribute] // RVA: 0xE1AAD0 Offset: 0xE1AAD0 VA: 0xE1AAD0
	// RVA: 0x1CAF874 Offset: 0x1CAF874 VA: 0x1CAF874 Slot: 63
	public override void WriteComment(string text) { }

	// RVA: 0x1CAE5A4 Offset: 0x1CAE5A4 VA: 0x1CAE5A4
	private void EnsureWriteBuffer() { }

	// RVA: 0x1CAE6C0 Offset: 0x1CAE6C0 VA: 0x1CAE6C0
	private void WriteIntegerValue(long value) { }

	// RVA: 0x1CAE7A4 Offset: 0x1CAE7A4 VA: 0x1CAE7A4
	private void WriteIntegerValue(ulong value, bool negative) { }

	// RVA: 0x1CAF938 Offset: 0x1CAF938 VA: 0x1CAF938
	private int WriteNumberToBuffer(ulong value, bool negative) { }

	// RVA: 0x1CAE628 Offset: 0x1CAE628 VA: 0x1CAE628
	private void WriteIntegerValue(int value) { }

	// RVA: 0x1CAFAFC Offset: 0x1CAFAFC VA: 0x1CAFAFC
	private void WriteIntegerValue(uint value, bool negative) { }

	// RVA: 0x1CAFA2C Offset: 0x1CAFA2C VA: 0x1CAFA2C
	private int WriteNumberToBuffer(uint value, bool negative) { }
}

// Namespace: Newtonsoft.Json
