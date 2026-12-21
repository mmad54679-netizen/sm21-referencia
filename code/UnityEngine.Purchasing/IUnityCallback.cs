// namespace: UnityEngine.Purchasing
// kind: interface
// source: dump.cs lines 399058-399076

internal interface IUnityCallback // TypeDefIndex: 7255
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void OnSetupFailed(string json);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void OnProductsRetrieved(string json);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void OnPurchaseSucceeded(string id, string receipt, string transactionID);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void OnPurchaseFailed(string json);
}

// Namespace: UnityEngine.Purchasing
[ExtensionAttribute] // RVA: 0xE246D0 Offset: 0xE246D0 VA: 0xE246D0
