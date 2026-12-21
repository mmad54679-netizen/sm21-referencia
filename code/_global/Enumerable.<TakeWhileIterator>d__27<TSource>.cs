// namespace: (global)
// kind: class
// source: dump.cs lines 238318-238444

private sealed class Enumerable.<TakeWhileIterator>d__27<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 3102
{
	// Fields
	private int <>1__state; // 0x0
	private TSource <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEnumerable<TSource> source; // 0x0
	public IEnumerable<TSource> <>3__source; // 0x0
	private Func<TSource, bool> predicate; // 0x0
	public Func<TSource, bool> <>3__predicate; // 0x0
	private IEnumerator<TSource> <>7__wrap1; // 0x0

	// Properties
	private TSource System.Collections.Generic.IEnumerator<TSource>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute] // RVA: 0xDA7778 Offset: 0xDA7778 VA: 0xDA7778
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259E078 Offset: 0x259E078 VA: 0x259E078
	|-Enumerable.<TakeWhileIterator>d__27<short>..ctor
	|
	|-RVA: 0x259E60C Offset: 0x259E60C VA: 0x259E60C
	|-Enumerable.<TakeWhileIterator>d__27<object>..ctor
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7788 Offset: 0xDA7788 VA: 0xDA7788
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259E0B8 Offset: 0x259E0B8 VA: 0x259E0B8
	|-Enumerable.<TakeWhileIterator>d__27<short>.System.IDisposable.Dispose
	|
	|-RVA: 0x259E64C Offset: 0x259E64C VA: 0x259E64C
	|-Enumerable.<TakeWhileIterator>d__27<object>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259E0E4 Offset: 0x259E0E4 VA: 0x259E0E4
	|-Enumerable.<TakeWhileIterator>d__27<short>.MoveNext
	|
	|-RVA: 0x259E678 Offset: 0x259E678 VA: 0x259E678
	|-Enumerable.<TakeWhileIterator>d__27<object>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259E3C8 Offset: 0x259E3C8 VA: 0x259E3C8
	|-Enumerable.<TakeWhileIterator>d__27<short>.<>m__Finally1
	|
	|-RVA: 0x259E95C Offset: 0x259E95C VA: 0x259E95C
	|-Enumerable.<TakeWhileIterator>d__27<object>.<>m__Finally1
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7798 Offset: 0xDA7798 VA: 0xDA7798
	// RVA: -1 Offset: -1 Slot: 6
	private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259E488 Offset: 0x259E488 VA: 0x259E488
	|-Enumerable.<TakeWhileIterator>d__27<short>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x259EA1C Offset: 0x259EA1C VA: 0x259EA1C
	|-Enumerable.<TakeWhileIterator>d__27<object>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA77A8 Offset: 0xDA77A8 VA: 0xDA77A8
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259E490 Offset: 0x259E490 VA: 0x259E490
	|-Enumerable.<TakeWhileIterator>d__27<short>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x259EA24 Offset: 0x259EA24 VA: 0x259EA24
	|-Enumerable.<TakeWhileIterator>d__27<object>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA77B8 Offset: 0xDA77B8 VA: 0xDA77B8
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259E4F0 Offset: 0x259E4F0 VA: 0x259E4F0
	|-Enumerable.<TakeWhileIterator>d__27<short>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x259EA84 Offset: 0x259EA84 VA: 0x259EA84
	|-Enumerable.<TakeWhileIterator>d__27<object>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA77C8 Offset: 0xDA77C8 VA: 0xDA77C8
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259E538 Offset: 0x259E538 VA: 0x259E538
	|-Enumerable.<TakeWhileIterator>d__27<short>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x259EA8C Offset: 0x259EA8C VA: 0x259EA8C
	|-Enumerable.<TakeWhileIterator>d__27<object>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA77D8 Offset: 0xDA77D8 VA: 0xDA77D8
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259E5E8 Offset: 0x259E5E8 VA: 0x259E5E8
	|-Enumerable.<TakeWhileIterator>d__27<short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x259EB3C Offset: 0x259EB3C VA: 0x259EB3C
	|-Enumerable.<TakeWhileIterator>d__27<object>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA53EC Offset: 0xDA53EC VA: 0xDA53EC
