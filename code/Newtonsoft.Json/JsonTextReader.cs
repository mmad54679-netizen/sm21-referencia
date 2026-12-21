// namespace: Newtonsoft.Json
// kind: class
// source: dump.cs lines 377274-377544

public class JsonTextReader : JsonReader, IJsonLineInfo // TypeDefIndex: 6763
{
	// Fields
	private readonly bool _safeAsync; // 0x72
	private readonly TextReader _reader; // 0x78
	[NullableAttribute] // RVA: 0xE15E5C Offset: 0xE15E5C VA: 0xE15E5C
	private char[] _chars; // 0x80
	private int _charsUsed; // 0x88
	private int _charPos; // 0x8C
	private int _lineStartPos; // 0x90
	private int _lineNumber; // 0x94
	private bool _isEndOfFile; // 0x98
	private StringBuffer _stringBuffer; // 0xA0
	private StringReference _stringReference; // 0xB0
	[NullableAttribute] // RVA: 0xE15E70 Offset: 0xE15E70 VA: 0xE15E70
	private IArrayPool<char> _arrayPool; // 0xC0
	[NullableAttribute] // RVA: 0xE15E84 Offset: 0xE15E84 VA: 0xE15E84
	[CompilerGeneratedAttribute] // RVA: 0xE15E84 Offset: 0xE15E84 VA: 0xE15E84
	private JsonNameTable <PropertyNameTable>k__BackingField; // 0xC8

	// Properties
	[NullableAttribute] // RVA: 0xE217F0 Offset: 0xE217F0 VA: 0xE217F0
	public JsonNameTable PropertyNameTable { get; set; }
	public int LineNumber { get; }
	public int LinePosition { get; }

	// Methods

	// RVA: 0x1CA6FB4 Offset: 0x1CA6FB4 VA: 0x1CA6FB4
	public void .ctor(TextReader reader) { }

	[NullableContextAttribute] // RVA: 0xE1A92C Offset: 0xE1A92C VA: 0xE1A92C
	[CompilerGeneratedAttribute] // RVA: 0xE1A92C Offset: 0xE1A92C VA: 0xE1A92C
	// RVA: 0x1CA70BC Offset: 0x1CA70BC VA: 0x1CA70BC
	public JsonNameTable get_PropertyNameTable() { }

	[NullableContextAttribute] // RVA: 0xE1A968 Offset: 0xE1A968 VA: 0xE1A968
	[CompilerGeneratedAttribute] // RVA: 0xE1A968 Offset: 0xE1A968 VA: 0xE1A968
	// RVA: 0x1CA70C4 Offset: 0x1CA70C4 VA: 0x1CA70C4
	public void set_PropertyNameTable(JsonNameTable value) { }

	// RVA: 0x1CA70CC Offset: 0x1CA70CC VA: 0x1CA70CC
	private void EnsureBufferNotEmpty() { }

	// RVA: 0x1CA7120 Offset: 0x1CA7120 VA: 0x1CA7120
	private void SetNewLine(bool hasNextChar) { }

	// RVA: 0x1CA718C Offset: 0x1CA718C VA: 0x1CA718C
	private void OnNewLine(int pos) { }

	// RVA: 0x1CA719C Offset: 0x1CA719C VA: 0x1CA719C
	private void ParseString(char quote, ReadType readType) { }

	// RVA: 0x1CA7760 Offset: 0x1CA7760 VA: 0x1CA7760
	private void ParseReadString(char quote, ReadType readType) { }

	// RVA: 0x1CA7AAC Offset: 0x1CA7AAC VA: 0x1CA7AAC
	private static void BlockCopyChars(char[] src, int srcOffset, char[] dst, int dstOffset, int count) { }

	// RVA: 0x1CA71F0 Offset: 0x1CA71F0 VA: 0x1CA71F0
	private void ShiftBufferIfNeeded() { }

