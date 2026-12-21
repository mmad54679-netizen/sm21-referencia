// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 311120-311343

public class ObservableList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable // TypeDefIndex: 5069
{
	// Fields
	private IList<T> m_List; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDF528C Offset: 0xDF528C VA: 0xDF528C
	private ListChangedEventHandler<T> ItemAdded; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDF529C Offset: 0xDF529C VA: 0xDF529C
	private ListChangedEventHandler<T> ItemRemoved; // 0x0

	// Properties
	public T Item { get; set; }
	public int Count { get; }
	public bool IsReadOnly { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDF5B4C Offset: 0xDF5B4C VA: 0xDF5B4C
	// RVA: -1 Offset: -1
	public void add_ItemAdded(ListChangedEventHandler<T> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2C7B8 Offset: 0x2B2C7B8 VA: 0x2B2C7B8
	|-ObservableList<object>.add_ItemAdded
	|-ObservableList<DebugUI.Widget>.add_ItemAdded
	*/

	[CompilerGeneratedAttribute] // RVA: 0xDF5B5C Offset: 0xDF5B5C VA: 0xDF5B5C
	// RVA: -1 Offset: -1
	public void remove_ItemAdded(ListChangedEventHandler<T> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2C864 Offset: 0x2B2C864 VA: 0x2B2C864
	|-ObservableList<object>.remove_ItemAdded
	*/

	[CompilerGeneratedAttribute] // RVA: 0xDF5B6C Offset: 0xDF5B6C VA: 0xDF5B6C
	// RVA: -1 Offset: -1
	public void add_ItemRemoved(ListChangedEventHandler<T> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2C910 Offset: 0x2B2C910 VA: 0x2B2C910
	|-ObservableList<object>.add_ItemRemoved
	|-ObservableList<DebugUI.Widget>.add_ItemRemoved
	*/

	[CompilerGeneratedAttribute] // RVA: 0xDF5B7C Offset: 0xDF5B7C VA: 0xDF5B7C
	// RVA: -1 Offset: -1
	public void remove_ItemRemoved(ListChangedEventHandler<T> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2C9BC Offset: 0x2B2C9BC VA: 0x2B2C9BC
	|-ObservableList<object>.remove_ItemRemoved
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2CA68 Offset: 0x2B2CA68 VA: 0x2B2CA68
	|-ObservableList<object>.get_Item
	|-ObservableList<DebugUI.Widget>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2CB14 Offset: 0x2B2CB14 VA: 0x2B2CB14
	|-ObservableList<object>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2CCBC Offset: 0x2B2CCBC VA: 0x2B2CCBC
	|-ObservableList<object>.get_Count
	|-ObservableList<DebugUI.Widget>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2CD58 Offset: 0x2B2CD58 VA: 0x2B2CD58
	|-ObservableList<object>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2CD60 Offset: 0x2B2CD60 VA: 0x2B2CD60
	|-ObservableList<object>..ctor
	|-ObservableList<DebugUI.Widget>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2CD88 Offset: 0x2B2CD88 VA: 0x2B2CD88
	|-ObservableList<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IEnumerable<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2CE08 Offset: 0x2B2CE08 VA: 0x2B2CE08
	|-ObservableList<object>..ctor
	*/

	// RVA: -1 Offset: -1
	private void OnEvent(ListChangedEventHandler<T> e, int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2CE88 Offset: 0x2B2CE88 VA: 0x2B2CE88
	|-ObservableList<object>.OnEvent
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2CF2C Offset: 0x2B2CF2C VA: 0x2B2CF2C
	|-ObservableList<object>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public int IndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2CFDC Offset: 0x2B2CFDC VA: 0x2B2CFDC
	|-ObservableList<object>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2D08C Offset: 0x2B2D08C VA: 0x2B2D08C
	|-ObservableList<object>.Add
	|-ObservableList<DebugUI.Widget>.Add
	*/

	// RVA: -1 Offset: -1
	public void Add(T[] items) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2D204 Offset: 0x2B2D204 VA: 0x2B2D204
	|-ObservableList<object>.Add
	|-ObservableList<DebugUI.Widget>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Insert(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2D29C Offset: 0x2B2D29C VA: 0x2B2D29C
	|-ObservableList<object>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2D38C Offset: 0x2B2D38C VA: 0x2B2D38C
	|-ObservableList<object>.Remove
	|-ObservableList<DebugUI.Widget>.Remove
	*/

	// RVA: -1 Offset: -1
	public int Remove(T[] items) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2D518 Offset: 0x2B2D518 VA: 0x2B2D518
	|-ObservableList<object>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public void RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2D5C8 Offset: 0x2B2D5C8 VA: 0x2B2D5C8
	|-ObservableList<object>.RemoveAt
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2D73C Offset: 0x2B2D73C VA: 0x2B2D73C
	|-ObservableList<object>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void CopyTo(T[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2D7CC Offset: 0x2B2D7CC VA: 0x2B2D7CC
	|-ObservableList<object>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public IEnumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2D884 Offset: 0x2B2D884 VA: 0x2B2D884
	|-ObservableList<object>.GetEnumerator
	|-ObservableList<DebugUI.Widget>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2D920 Offset: 0x2B2D920 VA: 0x2B2D920
	|-ObservableList<object>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Namespace: UnityEngine.Rendering
[Serializable]
