// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 398979-399010

internal class GooglePlayStoreRetrieveProductsService : IGooglePlayStoreRetrieveProductsService // TypeDefIndex: 7250
{
	// Fields
	private IGooglePlayStoreService m_GooglePlayStoreService; // 0x10
	private IGoogleFetchPurchases m_GoogleFetchPurchases; // 0x18
	private IStoreCallback m_StoreCallback; // 0x20

	// Methods

	// RVA: 0x1BA17C4 Offset: 0x1BA17C4 VA: 0x1BA17C4
	internal void .ctor(IGooglePlayStoreService googlePlayStoreService, IGoogleFetchPurchases googleFetchPurchases) { }

	// RVA: 0x1BA17FC Offset: 0x1BA17FC VA: 0x1BA17FC Slot: 4
	public void SetStoreCallback(IStoreCallback storeCallback) { }

	// RVA: 0x1BA1804 Offset: 0x1BA1804 VA: 0x1BA1804 Slot: 5
	public void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products) { }

	// RVA: 0x1BA1950 Offset: 0x1BA1950 VA: 0x1BA1950
	private static List<ProductDescription> MakePurchasesIntoProducts(List<ProductDescription> retrievedProducts, IEnumerable<Product> purchaseProducts) { }

	[CompilerGeneratedAttribute] // RVA: 0xE24D14 Offset: 0xE24D14 VA: 0xE24D14
	// RVA: 0x1BA1D1C Offset: 0x1BA1D1C VA: 0x1BA1D1C
	private void <RetrieveProducts>b__5_0(List<ProductDescription> retrievedProducts) { }

	[CompilerGeneratedAttribute] // RVA: 0xE24D24 Offset: 0xE24D24 VA: 0xE24D24
	// RVA: 0x1BA1E40 Offset: 0x1BA1E40 VA: 0x1BA1E40
	private void <RetrieveProducts>b__5_1() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE246A0 Offset: 0xE246A0 VA: 0xE246A0
