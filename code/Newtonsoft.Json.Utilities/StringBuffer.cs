// namespace: Newtonsoft.Json.Utilities
// kind: struct
// source: dump.cs lines 381741-381799

internal struct StringBuffer // TypeDefIndex: 6858
{
	// Fields
	private char[] _buffer; // 0x0
	private int _position; // 0x8

	// Properties
	public int Position { get; set; }
	public bool IsEmpty { get; }
	public char[] InternalBuffer { get; }

	// Methods

	// RVA: 0xF4B604 Offset: 0xF4B604 VA: 0xF4B604
	public int get_Position() { }

	// RVA: 0xF4B60C Offset: 0xF4B60C VA: 0xF4B60C
	public void set_Position(int value) { }

	// RVA: 0xF4B614 Offset: 0xF4B614 VA: 0xF4B614
	public bool get_IsEmpty() { }

	// RVA: 0xF4B624 Offset: 0xF4B624 VA: 0xF4B624
	public void .ctor(IArrayPool<char> bufferPool, int initalSize) { }

	[NullableContextAttribute] // RVA: 0xE1B254 Offset: 0xE1B254 VA: 0xE1B254
	// RVA: 0xF4B654 Offset: 0xF4B654 VA: 0xF4B654
	private void .ctor(char[] buffer) { }

	// RVA: 0xF4B660 Offset: 0xF4B660 VA: 0xF4B660
	public void Append(IArrayPool<char> bufferPool, char value) { }

	[NullableContextAttribute] // RVA: 0xE1B268 Offset: 0xE1B268 VA: 0xE1B268
	// RVA: 0xF4B668 Offset: 0xF4B668 VA: 0xF4B668
	public void Append(IArrayPool<char> bufferPool, char[] buffer, int startIndex, int count) { }

	// RVA: 0xF4B670 Offset: 0xF4B670 VA: 0xF4B670
	public void Clear(IArrayPool<char> bufferPool) { }

	// RVA: 0xF4B6A8 Offset: 0xF4B6A8 VA: 0xF4B6A8
	private void EnsureSize(IArrayPool<char> bufferPool, int appendLength) { }

	[NullableContextAttribute] // RVA: 0xE1B27C Offset: 0xE1B27C VA: 0xE1B27C
	// RVA: 0xF4B6B0 Offset: 0xF4B6B0 VA: 0xF4B6B0 Slot: 3
	public override string ToString() { }

	[NullableContextAttribute] // RVA: 0xE1B290 Offset: 0xE1B290 VA: 0xE1B290
	// RVA: 0xF4B6C8 Offset: 0xF4B6C8 VA: 0xF4B6C8
	public string ToString(int start, int length) { }

	// RVA: 0xF4B6E4 Offset: 0xF4B6E4 VA: 0xF4B6E4
	public char[] get_InternalBuffer() { }
}

// Namespace: Newtonsoft.Json.Utilities
[NullableAttribute] // RVA: 0xE13C50 Offset: 0xE13C50 VA: 0xE13C50
[NullableContextAttribute] // RVA: 0xE13C50 Offset: 0xE13C50 VA: 0xE13C50
[IsReadOnlyAttribute] // RVA: 0xE13C50 Offset: 0xE13C50 VA: 0xE13C50
[DefaultMemberAttribute] // RVA: 0xE13C50 Offset: 0xE13C50 VA: 0xE13C50
