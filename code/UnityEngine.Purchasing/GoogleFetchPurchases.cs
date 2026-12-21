// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 398862-398891

internal class GoogleFetchPurchases : IGoogleFetchPurchases // TypeDefIndex: 7245
{
	// Fields
	private IGooglePlayStoreService m_GooglePlayStoreService; // 0x10
	private IGooglePlayStoreFinishTransactionService m_TransactionService; // 0x18
	private IStoreCallback m_StoreCallback; // 0x20

	// Methods

	// RVA: 0x1B9F95C Offset: 0x1B9F95C VA: 0x1B9F95C
	internal void .ctor(IGooglePlayStoreService googlePlayStoreService, IGooglePlayStoreFinishTransactionService transactionService) { }

	// RVA: 0x1B9F994 Offset: 0x1B9F994 VA: 0x1B9F994 Slot: 4
	public void SetStoreCallback(IStoreCallback storeCallback) { }

	// RVA: 0x1B9F99C Offset: 0x1B9F99C VA: 0x1B9F99C Slot: 5
	public void FetchPurchases() { }

	// RVA: 0x1B9FA90 Offset: 0x1B9FA90 VA: 0x1B9FA90 Slot: 6
	public void FetchPurchases(Action<List<Product>> onQueryPurchaseSucceed) { }

	// RVA: 0x1B9FBB4 Offset: 0x1B9FBB4 VA: 0x1B9FBB4
	private List<Product> FillProductsWithPurchases(IEnumerable<GooglePurchase> purchases) { }

	// RVA: 0x1B9FE4C Offset: 0x1B9FE4C VA: 0x1B9FE4C
	private void OnFetchedPurchase(List<GooglePurchase> purchases) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE24680 Offset: 0xE24680 VA: 0xE24680
