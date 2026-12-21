// namespace: System.Collections
// kind: class
// source: dump.cs lines 100060-100109

public class Stack : ICollection, IEnumerable, ICloneable // TypeDefIndex: 1462
{
	// Fields
	private object[] _array; // 0x10
	private int _size; // 0x18
	private int _version; // 0x1C
	private object _syncRoot; // 0x20

	// Properties
	public virtual int Count { get; }
	public virtual object SyncRoot { get; }

	// Methods

	// RVA: 0x20D7EB4 Offset: 0x20D7EB4 VA: 0x20D7EB4
	public void .ctor() { }

	// RVA: 0x20D7F18 Offset: 0x20D7F18 VA: 0x20D7F18
	public void .ctor(int initialCapacity) { }

	// RVA: 0x20D7FF0 Offset: 0x20D7FF0 VA: 0x20D7FF0 Slot: 9
	public virtual int get_Count() { }

	// RVA: 0x20D7FF8 Offset: 0x20D7FF8 VA: 0x20D7FF8 Slot: 10
	public virtual object get_SyncRoot() { }

	// RVA: 0x20D8070 Offset: 0x20D8070 VA: 0x20D8070 Slot: 11
	public virtual void Clear() { }

	// RVA: 0x20D80AC Offset: 0x20D80AC VA: 0x20D80AC Slot: 12
	public virtual object Clone() { }

	// RVA: 0x20D814C Offset: 0x20D814C VA: 0x20D814C Slot: 13
	public virtual void CopyTo(Array array, int index) { }

	// RVA: 0x20D8404 Offset: 0x20D8404 VA: 0x20D8404 Slot: 14
	public virtual IEnumerator GetEnumerator() { }

	// RVA: 0x20D84A8 Offset: 0x20D84A8 VA: 0x20D84A8 Slot: 15
	public virtual object Peek() { }

	// RVA: 0x20D8570 Offset: 0x20D8570 VA: 0x20D8570 Slot: 16
	public virtual object Pop() { }

	// RVA: 0x20D8648 Offset: 0x20D8648 VA: 0x20D8648 Slot: 17
	public virtual void Push(object obj) { }
}

// Namespace: 
[Serializable]
