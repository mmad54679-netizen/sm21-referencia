// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 398209-398260

internal class GooglePlayStoreService : IGooglePlayStoreService // TypeDefIndex: 7213
{
	// Fields
	private IGoogleBillingClient m_BillingClient; // 0x10
	private bool m_IsConnectedToGoogle; // 0x18
	private bool m_HasConnectionAttempted; // 0x19
	private IQuerySkuDetailsService m_QuerySkuDetailsService; // 0x20
	private Queue<ProductDescriptionQuery> m_ProductsToQuery; // 0x28
	private Queue<Action<List<GooglePurchase>>> m_OnPurchaseSucceededQueue; // 0x30
	private IGooglePurchaseService m_GooglePurchaseService; // 0x38
	private IGoogleFinishTransactionService m_GoogleFinishTransactionService; // 0x40
	private IGoogleQueryPurchasesService m_GoogleQueryPurchasesService; // 0x48
	private IGooglePriceChangeService m_GooglePriceChangeService; // 0x50
	private IGoogleLastKnownProductService m_GoogleLastKnownProductService; // 0x58

	// Methods

	// RVA: 0x1BA2008 Offset: 0x1BA2008 VA: 0x1BA2008
	internal void .ctor(IGoogleBillingClient billingClient, IQuerySkuDetailsService querySkuDetailsService, IGooglePurchaseService purchaseService, IGoogleFinishTransactionService finishTransactionService, IGoogleQueryPurchasesService queryPurchasesService, IBillingClientStateListener billingClientStateListener, IGooglePriceChangeService priceChangeService, IGoogleLastKnownProductService lastKnownProductService) { }

	// RVA: 0x1BA2100 Offset: 0x1BA2100 VA: 0x1BA2100
	private void InitConnectionWithGooglePlay(IBillingClientStateListener billingClientStateListener) { }

	// RVA: 0x1BA22F0 Offset: 0x1BA22F0 VA: 0x1BA22F0
	private void OnConnected() { }

	// RVA: 0x1BA231C Offset: 0x1BA231C VA: 0x1BA231C
	private void DequeueQueryProducts() { }

	// RVA: 0x1BA2448 Offset: 0x1BA2448 VA: 0x1BA2448
	private void DequeueFetchPurchases() { }

	// RVA: 0x1BA25B4 Offset: 0x1BA25B4 VA: 0x1BA25B4
	private void OnDisconnected() { }

	// RVA: 0x1BA25C0 Offset: 0x1BA25C0 VA: 0x1BA25C0 Slot: 4
	public void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products, Action<List<ProductDescription>> onProductsReceived, Action onRetrieveProductFailed) { }

	// RVA: 0x1BA274C Offset: 0x1BA274C VA: 0x1BA274C Slot: 5
	public void Purchase(ProductDefinition product) { }

	// RVA: 0x1BA2758 Offset: 0x1BA2758 VA: 0x1BA2758 Slot: 8
	public void Purchase(ProductDefinition product, Product oldProduct, int desiredProrationMode) { }

	// RVA: 0x1BA28B0 Offset: 0x1BA28B0 VA: 0x1BA28B0 Slot: 6
	public void FinishTransaction(ProductDefinition product, string purchaseToken, Action<ProductDefinition, GooglePurchase, GoogleBillingResult, string> onConsume, Action<ProductDefinition, GooglePurchase, GoogleBillingResult> onAcknowledge) { }

	// RVA: 0x1BA24C4 Offset: 0x1BA24C4 VA: 0x1BA24C4 Slot: 7
	public void FetchPurchases(Action<List<GooglePurchase>> onQueryPurchaseSucceed) { }
}

// Namespace: UnityEngine.Purchasing
