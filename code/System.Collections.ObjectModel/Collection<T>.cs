// namespace: System.Collections.ObjectModel
// kind: class
// source: dump.cs lines 100149-100527

public class Collection<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection, IReadOnlyList<T>, IReadOnlyCollection<T> // TypeDefIndex: 1465
{
	// Fields
	private IList<T> items; // 0x0
	private object _syncRoot; // 0x0

	// Properties
	public int Count { get; }
	protected IList<T> Items { get; }
	public T Item { get; set; }
	private bool System.Collections.Generic.ICollection<T>.IsReadOnly { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	private object System.Collections.IList.Item { get; set; }
	private bool System.Collections.IList.IsReadOnly { get; }
	private bool System.Collections.IList.IsFixedSize { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2691160 Offset: 0x2691160 VA: 0x2691160
	|-Collection<JsonConverter>..ctor
	|-Collection<IEnumerable<Claim>>..ctor
	|-Collection<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IList<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26911D8 Offset: 0x26911D8 VA: 0x26911D8
	|-Collection<JToken>..ctor
	|-Collection<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 33
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x269121C Offset: 0x269121C VA: 0x269121C
	|-Collection<JsonConverter>.get_Count
	|-Collection<JToken>.get_Count
	|-Collection<JsonProperty>.get_Count
	|-Collection<IEnumerable<Claim>>.get_Count
	|-Collection<object>.get_Count
	*/

	// RVA: -1 Offset: -1
	protected IList<T> get_Items() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26912B8 Offset: 0x26912B8 VA: 0x26912B8
	|-Collection<JToken>.get_Items
	|-Collection<JsonProperty>.get_Items
	|-Collection<object>.get_Items
	*/

	// RVA: -1 Offset: -1 Slot: 32
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26912C0 Offset: 0x26912C0 VA: 0x26912C0
	|-Collection<JToken>.get_Item
	|-Collection<JsonProperty>.get_Item
	|-Collection<JsonConverter>.get_Item
	|-Collection<IEnumerable<Claim>>.get_Item
	|-Collection<object>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x269136C Offset: 0x269136C VA: 0x269136C
	|-Collection<JsonConverter>.set_Item
	|-Collection<JToken>.set_Item
	|-Collection<JsonProperty>.set_Item
	|-Collection<object>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26914F4 Offset: 0x26914F4 VA: 0x26914F4
	|-Collection<JsonConverter>.Add
	|-Collection<JToken>.Add
	|-Collection<JsonProperty>.Add
	|-Collection<object>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 22
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2691664 Offset: 0x2691664 VA: 0x2691664
	|-Collection<JsonConverter>.Clear
	|-Collection<JToken>.Clear
	|-Collection<JsonProperty>.Clear
	|-Collection<object>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void CopyTo(T[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2691738 Offset: 0x2691738 VA: 0x2691738
	|-Collection<JsonConverter>.CopyTo
	|-Collection<JToken>.CopyTo
	|-Collection<JsonProperty>.CopyTo
	|-Collection<object>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26917F0 Offset: 0x26917F0 VA: 0x26917F0
	|-Collection<JsonConverter>.Contains
	|-Collection<JToken>.Contains
	|-Collection<JsonProperty>.Contains
	|-Collection<object>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public IEnumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26918A0 Offset: 0x26918A0 VA: 0x26918A0
	|-Collection<JToken>.GetEnumerator
	|-Collection<JsonProperty>.GetEnumerator
	|-Collection<JsonConverter>.GetEnumerator
	|-Collection<object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public int IndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x269193C Offset: 0x269193C VA: 0x269193C
	|-Collection<JsonConverter>.IndexOf
	|-Collection<JToken>.IndexOf
	|-Collection<JsonProperty>.IndexOf
	|-Collection<object>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Insert(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26919EC Offset: 0x26919EC VA: 0x26919EC
	|-Collection<JsonConverter>.Insert
	|-Collection<JToken>.Insert
	|-Collection<JsonProperty>.Insert
	|-Collection<object>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2691B7C Offset: 0x2691B7C VA: 0x2691B7C
	|-Collection<JsonConverter>.Remove
	|-Collection<JToken>.Remove
	|-Collection<JsonProperty>.Remove
	|-Collection<object>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 28
	public void RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2691D04 Offset: 0x2691D04 VA: 0x2691D04
	|-Collection<JsonConverter>.RemoveAt
	|-Collection<JToken>.RemoveAt
	|-Collection<JsonProperty>.RemoveAt
	|-Collection<object>.RemoveAt
	*/

	// RVA: -1 Offset: -1 Slot: 34
	protected virtual void ClearItems() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2691E84 Offset: 0x2691E84 VA: 0x2691E84
	|-Collection<JsonConverter>.ClearItems
	|-Collection<JToken>.ClearItems
	|-Collection<object>.ClearItems
	*/

	// RVA: -1 Offset: -1 Slot: 35
	protected virtual void InsertItem(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2691F24 Offset: 0x2691F24 VA: 0x2691F24
	|-Collection<JsonConverter>.InsertItem
	|-Collection<JToken>.InsertItem
	|-Collection<object>.InsertItem
	*/

	// RVA: -1 Offset: -1 Slot: 36
	protected virtual void RemoveItem(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2691FDC Offset: 0x2691FDC VA: 0x2691FDC
	|-Collection<JsonConverter>.RemoveItem
	|-Collection<JToken>.RemoveItem
	|-Collection<object>.RemoveItem
	*/

	// RVA: -1 Offset: -1 Slot: 37
	protected virtual void SetItem(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x269208C Offset: 0x269208C VA: 0x269208C
	|-Collection<JsonConverter>.SetItem
	|-Collection<JToken>.SetItem
	|-Collection<object>.SetItem
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2692144 Offset: 0x2692144 VA: 0x2692144
	|-Collection<JsonConverter>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|-Collection<JToken>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|-Collection<JsonProperty>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|-Collection<object>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26921E4 Offset: 0x26921E4 VA: 0x26921E4
	|-Collection<JsonConverter>.System.Collections.IEnumerable.GetEnumerator
	|-Collection<JToken>.System.Collections.IEnumerable.GetEnumerator
	|-Collection<JsonProperty>.System.Collections.IEnumerable.GetEnumerator
	|-Collection<object>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 31
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2692294 Offset: 0x2692294 VA: 0x2692294
	|-Collection<JsonConverter>.System.Collections.ICollection.get_SyncRoot
	|-Collection<JToken>.System.Collections.ICollection.get_SyncRoot
	|-Collection<JsonProperty>.System.Collections.ICollection.get_SyncRoot
	|-Collection<object>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1 Slot: 29
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26923A0 Offset: 0x26923A0 VA: 0x26923A0
	|-Collection<JsonConverter>.System.Collections.ICollection.CopyTo
	|-Collection<JToken>.System.Collections.ICollection.CopyTo
	|-Collection<JsonProperty>.System.Collections.ICollection.CopyTo
	|-Collection<object>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private object System.Collections.IList.get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2692870 Offset: 0x2692870 VA: 0x2692870
	|-Collection<JsonConverter>.System.Collections.IList.get_Item
	|-Collection<JToken>.System.Collections.IList.get_Item
	|-Collection<JsonProperty>.System.Collections.IList.get_Item
	|-Collection<object>.System.Collections.IList.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 19
	private void System.Collections.IList.set_Item(int index, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x269291C Offset: 0x269291C VA: 0x269291C
	|-Collection<JsonConverter>.System.Collections.IList.set_Item
	|-Collection<JToken>.System.Collections.IList.set_Item
	|-Collection<JsonProperty>.System.Collections.IList.set_Item
	|-Collection<object>.System.Collections.IList.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 23
	private bool System.Collections.IList.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2692AC4 Offset: 0x2692AC4 VA: 0x2692AC4
	|-Collection<JsonConverter>.System.Collections.IList.get_IsReadOnly
	|-Collection<JToken>.System.Collections.IList.get_IsReadOnly
	|-Collection<JsonProperty>.System.Collections.IList.get_IsReadOnly
	|-Collection<object>.System.Collections.IList.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 24
	private bool System.Collections.IList.get_IsFixedSize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2692B64 Offset: 0x2692B64 VA: 0x2692B64
	|-Collection<JsonConverter>.System.Collections.IList.get_IsFixedSize
	|-Collection<JToken>.System.Collections.IList.get_IsFixedSize
	|-Collection<JsonProperty>.System.Collections.IList.get_IsFixedSize
	|-Collection<object>.System.Collections.IList.get_IsFixedSize
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private int System.Collections.IList.Add(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2692CA4 Offset: 0x2692CA4 VA: 0x2692CA4
	|-Collection<JsonConverter>.System.Collections.IList.Add
	|-Collection<JToken>.System.Collections.IList.Add
	|-Collection<JsonProperty>.System.Collections.IList.Add
	|-Collection<object>.System.Collections.IList.Add
	*/

	// RVA: -1 Offset: -1 Slot: 21
	private bool System.Collections.IList.Contains(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2692EF0 Offset: 0x2692EF0 VA: 0x2692EF0
	|-Collection<JsonConverter>.System.Collections.IList.Contains
	|-Collection<JToken>.System.Collections.IList.Contains
	|-Collection<JsonProperty>.System.Collections.IList.Contains
	|-Collection<object>.System.Collections.IList.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 25
	private int System.Collections.IList.IndexOf(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2692FC4 Offset: 0x2692FC4 VA: 0x2692FC4
	|-Collection<JsonConverter>.System.Collections.IList.IndexOf
	|-Collection<JToken>.System.Collections.IList.IndexOf
	|-Collection<JsonProperty>.System.Collections.IList.IndexOf
	|-Collection<object>.System.Collections.IList.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 26
	private void System.Collections.IList.Insert(int index, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2693098 Offset: 0x2693098 VA: 0x2693098
	|-Collection<JsonConverter>.System.Collections.IList.Insert
	|-Collection<JToken>.System.Collections.IList.Insert
	|-Collection<JsonProperty>.System.Collections.IList.Insert
	|-Collection<object>.System.Collections.IList.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 27
	private void System.Collections.IList.Remove(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26932DC Offset: 0x26932DC VA: 0x26932DC
	|-Collection<JsonConverter>.System.Collections.IList.Remove
	|-Collection<JToken>.System.Collections.IList.Remove
	|-Collection<JsonProperty>.System.Collections.IList.Remove
	|-Collection<object>.System.Collections.IList.Remove
	*/

	// RVA: -1 Offset: -1
	private static bool IsCompatibleObject(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2693444 Offset: 0x2693444 VA: 0x2693444
	|-Collection<object>.IsCompatibleObject
	*/
}

// Namespace: System.Collections.ObjectModel
[DebuggerDisplayAttribute] // RVA: 0xD93F7C Offset: 0xD93F7C VA: 0xD93F7C
[DefaultMemberAttribute] // RVA: 0xD93F7C Offset: 0xD93F7C VA: 0xD93F7C
[DebuggerTypeProxyAttribute] // RVA: 0xD93F7C Offset: 0xD93F7C VA: 0xD93F7C
[ComVisibleAttribute] // RVA: 0xD93F7C Offset: 0xD93F7C VA: 0xD93F7C
[Serializable]
