// namespace: UnityEngine.Purchasing
// kind: interface
// source: dump.cs lines 306217-306231

public interface INativeStore // TypeDefIndex: 4924
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void RetrieveProducts(string json);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void Purchase(string productJSON, string developerPayload);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void FinishTransaction(string productJSON, string transactionID);
}

// Namespace: UnityEngine.Purchasing
