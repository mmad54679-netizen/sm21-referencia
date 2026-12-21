// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 398472-398510

internal class GooglePurchaseUpdatedListener : AndroidJavaProxy, IGooglePurchaseUpdatedListener // TypeDefIndex: 7226
{
	// Fields
	private const string k_AndroidPurchaseListenerClassName = "com.android.billingclient.api.PurchasesUpdatedListener";
	private IGoogleLastKnownProductService m_LastKnownProductService; // 0x20
	private IGooglePurchaseCallback m_GooglePurchaseCallback; // 0x28
	private IGoogleCachedQuerySkuDetailsService m_GoogleCachedQuerySkuDetailsService; // 0x30

	// Methods

	// RVA: 0x1BA335C Offset: 0x1BA335C VA: 0x1BA335C
	internal void .ctor(IGoogleLastKnownProductService googleLastKnownProductService, IGooglePurchaseCallback googlePurchaseCallback, IGoogleCachedQuerySkuDetailsService googleCachedQuerySkuDetailsService) { }

	// RVA: 0x1BA33F8 Offset: 0x1BA33F8 VA: 0x1BA33F8
	private void onPurchasesUpdated(AndroidJavaObject billingResult, AndroidJavaObject purchasesList) { }

	// RVA: 0x1BA3880 Offset: 0x1BA3880 VA: 0x1BA3880
	private void HandleErrorCases(GoogleBillingResult billingResult, AndroidJavaObject purchasesList) { }

	// RVA: 0x1BA353C Offset: 0x1BA353C VA: 0x1BA353C
	private void ApplyOnPurchases(AndroidJavaObject purchasesList, Action<GooglePurchase> action) { }

	// RVA: 0x1BA3BF4 Offset: 0x1BA3BF4 VA: 0x1BA3BF4
	private void ApplyOnPurchases(AndroidJavaObject purchasesList, GoogleBillingResult billingResult, Action<GooglePurchase, string> action) { }

	// RVA: 0x1BA3E84 Offset: 0x1BA3E84 VA: 0x1BA3E84
	private void OnPurchaseOk(GooglePurchase googlePurchase) { }

	// RVA: 0x1BA4158 Offset: 0x1BA4158 VA: 0x1BA4158
	private void OnPurchaseCanceled(GooglePurchase googlePurchase) { }

	// RVA: 0x1BA4254 Offset: 0x1BA4254 VA: 0x1BA4254
	private void OnPurchaseAlreadyOwned(GooglePurchase googlePurchase) { }

	// RVA: 0x1BA4350 Offset: 0x1BA4350 VA: 0x1BA4350
	private void OnPurchaseFailed(GooglePurchase googlePurchase, string debugMessage) { }
}

// Namespace: UnityEngine.Purchasing
