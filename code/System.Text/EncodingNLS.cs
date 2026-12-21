// namespace: System.Text
// kind: class
// source: dump.cs lines 60174-60222

internal abstract class EncodingNLS : Encoding // TypeDefIndex: 460
{
	// Methods

	// RVA: 0x237F9BC Offset: 0x237F9BC VA: 0x237F9BC
	protected void .ctor(int codePage) { }

	// RVA: 0x237F9C0 Offset: 0x237F9C0 VA: 0x237F9C0 Slot: 12
	public override int GetByteCount(char[] chars, int index, int count) { }

	// RVA: 0x237FB94 Offset: 0x237FB94 VA: 0x237FB94 Slot: 11
	public override int GetByteCount(string s) { }

	// RVA: 0x237FC44 Offset: 0x237FC44 VA: 0x237FC44 Slot: 13
	public override int GetByteCount(char* chars, int count) { }

	// RVA: 0x237FD60 Offset: 0x237FD60 VA: 0x237FD60 Slot: 19
	public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	// RVA: 0x237FFD0 Offset: 0x237FFD0 VA: 0x237FFD0 Slot: 17
	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	// RVA: 0x2380270 Offset: 0x2380270 VA: 0x2380270 Slot: 21
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	// RVA: 0x23803D4 Offset: 0x23803D4 VA: 0x23803D4 Slot: 22
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	// RVA: 0x23805A8 Offset: 0x23805A8 VA: 0x23805A8 Slot: 23
	public override int GetCharCount(byte* bytes, int count) { }

	// RVA: 0x23806C4 Offset: 0x23806C4 VA: 0x23806C4 Slot: 26
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	// RVA: 0x2380964 Offset: 0x2380964 VA: 0x2380964 Slot: 27
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	// RVA: 0x2380AC8 Offset: 0x2380AC8 VA: 0x2380AC8 Slot: 35
	public override string GetString(byte[] bytes, int index, int count) { }

	// RVA: 0x2380CA0 Offset: 0x2380CA0 VA: 0x2380CA0 Slot: 30
	public override Decoder GetDecoder() { }

	// RVA: 0x2380D00 Offset: 0x2380D00 VA: 0x2380D00 Slot: 31
	public override Encoder GetEncoder() { }
}

// Namespace: System.Text
[ComVisibleAttribute] // RVA: 0xD8EA30 Offset: 0xD8EA30 VA: 0xD8EA30
