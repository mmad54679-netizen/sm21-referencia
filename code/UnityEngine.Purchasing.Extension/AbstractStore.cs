// namespace: UnityEngine.Purchasing.Extension
// kind: class
// source: dump.cs lines 353338-353358

public abstract class AbstractStore : IStore // TypeDefIndex: 6074
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 8
	public abstract void Initialize(IStoreCallback callback);

	// RVA: -1 Offset: -1 Slot: 9
	public abstract void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products);

	// RVA: -1 Offset: -1 Slot: 10
	public abstract void Purchase(ProductDefinition product, string developerPayload);

	// RVA: -1 Offset: -1 Slot: 11
	public abstract void FinishTransaction(ProductDefinition product, string transactionId);

	// RVA: 0x2B65DFC Offset: 0x2B65DFC VA: 0x2B65DFC
	protected void .ctor() { }
}

// Namespace: UnityEngine.Purchasing.Extension
