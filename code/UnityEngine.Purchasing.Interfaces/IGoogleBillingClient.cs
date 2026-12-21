// namespace: UnityEngine.Purchasing.Interfaces
// kind: interface
// source: dump.cs lines 402008-402031

internal interface IGoogleBillingClient // TypeDefIndex: 7376
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void StartConnection(IBillingClientStateListener billingClientStateListener);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract AndroidJavaObject QueryPurchase(string skuType);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void QuerySkuDetailsAsync(AndroidJavaObject skuDetailsParamsBuilder, SkuDetailsResponseListener listener);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract AndroidJavaObject LaunchBillingFlow(AndroidJavaObject sku, string oldSku, string oldPurchaseToken, int prorationMode);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void ConsumeAsync(string purchaseToken, ProductDefinition product, GooglePurchase googlePurchase, Action<ProductDefinition, GooglePurchase, GoogleBillingResult, string> onConsume);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void AcknowledgePurchase(string purchaseToken, ProductDefinition product, GooglePurchase googlePurchase, Action<ProductDefinition, GooglePurchase, GoogleBillingResult> onAcknowledge);
}

// Namespace: UnityEngine.Purchasing.Interfaces
