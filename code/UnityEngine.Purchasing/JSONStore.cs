// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 399937-400017

internal class JSONStore : AbstractStore, IUnityCallback, IManagedStoreExtensions, IStoreExtension, IStoreInternal, IManagedStoreConfig, IStoreConfiguration, ITransactionHistoryExtensions // TypeDefIndex: 7304
{
	// Fields
	private StoreCatalogImpl m_managedStore; // 0x10
	protected IStoreCallback unity; // 0x18
	private INativeStore store; // 0x20
	private bool isManagedStoreEnabled; // 0x28
	private ProfileData m_profileData; // 0x30
	private bool shouldLogPromoInitialization; // 0x38
	private StandardPurchasingModule m_Module; // 0x40
	private HashSet<ProductDefinition> m_BuilderProducts; // 0x48
	protected ILogger m_Logger; // 0x50
	private EventQueue m_EventQueue; // 0x58
	private Dictionary<string, object> promoPayload; // 0x60
	private bool catalogDisabled; // 0x68
	private bool eventsDisabled; // 0x69
	private string iapBaseUrl; // 0x70
	private string eventBaseUrl; // 0x78
	protected PurchaseFailureDescription lastPurchaseFailureDescription; // 0x80
	private StoreSpecificPurchaseErrorCode _lastPurchaseErrorCode; // 0x88
	private readonly string m_persistentDataPath; // 0x90
	private string kStoreSpecificErrorCodeKey; // 0x98

	// Properties
	public bool disableStoreCatalog { get; }

	// Methods

	// RVA: 0x1BA62C8 Offset: 0x1BA62C8 VA: 0x1BA62C8 Slot: 17
	public bool get_disableStoreCatalog() { }

	// RVA: 0x1B9817C Offset: 0x1B9817C VA: 0x1B9817C
	public void .ctor() { }

	// RVA: 0x1BA62D0 Offset: 0x1BA62D0 VA: 0x1BA62D0
	public void .ctor(string persistentDataPath) { }

	// RVA: 0x1BA63E4 Offset: 0x1BA63E4 VA: 0x1BA63E4
	public void SetNativeStore(INativeStore native) { }

	// RVA: 0x1BA63EC Offset: 0x1BA63EC VA: 0x1BA63EC Slot: 16
	private void UnityEngine.Purchasing.IStoreInternal.SetModule(StandardPurchasingModule module) { }

	// RVA: 0x1B9D378 Offset: 0x1B9D378 VA: 0x1B9D378 Slot: 8
	public override void Initialize(IStoreCallback callback) { }

	// RVA: 0x1BA64A8 Offset: 0x1BA64A8 VA: 0x1BA64A8 Slot: 9
	public override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products) { }

	// RVA: 0x1BA6574 Offset: 0x1BA6574 VA: 0x1BA6574 Slot: 10
	public override void Purchase(ProductDefinition product, string developerPayload) { }

	// RVA: 0x1B99CA0 Offset: 0x1B99CA0 VA: 0x1B99CA0 Slot: 11
	public override void FinishTransaction(ProductDefinition product, string transactionId) { }

	// RVA: 0x1B996F4 Offset: 0x1B996F4 VA: 0x1B996F4 Slot: 12
	public void OnSetupFailed(string reason) { }

	// RVA: 0x1BA69B8 Offset: 0x1BA69B8 VA: 0x1BA69B8 Slot: 18
	public virtual void OnProductsRetrieved(string json) { }

	// RVA: 0x1B99BB4 Offset: 0x1B99BB4 VA: 0x1B99BB4 Slot: 19
	public virtual void OnPurchaseSucceeded(string id, string receipt, string transactionID) { }

	// RVA: 0x1BA6AA0 Offset: 0x1BA6AA0 VA: 0x1BA6AA0
	protected void SendPurchaseSucceededEvent(string id, string receipt, string transactionID) { }

	// RVA: 0x1B9985C Offset: 0x1B9985C VA: 0x1B9985C Slot: 15
	public void OnPurchaseFailed(string json) { }

	// RVA: 0x1B9ED14 Offset: 0x1B9ED14 VA: 0x1B9ED14
	public void OnPurchaseFailed(PurchaseFailureDescription failure, string json) { }

	// RVA: 0x1BA6AA4 Offset: 0x1BA6AA4 VA: 0x1BA6AA4
	protected void SendPurchaseFailedEvent(PurchaseFailureDescription failure, string json) { }

	// RVA: 0x1BA6AA8 Offset: 0x1BA6AA8 VA: 0x1BA6AA8
	private StoreSpecificPurchaseErrorCode ParseStoreSpecificPurchaseErrorCode(string json) { }
}

// Namespace: UnityEngine.Purchasing