	// RVA: 0x1CA7AC0 Offset: 0x1CA7AC0 VA: 0x1CA7AC0
	private int ReadData(bool append) { }

	// RVA: 0x1CA7B70 Offset: 0x1CA7B70 VA: 0x1CA7B70
	private void PrepareBufferForReadData(bool append, int charsRequired) { }

	// RVA: 0x1CA7ACC Offset: 0x1CA7ACC VA: 0x1CA7ACC
	private int ReadData(bool append, int charsRequired) { }

	// RVA: 0x1CA7D18 Offset: 0x1CA7D18 VA: 0x1CA7D18
	private bool EnsureChars(int relativePosition, bool append) { }

	// RVA: 0x1CA7D38 Offset: 0x1CA7D38 VA: 0x1CA7D38
	private bool ReadChars(int relativePosition, bool append) { }

	// RVA: 0x1CA7DAC Offset: 0x1CA7DAC VA: 0x1CA7DAC Slot: 10
	public override bool Read() { }

	// RVA: 0x1CA8CF0 Offset: 0x1CA8CF0 VA: 0x1CA8CF0 Slot: 11
	public override Nullable<int> ReadAsInt32() { }

	// RVA: 0x1CA9150 Offset: 0x1CA9150 VA: 0x1CA9150 Slot: 17
	public override Nullable<DateTime> ReadAsDateTime() { }

	[NullableContextAttribute] // RVA: 0xE1A9A4 Offset: 0xE1A9A4 VA: 0xE1A9A4
	// RVA: 0x1CA96B0 Offset: 0x1CA96B0 VA: 0x1CA96B0 Slot: 12
	public override string ReadAsString() { }

	[NullableContextAttribute] // RVA: 0xE1A9B8 Offset: 0xE1A9B8 VA: 0xE1A9B8
	// RVA: 0x1CA971C Offset: 0x1CA971C VA: 0x1CA971C Slot: 13
	public override byte[] ReadAsBytes() { }

	[NullableContextAttribute] // RVA: 0xE1A9CC Offset: 0xE1A9CC VA: 0xE1A9CC
	// RVA: 0x1CA91DC Offset: 0x1CA91DC VA: 0x1CA91DC
	private object ReadStringValue(ReadType readType) { }

	[NullableContextAttribute] // RVA: 0xE1A9E0 Offset: 0xE1A9E0 VA: 0xE1A9E0
	// RVA: 0x1CAA03C Offset: 0x1CAA03C VA: 0x1CAA03C
	private object FinishReadQuotedStringValue(ReadType readType) { }

	// RVA: 0x1CA9D84 Offset: 0x1CA9D84 VA: 0x1CA9D84
	private JsonReaderException CreateUnexpectedCharacterException(char c) { }

	// RVA: 0x1CAA530 Offset: 0x1CAA530 VA: 0x1CAA530 Slot: 15
	public override Nullable<bool> ReadAsBoolean() { }

	// RVA: 0x1CA9CEC Offset: 0x1CA9CEC VA: 0x1CA9CEC
	private void ProcessValueComma() { }

	[NullableContextAttribute] // RVA: 0xE1A9F4 Offset: 0xE1A9F4 VA: 0xE1A9F4
	// RVA: 0x1CA8D7C Offset: 0x1CA8D7C VA: 0x1CA8D7C
	private object ReadNumberValue(ReadType readType) { }

	[NullableContextAttribute] // RVA: 0xE1AA08 Offset: 0xE1AA08 VA: 0xE1AA08
	// RVA: 0x1CAAA48 Offset: 0x1CAAA48 VA: 0x1CAAA48
	private object FinishReadQuotedNumber(ReadType readType) { }

	// RVA: 0x1CAAB98 Offset: 0x1CAAB98 VA: 0x1CAAB98 Slot: 18
	public override Nullable<DateTimeOffset> ReadAsDateTimeOffset() { }

	// RVA: 0x1CAAC3C Offset: 0x1CAAC3C VA: 0x1CAAC3C Slot: 16
	public override Nullable<Decimal> ReadAsDecimal() { }

