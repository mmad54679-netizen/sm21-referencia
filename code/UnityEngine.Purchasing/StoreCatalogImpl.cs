// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 400488-400508

internal class StoreCatalogImpl // TypeDefIndex: 7325
{
	// Fields
	private IAsyncWebUtil m_AsyncUtil; // 0x10
	private ILogger m_Logger; // 0x18
	private string m_CatalogURL; // 0x20
	private string m_StoreName; // 0x28
	private FileReference m_cachedStoreCatalogReference; // 0x30
	private static ProfileData profile; // 0x0

	// Methods

	// RVA: 0x2B03174 Offset: 0x2B03174 VA: 0x2B03174
	public static StoreCatalogImpl CreateInstance(string storeName, string baseUrl, IAsyncWebUtil webUtil, ILogger logger, IUtil util, JSONStore baseStore) { }

	// RVA: 0x2B0332C Offset: 0x2B0332C VA: 0x2B0332C
	internal void .ctor(IAsyncWebUtil util, ILogger logger, string catalogURL, string storeName, FileReference fileReference) { }
}

// Namespace: UnityEngine.Purchasing
[AddComponentMenu] // RVA: 0xE24840 Offset: 0xE24840 VA: 0xE24840
