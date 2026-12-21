// namespace: UnityEngine.Purchasing.Models
// kind: class
// source: dump.cs lines 401982-401995

internal class ProductDescriptionQuery // TypeDefIndex: 7374
{
	// Fields
	internal ReadOnlyCollection<ProductDefinition> products; // 0x10
	internal Action<List<ProductDescription>> onProductsReceived; // 0x18
	internal Action onRetrieveProductsFailed; // 0x20

	// Methods

	// RVA: 0x1BA270C Offset: 0x1BA270C VA: 0x1BA270C
	internal void .ctor(ReadOnlyCollection<ProductDefinition> products, Action<List<ProductDescription>> onProductsReceived, Action onRetrieveProductsFailed) { }
}

// Namespace: UnityEngine.Purchasing.Interfaces
