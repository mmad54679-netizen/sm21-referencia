// namespace: (global)
// kind: class
// source: dump.cs lines 44124-44207

private sealed class ArraySegment.ArraySegmentEnumerator<T> : IEnumerator<T>, IDisposable, IEnumerator // TypeDefIndex: 171
{
	// Fields
	private T[] _array; // 0x0
	private int _start; // 0x0
	private int _end; // 0x0
	private int _current; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(ArraySegment<T> arraySegment) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2793C4C Offset: 0x2793C4C VA: 0x2793C4C
	|-ArraySegment.ArraySegmentEnumerator<byte>..ctor
	|
	|-RVA: 0x2793E24 Offset: 0x2793E24 VA: 0x2793E24
	|-ArraySegment.ArraySegmentEnumerator<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2793CA0 Offset: 0x2793CA0 VA: 0x2793CA0
	|-ArraySegment.ArraySegmentEnumerator<byte>.MoveNext
	|
	|-RVA: 0x2793E78 Offset: 0x2793E78 VA: 0x2793E78
	|-ArraySegment.ArraySegmentEnumerator<object>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2793CC8 Offset: 0x2793CC8 VA: 0x2793CC8
	|-ArraySegment.ArraySegmentEnumerator<byte>.get_Current
	|
	|-RVA: 0x2793EA0 Offset: 0x2793EA0 VA: 0x2793EA0
	|-ArraySegment.ArraySegmentEnumerator<object>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2793DAC Offset: 0x2793DAC VA: 0x2793DAC
	|-ArraySegment.ArraySegmentEnumerator<byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2793F84 Offset: 0x2793F84 VA: 0x2793F84
	|-ArraySegment.ArraySegmentEnumerator<object>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2793E10 Offset: 0x2793E10 VA: 0x2793E10
	|-ArraySegment.ArraySegmentEnumerator<byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2793FA8 Offset: 0x2793FA8 VA: 0x2793FA8
	|-ArraySegment.ArraySegmentEnumerator<object>.System.Collections.IEnumerator.Reset
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2793E20 Offset: 0x2793E20 VA: 0x2793E20
	|-ArraySegment.ArraySegmentEnumerator<byte>.Dispose
	|
	|-RVA: 0x2793FB8 Offset: 0x2793FB8 VA: 0x2793FB8
	|-ArraySegment.ArraySegmentEnumerator<object>.Dispose
	*/
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8D82C Offset: 0xD8D82C VA: 0xD8D82C
[Serializable]
