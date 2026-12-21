// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 398438-398455

internal class GoogleConsumeResponseListener : AndroidJavaProxy // TypeDefIndex: 7224
{
	// Fields
	private const string k_AndroidConsumeResponseListenerClassName = "com.android.billingclient.api.ConsumeResponseListener";
	private ProductDefinition m_Product; // 0x20
	private GooglePurchase m_Purchase; // 0x28
	private Action<ProductDefinition, GooglePurchase, GoogleBillingResult, string> m_OnConsumeResponse; // 0x30

	// Methods

	// RVA: 0x1B9F81C Offset: 0x1B9F81C VA: 0x1B9F81C
	internal void .ctor(ProductDefinition product, GooglePurchase purchase, Action<ProductDefinition, GooglePurchase, GoogleBillingResult, string> onConsumeResponseAction) { }

	// RVA: 0x1B9F8B8 Offset: 0x1B9F8B8 VA: 0x1B9F8B8
	private void onConsumeResponse(AndroidJavaObject billingResult, string purchaseToken) { }
}

// Namespace: UnityEngine.Purchasing
