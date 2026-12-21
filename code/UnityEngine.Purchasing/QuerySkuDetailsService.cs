// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 398527-398573

internal class QuerySkuDetailsService : IQuerySkuDetailsService // TypeDefIndex: 7228
{
	// Fields
	private List<AndroidJavaClass> m_CachedQueriedSku; // 0x10
	private IGoogleBillingClient m_BillingClient; // 0x18
	private IGoogleCachedQuerySkuDetailsService m_GoogleCachedQuerySkuDetailsService; // 0x20
	private int m_NumberReceivedCallbacks; // 0x28
	private List<AndroidJavaObject> m_QueriedSkuDetails; // 0x30

	// Methods

	// RVA: 0x1BACEA8 Offset: 0x1BACEA8 VA: 0x1BACEA8
	private static AndroidJavaClass GetSkuDetailsParamClass() { }

	// RVA: 0x1BA2B20 Offset: 0x1BA2B20 VA: 0x1BA2B20
	internal void .ctor(IGoogleBillingClient billingClient, IGoogleCachedQuerySkuDetailsService googleCachedQuerySkuDetailsService) { }

	// RVA: 0x1BACF10 Offset: 0x1BACF10 VA: 0x1BACF10 Slot: 4
	public void QueryAsyncSku(ProductDefinition product, Action<List<AndroidJavaObject>> onSkuDetailsResponse) { }

	// RVA: 0x1BAD014 Offset: 0x1BAD014 VA: 0x1BAD014 Slot: 5
	public void QueryAsyncSku(ReadOnlyCollection<ProductDefinition> products, Action<List<ProductDescription>> onSkuDetailsResponse) { }

	// RVA: 0x1BACFD8 Offset: 0x1BACFD8 VA: 0x1BACFD8 Slot: 6
	public void QueryAsyncSku(ReadOnlyCollection<ProductDefinition> products, Action<List<AndroidJavaObject>> onSkuDetailsResponse) { }

	// RVA: 0x1BAD0E4 Offset: 0x1BAD0E4 VA: 0x1BAD0E4
	private void QueryInAppsAsync(ReadOnlyCollection<ProductDefinition> products, Action<List<AndroidJavaObject>> onSkuDetailsResponse) { }

	// RVA: 0x1BAD2B8 Offset: 0x1BAD2B8 VA: 0x1BAD2B8
	private void QuerySubsAsync(ReadOnlyCollection<ProductDefinition> products, Action<List<AndroidJavaObject>> onSkuDetailsResponse) { }

	// RVA: 0x1BAD48C Offset: 0x1BAD48C VA: 0x1BAD48C
	private void QuerySkuDetails(List<string> skus, string type, Action<List<AndroidJavaObject>> onSkuDetailsResponse) { }

	// RVA: 0x1BAD824 Offset: 0x1BAD824 VA: 0x1BAD824
	private void ConsolidateOnSkuDetailsReceived(AndroidJavaObject javaBillingResult, AndroidJavaObject skuDetails, Action<List<AndroidJavaObject>> onSkuDetailsResponse) { }

	// RVA: 0x1BAD988 Offset: 0x1BAD988 VA: 0x1BAD988
	private void AddToQueriedSkuDetails(AndroidJavaObject skusDetails) { }

	// RVA: 0x1BADB80 Offset: 0x1BADB80 VA: 0x1BADB80
	private void Clear() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE24650 Offset: 0xE24650 VA: 0xE24650
