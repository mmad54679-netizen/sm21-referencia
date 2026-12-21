// namespace: (global)
// kind: class
// source: dump.cs lines 99579-99608

private class Queue.QueueEnumerator : IEnumerator, ICloneable // TypeDefIndex: 1453
{
	// Fields
	private Queue _q; // 0x10
	private int _index; // 0x18
	private int _version; // 0x1C
	private object currentElement; // 0x20

	// Properties
	public virtual object Current { get; }

	// Methods

	// RVA: 0x20D4120 Offset: 0x20D4120 VA: 0x20D4120
	internal void .ctor(Queue q) { }

	// RVA: 0x20D4468 Offset: 0x20D4468 VA: 0x20D4468 Slot: 7
	public object Clone() { }

	// RVA: 0x20D4470 Offset: 0x20D4470 VA: 0x20D4470 Slot: 8
	public virtual bool MoveNext() { }

	// RVA: 0x20D456C Offset: 0x20D456C VA: 0x20D456C Slot: 9
	public virtual object get_Current() { }

	// RVA: 0x20D462C Offset: 0x20D462C VA: 0x20D462C Slot: 10
	public virtual void Reset() { }
}

// Namespace: 
