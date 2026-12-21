// namespace: (global)
// kind: class
// source: dump.cs lines 99396-99434

private class ListDictionaryInternal.NodeEnumerator : IDictionaryEnumerator, IEnumerator // TypeDefIndex: 1448
{
	// Fields
	private ListDictionaryInternal list; // 0x10
	private ListDictionaryInternal.DictionaryNode current; // 0x18
	private int version; // 0x20
	private bool start; // 0x24

	// Properties
	public object Current { get; }
	public DictionaryEntry Entry { get; }
	public object Key { get; }
	public object Value { get; }

	// Methods

	// RVA: 0x20D294C Offset: 0x20D294C VA: 0x20D294C
	public void .ctor(ListDictionaryInternal list) { }

	// RVA: 0x20D2B20 Offset: 0x20D2B20 VA: 0x20D2B20 Slot: 8
	public object get_Current() { }

	// RVA: 0x20D2B8C Offset: 0x20D2B8C VA: 0x20D2B8C Slot: 6
	public DictionaryEntry get_Entry() { }

	// RVA: 0x20D2C28 Offset: 0x20D2C28 VA: 0x20D2C28 Slot: 4
	public object get_Key() { }

	// RVA: 0x20D2CC4 Offset: 0x20D2CC4 VA: 0x20D2CC4 Slot: 5
	public object get_Value() { }

	// RVA: 0x20D2D60 Offset: 0x20D2D60 VA: 0x20D2D60 Slot: 7
	public bool MoveNext() { }

	// RVA: 0x20D2E38 Offset: 0x20D2E38 VA: 0x20D2E38 Slot: 9
	public void Reset() { }
}

// Namespace: 
