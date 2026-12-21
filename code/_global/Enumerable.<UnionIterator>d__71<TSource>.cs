// namespace: (global)
// kind: class
// source: dump.cs lines 239096-239266

private sealed class Enumerable.<UnionIterator>d__71<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 3107
{
	// Fields
	private int <>1__state; // 0x0
	private TSource <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEqualityComparer<TSource> comparer; // 0x0
	public IEqualityComparer<TSource> <>3__comparer; // 0x0
	private IEnumerable<TSource> first; // 0x0
	public IEnumerable<TSource> <>3__first; // 0x0
	private Set<TSource> <set>5__1; // 0x0
	private IEnumerable<TSource> second; // 0x0
	public IEnumerable<TSource> <>3__second; // 0x0
	private IEnumerator<TSource> <>7__wrap1; // 0x0

	// Properties
	private TSource System.Collections.Generic.IEnumerator<TSource>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute] // RVA: 0xDA79A8 Offset: 0xDA79A8 VA: 0xDA79A8
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259EB60 Offset: 0x259EB60 VA: 0x259EB60
	|-Enumerable.<UnionIterator>d__71<char>..ctor
	|
	|-RVA: 0x259F470 Offset: 0x259F470 VA: 0x259F470
	|-Enumerable.<UnionIterator>d__71<int>..ctor
	|
	|-RVA: 0x259FD78 Offset: 0x259FD78 VA: 0x259FD78
	|-Enumerable.<UnionIterator>d__71<object>..ctor
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA79B8 Offset: 0xDA79B8 VA: 0xDA79B8
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259EBA0 Offset: 0x259EBA0 VA: 0x259EBA0
	|-Enumerable.<UnionIterator>d__71<char>.System.IDisposable.Dispose
	|
	|-RVA: 0x259F4B0 Offset: 0x259F4B0 VA: 0x259F4B0
	|-Enumerable.<UnionIterator>d__71<int>.System.IDisposable.Dispose
	|
	|-RVA: 0x259FDB8 Offset: 0x259FDB8 VA: 0x259FDB8
	|-Enumerable.<UnionIterator>d__71<object>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259EBF0 Offset: 0x259EBF0 VA: 0x259EBF0
	|-Enumerable.<UnionIterator>d__71<char>.MoveNext
	|
	|-RVA: 0x259F500 Offset: 0x259F500 VA: 0x259F500
	|-Enumerable.<UnionIterator>d__71<int>.MoveNext
	|
	|-RVA: 0x259FE08 Offset: 0x259FE08 VA: 0x259FE08
	|-Enumerable.<UnionIterator>d__71<object>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259F164 Offset: 0x259F164 VA: 0x259F164
	|-Enumerable.<UnionIterator>d__71<char>.<>m__Finally1
	|
	|-RVA: 0x259FA6C Offset: 0x259FA6C VA: 0x259FA6C
	|-Enumerable.<UnionIterator>d__71<int>.<>m__Finally1
	|
	|-RVA: 0x25A037C Offset: 0x25A037C VA: 0x25A037C
	|-Enumerable.<UnionIterator>d__71<object>.<>m__Finally1
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally2() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259F224 Offset: 0x259F224 VA: 0x259F224
	|-Enumerable.<UnionIterator>d__71<char>.<>m__Finally2
	|
	|-RVA: 0x259FB2C Offset: 0x259FB2C VA: 0x259FB2C
	|-Enumerable.<UnionIterator>d__71<int>.<>m__Finally2
	|
	|-RVA: 0x25A043C Offset: 0x25A043C VA: 0x25A043C
	|-Enumerable.<UnionIterator>d__71<object>.<>m__Finally2
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA79C8 Offset: 0xDA79C8 VA: 0xDA79C8
	// RVA: -1 Offset: -1 Slot: 6
	private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259F2E4 Offset: 0x259F2E4 VA: 0x259F2E4
	|-Enumerable.<UnionIterator>d__71<char>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x259FBEC Offset: 0x259FBEC VA: 0x259FBEC
	|-Enumerable.<UnionIterator>d__71<int>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x25A04FC Offset: 0x25A04FC VA: 0x25A04FC
	|-Enumerable.<UnionIterator>d__71<object>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA79D8 Offset: 0xDA79D8 VA: 0xDA79D8
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259F2EC Offset: 0x259F2EC VA: 0x259F2EC
	|-Enumerable.<UnionIterator>d__71<char>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x259FBF4 Offset: 0x259FBF4 VA: 0x259FBF4
	|-Enumerable.<UnionIterator>d__71<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A0504 Offset: 0x25A0504 VA: 0x25A0504
	|-Enumerable.<UnionIterator>d__71<object>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA79E8 Offset: 0xDA79E8 VA: 0xDA79E8
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259F34C Offset: 0x259F34C VA: 0x259F34C
	|-Enumerable.<UnionIterator>d__71<char>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x259FC54 Offset: 0x259FC54 VA: 0x259FC54
	|-Enumerable.<UnionIterator>d__71<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A0564 Offset: 0x25A0564 VA: 0x25A0564
	|-Enumerable.<UnionIterator>d__71<object>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA79F8 Offset: 0xDA79F8 VA: 0xDA79F8
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259F394 Offset: 0x259F394 VA: 0x259F394
	|-Enumerable.<UnionIterator>d__71<char>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x259FC9C Offset: 0x259FC9C VA: 0x259FC9C
	|-Enumerable.<UnionIterator>d__71<int>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x25A056C Offset: 0x25A056C VA: 0x25A056C
	|-Enumerable.<UnionIterator>d__71<object>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7A08 Offset: 0xDA7A08 VA: 0xDA7A08
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259F44C Offset: 0x259F44C VA: 0x259F44C
	|-Enumerable.<UnionIterator>d__71<char>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x259FD54 Offset: 0x259FD54 VA: 0x259FD54
	|-Enumerable.<UnionIterator>d__71<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A0624 Offset: 0x25A0624 VA: 0x25A0624
	|-Enumerable.<UnionIterator>d__71<object>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA543C Offset: 0xDA543C VA: 0xDA543C
