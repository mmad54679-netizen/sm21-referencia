// namespace: (global)
// kind: class
// source: dump.cs lines 239267-239396

private sealed class Enumerable.<IntersectIterator>d__74<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 3108
{
	// Fields
	private int <>1__state; // 0x0
	private TSource <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEqualityComparer<TSource> comparer; // 0x0
	public IEqualityComparer<TSource> <>3__comparer; // 0x0
	private IEnumerable<TSource> second; // 0x0
	public IEnumerable<TSource> <>3__second; // 0x0
	private IEnumerable<TSource> first; // 0x0
	public IEnumerable<TSource> <>3__first; // 0x0
	private Set<TSource> <set>5__1; // 0x0
	private IEnumerator<TSource> <>7__wrap1; // 0x0

	// Properties
	private TSource System.Collections.Generic.IEnumerator<TSource>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute] // RVA: 0xDA7A18 Offset: 0xDA7A18 VA: 0xDA7A18
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25974AC Offset: 0x25974AC VA: 0x25974AC
	|-Enumerable.<IntersectIterator>d__74<int>..ctor
	|
	|-RVA: 0x2597D04 Offset: 0x2597D04 VA: 0x2597D04
	|-Enumerable.<IntersectIterator>d__74<object>..ctor
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7A28 Offset: 0xDA7A28 VA: 0xDA7A28
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25974EC Offset: 0x25974EC VA: 0x25974EC
	|-Enumerable.<IntersectIterator>d__74<int>.System.IDisposable.Dispose
	|
	|-RVA: 0x2597D44 Offset: 0x2597D44 VA: 0x2597D44
	|-Enumerable.<IntersectIterator>d__74<object>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2597518 Offset: 0x2597518 VA: 0x2597518
	|-Enumerable.<IntersectIterator>d__74<int>.MoveNext
	|
	|-RVA: 0x2597D70 Offset: 0x2597D70 VA: 0x2597D70
	|-Enumerable.<IntersectIterator>d__74<object>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2597AB8 Offset: 0x2597AB8 VA: 0x2597AB8
	|-Enumerable.<IntersectIterator>d__74<int>.<>m__Finally1
	|
	|-RVA: 0x2598314 Offset: 0x2598314 VA: 0x2598314
	|-Enumerable.<IntersectIterator>d__74<object>.<>m__Finally1
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7A38 Offset: 0xDA7A38 VA: 0xDA7A38
	// RVA: -1 Offset: -1 Slot: 6
	private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2597B78 Offset: 0x2597B78 VA: 0x2597B78
	|-Enumerable.<IntersectIterator>d__74<int>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x25983D4 Offset: 0x25983D4 VA: 0x25983D4
	|-Enumerable.<IntersectIterator>d__74<object>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7A48 Offset: 0xDA7A48 VA: 0xDA7A48
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2597B80 Offset: 0x2597B80 VA: 0x2597B80
	|-Enumerable.<IntersectIterator>d__74<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25983DC Offset: 0x25983DC VA: 0x25983DC
	|-Enumerable.<IntersectIterator>d__74<object>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7A58 Offset: 0xDA7A58 VA: 0xDA7A58
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2597BE0 Offset: 0x2597BE0 VA: 0x2597BE0
	|-Enumerable.<IntersectIterator>d__74<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x259843C Offset: 0x259843C VA: 0x259843C
	|-Enumerable.<IntersectIterator>d__74<object>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7A68 Offset: 0xDA7A68 VA: 0xDA7A68
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2597C28 Offset: 0x2597C28 VA: 0x2597C28
	|-Enumerable.<IntersectIterator>d__74<int>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x2598444 Offset: 0x2598444 VA: 0x2598444
	|-Enumerable.<IntersectIterator>d__74<object>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7A78 Offset: 0xDA7A78 VA: 0xDA7A78
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2597CE0 Offset: 0x2597CE0 VA: 0x2597CE0
	|-Enumerable.<IntersectIterator>d__74<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25984FC Offset: 0x25984FC VA: 0x25984FC
	|-Enumerable.<IntersectIterator>d__74<object>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA544C Offset: 0xDA544C VA: 0xDA544C
