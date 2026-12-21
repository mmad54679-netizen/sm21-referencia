// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 84437-84482

public sealed class RC2CryptoServiceProvider : RC2 // TypeDefIndex: 1004
{
	// Fields
	private bool m_use40bitSalt; // 0x48
	private static KeySizes[] s_legalKeySizes; // 0x0

	// Properties
	public override int EffectiveKeySize { get; set; }
	[ComVisibleAttribute] // RVA: 0xD9C96C Offset: 0xD9C96C VA: 0xD9C96C
	public bool UseSalt { get; set; }

	// Methods

	// RVA: 0x22D828C Offset: 0x22D828C VA: 0x22D828C
	public void .ctor() { }

	// RVA: 0x22D85D8 Offset: 0x22D85D8 VA: 0x22D85D8 Slot: 28
	public override int get_EffectiveKeySize() { }

	// RVA: 0x22D85E0 Offset: 0x22D85E0 VA: 0x22D85E0 Slot: 29
	public override void set_EffectiveKeySize(int value) { }

	// RVA: 0x22D8684 Offset: 0x22D8684 VA: 0x22D8684
	public bool get_UseSalt() { }

	// RVA: 0x22D868C Offset: 0x22D868C VA: 0x22D868C
	public void set_UseSalt(bool value) { }

	// RVA: 0x22D8698 Offset: 0x22D8698 VA: 0x22D8698 Slot: 23
	public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV) { }

	// RVA: 0x22D8D14 Offset: 0x22D8D14 VA: 0x22D8D14 Slot: 25
	public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV) { }

	// RVA: 0x22D8DD4 Offset: 0x22D8DD4 VA: 0x22D8DD4 Slot: 26
	public override void GenerateKey() { }

	// RVA: 0x22D8E78 Offset: 0x22D8E78 VA: 0x22D8E78 Slot: 27
	public override void GenerateIV() { }

	// RVA: 0x22D8F0C Offset: 0x22D8F0C VA: 0x22D8F0C
	private static void .cctor() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD914AC Offset: 0xD914AC VA: 0xD914AC
