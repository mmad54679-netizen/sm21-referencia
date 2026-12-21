// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 352700-352735

public class ProductCollection // TypeDefIndex: 6054
{
	// Fields
	private Dictionary<string, Product> m_IdToProduct; // 0x10
	private Dictionary<string, Product> m_StoreSpecificIdToProduct; // 0x18
	private Product[] m_Products; // 0x20
	private HashSet<Product> m_ProductSet; // 0x28

	// Properties
	public HashSet<Product> set { get; }
	public Product[] all { get; }

	// Methods

	// RVA: 0x2B66400 Offset: 0x2B66400 VA: 0x2B66400
	internal void .ctor(Product[] products) { }

	// RVA: 0x2B66488 Offset: 0x2B66488 VA: 0x2B66488
	internal void AddProducts(IEnumerable<Product> products) { }

	// RVA: 0x2B66664 Offset: 0x2B66664 VA: 0x2B66664
	public HashSet<Product> get_set() { }

	// RVA: 0x2B6666C Offset: 0x2B6666C VA: 0x2B6666C
	public Product[] get_all() { }

	// RVA: 0x2B66674 Offset: 0x2B66674 VA: 0x2B66674
	public Product WithID(string id) { }

	// RVA: 0x2B666EC Offset: 0x2B666EC VA: 0x2B666EC
	public Product WithStoreSpecificID(string id) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE0472C Offset: 0xE0472C VA: 0xE0472C
[Serializable]
