// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 399223-399257

internal class ScriptingStoreCallback : IStoreCallback // TypeDefIndex: 7266
{
	// Fields
	private IStoreCallback m_ForwardTo; // 0x10
	private IUtil m_Util; // 0x18

	// Properties
	public ProductCollection products { get; }

	// Methods

	// RVA: 0x1BA0CA0 Offset: 0x1BA0CA0 VA: 0x1BA0CA0
	public void .ctor(IStoreCallback forwardTo, IUtil util) { }

	// RVA: 0x1BAE0D0 Offset: 0x1BAE0D0 VA: 0x1BAE0D0 Slot: 4
	public ProductCollection get_products() { }

	// RVA: 0x1BAE180 Offset: 0x1BAE180 VA: 0x1BAE180 Slot: 5
	public void OnSetupFailed(InitializationFailureReason reason) { }

	// RVA: 0x1BAE2A0 Offset: 0x1BAE2A0 VA: 0x1BAE2A0 Slot: 6
	public void OnProductsRetrieved(List<ProductDescription> products) { }

	// RVA: 0x1BAE3BC Offset: 0x1BAE3BC VA: 0x1BAE3BC Slot: 7
	public void OnPurchaseSucceeded(string id, string receipt, string transactionID) { }

	// RVA: 0x1BAE4EC Offset: 0x1BAE4EC VA: 0x1BAE4EC Slot: 8
	public void OnAllPurchasesRetrieved(List<Product> purchasedProducts) { }

	// RVA: 0x1BAE608 Offset: 0x1BAE608 VA: 0x1BAE608 Slot: 9
	public void OnPurchaseFailed(PurchaseFailureDescription desc) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE246E0 Offset: 0xE246E0 VA: 0xE246E0
