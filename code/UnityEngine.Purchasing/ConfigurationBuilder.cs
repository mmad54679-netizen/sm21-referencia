// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 352487-352525

public class ConfigurationBuilder // TypeDefIndex: 6044
{
	// Fields
	private PurchasingFactory m_Factory; // 0x10
	private HashSet<ProductDefinition> m_Products; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE0477C Offset: 0xE0477C VA: 0xE0477C
	private bool <useCatalogProvider>k__BackingField; // 0x20

	// Properties
	public bool useCatalogProvider { get; }
	public HashSet<ProductDefinition> products { get; }
	internal PurchasingFactory factory { get; }

	// Methods

	// RVA: 0x2B65800 Offset: 0x2B65800 VA: 0x2B65800
	internal void .ctor(PurchasingFactory factory) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0493C Offset: 0xE0493C VA: 0xE0493C
	// RVA: 0x2B65884 Offset: 0x2B65884 VA: 0x2B65884
	public bool get_useCatalogProvider() { }

	// RVA: 0x2B6588C Offset: 0x2B6588C VA: 0x2B6588C
	public HashSet<ProductDefinition> get_products() { }

	// RVA: 0x2B65894 Offset: 0x2B65894 VA: 0x2B65894
	internal PurchasingFactory get_factory() { }

	// RVA: 0x2B6589C Offset: 0x2B6589C VA: 0x2B6589C
	public static ConfigurationBuilder Instance(IPurchasingModule first, IPurchasingModule[] rest) { }

	// RVA: 0x2B65AF8 Offset: 0x2B65AF8 VA: 0x2B65AF8
	public ConfigurationBuilder AddProduct(string id, ProductType type, IDs storeIDs) { }

	// RVA: 0x2B65B00 Offset: 0x2B65B00 VA: 0x2B65B00
	public ConfigurationBuilder AddProduct(string id, ProductType type, IDs storeIDs, IEnumerable<PayoutDefinition> payouts) { }
}

// Namespace: UnityEngine.Purchasing
