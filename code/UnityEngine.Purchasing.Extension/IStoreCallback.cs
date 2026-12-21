// namespace: UnityEngine.Purchasing.Extension
// kind: interface
// source: dump.cs lines 353425-353451

public interface IStoreCallback // TypeDefIndex: 6079
{
	// Properties
	public abstract ProductCollection products { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract ProductCollection get_products();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void OnSetupFailed(InitializationFailureReason reason);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void OnProductsRetrieved(List<ProductDescription> products);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void OnPurchaseSucceeded(string storeSpecificId, string receipt, string transactionIdentifier);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void OnAllPurchasesRetrieved(List<Product> purchasedProducts);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void OnPurchaseFailed(PurchaseFailureDescription desc);
}

// Namespace: UnityEngine.Purchasing.Extension
