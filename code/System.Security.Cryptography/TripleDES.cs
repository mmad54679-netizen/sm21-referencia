// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 85775-85815

public abstract class TripleDES : SymmetricAlgorithm // TypeDefIndex: 1035
{
	// Fields
	private static KeySizes[] s_legalBlockSizes; // 0x0
	private static KeySizes[] s_legalKeySizes; // 0x8

	// Properties
	public override byte[] Key { get; set; }

	// Methods

	// RVA: 0x249EF98 Offset: 0x249EF98 VA: 0x249EF98
	protected void .ctor() { }

	// RVA: 0x249F03C Offset: 0x249F03C VA: 0x249F03C Slot: 12
	public override byte[] get_Key() { }

	// RVA: 0x249F284 Offset: 0x249F284 VA: 0x249F284 Slot: 13
	public override void set_Key(byte[] value) { }

	// RVA: 0x249F434 Offset: 0x249F434 VA: 0x249F434
	public static TripleDES Create() { }

	// RVA: 0x249F51C Offset: 0x249F51C VA: 0x249F51C
	public static TripleDES Create(string str) { }

	// RVA: 0x249F110 Offset: 0x249F110 VA: 0x249F110
	public static bool IsWeakKey(byte[] rgbKey) { }

	// RVA: 0x249F6A0 Offset: 0x249F6A0 VA: 0x249F6A0
	private static bool EqualBytes(byte[] rgbKey, int start1, int start2, int count) { }

	// RVA: 0x249F5A4 Offset: 0x249F5A4 VA: 0x249F5A4
	private static bool IsLegalKeySize(byte[] rgbKey) { }

	// RVA: 0x249F884 Offset: 0x249F884 VA: 0x249F884
	private static void .cctor() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD9168C Offset: 0xD9168C VA: 0xD9168C
