// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 353570-353602

internal class OSXStoreBindings : INativeAppleStore, INativeStore // TypeDefIndex: 6084
{
	// Properties
	public string appReceipt { get; }

	// Methods

	// RVA: 0x2BD1BE4 Offset: 0x2BD1BE4 VA: 0x2BD1BE4 Slot: 4
	public void SetUnityPurchasingCallback(UnityPurchasingCallback AsyncCallback) { }

	// RVA: 0x2BD1C44 Offset: 0x2BD1C44 VA: 0x2BD1C44 Slot: 5
	public void AddTransactionObserver() { }

	// RVA: 0x2BD1CA4 Offset: 0x2BD1CA4 VA: 0x2BD1CA4 Slot: 8
	public void RetrieveProducts(string json) { }

	// RVA: 0x2BD1D04 Offset: 0x2BD1D04 VA: 0x2BD1D04 Slot: 9
	public void Purchase(string productJSON, string developerPayload) { }

	// RVA: 0x2BD1D64 Offset: 0x2BD1D64 VA: 0x2BD1D64 Slot: 10
	public void FinishTransaction(string productJSON, string transactionID) { }

	// RVA: 0x2BD1DC4 Offset: 0x2BD1DC4 VA: 0x2BD1DC4 Slot: 6
	public string get_appReceipt() { }

	// RVA: 0x2BD1E24 Offset: 0x2BD1E24 VA: 0x2BD1E24 Slot: 7
	public void InterceptPromotionalPurchases() { }

	// RVA: 0x2BD1E84 Offset: 0x2BD1E84 VA: 0x2BD1E84
	public void .ctor() { }
}

// Namespace: 
