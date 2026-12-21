// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 82983-83007

public abstract class AsymmetricKeyExchangeFormatter // TypeDefIndex: 961
{
	// Properties
	public abstract string Parameters { get; }

	// Methods

	// RVA: 0x1ED0D78 Offset: 0x1ED0D78 VA: 0x1ED0D78
	protected void .ctor() { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract string get_Parameters();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void SetKey(AsymmetricAlgorithm key);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract byte[] CreateKeyExchange(byte[] data);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract byte[] CreateKeyExchange(byte[] data, Type symAlgType);
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91158 Offset: 0xD91158 VA: 0xD91158
