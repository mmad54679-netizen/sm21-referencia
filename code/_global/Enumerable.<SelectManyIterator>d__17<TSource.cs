// namespace: (global)
// kind: class
// source: dump.cs lines 237971-238109

private sealed class Enumerable.<SelectManyIterator>d__17<TSource, TResult> : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IDisposable, IEnumerator // TypeDefIndex: 3100
{
	// Fields
	private int <>1__state; // 0x0
	private TResult <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEnumerable<TSource> source; // 0x0
	public IEnumerable<TSource> <>3__source; // 0x0
	private Func<TSource, IEnumerable<TResult>> selector; // 0x0
	public Func<TSource, IEnumerable<TResult>> <>3__selector; // 0x0
	private IEnumerator<TSource> <>7__wrap1; // 0x0
	private IEnumerator<TResult> <>7__wrap2; // 0x0

	// Properties
	private TResult System.Collections.Generic.IEnumerator<TResult>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute] // RVA: 0xDA7698 Offset: 0xDA7698 VA: 0xDA7698
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259A854 Offset: 0x259A854 VA: 0x259A854
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0x259B0CC Offset: 0x259B0CC VA: 0x259B0CC
	|-Enumerable.<SelectManyIterator>d__17<object, object>..ctor
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA76A8 Offset: 0xDA76A8 VA: 0xDA76A8
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259A894 Offset: 0x259A894 VA: 0x259A894
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<object, object>, object>.System.IDisposable.Dispose
	|
	|-RVA: 0x259B10C Offset: 0x259B10C VA: 0x259B10C
	|-Enumerable.<SelectManyIterator>d__17<object, object>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259A948 Offset: 0x259A948 VA: 0x259A948
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<object, object>, object>.MoveNext
	|
	|-RVA: 0x259B1C0 Offset: 0x259B1C0 VA: 0x259B1C0
	|-Enumerable.<SelectManyIterator>d__17<object, object>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259AE08 Offset: 0x259AE08 VA: 0x259AE08
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<object, object>, object>.<>m__Finally1
	|
	|-RVA: 0x259B674 Offset: 0x259B674 VA: 0x259B674
	|-Enumerable.<SelectManyIterator>d__17<object, object>.<>m__Finally1
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally2() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259AEC8 Offset: 0x259AEC8 VA: 0x259AEC8
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<object, object>, object>.<>m__Finally2
	|
	|-RVA: 0x259B734 Offset: 0x259B734 VA: 0x259B734
	|-Enumerable.<SelectManyIterator>d__17<object, object>.<>m__Finally2
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA76B8 Offset: 0xDA76B8 VA: 0xDA76B8
	// RVA: -1 Offset: -1 Slot: 6
	private TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259AF88 Offset: 0x259AF88 VA: 0x259AF88
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<object, object>, object>.System.Collections.Generic.IEnumerator<TResult>.get_Current
	|
	|-RVA: 0x259B7F4 Offset: 0x259B7F4 VA: 0x259B7F4
	|-Enumerable.<SelectManyIterator>d__17<object, object>.System.Collections.Generic.IEnumerator<TResult>.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA76C8 Offset: 0xDA76C8 VA: 0xDA76C8
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259AF90 Offset: 0x259AF90 VA: 0x259AF90
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<object, object>, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x259B7FC Offset: 0x259B7FC VA: 0x259B7FC
	|-Enumerable.<SelectManyIterator>d__17<object, object>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA76D8 Offset: 0xDA76D8 VA: 0xDA76D8
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259AFF0 Offset: 0x259AFF0 VA: 0x259AFF0
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<object, object>, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x259B85C Offset: 0x259B85C VA: 0x259B85C
	|-Enumerable.<SelectManyIterator>d__17<object, object>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA76E8 Offset: 0xDA76E8 VA: 0xDA76E8
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259AFF8 Offset: 0x259AFF8 VA: 0x259AFF8
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<object, object>, object>.System.Collections.Generic.IEnumerable<TResult>.GetEnumerator
	|
	|-RVA: 0x259B864 Offset: 0x259B864 VA: 0x259B864
	|-Enumerable.<SelectManyIterator>d__17<object, object>.System.Collections.Generic.IEnumerable<TResult>.GetEnumerator
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA76F8 Offset: 0xDA76F8 VA: 0xDA76F8
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259B0A8 Offset: 0x259B0A8 VA: 0x259B0A8
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<object, object>, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x259B914 Offset: 0x259B914 VA: 0x259B914
	|-Enumerable.<SelectManyIterator>d__17<object, object>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA53CC Offset: 0xDA53CC VA: 0xDA53CC
