// namespace: UnityEngine.Purchasing.Interfaces
// kind: interface
// source: dump.cs lines 402071-402091

internal interface IGooglePurchaseCallback // TypeDefIndex: 7380
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void SetStoreCallback(IStoreCallback storeCallback);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void SetStoreExtension(IGooglePlayStoreExtensionsInternal extensions);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void OnPurchaseSuccessful(string sku, string receipt, string purchaseToken);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void OnPurchaseFailed(PurchaseFailureDescription purchaseFailureDescription);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void NotifyDeferredPurchase(string sku, string receipt, string purchaseToken);
}

// Namespace: UnityEngine.Purchasing.Interfaces
