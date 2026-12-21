// namespace: System.Collections.Specialized
// kind: class
// source: dump.cs lines 225282-225355

public class HybridDictionary : IDictionary, ICollection, IEnumerable // TypeDefIndex: 2997
{
	// Fields
	private ListDictionary list; // 0x10
	private Hashtable hashtable; // 0x18
	private bool caseInsensitive; // 0x20

	// Properties
	public object Item { get; set; }
	private ListDictionary List { get; }
	public int Count { get; }
	public ICollection Keys { get; }
	public bool IsReadOnly { get; }
	public object SyncRoot { get; }
	public ICollection Values { get; }

	// Methods

	// RVA: 0x226211C Offset: 0x226211C VA: 0x226211C
	public void .ctor() { }

	// RVA: 0x2262124 Offset: 0x2262124 VA: 0x2262124
	public void .ctor(bool caseInsensitive) { }

	// RVA: 0x2262154 Offset: 0x2262154 VA: 0x2262154 Slot: 4
	public object get_Item(object key) { }

	// RVA: 0x22623B0 Offset: 0x22623B0 VA: 0x22623B0 Slot: 5
	public void set_Item(object key, object value) { }

	// RVA: 0x226298C Offset: 0x226298C VA: 0x226298C
	private ListDictionary get_List() { }

	// RVA: 0x2262510 Offset: 0x2262510 VA: 0x2262510
	private void ChangeOver() { }

	// RVA: 0x2262ADC Offset: 0x2262ADC VA: 0x2262ADC Slot: 15
	public int get_Count() { }

	// RVA: 0x2262B10 Offset: 0x2262B10 VA: 0x2262B10 Slot: 6
	public ICollection get_Keys() { }

	// RVA: 0x2262BBC Offset: 0x2262BBC VA: 0x2262BBC Slot: 11
	public bool get_IsReadOnly() { }

	// RVA: 0x2262BC4 Offset: 0x2262BC4 VA: 0x2262BC4 Slot: 16
	public object get_SyncRoot() { }

	// RVA: 0x2262BC8 Offset: 0x2262BC8 VA: 0x2262BC8 Slot: 7
	public ICollection get_Values() { }

	// RVA: 0x2262C70 Offset: 0x2262C70 VA: 0x2262C70 Slot: 9
	public void Add(object key, object value) { }

	// RVA: 0x2262FC4 Offset: 0x2262FC4 VA: 0x2262FC4 Slot: 10
	public void Clear() { }

	// RVA: 0x226302C Offset: 0x226302C VA: 0x226302C Slot: 8
	public bool Contains(object key) { }

	// RVA: 0x2263274 Offset: 0x2263274 VA: 0x2263274 Slot: 14
	public void CopyTo(Array array, int index) { }

	// RVA: 0x2263464 Offset: 0x2263464 VA: 0x2263464 Slot: 12
	public IDictionaryEnumerator GetEnumerator() { }

	// RVA: 0x2263580 Offset: 0x2263580 VA: 0x2263580 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x226369C Offset: 0x226369C VA: 0x226369C Slot: 13
	public void Remove(object key) { }
}

// Namespace: System.Collections.Specialized
