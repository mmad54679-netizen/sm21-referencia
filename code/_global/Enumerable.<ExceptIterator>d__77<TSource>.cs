// namespace: (global)
// kind: class
// source: dump.cs lines 239397-239526

private sealed class Enumerable.<ExceptIterator>d__77<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 3109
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

	[DebuggerHiddenAttribute] // RVA: 0xDA7A88 Offset: 0xDA7A88 VA: 0xDA7A88
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2596438 Offset: 0x2596438 VA: 0x2596438
	|-Enumerable.<ExceptIterator>d__77<int>..ctor
	|
	|-RVA: 0x2596C90 Offset: 0x2596C90 VA: 0x2596C90
	|-Enumerable.<ExceptIterator>d__77<object>..ctor
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7A98 Offset: 0xDA7A98 VA: 0xDA7A98
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2596478 Offset: 0x2596478 VA: 0x2596478
	|-Enumerable.<ExceptIterator>d__77<int>.System.IDisposable.Dispose
	|
	|-RVA: 0x2596CD0 Offset: 0x2596CD0 VA: 0x2596CD0
	|-Enumerable.<ExceptIterator>d__77<object>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25964A4 Offset: 0x25964A4 VA: 0x25964A4
	|-Enumerable.<ExceptIterator>d__77<int>.MoveNext
	|
	|-RVA: 0x2596CFC Offset: 0x2596CFC VA: 0x2596CFC
	|-Enumerable.<ExceptIterator>d__77<object>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2596A44 Offset: 0x2596A44 VA: 0x2596A44
	|-Enumerable.<ExceptIterator>d__77<int>.<>m__Finally1
	|
	|-RVA: 0x25972A0 Offset: 0x25972A0 VA: 0x25972A0
	|-Enumerable.<ExceptIterator>d__77<object>.<>m__Finally1
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7AA8 Offset: 0xDA7AA8 VA: 0xDA7AA8
	// RVA: -1 Offset: -1 Slot: 6
	private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2596B04 Offset: 0x2596B04 VA: 0x2596B04
	|-Enumerable.<ExceptIterator>d__77<int>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x2597360 Offset: 0x2597360 VA: 0x2597360
	|-Enumerable.<ExceptIterator>d__77<object>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7AB8 Offset: 0xDA7AB8 VA: 0xDA7AB8
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2596B0C Offset: 0x2596B0C VA: 0x2596B0C
	|-Enumerable.<ExceptIterator>d__77<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2597368 Offset: 0x2597368 VA: 0x2597368
	|-Enumerable.<ExceptIterator>d__77<object>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7AC8 Offset: 0xDA7AC8 VA: 0xDA7AC8
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2596B6C Offset: 0x2596B6C VA: 0x2596B6C
	|-Enumerable.<ExceptIterator>d__77<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25973C8 Offset: 0x25973C8 VA: 0x25973C8
	|-Enumerable.<ExceptIterator>d__77<object>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7AD8 Offset: 0xDA7AD8 VA: 0xDA7AD8
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2596BB4 Offset: 0x2596BB4 VA: 0x2596BB4
	|-Enumerable.<ExceptIterator>d__77<int>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x25973D0 Offset: 0x25973D0 VA: 0x25973D0
	|-Enumerable.<ExceptIterator>d__77<object>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7AE8 Offset: 0xDA7AE8 VA: 0xDA7AE8
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2596C6C Offset: 0x2596C6C VA: 0x2596C6C
	|-Enumerable.<ExceptIterator>d__77<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2597488 Offset: 0x2597488 VA: 0x2597488
	|-Enumerable.<ExceptIterator>d__77<object>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA545C Offset: 0xDA545C VA: 0xDA545C
