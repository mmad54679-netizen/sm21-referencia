// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 398274-398300

internal class GooglePurchaseService : IGooglePurchaseService // TypeDefIndex: 7215
{
	// Fields
	private IGoogleBillingClient m_BillingClient; // 0x10
	private IGooglePurchaseCallback m_GooglePurchaseCallback; // 0x18
	private IQuerySkuDetailsService m_QuerySkuDetailsService; // 0x20

	// Methods

	// RVA: 0x1BA2C08 Offset: 0x1BA2C08 VA: 0x1BA2C08
	internal void .ctor(IGoogleBillingClient billingClient, IGooglePurchaseCallback googlePurchaseCallback, IQuerySkuDetailsService querySkuDetailsService) { }

	// RVA: 0x1BA2C48 Offset: 0x1BA2C48 VA: 0x1BA2C48 Slot: 4
	public void Purchase(ProductDefinition product, Product oldProduct, int desiredProrationMode) { }

	// RVA: 0x1BA2D84 Offset: 0x1BA2D84 VA: 0x1BA2D84
	private void OnQuerySkuDetailsResponse(List<AndroidJavaObject> skus, ProductDefinition productToBuy, Product oldProduct, int desiredProrationMode) { }

	// RVA: 0x1BA2FA8 Offset: 0x1BA2FA8 VA: 0x1BA2FA8
	private static void VerifyAndWarnIfMoreThanOneSku(List<AndroidJavaObject> skus, AndroidJavaObject sku) { }

	// RVA: 0x1BA30FC Offset: 0x1BA30FC VA: 0x1BA30FC
	private void HandleBillingFlowResult(GoogleBillingResult billingResult, AndroidJavaObject sku) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE24620 Offset: 0xE24620 VA: 0xE24620
