// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 85063-85098

public class RSAOAEPKeyExchangeDeformatter : AsymmetricKeyExchangeDeformatter // TypeDefIndex: 1015
{
	// Fields
	private RSA _rsaKey; // 0x10
	private Nullable<bool> _rsaOverridesDecrypt; // 0x18

	// Properties
	public override string Parameters { get; set; }
	private bool OverridesDecrypt { get; }

	// Methods

	// RVA: 0x2491608 Offset: 0x2491608 VA: 0x2491608
	public void .ctor() { }

	// RVA: 0x248F870 Offset: 0x248F870 VA: 0x248F870
	public void .ctor(AsymmetricAlgorithm key) { }

	// RVA: 0x2491610 Offset: 0x2491610 VA: 0x2491610 Slot: 4
	public override string get_Parameters() { }

	// RVA: 0x2491618 Offset: 0x2491618 VA: 0x2491618 Slot: 5
	public override void set_Parameters(string value) { }

	// RVA: 0x249161C Offset: 0x249161C VA: 0x249161C Slot: 7
	public override byte[] DecryptKeyExchange(byte[] rgbData) { }

	// RVA: 0x2491A3C Offset: 0x2491A3C VA: 0x2491A3C Slot: 6
	public override void SetKey(AsymmetricAlgorithm key) { }

	// RVA: 0x24917B4 Offset: 0x24917B4 VA: 0x24917B4
	private bool get_OverridesDecrypt() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91574 Offset: 0xD91574 VA: 0xD91574
