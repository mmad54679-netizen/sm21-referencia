// namespace: (global)
// kind: class
// source: dump.cs lines 99786-99872

private class SortedList.SyncSortedList : SortedList // TypeDefIndex: 1457
{
	// Fields
	private SortedList _list; // 0x48
	private object _root; // 0x50

	// Properties
	public override int Count { get; }
	public override object SyncRoot { get; }
	public override bool IsReadOnly { get; }
	public override object Item { get; set; }
	public override int Capacity { get; }

	// Methods

	// RVA: 0x20D5E08 Offset: 0x20D5E08 VA: 0x20D5E08
	internal void .ctor(SortedList list) { }

	// RVA: 0x20D6A5C Offset: 0x20D6A5C VA: 0x20D6A5C Slot: 22
	public override int get_Count() { }

	// RVA: 0x20D6B0C Offset: 0x20D6B0C VA: 0x20D6B0C Slot: 26
	public override object get_SyncRoot() { }

	// RVA: 0x20D6B14 Offset: 0x20D6B14 VA: 0x20D6B14 Slot: 25
	public override bool get_IsReadOnly() { }

	// RVA: 0x20D6B38 Offset: 0x20D6B38 VA: 0x20D6B38 Slot: 38
	public override object get_Item(object key) { }

	// RVA: 0x20D6BF0 Offset: 0x20D6BF0 VA: 0x20D6BF0 Slot: 39
	public override void set_Item(object key, object value) { }

	// RVA: 0x20D6CA8 Offset: 0x20D6CA8 VA: 0x20D6CA8 Slot: 19
	public override void Add(object key, object value) { }

	// RVA: 0x20D6D60 Offset: 0x20D6D60 VA: 0x20D6D60 Slot: 20
	public override int get_Capacity() { }

	// RVA: 0x20D6E10 Offset: 0x20D6E10 VA: 0x20D6E10 Slot: 27
	public override void Clear() { }

	// RVA: 0x20D6EB0 Offset: 0x20D6EB0 VA: 0x20D6EB0 Slot: 28
	public override object Clone() { }

	// RVA: 0x20D6F60 Offset: 0x20D6F60 VA: 0x20D6F60 Slot: 29
	public override bool Contains(object key) { }

	// RVA: 0x20D7018 Offset: 0x20D7018 VA: 0x20D7018 Slot: 30
	public override bool ContainsKey(object key) { }

	// RVA: 0x20D70D0 Offset: 0x20D70D0 VA: 0x20D70D0 Slot: 31
	public override bool ContainsValue(object key) { }

	// RVA: 0x20D7188 Offset: 0x20D7188 VA: 0x20D7188 Slot: 32
	public override void CopyTo(Array array, int index) { }

	// RVA: 0x20D7240 Offset: 0x20D7240 VA: 0x20D7240 Slot: 33
	public override object GetByIndex(int index) { }

	// RVA: 0x20D72F8 Offset: 0x20D72F8 VA: 0x20D72F8 Slot: 34
	public override IDictionaryEnumerator GetEnumerator() { }

	// RVA: 0x20D73A8 Offset: 0x20D73A8 VA: 0x20D73A8 Slot: 35
	public override object GetKey(int index) { }

	// RVA: 0x20D7460 Offset: 0x20D7460 VA: 0x20D7460 Slot: 36
	public override IList GetKeyList() { }

	// RVA: 0x20D7510 Offset: 0x20D7510 VA: 0x20D7510 Slot: 37
	public override IList GetValueList() { }

	// RVA: 0x20D75C0 Offset: 0x20D75C0 VA: 0x20D75C0 Slot: 40
	public override int IndexOfKey(object key) { }

	// RVA: 0x20D7700 Offset: 0x20D7700 VA: 0x20D7700 Slot: 41
	public override int IndexOfValue(object value) { }

	// RVA: 0x20D77B8 Offset: 0x20D77B8 VA: 0x20D77B8 Slot: 42
	public override void RemoveAt(int index) { }

	// RVA: 0x20D7860 Offset: 0x20D7860 VA: 0x20D7860 Slot: 43
	public override void Remove(object key) { }
}

// Namespace: 
[Serializable]
