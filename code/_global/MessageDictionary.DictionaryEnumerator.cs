// namespace: (global)
// kind: class
// source: dump.cs lines 94083-94123

private class MessageDictionary.DictionaryEnumerator : IDictionaryEnumerator, IEnumerator // TypeDefIndex: 1290
{
	// Fields
	private MessageDictionary _methodDictionary; // 0x10
	private IDictionaryEnumerator _hashtableEnum; // 0x18
	private int _posMethod; // 0x20

	// Properties
	public object Current { get; }
	public DictionaryEntry Entry { get; }
	public object Key { get; }
	public object Value { get; }

	// Methods

	// RVA: 0x1ED84B8 Offset: 0x1ED84B8 VA: 0x1ED84B8
	public void .ctor(MessageDictionary methodDictionary) { }

	// RVA: 0x1ED8614 Offset: 0x1ED8614 VA: 0x1ED8614 Slot: 8
	public object get_Current() { }

	// RVA: 0x1ED87F4 Offset: 0x1ED87F4 VA: 0x1ED87F4 Slot: 7
	public bool MoveNext() { }

	// RVA: 0x1ED89B8 Offset: 0x1ED89B8 VA: 0x1ED89B8 Slot: 9
	public void Reset() { }

	// RVA: 0x1ED8680 Offset: 0x1ED8680 VA: 0x1ED8680 Slot: 6
	public DictionaryEntry get_Entry() { }

	// RVA: 0x1ED8A74 Offset: 0x1ED8A74 VA: 0x1ED8A74 Slot: 4
	public object get_Key() { }

	// RVA: 0x1ED8A78 Offset: 0x1ED8A78 VA: 0x1ED8A78 Slot: 5
	public object get_Value() { }
}

// Namespace: System.Runtime.Remoting.Messaging
[ComVisibleAttribute] // RVA: 0xD922FC Offset: 0xD922FC VA: 0xD922FC
[CLSCompliantAttribute] // RVA: 0xD922FC Offset: 0xD922FC VA: 0xD922FC
[Serializable]
