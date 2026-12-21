// namespace: (global)
// kind: class
// source: dump.cs lines 100110-100139

private class Stack.StackEnumerator : IEnumerator, ICloneable // TypeDefIndex: 1463
{
	// Fields
	private Stack _stack; // 0x10
	private int _index; // 0x18
	private int _version; // 0x1C
	private object currentElement; // 0x20

	// Properties
	public virtual object Current { get; }

	// Methods

	// RVA: 0x20D8464 Offset: 0x20D8464 VA: 0x20D8464
	internal void .ctor(Stack stack) { }

	// RVA: 0x20D875C Offset: 0x20D875C VA: 0x20D875C Slot: 7
	public object Clone() { }

	// RVA: 0x20D8764 Offset: 0x20D8764 VA: 0x20D8764 Slot: 8
	public virtual bool MoveNext() { }

	// RVA: 0x20D8884 Offset: 0x20D8884 VA: 0x20D8884 Slot: 9
	public virtual object get_Current() { }

	// RVA: 0x20D8938 Offset: 0x20D8938 VA: 0x20D8938 Slot: 10
	public virtual void Reset() { }
}

// Namespace: 
