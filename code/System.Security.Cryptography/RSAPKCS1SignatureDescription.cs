// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 85595-85612

internal abstract class RSAPKCS1SignatureDescription : SignatureDescription // TypeDefIndex: 1028
{
	// Fields
	private string _hashAlgorithm; // 0x30

	// Methods

	// RVA: 0x2492D50 Offset: 0x2492D50 VA: 0x2492D50
	protected void .ctor(string hashAlgorithm, string digestAlgorithm) { }

	// RVA: 0x24931E4 Offset: 0x24931E4 VA: 0x24931E4 Slot: 4
	public sealed override AsymmetricSignatureDeformatter CreateDeformatter(AsymmetricAlgorithm key) { }

	// RVA: 0x24932D8 Offset: 0x24932D8 VA: 0x24932D8 Slot: 5
	public sealed override AsymmetricSignatureFormatter CreateFormatter(AsymmetricAlgorithm key) { }
}

// Namespace: System.Security.Cryptography
