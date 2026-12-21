// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 215105-215268

public class PropertyDescriptorCollection : ICollection, IEnumerable, IList, IDictionary // TypeDefIndex: 2701
{
	// Fields
	public static readonly PropertyDescriptorCollection Empty; // 0x0
	private IDictionary cachedFoundProperties; // 0x10
	private bool cachedIgnoreCase; // 0x18
	private PropertyDescriptor[] properties; // 0x20
	private int propCount; // 0x28
	private string[] namedSort; // 0x30
	private IComparer comparer; // 0x38
	private bool propsOwned; // 0x40
	private bool needSort; // 0x41
	private bool readOnly; // 0x42

	// Properties
	public int Count { get; }
	public virtual PropertyDescriptor Item { get; }
	public virtual PropertyDescriptor Item { get; }
	private int System.Collections.ICollection.Count { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	private bool System.Collections.IDictionary.IsReadOnly { get; }
	private object System.Collections.IDictionary.Item { get; set; }
	private ICollection System.Collections.IDictionary.Keys { get; }
	private ICollection System.Collections.IDictionary.Values { get; }
	private bool System.Collections.IList.IsReadOnly { get; }
	private bool System.Collections.IList.IsFixedSize { get; }
	private object System.Collections.IList.Item { get; set; }

	// Methods

	// RVA: 0x2276720 Offset: 0x2276720 VA: 0x2276720
	public void .ctor(PropertyDescriptor[] properties) { }

	// RVA: 0x22767B8 Offset: 0x22767B8 VA: 0x22767B8
	public void .ctor(PropertyDescriptor[] properties, bool readOnly) { }

	// RVA: 0x22767E4 Offset: 0x22767E4 VA: 0x22767E4
	public int get_Count() { }

	// RVA: 0x22767EC Offset: 0x22767EC VA: 0x22767EC Slot: 29
	public virtual PropertyDescriptor get_Item(int index) { }

	// RVA: 0x227695C Offset: 0x227695C VA: 0x227695C Slot: 30
	public virtual PropertyDescriptor get_Item(string name) { }

	// RVA: 0x2276970 Offset: 0x2276970 VA: 0x2276970
	public int Add(PropertyDescriptor value) { }

	// RVA: 0x2276B74 Offset: 0x2276B74 VA: 0x2276B74
	public void Clear() { }

	// RVA: 0x2276BF4 Offset: 0x2276BF4 VA: 0x2276BF4
	public bool Contains(PropertyDescriptor value) { }

	// RVA: 0x2276C78 Offset: 0x2276C78 VA: 0x2276C78 Slot: 4
	public void CopyTo(Array array, int index) { }

	// RVA: 0x22768A8 Offset: 0x22768A8 VA: 0x22768A8
	private void EnsurePropsOwned() { }

	// RVA: 0x2276A68 Offset: 0x2276A68 VA: 0x2276A68
	private void EnsureSize(int sizeNeeded) { }

	// RVA: 0x2276FB8 Offset: 0x2276FB8 VA: 0x2276FB8 Slot: 31
	public virtual PropertyDescriptor Find(string name, bool ignoreCase) { }

	// RVA: 0x2276C10 Offset: 0x2276C10 VA: 0x2276C10
	public int IndexOf(PropertyDescriptor value) { }

	// RVA: 0x2277428 Offset: 0x2277428 VA: 0x2277428
	public void Insert(int index, PropertyDescriptor value) { }

	// RVA: 0x2277540 Offset: 0x2277540 VA: 0x2277540
	public void Remove(PropertyDescriptor value) { }

	// RVA: 0x22775F0 Offset: 0x22775F0 VA: 0x22775F0
	public void RemoveAt(int index) { }

	// RVA: 0x2276CC0 Offset: 0x2276CC0 VA: 0x2276CC0
	protected void InternalSort(string[] names) { }

	// RVA: 0x22776E4 Offset: 0x22776E4 VA: 0x22776E4
	protected void InternalSort(IComparer sorter) { }

	// RVA: 0x2277778 Offset: 0x2277778 VA: 0x2277778 Slot: 32
	public virtual IEnumerator GetEnumerator() { }

	// RVA: 0x227781C Offset: 0x227781C VA: 0x227781C Slot: 5
	private int System.Collections.ICollection.get_Count() { }

	// RVA: 0x2277824 Offset: 0x2277824 VA: 0x2277824 Slot: 6
	private object System.Collections.ICollection.get_SyncRoot() { }

	// RVA: 0x227782C Offset: 0x227782C VA: 0x227782C Slot: 24
	private void System.Collections.IDictionary.Add(object key, object value) { }

	// RVA: 0x22778F4 Offset: 0x22778F4 VA: 0x22778F4 Slot: 25
	private void System.Collections.IDictionary.Clear() { }

	// RVA: 0x22778F8 Offset: 0x22778F8 VA: 0x22778F8 Slot: 23
	private bool System.Collections.IDictionary.Contains(object key) { }

	// RVA: 0x2277988 Offset: 0x2277988 VA: 0x2277988 Slot: 27
	private IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

	// RVA: 0x2277A28 Offset: 0x2277A28 VA: 0x2277A28 Slot: 26
	private bool System.Collections.IDictionary.get_IsReadOnly() { }

	// RVA: 0x2277A30 Offset: 0x2277A30 VA: 0x2277A30 Slot: 19
	private object System.Collections.IDictionary.get_Item(object key) { }

	// RVA: 0x2277AB8 Offset: 0x2277AB8 VA: 0x2277AB8 Slot: 20
	private void System.Collections.IDictionary.set_Item(object key, object value) { }

	// RVA: 0x2277E64 Offset: 0x2277E64 VA: 0x2277E64 Slot: 21
	private ICollection System.Collections.IDictionary.get_Keys() { }

	// RVA: 0x2277F6C Offset: 0x2277F6C VA: 0x2277F6C Slot: 22
	private ICollection System.Collections.IDictionary.get_Values() { }

	// RVA: 0x2278048 Offset: 0x2278048 VA: 0x2278048 Slot: 28
	private void System.Collections.IDictionary.Remove(object key) { }

	// RVA: 0x227814C Offset: 0x227814C VA: 0x227814C Slot: 7
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x227815C Offset: 0x227815C VA: 0x227815C Slot: 10
	private int System.Collections.IList.Add(object value) { }

	// RVA: 0x22781F0 Offset: 0x22781F0 VA: 0x22781F0 Slot: 12
	private void System.Collections.IList.Clear() { }

	// RVA: 0x22781F4 Offset: 0x22781F4 VA: 0x22781F4 Slot: 11
	private bool System.Collections.IList.Contains(object value) { }

	// RVA: 0x2278294 Offset: 0x2278294 VA: 0x2278294 Slot: 15
	private int System.Collections.IList.IndexOf(object value) { }

	// RVA: 0x2278328 Offset: 0x2278328 VA: 0x2278328 Slot: 16
	private void System.Collections.IList.Insert(int index, object value) { }

	// RVA: 0x22783C4 Offset: 0x22783C4 VA: 0x22783C4 Slot: 13
	private bool System.Collections.IList.get_IsReadOnly() { }

	// RVA: 0x22783CC Offset: 0x22783CC VA: 0x22783CC Slot: 14
	private bool System.Collections.IList.get_IsFixedSize() { }

	// RVA: 0x22783D4 Offset: 0x22783D4 VA: 0x22783D4 Slot: 17
	private void System.Collections.IList.Remove(object value) { }

	// RVA: 0x2278468 Offset: 0x2278468 VA: 0x2278468 Slot: 18
	private void System.Collections.IList.RemoveAt(int index) { }

	// RVA: 0x227846C Offset: 0x227846C VA: 0x227846C Slot: 8
	private object System.Collections.IList.get_Item(int index) { }

	// RVA: 0x227847C Offset: 0x227847C VA: 0x227847C Slot: 9
	private void System.Collections.IList.set_Item(int index, object value) { }

	// RVA: 0x2278654 Offset: 0x2278654 VA: 0x2278654
	private static void .cctor() { }
}

// Namespace: 
