// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 84397-84436

public abstract class RC2 : SymmetricAlgorithm // TypeDefIndex: 1003
{
	// Fields
	protected int EffectiveKeySizeValue; // 0x44
	private static KeySizes[] s_legalBlockSizes; // 0x0
	private static KeySizes[] s_legalKeySizes; // 0x8

	// Properties
	public virtual int EffectiveKeySize { get; set; }
	public override int KeySize { get; set; }

	// Methods

	// RVA: 0x22D7FEC Offset: 0x22D7FEC VA: 0x22D7FEC
	protected void .ctor() { }

	// RVA: 0x22D8084 Offset: 0x22D8084 VA: 0x22D8084 Slot: 28
	public virtual int get_EffectiveKeySize() { }

	// RVA: 0x22D809C Offset: 0x22D809C VA: 0x22D809C Slot: 29
	public virtual void set_EffectiveKeySize(int value) { }

	// RVA: 0x22D817C Offset: 0x22D817C VA: 0x22D817C Slot: 16
	public override int get_KeySize() { }

	// RVA: 0x22D8184 Offset: 0x22D8184 VA: 0x22D8184 Slot: 17
	public override void set_KeySize(int value) { }

	// RVA: 0x22D8234 Offset: 0x22D8234 VA: 0x22D8234
	public static RC2 Create() { }

	// RVA: 0x22D83F8 Offset: 0x22D83F8 VA: 0x22D83F8
	public static RC2 Create(string AlgName) { }

	// RVA: 0x22D8480 Offset: 0x22D8480 VA: 0x22D8480
	private static void .cctor() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91498 Offset: 0xD91498 VA: 0xD91498
