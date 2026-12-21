// namespace: (global)
// kind: class
// source: dump.cs lines 99873-99921

private class SortedList.SortedListEnumerator : IDictionaryEnumerator, IEnumerator, ICloneable // TypeDefIndex: 1458
{
	// Fields
	private SortedList sortedList; // 0x10
	private object key; // 0x18
	private object value; // 0x20
	private int index; // 0x28
	private int startIndex; // 0x2C
	private int endIndex; // 0x30
	private int version; // 0x34
	private bool current; // 0x38
	private int getObjectRetType; // 0x3C

	// Properties
	public virtual object Key { get; }
	public virtual DictionaryEntry Entry { get; }
	public virtual object Current { get; }
	public virtual object Value { get; }

	// Methods

	// RVA: 0x20D55A8 Offset: 0x20D55A8 VA: 0x20D55A8
	internal void .ctor(SortedList sortedList, int index, int count, int getObjRetType) { }

	// RVA: 0x20D6544 Offset: 0x20D6544 VA: 0x20D6544 Slot: 10
	public object Clone() { }

	// RVA: 0x20D654C Offset: 0x20D654C VA: 0x20D654C Slot: 11
	public virtual object get_Key() { }

	// RVA: 0x20D6610 Offset: 0x20D6610 VA: 0x20D6610 Slot: 12
	public virtual bool MoveNext() { }

	// RVA: 0x20D6738 Offset: 0x20D6738 VA: 0x20D6738 Slot: 13
	public virtual DictionaryEntry get_Entry() { }

	// RVA: 0x20D67FC Offset: 0x20D67FC VA: 0x20D67FC Slot: 14
	public virtual object get_Current() { }

	// RVA: 0x20D68DC Offset: 0x20D68DC VA: 0x20D68DC Slot: 15
	public virtual object get_Value() { }

	// RVA: 0x20D69A0 Offset: 0x20D69A0 VA: 0x20D69A0 Slot: 16
	public virtual void Reset() { }
}

// Namespace: 
[DefaultMemberAttribute] // RVA: 0xD93DB0 Offset: 0xD93DB0 VA: 0xD93DB0
[Serializable]
