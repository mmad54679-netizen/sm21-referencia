// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 83030-83052

public abstract class AsymmetricSignatureFormatter // TypeDefIndex: 963
{
	// Methods

	// RVA: 0x1ED0E60 Offset: 0x1ED0E60 VA: 0x1ED0E60
	protected void .ctor() { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void SetKey(AsymmetricAlgorithm key);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void SetHashAlgorithm(string strName);

	// RVA: 0x1ED0E68 Offset: 0x1ED0E68 VA: 0x1ED0E68 Slot: 6
	public virtual byte[] CreateSignature(HashAlgorithm hash) { }

	// RVA: -1 Offset: -1 Slot: 7
	public abstract byte[] CreateSignature(byte[] rgbHash);
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91180 Offset: 0xD91180 VA: 0xD91180
[Serializable]
