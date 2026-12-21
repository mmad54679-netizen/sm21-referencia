// namespace: (global)
// kind: class
// source: dump.cs lines 238800-238940

private sealed class Enumerable.<ZipIterator>d__65<TFirst, TSecond, TResult> : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IDisposable, IEnumerator // TypeDefIndex: 3105
{
	// Fields
	private int <>1__state; // 0x0
	private TResult <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEnumerable<TFirst> first; // 0x0
	public IEnumerable<TFirst> <>3__first; // 0x0
	private IEnumerable<TSecond> second; // 0x0
	public IEnumerable<TSecond> <>3__second; // 0x0
	private Func<TFirst, TSecond, TResult> resultSelector; // 0x0
	public Func<TFirst, TSecond, TResult> <>3__resultSelector; // 0x0
	private IEnumerator<TFirst> <e1>5__1; // 0x0
	private IEnumerator<TSecond> <e2>5__2; // 0x0

	// Properties
	private TResult System.Collections.Generic.IEnumerator<TResult>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute] // RVA: 0xDA78C8 Offset: 0xDA78C8 VA: 0xDA78C8
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A0648 Offset: 0x25A0648 VA: 0x25A0648
	|-Enumerable.<ZipIterator>d__65<object, object, bool>..ctor
	|
	|-RVA: 0x25A0EEC Offset: 0x25A0EEC VA: 0x25A0EEC
	|-Enumerable.<ZipIterator>d__65<object, object, object>..ctor
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA78D8 Offset: 0xDA78D8 VA: 0xDA78D8
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A0688 Offset: 0x25A0688 VA: 0x25A0688
	|-Enumerable.<ZipIterator>d__65<object, object, bool>.System.IDisposable.Dispose
	|
	|-RVA: 0x25A0F2C Offset: 0x25A0F2C VA: 0x25A0F2C
	|-Enumerable.<ZipIterator>d__65<object, object, object>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A073C Offset: 0x25A073C VA: 0x25A073C
	|-Enumerable.<ZipIterator>d__65<object, object, bool>.MoveNext
	|
	|-RVA: 0x25A0FE0 Offset: 0x25A0FE0 VA: 0x25A0FE0
	|-Enumerable.<ZipIterator>d__65<object, object, object>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A0BE0 Offset: 0x25A0BE0 VA: 0x25A0BE0
	|-Enumerable.<ZipIterator>d__65<object, object, bool>.<>m__Finally1
	|
	|-RVA: 0x25A1480 Offset: 0x25A1480 VA: 0x25A1480
	|-Enumerable.<ZipIterator>d__65<object, object, object>.<>m__Finally1
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally2() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A0CA0 Offset: 0x25A0CA0 VA: 0x25A0CA0
	|-Enumerable.<ZipIterator>d__65<object, object, bool>.<>m__Finally2
	|
	|-RVA: 0x25A1540 Offset: 0x25A1540 VA: 0x25A1540
	|-Enumerable.<ZipIterator>d__65<object, object, object>.<>m__Finally2
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA78E8 Offset: 0xDA78E8 VA: 0xDA78E8
	// RVA: -1 Offset: -1 Slot: 6
	private TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A0D60 Offset: 0x25A0D60 VA: 0x25A0D60
	|-Enumerable.<ZipIterator>d__65<object, object, bool>.System.Collections.Generic.IEnumerator<TResult>.get_Current
	|
	|-RVA: 0x25A1600 Offset: 0x25A1600 VA: 0x25A1600
	|-Enumerable.<ZipIterator>d__65<object, object, object>.System.Collections.Generic.IEnumerator<TResult>.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA78F8 Offset: 0xDA78F8 VA: 0xDA78F8
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A0D68 Offset: 0x25A0D68 VA: 0x25A0D68
	|-Enumerable.<ZipIterator>d__65<object, object, bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A1608 Offset: 0x25A1608 VA: 0x25A1608
	|-Enumerable.<ZipIterator>d__65<object, object, object>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7908 Offset: 0xDA7908 VA: 0xDA7908
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A0DC8 Offset: 0x25A0DC8 VA: 0x25A0DC8
	|-Enumerable.<ZipIterator>d__65<object, object, bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A1668 Offset: 0x25A1668 VA: 0x25A1668
	|-Enumerable.<ZipIterator>d__65<object, object, object>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7918 Offset: 0xDA7918 VA: 0xDA7918
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A0E10 Offset: 0x25A0E10 VA: 0x25A0E10
	|-Enumerable.<ZipIterator>d__65<object, object, bool>.System.Collections.Generic.IEnumerable<TResult>.GetEnumerator
	|
	|-RVA: 0x25A1670 Offset: 0x25A1670 VA: 0x25A1670
	|-Enumerable.<ZipIterator>d__65<object, object, object>.System.Collections.Generic.IEnumerable<TResult>.GetEnumerator
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7928 Offset: 0xDA7928 VA: 0xDA7928
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A0EC8 Offset: 0x25A0EC8 VA: 0x25A0EC8
	|-Enumerable.<ZipIterator>d__65<object, object, bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A1728 Offset: 0x25A1728 VA: 0x25A1728
	|-Enumerable.<ZipIterator>d__65<object, object, object>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA541C Offset: 0xDA541C VA: 0xDA541C
