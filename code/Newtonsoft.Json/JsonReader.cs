// namespace: Newtonsoft.Json
// kind: class
// source: dump.cs lines 376513-376764

public abstract class JsonReader : IDisposable // TypeDefIndex: 6756
{
	// Fields
	private JsonToken _tokenType; // 0x10
	private object _value; // 0x18
	internal char _quoteChar; // 0x20
	internal JsonReader.State _currentState; // 0x24
	private JsonPosition _currentPosition; // 0x28
	private CultureInfo _culture; // 0x40
	private DateTimeZoneHandling _dateTimeZoneHandling; // 0x48
	private Nullable<int> _maxDepth; // 0x4C
	private bool _hasExceededMaxDepth; // 0x54
	internal DateParseHandling _dateParseHandling; // 0x58
	internal FloatParseHandling _floatParseHandling; // 0x5C
	private string _dateFormatString; // 0x60
	private List<JsonPosition> _stack; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE15B88 Offset: 0xE15B88 VA: 0xE15B88
	private bool <CloseInput>k__BackingField; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xE15B98 Offset: 0xE15B98 VA: 0xE15B98
	private bool <SupportMultipleContent>k__BackingField; // 0x71

	// Properties
	protected JsonReader.State CurrentState { get; }
	public bool CloseInput { get; set; }
	public bool SupportMultipleContent { get; set; }
	public DateTimeZoneHandling DateTimeZoneHandling { get; set; }
	public DateParseHandling DateParseHandling { get; set; }
	public FloatParseHandling FloatParseHandling { get; set; }
	public string DateFormatString { get; set; }
	public Nullable<int> MaxDepth { get; set; }
	public virtual JsonToken TokenType { get; }
	public virtual object Value { get; }
	public virtual Type ValueType { get; }
	public virtual int Depth { get; }
	[NullableAttribute] // RVA: 0xE2170C Offset: 0xE2170C VA: 0xE2170C
	public virtual string Path { get; }
	[NullableAttribute] // RVA: 0xE21720 Offset: 0xE21720 VA: 0xE21720
	public CultureInfo Culture { get; set; }

	// Methods

