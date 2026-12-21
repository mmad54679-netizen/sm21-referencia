// namespace: UnityEngine.Purchasing
// kind: interface
// source: dump.cs lines 338108-338128

internal interface INativeAppleStore : INativeStore // TypeDefIndex: 5647
{
	// Properties
	public abstract string appReceipt { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void SetUnityPurchasingCallback(UnityPurchasingCallback AsyncCallback);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void AddTransactionObserver();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract string get_appReceipt();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void InterceptPromotionalPurchases();
}

// Namespace: 
