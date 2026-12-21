// namespace: (global)
// kind: class
// source: dump.cs lines 238445-238571

private sealed class Enumerable.<SkipIterator>d__31<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 3103
{
	// Fields
	private int <>1__state; // 0x0
	private TSource <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEnumerable<TSource> source; // 0x0
	public IEnumerable<TSource> <>3__source; // 0x0
	private int count; // 0x0
	public int <>3__count; // 0x0
	private IEnumerator<TSource> <e>5__1; // 0x0

	// Properties
	private TSource System.Collections.Generic.IEnumerator<TSource>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute] // RVA: 0xDA77E8 Offset: 0xDA77E8 VA: 0xDA77E8
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259B938 Offset: 0x259B938 VA: 0x259B938
	|-Enumerable.<SkipIterator>d__31<int>..ctor
	|
	|-RVA: 0x259BF4C Offset: 0x259BF4C VA: 0x259BF4C
	|-Enumerable.<SkipIterator>d__31<object>..ctor
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA77F8 Offset: 0xDA77F8 VA: 0xDA77F8
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259B978 Offset: 0x259B978 VA: 0x259B978
	|-Enumerable.<SkipIterator>d__31<int>.System.IDisposable.Dispose
	|
	|-RVA: 0x259BF8C Offset: 0x259BF8C VA: 0x259BF8C
	|-Enumerable.<SkipIterator>d__31<object>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259B9A4 Offset: 0x259B9A4 VA: 0x259B9A4
	|-Enumerable.<SkipIterator>d__31<int>.MoveNext
	|
	|-RVA: 0x259BFB8 Offset: 0x259BFB8 VA: 0x259BFB8
	|-Enumerable.<SkipIterator>d__31<object>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259BD08 Offset: 0x259BD08 VA: 0x259BD08
	|-Enumerable.<SkipIterator>d__31<int>.<>m__Finally1
	|
	|-RVA: 0x259C31C Offset: 0x259C31C VA: 0x259C31C
	|-Enumerable.<SkipIterator>d__31<object>.<>m__Finally1
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7808 Offset: 0xDA7808 VA: 0xDA7808
	// RVA: -1 Offset: -1 Slot: 6
	private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259BDC8 Offset: 0x259BDC8 VA: 0x259BDC8
	|-Enumerable.<SkipIterator>d__31<int>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x259C3DC Offset: 0x259C3DC VA: 0x259C3DC
	|-Enumerable.<SkipIterator>d__31<object>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7818 Offset: 0xDA7818 VA: 0xDA7818
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259BDD0 Offset: 0x259BDD0 VA: 0x259BDD0
	|-Enumerable.<SkipIterator>d__31<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x259C3E4 Offset: 0x259C3E4 VA: 0x259C3E4
	|-Enumerable.<SkipIterator>d__31<object>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7828 Offset: 0xDA7828 VA: 0xDA7828
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259BE30 Offset: 0x259BE30 VA: 0x259BE30
	|-Enumerable.<SkipIterator>d__31<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x259C444 Offset: 0x259C444 VA: 0x259C444
	|-Enumerable.<SkipIterator>d__31<object>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7838 Offset: 0xDA7838 VA: 0xDA7838
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259BE78 Offset: 0x259BE78 VA: 0x259BE78
	|-Enumerable.<SkipIterator>d__31<int>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x259C44C Offset: 0x259C44C VA: 0x259C44C
	|-Enumerable.<SkipIterator>d__31<object>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7848 Offset: 0xDA7848 VA: 0xDA7848
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259BF28 Offset: 0x259BF28 VA: 0x259BF28
	|-Enumerable.<SkipIterator>d__31<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x259C4FC Offset: 0x259C4FC VA: 0x259C4FC
	|-Enumerable.<SkipIterator>d__31<object>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA53FC Offset: 0xDA53FC VA: 0xDA53FC