	// RVA: 0x1CAACE0 Offset: 0x1CAACE0 VA: 0x1CAACE0 Slot: 14
	public override Nullable<double> ReadAsDouble() { }

	// RVA: 0x1CA9BEC Offset: 0x1CA9BEC VA: 0x1CA9BEC
	private void HandleNull() { }

	// RVA: 0x1CA9EB4 Offset: 0x1CA9EB4 VA: 0x1CA9EB4
	private void ReadFinished() { }

	// RVA: 0x1CA9B90 Offset: 0x1CA9B90 VA: 0x1CA9B90
	private bool ReadNullChar() { }

	// RVA: 0x1CA8000 Offset: 0x1CA8000 VA: 0x1CA8000
	private void EnsureBuffer() { }

	// RVA: 0x1CA72B0 Offset: 0x1CA72B0 VA: 0x1CA72B0
	private void ReadStringIntoBuffer(char quote) { }

	// RVA: 0x1CAAEC4 Offset: 0x1CAAEC4 VA: 0x1CAAEC4
	private void FinishReadStringIntoBuffer(int charPos, int initialPosition, int lastWritePosition) { }

	// RVA: 0x1CAAE64 Offset: 0x1CAAE64 VA: 0x1CAAE64
	private void WriteCharToBuffer(char writeChar, int lastWritePosition, int writeToPosition) { }

	// RVA: 0x1CAAF68 Offset: 0x1CAAF68 VA: 0x1CAAF68
	private char ConvertUnicode(bool enoughChars) { }

	// RVA: 0x1CAAE18 Offset: 0x1CAAE18 VA: 0x1CAAE18
	private char ParseUnicode() { }

	// RVA: 0x1CAB0D0 Offset: 0x1CAB0D0 VA: 0x1CAB0D0
	private void ReadNumberIntoBuffer() { }

	// RVA: 0x1CAB168 Offset: 0x1CAB168 VA: 0x1CAB168
	private bool ReadNumberCharIntoBuffer(char currentChar, int charPos) { }

	// RVA: 0x1CAB304 Offset: 0x1CAB304 VA: 0x1CAB304
	private void ClearRecentString() { }

	// RVA: 0x1CA8638 Offset: 0x1CA8638 VA: 0x1CA8638
	private bool ParsePostValue(bool ignoreComments) { }

	// RVA: 0x1CA8490 Offset: 0x1CA8490 VA: 0x1CA8490
	private bool ParseObject() { }

	// RVA: 0x1CAB310 Offset: 0x1CAB310 VA: 0x1CAB310
	private bool ParseProperty() { }

	// RVA: 0x1CAB588 Offset: 0x1CAB588 VA: 0x1CAB588
	private bool ValidIdentifierChar(char value) { }

	// RVA: 0x1CAB618 Offset: 0x1CAB618 VA: 0x1CAB618
	private void ParseUnquotedProperty() { }

	// RVA: 0x1CAB730 Offset: 0x1CAB730 VA: 0x1CAB730
	private bool ReadUnquotedPropertyReportIfDone(char currentChar, int initialPosition) { }

	// RVA: 0x1CA8058 Offset: 0x1CA8058 VA: 0x1CA8058
	private bool ParseValue() { }

	// RVA: 0x1CA9E98 Offset: 0x1CA9E98 VA: 0x1CA9E98
	private void ProcessLineFeed() { }

	// RVA: 0x1CA9E44 Offset: 0x1CA9E44 VA: 0x1CA9E44
	private void ProcessCarriageReturn(bool append) { }

	// RVA: 0x1CA88E4 Offset: 0x1CA88E4 VA: 0x1CA88E4
	private void EatWhitespace() { }

	// RVA: 0x1CABA38 Offset: 0x1CABA38 VA: 0x1CABA38
	private void ParseConstructor() { }

