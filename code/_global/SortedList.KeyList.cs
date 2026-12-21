// namespace: (global)
// kind: class
// source: dump.cs lines 99922-99987

private class SortedList.KeyList : IList, ICollection, IEnumerable // TypeDefIndex: 1459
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

	// RVA: 0x20D57F0 Offset: 0x20D57F0 VA: 0x20D57F0
	internal void .ctor(SortedList sortedList) { }

	// RVA: 0x20D5F28 Offset: 0x20D5F28 VA: 0x20D5F28 Slot: 19
	public virtual int get_Count() { }

	// RVA: 0x20D5F44 Offset: 0x20D5F44 VA: 0x20D5F44 Slot: 20
	public virtual bool get_IsReadOnly() { }

	// RVA: 0x20D5F4C Offset: 0x20D5F4C VA: 0x20D5F4C Slot: 21
	public virtual bool get_IsFixedSize() { }

	// RVA: 0x20D5F54 Offset: 0x20D5F54 VA: 0x20D5F54 Slot: 22
	public virtual object get_SyncRoot() { }

	// RVA: 0x20D5F78 Offset: 0x20D5F78 VA: 0x20D5F78 Slot: 23
	public virtual int Add(object key) { }

	// RVA: 0x20D5FF8 Offset: 0x20D5FF8 VA: 0x20D5FF8 Slot: 24
	public virtual void Clear() { }

	// RVA: 0x20D6078 Offset: 0x20D6078 VA: 0x20D6078 Slot: 25
	public virtual bool Contains(object key) { }

	// RVA: 0x20D609C Offset: 0x20D609C VA: 0x20D609C Slot: 26
	public virtual void CopyTo(Array array, int arrayIndex) { }

	// RVA: 0x20D618C Offset: 0x20D618C VA: 0x20D618C Slot: 27
	public virtual void Insert(int index, object value) { }

	// RVA: 0x20D620C Offset: 0x20D620C VA: 0x20D620C Slot: 28
	public virtual object get_Item(int index) { }

	// RVA: 0x20D6230 Offset: 0x20D6230 VA: 0x20D6230 Slot: 29
	public virtual void set_Item(int index, object value) { }

	// RVA: 0x20D62B0 Offset: 0x20D62B0 VA: 0x20D62B0 Slot: 30
	public virtual IEnumerator GetEnumerator() { }

	// RVA: 0x20D634C Offset: 0x20D634C VA: 0x20D634C Slot: 31
	public virtual int IndexOf(object key) { }

	// RVA: 0x20D6444 Offset: 0x20D6444 VA: 0x20D6444 Slot: 32
	public virtual void Remove(object key) { }

	// RVA: 0x20D64C4 Offset: 0x20D64C4 VA: 0x20D64C4 Slot: 33
	public virtual void RemoveAt(int index) { }
}

// Namespace: 
[DefaultMemberAttribute] // RVA: 0xD93DE8 Offset: 0xD93DE8 VA: 0xD93DE8
[Serializable]
