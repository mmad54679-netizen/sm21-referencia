// namespace: (global)
// kind: class
// source: dump.cs lines 238110-238317

private sealed class Enumerable.<TakeIterator>d__25<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 3101
{
	// Fields
	private int <>1__state; // 0x0
	private TSource <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private int count; // 0x0
	public int <>3__count; // 0x0
	private IEnumerable<TSource> source; // 0x0
	public IEnumerable<TSource> <>3__source; // 0x0
	private IEnumerator<TSource> <>7__wrap1; // 0x0

	// Properties
	private TSource System.Collections.Generic.IEnumerator<TSource>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute] // RVA: 0xDA7708 Offset: 0xDA7708 VA: 0xDA7708
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259C520 Offset: 0x259C520 VA: 0x259C520
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<short, short>>..ctor
	|
	|-RVA: 0x259CAA0 Offset: 0x259CAA0 VA: 0x259CAA0
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x259D030 Offset: 0x259D030 VA: 0x259D030
	|-Enumerable.<TakeIterator>d__25<short>..ctor
	|
	|-RVA: 0x259D5B4 Offset: 0x259D5B4 VA: 0x259D5B4
	|-Enumerable.<TakeIterator>d__25<int>..ctor
	|
	|-RVA: 0x259DB34 Offset: 0x259DB34 VA: 0x259DB34
	|-Enumerable.<TakeIterator>d__25<object>..ctor
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7718 Offset: 0xDA7718 VA: 0xDA7718
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259C560 Offset: 0x259C560 VA: 0x259C560
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<short, short>>.System.IDisposable.Dispose
	|
	|-RVA: 0x259CAE0 Offset: 0x259CAE0 VA: 0x259CAE0
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<int, object>>.System.IDisposable.Dispose
	|
	|-RVA: 0x259D070 Offset: 0x259D070 VA: 0x259D070
	|-Enumerable.<TakeIterator>d__25<short>.System.IDisposable.Dispose
	|
	|-RVA: 0x259D5F4 Offset: 0x259D5F4 VA: 0x259D5F4
	|-Enumerable.<TakeIterator>d__25<int>.System.IDisposable.Dispose
	|
	|-RVA: 0x259DB74 Offset: 0x259DB74 VA: 0x259DB74
	|-Enumerable.<TakeIterator>d__25<object>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259C58C Offset: 0x259C58C VA: 0x259C58C
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<short, short>>.MoveNext
	|
	|-RVA: 0x259CB0C Offset: 0x259CB0C VA: 0x259CB0C
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<int, object>>.MoveNext
	|
	|-RVA: 0x259D09C Offset: 0x259D09C VA: 0x259D09C
	|-Enumerable.<TakeIterator>d__25<short>.MoveNext
	|
	|-RVA: 0x259D620 Offset: 0x259D620 VA: 0x259D620
	|-Enumerable.<TakeIterator>d__25<int>.MoveNext
	|
	|-RVA: 0x259DBA0 Offset: 0x259DBA0 VA: 0x259DBA0
	|-Enumerable.<TakeIterator>d__25<object>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259C85C Offset: 0x259C85C VA: 0x259C85C
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<short, short>>.<>m__Finally1
	|
	|-RVA: 0x259CDE0 Offset: 0x259CDE0 VA: 0x259CDE0
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<int, object>>.<>m__Finally1
	|
	|-RVA: 0x259D370 Offset: 0x259D370 VA: 0x259D370
	|-Enumerable.<TakeIterator>d__25<short>.<>m__Finally1
	|
	|-RVA: 0x259D8F0 Offset: 0x259D8F0 VA: 0x259D8F0
	|-Enumerable.<TakeIterator>d__25<int>.<>m__Finally1
	|
	|-RVA: 0x259DE74 Offset: 0x259DE74 VA: 0x259DE74
	|-Enumerable.<TakeIterator>d__25<object>.<>m__Finally1
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7728 Offset: 0xDA7728 VA: 0xDA7728
	// RVA: -1 Offset: -1 Slot: 6
	private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259C91C Offset: 0x259C91C VA: 0x259C91C
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<short, short>>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x259CEA0 Offset: 0x259CEA0 VA: 0x259CEA0
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<int, object>>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x259D430 Offset: 0x259D430 VA: 0x259D430
	|-Enumerable.<TakeIterator>d__25<short>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x259D9B0 Offset: 0x259D9B0 VA: 0x259D9B0
	|-Enumerable.<TakeIterator>d__25<int>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x259DF34 Offset: 0x259DF34 VA: 0x259DF34
	|-Enumerable.<TakeIterator>d__25<object>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7738 Offset: 0xDA7738 VA: 0xDA7738
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259C924 Offset: 0x259C924 VA: 0x259C924
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<short, short>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x259CEAC Offset: 0x259CEAC VA: 0x259CEAC
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<int, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x259D438 Offset: 0x259D438 VA: 0x259D438
	|-Enumerable.<TakeIterator>d__25<short>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x259D9B8 Offset: 0x259D9B8 VA: 0x259D9B8
	|-Enumerable.<TakeIterator>d__25<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x259DF3C Offset: 0x259DF3C VA: 0x259DF3C
	|-Enumerable.<TakeIterator>d__25<object>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7748 Offset: 0xDA7748 VA: 0xDA7748
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259C984 Offset: 0x259C984 VA: 0x259C984
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<short, short>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x259CF0C Offset: 0x259CF0C VA: 0x259CF0C
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<int, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x259D498 Offset: 0x259D498 VA: 0x259D498
	|-Enumerable.<TakeIterator>d__25<short>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x259DA18 Offset: 0x259DA18 VA: 0x259DA18
	|-Enumerable.<TakeIterator>d__25<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x259DF9C Offset: 0x259DF9C VA: 0x259DF9C
	|-Enumerable.<TakeIterator>d__25<object>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7758 Offset: 0xDA7758 VA: 0xDA7758
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259C9CC Offset: 0x259C9CC VA: 0x259C9CC
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<short, short>>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x259CF5C Offset: 0x259CF5C VA: 0x259CF5C
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<int, object>>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x259D4E0 Offset: 0x259D4E0 VA: 0x259D4E0
	|-Enumerable.<TakeIterator>d__25<short>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x259DA60 Offset: 0x259DA60 VA: 0x259DA60
	|-Enumerable.<TakeIterator>d__25<int>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x259DFA4 Offset: 0x259DFA4 VA: 0x259DFA4
	|-Enumerable.<TakeIterator>d__25<object>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7768 Offset: 0xDA7768 VA: 0xDA7768
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259CA7C Offset: 0x259CA7C VA: 0x259CA7C
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<short, short>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x259D00C Offset: 0x259D00C VA: 0x259D00C
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<int, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x259D590 Offset: 0x259D590 VA: 0x259D590
	|-Enumerable.<TakeIterator>d__25<short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x259DB10 Offset: 0x259DB10 VA: 0x259DB10
	|-Enumerable.<TakeIterator>d__25<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x259E054 Offset: 0x259E054 VA: 0x259E054
	|-Enumerable.<TakeIterator>d__25<object>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA53DC Offset: 0xDA53DC VA: 0xDA53DC
