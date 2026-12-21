// namespace: System.Text
// kind: class
// source: dump.cs lines 58838-58906

public abstract class Decoder // TypeDefIndex: 432
{
	// Fields
	internal DecoderFallback m_fallback; // 0x10
	internal DecoderFallbackBuffer m_fallbackBuffer; // 0x18

	// Properties
	[ComVisibleAttribute] // RVA: 0xD9C384 Offset: 0xD9C384 VA: 0xD9C384
	public DecoderFallback Fallback { get; }
	[ComVisibleAttribute] // RVA: 0xD9C398 Offset: 0xD9C398 VA: 0xD9C398
	public DecoderFallbackBuffer FallbackBuffer { get; }
	internal bool InternalHasFallbackBuffer { get; }

	// Methods

	// RVA: 0x23755E8 Offset: 0x23755E8 VA: 0x23755E8
	internal void SerializeDecoder(SerializationInfo info) { }

	// RVA: 0x2375654 Offset: 0x2375654 VA: 0x2375654
	protected void .ctor() { }

	// RVA: 0x237565C Offset: 0x237565C VA: 0x237565C
	public DecoderFallback get_Fallback() { }

	// RVA: 0x2374EFC Offset: 0x2374EFC VA: 0x2374EFC
	public DecoderFallbackBuffer get_FallbackBuffer() { }

	// RVA: 0x2375664 Offset: 0x2375664 VA: 0x2375664
	internal bool get_InternalHasFallbackBuffer() { }

	[ComVisibleAttribute] // RVA: 0xD98AE8 Offset: 0xD98AE8 VA: 0xD98AE8
	// RVA: 0x2375674 Offset: 0x2375674 VA: 0x2375674 Slot: 4
	public virtual void Reset() { }

	// RVA: -1 Offset: -1 Slot: 5
	public abstract int GetCharCount(byte[] bytes, int index, int count);

	[ComVisibleAttribute] // RVA: 0xD98AFC Offset: 0xD98AFC VA: 0xD98AFC
	// RVA: 0x2375748 Offset: 0x2375748 VA: 0x2375748 Slot: 6
	public virtual int GetCharCount(byte[] bytes, int index, int count, bool flush) { }

	[ComVisibleAttribute] // RVA: 0xD98B10 Offset: 0xD98B10 VA: 0xD98B10
	[CLSCompliantAttribute] // RVA: 0xD98B10 Offset: 0xD98B10 VA: 0xD98B10
	// RVA: 0x2375754 Offset: 0x2375754 VA: 0x2375754 Slot: 7
	public virtual int GetCharCount(byte* bytes, int count, bool flush) { }

	// RVA: -1 Offset: -1 Slot: 8
	public abstract int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex);

	// RVA: 0x23758C4 Offset: 0x23758C4 VA: 0x23758C4 Slot: 9
	public virtual int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, bool flush) { }

	[CLSCompliantAttribute] // RVA: 0xD98B50 Offset: 0xD98B50 VA: 0xD98B50
	[ComVisibleAttribute] // RVA: 0xD98B50 Offset: 0xD98B50 VA: 0xD98B50
	// RVA: 0x23758D0 Offset: 0x23758D0 VA: 0x23758D0 Slot: 10
	public virtual int GetChars(byte* bytes, int byteCount, char* chars, int charCount, bool flush) { }

	[ComVisibleAttribute] // RVA: 0xD98B90 Offset: 0xD98B90 VA: 0xD98B90
	// RVA: 0x2375AFC Offset: 0x2375AFC VA: 0x2375AFC Slot: 11
	public virtual void Convert(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }

	[ComVisibleAttribute] // RVA: 0xD98BA4 Offset: 0xD98BA4 VA: 0xD98BA4
	[CLSCompliantAttribute] // RVA: 0xD98BA4 Offset: 0xD98BA4 VA: 0xD98BA4
	// RVA: 0x2375E50 Offset: 0x2375E50 VA: 0x2375E50 Slot: 12
	public virtual void Convert(byte* bytes, int byteCount, char* chars, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }
}

// Namespace: System.Text
[Serializable]
