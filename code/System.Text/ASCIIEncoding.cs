// namespace: System.Text
// kind: class
// source: dump.cs lines 58757-58837

public class ASCIIEncoding : Encoding // TypeDefIndex: 431
{
	// Methods

	// RVA: 0x2372E98 Offset: 0x2372E98 VA: 0x2372E98
	public void .ctor() { }

	// RVA: 0x2372F50 Offset: 0x2372F50 VA: 0x2372F50 Slot: 5
	internal override void SetDefaultFallbacks() { }

	// RVA: 0x23731CC Offset: 0x23731CC VA: 0x23731CC Slot: 12
	public override int GetByteCount(char[] chars, int index, int count) { }

	// RVA: 0x23733A0 Offset: 0x23733A0 VA: 0x23733A0 Slot: 11
	public override int GetByteCount(string chars) { }

	[CLSCompliantAttribute] // RVA: 0xD989C0 Offset: 0xD989C0 VA: 0xD989C0
	[ComVisibleAttribute] // RVA: 0xD989C0 Offset: 0xD989C0 VA: 0xD989C0
	// RVA: 0x2373450 Offset: 0x2373450 VA: 0x2373450 Slot: 13
	public override int GetByteCount(char* chars, int count) { }

	// RVA: 0x237356C Offset: 0x237356C VA: 0x237356C Slot: 19
	public override int GetBytes(string chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	// RVA: 0x23737DC Offset: 0x23737DC VA: 0x23737DC Slot: 17
	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	[CLSCompliantAttribute] // RVA: 0xD98A00 Offset: 0xD98A00 VA: 0xD98A00
	[ComVisibleAttribute] // RVA: 0xD98A00 Offset: 0xD98A00 VA: 0xD98A00
	// RVA: 0x2373A7C Offset: 0x2373A7C VA: 0x2373A7C Slot: 21
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	// RVA: 0x2373BE0 Offset: 0x2373BE0 VA: 0x2373BE0 Slot: 22
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	[CLSCompliantAttribute] // RVA: 0xD98A40 Offset: 0xD98A40 VA: 0xD98A40
	[ComVisibleAttribute] // RVA: 0xD98A40 Offset: 0xD98A40 VA: 0xD98A40
	// RVA: 0x2373DB4 Offset: 0x2373DB4 VA: 0x2373DB4 Slot: 23
	public override int GetCharCount(byte* bytes, int count) { }

	// RVA: 0x2373ED0 Offset: 0x2373ED0 VA: 0x2373ED0 Slot: 26
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	[ComVisibleAttribute] // RVA: 0xD98A80 Offset: 0xD98A80 VA: 0xD98A80
	[CLSCompliantAttribute] // RVA: 0xD98A80 Offset: 0xD98A80 VA: 0xD98A80
	// RVA: 0x2374170 Offset: 0x2374170 VA: 0x2374170 Slot: 27
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	// RVA: 0x23742D4 Offset: 0x23742D4 VA: 0x23742D4 Slot: 35
	public override string GetString(byte[] bytes, int byteIndex, int byteCount) { }

	// RVA: 0x23744AC Offset: 0x23744AC VA: 0x23744AC Slot: 14
	internal override int GetByteCount(char* chars, int charCount, EncoderNLS encoder) { }

	// RVA: 0x23748A8 Offset: 0x23748A8 VA: 0x23748A8 Slot: 20
	internal override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS encoder) { }

	// RVA: 0x2374DA0 Offset: 0x2374DA0 VA: 0x2374DA0 Slot: 24
	internal override int GetCharCount(byte* bytes, int count, DecoderNLS decoder) { }

	// RVA: 0x2374F4C Offset: 0x2374F4C VA: 0x2374F4C Slot: 28
	internal override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS decoder) { }

	// RVA: 0x2375284 Offset: 0x2375284 VA: 0x2375284 Slot: 32
	public override int GetMaxByteCount(int charCount) { }

	// RVA: 0x2375390 Offset: 0x2375390 VA: 0x2375390 Slot: 33
	public override int GetMaxCharCount(int byteCount) { }

	[ComVisibleAttribute] // RVA: 0xD98AC0 Offset: 0xD98AC0 VA: 0xD98AC0
	// RVA: 0x2375498 Offset: 0x2375498 VA: 0x2375498 Slot: 30
	public override Decoder GetDecoder() { }

	[ComVisibleAttribute] // RVA: 0xD98AD4 Offset: 0xD98AD4 VA: 0xD98AD4
	// RVA: 0x2375540 Offset: 0x2375540 VA: 0x2375540 Slot: 31
	public override Encoder GetEncoder() { }
}

// Namespace: System.Text
[ComVisibleAttribute] // RVA: 0xD8E9E0 Offset: 0xD8E9E0 VA: 0xD8E9E0
[Serializable]
