// namespace: (global)
// kind: class
// source: dump.cs lines 110054-110146

private sealed class ConcurrentDictionary.DictionaryEnumerator<TKey, TValue> : IDictionaryEnumerator, IEnumerator // TypeDefIndex: 1473
{
	// Fields
	private IEnumerator<KeyValuePair<TKey, TValue>> _enumerator; // 0x0

	// Properties
	public DictionaryEntry Entry { get; }
	public object Key { get; }
	public object Value { get; }
	public object Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(ConcurrentDictionary<TKey, TValue> dictionary) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2797C4C Offset: 0x2797C4C VA: 0x2797C4C
	|-ConcurrentDictionary.DictionaryEnumerator<StructMultiKey<object, object>, object>..ctor
	|
	|-RVA: 0x27981C8 Offset: 0x27981C8 VA: 0x27981C8
	|-ConcurrentDictionary.DictionaryEnumerator<object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public DictionaryEntry get_Entry() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2797CA8 Offset: 0x2797CA8 VA: 0x2797CA8
	|-ConcurrentDictionary.DictionaryEnumerator<StructMultiKey<object, object>, object>.get_Entry
	|
	|-RVA: 0x2798224 Offset: 0x2798224 VA: 0x2798224
	|-ConcurrentDictionary.DictionaryEnumerator<object, object>.get_Entry
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public object get_Key() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2797E3C Offset: 0x2797E3C VA: 0x2797E3C
	|-ConcurrentDictionary.DictionaryEnumerator<StructMultiKey<object, object>, object>.get_Key
	|
	|-RVA: 0x2798380 Offset: 0x2798380 VA: 0x2798380
	|-ConcurrentDictionary.DictionaryEnumerator<object, object>.get_Key
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public object get_Value() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2797F24 Offset: 0x2797F24 VA: 0x2797F24
	|-ConcurrentDictionary.DictionaryEnumerator<StructMultiKey<object, object>, object>.get_Value
	|
	|-RVA: 0x279841C Offset: 0x279841C VA: 0x279841C
	|-ConcurrentDictionary.DictionaryEnumerator<object, object>.get_Value
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public object get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2797FD4 Offset: 0x2797FD4 VA: 0x2797FD4
	|-ConcurrentDictionary.DictionaryEnumerator<StructMultiKey<object, object>, object>.get_Current
	|
	|-RVA: 0x27984C0 Offset: 0x27984C0 VA: 0x27984C0
	|-ConcurrentDictionary.DictionaryEnumerator<object, object>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2798064 Offset: 0x2798064 VA: 0x2798064
	|-ConcurrentDictionary.DictionaryEnumerator<StructMultiKey<object, object>, object>.MoveNext
	|
	|-RVA: 0x2798550 Offset: 0x2798550 VA: 0x2798550
	|-ConcurrentDictionary.DictionaryEnumerator<object, object>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2798114 Offset: 0x2798114 VA: 0x2798114
	|-ConcurrentDictionary.DictionaryEnumerator<StructMultiKey<object, object>, object>.Reset
	|
	|-RVA: 0x2798600 Offset: 0x2798600 VA: 0x2798600
	|-ConcurrentDictionary.DictionaryEnumerator<object, object>.Reset
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD95254 Offset: 0xD95254 VA: 0xD95254
