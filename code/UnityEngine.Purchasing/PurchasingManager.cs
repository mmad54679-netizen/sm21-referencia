// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 353025-353119

internal class PurchasingManager : IStoreCallback, IStoreController // TypeDefIndex: 6063
{
	// Fields
	private IStore m_Store; // 0x10
	private IInternalStoreListener m_Listener; // 0x18
	private ILogger m_Logger; // 0x20
	private TransactionLog m_TransactionLog; // 0x28
	private string m_StoreName; // 0x30
	private Action m_AdditionalProductsCallback; // 0x38
	private Action<InitializationFailureReason> m_AdditionalProductsFailCallback; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE048AC Offset: 0xE048AC VA: 0xE048AC
	private bool <useTransactionLog>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE048BC Offset: 0xE048BC VA: 0xE048BC
	private ProductCollection <products>k__BackingField; // 0x50
	private bool initialized; // 0x58

	// Properties
	public bool useTransactionLog { get; set; }
	public ProductCollection products { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE04B4C Offset: 0xE04B4C VA: 0xE04B4C
	// RVA: 0x2B66BCC Offset: 0x2B66BCC VA: 0x2B66BCC Slot: 12
	public bool get_useTransactionLog() { }

	[CompilerGeneratedAttribute] // RVA: 0xE04B5C Offset: 0xE04B5C VA: 0xE04B5C
	// RVA: 0x2B66BD4 Offset: 0x2B66BD4 VA: 0x2B66BD4 Slot: 13
	public void set_useTransactionLog(bool value) { }

	// RVA: 0x2B66BE0 Offset: 0x2B66BE0 VA: 0x2B66BE0
	internal void .ctor(TransactionLog tDb, ILogger logger, IStore store, string storeName) { }

	// RVA: 0x2B66C38 Offset: 0x2B66C38 VA: 0x2B66C38 Slot: 14
	public void InitiatePurchase(Product product, string developerPayload) { }

	// RVA: 0x2B66F2C Offset: 0x2B66F2C VA: 0x2B66F2C Slot: 11
	public void InitiatePurchase(string purchasableId, string developerPayload) { }

	// RVA: 0x2B67090 Offset: 0x2B67090 VA: 0x2B67090 Slot: 15
	public void ConfirmPendingPurchase(Product product) { }

	[CompilerGeneratedAttribute] // RVA: 0xE04B6C Offset: 0xE04B6C VA: 0xE04B6C
	// RVA: 0x2B67400 Offset: 0x2B67400 VA: 0x2B67400 Slot: 10
	public ProductCollection get_products() { }

	[CompilerGeneratedAttribute] // RVA: 0xE04B7C Offset: 0xE04B7C VA: 0xE04B7C
	// RVA: 0x2B67408 Offset: 0x2B67408 VA: 0x2B67408
	private void set_products(ProductCollection value) { }

	// RVA: 0x2B67410 Offset: 0x2B67410 VA: 0x2B67410 Slot: 7
	public void OnPurchaseSucceeded(string id, string receipt, string transactionId) { }

	// RVA: 0x2B67528 Offset: 0x2B67528 VA: 0x2B67528
	private void UpdateProductReceipt(Product product, string receipt, string transactionId) { }

	// RVA: 0x2B6782C Offset: 0x2B6782C VA: 0x2B6782C Slot: 8
	public void OnAllPurchasesRetrieved(List<Product> purchasedProducts) { }

	// RVA: 0x2B67980 Offset: 0x2B67980 VA: 0x2B67980
	private void HandlePurchaseRetrieved(Product product, Product purchasedProduct) { }

	// RVA: 0x2B679B8 Offset: 0x2B679B8 VA: 0x2B679B8
	private static void ClearProductReceipt(Product product) { }

	// RVA: 0x2B679D0 Offset: 0x2B679D0 VA: 0x2B679D0 Slot: 5
	public void OnSetupFailed(InitializationFailureReason reason) { }

	// RVA: 0x2B67AD0 Offset: 0x2B67AD0 VA: 0x2B67AD0 Slot: 9
	public void OnPurchaseFailed(PurchaseFailureDescription description) { }

	// RVA: 0x2B67F08 Offset: 0x2B67F08 VA: 0x2B67F08 Slot: 6
	public void OnProductsRetrieved(List<ProductDescription> products) { }

	// RVA: 0x2B68270 Offset: 0x2B68270 VA: 0x2B68270
	private void ProcessPurchaseOnStart() { }

	// RVA: 0x2B6755C Offset: 0x2B6755C VA: 0x2B6755C
	private void ProcessPurchaseIfNew(Product product) { }

	// RVA: 0x2B6816C Offset: 0x2B6816C VA: 0x2B6816C
	private void CheckForInitialization() { }

	// RVA: 0x2B68404 Offset: 0x2B68404 VA: 0x2B68404
	private bool HasAvailableProductsToPurchase(bool shouldLogUnavailableProducts = True) { }

	// RVA: 0x2B686C8 Offset: 0x2B686C8 VA: 0x2B686C8
	public void Initialize(IInternalStoreListener listener, HashSet<ProductDefinition> products) { }

	// RVA: 0x2B677A4 Offset: 0x2B677A4 VA: 0x2B677A4
	private string FormatUnifiedReceipt(string platformReceipt, string transactionId) { }
}

// Namespace: 
[Serializable]
