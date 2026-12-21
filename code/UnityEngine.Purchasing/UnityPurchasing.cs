// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 353237-353252

public abstract class UnityPurchasing // TypeDefIndex: 6070
{
	// Methods

	// RVA: 0x2B6911C Offset: 0x2B6911C VA: 0x2B6911C
	public static void Initialize(IStoreListener listener, ConfigurationBuilder builder) { }

	// RVA: 0x2B691F0 Offset: 0x2B691F0 VA: 0x2B691F0
	internal static void Initialize(IStoreListener listener, ConfigurationBuilder builder, ILogger logger, string persistentDatapath, IUnityAnalytics analytics, ICatalogProvider catalog) { }

	// RVA: 0x2B6939C Offset: 0x2B6939C VA: 0x2B6939C
	internal static void FetchAndMergeProducts(bool useCatalog, HashSet<ProductDefinition> localProductSet, ICatalogProvider catalog, Action<HashSet<ProductDefinition>> callback) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE0475C Offset: 0xE0475C VA: 0xE0475C
