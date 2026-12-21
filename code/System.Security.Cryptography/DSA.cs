// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 83672-83735

public abstract class DSA : AsymmetricAlgorithm // TypeDefIndex: 983
{
	// Methods

	// RVA: 0x22CF17C Offset: 0x22CF17C VA: 0x22CF17C
	protected void .ctor() { }

	// RVA: 0x22CF184 Offset: 0x22CF184 VA: 0x22CF184
	public static DSA Create() { }

	// RVA: 0x22CF230 Offset: 0x22CF230 VA: 0x22CF230
	public static DSA Create(string algName) { }

	// RVA: -1 Offset: -1 Slot: 13
	public abstract byte[] CreateSignature(byte[] rgbHash);

	// RVA: -1 Offset: -1 Slot: 14
	public abstract bool VerifySignature(byte[] rgbHash, byte[] rgbSignature);

	// RVA: 0x22CF2B8 Offset: 0x22CF2B8 VA: 0x22CF2B8 Slot: 15
	protected virtual byte[] HashData(byte[] data, int offset, int count, HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x22CF378 Offset: 0x22CF378 VA: 0x22CF378 Slot: 16
	protected virtual byte[] HashData(Stream data, HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x22CF3BC Offset: 0x22CF3BC VA: 0x22CF3BC
	public byte[] SignData(byte[] data, HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x22CF46C Offset: 0x22CF46C VA: 0x22CF46C Slot: 17
	public virtual byte[] SignData(byte[] data, int offset, int count, HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x22CF654 Offset: 0x22CF654 VA: 0x22CF654 Slot: 18
	public virtual byte[] SignData(Stream data, HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x22CF738 Offset: 0x22CF738 VA: 0x22CF738
	public bool VerifyData(byte[] data, byte[] signature, HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x22CF7F8 Offset: 0x22CF7F8 VA: 0x22CF7F8 Slot: 19
	public virtual bool VerifyData(byte[] data, int offset, int count, byte[] signature, HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x22CF988 Offset: 0x22CF988 VA: 0x22CF988 Slot: 20
	public virtual bool VerifyData(Stream data, byte[] signature, HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x22CFA9C Offset: 0x22CFA9C VA: 0x22CFA9C Slot: 11
	public override void FromXmlString(string xmlString) { }

	// RVA: 0x22D00F0 Offset: 0x22D00F0 VA: 0x22D00F0 Slot: 12
	public override string ToXmlString(bool includePrivateParameters) { }

	// RVA: -1 Offset: -1 Slot: 21
	public abstract DSAParameters ExportParameters(bool includePrivateParameters);

	// RVA: -1 Offset: -1 Slot: 22
	public abstract void ImportParameters(DSAParameters parameters);

	// RVA: 0x22CF2FC Offset: 0x22CF2FC VA: 0x22CF2FC
	private static Exception DerivedClassMustOverride() { }

	// RVA: 0x22CF5CC Offset: 0x22CF5CC VA: 0x22CF5CC
	internal static Exception HashAlgorithmNameNullOrEmpty() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD9131C Offset: 0xD9131C VA: 0xD9131C
