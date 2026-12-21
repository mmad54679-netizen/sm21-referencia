// namespace: (global)
// kind: class
// source: dump.cs lines 238941-239095

private sealed class Enumerable.<DistinctIterator>d__68<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 3106
{
	// Fields
	private int <>1__state; // 0x0
	private TSource <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEqualityComparer<TSource> comparer; // 0x0
	public IEqualityComparer<TSource> <>3__comparer; // 0x0
	private IEnumerable<TSource> source; // 0x0
	public IEnumerable<TSource> <>3__source; // 0x0
	private Set<TSource> <set>5__1; // 0x0
	private IEnumerator<TSource> <>7__wrap1; // 0x0

	// Properties
	private TSource System.Collections.Generic.IEnumerator<TSource>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute] // RVA: 0xDA7938 Offset: 0xDA7938 VA: 0xDA7938
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25952A0 Offset: 0x25952A0 VA: 0x25952A0
	|-Enumerable.<DistinctIterator>d__68<LeagueWeekNumInfo>..ctor
	|
	|-RVA: 0x2595894 Offset: 0x2595894 VA: 0x2595894
	|-Enumerable.<DistinctIterator>d__68<int>..ctor
	|
	|-RVA: 0x2595E84 Offset: 0x2595E84 VA: 0x2595E84
	|-Enumerable.<DistinctIterator>d__68<object>..ctor
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7948 Offset: 0xDA7948 VA: 0xDA7948
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25952E0 Offset: 0x25952E0 VA: 0x25952E0
	|-Enumerable.<DistinctIterator>d__68<LeagueWeekNumInfo>.System.IDisposable.Dispose
	|
	|-RVA: 0x25958D4 Offset: 0x25958D4 VA: 0x25958D4
	|-Enumerable.<DistinctIterator>d__68<int>.System.IDisposable.Dispose
	|
	|-RVA: 0x2595EC4 Offset: 0x2595EC4 VA: 0x2595EC4
	|-Enumerable.<DistinctIterator>d__68<object>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259530C Offset: 0x259530C VA: 0x259530C
	|-Enumerable.<DistinctIterator>d__68<LeagueWeekNumInfo>.MoveNext
	|
	|-RVA: 0x2595900 Offset: 0x2595900 VA: 0x2595900
	|-Enumerable.<DistinctIterator>d__68<int>.MoveNext
	|
	|-RVA: 0x2595EF0 Offset: 0x2595EF0 VA: 0x2595EF0
	|-Enumerable.<DistinctIterator>d__68<object>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2595650 Offset: 0x2595650 VA: 0x2595650
	|-Enumerable.<DistinctIterator>d__68<LeagueWeekNumInfo>.<>m__Finally1
	|
	|-RVA: 0x2595C40 Offset: 0x2595C40 VA: 0x2595C40
	|-Enumerable.<DistinctIterator>d__68<int>.<>m__Finally1
	|
	|-RVA: 0x2596234 Offset: 0x2596234 VA: 0x2596234
	|-Enumerable.<DistinctIterator>d__68<object>.<>m__Finally1
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7958 Offset: 0xDA7958 VA: 0xDA7958
	// RVA: -1 Offset: -1 Slot: 6
	private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2595710 Offset: 0x2595710 VA: 0x2595710
	|-Enumerable.<DistinctIterator>d__68<LeagueWeekNumInfo>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x2595D00 Offset: 0x2595D00 VA: 0x2595D00
	|-Enumerable.<DistinctIterator>d__68<int>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x25962F4 Offset: 0x25962F4 VA: 0x25962F4
	|-Enumerable.<DistinctIterator>d__68<object>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7968 Offset: 0xDA7968 VA: 0xDA7968
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2595718 Offset: 0x2595718 VA: 0x2595718
	|-Enumerable.<DistinctIterator>d__68<LeagueWeekNumInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2595D08 Offset: 0x2595D08 VA: 0x2595D08
	|-Enumerable.<DistinctIterator>d__68<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25962FC Offset: 0x25962FC VA: 0x25962FC
	|-Enumerable.<DistinctIterator>d__68<object>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7978 Offset: 0xDA7978 VA: 0xDA7978
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2595778 Offset: 0x2595778 VA: 0x2595778
	|-Enumerable.<DistinctIterator>d__68<LeagueWeekNumInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2595D68 Offset: 0x2595D68 VA: 0x2595D68
	|-Enumerable.<DistinctIterator>d__68<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x259635C Offset: 0x259635C VA: 0x259635C
	|-Enumerable.<DistinctIterator>d__68<object>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7988 Offset: 0xDA7988 VA: 0xDA7988
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25957C0 Offset: 0x25957C0 VA: 0x25957C0
	|-Enumerable.<DistinctIterator>d__68<LeagueWeekNumInfo>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x2595DB0 Offset: 0x2595DB0 VA: 0x2595DB0
	|-Enumerable.<DistinctIterator>d__68<int>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x2596364 Offset: 0x2596364 VA: 0x2596364
	|-Enumerable.<DistinctIterator>d__68<object>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7998 Offset: 0xDA7998 VA: 0xDA7998
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2595870 Offset: 0x2595870 VA: 0x2595870
	|-Enumerable.<DistinctIterator>d__68<LeagueWeekNumInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2595E60 Offset: 0x2595E60 VA: 0x2595E60
	|-Enumerable.<DistinctIterator>d__68<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2596414 Offset: 0x2596414 VA: 0x2596414
	|-Enumerable.<DistinctIterator>d__68<object>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA542C Offset: 0xDA542C VA: 0xDA542C
