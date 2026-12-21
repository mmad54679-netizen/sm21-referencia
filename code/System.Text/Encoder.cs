// namespace: System.Text
// kind: class
// source: dump.cs lines 59260-59321

public abstract class Encoder // TypeDefIndex: 443
{
	// Fields
	internal EncoderFallback m_fallback; // 0x10
	internal EncoderFallbackBuffer m_fallbackBuffer; // 0x18

	// Properties
	[ComVisibleAttribute] // RVA: 0xD9C3AC Offset: 0xD9C3AC VA: 0xD9C3AC
	public EncoderFallback Fallback { get; }
	[ComVisibleAttribute] // RVA: 0xD9C3C0 Offset: 0xD9C3C0 VA: 0xD9C3C0
	public EncoderFallbackBuffer FallbackBuffer { get; }
	internal bool InternalHasFallbackBuffer { get; }

	// Methods

	// RVA: 0x2378050 Offset: 0x2378050 VA: 0x2378050
	internal void SerializeEncoder(SerializationInfo info) { }

	// RVA: 0x23780BC Offset: 0x23780BC VA: 0x23780BC
	protected void .ctor() { }

	// RVA: 0x23780C4 Offset: 0x23780C4 VA: 0x23780C4
	public EncoderFallback get_Fallback() { }

	// RVA: 0x2374804 Offset: 0x2374804 VA: 0x2374804
	public EncoderFallbackBuffer get_FallbackBuffer() { }

	// RVA: 0x23747F4 Offset: 0x23747F4 VA: 0x23747F4
	internal bool get_InternalHasFallbackBuffer() { }

	[ComVisibleAttribute] // RVA: 0xD98BE4 Offset: 0xD98BE4 VA: 0xD98BE4
	// RVA: 0x23780CC Offset: 0x23780CC VA: 0x23780CC Slot: 4
	public virtual void Reset() { }

	// RVA: -1 Offset: -1 Slot: 5
	public abstract int GetByteCount(char[] chars, int index, int count, bool flush);

	[CLSCompliantAttribute] // RVA: 0xD98BF8 Offset: 0xD98BF8 VA: 0xD98BF8
	[ComVisibleAttribute] // RVA: 0xD98BF8 Offset: 0xD98BF8 VA: 0xD98BF8
	// RVA: 0x23781A0 Offset: 0x23781A0 VA: 0x23781A0 Slot: 6
	public virtual int GetByteCount(char* chars, int count, bool flush) { }

	// RVA: -1 Offset: -1 Slot: 7
	public abstract int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, bool flush);

	[ComVisibleAttribute] // RVA: 0xD98C38 Offset: 0xD98C38 VA: 0xD98C38
	[CLSCompliantAttribute] // RVA: 0xD98C38 Offset: 0xD98C38 VA: 0xD98C38
	// RVA: 0x2378320 Offset: 0x2378320 VA: 0x2378320 Slot: 8
	public virtual int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, bool flush) { }

	[ComVisibleAttribute] // RVA: 0xD98C78 Offset: 0xD98C78 VA: 0xD98C78
	// RVA: 0x237854C Offset: 0x237854C VA: 0x237854C Slot: 9
	public virtual void Convert(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, int byteCount, bool flush, out int charsUsed, out int bytesUsed, out bool completed) { }

	[CLSCompliantAttribute] // RVA: 0xD98C8C Offset: 0xD98C8C VA: 0xD98C8C
	[ComVisibleAttribute] // RVA: 0xD98C8C Offset: 0xD98C8C VA: 0xD98C8C
	// RVA: 0x23788A0 Offset: 0x23788A0 VA: 0x23788A0 Slot: 10
	public virtual void Convert(char* chars, int charCount, byte* bytes, int byteCount, bool flush, out int charsUsed, out int bytesUsed, out bool completed) { }
}

// Namespace: System.Text
[Serializable]
