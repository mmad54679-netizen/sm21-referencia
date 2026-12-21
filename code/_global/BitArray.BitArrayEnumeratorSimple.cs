// namespace: (global)
// kind: class
// source: dump.cs lines 98371-98402

private class BitArray.BitArrayEnumeratorSimple : IEnumerator, ICloneable // TypeDefIndex: 1420
{
	// Fields
	private BitArray bitarray; // 0x10
	private int index; // 0x18
	private int version; // 0x1C
	private bool currentElement; // 0x20

	// Properties
	public virtual object Current { get; }

	// Methods

	// RVA: 0x20CA6F4 Offset: 0x20CA6F4 VA: 0x20CA6F4
	internal void .ctor(BitArray bitarray) { }

	// RVA: 0x20CA738 Offset: 0x20CA738 VA: 0x20CA738 Slot: 7
	public object Clone() { }

	// RVA: 0x20CA740 Offset: 0x20CA740 VA: 0x20CA740 Slot: 8
	public virtual bool MoveNext() { }

	// RVA: 0x20CA824 Offset: 0x20CA824 VA: 0x20CA824 Slot: 9
	public virtual object get_Current() { }

	// RVA: 0x20CA908 Offset: 0x20CA908 VA: 0x20CA908 Slot: 6
	public void Reset() { }
}

// Namespace: System.Collections
[ComVisibleAttribute] // RVA: 0xD93824 Offset: 0xD93824 VA: 0xD93824
[Serializable]
