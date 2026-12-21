// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 353607-353639

internal class iOSStoreBindings : INativeAppleStore, INativeStore // TypeDefIndex: 6086
{
	// Properties
	public string appReceipt { get; }

	// Methods

	// RVA: 0x2BD1E8C Offset: 0x2BD1E8C VA: 0x2BD1E8C Slot: 4
	public void SetUnityPurchasingCallback(UnityPurchasingCallback AsyncCallback) { }

	// RVA: 0x2BD1EEC Offset: 0x2BD1EEC VA: 0x2BD1EEC Slot: 5
	public void AddTransactionObserver() { }

	// RVA: 0x2BD1F4C Offset: 0x2BD1F4C VA: 0x2BD1F4C Slot: 8
	public void RetrieveProducts(string json) { }

	// RVA: 0x2BD1FAC Offset: 0x2BD1FAC VA: 0x2BD1FAC Slot: 9
	public void Purchase(string productJSON, string developerPayload) { }

	// RVA: 0x2BD200C Offset: 0x2BD200C VA: 0x2BD200C Slot: 10
	public void FinishTransaction(string productJSON, string transactionID) { }

	// RVA: 0x2BD206C Offset: 0x2BD206C VA: 0x2BD206C Slot: 6
	public string get_appReceipt() { }

	// RVA: 0x2BD20CC Offset: 0x2BD20CC VA: 0x2BD20CC Slot: 7
	public void InterceptPromotionalPurchases() { }

	// RVA: 0x2BD212C Offset: 0x2BD212C VA: 0x2BD212C
	public void .ctor() { }
}

// Namespace: 
