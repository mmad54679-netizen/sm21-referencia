// namespace: (global)
// kind: class
// source: dump.cs lines 99988-100051

private class SortedList.ValueList : IList, ICollection, IEnumerable // TypeDefIndex: 1460
{
	// Fields
	private SortedList sortedList; // 0x10

	// Properties
	public virtual int Count { get; }
	public virtual bool IsReadOnly { get; }
	public virtual bool IsFixedSize { get; }
	public virtual object SyncRoot { get; }
	public virtual object Item { get; set; }

	// Methods

	// RVA: 0x20D588C Offset: 0x20D588C VA: 0x20D588C
	internal void .ctor(SortedList sortedList) { }

	// RVA: 0x20D7908 Offset: 0x20D7908 VA: 0x20D7908 Slot: 19
	public virtual int get_Count() { }

	// RVA: 0x20D7924 Offset: 0x20D7924 VA: 0x20D7924 Slot: 20
	public virtual bool get_IsReadOnly() { }

	// RVA: 0x20D792C Offset: 0x20D792C VA: 0x20D792C Slot: 21
	public virtual bool get_IsFixedSize() { }

	// RVA: 0x20D7934 Offset: 0x20D7934 VA: 0x20D7934 Slot: 22
	public virtual object get_SyncRoot() { }

	// RVA: 0x20D7958 Offset: 0x20D7958 VA: 0x20D7958 Slot: 23
	public virtual int Add(object key) { }

	// RVA: 0x20D79D8 Offset: 0x20D79D8 VA: 0x20D79D8 Slot: 24
	public virtual void Clear() { }

	// RVA: 0x20D7A58 Offset: 0x20D7A58 VA: 0x20D7A58 Slot: 25
	public virtual bool Contains(object value) { }

	// RVA: 0x20D7A7C Offset: 0x20D7A7C VA: 0x20D7A7C Slot: 26
	public virtual void CopyTo(Array array, int arrayIndex) { }

	// RVA: 0x20D7B6C Offset: 0x20D7B6C VA: 0x20D7B6C Slot: 27
	public virtual void Insert(int index, object value) { }

	// RVA: 0x20D7BEC Offset: 0x20D7BEC VA: 0x20D7BEC Slot: 28
	public virtual object get_Item(int index) { }

	// RVA: 0x20D7C10 Offset: 0x20D7C10 VA: 0x20D7C10 Slot: 29
	public virtual void set_Item(int index, object value) { }

	// RVA: 0x20D7C90 Offset: 0x20D7C90 VA: 0x20D7C90 Slot: 30
	public virtual IEnumerator GetEnumerator() { }

	// RVA: 0x20D7D2C Offset: 0x20D7D2C VA: 0x20D7D2C Slot: 31
	public virtual int IndexOf(object value) { }

	// RVA: 0x20D7DB4 Offset: 0x20D7DB4 VA: 0x20D7DB4 Slot: 32
	public virtual void Remove(object value) { }

	// RVA: 0x20D7E34 Offset: 0x20D7E34 VA: 0x20D7E34 Slot: 33
	public virtual void RemoveAt(int index) { }
}

// Namespace: 