	// RVA: 0x1CAA2EC Offset: 0x1CAA2EC VA: 0x1CAA2EC
	private void ParseNumber(ReadType readType) { }

	// RVA: 0x1CABE28 Offset: 0x1CABE28 VA: 0x1CABE28
	private void ParseReadNumber(ReadType readType, char firstChar, int initialPosition) { }

	// RVA: 0x1CACD44 Offset: 0x1CACD44 VA: 0x1CACD44
	private JsonReaderException ThrowReaderError(string message, Exception ex) { }

	// RVA: 0x1CACD94 Offset: 0x1CACD94 VA: 0x1CACD94
	private static object BigIntegerParse(string number, CultureInfo culture) { }

	// RVA: 0x1CA8A18 Offset: 0x1CA8A18 VA: 0x1CA8A18
	private void ParseComment(bool setToken) { }

	// RVA: 0x1CACE2C Offset: 0x1CACE2C VA: 0x1CACE2C
	private void EndComment(bool setToken, int initialPosition, int endPosition) { }

	// RVA: 0x1CACE74 Offset: 0x1CACE74 VA: 0x1CACE74
	private bool MatchValue(string value) { }

	// RVA: 0x1CACED4 Offset: 0x1CACED4 VA: 0x1CACED4
	private bool MatchValue(bool enoughChars, string value) { }

	// RVA: 0x1CAA360 Offset: 0x1CAA360 VA: 0x1CAA360
	private bool MatchValueWithTrailingSeparator(string value) { }

	// RVA: 0x1CACFE0 Offset: 0x1CACFE0 VA: 0x1CACFE0
	private bool IsSeparator(char c) { }

	// RVA: 0x1CAB88C Offset: 0x1CAB88C VA: 0x1CAB88C
	private void ParseTrue() { }

	// RVA: 0x1CAAD6C Offset: 0x1CAAD6C VA: 0x1CAAD6C
	private void ParseNull() { }

	// RVA: 0x1CABD7C Offset: 0x1CABD7C VA: 0x1CABD7C
	private void ParseUndefined() { }

	// RVA: 0x1CAB964 Offset: 0x1CAB964 VA: 0x1CAB964
	private void ParseFalse() { }

	// RVA: 0x1CAA260 Offset: 0x1CAA260 VA: 0x1CAA260
	private object ParseNumberNegativeInfinity(ReadType readType) { }

	// RVA: 0x1CAD158 Offset: 0x1CAD158 VA: 0x1CAD158
	private object ParseNumberNegativeInfinity(ReadType readType, bool matched) { }

	// RVA: 0x1CAA418 Offset: 0x1CAA418 VA: 0x1CAA418
	private object ParseNumberPositiveInfinity(ReadType readType) { }

	// RVA: 0x1CAD290 Offset: 0x1CAD290 VA: 0x1CAD290
	private object ParseNumberPositiveInfinity(ReadType readType, bool matched) { }

	// RVA: 0x1CAA4A4 Offset: 0x1CAA4A4 VA: 0x1CAA4A4
	private object ParseNumberNaN(ReadType readType) { }

	// RVA: 0x1CAD3C8 Offset: 0x1CAD3C8 VA: 0x1CAD3C8
	private object ParseNumberNaN(ReadType readType, bool matched) { }

	// RVA: 0x1CAD500 Offset: 0x1CAD500 VA: 0x1CAD500 Slot: 20
	public override void Close() { }

	// RVA: 0x1CAD564 Offset: 0x1CAD564 VA: 0x1CAD564 Slot: 21
	public bool HasLineInfo() { }

	// RVA: 0x1CAD56C Offset: 0x1CAD56C VA: 0x1CAD56C Slot: 22
	public int get_LineNumber() { }

	// RVA: 0x1CAD5C0 Offset: 0x1CAD5C0 VA: 0x1CAD5C0 Slot: 23
	public int get_LinePosition() { }
}

// Namespace: Newtonsoft.Json
