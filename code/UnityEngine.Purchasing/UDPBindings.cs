// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 399482-399521

internal class UDPBindings : INativeUDPStore, INativeStore // TypeDefIndex: 7281
{
	// Fields
	private object m_Bridge; // 0x10
	private Action<bool, string> m_RetrieveProductsCallbackCache; // 0x18

	// Methods

	// RVA: 0x2B047B0 Offset: 0x2B047B0 VA: 0x2B047B0
	public void .ctor() { }

	// RVA: 0x2B0497C Offset: 0x2B0497C VA: 0x2B0497C Slot: 4
	public void Initialize(Action<bool, string> callback) { }

	// RVA: 0x2B04B10 Offset: 0x2B04B10 VA: 0x2B04B10 Slot: 5
	public void Purchase(string productId, Action<bool, string> callback, string developerPayload) { }

	// RVA: 0x2B04D04 Offset: 0x2B04D04 VA: 0x2B04D04 Slot: 6
	public void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products, Action<bool, string> callback) { }

	// RVA: 0x2B05178 Offset: 0x2B05178 VA: 0x2B05178 Slot: 7
	public void FinishTransaction(ProductDefinition productDefinition, string transactionID) { }

	// RVA: 0x2B0530C Offset: 0x2B0530C VA: 0x2B0530C
	private void OnInventoryQueried(bool success, object payload) { }

	// RVA: 0x2B05D9C Offset: 0x2B05D9C VA: 0x2B05D9C Slot: 8
	public void RetrieveProducts(string json) { }

	// RVA: 0x2B05DFC Offset: 0x2B05DFC VA: 0x2B05DFC Slot: 9
	public void Purchase(string productJSON, string developerPayload) { }

	// RVA: 0x2B05E5C Offset: 0x2B05E5C VA: 0x2B05E5C Slot: 10
	public void FinishTransaction(string productJSON, string transactionID) { }

	// RVA: 0x2B05BC0 Offset: 0x2B05BC0 VA: 0x2B05BC0
	internal static Dictionary<string, string> StringPropertyToDictionary(object info) { }
}

// Namespace: UnityEngine.Purchasing
