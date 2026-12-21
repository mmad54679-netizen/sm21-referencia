// namespace: System.Text
// kind: class
// source: dump.cs lines 61009-61124

public class UTF8Encoding : Encoding // TypeDefIndex: 474
{
	// Fields
	private bool emitUTF8Identifier; // 0x38
	private bool isThrowException; // 0x39

	// Methods

	// RVA: 0x2132DE8 Offset: 0x2132DE8 VA: 0x2132DE8
	public void .ctor() { }

	// RVA: 0x2132E14 Offset: 0x2132E14 VA: 0x2132E14
	public void .ctor(bool encoderShouldEmitUTF8Identifier) { }

	// RVA: 0x2132E4C Offset: 0x2132E4C VA: 0x2132E4C
	public void .ctor(bool encoderShouldEmitUTF8Identifier, bool throwOnInvalidBytes) { }

	// RVA: 0x2132EB4 Offset: 0x2132EB4 VA: 0x2132EB4 Slot: 5
	internal override void SetDefaultFallbacks() { }

	// RVA: 0x2132F70 Offset: 0x2132F70 VA: 0x2132F70 Slot: 12
	public override int GetByteCount(char[] chars, int index, int count) { }

	// RVA: 0x2133144 Offset: 0x2133144 VA: 0x2133144 Slot: 11
	public override int GetByteCount(string chars) { }

	[CLSCompliantAttribute] // RVA: 0xD99158 Offset: 0xD99158 VA: 0xD99158
	[ComVisibleAttribute] // RVA: 0xD99158 Offset: 0xD99158 VA: 0xD99158
	// RVA: 0x21331F4 Offset: 0x21331F4 VA: 0x21331F4 Slot: 13
	public override int GetByteCount(char* chars, int count) { }

	// RVA: 0x2133310 Offset: 0x2133310 VA: 0x2133310 Slot: 19
	public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	// RVA: 0x2133580 Offset: 0x2133580 VA: 0x2133580 Slot: 17
	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	[ComVisibleAttribute] // RVA: 0xD99198 Offset: 0xD99198 VA: 0xD99198
	[CLSCompliantAttribute] // RVA: 0xD99198 Offset: 0xD99198 VA: 0xD99198
	// RVA: 0x2133820 Offset: 0x2133820 VA: 0x2133820 Slot: 21
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	// RVA: 0x2133984 Offset: 0x2133984 VA: 0x2133984 Slot: 22
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	[ComVisibleAttribute] // RVA: 0xD991D8 Offset: 0xD991D8 VA: 0xD991D8
	[CLSCompliantAttribute] // RVA: 0xD991D8 Offset: 0xD991D8 VA: 0xD991D8
	// RVA: 0x2133B58 Offset: 0x2133B58 VA: 0x2133B58 Slot: 23
	public override int GetCharCount(byte* bytes, int count) { }

	// RVA: 0x2133C74 Offset: 0x2133C74 VA: 0x2133C74 Slot: 26
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	[ComVisibleAttribute] // RVA: 0xD99218 Offset: 0xD99218 VA: 0xD99218
	[CLSCompliantAttribute] // RVA: 0xD99218 Offset: 0xD99218 VA: 0xD99218
	// RVA: 0x2133F14 Offset: 0x2133F14 VA: 0x2133F14 Slot: 27
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	[ComVisibleAttribute] // RVA: 0xD99258 Offset: 0xD99258 VA: 0xD99258
	// RVA: 0x2134078 Offset: 0x2134078 VA: 0x2134078 Slot: 35
	public override string GetString(byte[] bytes, int index, int count) { }

	// RVA: 0x2134250 Offset: 0x2134250 VA: 0x2134250 Slot: 14
	internal override int GetByteCount(char* chars, int count, EncoderNLS baseEncoder) { }

	// RVA: 0x2134844 Offset: 0x2134844 VA: 0x2134844
	private static int PtrDiff(char* a, char* b) { }

	// RVA: 0x2134850 Offset: 0x2134850 VA: 0x2134850
	private static int PtrDiff(byte* a, byte* b) { }

	// RVA: 0x2134830 Offset: 0x2134830 VA: 0x2134830
	private static bool InRange(int ch, int start, int end) { }

	// RVA: 0x2134858 Offset: 0x2134858 VA: 0x2134858 Slot: 20
	internal override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS baseEncoder) { }

	// RVA: 0x2135014 Offset: 0x2135014 VA: 0x2135014 Slot: 24
	internal override int GetCharCount(byte* bytes, int count, DecoderNLS baseDecoder) { }

	// RVA: 0x213554C Offset: 0x213554C VA: 0x213554C Slot: 28
	internal override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS baseDecoder) { }

	// RVA: 0x2135D7C Offset: 0x2135D7C VA: 0x2135D7C
	private bool FallbackInvalidByteSequence(ref byte* pSrc, int ch, DecoderFallbackBuffer fallback, ref char* pTarget) { }

	// RVA: 0x2135508 Offset: 0x2135508 VA: 0x2135508
	private int FallbackInvalidByteSequence(byte* pSrc, int ch, DecoderFallbackBuffer fallback) { }

	// RVA: 0x2135DF4 Offset: 0x2135DF4 VA: 0x2135DF4
	private byte[] GetBytesUnknown(ref byte* pSrc, int ch) { }

	// RVA: 0x2136030 Offset: 0x2136030 VA: 0x2136030 Slot: 30
	public override Decoder GetDecoder() { }

	// RVA: 0x213609C Offset: 0x213609C VA: 0x213609C Slot: 31
	public override Encoder GetEncoder() { }

	// RVA: 0x2136108 Offset: 0x2136108 VA: 0x2136108 Slot: 32
	public override int GetMaxByteCount(int charCount) { }

	// RVA: 0x2136214 Offset: 0x2136214 VA: 0x2136214 Slot: 33
	public override int GetMaxCharCount(int byteCount) { }

	// RVA: 0x2136320 Offset: 0x2136320 VA: 0x2136320 Slot: 6
	public override byte[] GetPreamble() { }

	// RVA: 0x21363C8 Offset: 0x21363C8 VA: 0x21363C8 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x21364BC Offset: 0x21364BC VA: 0x21364BC Slot: 2
	public override int GetHashCode() { }
}

// Namespace: 
[Serializable]
