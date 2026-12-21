// namespace: (global)
// kind: class
// source: dump.cs lines 110147-110235

private sealed class ConcurrentDictionary.<GetEnumerator>d__32<TKey, TValue> : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator // TypeDefIndex: 1474
{
	// Fields
	private int <>1__state; // 0x0
	private KeyValuePair<TKey, TValue> <>2__current; // 0x0
	public ConcurrentDictionary<TKey, TValue> <>4__this; // 0x0
	private ConcurrentDictionary.Node<TKey, TValue>[] <buckets>5__1; // 0x0
	private ConcurrentDictionary.Node<TKey, TValue> <current>5__2; // 0x0
	private int <i>5__3; // 0x0

	// Properties
	private KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute] // RVA: 0xD9C028 Offset: 0xD9C028 VA: 0xD9C028
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2797814 Offset: 0x2797814 VA: 0x2797814
	|-ConcurrentDictionary.<GetEnumerator>d__32<StructMultiKey<object, object>, object>..ctor
	|
	|-RVA: 0x2797A40 Offset: 0x2797A40 VA: 0x2797A40
	|-ConcurrentDictionary.<GetEnumerator>d__32<object, object>..ctor
	*/

	[DebuggerHiddenAttribute] // RVA: 0xD9C038 Offset: 0xD9C038 VA: 0xD9C038
	// RVA: -1 Offset: -1 Slot: 5
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2797848 Offset: 0x2797848 VA: 0x2797848
	|-ConcurrentDictionary.<GetEnumerator>d__32<StructMultiKey<object, object>, object>.System.IDisposable.Dispose
	|
	|-RVA: 0x2797A74 Offset: 0x2797A74 VA: 0x2797A74
	|-ConcurrentDictionary.<GetEnumerator>d__32<object, object>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279784C Offset: 0x279784C VA: 0x279784C
	|-ConcurrentDictionary.<GetEnumerator>d__32<StructMultiKey<object, object>, object>.MoveNext
	|
	|-RVA: 0x2797A78 Offset: 0x2797A78 VA: 0x2797A78
	|-ConcurrentDictionary.<GetEnumerator>d__32<object, object>.MoveNext
	*/

	[DebuggerHiddenAttribute] // RVA: 0xD9C048 Offset: 0xD9C048 VA: 0xD9C048
	// RVA: -1 Offset: -1 Slot: 4
	private KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2797974 Offset: 0x2797974 VA: 0x2797974
	|-ConcurrentDictionary.<GetEnumerator>d__32<StructMultiKey<object, object>, object>.System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current
	|
	|-RVA: 0x2797B90 Offset: 0x2797B90 VA: 0x2797B90
	|-ConcurrentDictionary.<GetEnumerator>d__32<object, object>.System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xD9C058 Offset: 0xD9C058 VA: 0xD9C058
	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2797988 Offset: 0x2797988 VA: 0x2797988
	|-ConcurrentDictionary.<GetEnumerator>d__32<StructMultiKey<object, object>, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2797B9C Offset: 0x2797B9C VA: 0x2797B9C
	|-ConcurrentDictionary.<GetEnumerator>d__32<object, object>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHiddenAttribute] // RVA: 0xD9C068 Offset: 0xD9C068 VA: 0xD9C068
	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27979E8 Offset: 0x27979E8 VA: 0x27979E8
	|-ConcurrentDictionary.<GetEnumerator>d__32<StructMultiKey<object, object>, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2797BFC Offset: 0x2797BFC VA: 0x2797BFC
	|-ConcurrentDictionary.<GetEnumerator>d__32<object, object>.System.Collections.IEnumerator.get_Current
	*/
}

// Namespace: System.Collections.Concurrent
