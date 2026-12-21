// namespace: UnityEngine.UI.Collections
// kind: class
// source: dump.cs lines 303253-303430

internal class IndexedSet<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable // TypeDefIndex: 4836
{
	// Fields
	private readonly List<T> m_List; // 0x0
	private Dictionary<T, int> m_Dictionary; // 0x0

	// Properties
	public int Count { get; }
	public bool IsReadOnly { get; }
	public T Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 11
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B34014 Offset: 0x2B34014 VA: 0x2B34014
	|-IndexedSet<object>.Add
	|-IndexedSet<Graphic>.Add
	*/

	// RVA: -1 Offset: -1
	public bool AddUnique(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B340A0 Offset: 0x2B340A0 VA: 0x2B340A0
	|-IndexedSet<object>.AddUnique
	|-IndexedSet<Graphic>.AddUnique
	|-IndexedSet<ICanvasElement>.AddUnique
	|-IndexedSet<IClipper>.AddUnique
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B34160 Offset: 0x2B34160 VA: 0x2B34160
	|-IndexedSet<object>.Remove
	|-IndexedSet<Graphic>.Remove
	|-IndexedSet<ICanvasElement>.Remove
	|-IndexedSet<IClipper>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public IEnumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B341E0 Offset: 0x2B341E0 VA: 0x2B341E0
	|-IndexedSet<object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B34240 Offset: 0x2B34240 VA: 0x2B34240
	|-IndexedSet<object>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B34264 Offset: 0x2B34264 VA: 0x2B34264
	|-IndexedSet<object>.Clear
	|-IndexedSet<ICanvasElement>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B342BC Offset: 0x2B342BC VA: 0x2B342BC
	|-IndexedSet<object>.Contains
	|-IndexedSet<ICanvasElement>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void CopyTo(T[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B342E4 Offset: 0x2B342E4 VA: 0x2B342E4
	|-IndexedSet<object>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B3430C Offset: 0x2B3430C VA: 0x2B3430C
	|-IndexedSet<object>.get_Count
	|-IndexedSet<Graphic>.get_Count
	|-IndexedSet<ICanvasElement>.get_Count
	|-IndexedSet<IClipper>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B34334 Offset: 0x2B34334 VA: 0x2B34334
	|-IndexedSet<object>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public int IndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B3433C Offset: 0x2B3433C VA: 0x2B3433C
	|-IndexedSet<object>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Insert(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B3438C Offset: 0x2B3438C VA: 0x2B3438C
	|-IndexedSet<object>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public void RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B343F8 Offset: 0x2B343F8 VA: 0x2B343F8
	|-IndexedSet<object>.RemoveAt
	|-IndexedSet<ICanvasElement>.RemoveAt
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B3455C Offset: 0x2B3455C VA: 0x2B3455C
	|-IndexedSet<object>.get_Item
	|-IndexedSet<ICanvasElement>.get_Item
	|-IndexedSet<IClipper>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B34584 Offset: 0x2B34584 VA: 0x2B34584
	|-IndexedSet<object>.set_Item
	*/

	// RVA: -1 Offset: -1
	public void RemoveAll(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B34648 Offset: 0x2B34648 VA: 0x2B34648
	|-IndexedSet<object>.RemoveAll
	*/

	// RVA: -1 Offset: -1
	public void Sort(Comparison<T> sortLayoutFunction) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B34724 Offset: 0x2B34724 VA: 0x2B34724
	|-IndexedSet<object>.Sort
	|-IndexedSet<ICanvasElement>.Sort
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B347E8 Offset: 0x2B347E8 VA: 0x2B347E8
	|-IndexedSet<object>..ctor
	|-IndexedSet<Graphic>..ctor
	|-IndexedSet<ICanvasElement>..ctor
	|-IndexedSet<IClipper>..ctor
	*/
}

// Namespace: UnityEngine.UI.CoroutineTween
