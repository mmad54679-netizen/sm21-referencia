// namespace: (global)
// kind: class
// source: dump.cs lines 225943-225979

private class OrderedDictionary.OrderedDictionaryEnumerator : IDictionaryEnumerator, IEnumerator // TypeDefIndex: 3013
{
	// Fields
	private int _objectReturnType; // 0x10
	private IEnumerator arrayEnumerator; // 0x18

	// Properties
	public object Current { get; }
	public DictionaryEntry Entry { get; }
	public object Key { get; }
	public object Value { get; }

	// Methods

	// RVA: 0x2268314 Offset: 0x2268314 VA: 0x2268314
	internal void .ctor(ArrayList array, int objectReturnType) { }

	// RVA: 0x2268570 Offset: 0x2268570 VA: 0x2268570 Slot: 8
	public object get_Current() { }

	// RVA: 0x2268740 Offset: 0x2268740 VA: 0x2268740 Slot: 6
	public DictionaryEntry get_Entry() { }

	// RVA: 0x22688E0 Offset: 0x22688E0 VA: 0x22688E0 Slot: 4
	public object get_Key() { }

	// RVA: 0x22689C8 Offset: 0x22689C8 VA: 0x22689C8 Slot: 5
	public object get_Value() { }

	// RVA: 0x2268AB0 Offset: 0x2268AB0 VA: 0x2268AB0 Slot: 7
	public bool MoveNext() { }

	// RVA: 0x2268B60 Offset: 0x2268B60 VA: 0x2268B60 Slot: 9
	public void Reset() { }
}

// Namespace: 
