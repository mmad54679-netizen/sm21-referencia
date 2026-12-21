// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 85151-85194

public class RSAPKCS1KeyExchangeDeformatter : AsymmetricKeyExchangeDeformatter // TypeDefIndex: 1017
{
	// Fields
	private RSA _rsaKey; // 0x10
	private Nullable<bool> _rsaOverridesDecrypt; // 0x18
	private RandomNumberGenerator RngValue; // 0x20

	// Properties
	public RandomNumberGenerator RNG { get; set; }
	public override string Parameters { get; set; }
	private bool OverridesDecrypt { get; }

	// Methods

	// RVA: 0x2492248 Offset: 0x2492248 VA: 0x2492248
	public void .ctor() { }

	// RVA: 0x248F948 Offset: 0x248F948 VA: 0x248F948
	public void .ctor(AsymmetricAlgorithm key) { }

	// RVA: 0x2492250 Offset: 0x2492250 VA: 0x2492250
	public RandomNumberGenerator get_RNG() { }

	// RVA: 0x2492258 Offset: 0x2492258 VA: 0x2492258
	public void set_RNG(RandomNumberGenerator value) { }

	// RVA: 0x2492260 Offset: 0x2492260 VA: 0x2492260 Slot: 4
	public override string get_Parameters() { }

	// RVA: 0x2492268 Offset: 0x2492268 VA: 0x2492268 Slot: 5
	public override void set_Parameters(string value) { }

	// RVA: 0x249226C Offset: 0x249226C VA: 0x249226C Slot: 7
	public override byte[] DecryptKeyExchange(byte[] rgbIn) { }

	// RVA: 0x2492610 Offset: 0x2492610 VA: 0x2492610 Slot: 6
	public override void SetKey(AsymmetricAlgorithm key) { }

	// RVA: 0x2492460 Offset: 0x2492460 VA: 0x2492460
	private bool get_OverridesDecrypt() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD9159C Offset: 0xD9159C VA: 0xD9159C
