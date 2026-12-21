// namespace: Newtonsoft.Json
// kind: class
// source: dump.cs lines 377794-378201

public abstract class JsonWriter : IDisposable // TypeDefIndex: 6767
{
	// Fields
	private static readonly JsonWriter.State[][] StateArray; // 0x0
	internal static readonly JsonWriter.State[][] StateArrayTempate; // 0x8
	[NullableAttribute] // RVA: 0xE15F24 Offset: 0xE15F24 VA: 0xE15F24
	private List<JsonPosition> _stack; // 0x10
	private JsonPosition _currentPosition; // 0x18
	private JsonWriter.State _currentState; // 0x30
	private Formatting _formatting; // 0x34
	[CompilerGeneratedAttribute] // RVA: 0xE15F38 Offset: 0xE15F38 VA: 0xE15F38
	private bool <CloseOutput>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE15F48 Offset: 0xE15F48 VA: 0xE15F48
	private bool <AutoCompleteOnClose>k__BackingField; // 0x39
	private DateFormatHandling _dateFormatHandling; // 0x3C
	private DateTimeZoneHandling _dateTimeZoneHandling; // 0x40
	private StringEscapeHandling _stringEscapeHandling; // 0x44
	private FloatFormatHandling _floatFormatHandling; // 0x48
	[NullableAttribute] // RVA: 0xE15F58 Offset: 0xE15F58 VA: 0xE15F58
	private string _dateFormatString; // 0x50
	[NullableAttribute] // RVA: 0xE15F6C Offset: 0xE15F6C VA: 0xE15F6C
	private CultureInfo _culture; // 0x58

	// Properties
	public bool CloseOutput { get; set; }
	public bool AutoCompleteOnClose { get; set; }
	protected internal int Top { get; }
	public WriteState WriteState { get; }
	internal string ContainerPath { get; }
	public string Path { get; }
	public Formatting Formatting { get; set; }
	public DateFormatHandling DateFormatHandling { get; set; }
	public DateTimeZoneHandling DateTimeZoneHandling { get; set; }
	public StringEscapeHandling StringEscapeHandling { get; set; }
	public FloatFormatHandling FloatFormatHandling { get; set; }
	[NullableAttribute] // RVA: 0xE21804 Offset: 0xE21804 VA: 0xE21804
	public string DateFormatString { get; set; }
	public CultureInfo Culture { get; set; }

	// Methods

	// RVA: 0x1CAFB7C Offset: 0x1CAFB7C VA: 0x1CAFB7C
	internal static JsonWriter.State[][] BuildStateArray() { }

