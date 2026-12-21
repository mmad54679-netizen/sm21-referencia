// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 398420-398437

internal class GoogleAcknowledgePurchaseListener : AndroidJavaProxy // TypeDefIndex: 7223
{
	// Fields
	private const string k_AndroidAcknowledgePurchaseResponseListenerClassName = "com.android.billingclient.api.AcknowledgePurchaseResponseListener";
	private Action<ProductDefinition, GooglePurchase, GoogleBillingResult> m_OnAcknowledgePurchaseResponse; // 0x20
	private ProductDefinition m_Product; // 0x28
	private GooglePurchase m_Purchase; // 0x30

	// Methods

	// RVA: 0x1B9F0A4 Offset: 0x1B9F0A4 VA: 0x1B9F0A4
	internal void .ctor(ProductDefinition product, GooglePurchase purchase, Action<ProductDefinition, GooglePurchase, GoogleBillingResult> onAcknowledgePurchaseResponseAction) { }

	// RVA: 0x1B9F140 Offset: 0x1B9F140 VA: 0x1B9F140
	private void onAcknowledgePurchaseResponse(AndroidJavaObject billingResult) { }
}

// Namespace: UnityEngine.Purchasing
