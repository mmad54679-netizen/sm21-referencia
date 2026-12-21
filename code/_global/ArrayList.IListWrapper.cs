// namespace: (global)
// kind: class
// source: dump.cs lines 98009-98102

private class ArrayList.IListWrapper : ArrayList // TypeDefIndex: 1414
{
	// Fields
	private IList _list; // 0x28

	// Properties
	public override int Capacity { set; }
	public override int Count { get; }
	public override bool IsReadOnly { get; }
	public override bool IsFixedSize { get; }
	public override object Item { get; set; }
	public override object SyncRoot { get; }

	// Methods

	// RVA: 0x2001A58 Offset: 0x2001A58 VA: 0x2001A58
	internal void .ctor(IList list) { }

	// RVA: 0x2003100 Offset: 0x2003100 VA: 0x2003100 Slot: 20
	public override void set_Capacity(int value) { }

	// RVA: 0x20031C0 Offset: 0x20031C0 VA: 0x20031C0 Slot: 21
	public override int get_Count() { }

	// RVA: 0x2003274 Offset: 0x2003274 VA: 0x2003274 Slot: 23
	public override bool get_IsReadOnly() { }

	// RVA: 0x2003328 Offset: 0x2003328 VA: 0x2003328 Slot: 22
	public override bool get_IsFixedSize() { }

	// RVA: 0x20033DC Offset: 0x20033DC VA: 0x20033DC Slot: 25
	public override object get_Item(int index) { }

	// RVA: 0x200349C Offset: 0x200349C VA: 0x200349C Slot: 26
	public override void set_Item(int index, object value) { }

	// RVA: 0x2003578 Offset: 0x2003578 VA: 0x2003578 Slot: 24
	public override object get_SyncRoot() { }

	// RVA: 0x200362C Offset: 0x200362C VA: 0x200362C Slot: 27
	public override int Add(object obj) { }

	// RVA: 0x2003700 Offset: 0x2003700 VA: 0x2003700 Slot: 28
	public override void AddRange(ICollection c) { }

	// RVA: 0x200374C Offset: 0x200374C VA: 0x200374C Slot: 29
	public override void Clear() { }

	// RVA: 0x20038D8 Offset: 0x20038D8 VA: 0x20038D8 Slot: 30
	public override object Clone() { }

	// RVA: 0x200393C Offset: 0x200393C VA: 0x200393C Slot: 31
	public override bool Contains(object obj) { }

	// RVA: 0x2003A00 Offset: 0x2003A00 VA: 0x2003A00 Slot: 33
	public override void CopyTo(Array array, int index) { }

	// RVA: 0x2003AC8 Offset: 0x2003AC8 VA: 0x2003AC8 Slot: 34
	public override void CopyTo(int index, Array array, int arrayIndex, int count) { }

	// RVA: 0x2003DD0 Offset: 0x2003DD0 VA: 0x2003DD0 Slot: 35
	public override IEnumerator GetEnumerator() { }

	// RVA: 0x2003E80 Offset: 0x2003E80 VA: 0x2003E80 Slot: 36
	public override int IndexOf(object value) { }

	// RVA: 0x2003F44 Offset: 0x2003F44 VA: 0x2003F44 Slot: 37
	public override void Insert(int index, object obj) { }

	// RVA: 0x2004020 Offset: 0x2004020 VA: 0x2004020 Slot: 38
	public override void InsertRange(int index, ICollection c) { }

	// RVA: 0x20043E8 Offset: 0x20043E8 VA: 0x20043E8 Slot: 39
	public override void Remove(object value) { }

	// RVA: 0x2004438 Offset: 0x2004438 VA: 0x2004438 Slot: 40
	public override void RemoveAt(int index) { }

	// RVA: 0x200450C Offset: 0x200450C VA: 0x200450C Slot: 41
	public override void RemoveRange(int index, int count) { }

	// RVA: 0x200473C Offset: 0x200473C VA: 0x200473C Slot: 43
	public override void Sort(int index, int count, IComparer comparer) { }

	// RVA: 0x2004A0C Offset: 0x2004A0C VA: 0x2004A0C Slot: 44
	public override object[] ToArray() { }

	// RVA: 0x2004AFC Offset: 0x2004AFC VA: 0x2004AFC Slot: 45
	public override Array ToArray(Type type) { }
}

// Namespace: 
[DefaultMemberAttribute] // RVA: 0xD93764 Offset: 0xD93764 VA: 0xD93764
[Serializable]
