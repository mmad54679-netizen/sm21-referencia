// namespace: (global)
// kind: class
// source: dump.cs lines 239527-239665

private sealed class Enumerable.<ReverseIterator>d__79<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 3110
{
	// Fields
	private int <>1__state; // 0x0
	private TSource <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEnumerable<TSource> source; // 0x0
	public IEnumerable<TSource> <>3__source; // 0x0
	private Buffer<TSource> <buffer>5__1; // 0x0
	private int <i>5__2; // 0x0

	// Properties
	private TSource System.Collections.Generic.IEnumerator<TSource>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute] // RVA: 0xDA7AF8 Offset: 0xDA7AF8 VA: 0xDA7AF8
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2598A8C Offset: 0x2598A8C VA: 0x2598A8C
	|-Enumerable.<ReverseIterator>d__79<CupTeamsInfo>..ctor
	|
	|-RVA: 0x2598D28 Offset: 0x2598D28 VA: 0x2598D28
	|-Enumerable.<ReverseIterator>d__79<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x2598FB8 Offset: 0x2598FB8 VA: 0x2598FB8
	|-Enumerable.<ReverseIterator>d__79<object>..ctor
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7B08 Offset: 0xDA7B08 VA: 0xDA7B08
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2598ACC Offset: 0x2598ACC VA: 0x2598ACC
	|-Enumerable.<ReverseIterator>d__79<CupTeamsInfo>.System.IDisposable.Dispose
	|
	|-RVA: 0x2598D68 Offset: 0x2598D68 VA: 0x2598D68
	|-Enumerable.<ReverseIterator>d__79<KeyValuePair<int, object>>.System.IDisposable.Dispose
	|
	|-RVA: 0x2598FF8 Offset: 0x2598FF8 VA: 0x2598FF8
	|-Enumerable.<ReverseIterator>d__79<object>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2598AD0 Offset: 0x2598AD0 VA: 0x2598AD0
	|-Enumerable.<ReverseIterator>d__79<CupTeamsInfo>.MoveNext
	|
	|-RVA: 0x2598D6C Offset: 0x2598D6C VA: 0x2598D6C
	|-Enumerable.<ReverseIterator>d__79<KeyValuePair<int, object>>.MoveNext
	|
	|-RVA: 0x2598FFC Offset: 0x2598FFC VA: 0x2598FFC
	|-Enumerable.<ReverseIterator>d__79<object>.MoveNext
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7B18 Offset: 0xDA7B18 VA: 0xDA7B18
	// RVA: -1 Offset: -1 Slot: 6
	private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2598B9C Offset: 0x2598B9C VA: 0x2598B9C
	|-Enumerable.<ReverseIterator>d__79<CupTeamsInfo>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x2598E30 Offset: 0x2598E30 VA: 0x2598E30
	|-Enumerable.<ReverseIterator>d__79<KeyValuePair<int, object>>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x25990C0 Offset: 0x25990C0 VA: 0x25990C0
	|-Enumerable.<ReverseIterator>d__79<object>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7B28 Offset: 0xDA7B28 VA: 0xDA7B28
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2598BAC Offset: 0x2598BAC VA: 0x2598BAC
	|-Enumerable.<ReverseIterator>d__79<CupTeamsInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2598E3C Offset: 0x2598E3C VA: 0x2598E3C
	|-Enumerable.<ReverseIterator>d__79<KeyValuePair<int, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25990C8 Offset: 0x25990C8 VA: 0x25990C8
	|-Enumerable.<ReverseIterator>d__79<object>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7B38 Offset: 0xDA7B38 VA: 0xDA7B38
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2598C0C Offset: 0x2598C0C VA: 0x2598C0C
	|-Enumerable.<ReverseIterator>d__79<CupTeamsInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2598E9C Offset: 0x2598E9C VA: 0x2598E9C
	|-Enumerable.<ReverseIterator>d__79<KeyValuePair<int, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2599128 Offset: 0x2599128 VA: 0x2599128
	|-Enumerable.<ReverseIterator>d__79<object>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7B48 Offset: 0xDA7B48 VA: 0xDA7B48
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2598C5C Offset: 0x2598C5C VA: 0x2598C5C
	|-Enumerable.<ReverseIterator>d__79<CupTeamsInfo>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x2598EEC Offset: 0x2598EEC VA: 0x2598EEC
	|-Enumerable.<ReverseIterator>d__79<KeyValuePair<int, object>>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x2599130 Offset: 0x2599130 VA: 0x2599130
	|-Enumerable.<ReverseIterator>d__79<object>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7B58 Offset: 0xDA7B58 VA: 0xDA7B58
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2598D04 Offset: 0x2598D04 VA: 0x2598D04
	|-Enumerable.<ReverseIterator>d__79<CupTeamsInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2598F94 Offset: 0x2598F94 VA: 0x2598F94
	|-Enumerable.<ReverseIterator>d__79<KeyValuePair<int, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25991D8 Offset: 0x25991D8 VA: 0x25991D8
	|-Enumerable.<ReverseIterator>d__79<object>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA546C Offset: 0xDA546C VA: 0xDA546C
