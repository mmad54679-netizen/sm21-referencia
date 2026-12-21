// namespace: UnityEngine.Purchasing
// kind: interface
// source: dump.cs lines 352567-352584

public interface IStoreListener // TypeDefIndex: 6049
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void OnInitializeFailed(InitializationFailureReason error);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs purchaseEvent);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void OnInitialized(IStoreController controller, IExtensionProvider extensions);
}

// Namespace: UnityEngine.Purchasing
