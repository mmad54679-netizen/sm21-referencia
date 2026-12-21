// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 398657-398684

internal class GooglePlayPurchaseCallback : IGooglePurchaseCallback // TypeDefIndex: 7234
{
	// Fields
	private IStoreCallback m_StoreCallback; // 0x10
	private IGooglePlayStoreExtensionsInternal m_GooglePlayStoreExtensions; // 0x18

	// Methods

	// RVA: 0x1BA06C4 Offset: 0x1BA06C4 VA: 0x1BA06C4 Slot: 4
	public void SetStoreCallback(IStoreCallback storeCallback) { }

	// RVA: 0x1BA06CC Offset: 0x1BA06CC VA: 0x1BA06CC Slot: 5
	public void SetStoreExtension(IGooglePlayStoreExtensionsInternal extensions) { }

	// RVA: 0x1BA06D4 Offset: 0x1BA06D4 VA: 0x1BA06D4 Slot: 6
	public void OnPurchaseSuccessful(string sku, string receipt, string purchaseToken) { }

	// RVA: 0x1BA07C0 Offset: 0x1BA07C0 VA: 0x1BA07C0 Slot: 7
	public void OnPurchaseFailed(PurchaseFailureDescription purchaseFailureDescription) { }

	// RVA: 0x1BA0890 Offset: 0x1BA0890 VA: 0x1BA0890 Slot: 8
	public void NotifyDeferredPurchase(string sku, string receipt, string purchaseToken) { }

	// RVA: 0x1BA097C Offset: 0x1BA097C VA: 0x1BA097C
	public void .ctor() { }
}

// Namespace: UnityEngine.Purchasing
