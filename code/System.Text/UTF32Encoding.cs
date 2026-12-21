// namespace: System.Text
// kind: class
// source: dump.cs lines 60655-60757

public sealed class UTF32Encoding : Encoding // TypeDefIndex: 467
{
	// Fields
	private bool emitUTF32ByteOrderMark; // 0x38
	private bool isThrowException; // 0x39
	private bool bigEndian; // 0x3A

	// Methods

	// RVA: 0x23877FC Offset: 0x23877FC VA: 0x23877FC
	public void .ctor() { }

	// RVA: 0x237C3CC Offset: 0x237C3CC VA: 0x237C3CC
	public void .ctor(bool bigEndian, bool byteOrderMark) { }

	// RVA: 0x2387834 Offset: 0x2387834 VA: 0x2387834
	public void .ctor(bool bigEndian, bool byteOrderMark, bool throwOnInvalidCharacters) { }

	// RVA: 0x23878B4 Offset: 0x23878B4 VA: 0x23878B4 Slot: 5
	internal override void SetDefaultFallbacks() { }

	// RVA: 0x2387960 Offset: 0x2387960 VA: 0x2387960 Slot: 12
	public override int GetByteCount(char[] chars, int index, int count) { }

	// RVA: 0x2387B34 Offset: 0x2387B34 VA: 0x2387B34 Slot: 11
	public override int GetByteCount(string s) { }

	[CLSCompliantAttribute] // RVA: 0xD98F84 Offset: 0xD98F84 VA: 0xD98F84
	// RVA: 0x2387BE4 Offset: 0x2387BE4 VA: 0x2387BE4 Slot: 13
	public override int GetByteCount(char* chars, int count) { }

	// RVA: 0x2387D00 Offset: 0x2387D00 VA: 0x2387D00 Slot: 19
	public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	// RVA: 0x2387F70 Offset: 0x2387F70 VA: 0x2387F70 Slot: 17
	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	[CLSCompliantAttribute] // RVA: 0xD98F98 Offset: 0xD98F98 VA: 0xD98F98
	// RVA: 0x2388210 Offset: 0x2388210 VA: 0x2388210 Slot: 21
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	// RVA: 0x2388374 Offset: 0x2388374 VA: 0x2388374 Slot: 22
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	[CLSCompliantAttribute] // RVA: 0xD98FAC Offset: 0xD98FAC VA: 0xD98FAC
	// RVA: 0x2388548 Offset: 0x2388548 VA: 0x2388548 Slot: 23
	public override int GetCharCount(byte* bytes, int count) { }

	// RVA: 0x2388664 Offset: 0x2388664 VA: 0x2388664 Slot: 26
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	[CLSCompliantAttribute] // RVA: 0xD98FC0 Offset: 0xD98FC0 VA: 0xD98FC0
	// RVA: 0x2388904 Offset: 0x2388904 VA: 0x2388904 Slot: 27
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	// RVA: 0x2388A68 Offset: 0x2388A68 VA: 0x2388A68 Slot: 35
	public override string GetString(byte[] bytes, int index, int count) { }

	// RVA: 0x2388C40 Offset: 0x2388C40 VA: 0x2388C40 Slot: 14
	internal override int GetByteCount(char* chars, int count, EncoderNLS encoder) { }

	// RVA: 0x2388F88 Offset: 0x2388F88 VA: 0x2388F88 Slot: 20
	internal override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS encoder) { }

	// RVA: 0x2389418 Offset: 0x2389418 VA: 0x2389418 Slot: 24
	internal override int GetCharCount(byte* bytes, int count, DecoderNLS baseDecoder) { }

	// RVA: 0x2389780 Offset: 0x2389780 VA: 0x2389780 Slot: 28
	internal override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS baseDecoder) { }

	// RVA: 0x23893FC Offset: 0x23893FC VA: 0x23893FC
	private uint GetSurrogate(char cHigh, char cLow) { }

	// RVA: 0x2389BA8 Offset: 0x2389BA8 VA: 0x2389BA8
	private char GetHighSurrogate(uint iChar) { }

	// RVA: 0x2389BBC Offset: 0x2389BBC VA: 0x2389BBC
	private char GetLowSurrogate(uint iChar) { }

	// RVA: 0x2389BC8 Offset: 0x2389BC8 VA: 0x2389BC8 Slot: 30
	public override Decoder GetDecoder() { }

	// RVA: 0x2389C2C Offset: 0x2389C2C VA: 0x2389C2C Slot: 31
	public override Encoder GetEncoder() { }

	// RVA: 0x2389C8C Offset: 0x2389C8C VA: 0x2389C8C Slot: 32
	public override int GetMaxByteCount(int charCount) { }

	// RVA: 0x2389D98 Offset: 0x2389D98 VA: 0x2389D98 Slot: 33
	public override int GetMaxCharCount(int byteCount) { }

	// RVA: 0x2389E94 Offset: 0x2389E94 VA: 0x2389E94 Slot: 6
	public override byte[] GetPreamble() { }

	// RVA: 0x2389F80 Offset: 0x2389F80 VA: 0x2389F80 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x238A078 Offset: 0x238A078 VA: 0x238A078 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: 
[Serializable]
