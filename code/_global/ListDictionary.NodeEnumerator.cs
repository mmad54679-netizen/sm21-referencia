// namespace: (global)
// kind: class
// source: dump.cs lines 225431-225469

private class ListDictionary.NodeEnumerator : IDictionaryEnumerator, IEnumerator // TypeDefIndex: 3000
{
	// Fields
	private ListDictionary list; // 0x10
	private ListDictionary.DictionaryNode current; // 0x18
	private int version; // 0x20
	private bool start; // 0x24

	// Properties
	public object Current { get; }
	public DictionaryEntry Entry { get; }
	public object Key { get; }
	public object Value { get; }

	// Methods

	// RVA: 0x2263A00 Offset: 0x2263A00 VA: 0x2263A00
	public void .ctor(ListDictionary list) { }

	// RVA: 0x2263AA8 Offset: 0x2263AA8 VA: 0x2263AA8 Slot: 8
	public object get_Current() { }

	// RVA: 0x2263B14 Offset: 0x2263B14 VA: 0x2263B14 Slot: 6
	public DictionaryEntry get_Entry() { }

	// RVA: 0x2263BBC Offset: 0x2263BBC VA: 0x2263BBC Slot: 4
	public object get_Key() { }

	// RVA: 0x2263C48 Offset: 0x2263C48 VA: 0x2263C48 Slot: 5
	public object get_Value() { }

	// RVA: 0x2263CD4 Offset: 0x2263CD4 VA: 0x2263CD4 Slot: 7
	public bool MoveNext() { }

	// RVA: 0x2263D9C Offset: 0x2263D9C VA: 0x2263D9C Slot: 9
	public void Reset() { }
}

// Namespace: 
