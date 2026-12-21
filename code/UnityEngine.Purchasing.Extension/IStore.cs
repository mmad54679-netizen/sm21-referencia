// namespace: UnityEngine.Purchasing.Extension
// kind: interface
// source: dump.cs lines 353407-353424

public interface IStore // TypeDefIndex: 6078
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void Initialize(IStoreCallback callback);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void Purchase(ProductDefinition product, string developerPayload);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void FinishTransaction(ProductDefinition product, string transactionId);
}

// Namespace: UnityEngine.Purchasing.Extension
