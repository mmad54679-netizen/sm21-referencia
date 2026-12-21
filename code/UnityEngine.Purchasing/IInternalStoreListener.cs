// namespace: UnityEngine.Purchasing
// kind: interface
// source: dump.cs lines 352534-352551

internal interface IInternalStoreListener // TypeDefIndex: 6047
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void OnInitializeFailed(InitializationFailureReason error);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void OnPurchaseFailed(Product i, PurchaseFailureReason p);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void OnInitialized(IStoreController controller);
}

// Namespace: UnityEngine.Purchasing
