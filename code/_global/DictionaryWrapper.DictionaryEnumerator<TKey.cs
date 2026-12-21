// namespace: (global)
// kind: struct
// source: dump.cs lines 379514-379587

private struct DictionaryWrapper.DictionaryEnumerator<TKey, TValue, TEnumeratorKey, TEnumeratorValue> : IDictionaryEnumerator, IEnumerator // TypeDefIndex: 6799
{
	// Fields
	[NullableAttribute] // RVA: 0xE1629C Offset: 0xE1629C VA: 0xE1629C
	private readonly IEnumerator<KeyValuePair<TEnumeratorKey, TEnumeratorValue>> _e; // 0x0

	// Properties
	public DictionaryEntry Entry { get; }
	public object Key { get; }
	public object Value { get; }
	public object Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(IEnumerator<KeyValuePair<TEnumeratorKey, TEnumeratorValue>> e) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B9A4 Offset: 0xF4B9A4 VA: 0xF4B9A4
	|-DictionaryWrapper.DictionaryEnumerator<object, object, object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public DictionaryEntry get_Entry() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B9AC Offset: 0xF4B9AC VA: 0xF4B9AC
	|-DictionaryWrapper.DictionaryEnumerator<object, object, object, object>.get_Entry
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public object get_Key() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B9B4 Offset: 0xF4B9B4 VA: 0xF4B9B4
	|-DictionaryWrapper.DictionaryEnumerator<object, object, object, object>.get_Key
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public object get_Value() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B9BC Offset: 0xF4B9BC VA: 0xF4B9BC
	|-DictionaryWrapper.DictionaryEnumerator<object, object, object, object>.get_Value
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public object get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B9C4 Offset: 0xF4B9C4 VA: 0xF4B9C4
	|-DictionaryWrapper.DictionaryEnumerator<object, object, object, object>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B9CC Offset: 0xF4B9CC VA: 0xF4B9CC
	|-DictionaryWrapper.DictionaryEnumerator<object, object, object, object>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B9D4 Offset: 0xF4B9D4 VA: 0xF4B9D4
	|-DictionaryWrapper.DictionaryEnumerator<object, object, object, object>.Reset
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE134E0 Offset: 0xE134E0 VA: 0xE134E0
[Serializable]
