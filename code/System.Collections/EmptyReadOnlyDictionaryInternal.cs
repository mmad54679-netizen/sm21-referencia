// namespace: System.Collections
// kind: class
// source: dump.cs lines 98621-98679

internal sealed class EmptyReadOnlyDictionaryInternal : IDictionary, ICollection, IEnumerable // TypeDefIndex: 1426
{
	// Properties
	public int Count { get; }
	public object SyncRoot { get; }
	public object Item { get; set; }
	public ICollection Keys { get; }
	public ICollection Values { get; }
	public bool IsReadOnly { get; }

	// Methods

	// RVA: 0x20CC754 Offset: 0x20CC754 VA: 0x20CC754
	public void .ctor() { }

	// RVA: 0x20CC75C Offset: 0x20CC75C VA: 0x20CC75C Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x20CC7C0 Offset: 0x20CC7C0 VA: 0x20CC7C0 Slot: 14
	public void CopyTo(Array array, int index) { }

	// RVA: 0x20CC960 Offset: 0x20CC960 VA: 0x20CC960 Slot: 15
	public int get_Count() { }

	// RVA: 0x20CC968 Offset: 0x20CC968 VA: 0x20CC968 Slot: 16
	public object get_SyncRoot() { }

	// RVA: 0x20CC96C Offset: 0x20CC96C VA: 0x20CC96C Slot: 4
	public object get_Item(object key) { }

	// RVA: 0x20CCA10 Offset: 0x20CCA10 VA: 0x20CCA10 Slot: 5
	public void set_Item(object key, object value) { }

	// RVA: 0x20CCBC0 Offset: 0x20CCBC0 VA: 0x20CCBC0 Slot: 6
	public ICollection get_Keys() { }

	// RVA: 0x20CCC28 Offset: 0x20CCC28 VA: 0x20CCC28 Slot: 7
	public ICollection get_Values() { }

	// RVA: 0x20CCC90 Offset: 0x20CCC90 VA: 0x20CCC90 Slot: 8
	public bool Contains(object key) { }

	// RVA: 0x20CCC98 Offset: 0x20CCC98 VA: 0x20CCC98 Slot: 9
	public void Add(object key, object value) { }

	// RVA: 0x20CCE48 Offset: 0x20CCE48 VA: 0x20CCE48 Slot: 10
	public void Clear() { }

	// RVA: 0x20CCEC8 Offset: 0x20CCEC8 VA: 0x20CCEC8 Slot: 11
	public bool get_IsReadOnly() { }

	// RVA: 0x20CCED0 Offset: 0x20CCED0 VA: 0x20CCED0 Slot: 12
	public IDictionaryEnumerator GetEnumerator() { }

	// RVA: 0x20CCF2C Offset: 0x20CCF2C VA: 0x20CCF2C Slot: 13
	public void Remove(object key) { }
}

// Namespace: 
