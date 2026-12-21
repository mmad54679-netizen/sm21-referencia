// namespace: UnityEngine.Purchasing.Interfaces
// kind: interface
// source: dump.cs lines 402053-402070

internal interface IGooglePlayStoreService // TypeDefIndex: 7379
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products, Action<List<ProductDescription>> onProductsReceived, Action onRetrieveProductFailed);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void Purchase(ProductDefinition product);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void FinishTransaction(ProductDefinition product, string purchaseToken, Action<ProductDefinition, GooglePurchase, GoogleBillingResult, string> onConsume, Action<ProductDefinition, GooglePurchase, GoogleBillingResult> onAcknowledge);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void FetchPurchases(Action<List<GooglePurchase>> onQueryPurchaseSucceed);
}

// Namespace: UnityEngine.Purchasing.Interfaces
