// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 399344-399369

internal class ScriptingUnityCallback : IUnityCallback // TypeDefIndex: 7272
{
	// Fields
	private IUnityCallback forwardTo; // 0x10
	private IUtil util; // 0x18

	// Methods

	// RVA: 0x1BAA050 Offset: 0x1BAA050 VA: 0x1BAA050
	public void .ctor(IUnityCallback forwardTo, IUtil util) { }

	// RVA: 0x1BAEB0C Offset: 0x1BAEB0C VA: 0x1BAEB0C Slot: 4
	public void OnSetupFailed(string json) { }

	// RVA: 0x1BAEC28 Offset: 0x1BAEC28 VA: 0x1BAEC28 Slot: 5
	public void OnProductsRetrieved(string json) { }

	// RVA: 0x1BAED44 Offset: 0x1BAED44 VA: 0x1BAED44 Slot: 6
	public void OnPurchaseSucceeded(string id, string receipt, string transactionID) { }

	// RVA: 0x1BAEE74 Offset: 0x1BAEE74 VA: 0x1BAEE74 Slot: 7
	public void OnPurchaseFailed(string json) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE24730 Offset: 0xE24730 VA: 0xE24730
