// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 83590-83633

public abstract class DES : SymmetricAlgorithm // TypeDefIndex: 980
{
	// Fields
	private static KeySizes[] s_legalBlockSizes; // 0x0
	private static KeySizes[] s_legalKeySizes; // 0x8

	// Properties
	public override byte[] Key { get; set; }

	// Methods

	// RVA: 0x22CCEAC Offset: 0x22CCEAC VA: 0x22CCEAC
	protected void .ctor() { }

	// RVA: 0x22CCF44 Offset: 0x22CCF44 VA: 0x22CCF44 Slot: 12
	public override byte[] get_Key() { }

	// RVA: 0x22CD3DC Offset: 0x22CD3DC VA: 0x22CD3DC Slot: 13
	public override void set_Key(byte[] value) { }

	// RVA: 0x22CD5BC Offset: 0x22CD5BC VA: 0x22CD5BC
	public static DES Create() { }

	// RVA: 0x22CD704 Offset: 0x22CD704 VA: 0x22CD704
	public static DES Create(string algName) { }

	// RVA: 0x22CD040 Offset: 0x22CD040 VA: 0x22CD040
	public static bool IsWeakKey(byte[] rgbKey) { }

	// RVA: 0x22CD198 Offset: 0x22CD198 VA: 0x22CD198
	public static bool IsSemiWeakKey(byte[] rgbKey) { }

	// RVA: 0x22CD78C Offset: 0x22CD78C VA: 0x22CD78C
	private static bool IsLegalKeySize(byte[] rgbKey) { }

	// RVA: 0x22CD7AC Offset: 0x22CD7AC VA: 0x22CD7AC
	private static ulong QuadWordFromBigEndian(byte[] block) { }

	// RVA: 0x22CD850 Offset: 0x22CD850 VA: 0x22CD850
	private static void .cctor() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD912E0 Offset: 0xD912E0 VA: 0xD912E0
