// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 83762-83787

public class DSASignatureFormatter : AsymmetricSignatureFormatter // TypeDefIndex: 985
{
	// Fields
	private DSA _dsaKey; // 0x10
	private string _oid; // 0x18

	// Methods

	// RVA: 0x22D1EF8 Offset: 0x22D1EF8 VA: 0x22D1EF8
	public void .ctor() { }

	// RVA: 0x22D1F88 Offset: 0x22D1F88 VA: 0x22D1F88
	public void .ctor(AsymmetricAlgorithm key) { }

	// RVA: 0x22D205C Offset: 0x22D205C VA: 0x22D205C Slot: 4
	public override void SetKey(AsymmetricAlgorithm key) { }

	// RVA: 0x22D2128 Offset: 0x22D2128 VA: 0x22D2128 Slot: 5
	public override void SetHashAlgorithm(string strName) { }

	// RVA: 0x22D21FC Offset: 0x22D21FC VA: 0x22D21FC Slot: 7
	public override byte[] CreateSignature(byte[] rgbHash) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91344 Offset: 0xD91344 VA: 0xD91344
