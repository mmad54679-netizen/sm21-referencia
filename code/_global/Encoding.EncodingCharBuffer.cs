// namespace: (global)
// kind: class
// source: dump.cs lines 60036-60088

internal class Encoding.EncodingCharBuffer // TypeDefIndex: 457
{
	// Fields
	private char* chars; // 0x10
	private char* charStart; // 0x18
	private char* charEnd; // 0x20
	private int charCountResult; // 0x28
	private Encoding enc; // 0x30
	private DecoderNLS decoder; // 0x38
	private byte* byteStart; // 0x40
	private byte* byteEnd; // 0x48
	private byte* bytes; // 0x50
	private DecoderFallbackBuffer fallbackBuffer; // 0x58

	// Properties
	internal bool MoreData { get; }
	internal int BytesUsed { get; }
	internal int Count { get; }

	// Methods

	// RVA: 0x237F358 Offset: 0x237F358 VA: 0x237F358
	internal void .ctor(Encoding enc, DecoderNLS decoder, char* charStart, int charCount, byte* byteStart, int byteCount) { }

	// RVA: 0x237F408 Offset: 0x237F408 VA: 0x237F408
	internal bool AddChar(char ch, int numBytes) { }

	// RVA: 0x237F47C Offset: 0x237F47C VA: 0x237F47C
	internal bool AddChar(char ch) { }

	// RVA: 0x237F484 Offset: 0x237F484 VA: 0x237F484
	internal void AdjustBytes(int count) { }

	// RVA: 0x237F494 Offset: 0x237F494 VA: 0x237F494
	internal bool get_MoreData() { }

	// RVA: 0x237F4A4 Offset: 0x237F4A4 VA: 0x237F4A4
	internal byte GetNextByte() { }

	// RVA: 0x237F4C8 Offset: 0x237F4C8 VA: 0x237F4C8
	internal int get_BytesUsed() { }

	// RVA: 0x237F4D8 Offset: 0x237F4D8 VA: 0x237F4D8
	internal bool Fallback(byte fallbackByte) { }

	// RVA: 0x237F560 Offset: 0x237F560 VA: 0x237F560
	internal bool Fallback(byte[] byteBuffer) { }

	// RVA: 0x237F650 Offset: 0x237F650 VA: 0x237F650
	internal int get_Count() { }
}

// Namespace: 
