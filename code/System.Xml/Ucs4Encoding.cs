// namespace: System.Xml
// kind: class
// source: dump.cs lines 189160-189224

internal class Ucs4Encoding : Encoding // TypeDefIndex: 1998
{
	// Fields
	internal Ucs4Decoder ucs4Decoder; // 0x38

	// Properties
	public override string WebName { get; }
	public override int CodePage { get; }
	internal static Encoding UCS4_Littleendian { get; }
	internal static Encoding UCS4_Bigendian { get; }
	internal static Encoding UCS4_2143 { get; }
	internal static Encoding UCS4_3412 { get; }

	// Methods

	// RVA: 0x1AAFB10 Offset: 0x1AAFB10 VA: 0x1AAFB10 Slot: 9
	public override string get_WebName() { }

	// RVA: 0x1AAFB1C Offset: 0x1AAFB1C VA: 0x1AAFB1C Slot: 30
	public override Decoder GetDecoder() { }

	// RVA: 0x1AAFB24 Offset: 0x1AAFB24 VA: 0x1AAFB24 Slot: 12
	public override int GetByteCount(char[] chars, int index, int count) { }

	// RVA: 0x1AAFB8C Offset: 0x1AAFB8C VA: 0x1AAFB8C Slot: 18
	public override byte[] GetBytes(string s) { }

	// RVA: 0x1AAFB94 Offset: 0x1AAFB94 VA: 0x1AAFB94 Slot: 17
	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	// RVA: 0x1AAFB9C Offset: 0x1AAFB9C VA: 0x1AAFB9C Slot: 32
	public override int GetMaxByteCount(int charCount) { }

	// RVA: 0x1AAFBA4 Offset: 0x1AAFBA4 VA: 0x1AAFBA4 Slot: 22
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	// RVA: 0x1AAFBC4 Offset: 0x1AAFBC4 VA: 0x1AAFBC4 Slot: 26
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	// RVA: 0x1AAFBE4 Offset: 0x1AAFBE4 VA: 0x1AAFBE4 Slot: 33
	public override int GetMaxCharCount(int byteCount) { }

	// RVA: 0x1AAFBFC Offset: 0x1AAFBFC VA: 0x1AAFBFC Slot: 29
	public override int get_CodePage() { }

	// RVA: 0x1AAFC04 Offset: 0x1AAFC04 VA: 0x1AAFC04 Slot: 31
	public override Encoder GetEncoder() { }

	// RVA: 0x1AAFC0C Offset: 0x1AAFC0C VA: 0x1AAFC0C
	internal static Encoding get_UCS4_Littleendian() { }

	// RVA: 0x1AAFCCC Offset: 0x1AAFCCC VA: 0x1AAFCCC
	internal static Encoding get_UCS4_Bigendian() { }

	// RVA: 0x1AAFD8C Offset: 0x1AAFD8C VA: 0x1AAFD8C
	internal static Encoding get_UCS4_2143() { }

	// RVA: 0x1AAFE4C Offset: 0x1AAFE4C VA: 0x1AAFE4C
	internal static Encoding get_UCS4_3412() { }

	// RVA: 0x1AAFF0C Offset: 0x1AAFF0C VA: 0x1AAFF0C
	public void .ctor() { }
}

// Namespace: System.Xml
