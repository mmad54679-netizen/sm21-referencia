// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 399120-399146

internal class JavaBridge : AndroidJavaProxy, IUnityCallback // TypeDefIndex: 7258
{
	// Fields
	private IUnityCallback forwardTo; // 0x20

	// Methods

	// RVA: 0x1BA6CEC Offset: 0x1BA6CEC VA: 0x1BA6CEC
	public void .ctor(IUnityCallback forwardTo) { }

	// RVA: 0x1BA6D74 Offset: 0x1BA6D74 VA: 0x1BA6D74
	public void .ctor(IUnityCallback forwardTo, string javaInterface) { }

	// RVA: 0x1BA6DF8 Offset: 0x1BA6DF8 VA: 0x1BA6DF8 Slot: 9
	public void OnSetupFailed(string json) { }

	// RVA: 0x1BA6EB8 Offset: 0x1BA6EB8 VA: 0x1BA6EB8 Slot: 10
	public void OnProductsRetrieved(string json) { }

	// RVA: 0x1BA6F7C Offset: 0x1BA6F7C VA: 0x1BA6F7C Slot: 11
	public void OnPurchaseSucceeded(string id, string receipt, string transactionID) { }

	// RVA: 0x1BA7058 Offset: 0x1BA7058 VA: 0x1BA7058 Slot: 12
	public void OnPurchaseFailed(string json) { }
}

// Namespace: UnityEngine.Purchasing
