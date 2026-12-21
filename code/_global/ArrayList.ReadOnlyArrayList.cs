// namespace: (global)
// kind: class
// source: dump.cs lines 98169-98261

private class ArrayList.ReadOnlyArrayList : ArrayList // TypeDefIndex: 1416
{
	// Fields
	private ArrayList _list; // 0x28

	// Properties
	public override int Count { get; }
	public override bool IsReadOnly { get; }
	public override bool IsFixedSize { get; }
	public override object Item { get; set; }
	public override object SyncRoot { get; }
	public override int Capacity { set; }

	// Methods

	// RVA: 0x20C8A5C Offset: 0x20C8A5C VA: 0x20C8A5C
	internal void .ctor(ArrayList l) { }

	// RVA: 0x20C8AD8 Offset: 0x20C8AD8 VA: 0x20C8AD8 Slot: 21
	public override int get_Count() { }

	// RVA: 0x20C8AFC Offset: 0x20C8AFC VA: 0x20C8AFC Slot: 23
	public override bool get_IsReadOnly() { }

	// RVA: 0x20C8B04 Offset: 0x20C8B04 VA: 0x20C8B04 Slot: 22
	public override bool get_IsFixedSize() { }

	// RVA: 0x20C8B0C Offset: 0x20C8B0C VA: 0x20C8B0C Slot: 25
	public override object get_Item(int index) { }

	// RVA: 0x20C8B30 Offset: 0x20C8B30 VA: 0x20C8B30 Slot: 26
	public override void set_Item(int index, object value) { }

	// RVA: 0x20C8BB0 Offset: 0x20C8BB0 VA: 0x20C8BB0 Slot: 24
	public override object get_SyncRoot() { }

	// RVA: 0x20C8BD4 Offset: 0x20C8BD4 VA: 0x20C8BD4 Slot: 27
	public override int Add(object obj) { }

	// RVA: 0x20C8C54 Offset: 0x20C8C54 VA: 0x20C8C54 Slot: 28
	public override void AddRange(ICollection c) { }

	// RVA: 0x20C8CD4 Offset: 0x20C8CD4 VA: 0x20C8CD4 Slot: 20
	public override void set_Capacity(int value) { }

	// RVA: 0x20C8D54 Offset: 0x20C8D54 VA: 0x20C8D54 Slot: 29
	public override void Clear() { }

	// RVA: 0x20C8DD4 Offset: 0x20C8DD4 VA: 0x20C8DD4 Slot: 30
	public override object Clone() { }

	// RVA: 0x20C8EA0 Offset: 0x20C8EA0 VA: 0x20C8EA0 Slot: 31
	public override bool Contains(object obj) { }

	// RVA: 0x20C8EC4 Offset: 0x20C8EC4 VA: 0x20C8EC4 Slot: 33
	public override void CopyTo(Array array, int index) { }

	// RVA: 0x20C8EE8 Offset: 0x20C8EE8 VA: 0x20C8EE8 Slot: 34
	public override void CopyTo(int index, Array array, int arrayIndex, int count) { }

	// RVA: 0x20C8F0C Offset: 0x20C8F0C VA: 0x20C8F0C Slot: 35
	public override IEnumerator GetEnumerator() { }

	// RVA: 0x20C8F30 Offset: 0x20C8F30 VA: 0x20C8F30 Slot: 36
	public override int IndexOf(object value) { }

	// RVA: 0x20C8F54 Offset: 0x20C8F54 VA: 0x20C8F54 Slot: 37
	public override void Insert(int index, object obj) { }

	// RVA: 0x20C8FD4 Offset: 0x20C8FD4 VA: 0x20C8FD4 Slot: 38
	public override void InsertRange(int index, ICollection c) { }

	// RVA: 0x20C9054 Offset: 0x20C9054 VA: 0x20C9054 Slot: 39
	public override void Remove(object value) { }

	// RVA: 0x20C90D4 Offset: 0x20C90D4 VA: 0x20C90D4 Slot: 40
	public override void RemoveAt(int index) { }

	// RVA: 0x20C9154 Offset: 0x20C9154 VA: 0x20C9154 Slot: 41
	public override void RemoveRange(int index, int count) { }

	// RVA: 0x20C91D4 Offset: 0x20C91D4 VA: 0x20C91D4 Slot: 43
	public override void Sort(int index, int count, IComparer comparer) { }

	// RVA: 0x20C9254 Offset: 0x20C9254 VA: 0x20C9254 Slot: 44
	public override object[] ToArray() { }

	// RVA: 0x20C9278 Offset: 0x20C9278 VA: 0x20C9278 Slot: 45
	public override Array ToArray(Type type) { }
}

// Namespace: 
[Serializable]
