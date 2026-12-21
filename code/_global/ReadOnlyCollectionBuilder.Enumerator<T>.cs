// namespace: (global)
// kind: class
// source: dump.cs lines 257553-257618

private class ReadOnlyCollectionBuilder.Enumerator<T> : IEnumerator<T>, IDisposable, IEnumerator // TypeDefIndex: 3684
{
	// Fields
	private readonly ReadOnlyCollectionBuilder<T> _builder; // 0x0
	private readonly int _version; // 0x0
	private int _index; // 0x0
	private T _current; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(ReadOnlyCollectionBuilder<T> builder) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C1F88 Offset: 0x24C1F88 VA: 0x24C1F88
	|-ReadOnlyCollectionBuilder.Enumerator<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C1FCC Offset: 0x24C1FCC VA: 0x24C1FCC
	|-ReadOnlyCollectionBuilder.Enumerator<object>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C1FD4 Offset: 0x24C1FD4 VA: 0x24C1FD4
	|-ReadOnlyCollectionBuilder.Enumerator<object>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C1FD8 Offset: 0x24C1FD8 VA: 0x24C1FD8
	|-ReadOnlyCollectionBuilder.Enumerator<object>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C2054 Offset: 0x24C2054 VA: 0x24C2054
	|-ReadOnlyCollectionBuilder.Enumerator<object>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C2124 Offset: 0x24C2124 VA: 0x24C2124
	|-ReadOnlyCollectionBuilder.Enumerator<object>.System.Collections.IEnumerator.Reset
	*/
}

// Namespace: System.Runtime.CompilerServices
[EditorBrowsableAttribute] // RVA: 0xDA61FC Offset: 0xDA61FC VA: 0xDA61FC
[DebuggerStepThroughAttribute] // RVA: 0xDA61FC Offset: 0xDA61FC VA: 0xDA61FC
