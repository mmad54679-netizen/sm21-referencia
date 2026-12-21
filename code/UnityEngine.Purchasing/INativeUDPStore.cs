// namespace: UnityEngine.Purchasing
// kind: interface
// source: dump.cs lines 399448-399465

internal interface INativeUDPStore : INativeStore // TypeDefIndex: 7278
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void Initialize(Action<bool, string> callback);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void Purchase(string productId, Action<bool, string> callback, string developerPayload);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products, Action<bool, string> callback);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void FinishTransaction(ProductDefinition productDefinition, string transactionID);
}

// Namespace: UnityEngine.Purchasing
