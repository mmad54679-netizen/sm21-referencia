// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 378614-378835

internal class CollectionWrapper<T> : ICollection<T>, IEnumerable<T>, IEnumerable, IWrappedCollection, IList, ICollection // TypeDefIndex: 6787
{
	// Fields
	[NullableAttribute] // RVA: 0xE15FE4 Offset: 0xE15FE4 VA: 0xE15FE4
	private readonly IList _list; // 0x0
	[NullableAttribute] // RVA: 0xE15FF8 Offset: 0xE15FF8 VA: 0xE15FF8
	private readonly ICollection<T> _genericCollection; // 0x0
	[NullableAttribute] // RVA: 0xE16064 Offset: 0xE16064 VA: 0xE16064
	private object _syncRoot; // 0x0

	// Properties
	public virtual int Count { get; }
	public virtual bool IsReadOnly { get; }
	private bool System.Collections.IList.IsFixedSize { get; }
	private object System.Collections.IList.Item { get; set; }
	private object System.Collections.ICollection.SyncRoot { get; }
	public object UnderlyingCollection { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(IList list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204E934 Offset: 0x204E934 VA: 0x204E934
	|-CollectionWrapper<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(ICollection<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204E9E8 Offset: 0x204E9E8 VA: 0x204E9E8
	|-CollectionWrapper<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 28
	public virtual void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204EA64 Offset: 0x204EA64 VA: 0x204EA64
	|-CollectionWrapper<object>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 29
	public virtual void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204EB94 Offset: 0x204EB94 VA: 0x204EB94
	|-CollectionWrapper<object>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 30
	public virtual bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204ECC8 Offset: 0x204ECC8 VA: 0x204ECC8
	|-CollectionWrapper<object>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 31
	public virtual void CopyTo(T[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204EE04 Offset: 0x204EE04 VA: 0x204EE04
	|-CollectionWrapper<object>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 32
	public virtual int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204EF50 Offset: 0x204EF50 VA: 0x204EF50
	|-CollectionWrapper<object>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 33
	public virtual bool get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204F084 Offset: 0x204F084 VA: 0x204F084
	|-CollectionWrapper<object>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 34
	public virtual bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204F1B8 Offset: 0x204F1B8 VA: 0x204F1B8
	|-CollectionWrapper<object>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 35
	public virtual IEnumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204F39C Offset: 0x204F39C VA: 0x204F39C
	|-CollectionWrapper<object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204F45C Offset: 0x204F45C VA: 0x204F45C
	|-CollectionWrapper<object>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 16
	private int System.Collections.IList.Add(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204F514 Offset: 0x204F514 VA: 0x204F514
	|-CollectionWrapper<object>.System.Collections.IList.Add
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private bool System.Collections.IList.Contains(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204F5D0 Offset: 0x204F5D0 VA: 0x204F5D0
	|-CollectionWrapper<object>.System.Collections.IList.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 21
	private int System.Collections.IList.IndexOf(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204F688 Offset: 0x204F688 VA: 0x204F688
	|-CollectionWrapper<object>.System.Collections.IList.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 24
	private void System.Collections.IList.RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204F818 Offset: 0x204F818 VA: 0x204F818
	|-CollectionWrapper<object>.System.Collections.IList.RemoveAt
	*/

	// RVA: -1 Offset: -1 Slot: 22
	private void System.Collections.IList.Insert(int index, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204F920 Offset: 0x204F920 VA: 0x204F920
	|-CollectionWrapper<object>.System.Collections.IList.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private bool System.Collections.IList.get_IsFixedSize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204FA9C Offset: 0x204FA9C VA: 0x204FA9C
	|-CollectionWrapper<object>.System.Collections.IList.get_IsFixedSize
	*/

	// RVA: -1 Offset: -1 Slot: 23
	private void System.Collections.IList.Remove(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204FBD0 Offset: 0x204FBD0 VA: 0x204FBD0
	|-CollectionWrapper<object>.System.Collections.IList.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 14
	private object System.Collections.IList.get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204FC84 Offset: 0x204FC84 VA: 0x204FC84
	|-CollectionWrapper<object>.System.Collections.IList.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 15
	private void System.Collections.IList.set_Item(int index, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204FD88 Offset: 0x204FD88 VA: 0x204FD88
	|-CollectionWrapper<object>.System.Collections.IList.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 25
	private void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204FF04 Offset: 0x204FF04 VA: 0x204FF04
	|-CollectionWrapper<object>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 27
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204FF90 Offset: 0x204FF90 VA: 0x204FF90
	|-CollectionWrapper<object>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1
	private static void VerifyValueType(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x205000C Offset: 0x205000C VA: 0x205000C
	|-CollectionWrapper<object>.VerifyValueType
	*/

	// RVA: -1 Offset: -1
	private static bool IsCompatibleObject(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2050184 Offset: 0x2050184 VA: 0x2050184
	|-CollectionWrapper<object>.IsCompatibleObject
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public object get_UnderlyingCollection() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20502EC Offset: 0x20502EC VA: 0x20502EC
	|-CollectionWrapper<object>.get_UnderlyingCollection
	*/
}

// Namespace: Newtonsoft.Json.Utilities
