// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 86106-86172

public sealed class CspKeyContainerInfo // TypeDefIndex: 1042
{
	// Fields
	private CspParameters _params; // 0x10
	internal bool _random; // 0x18

	// Properties
	public bool Accessible { get; }
	public CryptoKeySecurity CryptoKeySecurity { get; }
	public bool Exportable { get; }
	public bool HardwareDevice { get; }
	public string KeyContainerName { get; }
	public KeyNumber KeyNumber { get; }
	public bool MachineKeyStore { get; }
	public bool Protected { get; }
	public string ProviderName { get; }
	public int ProviderType { get; }
	public bool RandomlyGenerated { get; }
	public bool Removable { get; }
	public string UniqueKeyContainerName { get; }

	// Methods

	// RVA: 0x22CCA08 Offset: 0x22CCA08 VA: 0x22CCA08
	public void .ctor(CspParameters parameters) { }

	// RVA: 0x22CCA3C Offset: 0x22CCA3C VA: 0x22CCA3C
	public bool get_Accessible() { }

	// RVA: 0x22CCA44 Offset: 0x22CCA44 VA: 0x22CCA44
	public CryptoKeySecurity get_CryptoKeySecurity() { }

	// RVA: 0x22CCA4C Offset: 0x22CCA4C VA: 0x22CCA4C
	public bool get_Exportable() { }

	// RVA: 0x22CCA54 Offset: 0x22CCA54 VA: 0x22CCA54
	public bool get_HardwareDevice() { }

	// RVA: 0x22CCA5C Offset: 0x22CCA5C VA: 0x22CCA5C
	public string get_KeyContainerName() { }

	// RVA: 0x22CCA78 Offset: 0x22CCA78 VA: 0x22CCA78
	public KeyNumber get_KeyNumber() { }

	// RVA: 0x22CCA94 Offset: 0x22CCA94 VA: 0x22CCA94
	public bool get_MachineKeyStore() { }

	// RVA: 0x22CCA9C Offset: 0x22CCA9C VA: 0x22CCA9C
	public bool get_Protected() { }

	// RVA: 0x22CCAA4 Offset: 0x22CCAA4 VA: 0x22CCAA4
	public string get_ProviderName() { }

	// RVA: 0x22CCAC0 Offset: 0x22CCAC0 VA: 0x22CCAC0
	public int get_ProviderType() { }

	// RVA: 0x22CCADC Offset: 0x22CCADC VA: 0x22CCADC
	public bool get_RandomlyGenerated() { }

	// RVA: 0x22CCAE4 Offset: 0x22CCAE4 VA: 0x22CCAE4
	public bool get_Removable() { }

	// RVA: 0x22CCAEC Offset: 0x22CCAEC VA: 0x22CCAEC
	public string get_UniqueKeyContainerName() { }
}

// Namespace: System.Security.Cryptography