	// RVA: 0x1A56544 Offset: 0x1A56544 VA: 0x1A56544
	protected JsonReader.State get_CurrentState() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A64C Offset: 0xE1A64C VA: 0xE1A64C
	// RVA: 0x1A5654C Offset: 0x1A5654C VA: 0x1A5654C
	public bool get_CloseInput() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A65C Offset: 0xE1A65C VA: 0xE1A65C
	// RVA: 0x1A56554 Offset: 0x1A56554 VA: 0x1A56554
	public void set_CloseInput(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A66C Offset: 0xE1A66C VA: 0xE1A66C
	// RVA: 0x1A56560 Offset: 0x1A56560 VA: 0x1A56560
	public bool get_SupportMultipleContent() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A67C Offset: 0xE1A67C VA: 0xE1A67C
	// RVA: 0x1A56568 Offset: 0x1A56568 VA: 0x1A56568
	public void set_SupportMultipleContent(bool value) { }

	// RVA: 0x1A56574 Offset: 0x1A56574 VA: 0x1A56574
	public DateTimeZoneHandling get_DateTimeZoneHandling() { }

	// RVA: 0x1A5657C Offset: 0x1A5657C VA: 0x1A5657C
	public void set_DateTimeZoneHandling(DateTimeZoneHandling value) { }

	// RVA: 0x1A56610 Offset: 0x1A56610 VA: 0x1A56610
	public DateParseHandling get_DateParseHandling() { }

	// RVA: 0x1A56618 Offset: 0x1A56618 VA: 0x1A56618
	public void set_DateParseHandling(DateParseHandling value) { }

	// RVA: 0x1A566AC Offset: 0x1A566AC VA: 0x1A566AC
	public FloatParseHandling get_FloatParseHandling() { }

	// RVA: 0x1A566B4 Offset: 0x1A566B4 VA: 0x1A566B4
	public void set_FloatParseHandling(FloatParseHandling value) { }

	// RVA: 0x1A56748 Offset: 0x1A56748 VA: 0x1A56748
	public string get_DateFormatString() { }

	// RVA: 0x1A56750 Offset: 0x1A56750 VA: 0x1A56750
	public void set_DateFormatString(string value) { }

	// RVA: 0x1A56758 Offset: 0x1A56758 VA: 0x1A56758
	public Nullable<int> get_MaxDepth() { }

	// RVA: 0x1A56760 Offset: 0x1A56760 VA: 0x1A56760
	public void set_MaxDepth(Nullable<int> value) { }

	// RVA: 0x1A56808 Offset: 0x1A56808 VA: 0x1A56808 Slot: 5
	public virtual JsonToken get_TokenType() { }

	// RVA: 0x1A56810 Offset: 0x1A56810 VA: 0x1A56810 Slot: 6
	public virtual object get_Value() { }

	// RVA: 0x1A56818 Offset: 0x1A56818 VA: 0x1A56818 Slot: 7
	public virtual Type get_ValueType() { }

	// RVA: 0x1A5682C Offset: 0x1A5682C VA: 0x1A5682C Slot: 8
	public virtual int get_Depth() { }

	[NullableContextAttribute] // RVA: 0xE1A68C Offset: 0xE1A68C VA: 0xE1A68C
	// RVA: 0x1A568B0 Offset: 0x1A568B0 VA: 0x1A568B0 Slot: 9
	public virtual string get_Path() { }

	[NullableContextAttribute] // RVA: 0xE1A6A0 Offset: 0xE1A6A0 VA: 0xE1A6A0
	// RVA: 0x1A569C8 Offset: 0x1A569C8 VA: 0x1A569C8
	public CultureInfo get_Culture() { }

	[NullableContextAttribute] // RVA: 0xE1A6B4 Offset: 0xE1A6B4 VA: 0xE1A6B4
	// RVA: 0x1A56A40 Offset: 0x1A56A40 VA: 0x1A56A40
	public void set_Culture(CultureInfo value) { }

	// RVA: 0x1A56A48 Offset: 0x1A56A48 VA: 0x1A56A48
	internal JsonPosition GetPosition(int depth) { }

	// RVA: 0x1A56AE4 Offset: 0x1A56AE4 VA: 0x1A56AE4
	protected void .ctor() { }

	// RVA: 0x1A56B28 Offset: 0x1A56B28 VA: 0x1A56B28
	private void Push(JsonContainerType value) { }

	// RVA: 0x1A56D58 Offset: 0x1A56D58 VA: 0x1A56D58
	private JsonContainerType Pop() { }

	// RVA: 0x1A56E2C Offset: 0x1A56E2C VA: 0x1A56E2C
	private JsonContainerType Peek() { }

	// RVA: -1 Offset: -1 Slot: 10
	public abstract bool Read();

	// RVA: 0x1A56E34 Offset: 0x1A56E34 VA: 0x1A56E34 Slot: 11
	public virtual Nullable<int> ReadAsInt32() { }

	// RVA: 0x1A57408 Offset: 0x1A57408 VA: 0x1A57408
	internal Nullable<int> ReadInt32String(string s) { }

	// RVA: 0x1A5757C Offset: 0x1A5757C VA: 0x1A5757C Slot: 12
	public virtual string ReadAsString() { }

	// RVA: 0x1A577E8 Offset: 0x1A577E8 VA: 0x1A577E8 Slot: 13
	public virtual byte[] ReadAsBytes() { }

	[NullableContextAttribute] // RVA: 0xE1A6C8 Offset: 0xE1A6C8 VA: 0xE1A6C8
	// RVA: 0x1A57DD0 Offset: 0x1A57DD0 VA: 0x1A57DD0
	internal byte[] ReadArrayIntoByteArray() { }

	[NullableContextAttribute] // RVA: 0xE1A6DC Offset: 0xE1A6DC VA: 0xE1A6DC
	// RVA: 0x1A57EDC Offset: 0x1A57EDC VA: 0x1A57EDC
	private bool ReadArrayElementIntoByteArrayReportDone(List<byte> buffer) { }

	// RVA: 0x1A580A0 Offset: 0x1A580A0 VA: 0x1A580A0 Slot: 14
	public virtual Nullable<double> ReadAsDouble() { }

	// RVA: 0x1A58350 Offset: 0x1A58350 VA: 0x1A58350
	internal Nullable<double> ReadDoubleString(string s) { }

	// RVA: 0x1A584E0 Offset: 0x1A584E0 VA: 0x1A584E0 Slot: 15
	public virtual Nullable<bool> ReadAsBoolean() { }

	// RVA: 0x1A587BC Offset: 0x1A587BC VA: 0x1A587BC
	internal Nullable<bool> ReadBooleanString(string s) { }

	// RVA: 0x1A58938 Offset: 0x1A58938 VA: 0x1A58938 Slot: 16
	public virtual Nullable<Decimal> ReadAsDecimal() { }

	// RVA: 0x1A58CEC Offset: 0x1A58CEC VA: 0x1A58CEC
	internal Nullable<Decimal> ReadDecimalString(string s) { }

	// RVA: 0x1A58EEC Offset: 0x1A58EEC VA: 0x1A58EEC Slot: 17
	public virtual Nullable<DateTime> ReadAsDateTime() { }

	// RVA: 0x1A5912C Offset: 0x1A5912C VA: 0x1A5912C
	internal Nullable<DateTime> ReadDateTimeString(string s) { }

	// RVA: 0x1A59378 Offset: 0x1A59378 VA: 0x1A59378 Slot: 18
	public virtual Nullable<DateTimeOffset> ReadAsDateTimeOffset() { }

	// RVA: 0x1A595C4 Offset: 0x1A595C4 VA: 0x1A595C4
	internal Nullable<DateTimeOffset> ReadDateTimeOffsetString(string s) { }

	// RVA: 0x1A57D64 Offset: 0x1A57D64 VA: 0x1A57D64
	internal void ReaderReadAndAssert() { }

	[NullableContextAttribute] // RVA: 0xE1A6F0 Offset: 0xE1A6F0 VA: 0xE1A6F0
	// RVA: 0x1A597C8 Offset: 0x1A597C8 VA: 0x1A597C8
	internal JsonReaderException CreateUnexpectedEndException() { }

	// RVA: 0x1A57BA4 Offset: 0x1A57BA4 VA: 0x1A57BA4
	internal void ReadIntoWrappedTypeObject() { }

	// RVA: 0x1A47DC4 Offset: 0x1A47DC4 VA: 0x1A47DC4
	public void Skip() { }

	// RVA: 0x1A57ED0 Offset: 0x1A57ED0 VA: 0x1A57ED0
	protected void SetToken(JsonToken newToken) { }

	// RVA: 0x1A5981C Offset: 0x1A5981C VA: 0x1A5981C
	protected void SetToken(JsonToken newToken, object value) { }

	// RVA: 0x1A572B0 Offset: 0x1A572B0 VA: 0x1A572B0
	protected void SetToken(JsonToken newToken, object value, bool updateIndex) { }

	// RVA: 0x1A59958 Offset: 0x1A59958 VA: 0x1A59958
	internal void SetPostValueState(bool updateIndex) { }

	// RVA: 0x1A56D38 Offset: 0x1A56D38 VA: 0x1A56D38
	private void UpdateScopeWithFinishedValue() { }

	// RVA: 0x1A59824 Offset: 0x1A59824 VA: 0x1A59824
	private void ValidateEnd(JsonToken endToken) { }

	// RVA: 0x1A59A98 Offset: 0x1A59A98 VA: 0x1A59A98
	protected void SetStateBasedOnCurrent() { }

	// RVA: 0x1A59994 Offset: 0x1A59994 VA: 0x1A59994
	private void SetFinished() { }

	// RVA: 0x1A599BC Offset: 0x1A599BC VA: 0x1A599BC
	private JsonContainerType GetTypeForCloseToken(JsonToken token) { }

	// RVA: 0x1A59BB0 Offset: 0x1A59BB0 VA: 0x1A59BB0 Slot: 4
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1A59C30 Offset: 0x1A59C30 VA: 0x1A59C30 Slot: 19
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1A59C54 Offset: 0x1A59C54 VA: 0x1A59C54 Slot: 20
	public virtual void Close() { }

	// RVA: 0x1A43B7C Offset: 0x1A43B7C VA: 0x1A43B7C
	internal void ReadAndAssert() { }

	// RVA: 0x1A47D3C Offset: 0x1A47D3C VA: 0x1A47D3C
	internal void ReadForTypeAndAssert(JsonContract contract, bool hasConverter) { }

	// RVA: 0x1A59C68 Offset: 0x1A59C68 VA: 0x1A59C68
	internal bool ReadForType(JsonContract contract, bool hasConverter) { }

	// RVA: 0x1A59F00 Offset: 0x1A59F00 VA: 0x1A59F00
	internal bool ReadAndMoveToContent() { }

	// RVA: 0x1A46FD4 Offset: 0x1A46FD4 VA: 0x1A46FD4
	internal bool MoveToContent() { }

	// RVA: 0x1A571A8 Offset: 0x1A571A8 VA: 0x1A571A8
	private JsonToken GetContentToken() { }
}

// Namespace: 
[NullableContextAttribute] // RVA: 0xE12F6C Offset: 0xE12F6C VA: 0xE12F6C
