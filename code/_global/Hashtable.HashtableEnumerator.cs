// namespace: (global)
// kind: class
// source: dump.cs lines 99031-99075

private class Hashtable.HashtableEnumerator : IDictionaryEnumerator, IEnumerator, ICloneable // TypeDefIndex: 1433
{
	// Fields
	private Hashtable hashtable; // 0x10
	private int bucket; // 0x18
	private int version; // 0x1C
	private bool current; // 0x20
	private int getObjectRetType; // 0x24
	private object currentKey; // 0x28
	private object currentValue; // 0x30

	// Properties
	public virtual object Key { get; }
	public virtual DictionaryEntry Entry { get; }
	public virtual object Current { get; }
	public virtual object Value { get; }

	// Methods

	// RVA: 0x20CF658 Offset: 0x20CF658 VA: 0x20CF658
	internal void .ctor(Hashtable hashtable, int getObjRetType) { }

	// RVA: 0x20D0A08 Offset: 0x20D0A08 VA: 0x20D0A08 Slot: 10
	public object Clone() { }

	// RVA: 0x20D0A10 Offset: 0x20D0A10 VA: 0x20D0A10 Slot: 11
	public virtual object get_Key() { }

	// RVA: 0x20D0AAC Offset: 0x20D0AAC VA: 0x20D0AAC Slot: 12
	public virtual bool MoveNext() { }

	// RVA: 0x20D0BF4 Offset: 0x20D0BF4 VA: 0x20D0BF4 Slot: 13
	public virtual DictionaryEntry get_Entry() { }

	// RVA: 0x20D0C90 Offset: 0x20D0C90 VA: 0x20D0C90 Slot: 14
	public virtual object get_Current() { }

	// RVA: 0x20D0D70 Offset: 0x20D0D70 VA: 0x20D0D70 Slot: 15
	public virtual object get_Value() { }

	// RVA: 0x20D0E0C Offset: 0x20D0E0C VA: 0x20D0E0C Slot: 16
	public virtual void Reset() { }
}

// Namespace: 
