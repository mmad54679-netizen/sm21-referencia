// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 216734-216768

public sealed class OidCollection : ICollection, IEnumerable // TypeDefIndex: 2757
{
	// Fields
	private ArrayList m_list; // 0x10

	// Properties
	public Oid Item { get; }
	public int Count { get; }
	public object SyncRoot { get; }

	// Methods

	// RVA: 0x1AA4358 Offset: 0x1AA4358 VA: 0x1AA4358
	public void .ctor() { }

	// RVA: 0x1AA43C4 Offset: 0x1AA43C4 VA: 0x1AA43C4
	public int Add(Oid oid) { }

	// RVA: 0x1AA43E8 Offset: 0x1AA43E8 VA: 0x1AA43E8
	public Oid get_Item(int index) { }

	// RVA: 0x1AA4470 Offset: 0x1AA4470 VA: 0x1AA4470 Slot: 5
	public int get_Count() { }

	// RVA: 0x1AA4494 Offset: 0x1AA4494 VA: 0x1AA4494 Slot: 7
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x1AA4534 Offset: 0x1AA4534 VA: 0x1AA4534 Slot: 4
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	// RVA: 0x1AA472C Offset: 0x1AA472C VA: 0x1AA472C Slot: 6
	public object get_SyncRoot() { }
}

// Namespace: System.Security.Cryptography