	// RVA: 0x1CAFD58 Offset: 0x1CAFD58 VA: 0x1CAFD58
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AAE4 Offset: 0xE1AAE4 VA: 0xE1AAE4
	// RVA: 0x1CB0058 Offset: 0x1CB0058 VA: 0x1CB0058
	public bool get_CloseOutput() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AAF4 Offset: 0xE1AAF4 VA: 0xE1AAF4
	// RVA: 0x1CB0060 Offset: 0x1CB0060 VA: 0x1CB0060
	public void set_CloseOutput(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AB04 Offset: 0xE1AB04 VA: 0xE1AB04
	// RVA: 0x1CB006C Offset: 0x1CB006C VA: 0x1CB006C
	public bool get_AutoCompleteOnClose() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AB14 Offset: 0xE1AB14 VA: 0xE1AB14
	// RVA: 0x1CB0074 Offset: 0x1CB0074 VA: 0x1CB0074
	public void set_AutoCompleteOnClose(bool value) { }

	// RVA: 0x1CADF44 Offset: 0x1CADF44 VA: 0x1CADF44
	protected internal int get_Top() { }

	// RVA: 0x1CB0088 Offset: 0x1CB0088 VA: 0x1CB0088
	public WriteState get_WriteState() { }

	// RVA: 0x1CB0160 Offset: 0x1CB0160 VA: 0x1CB0160
	internal string get_ContainerPath() { }

	// RVA: 0x1CB0210 Offset: 0x1CB0210 VA: 0x1CB0210
	public string get_Path() { }

	// RVA: 0x1CB032C Offset: 0x1CB032C VA: 0x1CB032C
	public Formatting get_Formatting() { }

	// RVA: 0x1CB0334 Offset: 0x1CB0334 VA: 0x1CB0334
	public void set_Formatting(Formatting value) { }

	// RVA: 0x1CB03C8 Offset: 0x1CB03C8 VA: 0x1CB03C8
	public DateFormatHandling get_DateFormatHandling() { }

	// RVA: 0x1CB03D0 Offset: 0x1CB03D0 VA: 0x1CB03D0
	public void set_DateFormatHandling(DateFormatHandling value) { }

	// RVA: 0x1CB0464 Offset: 0x1CB0464 VA: 0x1CB0464
	public DateTimeZoneHandling get_DateTimeZoneHandling() { }

	// RVA: 0x1CB046C Offset: 0x1CB046C VA: 0x1CB046C
	public void set_DateTimeZoneHandling(DateTimeZoneHandling value) { }

	// RVA: 0x1CB0500 Offset: 0x1CB0500 VA: 0x1CB0500
	public StringEscapeHandling get_StringEscapeHandling() { }

	// RVA: 0x1CB0508 Offset: 0x1CB0508 VA: 0x1CB0508
	public void set_StringEscapeHandling(StringEscapeHandling value) { }

	// RVA: 0x1CB05A8 Offset: 0x1CB05A8 VA: 0x1CB05A8 Slot: 5
	internal virtual void OnStringEscapeHandlingChanged() { }

	// RVA: 0x1CB05AC Offset: 0x1CB05AC VA: 0x1CB05AC
	public FloatFormatHandling get_FloatFormatHandling() { }

	// RVA: 0x1CB05B4 Offset: 0x1CB05B4 VA: 0x1CB05B4
	public void set_FloatFormatHandling(FloatFormatHandling value) { }

	[NullableContextAttribute] // RVA: 0xE1AB24 Offset: 0xE1AB24 VA: 0xE1AB24
	// RVA: 0x1CB0648 Offset: 0x1CB0648 VA: 0x1CB0648
	public string get_DateFormatString() { }

	[NullableContextAttribute] // RVA: 0xE1AB38 Offset: 0xE1AB38 VA: 0xE1AB38
	// RVA: 0x1CB0650 Offset: 0x1CB0650 VA: 0x1CB0650
	public void set_DateFormatString(string value) { }

	// RVA: 0x1CAF1C0 Offset: 0x1CAF1C0 VA: 0x1CAF1C0
	public CultureInfo get_Culture() { }

	// RVA: 0x1CB0658 Offset: 0x1CB0658 VA: 0x1CB0658
	public void set_Culture(CultureInfo value) { }

	// RVA: 0x1CAD7AC Offset: 0x1CAD7AC VA: 0x1CAD7AC
	protected void .ctor() { }

	// RVA: 0x1CB0660 Offset: 0x1CB0660 VA: 0x1CB0660
	internal void UpdateScopeWithFinishedValue() { }

	// RVA: 0x1CB0678 Offset: 0x1CB0678 VA: 0x1CB0678
	private void Push(JsonContainerType value) { }

	// RVA: 0x1CB078C Offset: 0x1CB078C VA: 0x1CB078C
	private JsonContainerType Pop() { }

	// RVA: 0x1CB0080 Offset: 0x1CB0080 VA: 0x1CB0080
	private JsonContainerType Peek() { }

	// RVA: 0x1CAD898 Offset: 0x1CAD898 VA: 0x1CAD898 Slot: 6
	public virtual void Close() { }

	// RVA: 0x1CB0874 Offset: 0x1CB0874 VA: 0x1CB0874 Slot: 7
	public virtual void WriteStartObject() { }

	// RVA: 0x1CB0880 Offset: 0x1CB0880 VA: 0x1CB0880 Slot: 8
	public virtual void WriteEndObject() { }

	// RVA: 0x1CB088C Offset: 0x1CB088C VA: 0x1CB088C Slot: 9
	public virtual void WriteStartArray() { }

	// RVA: 0x1CB0898 Offset: 0x1CB0898 VA: 0x1CB0898 Slot: 10
	public virtual void WriteEndArray() { }

	// RVA: 0x1CB08A0 Offset: 0x1CB08A0 VA: 0x1CB08A0 Slot: 11
	public virtual void WriteStartConstructor(string name) { }

	// RVA: 0x1CB08AC Offset: 0x1CB08AC VA: 0x1CB08AC Slot: 12
	public virtual void WriteEndConstructor() { }

	// RVA: 0x1CB08B4 Offset: 0x1CB08B4 VA: 0x1CB08B4 Slot: 13
	public virtual void WritePropertyName(string name) { }

	// RVA: 0x1CB08C4 Offset: 0x1CB08C4 VA: 0x1CB08C4 Slot: 14
	public virtual void WritePropertyName(string name, bool escape) { }

	// RVA: 0x1CB08D4 Offset: 0x1CB08D4 VA: 0x1CB08D4 Slot: 15
	public virtual void WriteEnd() { }

	// RVA: 0x1CB09E0 Offset: 0x1CB09E0 VA: 0x1CB09E0
	public void WriteToken(JsonReader reader) { }

	// RVA: 0x1CB09E8 Offset: 0x1CB09E8 VA: 0x1CB09E8
	public void WriteToken(JsonReader reader, bool writeChildren) { }

	[NullableContextAttribute] // RVA: 0xE1AB4C Offset: 0xE1AB4C VA: 0xE1AB4C
	// RVA: 0x1CB0A70 Offset: 0x1CB0A70 VA: 0x1CB0A70
	public void WriteToken(JsonToken token, object value) { }

	// RVA: 0x1CB1104 Offset: 0x1CB1104 VA: 0x1CB1104 Slot: 16
	internal virtual void WriteToken(JsonReader reader, bool writeChildren, bool writeDateConstructorAsDate, bool writeComments) { }

	// RVA: 0x1CB142C Offset: 0x1CB142C VA: 0x1CB142C
	private bool IsWriteTokenIncomplete(JsonReader reader, bool writeChildren, int initialDepth) { }

	// RVA: 0x1CB12F8 Offset: 0x1CB12F8 VA: 0x1CB12F8
	private int CalculateWriteTokenInitialDepth(JsonReader reader) { }

	// RVA: 0x1CB14A8 Offset: 0x1CB14A8 VA: 0x1CB14A8
	private int CalculateWriteTokenFinalDepth(JsonReader reader) { }

	// RVA: 0x1CB1360 Offset: 0x1CB1360 VA: 0x1CB1360
	private void WriteConstructorDate(JsonReader reader) { }

	// RVA: 0x1CB08DC Offset: 0x1CB08DC VA: 0x1CB08DC
	private void WriteEnd(JsonContainerType type) { }

	// RVA: 0x1CB0828 Offset: 0x1CB0828 VA: 0x1CB0828
	private void AutoCompleteAll() { }

	// RVA: 0x1CB150C Offset: 0x1CB150C VA: 0x1CB150C
	private JsonToken GetCloseTokenForType(JsonContainerType type) { }

	// RVA: 0x1CB15E4 Offset: 0x1CB15E4 VA: 0x1CB15E4
	private void AutoCompleteClose(JsonContainerType type) { }

	// RVA: 0x1CB16AC Offset: 0x1CB16AC VA: 0x1CB16AC
	private int CalculateLevelsToComplete(JsonContainerType type) { }

	// RVA: 0x1CB17BC Offset: 0x1CB17BC VA: 0x1CB17BC
	private void UpdateCurrentState() { }

	// RVA: 0x1CB189C Offset: 0x1CB189C VA: 0x1CB189C Slot: 17
	protected virtual void WriteEnd(JsonToken token) { }

	// RVA: 0x1CB18A0 Offset: 0x1CB18A0 VA: 0x1CB18A0 Slot: 18
	protected virtual void WriteIndent() { }

	// RVA: 0x1CB18A4 Offset: 0x1CB18A4 VA: 0x1CB18A4 Slot: 19
	protected virtual void WriteValueDelimiter() { }

	// RVA: 0x1CB18A8 Offset: 0x1CB18A8 VA: 0x1CB18A8 Slot: 20
	protected virtual void WriteIndentSpace() { }

	// RVA: 0x1CB18AC Offset: 0x1CB18AC VA: 0x1CB18AC
	internal void AutoComplete(JsonToken tokenBeingWritten) { }

	// RVA: 0x1CB1B10 Offset: 0x1CB1B10 VA: 0x1CB1B10 Slot: 21
	public virtual void WriteNull() { }

	// RVA: 0x1CB1B2C Offset: 0x1CB1B2C VA: 0x1CB1B2C Slot: 22
	public virtual void WriteUndefined() { }

	[NullableContextAttribute] // RVA: 0xE1AB60 Offset: 0xE1AB60 VA: 0xE1AB60
	// RVA: 0x1CB1B48 Offset: 0x1CB1B48 VA: 0x1CB1B48 Slot: 23
	public virtual void WriteRaw(string json) { }

	[NullableContextAttribute] // RVA: 0xE1AB74 Offset: 0xE1AB74 VA: 0xE1AB74
	// RVA: 0x1CB1B4C Offset: 0x1CB1B4C VA: 0x1CB1B4C Slot: 24
	public virtual void WriteRawValue(string json) { }

	[NullableContextAttribute] // RVA: 0xE1AB88 Offset: 0xE1AB88 VA: 0xE1AB88
	// RVA: 0x1CB1BA0 Offset: 0x1CB1BA0 VA: 0x1CB1BA0 Slot: 25
	public virtual void WriteValue(string value) { }

	// RVA: 0x1CB1BBC Offset: 0x1CB1BBC VA: 0x1CB1BBC Slot: 26
	public virtual void WriteValue(int value) { }

	[CLSCompliantAttribute] // RVA: 0xE1AB9C Offset: 0xE1AB9C VA: 0xE1AB9C
	// RVA: 0x1CB1BD8 Offset: 0x1CB1BD8 VA: 0x1CB1BD8 Slot: 27
	public virtual void WriteValue(uint value) { }

	// RVA: 0x1CB1BF4 Offset: 0x1CB1BF4 VA: 0x1CB1BF4 Slot: 28
	public virtual void WriteValue(long value) { }

	[CLSCompliantAttribute] // RVA: 0xE1ABB0 Offset: 0xE1ABB0 VA: 0xE1ABB0
	// RVA: 0x1CB1C10 Offset: 0x1CB1C10 VA: 0x1CB1C10 Slot: 29
	public virtual void WriteValue(ulong value) { }

	// RVA: 0x1CB1C2C Offset: 0x1CB1C2C VA: 0x1CB1C2C Slot: 30
	public virtual void WriteValue(float value) { }

	// RVA: 0x1CB1C48 Offset: 0x1CB1C48 VA: 0x1CB1C48 Slot: 31
	public virtual void WriteValue(double value) { }

	// RVA: 0x1CB1C64 Offset: 0x1CB1C64 VA: 0x1CB1C64 Slot: 32
	public virtual void WriteValue(bool value) { }

	// RVA: 0x1CB1C80 Offset: 0x1CB1C80 VA: 0x1CB1C80 Slot: 33
	public virtual void WriteValue(short value) { }

	[CLSCompliantAttribute] // RVA: 0xE1ABC4 Offset: 0xE1ABC4 VA: 0xE1ABC4
	// RVA: 0x1CB1C9C Offset: 0x1CB1C9C VA: 0x1CB1C9C Slot: 34
	public virtual void WriteValue(ushort value) { }

	// RVA: 0x1CB1CB8 Offset: 0x1CB1CB8 VA: 0x1CB1CB8 Slot: 35
	public virtual void WriteValue(char value) { }

	// RVA: 0x1CB1CD4 Offset: 0x1CB1CD4 VA: 0x1CB1CD4 Slot: 36
	public virtual void WriteValue(byte value) { }

	[CLSCompliantAttribute] // RVA: 0xE1ABD8 Offset: 0xE1ABD8 VA: 0xE1ABD8
	// RVA: 0x1CB1CF0 Offset: 0x1CB1CF0 VA: 0x1CB1CF0 Slot: 37
	public virtual void WriteValue(sbyte value) { }

	// RVA: 0x1CB1D0C Offset: 0x1CB1D0C VA: 0x1CB1D0C Slot: 38
	public virtual void WriteValue(Decimal value) { }

	// RVA: 0x1CB1D28 Offset: 0x1CB1D28 VA: 0x1CB1D28 Slot: 39
	public virtual void WriteValue(DateTime value) { }

	// RVA: 0x1CB1D44 Offset: 0x1CB1D44 VA: 0x1CB1D44 Slot: 40
	public virtual void WriteValue(DateTimeOffset value) { }

	// RVA: 0x1CB1D60 Offset: 0x1CB1D60 VA: 0x1CB1D60 Slot: 41
	public virtual void WriteValue(Guid value) { }

	// RVA: 0x1CB1D7C Offset: 0x1CB1D7C VA: 0x1CB1D7C Slot: 42
	public virtual void WriteValue(TimeSpan value) { }

	// RVA: 0x1CB1D98 Offset: 0x1CB1D98 VA: 0x1CB1D98 Slot: 43
	public virtual void WriteValue(Nullable<int> value) { }

	[CLSCompliantAttribute] // RVA: 0xE1ABEC Offset: 0xE1ABEC VA: 0xE1ABEC
	// RVA: 0x1CB1E1C Offset: 0x1CB1E1C VA: 0x1CB1E1C Slot: 44
	public virtual void WriteValue(Nullable<uint> value) { }

	// RVA: 0x1CB1EA0 Offset: 0x1CB1EA0 VA: 0x1CB1EA0 Slot: 45
	public virtual void WriteValue(Nullable<long> value) { }

	[CLSCompliantAttribute] // RVA: 0xE1AC00 Offset: 0xE1AC00 VA: 0xE1AC00
	// RVA: 0x1CB1F28 Offset: 0x1CB1F28 VA: 0x1CB1F28 Slot: 46
	public virtual void WriteValue(Nullable<ulong> value) { }

	// RVA: 0x1CB1FB0 Offset: 0x1CB1FB0 VA: 0x1CB1FB0 Slot: 47
	public virtual void WriteValue(Nullable<float> value) { }

	// RVA: 0x1CB2034 Offset: 0x1CB2034 VA: 0x1CB2034 Slot: 48
	public virtual void WriteValue(Nullable<double> value) { }

	// RVA: 0x1CB20C0 Offset: 0x1CB20C0 VA: 0x1CB20C0 Slot: 49
	public virtual void WriteValue(Nullable<bool> value) { }

	// RVA: 0x1CB214C Offset: 0x1CB214C VA: 0x1CB214C Slot: 50
	public virtual void WriteValue(Nullable<short> value) { }

	[CLSCompliantAttribute] // RVA: 0xE1AC14 Offset: 0xE1AC14 VA: 0xE1AC14
	// RVA: 0x1CB21D0 Offset: 0x1CB21D0 VA: 0x1CB21D0 Slot: 51
	public virtual void WriteValue(Nullable<ushort> value) { }

	// RVA: 0x1CB2254 Offset: 0x1CB2254 VA: 0x1CB2254 Slot: 52
	public virtual void WriteValue(Nullable<char> value) { }

	// RVA: 0x1CB22D8 Offset: 0x1CB22D8 VA: 0x1CB22D8 Slot: 53
	public virtual void WriteValue(Nullable<byte> value) { }

	[CLSCompliantAttribute] // RVA: 0xE1AC28 Offset: 0xE1AC28 VA: 0xE1AC28
	// RVA: 0x1CB235C Offset: 0x1CB235C VA: 0x1CB235C Slot: 54
	public virtual void WriteValue(Nullable<sbyte> value) { }

	// RVA: 0x1CB23E0 Offset: 0x1CB23E0 VA: 0x1CB23E0 Slot: 55
	public virtual void WriteValue(Nullable<Decimal> value) { }

	// RVA: 0x1CB2468 Offset: 0x1CB2468 VA: 0x1CB2468 Slot: 56
	public virtual void WriteValue(Nullable<DateTime> value) { }

	// RVA: 0x1CB24F0 Offset: 0x1CB24F0 VA: 0x1CB24F0 Slot: 57
	public virtual void WriteValue(Nullable<DateTimeOffset> value) { }

	// RVA: 0x1CB2578 Offset: 0x1CB2578 VA: 0x1CB2578 Slot: 58
	public virtual void WriteValue(Nullable<Guid> value) { }

	// RVA: 0x1CB2600 Offset: 0x1CB2600 VA: 0x1CB2600 Slot: 59
	public virtual void WriteValue(Nullable<TimeSpan> value) { }

	[NullableContextAttribute] // RVA: 0xE1AC3C Offset: 0xE1AC3C VA: 0xE1AC3C
	// RVA: 0x1CB2688 Offset: 0x1CB2688 VA: 0x1CB2688 Slot: 60
	public virtual void WriteValue(byte[] value) { }

	[NullableContextAttribute] // RVA: 0xE1AC50 Offset: 0xE1AC50 VA: 0xE1AC50
	// RVA: 0x1CB26B8 Offset: 0x1CB26B8 VA: 0x1CB26B8 Slot: 61
	public virtual void WriteValue(Uri value) { }

	[NullableContextAttribute] // RVA: 0xE1AC64 Offset: 0xE1AC64 VA: 0xE1AC64
	// RVA: 0x1CAE22C Offset: 0x1CAE22C VA: 0x1CAE22C Slot: 62
	public virtual void WriteValue(object value) { }

	[NullableContextAttribute] // RVA: 0xE1AC78 Offset: 0xE1AC78 VA: 0xE1AC78
	// RVA: 0x1CB3790 Offset: 0x1CB3790 VA: 0x1CB3790 Slot: 63
	public virtual void WriteComment(string text) { }

	// RVA: 0x1CB3798 Offset: 0x1CB3798 VA: 0x1CB3798 Slot: 4
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1CB3818 Offset: 0x1CB3818 VA: 0x1CB3818 Slot: 64
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1CB282C Offset: 0x1CB282C VA: 0x1CB282C
	internal static void WriteValue(JsonWriter writer, PrimitiveTypeCode typeCode, object value) { }

	// RVA: 0x1CB3838 Offset: 0x1CB3838 VA: 0x1CB3838
	private static void ResolveConvertibleValue(IConvertible convertible, out PrimitiveTypeCode typeCode, out object value) { }

	// RVA: 0x1CB2774 Offset: 0x1CB2774 VA: 0x1CB2774
	private static JsonWriterException CreateUnsupportedTypeException(JsonWriter writer, object value) { }

	// RVA: 0x1CB39C8 Offset: 0x1CB39C8 VA: 0x1CB39C8
	protected void SetWriteState(JsonToken token, object value) { }

	// RVA: 0x1CB0888 Offset: 0x1CB0888 VA: 0x1CB0888
	internal void InternalWriteEnd(JsonContainerType container) { }

	// RVA: 0x1CADC34 Offset: 0x1CADC34 VA: 0x1CADC34
	internal void InternalWritePropertyName(string name) { }

	// RVA: 0x1CAE4D0 Offset: 0x1CAE4D0 VA: 0x1CAE4D0
	internal void InternalWriteRaw() { }

	// RVA: 0x1CAD944 Offset: 0x1CAD944 VA: 0x1CAD944
	internal void InternalWriteStart(JsonToken token, JsonContainerType container) { }

	// RVA: 0x1CAE214 Offset: 0x1CAE214 VA: 0x1CAE214
	internal void InternalWriteValue(JsonToken token) { }

	// RVA: 0x1CAF930 Offset: 0x1CAF930 VA: 0x1CAF930
	internal void InternalWriteComment() { }
}

// Namespace: 
[NullableContextAttribute] // RVA: 0xE13174 Offset: 0xE13174 VA: 0xE13174
