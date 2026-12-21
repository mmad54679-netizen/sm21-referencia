// namespace: System.Collections
// kind: class
// source: dump.cs lines 98456-98556

public abstract class CollectionBase : IList, ICollection, IEnumerable // TypeDefIndex: 1423
{
	// Fields
	private ArrayList list; // 0x10

	// Properties
	protected ArrayList InnerList { get; }
	protected IList List { get; }
	public int Count { get; }
	private bool System.Collections.IList.IsReadOnly { get; }
	private bool System.Collections.IList.IsFixedSize { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	private object System.Collections.IList.Item { get; set; }

	// Methods

	// RVA: 0x20CB130 Offset: 0x20CB130 VA: 0x20CB130
	protected void .ctor() { }

	// RVA: 0x20CB19C Offset: 0x20CB19C VA: 0x20CB19C
	protected ArrayList get_InnerList() { }

	// RVA: 0x20CB208 Offset: 0x20CB208 VA: 0x20CB208
	protected IList get_List() { }

	// RVA: 0x20CB20C Offset: 0x20CB20C VA: 0x20CB20C Slot: 16
	public int get_Count() { }

	// RVA: 0x20CB228 Offset: 0x20CB228 VA: 0x20CB228 Slot: 8
	public void Clear() { }

	// RVA: 0x20CB284 Offset: 0x20CB284 VA: 0x20CB284 Slot: 14
	public void RemoveAt(int index) { }

	// RVA: 0x20CB49C Offset: 0x20CB49C VA: 0x20CB49C Slot: 9
	private bool System.Collections.IList.get_IsReadOnly() { }

	// RVA: 0x20CB4C4 Offset: 0x20CB4C4 VA: 0x20CB4C4 Slot: 10
	private bool System.Collections.IList.get_IsFixedSize() { }

	// RVA: 0x20CB4EC Offset: 0x20CB4EC VA: 0x20CB4EC Slot: 17
	private object System.Collections.ICollection.get_SyncRoot() { }

	// RVA: 0x20CB514 Offset: 0x20CB514 VA: 0x20CB514 Slot: 15
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	// RVA: 0x20CB554 Offset: 0x20CB554 VA: 0x20CB554 Slot: 4
	private object System.Collections.IList.get_Item(int index) { }

	// RVA: 0x20CB640 Offset: 0x20CB640 VA: 0x20CB640 Slot: 5
	private void System.Collections.IList.set_Item(int index, object value) { }

	// RVA: 0x20CB868 Offset: 0x20CB868 VA: 0x20CB868 Slot: 7
	private bool System.Collections.IList.Contains(object value) { }

	// RVA: 0x20CB8A0 Offset: 0x20CB8A0 VA: 0x20CB8A0 Slot: 6
	private int System.Collections.IList.Add(object value) { }

	// RVA: 0x20CBA2C Offset: 0x20CBA2C VA: 0x20CBA2C Slot: 13
	private void System.Collections.IList.Remove(object value) { }

	// RVA: 0x20CBC18 Offset: 0x20CBC18 VA: 0x20CBC18 Slot: 11
	private int System.Collections.IList.IndexOf(object value) { }

	// RVA: 0x20CBC50 Offset: 0x20CBC50 VA: 0x20CBC50 Slot: 12
	private void System.Collections.IList.Insert(int index, object value) { }

	// RVA: 0x20CBE40 Offset: 0x20CBE40 VA: 0x20CBE40 Slot: 18
	public IEnumerator GetEnumerator() { }

	// RVA: 0x20CBE68 Offset: 0x20CBE68 VA: 0x20CBE68 Slot: 19
	protected virtual void OnSet(int index, object oldValue, object newValue) { }

	// RVA: 0x20CBE6C Offset: 0x20CBE6C VA: 0x20CBE6C Slot: 20
	protected virtual void OnInsert(int index, object value) { }

	// RVA: 0x20CBE70 Offset: 0x20CBE70 VA: 0x20CBE70 Slot: 21
	protected virtual void OnClear() { }

	// RVA: 0x20CBE74 Offset: 0x20CBE74 VA: 0x20CBE74 Slot: 22
	protected virtual void OnRemove(int index, object value) { }

	// RVA: 0x20CBE78 Offset: 0x20CBE78 VA: 0x20CBE78 Slot: 23
	protected virtual void OnValidate(object value) { }

	// RVA: 0x20CBEF8 Offset: 0x20CBEF8 VA: 0x20CBEF8 Slot: 24
	protected virtual void OnSetComplete(int index, object oldValue, object newValue) { }

	// RVA: 0x20CBEFC Offset: 0x20CBEFC VA: 0x20CBEFC Slot: 25
	protected virtual void OnInsertComplete(int index, object value) { }

	// RVA: 0x20CBF00 Offset: 0x20CBF00 VA: 0x20CBF00 Slot: 26
	protected virtual void OnClearComplete() { }

	// RVA: 0x20CBF04 Offset: 0x20CBF04 VA: 0x20CBF04 Slot: 27
	protected virtual void OnRemoveComplete(int index, object value) { }
}

// Namespace: System.Collections
[ComVisibleAttribute] // RVA: 0xD9389C Offset: 0xD9389C VA: 0xD9389C
[Serializable]
