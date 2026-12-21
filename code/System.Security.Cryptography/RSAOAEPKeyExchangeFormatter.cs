// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 85099-85150

public class RSAOAEPKeyExchangeFormatter : AsymmetricKeyExchangeFormatter // TypeDefIndex: 1016
{
	// Fields
	private byte[] ParameterValue; // 0x10
	private RSA _rsaKey; // 0x18
	private Nullable<bool> _rsaOverridesEncrypt; // 0x20
	private RandomNumberGenerator RngValue; // 0x28

	// Properties
	public byte[] Parameter { get; set; }
	public override string Parameters { get; }
	public RandomNumberGenerator Rng { get; set; }
	private bool OverridesEncrypt { get; }

	// Methods

	// RVA: 0x2491BFC Offset: 0x2491BFC VA: 0x2491BFC
	public void .ctor() { }

	// RVA: 0x248FAD8 Offset: 0x248FAD8 VA: 0x248FAD8
	public void .ctor(AsymmetricAlgorithm key) { }

	// RVA: 0x2491C04 Offset: 0x2491C04 VA: 0x2491C04
	public byte[] get_Parameter() { }

	// RVA: 0x2491C80 Offset: 0x2491C80 VA: 0x2491C80
	public void set_Parameter(byte[] value) { }

	// RVA: 0x2491D14 Offset: 0x2491D14 VA: 0x2491D14 Slot: 4
	public override string get_Parameters() { }

	// RVA: 0x2491D1C Offset: 0x2491D1C VA: 0x2491D1C
	public RandomNumberGenerator get_Rng() { }

	// RVA: 0x2491D24 Offset: 0x2491D24 VA: 0x2491D24
	public void set_Rng(RandomNumberGenerator value) { }

	// RVA: 0x2491D2C Offset: 0x2491D2C VA: 0x2491D2C Slot: 5
	public override void SetKey(AsymmetricAlgorithm key) { }

	// RVA: 0x2491DFC Offset: 0x2491DFC VA: 0x2491DFC Slot: 6
	public override byte[] CreateKeyExchange(byte[] rgbData) { }

	// RVA: 0x249223C Offset: 0x249223C VA: 0x249223C Slot: 7
	public override byte[] CreateKeyExchange(byte[] rgbData, Type symAlgType) { }

	// RVA: 0x2491FA4 Offset: 0x2491FA4 VA: 0x2491FA4
	private bool get_OverridesEncrypt() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91588 Offset: 0xD91588 VA: 0xD91588
