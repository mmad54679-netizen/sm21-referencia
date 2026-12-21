// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 398136-398155

internal class GoogleFinishTransactionService : IGoogleFinishTransactionService // TypeDefIndex: 7209
{
	// Fields
	private IGoogleBillingClient m_BillingClient; // 0x10
	private IGoogleQueryPurchasesService m_GoogleQueryPurchasesService; // 0x18

	// Methods

	// RVA: 0x1BA0038 Offset: 0x1BA0038 VA: 0x1BA0038
	internal void .ctor(IGoogleBillingClient billingClient, IGoogleQueryPurchasesService googleQueryPurchasesService) { }

	// RVA: 0x1BA0070 Offset: 0x1BA0070 VA: 0x1BA0070 Slot: 4
	public void FinishTransaction(ProductDefinition product, string purchaseToken, Action<ProductDefinition, GooglePurchase, GoogleBillingResult, string> onConsume, Action<ProductDefinition, GooglePurchase, GoogleBillingResult> onAcknowledge) { }

	// RVA: 0x1BA01AC Offset: 0x1BA01AC VA: 0x1BA01AC
	private static Func<GooglePurchase, bool> PurchaseNeedsAcknowledgement(ProductDefinition product) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE24600 Offset: 0xE24600 VA: 0xE24600
