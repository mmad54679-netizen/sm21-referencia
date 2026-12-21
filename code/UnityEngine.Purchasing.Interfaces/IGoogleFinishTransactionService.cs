// namespace: UnityEngine.Purchasing.Interfaces
// kind: interface
// source: dump.cs lines 402032-402040

internal interface IGoogleFinishTransactionService // TypeDefIndex: 7377
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void FinishTransaction(ProductDefinition product, string purchaseToken, Action<ProductDefinition, GooglePurchase, GoogleBillingResult, string> onConsume, Action<ProductDefinition, GooglePurchase, GoogleBillingResult> onAcknowledge);
}

// Namespace: UnityEngine.Purchasing.Interfaces
