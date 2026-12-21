// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 214296-214417

public class EventDescriptorCollection : ICollection, IEnumerable, IList // TypeDefIndex: 2668
{
	// Fields
	private EventDescriptor[] events; // 0x10
	private string[] namedSort; // 0x18
	private IComparer comparer; // 0x20
	private bool eventsOwned; // 0x28
	private bool needSort; // 0x29
	private int eventCount; // 0x2C
	private bool readOnly; // 0x30
	public static readonly EventDescriptorCollection Empty; // 0x0

	// Properties
	public int Count { get; }
	public virtual EventDescriptor Item { get; }
	private int System.Collections.ICollection.Count { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	private object System.Collections.IList.Item { get; set; }
	private bool System.Collections.IList.IsReadOnly { get; }
	private bool System.Collections.IList.IsFixedSize { get; }

	// Methods

	// RVA: 0x22704F8 Offset: 0x22704F8 VA: 0x22704F8
	public void .ctor(EventDescriptor[] events) { }

	// RVA: 0x2270590 Offset: 0x2270590 VA: 0x2270590
	public void .ctor(EventDescriptor[] events, bool readOnly) { }

	// RVA: 0x22705BC Offset: 0x22705BC VA: 0x22705BC
	public int get_Count() { }

	// RVA: 0x22705C4 Offset: 0x22705C4 VA: 0x22705C4 Slot: 19
	public virtual EventDescriptor get_Item(int index) { }

	// RVA: 0x2270734 Offset: 0x2270734 VA: 0x2270734
	public int Add(EventDescriptor value) { }

	// RVA: 0x2270938 Offset: 0x2270938 VA: 0x2270938
	public void Clear() { }

	// RVA: 0x22709B4 Offset: 0x22709B4 VA: 0x22709B4
	public bool Contains(EventDescriptor value) { }

	// RVA: 0x2270A38 Offset: 0x2270A38 VA: 0x2270A38 Slot: 4
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	// RVA: 0x2270680 Offset: 0x2270680 VA: 0x2270680
	private void EnsureEventsOwned() { }

	// RVA: 0x227082C Offset: 0x227082C VA: 0x227082C
	private void EnsureSize(int sizeNeeded) { }

	// RVA: 0x22709D0 Offset: 0x22709D0 VA: 0x22709D0
	public int IndexOf(EventDescriptor value) { }

	// RVA: 0x2270D78 Offset: 0x2270D78 VA: 0x2270D78
	public void Insert(int index, EventDescriptor value) { }

	// RVA: 0x2270E90 Offset: 0x2270E90 VA: 0x2270E90
	public void Remove(EventDescriptor value) { }

	// RVA: 0x2270F40 Offset: 0x2270F40 VA: 0x2270F40
	public void RemoveAt(int index) { }

	// RVA: 0x2271034 Offset: 0x2271034 VA: 0x2271034
	public IEnumerator GetEnumerator() { }

	// RVA: 0x2270A80 Offset: 0x2270A80 VA: 0x2270A80
	protected void InternalSort(string[] names) { }

	// RVA: 0x22710DC Offset: 0x22710DC VA: 0x22710DC
	protected void InternalSort(IComparer sorter) { }

	// RVA: 0x2271170 Offset: 0x2271170 VA: 0x2271170 Slot: 5
	private int System.Collections.ICollection.get_Count() { }

	// RVA: 0x2271178 Offset: 0x2271178 VA: 0x2271178 Slot: 6
	private object System.Collections.ICollection.get_SyncRoot() { }

	// RVA: 0x2271180 Offset: 0x2271180 VA: 0x2271180 Slot: 7
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x2271184 Offset: 0x2271184 VA: 0x2271184 Slot: 8
	private object System.Collections.IList.get_Item(int index) { }

	// RVA: 0x2271194 Offset: 0x2271194 VA: 0x2271194 Slot: 9
	private void System.Collections.IList.set_Item(int index, object value) { }

	// RVA: 0x2271308 Offset: 0x2271308 VA: 0x2271308 Slot: 10
	private int System.Collections.IList.Add(object value) { }

	// RVA: 0x227139C Offset: 0x227139C VA: 0x227139C Slot: 12
	private void System.Collections.IList.Clear() { }

	// RVA: 0x22713A0 Offset: 0x22713A0 VA: 0x22713A0 Slot: 11
	private bool System.Collections.IList.Contains(object value) { }

	// RVA: 0x2271440 Offset: 0x2271440 VA: 0x2271440 Slot: 15
	private int System.Collections.IList.IndexOf(object value) { }

	// RVA: 0x22714D4 Offset: 0x22714D4 VA: 0x22714D4 Slot: 16
	private void System.Collections.IList.Insert(int index, object value) { }

	// RVA: 0x2271570 Offset: 0x2271570 VA: 0x2271570 Slot: 17
	private void System.Collections.IList.Remove(object value) { }

	// RVA: 0x2271604 Offset: 0x2271604 VA: 0x2271604 Slot: 18
	private void System.Collections.IList.RemoveAt(int index) { }

	// RVA: 0x2271608 Offset: 0x2271608 VA: 0x2271608 Slot: 13
	private bool System.Collections.IList.get_IsReadOnly() { }

	// RVA: 0x2271610 Offset: 0x2271610 VA: 0x2271610 Slot: 14
	private bool System.Collections.IList.get_IsFixedSize() { }

	// RVA: 0x2271618 Offset: 0x2271618 VA: 0x2271618
	private static void .cctor() { }
}

// Namespace: System.ComponentModel
[DefaultMemberAttribute] // RVA: 0xDA32E4 Offset: 0xDA32E4 VA: 0xDA32E4
