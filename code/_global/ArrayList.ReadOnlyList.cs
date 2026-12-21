// namespace: (global)
// kind: class
// source: dump.cs lines 98103-98168

private class ArrayList.ReadOnlyList : IList, ICollection, IEnumerable // TypeDefIndex: 1415
{
	// Fields
	private IList _list; // 0x10

	// Properties
	public virtual int Count { get; }
	public virtual bool IsReadOnly { get; }
	public virtual bool IsFixedSize { get; }
	public virtual object Item { get; set; }
	public virtual object SyncRoot { get; }

	// Methods

	// RVA: 0x20C929C Offset: 0x20C929C VA: 0x20C929C
	internal void .ctor(IList l) { }

	// RVA: 0x20C92C8 Offset: 0x20C92C8 VA: 0x20C92C8 Slot: 19
	public virtual int get_Count() { }

	// RVA: 0x20C937C Offset: 0x20C937C VA: 0x20C937C Slot: 20
	public virtual bool get_IsReadOnly() { }

	// RVA: 0x20C9384 Offset: 0x20C9384 VA: 0x20C9384 Slot: 21
	public virtual bool get_IsFixedSize() { }

	// RVA: 0x20C938C Offset: 0x20C938C VA: 0x20C938C Slot: 22
	public virtual object get_Item(int index) { }

	// RVA: 0x20C944C Offset: 0x20C944C VA: 0x20C944C Slot: 23
	public virtual void set_Item(int index, object value) { }

	// RVA: 0x20C94CC Offset: 0x20C94CC VA: 0x20C94CC Slot: 24
	public virtual object get_SyncRoot() { }

	// RVA: 0x20C9580 Offset: 0x20C9580 VA: 0x20C9580 Slot: 25
	public virtual int Add(object obj) { }

	// RVA: 0x20C9600 Offset: 0x20C9600 VA: 0x20C9600 Slot: 26
	public virtual void Clear() { }

	// RVA: 0x20C9680 Offset: 0x20C9680 VA: 0x20C9680 Slot: 27
	public virtual bool Contains(object obj) { }

	// RVA: 0x20C9744 Offset: 0x20C9744 VA: 0x20C9744 Slot: 28
	public virtual void CopyTo(Array array, int index) { }

	// RVA: 0x20C980C Offset: 0x20C980C VA: 0x20C980C Slot: 29
	public virtual IEnumerator GetEnumerator() { }

	// RVA: 0x20C98BC Offset: 0x20C98BC VA: 0x20C98BC Slot: 30
	public virtual int IndexOf(object value) { }

	// RVA: 0x20C9980 Offset: 0x20C9980 VA: 0x20C9980 Slot: 31
	public virtual void Insert(int index, object obj) { }

	// RVA: 0x20C9A00 Offset: 0x20C9A00 VA: 0x20C9A00 Slot: 32
	public virtual void Remove(object value) { }

	// RVA: 0x20C9A80 Offset: 0x20C9A80 VA: 0x20C9A80 Slot: 33
	public virtual void RemoveAt(int index) { }
}

// Namespace: 
[DefaultMemberAttribute] // RVA: 0xD9379C Offset: 0xD9379C VA: 0xD9379C
[Serializable]
