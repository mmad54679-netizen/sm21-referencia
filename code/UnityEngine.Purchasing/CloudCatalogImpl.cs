// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 400036-400073

public class CloudCatalogImpl // TypeDefIndex: 7306
{
	// Fields
	private IAsyncWebUtil m_AsyncUtil; // 0x10
	private string m_CacheFileName; // 0x18
	private ILogger m_Logger; // 0x20
	private string m_CatalogURL; // 0x28
	private string m_StoreName; // 0x30

	// Methods

	// RVA: 0x1B9A720 Offset: 0x1B9A720 VA: 0x1B9A720
	public static CloudCatalogImpl CreateInstance(string storeName) { }

	// RVA: 0x1B9AA50 Offset: 0x1B9AA50 VA: 0x1B9AA50
	internal void .ctor(IAsyncWebUtil util, string cacheFile, ILogger logger, string catalogURL, string storeName) { }

	// RVA: 0x1B9AAA4 Offset: 0x1B9AAA4 VA: 0x1B9AAA4
	public void FetchProducts(Action<HashSet<ProductDefinition>> callback) { }

	// RVA: 0x1B9AAAC Offset: 0x1B9AAAC VA: 0x1B9AAAC
	internal void FetchProducts(Action<HashSet<ProductDefinition>> callback, int delayInSeconds) { }

	// RVA: 0x1B9AC94 Offset: 0x1B9AC94 VA: 0x1B9AC94
	internal static HashSet<ProductDefinition> ParseProductsFromJSON(string json, string storeName) { }

	// RVA: 0x1B9B228 Offset: 0x1B9B228 VA: 0x1B9B228
	internal static string CamelCaseToSnakeCase(string s) { }

	// RVA: 0x1B9B3C0 Offset: 0x1B9B3C0 VA: 0x1B9B3C0
	private void TryPersistCatalog(string response) { }

	// RVA: 0x1B9B524 Offset: 0x1B9B524 VA: 0x1B9B524
	private HashSet<ProductDefinition> TryLoadCachedCatalog() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE247E0 Offset: 0xE247E0 VA: 0xE247E0
