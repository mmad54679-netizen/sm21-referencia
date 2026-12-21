// namespace: System.Text
// kind: class
// source: dump.cs lines 60517-60625

public class UnicodeEncoding : Encoding // TypeDefIndex: 465
{
	// Fields
	[OptionalFieldAttribute] // RVA: 0xD95F44 Offset: 0xD95F44 VA: 0xD95F44
	internal bool isThrowException; // 0x38
	internal bool bigEndian; // 0x39
	internal bool byteOrderMark; // 0x3A
	private static readonly ulong highLowPatternMask; // 0x0

	// Methods

	// RVA: 0x2136D28 Offset: 0x2136D28 VA: 0x2136D28
	public void .ctor() { }

	// RVA: 0x2136D38 Offset: 0x2136D38 VA: 0x2136D38
	public void .ctor(bool bigEndian, bool byteOrderMark) { }

	// RVA: 0x2136D48 Offset: 0x2136D48 VA: 0x2136D48
	public void .ctor(bool bigEndian, bool byteOrderMark, bool throwOnInvalidBytes) { }

	[OnDeserializingAttribute] // RVA: 0xD98E4C Offset: 0xD98E4C VA: 0xD98E4C
	// RVA: 0x2136DD4 Offset: 0x2136DD4 VA: 0x2136DD4
	private void OnDeserializing(StreamingContext ctx) { }

	// RVA: 0x2136DDC Offset: 0x2136DDC VA: 0x2136DDC Slot: 5
	internal override void SetDefaultFallbacks() { }

	// RVA: 0x2136E98 Offset: 0x2136E98 VA: 0x2136E98 Slot: 12
	public override int GetByteCount(char[] chars, int index, int count) { }

	// RVA: 0x213706C Offset: 0x213706C VA: 0x213706C Slot: 11
	public override int GetByteCount(string s) { }

	[CLSCompliantAttribute] // RVA: 0xD98E5C Offset: 0xD98E5C VA: 0xD98E5C
	[ComVisibleAttribute] // RVA: 0xD98E5C Offset: 0xD98E5C VA: 0xD98E5C
	// RVA: 0x213711C Offset: 0x213711C VA: 0x213711C Slot: 13
	public override int GetByteCount(char* chars, int count) { }

	// RVA: 0x2137238 Offset: 0x2137238 VA: 0x2137238 Slot: 19
	public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	// RVA: 0x21374A8 Offset: 0x21374A8 VA: 0x21374A8 Slot: 17
	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	[CLSCompliantAttribute] // RVA: 0xD98E9C Offset: 0xD98E9C VA: 0xD98E9C
	[ComVisibleAttribute] // RVA: 0xD98E9C Offset: 0xD98E9C VA: 0xD98E9C
	// RVA: 0x2137748 Offset: 0x2137748 VA: 0x2137748 Slot: 21
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	// RVA: 0x21378AC Offset: 0x21378AC VA: 0x21378AC Slot: 22
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	[ComVisibleAttribute] // RVA: 0xD98EDC Offset: 0xD98EDC VA: 0xD98EDC
	[CLSCompliantAttribute] // RVA: 0xD98EDC Offset: 0xD98EDC VA: 0xD98EDC
	// RVA: 0x2137A80 Offset: 0x2137A80 VA: 0x2137A80 Slot: 23
	public override int GetCharCount(byte* bytes, int count) { }

	// RVA: 0x2137B9C Offset: 0x2137B9C VA: 0x2137B9C Slot: 26
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	[ComVisibleAttribute] // RVA: 0xD98F1C Offset: 0xD98F1C VA: 0xD98F1C
	[CLSCompliantAttribute] // RVA: 0xD98F1C Offset: 0xD98F1C VA: 0xD98F1C
	// RVA: 0x2137E3C Offset: 0x2137E3C VA: 0x2137E3C Slot: 27
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	[ComVisibleAttribute] // RVA: 0xD98F5C Offset: 0xD98F5C VA: 0xD98F5C
	// RVA: 0x2137FA0 Offset: 0x2137FA0 VA: 0x2137FA0 Slot: 35
	public override string GetString(byte[] bytes, int index, int count) { }

	// RVA: 0x2138178 Offset: 0x2138178 VA: 0x2138178 Slot: 14
	internal override int GetByteCount(char* chars, int count, EncoderNLS encoder) { }

	// RVA: 0x2138774 Offset: 0x2138774 VA: 0x2138774 Slot: 20
	internal override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS encoder) { }

	// RVA: 0x2138F74 Offset: 0x2138F74 VA: 0x2138F74 Slot: 24
	internal override int GetCharCount(byte* bytes, int count, DecoderNLS baseDecoder) { }

	// RVA: 0x21396D4 Offset: 0x21396D4 VA: 0x21396D4 Slot: 28
	internal override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS baseDecoder) { }

	[ComVisibleAttribute] // RVA: 0xD98F70 Offset: 0xD98F70 VA: 0xD98F70
	// RVA: 0x213A040 Offset: 0x213A040 VA: 0x213A040 Slot: 31
	public override Encoder GetEncoder() { }

	// RVA: 0x213A0A4 Offset: 0x213A0A4 VA: 0x213A0A4 Slot: 30
	public override Decoder GetDecoder() { }

	// RVA: 0x213A120 Offset: 0x213A120 VA: 0x213A120 Slot: 6
	public override byte[] GetPreamble() { }

	// RVA: 0x213A204 Offset: 0x213A204 VA: 0x213A204 Slot: 32
	public override int GetMaxByteCount(int charCount) { }

	// RVA: 0x213A310 Offset: 0x213A310 VA: 0x213A310 Slot: 33
	public override int GetMaxCharCount(int byteCount) { }

	// RVA: 0x213A420 Offset: 0x213A420 VA: 0x213A420 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x213A568 Offset: 0x213A568 VA: 0x213A568 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x213A608 Offset: 0x213A608 VA: 0x213A608
	private static void .cctor() { }
}

// Namespace: 
[Serializable]
