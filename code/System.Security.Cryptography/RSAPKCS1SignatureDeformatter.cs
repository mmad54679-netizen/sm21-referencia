// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 86501-86526

public class RSAPKCS1SignatureDeformatter : AsymmetricSignatureDeformatter // TypeDefIndex: 1050
{
	// Fields
	private RSA rsa; // 0x10
	private string hashName; // 0x18

	// Methods

	// RVA: 0x2492EF0 Offset: 0x2492EF0 VA: 0x2492EF0
	public void .ctor() { }

	// RVA: 0x2492EF8 Offset: 0x2492EF8 VA: 0x2492EF8
	public void .ctor(AsymmetricAlgorithm key) { }

	// RVA: 0x2492F30 Offset: 0x2492F30 VA: 0x2492F30 Slot: 5
	public override void SetHashAlgorithm(string strName) { }

	// RVA: 0x2492FC0 Offset: 0x2492FC0 VA: 0x2492FC0 Slot: 4
	public override void SetKey(AsymmetricAlgorithm key) { }

	// RVA: 0x249308C Offset: 0x249308C VA: 0x249308C Slot: 7
	public override bool VerifySignature(byte[] rgbHash, byte[] rgbSignature) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91740 Offset: 0xD91740 VA: 0xD91740
