// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 398033-398054

internal class AndroidJavaStore : INativeStore // TypeDefIndex: 7203
{
	// Fields
	private AndroidJavaObject m_Store; // 0x10

	// Methods

	// RVA: 0x1B97CEC Offset: 0x1B97CEC VA: 0x1B97CEC
	public void .ctor(AndroidJavaObject store) { }

	// RVA: 0x1B97D18 Offset: 0x1B97D18 VA: 0x1B97D18 Slot: 4
	public void RetrieveProducts(string json) { }

	// RVA: 0x1B97DE0 Offset: 0x1B97DE0 VA: 0x1B97DE0 Slot: 7
	public virtual void Purchase(string productJSON, string developerPayload) { }

	// RVA: 0x1B97ED4 Offset: 0x1B97ED4 VA: 0x1B97ED4 Slot: 8
	public virtual void FinishTransaction(string productJSON, string transactionID) { }
}

// Namespace: UnityEngine.Purchasing
[ExtensionAttribute] // RVA: 0xE245D0 Offset: 0xE245D0 VA: 0xE245D0
