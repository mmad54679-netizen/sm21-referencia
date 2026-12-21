// namespace: System.Collections.Generic
// kind: struct
// source: dump.cs lines 259750-259828

internal struct LargeArrayBuilder<T> // TypeDefIndex: 3735
{
	// Fields
	private readonly int _maxCapacity; // 0x0
	private T[] _first; // 0x0
	private ArrayBuilder<T[]> _buffers; // 0x0
	private T[] _current; // 0x0
	private int _index; // 0x0
	private int _count; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(bool initialize) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF38360 Offset: 0xF38360 VA: 0xF38360
	|-LargeArrayBuilder<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int maxCapacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF3836C Offset: 0xF3836C VA: 0xF3836C
	|-LargeArrayBuilder<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void AddRange(IEnumerable<T> items) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF38374 Offset: 0xF38374 VA: 0xF38374
	|-LargeArrayBuilder<object>.AddRange
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(T[] array, int arrayIndex, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF3837C Offset: 0xF3837C VA: 0xF3837C
	|-LargeArrayBuilder<object>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public T[] GetBuffer(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF38384 Offset: 0xF38384 VA: 0xF38384
	|-LargeArrayBuilder<object>.GetBuffer
	*/

	// RVA: -1 Offset: -1
	public T[] ToArray() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF3838C Offset: 0xF3838C VA: 0xF3838C
	|-LargeArrayBuilder<object>.ToArray
	*/

	// RVA: -1 Offset: -1
	public bool TryMove(out T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF38394 Offset: 0xF38394 VA: 0xF38394
	|-LargeArrayBuilder<object>.TryMove
	*/

	// RVA: -1 Offset: -1
	private void AllocateBuffer() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF383C4 Offset: 0xF383C4 VA: 0xF383C4
	|-LargeArrayBuilder<object>.AllocateBuffer
	*/
}

// Namespace: System.Collections.Generic
[DefaultMemberAttribute] // RVA: 0xDA651C Offset: 0xDA651C VA: 0xDA651C
