// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 399753-399814

internal class AppleStoreImpl : JSONStore, IAppleExtensions, IStoreExtension, IAppleConfiguration, IStoreConfiguration // TypeDefIndex: 7293
{
	// Fields
	private Action<Product> m_DeferredCallback; // 0xA0
	private Action m_RefreshReceiptError; // 0xA8
	private Action<string> m_RefreshReceiptSuccess; // 0xB0
	private Action<bool> m_RestoreCallback; // 0xB8
	private Action<Product> m_PromotionalPurchaseCallback; // 0xC0
	private INativeAppleStore m_Native; // 0xC8
	private static IUtil util; // 0x0
	private static AppleStoreImpl instance; // 0x8
	private string products_json; // 0xD0
	private bool shouldLogPromoInitialization; // 0xD8

	// Methods

	// RVA: 0x1B98100 Offset: 0x1B98100 VA: 0x1B98100
	public void .ctor(IUtil util) { }

	// RVA: 0x1B98220 Offset: 0x1B98220 VA: 0x1B98220
	public void SetNativeStore(INativeAppleStore apple) { }

	// RVA: 0x1B98310 Offset: 0x1B98310 VA: 0x1B98310 Slot: 18
	public override void OnProductsRetrieved(string json) { }

	// RVA: 0x1B99000 Offset: 0x1B99000 VA: 0x1B99000
	public void OnPurchaseDeferred(string productId) { }

	// RVA: 0x1B99104 Offset: 0x1B99104 VA: 0x1B99104
	public void OnPromotionalPurchaseAttempted(string productId) { }

	// RVA: 0x1B99208 Offset: 0x1B99208 VA: 0x1B99208
	public void OnTransactionsRestoredSuccess() { }

	// RVA: 0x1B9926C Offset: 0x1B9926C VA: 0x1B9926C
	public void OnTransactionsRestoredFail(string error) { }

	// RVA: 0x1B992D0 Offset: 0x1B992D0 VA: 0x1B992D0
	public void OnAppReceiptRetrieved(string receipt) { }

	// RVA: 0x1B99348 Offset: 0x1B99348 VA: 0x1B99348
	public void OnAppReceiptRefreshedFailed() { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE24D54 Offset: 0xE24D54 VA: 0xE24D54
	// RVA: 0x1B97FC8 Offset: 0x1B97FC8 VA: 0x1B97FC8
	private static void MessageCallback(string subject, string payload, string receipt, string transactionId) { }

	// RVA: 0x1B99364 Offset: 0x1B99364 VA: 0x1B99364
	private void ProcessMessage(string subject, string payload, string receipt, string transactionId) { }

	// RVA: 0x1B99890 Offset: 0x1B99890 VA: 0x1B99890 Slot: 19
	public override void OnPurchaseSucceeded(string id, string receipt, string transactionId) { }

	// RVA: 0x1B98DA0 Offset: 0x1B98DA0 VA: 0x1B98DA0
	internal AppleReceipt getAppleReceiptFromBase64String(string receipt) { }

	// RVA: 0x1B99904 Offset: 0x1B99904 VA: 0x1B99904
	internal bool isValidPurchaseState(AppleReceipt appleReceipt, string id) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE247A0 Offset: 0xE247A0 VA: 0xE247A0
