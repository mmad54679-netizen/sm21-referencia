// namespace: UnityEngine.Purchasing.Interfaces
// kind: interface
// source: dump.cs lines 402114-402125

internal interface IQuerySkuDetailsService // TypeDefIndex: 7384
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void QueryAsyncSku(ProductDefinition product, Action<List<AndroidJavaObject>> onSkuDetailsResponse);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void QueryAsyncSku(ReadOnlyCollection<ProductDefinition> products, Action<List<ProductDescription>> onSkuDetailsResponse);
}

// Namespace: UnityEngine.Purchasing.Utils
