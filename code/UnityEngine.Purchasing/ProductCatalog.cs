// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 400785-400819

public class ProductCatalog // TypeDefIndex: 7339
{
	// Fields
	private static IProductCatalogImpl instance; // 0x0
	[SerializeField] // RVA: 0xE24A74 Offset: 0xE24A74 VA: 0xE24A74
	private List<ProductCatalogItem> products; // 0x10

	// Properties
	public ICollection<ProductCatalogItem> allProducts { get; }

	// Methods

	// RVA: 0x1BAA28C Offset: 0x1BAA28C VA: 0x1BAA28C
	public ICollection<ProductCatalogItem> get_allProducts() { }

	// RVA: 0x1BAA294 Offset: 0x1BAA294 VA: 0x1BAA294
	internal static void Initialize() { }

	// RVA: 0x1BAA344 Offset: 0x1BAA344 VA: 0x1BAA344
	public static void Initialize(IProductCatalogImpl productCatalogImpl) { }

	// RVA: 0x1BAA398 Offset: 0x1BAA398 VA: 0x1BAA398
	public static ProductCatalog Deserialize(string catalogJSON) { }

	// RVA: 0x1BAA3E8 Offset: 0x1BAA3E8 VA: 0x1BAA3E8
	public static ProductCatalog FromTextAsset(TextAsset asset) { }

	// RVA: 0x1B9E3F8 Offset: 0x1B9E3F8 VA: 0x1B9E3F8
	public static ProductCatalog LoadDefaultCatalog() { }

	// RVA: 0x1BAA408 Offset: 0x1BAA408 VA: 0x1BAA408
	public void .ctor() { }
}

// Namespace: UnityEngine.Purchasing
