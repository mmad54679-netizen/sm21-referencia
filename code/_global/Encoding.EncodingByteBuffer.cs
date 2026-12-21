// namespace: (global)
// kind: class
// source: dump.cs lines 60089-60142

internal class Encoding.EncodingByteBuffer // TypeDefIndex: 458
{
	// Fields
	private byte* bytes; // 0x10
	private byte* byteStart; // 0x18
	private byte* byteEnd; // 0x20
	private char* chars; // 0x28
	private char* charStart; // 0x30
	private char* charEnd; // 0x38
	private int byteCountResult; // 0x40
	private Encoding enc; // 0x48
	private EncoderNLS encoder; // 0x50
	internal EncoderFallbackBuffer fallbackBuffer; // 0x58

	// Properties
	internal bool MoreData { get; }
	internal int CharsUsed { get; }
	internal int Count { get; }

	// Methods

	// RVA: 0x237EEFC Offset: 0x237EEFC VA: 0x237EEFC
	internal void .ctor(Encoding inEncoding, EncoderNLS inEncoder, byte* inByteStart, int inByteCount, char* inCharStart, int inCharCount) { }

	// RVA: 0x237F134 Offset: 0x237F134 VA: 0x237F134
	internal bool AddByte(byte b, int moreBytesExpected) { }

	// RVA: 0x237F20C Offset: 0x237F20C VA: 0x237F20C
	internal bool AddByte(byte b1) { }

	// RVA: 0x237F214 Offset: 0x237F214 VA: 0x237F214
	internal bool AddByte(byte b1, byte b2) { }

	// RVA: 0x237F21C Offset: 0x237F21C VA: 0x237F21C
	internal bool AddByte(byte b1, byte b2, int moreBytesExpected) { }

	// RVA: 0x237F188 Offset: 0x237F188 VA: 0x237F188
	internal void MovePrevious(bool bThrow) { }

	// RVA: 0x237F274 Offset: 0x237F274 VA: 0x237F274
	internal bool get_MoreData() { }

	// RVA: 0x237F2C8 Offset: 0x237F2C8 VA: 0x237F2C8
	internal char GetNextChar() { }

	// RVA: 0x237F338 Offset: 0x237F338 VA: 0x237F338
	internal int get_CharsUsed() { }

	// RVA: 0x237F350 Offset: 0x237F350 VA: 0x237F350
	internal int get_Count() { }
}

// Namespace: System.Text
[Serializable]
