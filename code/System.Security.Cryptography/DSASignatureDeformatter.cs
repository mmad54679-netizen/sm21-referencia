// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 83736-83761

public class DSASignatureDeformatter : AsymmetricSignatureDeformatter // TypeDefIndex: 984
{
	// Fields
	private DSA _dsaKey; // 0x10
	private string _oid; // 0x18

	// Methods

	// RVA: 0x22D1A50 Offset: 0x22D1A50 VA: 0x22D1A50
	public void .ctor() { }

	// RVA: 0x22D1AE0 Offset: 0x22D1AE0 VA: 0x22D1AE0
	public void .ctor(AsymmetricAlgorithm key) { }

	// RVA: 0x22D1BB4 Offset: 0x22D1BB4 VA: 0x22D1BB4 Slot: 4
	public override void SetKey(AsymmetricAlgorithm key) { }

	// RVA: 0x22D1C80 Offset: 0x22D1C80 VA: 0x22D1C80 Slot: 5
	public override void SetHashAlgorithm(string strName) { }

	// RVA: 0x22D1D54 Offset: 0x22D1D54 VA: 0x22D1D54 Slot: 7
	public override bool VerifySignature(byte[] rgbHash, byte[] rgbSignature) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91330 Offset: 0xD91330 VA: 0xD91330
