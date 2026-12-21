// namespace: System.Collections
// kind: class
// source: dump.cs lines 99511-99578

public class Queue : ICollection, IEnumerable, ICloneable // TypeDefIndex: 1452
{
	// Fields
	private object[] _array; // 0x10
	private int _head; // 0x18
	private int _tail; // 0x1C
	private int _size; // 0x20
	private int _growFactor; // 0x24
	private int _version; // 0x28
	private object _syncRoot; // 0x30

	// Properties
	public virtual int Count { get; }
	public virtual object SyncRoot { get; }

	// Methods

	// RVA: 0x20D3670 Offset: 0x20D3670 VA: 0x20D3670
	public void .ctor() { }

	// RVA: 0x20D3854 Offset: 0x20D3854 VA: 0x20D3854
	public void .ctor(int capacity) { }

	// RVA: 0x20D367C Offset: 0x20D367C VA: 0x20D367C
	public void .ctor(int capacity, float growFactor) { }

	// RVA: 0x20D385C Offset: 0x20D385C VA: 0x20D385C
	public void .ctor(ICollection col) { }

	// RVA: 0x20D3AE8 Offset: 0x20D3AE8 VA: 0x20D3AE8 Slot: 9
	public virtual int get_Count() { }

	// RVA: 0x20D3AF0 Offset: 0x20D3AF0 VA: 0x20D3AF0 Slot: 10
	public virtual object Clone() { }

	// RVA: 0x20D3BDC Offset: 0x20D3BDC VA: 0x20D3BDC Slot: 11
	public virtual object get_SyncRoot() { }

	// RVA: 0x20D3C58 Offset: 0x20D3C58 VA: 0x20D3C58 Slot: 12
	public virtual void Clear() { }

	// RVA: 0x20D3CCC Offset: 0x20D3CCC VA: 0x20D3CCC Slot: 13
	public virtual void CopyTo(Array array, int index) { }

	// RVA: 0x20D3EBC Offset: 0x20D3EBC VA: 0x20D3EBC Slot: 14
	public virtual void Enqueue(object obj) { }

	// RVA: 0x20D40C0 Offset: 0x20D40C0 VA: 0x20D40C0 Slot: 15
	public virtual IEnumerator GetEnumerator() { }

	// RVA: 0x20D4174 Offset: 0x20D4174 VA: 0x20D4174 Slot: 16
	public virtual object Dequeue() { }

	// RVA: 0x20D4284 Offset: 0x20D4284 VA: 0x20D4284 Slot: 17
	public virtual object Peek() { }

	// RVA: 0x20D4358 Offset: 0x20D4358 VA: 0x20D4358
	internal object GetElement(int i) { }

	// RVA: 0x20D43A4 Offset: 0x20D43A4 VA: 0x20D43A4 Slot: 18
	public virtual object[] ToArray() { }

	// RVA: 0x20D3FC4 Offset: 0x20D3FC4 VA: 0x20D3FC4
	private void SetCapacity(int capacity) { }
}

// Namespace: 
[Serializable]
