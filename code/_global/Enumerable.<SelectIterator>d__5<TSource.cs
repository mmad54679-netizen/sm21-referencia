// namespace: (global)
// kind: class
// source: dump.cs lines 236793-236974

private sealed class Enumerable.<SelectIterator>d__5<TSource, TResult> : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IDisposable, IEnumerator // TypeDefIndex: 3097
{
	// Fields
	private int <>1__state; // 0x0
	private TResult <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEnumerable<TSource> source; // 0x0
	public IEnumerable<TSource> <>3__source; // 0x0
	private int <index>5__1; // 0x0
	private Func<TSource, int, TResult> selector; // 0x0
	public Func<TSource, int, TResult> <>3__selector; // 0x0
	private IEnumerator<TSource> <>7__wrap1; // 0x0

	// Properties
	private TResult System.Collections.Generic.IEnumerator<TResult>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute] // RVA: 0xDA7628 Offset: 0xDA7628 VA: 0xDA7628
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25991FC Offset: 0x25991FC VA: 0x25991FC
	|-Enumerable.<SelectIterator>d__5<char, object>..ctor
	|
	|-RVA: 0x2599774 Offset: 0x2599774 VA: 0x2599774
	|-Enumerable.<SelectIterator>d__5<object, object>..ctor
	|
	|-RVA: 0x2599CEC Offset: 0x2599CEC VA: 0x2599CEC
	|-Enumerable.<SelectIterator>d__5<float, int>..ctor
	|
	|-RVA: 0x259A2A0 Offset: 0x259A2A0 VA: 0x259A2A0
	|-Enumerable.<SelectIterator>d__5<float, float>..ctor
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7638 Offset: 0xDA7638 VA: 0xDA7638
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x259923C Offset: 0x259923C VA: 0x259923C
	|-Enumerable.<SelectIterator>d__5<char, object>.System.IDisposable.Dispose
	|
	|-RVA: 0x25997B4 Offset: 0x25997B4 VA: 0x25997B4
	|-Enumerable.<SelectIterator>d__5<object, object>.System.IDisposable.Dispose
	|
	|-RVA: 0x2599D2C Offset: 0x2599D2C VA: 0x2599D2C
	|-Enumerable.<SelectIterator>d__5<float, int>.System.IDisposable.Dispose
	|
	|-RVA: 0x259A2E0 Offset: 0x259A2E0 VA: 0x259A2E0
	|-Enumerable.<SelectIterator>d__5<float, float>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2599268 Offset: 0x2599268 VA: 0x2599268
	|-Enumerable.<SelectIterator>d__5<char, object>.MoveNext
	|
	|-RVA: 0x25997E0 Offset: 0x25997E0 VA: 0x25997E0
	|-Enumerable.<SelectIterator>d__5<object, object>.MoveNext
	|
	|-RVA: 0x2599D58 Offset: 0x2599D58 VA: 0x2599D58
	|-Enumerable.<SelectIterator>d__5<float, int>.MoveNext
	|
	|-RVA: 0x259A30C Offset: 0x259A30C VA: 0x259A30C
	|-Enumerable.<SelectIterator>d__5<float, float>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2599570 Offset: 0x2599570 VA: 0x2599570
	|-Enumerable.<SelectIterator>d__5<char, object>.<>m__Finally1
	|
	|-RVA: 0x2599AE8 Offset: 0x2599AE8 VA: 0x2599AE8
	|-Enumerable.<SelectIterator>d__5<object, object>.<>m__Finally1
	|
	|-RVA: 0x259A05C Offset: 0x259A05C VA: 0x259A05C
	|-Enumerable.<SelectIterator>d__5<float, int>.<>m__Finally1
	|
	|-RVA: 0x259A610 Offset: 0x259A610 VA: 0x259A610
	|-Enumerable.<SelectIterator>d__5<float, float>.<>m__Finally1
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7648 Offset: 0xDA7648 VA: 0xDA7648
	// RVA: -1 Offset: -1 Slot: 6
	private TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2599630 Offset: 0x2599630 VA: 0x2599630
	|-Enumerable.<SelectIterator>d__5<char, object>.System.Collections.Generic.IEnumerator<TResult>.get_Current
	|
	|-RVA: 0x2599BA8 Offset: 0x2599BA8 VA: 0x2599BA8
	|-Enumerable.<SelectIterator>d__5<object, object>.System.Collections.Generic.IEnumerator<TResult>.get_Current
	|
	|-RVA: 0x259A11C Offset: 0x259A11C VA: 0x259A11C
	|-Enumerable.<SelectIterator>d__5<float, int>.System.Collections.Generic.IEnumerator<TResult>.get_Current
	|
	|-RVA: 0x259A6D0 Offset: 0x259A6D0 VA: 0x259A6D0
	|-Enumerable.<SelectIterator>d__5<float, float>.System.Collections.Generic.IEnumerator<TResult>.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7658 Offset: 0xDA7658 VA: 0xDA7658
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2599638 Offset: 0x2599638 VA: 0x2599638
	|-Enumerable.<SelectIterator>d__5<char, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2599BB0 Offset: 0x2599BB0 VA: 0x2599BB0
	|-Enumerable.<SelectIterator>d__5<object, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x259A124 Offset: 0x259A124 VA: 0x259A124
	|-Enumerable.<SelectIterator>d__5<float, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x259A6D8 Offset: 0x259A6D8 VA: 0x259A6D8
	|-Enumerable.<SelectIterator>d__5<float, float>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7668 Offset: 0xDA7668 VA: 0xDA7668
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2599698 Offset: 0x2599698 VA: 0x2599698
	|-Enumerable.<SelectIterator>d__5<char, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2599C10 Offset: 0x2599C10 VA: 0x2599C10
	|-Enumerable.<SelectIterator>d__5<object, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x259A184 Offset: 0x259A184 VA: 0x259A184
	|-Enumerable.<SelectIterator>d__5<float, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x259A738 Offset: 0x259A738 VA: 0x259A738
	|-Enumerable.<SelectIterator>d__5<float, float>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7678 Offset: 0xDA7678 VA: 0xDA7678
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25996A0 Offset: 0x25996A0 VA: 0x25996A0
	|-Enumerable.<SelectIterator>d__5<char, object>.System.Collections.Generic.IEnumerable<TResult>.GetEnumerator
	|
	|-RVA: 0x2599C18 Offset: 0x2599C18 VA: 0x2599C18
	|-Enumerable.<SelectIterator>d__5<object, object>.System.Collections.Generic.IEnumerable<TResult>.GetEnumerator
	|
	|-RVA: 0x259A1CC Offset: 0x259A1CC VA: 0x259A1CC
	|-Enumerable.<SelectIterator>d__5<float, int>.System.Collections.Generic.IEnumerable<TResult>.GetEnumerator
	|
	|-RVA: 0x259A780 Offset: 0x259A780 VA: 0x259A780
	|-Enumerable.<SelectIterator>d__5<float, float>.System.Collections.Generic.IEnumerable<TResult>.GetEnumerator
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7688 Offset: 0xDA7688 VA: 0xDA7688
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2599750 Offset: 0x2599750 VA: 0x2599750
	|-Enumerable.<SelectIterator>d__5<char, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2599CC8 Offset: 0x2599CC8 VA: 0x2599CC8
	|-Enumerable.<SelectIterator>d__5<object, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x259A27C Offset: 0x259A27C VA: 0x259A27C
	|-Enumerable.<SelectIterator>d__5<float, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x259A830 Offset: 0x259A830 VA: 0x259A830
	|-Enumerable.<SelectIterator>d__5<float, float>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA539C Offset: 0xDA539C VA: 0xDA539C
