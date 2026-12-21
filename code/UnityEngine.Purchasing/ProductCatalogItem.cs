// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 400763-400784

public class ProductCatalogItem // TypeDefIndex: 7338
{
	// Fields
	public string id; // 0x10
	[SerializeField] // RVA: 0xE24A44 Offset: 0xE24A44 VA: 0xE24A44
	private List<StoreID> storeIDs; // 0x18
	public LocalizedProductDescription defaultDescription; // 0x20
	public Price googlePrice; // 0x28
	[SerializeField] // RVA: 0xE24A54 Offset: 0xE24A54 VA: 0xE24A54
	private List<LocalizedProductDescription> descriptions; // 0x30
	public Price udpPrice; // 0x38
	[SerializeField] // RVA: 0xE24A64 Offset: 0xE24A64 VA: 0xE24A64
	private List<ProductCatalogPayout> payouts; // 0x40

	// Methods

	// RVA: 0x1BAA568 Offset: 0x1BAA568 VA: 0x1BAA568
	public void .ctor() { }
}

// Namespace: UnityEngine.Purchasing
[Serializable]
