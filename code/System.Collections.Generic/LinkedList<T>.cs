// namespace: System.Collections.Generic
// kind: class
// source: dump.cs lines 226131-226407

public class LinkedList<T> : ICollection<T>, IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>, ISerializable, IDeserializationCallback // TypeDefIndex: 3018
{
	// Fields
	internal LinkedListNode<T> head; // 0x0
	internal int count; // 0x0
	internal int version; // 0x0
	private object _syncRoot; // 0x0
	private SerializationInfo _siInfo; // 0x0
	private const string VersionName = "Version";
	private const string CountName = "Count";
	private const string ValuesName = "Data";

	// Properties
	public int Count { get; }
	public LinkedListNode<T> First { get; }
	public LinkedListNode<T> Last { get; }
	private bool System.Collections.Generic.ICollection<T>.IsReadOnly { get; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A30B0 Offset: 0x19A30B0 VA: 0x19A30B0
	|-LinkedList<Action>..ctor
	|-LinkedList<WebConnectionGroup.ConnectionState>..ctor
	|-LinkedList<object>..ctor
	|-LinkedList<CachedCodeEntry>..ctor
	|-LinkedList<WeakReference>..ctor
	*/

	// RVA: -1 Offset: -1
	protected void .ctor(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A30C8 Offset: 0x19A30C8 VA: 0x19A30C8
	|-LinkedList<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A30FC Offset: 0x19A30FC VA: 0x19A30FC
	|-LinkedList<WebConnectionGroup.ConnectionState>.get_Count
	|-LinkedList<object>.get_Count
	|-LinkedList<CachedCodeEntry>.get_Count
	*/

	// RVA: -1 Offset: -1
	public LinkedListNode<T> get_First() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A3104 Offset: 0x19A3104 VA: 0x19A3104
	|-LinkedList<Action>.get_First
	|-LinkedList<WebConnectionGroup.ConnectionState>.get_First
	|-LinkedList<object>.get_First
	|-LinkedList<CachedCodeEntry>.get_First
	*/

	// RVA: -1 Offset: -1
	public LinkedListNode<T> get_Last() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A310C Offset: 0x19A310C VA: 0x19A310C
	|-LinkedList<WebConnectionGroup.ConnectionState>.get_Last
	|-LinkedList<object>.get_Last
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A3124 Offset: 0x19A3124 VA: 0x19A3124
	|-LinkedList<object>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private void System.Collections.Generic.ICollection<T>.Add(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A312C Offset: 0x19A312C VA: 0x19A312C
	|-LinkedList<object>.System.Collections.Generic.ICollection<T>.Add
	*/

	// RVA: -1 Offset: -1
	public LinkedListNode<T> AddFirst(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A3150 Offset: 0x19A3150 VA: 0x19A3150
	|-LinkedList<WebConnectionGroup.ConnectionState>.AddFirst
	|-LinkedList<object>.AddFirst
	|-LinkedList<CachedCodeEntry>.AddFirst
	*/

	// RVA: -1 Offset: -1
	public void AddFirst(LinkedListNode<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A3204 Offset: 0x19A3204 VA: 0x19A3204
	|-LinkedList<object>.AddFirst
	|-LinkedList<CachedCodeEntry>.AddFirst
	*/

	// RVA: -1 Offset: -1
	public LinkedListNode<T> AddLast(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A3294 Offset: 0x19A3294 VA: 0x19A3294
	|-LinkedList<Action>.AddLast
	|-LinkedList<object>.AddLast
	|-LinkedList<WeakReference>.AddLast
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A3344 Offset: 0x19A3344 VA: 0x19A3344
	|-LinkedList<object>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public bool Contains(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A33C0 Offset: 0x19A33C0 VA: 0x19A33C0
	|-LinkedList<object>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void CopyTo(T[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A33F4 Offset: 0x19A33F4 VA: 0x19A33F4
	|-LinkedList<object>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public LinkedListNode<T> Find(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A35F0 Offset: 0x19A35F0 VA: 0x19A35F0
	|-LinkedList<object>.Find
	*/

	// RVA: -1 Offset: -1
	public LinkedList.Enumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A369C Offset: 0x19A369C VA: 0x19A369C
	|-LinkedList<WebConnectionGroup.ConnectionState>.GetEnumerator
	|-LinkedList<object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A36C4 Offset: 0x19A36C4 VA: 0x19A36C4
	|-LinkedList<object>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool Remove(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A3744 Offset: 0x19A3744 VA: 0x19A3744
	|-LinkedList<WebConnectionGroup.ConnectionState>.Remove
	|-LinkedList<object>.Remove
	*/

	// RVA: -1 Offset: -1
	public void Remove(LinkedListNode<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A37A4 Offset: 0x19A37A4 VA: 0x19A37A4
	|-LinkedList<Action>.Remove
	|-LinkedList<WebConnectionGroup.ConnectionState>.Remove
	|-LinkedList<object>.Remove
	|-LinkedList<CachedCodeEntry>.Remove
	*/

	// RVA: -1 Offset: -1
	public void RemoveLast() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A3804 Offset: 0x19A3804 VA: 0x19A3804
	|-LinkedList<object>.RemoveLast
	|-LinkedList<CachedCodeEntry>.RemoveLast
	*/

	// RVA: -1 Offset: -1 Slot: 19
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A38AC Offset: 0x19A38AC VA: 0x19A38AC
	|-LinkedList<object>.GetObjectData
	*/

	// RVA: -1 Offset: -1 Slot: 20
	public virtual void OnDeserialization(object sender) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A3A38 Offset: 0x19A3A38 VA: 0x19A3A38
	|-LinkedList<object>.OnDeserialization
	*/

	// RVA: -1 Offset: -1
	private void InternalInsertNodeBefore(LinkedListNode<T> node, LinkedListNode<T> newNode) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A3C18 Offset: 0x19A3C18 VA: 0x19A3C18
	|-LinkedList<object>.InternalInsertNodeBefore
	*/

	// RVA: -1 Offset: -1
	private void InternalInsertNodeToEmptyList(LinkedListNode<T> newNode) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A3C60 Offset: 0x19A3C60 VA: 0x19A3C60
	|-LinkedList<object>.InternalInsertNodeToEmptyList
	*/

	// RVA: -1 Offset: -1
	internal void InternalRemoveNode(LinkedListNode<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A3C8C Offset: 0x19A3C8C VA: 0x19A3C8C
	|-LinkedList<object>.InternalRemoveNode
	*/

	// RVA: -1 Offset: -1
	internal void ValidateNewNode(LinkedListNode<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A3D24 Offset: 0x19A3D24 VA: 0x19A3D24
	|-LinkedList<object>.ValidateNewNode
	*/

	// RVA: -1 Offset: -1
	internal void ValidateNode(LinkedListNode<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A3DD8 Offset: 0x19A3DD8 VA: 0x19A3DD8
	|-LinkedList<object>.ValidateNode
	*/

	// RVA: -1 Offset: -1 Slot: 15
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A3E9C Offset: 0x19A3E9C VA: 0x19A3E9C
	|-LinkedList<object>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1 Slot: 13
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A3F14 Offset: 0x19A3F14 VA: 0x19A3F14
	|-LinkedList<object>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A4278 Offset: 0x19A4278 VA: 0x19A4278
	|-LinkedList<object>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Namespace: 
[Serializable]
