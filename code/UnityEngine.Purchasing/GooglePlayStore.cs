// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 398685-398717

internal class GooglePlayStore : AbstractStore // TypeDefIndex: 7235
{
	// Fields
	private IGooglePlayStoreRetrieveProductsService m_RetrieveProductsService; // 0x10
	private IGooglePlayStorePurchaseService m_StorePurchaseService; // 0x18
	private IGoogleFetchPurchases m_FetchPurchases; // 0x20
	private IGooglePlayStoreFinishTransactionService m_FinishTransactionService; // 0x28
	private IGooglePurchaseCallback m_GooglePurchaseCallback; // 0x30
	private IGooglePlayStoreExtensionsInternal m_GooglePlayStoreExtensions; // 0x38
	private IUtil m_Util; // 0x40

	// Methods

	// RVA: 0x1BA0984 Offset: 0x1BA0984 VA: 0x1BA0984
	public void .ctor(IGooglePlayStoreRetrieveProductsService retrieveProductsService, IGooglePlayStorePurchaseService storePurchaseService, IGoogleFetchPurchases fetchPurchases, IGooglePlayStoreFinishTransactionService transactionService, IGooglePurchaseCallback googlePurchaseCallback, IGooglePlayStoreExtensionsInternal googlePlayStoreExtensions, IUtil util) { }

	// RVA: 0x1BA09EC Offset: 0x1BA09EC VA: 0x1BA09EC Slot: 8
	public override void Initialize(IStoreCallback callback) { }

	// RVA: 0x1BA0CD8 Offset: 0x1BA0CD8 VA: 0x1BA0CD8 Slot: 9
	public override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products) { }

	// RVA: 0x1BA0D9C Offset: 0x1BA0D9C VA: 0x1BA0D9C Slot: 10
	public override void Purchase(ProductDefinition product, string dummy) { }

	// RVA: 0x1BA0E5C Offset: 0x1BA0E5C VA: 0x1BA0E5C Slot: 11
	public override void FinishTransaction(ProductDefinition product, string transactionId) { }

	// RVA: 0x1BA0F28 Offset: 0x1BA0F28 VA: 0x1BA0F28
	public void OnPause(bool isPaused) { }
}

// Namespace: UnityEngine.Purchasing
