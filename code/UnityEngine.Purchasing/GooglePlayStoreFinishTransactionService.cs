// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 398929-398963

internal class GooglePlayStoreFinishTransactionService : IGooglePlayStoreFinishTransactionService // TypeDefIndex: 7248
{
	// Fields
	private HashSet<string> m_ProcessedPurchaseToken; // 0x10
	private IGooglePlayStoreService m_GooglePlayStoreService; // 0x18
	private IStoreCallback m_StoreCallback; // 0x20

	// Methods

	// RVA: 0x1BA10DC Offset: 0x1BA10DC VA: 0x1BA10DC
	internal void .ctor(IGooglePlayStoreService googlePlayStoreService) { }

	// RVA: 0x1BA115C Offset: 0x1BA115C VA: 0x1BA115C Slot: 4
	public void SetStoreCallback(IStoreCallback storeCallback) { }

	// RVA: 0x1BA1164 Offset: 0x1BA1164 VA: 0x1BA1164 Slot: 5
	public void FinishTransaction(ProductDefinition product, string purchaseToken) { }

	// RVA: 0x1BA12A4 Offset: 0x1BA12A4 VA: 0x1BA12A4 Slot: 6
	public void OnConsume(ProductDefinition product, GooglePurchase googlePurchase, GoogleBillingResult billingResult, string purchaseToken) { }

	// RVA: 0x1BA1588 Offset: 0x1BA1588 VA: 0x1BA1588 Slot: 7
	public void OnAcknowledge(ProductDefinition product, GooglePurchase googlePurchase, GoogleBillingResult billingResult) { }

	// RVA: 0x1BA12A8 Offset: 0x1BA12A8 VA: 0x1BA12A8 Slot: 8
	public void HandleFinishTransaction(ProductDefinition product, GooglePurchase googlePurchase, GoogleBillingResult billingResult, string purchaseToken) { }

	// RVA: 0x1BA15A0 Offset: 0x1BA15A0 VA: 0x1BA15A0
	private void CallPurchaseSucceededUpdateReceipt(ProductDefinition product, GooglePurchase googlePurchase, string purchaseToken) { }

	// RVA: 0x1BA16A0 Offset: 0x1BA16A0 VA: 0x1BA16A0
	private static bool IsResponseCodeInRecoverableState(GoogleBillingResult billingResult) { }
}

// Namespace: UnityEngine.Purchasing
