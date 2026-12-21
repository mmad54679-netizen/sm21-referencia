// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 398319-398344

internal class GoogleQueryPurchasesService : IGoogleQueryPurchasesService // TypeDefIndex: 7217
{
	// Fields
	private IGoogleBillingClient m_BillingClient; // 0x10
	private IGoogleCachedQuerySkuDetailsService m_CachedQuerySkuDetailsService; // 0x18

	// Methods

	// RVA: 0x1BA4468 Offset: 0x1BA4468 VA: 0x1BA4468
	internal void .ctor(IGoogleBillingClient billingClient, IGoogleCachedQuerySkuDetailsService cachedQuerySkuDetailsService) { }

	// RVA: 0x1BA44A0 Offset: 0x1BA44A0 VA: 0x1BA44A0 Slot: 4
	public void QueryPurchases(Action<List<GooglePurchase>> onQueryPurchaseSucceed) { }

	// RVA: 0x1BA4774 Offset: 0x1BA4774 VA: 0x1BA4774
	private static void HandleOnQueryPurchaseReceived(Action<List<GooglePurchase>> onQueryPurchaseSucceed, List<GooglePurchase> googlePurchasesInSubs, List<GooglePurchase> googlePurchasesInApps) { }

	// RVA: 0x1BA45D0 Offset: 0x1BA45D0 VA: 0x1BA45D0
	private GooglePurchaseResult QueryPurchasesWithSkuType(string skuType) { }

	// RVA: 0x1BA46C8 Offset: 0x1BA46C8 VA: 0x1BA46C8
	private void HandleGooglePurchaseResult(GooglePurchaseResult purchaseResult, Action<List<GooglePurchase>> onPurchaseResult) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE24630 Offset: 0xE24630 VA: 0xE24630
