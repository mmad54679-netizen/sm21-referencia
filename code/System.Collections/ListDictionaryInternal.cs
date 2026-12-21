// namespace: System.Collections
// kind: class
// source: dump.cs lines 99331-99395

internal class ListDictionaryInternal : IDictionary, ICollection, IEnumerable // TypeDefIndex: 1447
{
	// Fields
	private ListDictionaryInternal.DictionaryNode head; // 0x10
	private int version; // 0x18
	private int count; // 0x1C
	private object _syncRoot; // 0x20

	// Properties
	public object Item { get; set; }
	public int Count { get; }
	public ICollection Keys { get; }
	public bool IsReadOnly { get; }
	public object SyncRoot { get; }
	public ICollection Values { get; }

	// Methods

	// RVA: 0x20D1E84 Offset: 0x20D1E84 VA: 0x20D1E84
	public void .ctor() { }

	// RVA: 0x20D1E8C Offset: 0x20D1E8C VA: 0x20D1E8C Slot: 4
	public object get_Item(object key) { }

	// RVA: 0x20D1F74 Offset: 0x20D1F74 VA: 0x20D1F74 Slot: 5
	public void set_Item(object key, object value) { }

	// RVA: 0x20D2198 Offset: 0x20D2198 VA: 0x20D2198 Slot: 15
	public int get_Count() { }

	// RVA: 0x20D21A0 Offset: 0x20D21A0 VA: 0x20D21A0 Slot: 6
	public ICollection get_Keys() { }

	// RVA: 0x20D224C Offset: 0x20D224C VA: 0x20D224C Slot: 11
	public bool get_IsReadOnly() { }

	// RVA: 0x20D2254 Offset: 0x20D2254 VA: 0x20D2254 Slot: 16
	public object get_SyncRoot() { }

	// RVA: 0x20D22CC Offset: 0x20D22CC VA: 0x20D22CC Slot: 7
	public ICollection get_Values() { }

	// RVA: 0x20D2334 Offset: 0x20D2334 VA: 0x20D2334 Slot: 9
	public void Add(object key, object value) { }

	// RVA: 0x20D25F8 Offset: 0x20D25F8 VA: 0x20D25F8 Slot: 10
	public void Clear() { }

	// RVA: 0x20D260C Offset: 0x20D260C VA: 0x20D260C Slot: 8
	public bool Contains(object key) { }

	// RVA: 0x20D26F4 Offset: 0x20D26F4 VA: 0x20D26F4 Slot: 14
	public void CopyTo(Array array, int index) { }

	// RVA: 0x20D28EC Offset: 0x20D28EC VA: 0x20D28EC Slot: 12
	public IDictionaryEnumerator GetEnumerator() { }

	// RVA: 0x20D2994 Offset: 0x20D2994 VA: 0x20D2994 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x20D29F4 Offset: 0x20D29F4 VA: 0x20D29F4 Slot: 13
	public void Remove(object key) { }
}

// Namespace: 
