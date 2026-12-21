// namespace: UnityEngine.Purchasing
// kind: interface
// source: dump.cs lines 352585-352596

internal interface IUnityAnalytics // TypeDefIndex: 6050
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void Transaction(string productId, Decimal price, string currency, string receipt, string signature);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void CustomEvent(string name, Dictionary<string, object> data);
}

// Namespace: UnityEngine.Purchasing
