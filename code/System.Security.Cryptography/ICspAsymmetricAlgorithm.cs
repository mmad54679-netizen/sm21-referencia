// namespace: System.Security.Cryptography
// kind: interface
// source: dump.cs lines 86349-86368

public interface ICspAsymmetricAlgorithm // TypeDefIndex: 1045
{
	// Properties
	public abstract CspKeyContainerInfo CspKeyContainerInfo { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract byte[] ExportCspBlob(bool includePrivateParameters);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void ImportCspBlob(byte[] rawData);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract CspKeyContainerInfo get_CspKeyContainerInfo();
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91704 Offset: 0xD91704 VA: 0xD91704
[Serializable]
