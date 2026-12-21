// namespace: UnityEngine.Purchasing
// kind: interface
// source: dump.cs lines 352552-352566

public interface IStoreController // TypeDefIndex: 6048
{
	// Properties
	public abstract ProductCollection products { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract ProductCollection get_products();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void InitiatePurchase(string productId, string payload);
}

// Namespace: UnityEngine.Purchasing
