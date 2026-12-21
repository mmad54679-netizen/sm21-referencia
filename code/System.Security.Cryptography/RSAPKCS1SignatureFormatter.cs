// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 86527-86551

public class RSAPKCS1SignatureFormatter : AsymmetricSignatureFormatter // TypeDefIndex: 1051
{
	// Fields
	private RSA rsa; // 0x10
	private string hash; // 0x18

	// Methods

	// RVA: 0x24933CC Offset: 0x24933CC VA: 0x24933CC
	public void .ctor() { }

	// RVA: 0x24933D4 Offset: 0x24933D4 VA: 0x24933D4
	public void .ctor(AsymmetricAlgorithm key) { }

	// RVA: 0x249340C Offset: 0x249340C VA: 0x249340C Slot: 7
	public override byte[] CreateSignature(byte[] rgbHash) { }

	// RVA: 0x2493534 Offset: 0x2493534 VA: 0x2493534 Slot: 5
	public override void SetHashAlgorithm(string strName) { }

	// RVA: 0x24935C4 Offset: 0x24935C4 VA: 0x24935C4 Slot: 4
	public override void SetKey(AsymmetricAlgorithm key) { }
}

// Namespace: System.Security.Cryptography
