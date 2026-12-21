// namespace: UnityEngine.Purchasing.Models
// kind: class
// source: dump.cs lines 401835-401888

internal class GoogleBillingClient : IGoogleBillingClient // TypeDefIndex: 7367
{
	// Fields
	private AndroidJavaObject m_BillingClient; // 0x10
	private string m_ObfuscatedAccountId; // 0x18
	private string m_ObfuscatedProfileId; // 0x20
	private IGooglePurchaseUpdatedListener m_GooglePurchaseUpdatedListener; // 0x28

	// Methods

	// RVA: 0x1BA7620 Offset: 0x1BA7620 VA: 0x1BA7620
	private static AndroidJavaClass GetBillingFlowParamClass() { }

	// RVA: 0x1BA7688 Offset: 0x1BA7688 VA: 0x1BA7688
	private static AndroidJavaClass GetConsumeParamsClass() { }

	// RVA: 0x1BA76F0 Offset: 0x1BA76F0 VA: 0x1BA76F0
	private static AndroidJavaClass GetAcknowledgePurchaseParamsClass() { }

	// RVA: 0x1BA7758 Offset: 0x1BA7758 VA: 0x1BA7758
	private static AndroidJavaClass GetBillingClientClass() { }

	// RVA: 0x1BA77C0 Offset: 0x1BA77C0 VA: 0x1BA77C0
	internal void .ctor(IGooglePurchaseUpdatedListener googlePurchaseUpdatedListener) { }

	// RVA: 0x1BA7A7C Offset: 0x1BA7A7C VA: 0x1BA7A7C Slot: 4
	public void StartConnection(IBillingClientStateListener billingClientStateListener) { }

	// RVA: 0x1BA7B44 Offset: 0x1BA7B44 VA: 0x1BA7B44 Slot: 5
	public AndroidJavaObject QueryPurchase(string skuType) { }

	// RVA: 0x1BA7C14 Offset: 0x1BA7C14 VA: 0x1BA7C14 Slot: 6
	public void QuerySkuDetailsAsync(AndroidJavaObject skuDetailsParamsBuilder, SkuDetailsResponseListener listener) { }

	// RVA: 0x1BA7DC4 Offset: 0x1BA7DC4 VA: 0x1BA7DC4 Slot: 7
	public AndroidJavaObject LaunchBillingFlow(AndroidJavaObject sku, string oldSku, string oldPurchaseToken, int prorationMode) { }

	// RVA: 0x1BA7F00 Offset: 0x1BA7F00 VA: 0x1BA7F00
	private AndroidJavaObject MakeBillingFlowParams(AndroidJavaObject sku, string oldSku, string oldPurchaseToken, int prorationMode) { }

	// RVA: 0x1BA8358 Offset: 0x1BA8358 VA: 0x1BA8358
	private AndroidJavaObject SetObfuscatedProfileIdIfNeeded(AndroidJavaObject billingFlowParams) { }

	// RVA: 0x1BA8274 Offset: 0x1BA8274 VA: 0x1BA8274
	private AndroidJavaObject SetObfuscatedAccountIdIfNeeded(AndroidJavaObject billingFlowParams) { }

	// RVA: 0x1BA843C Offset: 0x1BA843C VA: 0x1BA843C Slot: 8
	public void ConsumeAsync(string purchaseToken, ProductDefinition product, GooglePurchase googlePurchase, Action<ProductDefinition, GooglePurchase, GoogleBillingResult, string> onConsume) { }

	// RVA: 0x1BA8740 Offset: 0x1BA8740 VA: 0x1BA8740 Slot: 9
	public void AcknowledgePurchase(string purchaseToken, ProductDefinition product, GooglePurchase googlePurchase, Action<ProductDefinition, GooglePurchase, GoogleBillingResult> onAcknowledge) { }
}

// Namespace: UnityEngine.Purchasing.Models
