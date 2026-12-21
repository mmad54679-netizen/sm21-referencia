// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 82902-82957

public abstract class AsymmetricAlgorithm : IDisposable // TypeDefIndex: 959
{
	// Fields
	protected int KeySizeValue; // 0x10
	protected KeySizes[] LegalKeySizesValue; // 0x18

	// Properties
	public virtual int KeySize { get; set; }
	public virtual KeySizes[] LegalKeySizes { get; }
	public virtual string SignatureAlgorithm { get; }
	public virtual string KeyExchangeAlgorithm { get; }

	// Methods

	// RVA: 0x1ED08E0 Offset: 0x1ED08E0 VA: 0x1ED08E0
	protected void .ctor() { }

	// RVA: 0x1ED08E8 Offset: 0x1ED08E8 VA: 0x1ED08E8 Slot: 4
	public void Dispose() { }

	// RVA: 0x1ED08EC Offset: 0x1ED08EC VA: 0x1ED08EC
	public void Clear() { }

	// RVA: 0x1ED0968 Offset: 0x1ED0968 VA: 0x1ED0968 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1ED096C Offset: 0x1ED096C VA: 0x1ED096C Slot: 6
	public virtual int get_KeySize() { }

	// RVA: 0x1ED0974 Offset: 0x1ED0974 VA: 0x1ED0974 Slot: 7
	public virtual void set_KeySize(int value) { }

	// RVA: 0x1ED0A90 Offset: 0x1ED0A90 VA: 0x1ED0A90 Slot: 8
	public virtual KeySizes[] get_LegalKeySizes() { }

	// RVA: 0x1ED0B10 Offset: 0x1ED0B10 VA: 0x1ED0B10 Slot: 9
	public virtual string get_SignatureAlgorithm() { }

	// RVA: 0x1ED0B70 Offset: 0x1ED0B70 VA: 0x1ED0B70 Slot: 10
	public virtual string get_KeyExchangeAlgorithm() { }

	// RVA: 0x1ED0BD0 Offset: 0x1ED0BD0 VA: 0x1ED0BD0
	public static AsymmetricAlgorithm Create() { }

	// RVA: 0x1ED0C2C Offset: 0x1ED0C2C VA: 0x1ED0C2C
	public static AsymmetricAlgorithm Create(string algName) { }

	// RVA: 0x1ED0CB0 Offset: 0x1ED0CB0 VA: 0x1ED0CB0 Slot: 11
	public virtual void FromXmlString(string xmlString) { }

	// RVA: 0x1ED0D10 Offset: 0x1ED0D10 VA: 0x1ED0D10 Slot: 12
	public virtual string ToXmlString(bool includePrivateParameters) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91130 Offset: 0xD91130 VA: 0xD91130
