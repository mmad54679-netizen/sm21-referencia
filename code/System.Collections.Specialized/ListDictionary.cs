// namespace: System.Collections.Specialized
// kind: class
// source: dump.cs lines 225362-225430

public class ListDictionary : IDictionary, ICollection, IEnumerable // TypeDefIndex: 2999
{
	// Fields
	private ListDictionary.DictionaryNode head; // 0x10
	private int version; // 0x18
	private int count; // 0x1C
	private IComparer comparer; // 0x20
	private object _syncRoot; // 0x28

	// Properties
	public object Item { get; set; }
	public int Count { get; }
	public ICollection Keys { get; }
	public bool IsReadOnly { get; }
	public object SyncRoot { get; }
	public ICollection Values { get; }

	// Methods

	// RVA: 0x2263924 Offset: 0x2263924 VA: 0x2263924
	public void .ctor() { }

	// RVA: 0x2262960 Offset: 0x2262960 VA: 0x2262960
	public void .ctor(IComparer comparer) { }

	// RVA: 0x2262238 Offset: 0x2262238 VA: 0x2262238 Slot: 4
	public object get_Item(object key) { }

	// RVA: 0x2262798 Offset: 0x2262798 VA: 0x2262798 Slot: 5
	public void set_Item(object key, object value) { }

	// RVA: 0x2263934 Offset: 0x2263934 VA: 0x2263934 Slot: 15
	public int get_Count() { }

	// RVA: 0x2262B50 Offset: 0x2262B50 VA: 0x2262B50 Slot: 6
	public ICollection get_Keys() { }

	// RVA: 0x226397C Offset: 0x226397C VA: 0x226397C Slot: 11
	public bool get_IsReadOnly() { }

	// RVA: 0x2263984 Offset: 0x2263984 VA: 0x2263984 Slot: 16
	public object get_SyncRoot() { }

	// RVA: 0x2262C08 Offset: 0x2262C08 VA: 0x2262C08 Slot: 7
	public ICollection get_Values() { }

	// RVA: 0x2262DD4 Offset: 0x2262DD4 VA: 0x2262DD4 Slot: 9
	public void Add(object key, object value) { }

	// RVA: 0x2263018 Offset: 0x2263018 VA: 0x2263018 Slot: 10
	public void Clear() { }

	// RVA: 0x2263110 Offset: 0x2263110 VA: 0x2263110 Slot: 8
	public bool Contains(object key) { }

	// RVA: 0x22632D8 Offset: 0x22632D8 VA: 0x22632D8 Slot: 14
	public void CopyTo(Array array, int index) { }

	// RVA: 0x2262A7C Offset: 0x2262A7C VA: 0x2262A7C Slot: 12
	public IDictionaryEnumerator GetEnumerator() { }

	// RVA: 0x2263A48 Offset: 0x2263A48 VA: 0x2263A48 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x226377C Offset: 0x226377C VA: 0x226377C Slot: 13
	public void Remove(object key) { }
}

// Namespace: 
