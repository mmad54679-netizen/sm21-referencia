// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 85195-85238

public class RSAPKCS1KeyExchangeFormatter : AsymmetricKeyExchangeFormatter // TypeDefIndex: 1018
{
	// Fields
	private RandomNumberGenerator RngValue; // 0x10
	private RSA _rsaKey; // 0x18
	private Nullable<bool> _rsaOverridesEncrypt; // 0x20

	// Properties
	public override string Parameters { get; }
	public RandomNumberGenerator Rng { get; set; }
	private bool OverridesEncrypt { get; }

	// Methods

	// RVA: 0x24926E0 Offset: 0x24926E0 VA: 0x24926E0
	public void .ctor() { }

	// RVA: 0x248FBB0 Offset: 0x248FBB0 VA: 0x248FBB0
	public void .ctor(AsymmetricAlgorithm key) { }

	// RVA: 0x24926E8 Offset: 0x24926E8 VA: 0x24926E8 Slot: 4
	public override string get_Parameters() { }

	// RVA: 0x2492730 Offset: 0x2492730 VA: 0x2492730
	public RandomNumberGenerator get_Rng() { }

	// RVA: 0x2492738 Offset: 0x2492738 VA: 0x2492738
	public void set_Rng(RandomNumberGenerator value) { }

	// RVA: 0x2492740 Offset: 0x2492740 VA: 0x2492740 Slot: 5
	public override void SetKey(AsymmetricAlgorithm key) { }

	// RVA: 0x2492810 Offset: 0x2492810 VA: 0x2492810 Slot: 6
	public override byte[] CreateKeyExchange(byte[] rgbData) { }

	// RVA: 0x2492CE8 Offset: 0x2492CE8 VA: 0x2492CE8 Slot: 7
	public override byte[] CreateKeyExchange(byte[] rgbData, Type symAlgType) { }

	// RVA: 0x2492B38 Offset: 0x2492B38 VA: 0x2492B38
	private bool get_OverridesEncrypt() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD915B0 Offset: 0xD915B0 VA: 0xD915B0
