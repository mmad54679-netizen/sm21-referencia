// namespace: (global)
// kind: class
// source: dump.cs lines 523696-523760

public class ShopPurchaseManager : MonoBehaviour, IStoreListener // TypeDefIndex: 10239
{
	// Fields
	private IStoreController m_StoreController; // 0x18
	private IExtensionProvider m_StoreExtensionProvider; // 0x20
	public int curError; // 0x28
	public static ShopPurchaseManager Instance; // 0x0

	// Methods

	// RVA: 0x1226E60 Offset: 0x1226E60 VA: 0x1226E60
	public void Awake() { }

	// RVA: 0x1226F80 Offset: 0x1226F80 VA: 0x1226F80
	public void InitializePurchasing() { }

	// RVA: 0x12282D4 Offset: 0x12282D4 VA: 0x12282D4
	private bool IsInitialized() { }

	// RVA: 0x12282F4 Offset: 0x12282F4 VA: 0x12282F4 Slot: 7
	public void OnInitialized(IStoreController controller, IExtensionProvider extensions) { }

	// RVA: 0x12221C0 Offset: 0x12221C0 VA: 0x12221C0
	public Dictionary<string, string> GetShopPrices() { }

	// RVA: 0x12223F4 Offset: 0x12223F4 VA: 0x12223F4
	public Dictionary<string, Decimal> GetShopPricesDecimal() { }

	// RVA: 0x1228574 Offset: 0x1228574 VA: 0x1228574 Slot: 4
	public void OnInitializeFailed(InitializationFailureReason error) { }

	// RVA: 0x1228578 Offset: 0x1228578 VA: 0x1228578 Slot: 5
	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args) { }

	// RVA: 0x122996C Offset: 0x122996C VA: 0x122996C
	private PurchasedProductData CreateSendableProductObjectIOS(string transactionID, string productID) { }

	// RVA: 0x1229438 Offset: 0x1229438 VA: 0x1229438
	private PurchasedProductData CreateSendableProductObjectAndroid(JSONNode deepData) { }

	// RVA: 0x122960C Offset: 0x122960C VA: 0x122960C
	private void TrackPurchasesEvent(int purchasesMade, string productID) { }

	[AsyncStateMachineAttribute] // RVA: 0xE5E6BC Offset: 0xE5E6BC VA: 0xE5E6BC
	// RVA: 0x1229A94 Offset: 0x1229A94 VA: 0x1229A94
	public Task<string> VerifyWithServerInAppProduct(Product product, string purchaseToken) { }

	// RVA: 0x1229BA0 Offset: 0x1229BA0 VA: 0x1229BA0 Slot: 6
	public void OnPurchaseFailed(Product i, PurchaseFailureReason p) { }

	// RVA: 0x1222740 Offset: 0x1222740 VA: 0x1222740
	public bool UserAbleToPurchase(bool logs = False) { }

	// RVA: 0x12228F0 Offset: 0x12228F0 VA: 0x12228F0
	public void PurchaseInAppProduct(string productId) { }

	// RVA: 0x1224214 Offset: 0x1224214 VA: 0x1224214
	public void PurchaseNonIAPItem(string productID, AjaxRequestUnityWebRequestCallback callback) { }

	// RVA: 0x1222320 Offset: 0x1222320 VA: 0x1222320
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3B418 Offset: 0xE3B418 VA: 0xE3B418
