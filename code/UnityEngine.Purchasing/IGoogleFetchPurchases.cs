// namespace: UnityEngine.Purchasing
// kind: interface
// source: dump.cs lines 398759-398773

internal interface IGoogleFetchPurchases // TypeDefIndex: 7240
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void SetStoreCallback(IStoreCallback storeCallback);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void FetchPurchases();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void FetchPurchases(Action<List<Product>> onQueryPurchaseSucceed);
}

// Namespace: UnityEngine.Purchasing
