// namespace: System.Runtime.CompilerServices
// kind: class
// source: dump.cs lines 257265-257552

public sealed class ReadOnlyCollectionBuilder<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection // TypeDefIndex: 3683
{
	// Fields
	private T[] _items; // 0x0
	private int _size; // 0x0
	private int _version; // 0x0

	// Properties
	public int Capacity { set; }
	public int Count { get; }
	public T Item { get; set; }
	private bool System.Collections.Generic.ICollection<T>.IsReadOnly { get; }
	private bool System.Collections.IList.IsReadOnly { get; }
	private bool System.Collections.IList.IsFixedSize { get; }
	private object System.Collections.IList.Item { get; set; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C21A0 Offset: 0x24C21A0 VA: 0x24C21A0
	|-ReadOnlyCollectionBuilder<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C21E8 Offset: 0x24C21E8 VA: 0x24C21E8
	|-ReadOnlyCollectionBuilder<Expression>..ctor
	|-ReadOnlyCollectionBuilder<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void set_Capacity(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C22B8 Offset: 0x24C22B8 VA: 0x24C22B8
	|-ReadOnlyCollectionBuilder<object>.set_Capacity
	*/

	// RVA: -1 Offset: -1 Slot: 30
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C23DC Offset: 0x24C23DC VA: 0x24C23DC
	|-ReadOnlyCollectionBuilder<object>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public int IndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C23E4 Offset: 0x24C23E4 VA: 0x24C23E4
	|-ReadOnlyCollectionBuilder<object>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Insert(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C2408 Offset: 0x24C2408 VA: 0x24C2408
	|-ReadOnlyCollectionBuilder<object>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 28
	public void RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C253C Offset: 0x24C253C VA: 0x24C253C
	|-ReadOnlyCollectionBuilder<object>.RemoveAt
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C2638 Offset: 0x24C2638 VA: 0x24C2638
	|-ReadOnlyCollectionBuilder<object>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C26F8 Offset: 0x24C26F8 VA: 0x24C26F8
	|-ReadOnlyCollectionBuilder<object>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C27C8 Offset: 0x24C27C8 VA: 0x24C27C8
	|-ReadOnlyCollectionBuilder<Expression>.Add
	|-ReadOnlyCollectionBuilder<object>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 22
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C2868 Offset: 0x24C2868 VA: 0x24C2868
	|-ReadOnlyCollectionBuilder<object>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C28B0 Offset: 0x24C28B0 VA: 0x24C28B0
	|-ReadOnlyCollectionBuilder<object>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void CopyTo(T[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C29A8 Offset: 0x24C29A8 VA: 0x24C29A8
	|-ReadOnlyCollectionBuilder<object>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C29C8 Offset: 0x24C29C8 VA: 0x24C29C8
	|-ReadOnlyCollectionBuilder<object>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C29D0 Offset: 0x24C29D0 VA: 0x24C29D0
	|-ReadOnlyCollectionBuilder<object>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public IEnumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C2A38 Offset: 0x24C2A38 VA: 0x24C2A38
	|-ReadOnlyCollectionBuilder<object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C2AA4 Offset: 0x24C2AA4 VA: 0x24C2AA4
	|-ReadOnlyCollectionBuilder<object>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 23
	private bool System.Collections.IList.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C2AC8 Offset: 0x24C2AC8 VA: 0x24C2AC8
	|-ReadOnlyCollectionBuilder<object>.System.Collections.IList.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private int System.Collections.IList.Add(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C2AD0 Offset: 0x24C2AD0 VA: 0x24C2AD0
	|-ReadOnlyCollectionBuilder<object>.System.Collections.IList.Add
	*/

	// RVA: -1 Offset: -1 Slot: 21
	private bool System.Collections.IList.Contains(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C2C98 Offset: 0x24C2C98 VA: 0x24C2C98
	|-ReadOnlyCollectionBuilder<object>.System.Collections.IList.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 25
	private int System.Collections.IList.IndexOf(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C2D6C Offset: 0x24C2D6C VA: 0x24C2D6C
	|-ReadOnlyCollectionBuilder<object>.System.Collections.IList.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 26
	private void System.Collections.IList.Insert(int index, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C2E40 Offset: 0x24C2E40 VA: 0x24C2E40
	|-ReadOnlyCollectionBuilder<object>.System.Collections.IList.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 24
	private bool System.Collections.IList.get_IsFixedSize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C2FFC Offset: 0x24C2FFC VA: 0x24C2FFC
	|-ReadOnlyCollectionBuilder<object>.System.Collections.IList.get_IsFixedSize
	*/

	// RVA: -1 Offset: -1 Slot: 27
	private void System.Collections.IList.Remove(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C3004 Offset: 0x24C3004 VA: 0x24C3004
	|-ReadOnlyCollectionBuilder<object>.System.Collections.IList.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private object System.Collections.IList.get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C30D4 Offset: 0x24C30D4 VA: 0x24C30D4
	|-ReadOnlyCollectionBuilder<object>.System.Collections.IList.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 19
	private void System.Collections.IList.set_Item(int index, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C30F8 Offset: 0x24C30F8 VA: 0x24C30F8
	|-ReadOnlyCollectionBuilder<object>.System.Collections.IList.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 29
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C32B4 Offset: 0x24C32B4 VA: 0x24C32B4
	|-ReadOnlyCollectionBuilder<object>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 31
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C339C Offset: 0x24C339C VA: 0x24C339C
	|-ReadOnlyCollectionBuilder<object>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1
	public T[] ToArray() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C33A0 Offset: 0x24C33A0 VA: 0x24C33A0
	|-ReadOnlyCollectionBuilder<object>.ToArray
	*/

	// RVA: -1 Offset: -1
	public ReadOnlyCollection<T> ToReadOnlyCollection() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C3418 Offset: 0x24C3418 VA: 0x24C3418
	|-ReadOnlyCollectionBuilder<object>.ToReadOnlyCollection
	*/

	// RVA: -1 Offset: -1
	private void EnsureCapacity(int min) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C34E0 Offset: 0x24C34E0 VA: 0x24C34E0
	|-ReadOnlyCollectionBuilder<object>.EnsureCapacity
	*/

	// RVA: -1 Offset: -1
	private static bool IsCompatibleObject(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C3530 Offset: 0x24C3530 VA: 0x24C3530
	|-ReadOnlyCollectionBuilder<object>.IsCompatibleObject
	*/

	// RVA: -1 Offset: -1
	private static void ValidateNullValue(object value, string argument) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C3598 Offset: 0x24C3598 VA: 0x24C3598
	|-ReadOnlyCollectionBuilder<object>.ValidateNullValue
	*/
}

// Namespace: 
[Serializable]
