// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 83008-83029

public abstract class AsymmetricSignatureDeformatter // TypeDefIndex: 962
{
	// Methods

	// RVA: 0x1ED0D80 Offset: 0x1ED0D80 VA: 0x1ED0D80
	protected void .ctor() { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void SetKey(AsymmetricAlgorithm key);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void SetHashAlgorithm(string strName);

	// RVA: 0x1ED0D88 Offset: 0x1ED0D88 VA: 0x1ED0D88 Slot: 6
	public virtual bool VerifySignature(HashAlgorithm hash, byte[] rgbSignature) { }

	// RVA: -1 Offset: -1 Slot: 7
	public abstract bool VerifySignature(byte[] rgbHash, byte[] rgbSignature);
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD9116C Offset: 0xD9116C VA: 0xD9116C
