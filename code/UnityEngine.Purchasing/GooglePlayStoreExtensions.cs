// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 398718-398738

internal class GooglePlayStoreExtensions : IGooglePlayStoreExtensions, IStoreExtension, IGooglePlayStoreExtensionsInternal // TypeDefIndex: 7236
{
	// Fields
	private IGooglePlayStoreService m_GooglePlayStoreService; // 0x10
	private IGooglePlayStoreFinishTransactionService m_GooglePlayStoreFinishTransactionService; // 0x18
	private IStoreCallback m_StoreCallback; // 0x20
	private Action<Product> m_DeferredPurchaseAction; // 0x28

	// Methods

	// RVA: 0x1BA0FFC Offset: 0x1BA0FFC VA: 0x1BA0FFC
	internal void .ctor(IGooglePlayStoreService googlePlayStoreService, IGooglePlayStoreFinishTransactionService googlePlayStoreFinishTransactionService) { }

	// RVA: 0x1BA1034 Offset: 0x1BA1034 VA: 0x1BA1034 Slot: 4
	public void SetStoreCallback(IStoreCallback storeCallback) { }

	// RVA: 0x1BA103C Offset: 0x1BA103C VA: 0x1BA103C Slot: 5
	public void NotifyDeferredPurchase(string productId, string receipt, string transactionId) { }
}

// Namespace: UnityEngine.Purchasing
