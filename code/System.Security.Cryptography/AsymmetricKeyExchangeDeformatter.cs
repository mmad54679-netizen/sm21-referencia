// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 82958-82982

public abstract class AsymmetricKeyExchangeDeformatter // TypeDefIndex: 960
{
	// Properties
	public abstract string Parameters { get; set; }

	// Methods

	// RVA: 0x1ED0D70 Offset: 0x1ED0D70 VA: 0x1ED0D70
	protected void .ctor() { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract string get_Parameters();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void set_Parameters(string value);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void SetKey(AsymmetricAlgorithm key);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract byte[] DecryptKeyExchange(byte[] rgb);
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91144 Offset: 0xD91144 VA: 0xD91144
