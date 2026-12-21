// namespace: (global)
// kind: class
// source: dump.cs lines 98953-99030

private class Hashtable.SyncHashtable : Hashtable, IEnumerable // TypeDefIndex: 1432
{
	// Fields
	protected Hashtable _table; // 0x50

	// Properties
	public override int Count { get; }
	public override bool IsReadOnly { get; }
	public override object Item { get; set; }
	public override object SyncRoot { get; }
	public override ICollection Keys { get; }
	public override ICollection Values { get; }

	// Methods

	// RVA: 0x20CFDE4 Offset: 0x20CFDE4 VA: 0x20CFDE4
	internal void .ctor(Hashtable table) { }

	// RVA: 0x20D1110 Offset: 0x20D1110 VA: 0x20D1110
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x20D1258 Offset: 0x20D1258 VA: 0x20D1258 Slot: 38
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x20D13C8 Offset: 0x20D13C8 VA: 0x20D13C8 Slot: 37
	public override int get_Count() { }

	// RVA: 0x20D13EC Offset: 0x20D13EC VA: 0x20D13EC Slot: 31
	public override bool get_IsReadOnly() { }

	// RVA: 0x20D1410 Offset: 0x20D1410 VA: 0x20D1410 Slot: 27
	public override object get_Item(object key) { }

	// RVA: 0x20D1434 Offset: 0x20D1434 VA: 0x20D1434 Slot: 28
	public override void set_Item(object key, object value) { }

	// RVA: 0x20D1508 Offset: 0x20D1508 VA: 0x20D1508 Slot: 36
	public override object get_SyncRoot() { }

	// RVA: 0x20D152C Offset: 0x20D152C VA: 0x20D152C Slot: 21
	public override void Add(object key, object value) { }

	// RVA: 0x20D1600 Offset: 0x20D1600 VA: 0x20D1600 Slot: 22
	public override void Clear() { }

	// RVA: 0x20D16BC Offset: 0x20D16BC VA: 0x20D16BC Slot: 24
	public override bool Contains(object key) { }

	// RVA: 0x20D16E0 Offset: 0x20D16E0 VA: 0x20D16E0 Slot: 25
	public override bool ContainsKey(object key) { }

	// RVA: 0x20D17A8 Offset: 0x20D17A8 VA: 0x20D17A8 Slot: 26
	public override void CopyTo(Array array, int arrayIndex) { }

	// RVA: 0x20D187C Offset: 0x20D187C VA: 0x20D187C Slot: 23
	public override object Clone() { }

	// RVA: 0x20D19B0 Offset: 0x20D19B0 VA: 0x20D19B0 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x20D19D4 Offset: 0x20D19D4 VA: 0x20D19D4 Slot: 29
	public override IDictionaryEnumerator GetEnumerator() { }

	// RVA: 0x20D19F8 Offset: 0x20D19F8 VA: 0x20D19F8 Slot: 33
	public override ICollection get_Keys() { }

	// RVA: 0x20D1AC4 Offset: 0x20D1AC4 VA: 0x20D1AC4 Slot: 34
	public override ICollection get_Values() { }

	// RVA: 0x20D1B90 Offset: 0x20D1B90 VA: 0x20D1B90 Slot: 35
	public override void Remove(object key) { }

	// RVA: 0x20D1C54 Offset: 0x20D1C54 VA: 0x20D1C54 Slot: 39
	public override void OnDeserialization(object sender) { }
}

// Namespace: 
[Serializable]
